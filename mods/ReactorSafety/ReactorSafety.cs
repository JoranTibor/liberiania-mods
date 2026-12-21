// Reactor Safety 1.0.0 - an add-on for "Nuclear Mod & Electrician skill" by Orflash-EcoSim (https://mod.io/g/eco/m/nuclear-mod).
// Made by JoranTibor for the Liberiania server (Eco 0.14.3.2). Free to use, change and share (MIT); please keep the credit to Orflash-EcoSim.
// Orflash-EcoSim may take over any part of this code in the Nuclear Mod. This add-on contains no files of the Nuclear Mod.
//
// What it does: since 14.31a a running reactor explodes 10 seconds after it loses its cooling water. This add-on makes that configurable:
//   1. Time until the explosion (hours or minutes). The countdown is saved with the world, so a restart does not reset it.
//   2. Size and effects of the explosion (radius, crater, objects, pollution, damage), or no explosion at all.
//   3. Warnings in the game: pop-up for the owner and players nearby, chat for everyone, a line in the reactor's status.
//   4. Warnings on Discord through DiscordLink (optional), in one or more channels you choose, so people can step in.
// Settings: Configs/ReactorSafety.eco or the server GUI (Mods > Reactor Safety).
// Commands: /reactorsafety (everyone: state of the reactors), /reactorsafetytest (admins: sends a test warning).
//
// How: Eco replaces a required component by a required subclass of it. ReactorSafetyComponent is a subclass of the mod's
// ReactorMeltdownComponent and takes over its countdown. Remove this add-on and the reactor works as in the Nuclear Mod again.
namespace ReactorSafety
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using Eco.Core.Controller;
    using Eco.Core.Items;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Explosions;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Settlements.Components;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Math;
    using Eco.Shared.Networking;
    using Eco.Shared.Serialization;
    using Eco.Shared.Time;
    using Eco.Shared.Utils;
    using Eco.Simulation.WorldLayers;
    using Vector3 = System.Numerics.Vector3;

    // ---------------------------------------------------------------- registration and settings
    public class ReactorSafetyMod : IModInit
    {
        public static ModRegistration Register() => new ModRegistration
        {
            ModName = "ReactorSafety",
            ModDisplayName = "Reactor Safety",
            ModDescription = "Add-on for the Nuclear Mod by Orflash-EcoSim: configurable reactor explosion with warnings in the game and on Discord.",
        };
    }

    [Localized]
    public class ReactorSafetyConfig
    {
        [LocDescription("Minutes a reactor may stay switched on without cooling water before it explodes. 1440 = 24 hours. The Nuclear Mod itself uses 10 seconds (0.1667). Only time the server is running counts.")]
        public float MinutesUntilExplosion { get; set; } = 1440f;

        [LocDescription("Off = no explosion at all: the reactor only warns.")]
        public bool ExplosionEnabled { get; set; } = true;

        [LocDescription("Radius of the explosion in blocks (Nuclear Mod: 10).")]
        public int ExplosionRadius { get; set; } = 10;

        [LocDescription("Radius of the crater in blocks (Nuclear Mod: 8). Never larger than the explosion radius.")]
        public int CraterRadius { get; set; } = 8;

        [LocDescription("Destroy objects (machines, storage, furniture) inside the radius, whoever owns them. Claim stakes and boundary markers are always spared.")]
        public bool DestroyObjects { get; set; } = true;

        [LocDescription("Tons of air pollution from the explosion (Nuclear Mod: 0.8).")]
        public float PollutionTons { get; set; } = 0.8f;

        [LocDescription("Calories burned by a player in the centre of the explosion, less further away (Nuclear Mod: 600).")]
        public float PlayerDamageCalories { get; set; } = 600f;

        [LocDescription("Seconds without water before the first warning. Avoids a message for a short hiccup.")]
        public int FirstWarningAfterSeconds { get; set; } = 60;

        [LocDescription("Minutes left at which everybody is warned again, separated by commas.")]
        public string WarnAtMinutesLeft { get; set; } = "720, 360, 60, 10";

        [LocDescription("Show the warnings in chat to everyone online. Off = only the owner and players nearby.")]
        public bool WarnEveryoneInChat { get; set; } = true;

        [LocDescription("Distance in blocks at which players get the pop-up. The owner gets it everywhere.")]
        public int PopupRange { get; set; } = 60;

        [LocDescription("Discord channels for the warnings: channel names or channel IDs, separated by commas. Empty = no Discord messages. Needs the mod DiscordLink; its bot must be allowed to post in the channel.")]
        public string DiscordChannels { get; set; } = "";

        [LocDescription("Optional text in front of a Discord warning, for example a role mention like <@&123456789012345678>.")]
        public string DiscordMention { get; set; } = "";
    }

    public class ReactorSafetyPlugin : IModKitPlugin, IInitializablePlugin, IConfigurablePlugin
    {
        public static ReactorSafetyPlugin Instance { get; private set; }
        readonly PluginConfig<ReactorSafetyConfig> config = new("ReactorSafety");
        static readonly ReactorSafetyConfig Defaults = new();
        public static ReactorSafetyConfig Config => Instance?.config?.Config ?? Defaults;

        public IPluginConfig PluginConfig => this.config;
        public ThreadSafeAction<object, string> ParamChanged { get; set; } = new();
        public object GetEditObject() => this.config.Config;
        public void OnEditObjectChanged(object o, string param) { this.SaveConfig(); ReactorSafetyComponent.ApplyAll(); }
        public string GetCategory() => Localizer.DoStr("Mods");
        public string GetStatus() => ReactorSafetyComponent.Count + " reactor(s), " + ReactorSafetyComponent.InDanger + " without cooling water";
        public override string ToString() => "Reactor Safety";

        public ReactorSafetyPlugin() { Instance = this; }

        public void Initialize(TimedTask timer)
        {
            try { this.config.SaveAsync().Wait(); } catch { }
            var c = Config;
            Note("loaded: " + (c.ExplosionEnabled ? "explosion after " + Countdown.Text(c.MinutesUntilExplosion * 60.0) + " without cooling water, radius " + c.ExplosionRadius : "explosion off, warnings only") +
                 "; Discord: " + (string.IsNullOrWhiteSpace(c.DiscordChannels) ? "off" : c.DiscordChannels + (DiscordBridge.Installed ? "" : " (DiscordLink not found)")));
        }

        public static void Note(string text) => Log.WriteLine(Localizer.DoStr("[ReactorSafety] " + text));
    }

    // ---------------------------------------------------------------- countdown (no Eco API, can be tested on its own)
    public class Countdown
    {
        public enum Result { Nothing, Warn, LastMinute, Safe, Explode }

        const double StartGrace = 120; // after a server start pipes and grids need time: judge nothing yet
        const double StopGrace = 30;   // "switched off" must last this long before the countdown is cancelled
        const double MaxStep = 10;     // a pause of the server does not eat the remaining time

        double sinceStart, offFor, sinceLast;
        public bool WasRunning, Announced;
        public double Missing;

        // Settings are passed every step, so a change in the server GUI works right away.
        public Result Step(double passed, bool operating, bool switchedOn, bool waterMissing, double limit, double firstWarning, IReadOnlyList<double> milestones, bool explode)
        {
            passed = Math.Min(MaxStep, Math.Max(0, passed));
            this.sinceStart += passed;
            if (this.sinceStart < StartGrace) return Result.Nothing;

            if (operating) { this.WasRunning = true; this.offFor = 0; return this.Cancel(); }
            if (!switchedOn)
            {
                this.offFor += passed;
                if (this.offFor < StopGrace) return Result.Nothing;
                this.WasRunning = false; // a reactor that is off cannot explode
                return this.Cancel();
            }
            this.offFor = 0;
            if (!this.WasRunning || !waterMissing) return this.Cancel();

            double before = limit - this.Missing;
            this.Missing += passed;
            double left = limit - this.Missing;
            if (explode && left <= 0) return Result.Explode;
            if (!this.Announced)
            {
                if (this.Missing < Math.Min(firstWarning, limit / 2)) return Result.Nothing;
                this.Announced = true;
                return Result.Warn;
            }
            if (!explode) return Result.Nothing;
            foreach (var m in milestones) if (before > m && left <= m) return Result.Warn;
            this.sinceLast += passed;
            if (left <= 60 && this.sinceLast >= 10) { this.sinceLast = 0; return Result.LastMinute; }
            return Result.Nothing;
        }

        Result Cancel()
        {
            bool told = this.Announced;
            this.Missing = 0; this.Announced = false; this.sinceLast = 0;
            return told ? Result.Safe : Result.Nothing;
        }

        public static string Text(double seconds)
        {
            seconds = Math.Max(0, seconds);
            if (seconds >= 5400) return Math.Round(seconds / 3600, seconds < 36000 ? 1 : 0).ToString(CultureInfo.InvariantCulture) + " hours";
            if (seconds >= 90) return Math.Round(seconds / 60) + " minutes";
            return Math.Ceiling(seconds) + " seconds";
        }

        public static List<double> Milestones(string minutes)
        {
            var list = new List<double>();
            foreach (var part in (minutes ?? "").Split(new[] { ',', ';' }))
                if (double.TryParse(part.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var m) && m > 0) list.Add(m * 60);
            return list;
        }
    }

    // ---------------------------------------------------------------- the reactor component
    [Serialized]
    [NoIcon]
    public class ReactorSafetyComponent : ReactorMeltdownComponent
    {
        static readonly HashSet<ReactorSafetyComponent> All = new();
        public static int Count { get { lock (All) return All.Count; } }
        public static int InDanger { get { lock (All) return All.Count(c => c.countdown != null && c.countdown.Announced); } }
        public static List<ReactorSafetyComponent> Snapshot() { lock (All) return All.ToList(); }
        public static void ApplyAll() { foreach (var c in Snapshot()) c.ApplyExplosionConfig(); }

        [Serialized] public bool SavedWasRunning { get; set; }
        [Serialized] public double SavedMissingSeconds { get; set; }
        [Serialized] public bool SavedAnnounced { get; set; }

        Countdown countdown;
        StatusElement status;
        double lastTick = -1, lastSave, lastStatus;
        bool exploding;

        static ReactorSafetyConfig C => ReactorSafetyPlugin.Config;
        static double Limit => Math.Max(5, C.MinutesUntilExplosion * 60.0);
        static int Radius => Math.Clamp(C.ExplosionRadius, 1, 40);

        public override void Initialize()
        {
            base.Initialize();
            this.ApplyExplosionConfig();
            lock (All) All.Add(this);
        }

        public override void PostInitialize()
        {
            base.PostInitialize();
            this.status = this.Parent.GetComponent<StatusComponent>()?.CreateStatusElement();
            this.UpdateStatus();
        }

        public override void Destroy()
        {
            lock (All) All.Remove(this);
            base.Destroy();
        }

        void ApplyExplosionConfig() => this.Initialize(new ExplosionConfig()
        {
            ExplosionRadius = Radius,
            CraterRadius = Math.Clamp(C.CraterRadius, 0, Radius),
            FuseTime = 10f, // only for lighting it by hand, which is switched off
            PollutionTons = Math.Max(0, C.PollutionTons),
            CaloriesBurn = Math.Max(0, C.PlayerDamageCalories),
            BlockFallConfig = new BlockFallConfig() { Enabled = true, BlockFilter = BlockFallProcessType.All, IterationsMax = 50 },
        }, canUseManually: false);

        /// <summary>Replaces the 10 second timer of the Nuclear Mod (its Tick is not called on purpose).</summary>
        public override void Tick()
        {
            if (this.exploding || this.Parent == null || this.Parent.IsDestroyed) return;
            var water = this.Parent.GetComponent<LiquidConverterComponent>()?.In;
            if (water == null) return;

            double now = TimeUtil.Seconds;
            this.countdown ??= new Countdown { WasRunning = this.SavedWasRunning, Missing = this.SavedMissingSeconds, Announced = this.SavedAnnounced };
            double passed = this.lastTick < 0 ? 0 : now - this.lastTick;
            this.lastTick = now;

            // Switched on = everything the reactor needs is fine, except the water.
            bool switchedOn = this.Parent.Components.Where(c => c != water && c != this).All(c => c.Enabled);
            bool waterMissing = !water.Enabled || (!water.Operating && !water.OutputBlocked);
            var result = this.countdown.Step(passed, this.Parent.Operating, switchedOn, waterMissing, Limit, C.FirstWarningAfterSeconds, Countdown.Milestones(C.WarnAtMinutesLeft), C.ExplosionEnabled);
            this.Save(now);
            this.Handle(result);
            if (result != Countdown.Result.Nothing || now - this.lastStatus >= 30) { this.lastStatus = now; this.UpdateStatus(); }
        }

        void Save(double now)
        {
            bool changed = this.SavedWasRunning != this.countdown.WasRunning || this.SavedAnnounced != this.countdown.Announced;
            bool timeMoved = this.SavedMissingSeconds != this.countdown.Missing && (now - this.lastSave >= 60 || this.countdown.Missing == 0);
            if (!changed && !timeMoved) return;
            this.SavedWasRunning = this.countdown.WasRunning;
            this.SavedMissingSeconds = this.countdown.Missing;
            this.SavedAnnounced = this.countdown.Announced;
            this.lastSave = now;
            this.Parent.SetDirty();
        }

        double Left => Math.Max(0, Limit - (this.countdown?.Missing ?? this.SavedMissingSeconds));
        string Where { get { var p = this.Parent.Position3i; return p.X + ", " + p.Z; } }

        void Handle(Countdown.Result result)
        {
            string left = Countdown.Text(this.Left);
            switch (result)
            {
                case Countdown.Result.Warn when C.ExplosionEnabled:
                    long at = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (long)this.Left;
                    this.Tell($"DANGER: the nuclear reactor at {this.Where} has no cooling water! It explodes in {left} unless it is switched off or the water is restored.", true);
                    DiscordBridge.Post($"☢️ **Reactor warning**\nThe nuclear reactor at **{this.Where}** is switched on but gets no cooling water. If nobody steps in it explodes <t:{at}:R> (around <t:{at}:f>)" +
                                       $" and {(C.DestroyObjects ? "destroys everything" : "breaks the blocks")} within {Radius} blocks.\n**What to do:** switch the reactor off or restore the water. Can't reach it? Warn the owner or an admin.", true);
                    break;
                case Countdown.Result.Warn:
                    this.Tell($"The nuclear reactor at {this.Where} has no cooling water. Switch it off or restore the water.", true);
                    DiscordBridge.Post($"☢️ **Reactor warning**\nThe nuclear reactor at **{this.Where}** is switched on but gets no cooling water.", true);
                    break;
                case Countdown.Result.LastMinute:
                    this.Tell($"DANGER: the nuclear reactor at {this.Where} explodes in {left}! Switch it off or get away.", false);
                    break;
                case Countdown.Result.Safe:
                    this.Tell($"The nuclear reactor at {this.Where} is safe again.", true);
                    DiscordBridge.Post($"✅ **Reactor safe again**\nThe nuclear reactor at **{this.Where}** has been switched off or has cooling water again.", false);
                    break;
                case Countdown.Result.Explode:
                    this.exploding = true;
                    Task.Run(this.Explode); // outside the tick of the components
                    break;
            }
        }

        void UpdateStatus()
        {
            if (this.status == null) return;
            bool danger = this.countdown != null && this.countdown.Missing > 0;
            this.status.SetStatusMessage(!danger, Localizer.DoStr(
                danger ? "No cooling water!" + (C.ExplosionEnabled ? " Explodes in " + Countdown.Text(this.Left) + ". Switch the reactor off or restore the water." : "")
                : C.ExplosionEnabled ? "Cooling guard: explodes after " + Countdown.Text(Limit) + " without cooling water." : "Cooling guard: warns when the cooling water stops."));
        }

        public string Describe() => "Reactor at " + this.Where + ": " +
            (this.countdown != null && this.countdown.Missing > 0 ? "NO COOLING WATER" + (C.ExplosionEnabled ? ", explodes in " + Countdown.Text(this.Left) : "") : this.Parent.Operating ? "running, cooling water OK" : "not running");

        Vector3 Center => MiddleOf(this.Parent);

        static Vector3 MiddleOf(WorldObject obj)
        {
            var cells = obj.WorldOccupancy;
            if (cells == null || cells.Count == 0) return obj.Position3i;
            var sum = Vector3.Zero;
            foreach (var cell in cells) sum += (Vector3)cell;
            return sum / cells.Count;
        }

        void Tell(string text, bool important)
        {
            ReactorSafetyPlugin.Note(text);
            var message = Localizer.DoStr(text);
            var center = this.Center;
            var owner = this.Parent.Creator;
            foreach (var user in UserManager.Users.Where(u => u.IsOnline && u.Player != null).ToList())
            {
                bool near = user == owner || Vector3.Distance(user.Position, center) <= C.PopupRange;
                if (near) user.Player.Error(message);
                if (near || (important && C.WarnEveryoneInChat)) user.MsgLocStr(text);
            }
        }

        // ---------- explosion ----------
        protected override IEnumerable<Vector3i> GetExplosionArea() => Vector3i.XYZIterInSphere(this.Center.Round(), Radius).Where(p => p.y > 0);

        void Explode()
        {
            try
            {
                var reactor = this.Parent;
                if (reactor == null || reactor.IsDestroyed) return;
                var center = this.Center;
                var creator = reactor.Creator;
                this.Tell($"The nuclear reactor at {this.Where} EXPLODED!", true);
                DiscordBridge.Post($"💥 **Reactor exploded**\nThe nuclear reactor at **{this.Where}** exploded after {Countdown.Text(Limit)} without cooling water. Check your buildings nearby.", true);

                // Pick the objects before the blocks move.
                var objects = !C.DestroyObjects ? new List<WorldObject>() : NetObjectManager.Default.GetObjectsWithin(center, Radius + 3).OfType<WorldObject>()
                    .Where(o => o != reactor && !o.IsDestroyed && o.CreatingItem != null && !(o is IClaimStakeObject) && !o.HasComponent<BoundaryMarkerComponent>())
                    .Where(o => Vector3.Distance(MiddleOf(o), center) <= Radius).ToList();

                this.ProcessExplosion(this.GetExplosionArea().ToList()); // Eco's own explosion of blocks, as with dynamite
                TurnIntoGarbage(this, objects);

                foreach (var user in UserManager.Users.Where(u => u.IsOnline && u.Player != null).ToList())
                {
                    float distance = Vector3.Distance(user.Position, center);
                    if (distance > Radius || C.PlayerDamageCalories <= 0) continue;
                    user.Stomach.BurnCalories((1f - distance / Radius) * C.PlayerDamageCalories, true);
                }
                if (C.PollutionTons > 0) Singleton<WorldLayerManager>.Obj.ClimateSim.AddAirPollutionTons(center.Round(), C.PollutionTons);
                reactor.Destroy();
                ShowBlast(this, center, creator);
                ReactorSafetyPlugin.Note("explosion done: radius " + Radius + ", " + objects.Count + " object(s) destroyed.");
            }
            catch (Exception e) { Log.WriteException(e); }
        }

        /// <summary>Eco's private routine that dynamite uses: the object and its contents become garbage. Falls back to removing the objects.</summary>
        static void TurnIntoGarbage(ReactorSafetyComponent self, List<WorldObject> objects)
        {
            if (objects.Count == 0) return;
            var routine = typeof(ExplosionComponent).GetMethod("GarbagifyWorldObjects", BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(List<WorldObject>) }, null);
            if (routine != null)
            {
                try { routine.Invoke(self, new object[] { objects }); return; }
                catch (Exception e) { Log.WriteException(e); }
            }
            foreach (var obj in objects) if (!obj.IsDestroyed) obj.Destroy();
        }

        /// <summary>The flash and sound come from the Nuclear Mod itself (its private method PlayBlastEffect). Missing in another version = no flash, nothing else.</summary>
        static void ShowBlast(ReactorSafetyComponent self, Vector3 center, User creator)
        {
            try
            {
                typeof(ReactorMeltdownComponent).GetMethod("PlayBlastEffect", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(self, new object[] { center, creator });
            }
            catch (Exception e) { ReactorSafetyPlugin.Note("no blast effect: " + e.Message); }
        }
    }

    // ---------------------------------------------------------------- Discord through DiscordLink (found by name, so it is optional)
    public static class DiscordBridge
    {
        static Type FindType() => AppDomain.CurrentDomain.GetAssemblies().Select(a => { try { return a.GetType("Eco.Plugins.DiscordLink.DiscordLink", false); } catch { return null; } }).FirstOrDefault(t => t != null);
        public static bool Installed => FindType() != null;

        public static List<string> Channels() => (ReactorSafetyPlugin.Config.DiscordChannels ?? "").Split(',').Select(s => s.Trim().TrimStart('#')).Where(s => s.Length > 0).ToList();

        public static void Post(string text, bool mention)
        {
            var tag = ReactorSafetyPlugin.Config.DiscordMention?.Trim();
            if (mention && !string.IsNullOrEmpty(tag)) text = tag + " " + text;
            foreach (var channel in Channels()) _ = Task.Run(() => Deliver(channel, text));
        }

        /// <summary>Tries for 15 minutes, because DiscordLink may still be connecting (server start, Discord outage).</summary>
        static async Task Deliver(string channel, string text)
        {
            string problem = "";
            for (int attempt = 0; attempt < 15; attempt++)
            {
                if (attempt > 0) await Task.Delay(TimeSpan.FromMinutes(1));
                problem = await Send(channel, text);
                if (problem == null) { ReactorSafetyPlugin.Note("Discord message sent to " + channel + "."); return; }
            }
            ReactorSafetyPlugin.Note("Discord message to " + channel + " NOT sent: " + problem);
        }

        /// <summary>null = sent, otherwise the reason.</summary>
        public static async Task<string> Send(string channel, string text)
        {
            try
            {
                var type = FindType();
                if (type == null) return "DiscordLink is not installed";
                var plugin = type.GetProperty("Obj", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
                var client = plugin == null ? null : type.GetProperty("Client")?.GetValue(plugin);
                if (client == null) return "DiscordLink is not running";
                var clientType = client.GetType();
                if (clientType.GetProperty("IsConnected")?.GetValue(client) is bool connected && !connected) return "DiscordLink is not connected to Discord";
                var find = clientType.GetMethod("GetChannelByNameOrId", new[] { typeof(string) });
                var send = clientType.GetMethods().FirstOrDefault(m => m.Name == "SendMessageAsync" && m.GetParameters().Length == 3 && m.GetParameters()[1].ParameterType == typeof(string));
                if (find == null || send == null) return "this DiscordLink version works differently (add-on update needed)";
                var target = find.Invoke(client, new object[] { channel });
                if (target == null) return "channel not found";
                if (!(send.Invoke(client, new object[] { target, text, null }) is Task task)) return "DiscordLink gave no answer";
                await task;
                var sent = task.GetType().GetProperty("Result")?.GetValue(task) as System.Collections.IEnumerable;
                if (sent == null) return "the bot may not post in this channel";
                foreach (var _ in sent) return null;
                return "Discord refused the message (see the DiscordLink log)";
            }
            catch (Exception e) { return (e.InnerException ?? e).Message; }
        }
    }

    // ---------------------------------------------------------------- commands
    [ChatCommandHandler]
    public static class ReactorSafetyCommands
    {
        [ChatCommand("Shows every nuclear reactor and whether it has cooling water.", ChatAuthorizationLevel.User)]
        public static void ReactorSafety(User user)
        {
            var list = ReactorSafetyComponent.Snapshot();
            user.MsgLocStr(list.Count == 0 ? "There is no nuclear reactor in this world." : string.Join("\n", list.Select(r => r.Describe())));
        }

        [ChatCommand("Sends a test warning to the Discord channels of Reactor Safety and tells you if it arrived.", ChatAuthorizationLevel.Admin)]
        public static void ReactorSafetyTest(User user)
        {
            var channels = DiscordBridge.Channels();
            if (channels.Count == 0) { user.MsgLocStr("No Discord channel set (Configs/ReactorSafety.eco, DiscordChannels)."); return; }
            foreach (var channel in channels)
                _ = Task.Run(async () =>
                {
                    var problem = await DiscordBridge.Send(channel, "☢️ Test of the reactor warnings. Nothing is wrong.");
                    user.MsgLocStr("Discord channel " + channel + ": " + (problem == null ? "test message sent." : "NOT sent, " + problem + "."));
                });
        }
    }
}

namespace Eco.Mods.TechTree
{
    using Eco.Gameplay.Objects;

    [RequireComponent(typeof(global::ReactorSafety.ReactorSafetyComponent))]
    public partial class ReactorNObject { }
}
