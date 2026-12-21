// Inventory Lock Guard 1.0.0 (Eco 0.14.3) by JoranTibor (Liberiania [Sv Liber], https://discord.gg/sQHU6FVXKV)
// Open source: https://github.com/JoranTibor/liberiania-mods
//
// Temporary workaround: remove this mod once the fix for #16378 is in your Eco build.
// Why: in Eco 0.14.3 a player's inventory can stay locked forever. Strange Loop Games' bug #16378: when food spoils or
// moves while the "eat to work" prompt is open, the game leaves the inventory lock of that player taken. From then on
// crafting and other world objects stop working for everyone, until the server restarts. This mod cannot release the
// lock (only the thread that took it can), but it notices it within a few minutes, so the admin does not have to wait
// for players to complain:
//   - every CheckSeconds it tries to take the lock of every player inventory for a moment (TryEnter with a short wait,
//     released at once; a normal lock lasts milliseconds);
//   - an inventory that stays locked for StuckMinutes is reported: a line in the server log, a message to online admins,
//     and optionally a restart request file for a watchdog or panel (RestartRequestFile; a line is added, never overwritten).
// Remove the mod once the game has the fix; it changes nothing in the world and writes nothing to the save.
//
// Settings: Configs/InventoryLockGuard.eco (created on first start). Command: /inventorylockguard (admins).
// Credits: Strange Loop Games for the clear release note of #16378. Support: https://ko-fi.com/jorantibor (voluntary).
//
// Changelog
// 1.0.0 (21-12-2026): first version.
namespace InventoryLockGuard
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class InventoryLockGuardSettings
    {
        public bool Enabled { get; set; } = true;
        /// <summary> Seconds between two checks. </summary>
        public int CheckSeconds { get; set; } = 20;
        /// <summary> Minutes an inventory must stay locked before it is reported. </summary>
        public int StuckMinutes { get; set; } = 3;
        /// <summary> Optional file (relative to the server folder) that gets a restart request line when a stuck lock is found. Empty = off. </summary>
        public string RestartRequestFile { get; set; } = "";
        /// <summary> First line written to the restart request file (shown to players by some watchdogs). </summary>
        public string RestartRequestText { get; set; } = "URGENT Crafting stopped server-wide (stuck inventory lock, Eco bug), a restart fixes it";
    }

    public class InventoryLockGuardMod : IModInit
    {
        public static ModRegistration Register() => new()
        {
            ModName = "InventoryLockGuard",
            ModDisplayName = "Inventory Lock Guard",
            ModDescription = "Notices a player inventory that stays locked (Eco bug #16378: crafting stops server-wide) and tells the admins, optionally asks for a restart.",
        };
    }

    public class InventoryLockGuardPlugin : IModKitPlugin, IInitializablePlugin
    {
        public const string Version = "1.0.0";
        static InventoryLockGuardSettings settings = new();
        static Thread worker;
        static string status = "starting";
        static readonly ConcurrentDictionary<Inventory, DateTime> lockedSince = new();
        static readonly HashSet<Inventory> reported = new();
        static readonly object sync = new();
        static int busy;

        public string GetStatus() => status;
        public string GetCategory() => "Mods";

        static void Say(string text) => Log.WriteLine(Localizer.DoStr("[InventoryLockGuard] " + text));

        public void Initialize(TimedTask timedTask)
        {
            try
            {
                bool existed = File.Exists(Path.Combine("Configs", "InventoryLockGuard.eco"));
                var config = new PluginConfig<InventoryLockGuardSettings>("InventoryLockGuard");
                settings = config.Config ?? new InventoryLockGuardSettings();
                if (!existed) config.SaveAsync().Wait();
            }
            catch (Exception e) { Say("could not read settings, using defaults: " + e.Message); settings = new InventoryLockGuardSettings(); }

            var every = TimeSpan.FromSeconds(Math.Max(5, settings.CheckSeconds));
            // An own thread, not the thread pool: a Monitor can be entered again by the thread that holds it, and the stuck
            // lock is held by a thread-pool thread. Checking from such a thread would wrongly see the lock as free.
            worker = new Thread(() =>
            {
                Thread.Sleep(TimeSpan.FromMinutes(1));
                while (true) { Check(); Thread.Sleep(every); }
            }) { IsBackground = true, Name = "InventoryLockGuard", Priority = ThreadPriority.BelowNormal };
            worker.Start();
            Say($"{Version} loaded: check every {every.TotalSeconds:0} s, report after {Math.Max(1, settings.StuckMinutes)} min"
                + (string.IsNullOrWhiteSpace(settings.RestartRequestFile) ? "" : ", restart request to " + settings.RestartRequestFile)
                + (settings.Enabled ? "" : " (DISABLED)"));
        }

        /// <summary> Tries every player inventory lock for a moment; one at a time, never blocks the game for long. Only from the own thread. </summary>
        static void Check()
        {
            if (!settings.Enabled || Interlocked.Exchange(ref busy, 1) == 1) return;
            try
            {
                var now = DateTime.UtcNow;
                var seen = new HashSet<Inventory>();
                foreach (var user in UserManager.Users.ToList())
                {
                    IEnumerable<Inventory> inventories;
                    try { inventories = user.Inventory?.AllInventories?.ToList() ?? new List<Inventory>(); } catch { continue; }
                    foreach (var inv in inventories)
                    {
                        if (inv?.LockObject == null || !seen.Add(inv)) continue;
                        bool free = false;
                        try
                        {
                            free = Monitor.TryEnter(inv.LockObject, 50);
                        }
                        finally { if (free) Monitor.Exit(inv.LockObject); }
                        if (free) { lockedSince.TryRemove(inv, out _); lock (sync) { if (reported.Remove(inv)) Say($"inventory of {user.Name} is free again."); } continue; }

                        var since = lockedSince.GetOrAdd(inv, now);
                        if (now - since < TimeSpan.FromMinutes(Math.Max(1, settings.StuckMinutes))) continue;
                        lock (sync) { if (!reported.Add(inv)) continue; }
                        Report(user, inv, now - since);
                    }
                }
                foreach (var inv in lockedSince.Keys.Where(i => !seen.Contains(i)).ToList()) lockedSince.TryRemove(inv, out _);
                int stuck; lock (sync) stuck = reported.Count;
                status = stuck == 0 ? $"OK, last check {DateTime.Now:HH:mm:ss}" : $"{stuck} stuck inventory lock(s), see the log";
            }
            catch (Exception e) { Say("check failed: " + e.Message); }
            finally { Interlocked.Exchange(ref busy, 0); }
        }

        static void Report(User user, Inventory inv, TimeSpan howLong)
        {
            var text = $"STUCK: an inventory of {user.Name} ({inv.GetType().Name}) has been locked for {howLong.TotalMinutes:0} min. "
                     + "Crafting and objects can stop working for everyone until the server restarts (Eco bug #16378: food changed while the 'eat to work' prompt was open).";
            Say(text);
            try
            {
                foreach (var admin in UserManager.Users.Where(u => u.IsOnline && u.IsAdmin).ToList())
                    admin.MsgLocStr("[Inventory Lock Guard] " + text);
            }
            catch { }
            var file = settings.RestartRequestFile;
            if (string.IsNullOrWhiteSpace(file)) return;
            try
            {
                var path = Path.GetFullPath(file);
                var line = settings.RestartRequestText + Environment.NewLine;
                if (File.Exists(path)) File.AppendAllText(path, line); else File.WriteAllText(path, line);
                Say("restart request written to " + file);
            }
            catch (Exception e) { Say("could not write the restart request: " + e.Message); }
        }

        public static string Describe()
        {
            int stuck; lock (sync) stuck = reported.Count;
            return $"Inventory Lock Guard {Version}: {(settings.Enabled ? "on" : "off")}, {status}. Locked for longer than one check: {lockedSince.Count}, reported: {stuck}.";
        }
    }

    [ChatCommandHandler]
    public static class InventoryLockGuardCommands
    {
        [ChatCommand("Inventory Lock Guard: state of the check (admins).", ChatAuthorizationLevel.Admin)]
        public static void InventoryLockGuard(User user)
        {
            user.MsgLocStr(InventoryLockGuardPlugin.Describe());
        }
    }
}
