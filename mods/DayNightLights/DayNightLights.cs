// Day/Night Lights for Eco 0.14.3
// Version 1.0.4 (17-12-2026): FASTER - the full scan of all world objects now runs only at day/night changes, at start-up
//   and every FullScanMinutes (default 10). In between, only the lights found by the last full scan are checked.
//   A light placed during the day is switched off at the next full scan (at most FullScanMinutes later).
//   Built and tested against Eco 0.14.3.1 (beta release-1130).
// Version 1.0.3 (05-11-2026): NEW - optional real-clock mode (UseRealClock, default false). Lights then follow the
//   real sunrise/sunset of the server's local time, with a sunrise and sunset hour per month (defaults: Amsterdam)
//   and a margin (default 30 min: on 30 min before sunset, off 30 min after sunrise). Default stays the Eco day.
// Version 1.0.2 (29-10-2026): FIX - after a world backup restore (e.g. after a power cut) lights could stay off at night.
//   At sunset every light that follows the schedule now switches on, except lights a player switched off at night.
// Version 1.0.1 (28-10-2026): FIX - settings now via Eco's own PluginConfig (Configs/DayNightLights.eco); 1.0.0 used System.Text.Json, which the Eco mod compiler does not reference, so servers failed to start.
// Also registered for Strange Loop Games' Registered Mods.
// Lights switch off at sunrise and back on at sunset, unless a player wants them on.
//
// Which objects: everything with an OnOffComponent whose housing value uses the room limit "Lights" (configurable).
// That covers all vanilla lamps (candles, torches, braziers, lanterns, street lights, ceiling and kitchen lamps) and
// lamps from other mods that use the same limit. Workbenches and the Lighthouse Lamp are not affected.
//
// How it works (one check per interval; lights are only switched when day turns into night or back):
//  - Sunrise: every light that is on and not "kept on by a player" is switched off and remembered as "auto-off".
//  - Sunset: every light that follows the schedule is switched on again. Lights a player switched off themselves
//    at night stay off (until they switch them on again). Since 1.0.2 this also works after a world backup restore.
//  - A player who switches a light on during the day (a cellar, a mine) keeps it on, day and night, until they
//    switch it off themselves. After that it follows day and night again.
//  - Each light gets a "Day/night switch" tab with an on/off button. Off = this light is never switched automatically.
//  - A light that uses fuel uses no fuel while it is auto-off.
//
// Settings: Configs/DayNightLights.eco (Eco's own config system; created with defaults on first start; restart to apply).
// State:    Configs/Mods/DayNightLights/DayNightLights-state.txt (auto-off, kept on, switched off by a player).
// Admin:    /daynightlights  (status). Set "Enabled": false and restart to switch every auto-off light back on.
//
// Note: Eco gives no room value for objects that are switched off ("... are disabled, ignored"). While lights are
// auto-off they do not add to housing or culture. Use the per-light switch, or the SkipLightsInsideRooms setting,
// for rooms where that matters.
namespace DayNightLights
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Rooms;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Utils;
    using Eco.Simulation.Time;

    public class DayNightLightsSettings
    {
        public bool Enabled { get; set; } = true;
        /// <summary>Minutes after server start before the first check (the world needs to finish loading).</summary>
        public double StartDelayMinutes { get; set; } = 6;
        /// <summary>Seconds between checks. Lights are only switched when day/night changes.</summary>
        public int CheckIntervalSeconds { get; set; } = 60;
        /// <summary>Lights switched per batch, with a short pause between batches to spread the load.</summary>
        public int BatchSize { get; set; } = 25;
        public int BatchPauseMilliseconds { get; set; } = 200;
        /// <summary>Housing room limits ("Furniture Type" in the tooltip) that count as a light.</summary>
        public List<string> RoomLimitTypes { get; set; } = new() { "Lights" };
        /// <summary>Object class names to leave alone, e.g. "StreetlampObject".</summary>
        public List<string> ExcludedObjects { get; set; } = new();
        /// <summary>Leave lights inside enclosed rooms alone (keeps their housing/culture value during the day).</summary>
        public bool SkipLightsInsideRooms { get; set; } = false;
        /// <summary>Write a line to the server log every time lights are switched.</summary>
        public bool LogSwitches { get; set; } = true;
        /// <summary>false = follow the Eco day/night (default). true = follow the real clock of the server (local time).</summary>
        public bool UseRealClock { get; set; } = false;
        /// <summary>Real-clock mode: sunrise per month, Jan..Dec, local hours as decimals (8.5 = 08:30). Default: Amsterdam.</summary>
        public List<double> SunriseHours { get; set; } = new() { 8.75, 8.0, 7.0, 7.0, 6.0, 5.33, 5.67, 6.5, 7.33, 8.17, 8.0, 8.67 };
        /// <summary>Real-clock mode: sunset per month, Jan..Dec, local hours as decimals. Default: Amsterdam.</summary>
        public List<double> SunsetHours { get; set; } = new() { 16.75, 17.67, 18.67, 20.5, 21.25, 22.0, 21.83, 21.0, 19.83, 18.67, 16.83, 16.5 };
        /// <summary>Real-clock mode: lights stay on this many minutes after sunrise and go on this many minutes before sunset.</summary>
        public int RealClockMarginMinutes { get; set; } = 30;
        /// <summary>1.0.4: minutes between full scans of all world objects (also at every day/night change and start-up). In between only known lights are checked. 0 = every check (1.0.3 behaviour).</summary>
        public int FullScanMinutes { get; set; } = 10;
    }

    public class DayNightLightsPlugin : IModInit
    {
        const string Folder = "Configs/Mods/DayNightLights";
        const string ConfigName = "DayNightLights";
        static PluginConfig<DayNightLightsSettings> config;
        static readonly string StateFile = Path.Combine(Folder, "DayNightLights-state.txt");

        internal static DayNightLightsSettings Settings = new();

        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "DayNightLights",
            ModDisplayName = "Day/Night Lights",
            ModDescription = "Lights switch off at sunrise and back on at sunset, unless a player wants them on.",
        };
        static readonly object Sync = new();
        static Timer timer;
        static bool? lastNight;
        static readonly HashSet<string> AutoOff = new();        // switched off by us at sunrise
        static readonly HashSet<string> KeptOn = new();         // switched on by a player during the day: leave alone
        static readonly HashSet<string> ManualOff = new();      // switched off by a player at night: not on at sunset
        static readonly Dictionary<string, bool> Seen = new();   // last seen state (memory only)
        static readonly Dictionary<Type, bool> IsLightType = new();
        static int lastCount, lastSwitched, lastSkipped;
        static DateTime lastRunUtc;
        static List<WorldObject> lightCache = new();   // 1.0.4: lights found by the last full scan
        static DateTime lastFullScanUtc = DateTime.MinValue;
        static int fullScans;

        public static void PostInitialize()
        {
            try
            {
                LoadSettings();
                LoadState();
                if (!Settings.Enabled)
                {
                    // Disabled: switch back on every light we switched off, once, so nothing stays dark.
                    if (AutoOff.Count > 0) timer = new Timer(_ => RestoreAll(), null, TimeSpan.FromMinutes(Math.Max(0, Settings.StartDelayMinutes)), Timeout.InfiniteTimeSpan);
                    Log.WriteLine(Localizer.DoStr($"[DayNightLights] Disabled in settings; {AutoOff.Count} auto-off lights will be switched back on."));
                    return;
                }
                timer = new Timer(_ => Run(), null, TimeSpan.FromMinutes(Math.Max(0, Settings.StartDelayMinutes)), TimeSpan.FromSeconds(Math.Max(10, Settings.CheckIntervalSeconds)));
                Log.WriteLine(Localizer.DoStr($"[DayNightLights] Active: {AutoOff.Count} auto-off, {KeptOn.Count} kept on by players."));
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[DayNightLights] Start failed: " + e.Message)); }
        }

        static void LoadSettings()
        {
            try
            {
                bool existed = File.Exists(Path.Combine("Configs", ConfigName + ".eco"));
                config = new PluginConfig<DayNightLightsSettings>(ConfigName);
                Settings = config.Config ?? new DayNightLightsSettings();
                if (!existed) config.SaveAsync().Wait();
            }
            catch (Exception e)
            {
                Settings = new DayNightLightsSettings();
                Log.WriteLine(Localizer.DoStr("[DayNightLights] Could not read settings, using defaults: " + e.Message));
            }
        }

        static bool IsLight(WorldObject obj)
        {
            var t = obj.GetType();
            lock (IsLightType)
            {
                if (IsLightType.TryGetValue(t, out var known)) return known;
                bool result;
                try
                {
                    if (obj.GetComponent<OnOffComponent>() == null || Settings.ExcludedObjects.Contains(t.Name)) result = false;
                    else
                    {
                        var hv = obj.GetComponent<HousingComponent>()?.HomeValue;
                        if (hv == null) return false; // not initialised yet: check again next time
                        var limit = hv.TypeForRoomLimit.ToString();
                        result = Settings.RoomLimitTypes.Any(x => string.Equals(x, limit, StringComparison.OrdinalIgnoreCase));
                    }
                }
                catch { return false; }
                IsLightType[t] = result;
                return result;
            }
        }

        static bool InsideRoom(WorldObject obj)
        {
            try
            {
                var room = Singleton<RoomData>.Obj?.GetEnclosedRoomForWorldObject(obj);
                return room != null && !room.IsOutdoor;
            }
            catch { return false; }
        }

        static string Key(WorldObject obj) => $"{obj.GetType().Name}@{obj.Position3i}";

        static void Switch(OnOffComponent onOff, WorldObject obj, bool on, ref int switched)
        {
            onOff.SetOnOff(null, on);
            obj.SetDirty();
            switched++;
            if (Settings.BatchSize > 0 && switched % Settings.BatchSize == 0 && Settings.BatchPauseMilliseconds > 0)
                Thread.Sleep(Settings.BatchPauseMilliseconds);
        }

        static readonly double[] DefaultSunrise = { 8.75, 8.0, 7.0, 7.0, 6.0, 5.33, 5.67, 6.5, 7.33, 8.17, 8.0, 8.67 };
        static readonly double[] DefaultSunset = { 16.75, 17.67, 18.67, 20.5, 21.25, 22.0, 21.83, 21.0, 19.83, 18.67, 16.83, 16.5 };

        static bool IsNightNow()
        {
            if (!Settings.UseRealClock) return WorldTime.IsNight();
            var now = DateTime.Now;
            var h = now.Hour + now.Minute / 60.0;
            var m = now.Month - 1;
            var rise = Settings.SunriseHours != null && Settings.SunriseHours.Count == 12 ? Settings.SunriseHours[m] : DefaultSunrise[m];
            var set = Settings.SunsetHours != null && Settings.SunsetHours.Count == 12 ? Settings.SunsetHours[m] : DefaultSunset[m];
            var margin = Math.Max(0, Settings.RealClockMarginMinutes) / 60.0;
            return h < rise + margin || h >= set - margin;
        }

        static void Run()
        {
            if (!Monitor.TryEnter(Sync)) return; // previous run still busy
            try
            {
                var night = IsNightNow();
                var transition = lastNight.HasValue && lastNight.Value != night;
                var firstRun = !lastNight.HasValue;
                int count = 0, switched = 0, skipped = 0; bool dirty = false;
                var present = new HashSet<string>();

                // 1.0.4: full scan only at a day/night change, at start-up and every FullScanMinutes; otherwise the cache.
                var fullScan = transition || firstRun || Settings.FullScanMinutes <= 0
                               || DateTime.UtcNow - lastFullScanUtc >= TimeSpan.FromMinutes(Settings.FullScanMinutes);
                IEnumerable<WorldObject> source;
                if (fullScan)
                {
                    var found = new List<WorldObject>();
                    foreach (var o in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
                        if (o != null && IsLight(o)) found.Add(o);
                    lightCache = found; lastFullScanUtc = DateTime.UtcNow; fullScans++;
                    source = found;
                }
                else source = lightCache.ToList();

                foreach (var obj in source)
                {
                    if (obj == null || obj.IsDestroyed || !IsLight(obj)) continue;
                    var onOff = obj.GetComponent<OnOffComponent>();
                    if (onOff == null) continue;
                    count++;
                    var key = Key(obj);
                    present.Add(key);
                    var on = onOff.On;

                    // The player's day/night switch is off, or the light is indoors and the server skips those.
                    var sw = obj.GetComponent<DayNightSwitchComponent>();
                    if ((sw != null && !sw.SwitchOn) || (Settings.SkipLightsInsideRooms && InsideRoom(obj)))
                    {
                        skipped++;
                        if (AutoOff.Remove(key))
                        {
                            dirty = true;
                            if (!on) { Switch(onOff, obj, true, ref switched); on = true; }
                        }
                        if (KeptOn.Remove(key)) dirty = true;
                        if (ManualOff.Remove(key)) dirty = true;
                        Seen[key] = on;
                        continue;
                    }

                    if (night)
                    {
                        // Sunset (or start-up at night): every light that follows the schedule goes back on, unless a
                        // player switched it off at night. 1.0.2: not only lights in AutoOff, so lights also come back on
                        // after a world backup restore (the world went back to a moment with lights off, the state file did not).
                        if (transition || firstRun)
                        {
                            if (!on && !ManualOff.Contains(key)) { Switch(onOff, obj, true, ref switched); on = true; }
                            if (AutoOff.Remove(key)) dirty = true;
                        }
                        else
                        {
                            var seenBefore = Seen.TryGetValue(key, out var wasOn);
                            if (seenBefore && wasOn && !on && ManualOff.Add(key)) dirty = true;   // a player switched it off
                            if (seenBefore && !wasOn && on && ManualOff.Remove(key)) dirty = true; // and on again
                        }
                        // A kept-on light that the player switches off at night follows day and night again.
                        if (!on && KeptOn.Remove(key)) dirty = true;
                    }
                    else
                    {
                        if (KeptOn.Contains(key))
                        {
                            if (!on) { KeptOn.Remove(key); dirty = true; } // the player switched it off
                        }
                        else if (on)
                        {
                            var seenBefore = Seen.TryGetValue(key, out var wasOn);
                            // Switched on by a player during the day: a light we switched off, or one that was off.
                            if (!transition && !firstRun && (AutoOff.Contains(key) || (seenBefore && !wasOn)))
                            {
                                AutoOff.Remove(key); ManualOff.Remove(key); KeptOn.Add(key); dirty = true;
                            }
                            else
                            {
                                // Sunrise, start-up during the day, or a newly placed light: off.
                                Switch(onOff, obj, false, ref switched); on = false;
                                AutoOff.Add(key); ManualOff.Remove(key); dirty = true;
                            }
                        }
                    }
                    Seen[key] = on;
                }

                // Forget lights that no longer exist (only after a full scan, when 'present' is complete).
                if (fullScan)
                {
                    if (AutoOff.RemoveWhere(k => !present.Contains(k)) > 0) dirty = true;
                    if (KeptOn.RemoveWhere(k => !present.Contains(k)) > 0) dirty = true;
                    if (ManualOff.RemoveWhere(k => !present.Contains(k)) > 0) dirty = true;
                    foreach (var k in Seen.Keys.Where(k => !present.Contains(k)).ToList()) Seen.Remove(k);
                }

                if (dirty) SaveState();
                if (Settings.LogSwitches && (switched > 0 || firstRun))
                    Log.WriteLine(Localizer.DoStr($"[DayNightLights] {(night ? "Night" : "Day")}: {count} lights, {switched} switched, {KeptOn.Count} kept on by players, {skipped} skipped."));
                lastNight = night; lastCount = count; lastSwitched = switched; lastSkipped = skipped; lastRunUtc = DateTime.UtcNow;
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[DayNightLights] Error: " + e.Message)); }
            finally { Monitor.Exit(Sync); }
        }

        static void RestoreAll()
        {
            lock (Sync)
            {
                int switched = 0;
                try
                {
                    foreach (var obj in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
                    {
                        if (obj == null || !AutoOff.Contains(Key(obj))) continue;
                        var onOff = obj.GetComponent<OnOffComponent>();
                        if (onOff != null && !onOff.On) Switch(onOff, obj, true, ref switched);
                    }
                    AutoOff.Clear(); KeptOn.Clear(); ManualOff.Clear(); SaveState();
                    Log.WriteLine(Localizer.DoStr($"[DayNightLights] Disabled: {switched} lights switched back on."));
                }
                catch (Exception e) { Log.WriteLine(Localizer.DoStr("[DayNightLights] Restore failed: " + e.Message)); }
            }
        }

        static void LoadState()
        {
            try
            {
                if (!File.Exists(StateFile)) return;
                foreach (var line in File.ReadAllLines(StateFile))
                {
                    if (line.StartsWith("A ")) AutoOff.Add(line.Substring(2));
                    else if (line.StartsWith("K ")) KeptOn.Add(line.Substring(2));
                    else if (line.StartsWith("M ")) ManualOff.Add(line.Substring(2));
                }
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[DayNightLights] Could not read state: " + e.Message)); }
        }

        static void SaveState()
        {
            try
            {
                Directory.CreateDirectory(Folder);
                var lines = new List<string> { "# Day/Night Lights state - A = auto-off (back on at sunset), K = kept on by a player, M = switched off by a player at night" };
                lines.AddRange(AutoOff.Select(k => "A " + k));
                lines.AddRange(KeptOn.Select(k => "K " + k));
                lines.AddRange(ManualOff.Select(k => "M " + k));
                File.WriteAllLines(StateFile, lines);
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[DayNightLights] Could not save state: " + e.Message)); }
        }

        /// <summary>Called by DayNightSwitchComponent. Switch off: a light we switched off at sunrise goes back on
        /// straight away and is no longer switched automatically.</summary>
        internal static void OnSwitchChanged(WorldObject obj, bool switchOn)
        {
            if (obj == null) return;
            lock (Sync)
            {
                try
                {
                    var key = Key(obj);
                    if (!switchOn && AutoOff.Remove(key))
                    {
                        var onOff = obj.GetComponent<OnOffComponent>();
                        if (onOff != null && !onOff.On) { onOff.SetOnOff(null, true); obj.SetDirty(); }
                    }
                    KeptOn.Remove(key); ManualOff.Remove(key);
                    SaveState();
                }
                catch (Exception e) { Log.WriteLine(Localizer.DoStr("[DayNightLights] Switch failed: " + e.Message)); }
            }
        }

        internal static string Status() =>
            $"Day/Night Lights {(Settings.Enabled ? "on" : "off")}: it is {(IsNightNow() ? "night" : "day")}{(Settings.UseRealClock ? " (real clock)" : " (Eco clock)")}, {lastCount} lights, last run switched {lastSwitched}" +
            $" ({(lastRunUtc == default ? "not run yet" : $"{(DateTime.UtcNow - lastRunUtc).TotalSeconds:F0} s ago")}), {AutoOff.Count} auto-off, {KeptOn.Count} kept on by players, {lastSkipped} skipped; {lightCache.Count} lights in the cache, {fullScans} full scans since start.";
    }

    [ChatCommandHandler]
    public static class DayNightLightsCommands
    {
        [ChatCommand("Day/Night Lights: show the status of the light schedule.", ChatAuthorizationLevel.Admin)]
        public static void DayNightLights(User user)
        {
            try { user.MsgLocStr(DayNightLightsPlugin.Status()); } catch { }
        }
    }
}

namespace DayNightLights
{
    using Eco.Core.Controller;
    using Eco.Gameplay.Auth;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Shared.IoC;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Networking;
    using Eco.Shared.Serialization;

    /// <summary>A "Day/night switch" tab on each light. On (default) = the light follows day and night.
    /// Off = the light is only switched by hand.</summary>
    [Serialized]
    [NoIcon]
    [CreateComponentTabLoc("Day/night switch", true)]
    public class DayNightSwitchComponent : WorldObjectComponent
    {
        public override WorldObjectComponentClientAvailability Availability => WorldObjectComponentClientAvailability.Always;

        [Serialized] bool switchOn = true;
        public bool SwitchOn => this.switchOn;

        [SyncToView] public bool ShowTurnOn => !this.switchOn;
        [SyncToView] public bool ShowTurnOff => this.switchOn;

        [SyncToView, Autogen, PropReadOnly, UITypeName("StringDisplay"), LocDisplayName("Day/night switch")]
        public string SwitchStatus => this.switchOn
            ? "ON - this light switches off at sunrise and on at sunset (switch it on by hand to keep it on)"
            : "OFF - this light is only switched by hand";

        // The button text comes from the method name: "Day Night Switch On" / "Day Night Switch Off".
        [Autogen, RPC, UITypeName("BigButton"), VisibilityParam(nameof(ShowTurnOn))]
        [System.ComponentModel.Description("Let this light follow day and night again: off at sunrise, on at sunset.")]
        public void DayNightSwitchOn(Player player) => this.Set(player, true);

        [Autogen, RPC, UITypeName("BigButton"), VisibilityParam(nameof(ShowTurnOff))]
        [System.ComponentModel.Description("Stop switching this light automatically. It stays as you set it, day and night.")]
        public void DayNightSwitchOff(Player player) => this.Set(player, false);

        void Set(Player player, bool value)
        {
            if (player?.User == null || this.switchOn == value) return;
            if (!ServiceHolder<IAuthManager>.Obj.IsAuthorized(this.Parent, player.User, AccessType.FullAccess, null, out _))
            {
                player.ErrorLocStr("You need full access to this light to change its day/night switch.");
                return;
            }
            this.switchOn = value;
            this.Changed(nameof(this.SwitchStatus));
            this.Changed(nameof(this.ShowTurnOn));
            this.Changed(nameof(this.ShowTurnOff));
            this.Parent.SetDirty();
            DayNightLightsPlugin.OnSwitchChanged(this.Parent, value);
            player.MsgLocStr(value ? "Day/night switch ON: this light now follows day and night." : "Day/night switch OFF: this light is now only switched by hand.");
        }
    }
}

namespace Eco.Mods.TechTree
{
    using Eco.Core.Controller;
    using Eco.Gameplay.Objects;
    using DayNightLights;

    // Vanilla lights (OnOffComponent + room limit "Lights") in Eco 0.14.2 get the Day/night switch tab.
    // Lights from other mods are still scheduled; to give them the tab, add a line like these in your own file.
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelCeilingLightObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class ModernStreetLightObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelAbstractFixtureObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelHangingLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelKitchenLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class ModernDoubleStreetLightObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelTableLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class ElectricWallLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class StreetlampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelFloorLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelSearchlightObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class LargePaperLanternObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SmallPaperLanternObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class WoodenKitchenLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class TallowWallLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class CarvedPumpkinObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class BrazierObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class TikiTorchObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class TorchStandObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class WoodenTableLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelSquareFixtureObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class LargeFestivePaperLanternObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class HangingElectricWallLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class ChandelierObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class StoneBrazierObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class WoodenFloorLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class TallowLampObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class WoodenCeilingLightObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class CeilingCandleObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class TallowCandleObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class SteelHangingFixtureObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class WoodenWallTorchStandObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class CandleStandObject { }
    [RequireComponent(typeof(DayNightSwitchComponent))] public partial class WallCandleObject { }
}
