// Artist Bonus 2.0.0 (Eco 0.14.3) by JoranTibor (Liberiania [Sv Liber], https://discord.gg/sQHU6FVXKV)
// https://mod.io/g/eco/m/artist-bonus - open source: https://github.com/JoranTibor/liberiania-mods
//
// A small culture reward for showing each other's art. For every picture that hangs in a picture frame on a deed
// of SOMEONE ELSE than its maker:
//   1. the artist gets a little reputation per property (deed) of another player that shows their work (capped);
//   2. the picture itself gets a little reputation, so it is worth slightly more in that room;
//   3. the deed gets a little reputation per other artist it shows (capped), which counts as architecture.
// The bonus follows the world: take the picture down and the bonus is gone at the next check (hourly and at start).
//
// How: Eco 0.14.3 calculates culture in compiled game code, so nothing is replaced or patched. The mod only gives
// "game" reputation through Eco's own bonus giver (the one behind "Speaking Well of Others Bonus"). Eco turns that kind
// of reputation into culture with Settlements.eco CultureReputationBonusShare (default 1/3). Nothing new is written to
// the world save, so the mod can be removed at any time: run /artistbonus remove first to take the bonuses back (it then stays off
// until the next server start), stop the server and delete the mod.
//
// Settings: Configs/ArtistBonus.eco (created on first start). State: Configs/ArtistBonus.state.txt (do not delete).
// Commands: /artistbonus (your own bonus), /artistbonus refresh and /artistbonus remove (admins).
//
// Credits: idea by JoranTibor; uses the vanilla reputation, culture and picture frame systems of Eco by Strange Loop
// Games. Works next to Artist Self Rating (idea: Carkorak). Support: https://ko-fi.com/jorantibor (voluntary).
//
// Changelog
// 2.0.0 (21-12-2026): new for Eco 0.14.3: three small bonuses through game reputation (artist, picture, deed).
// 1.1.0 (12-2026): empty version, the 1.0.x override of PictureFrame.cs was not compatible with 14.3 culture.
namespace ArtistBonus
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Systems;
    using Eco.Core.Utils;
    using Eco.Gameplay.Culture.CultureItems;
    using Eco.Gameplay.Economy.Reputation;
    using Eco.Gameplay.Economy.Reputation.Internal;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Gameplay.Systems.UserTextures;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class ArtistBonusSettings
    {
        /// <summary> Master switch. Off = all bonuses are taken back at the next check. </summary>
        public bool Enabled { get; set; } = true;
        /// <summary> Reputation for the artist per deed of another player that shows their work. 0 = off. </summary>
        public float ArtistPointsPerDeed { get; set; } = 1f;
        /// <summary> Maximum number of deeds counted for one artist. </summary>
        public int ArtistMaxDeeds { get; set; } = 5;
        /// <summary> Reputation for a picture that hangs on a deed of another player. 0 = off. </summary>
        public float PicturePoints { get; set; } = 1f;
        /// <summary> Reputation for a deed per other artist whose work it shows. 0 = off. </summary>
        public float DeedPointsPerArtist { get; set; } = 1f;
        /// <summary> Maximum number of other artists counted for one deed. </summary>
        public int DeedMaxArtists { get; set; } = 5;
        /// <summary> Minutes between two checks of all picture frames. </summary>
        public int CheckIntervalMinutes { get; set; } = 60;
    }

    /// <summary>Registration for Strange Loop Games' Registered Mods programme. Kept apart from the plugin: Eco calls the methods of an IModInit class as static.</summary>
    public class ArtistBonusMod : IModInit
    {
        public static ModRegistration Register() => new()
        {
            ModName = "ArtistBonus",
            ModDescription = "Small culture bonus for showing each other's art: for the artist, the picture and the property, through Eco's own reputation.",
            ModDisplayName = "Artist Bonus",
        };
    }

    public class ArtistBonusPlugin : IModKitPlugin, IInitializablePlugin
    {
        public const string Version = "2.0.0";
        const string ConfigName = "ArtistBonus";
        const string StateFile = "Configs/ArtistBonus.state.txt"; // kind <tab> id <tab> points given by this mod
        const string Note = "Artist Bonus (mod): art shown on another player's property";
        static readonly object Sync = new();
        static Timer timer;
        static string status = "starting";
        static bool removed; // after /artistbonus remove: stay off until the next server start or /artistbonus refresh
        public static ArtistBonusSettings Settings { get; private set; } = new();

        public string GetStatus() => status;
        public string GetCategory() => "Mods";

        public void Initialize(TimedTask timer_)
        {
            try
            {
                bool existed = File.Exists(Path.Combine("Configs", ConfigName + ".eco"));
                var config = new PluginConfig<ArtistBonusSettings>(ConfigName);
                Settings = config.Config ?? new ArtistBonusSettings();
                if (!existed) config.SaveAsync().Wait();
            }
            catch (Exception e) { Say("could not read settings, using defaults: " + e.Message); Settings = new ArtistBonusSettings(); }

            var every = TimeSpan.FromMinutes(Math.Max(5, Settings.CheckIntervalMinutes));
            timer = new Timer(_ => { try { Refresh(false, true); } catch (Exception e) { Say("check failed: " + e); } }, null, TimeSpan.FromMinutes(2), every);
            Say($"{Version} loaded: artist +{Settings.ArtistPointsPerDeed:0.##}/deed (max {Settings.ArtistMaxDeeds}), picture +{Settings.PicturePoints:0.##}, deed +{Settings.DeedPointsPerArtist:0.##}/artist (max {Settings.DeedMaxArtists}), check every {every.TotalMinutes:0} min" + (Settings.Enabled ? "" : " (DISABLED)"));
        }

        static void Say(string text) => Log.WriteLine(Localizer.DoStr("[ArtistBonus] " + text));

        /// <summary> Eco's own bonus giver. It lives in the world save already, so this mod adds nothing new to it. </summary>
        static IGivesReputation GameGiver()
        {
            var manager = ReputationManager.Obj;
            var prop = manager.GetType().GetProperties(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                .FirstOrDefault(p => p.PropertyType == typeof(SpeaksWellOfOthersReputationGiver));
            return prop?.GetValue(manager) as IGivesReputation;
        }

        static Dictionary<string, float> ReadState()
        {
            var state = new Dictionary<string, float>();
            if (!File.Exists(StateFile)) return state;
            foreach (var line in File.ReadAllLines(StateFile))
            {
                var p = line.Split('\t');
                if (p.Length == 3 && float.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) state[p[0] + "\t" + p[1]] = v;
            }
            return state;
        }

        static void WriteState(Dictionary<string, float> state)
        {
            var tmp = StateFile + ".tmp";
            File.WriteAllLines(tmp, state.Where(kv => kv.Value != 0f).OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => kv.Key + "\t" + kv.Value.ToString("R", CultureInfo.InvariantCulture)));
            File.Move(tmp, StateFile, true);
        }

        static IHasReputation Resolve(string key)
        {
            var p = key.Split('\t');
            if (!int.TryParse(p[1], out var id)) return null;
            switch (p[0])
            {
                case "U": return UserManager.Users.FirstOrDefault(u => u.Id == id);
                case "T": return UniversalIDs.GetOrNull<UserTexture>(id);
                case "D": return PropertyManager.GetDeed(id);
                default: return null;
            }
        }

        /// <summary> Counts the frames and brings every bonus to what the world shows now. removeAll = take everything back. </summary>
        public static string Refresh(bool removeAll, bool fromTimer = false)
        {
            lock (Sync)
            {
                var s = Settings;
                if (fromTimer && removed) return status;
                removed = removeAll;
                var giver = GameGiver();
                if (giver == null) { status = "Eco's bonus giver not found (other Eco version?), nothing done"; Say(status); return status; }

                // What the world shows: pictures in frames on a deed whose owners do not include the maker.
                var deedsPerArtist = new Dictionary<User, HashSet<int>>();
                var artistsPerDeed = new Dictionary<Deed, HashSet<User>>();
                var pictures = new HashSet<UserTexture>();
                int frames = 0;
                if (!removeAll && s.Enabled)
                {
                    foreach (var obj in ServiceHolder<IWorldObjectManager>.Obj.All)
                    {
                        if (obj == null || obj.IsDestroyed) continue;
                        var tex = obj.GetComponent<PictureFrameComponent>()?.CurrentTex;
                        var artist = tex?.Creator;
                        if (artist == null) continue;
                        var deed = PropertyManager.GetDeedWorldPos(obj.Position3i.XZ);
                        var owners = deed?.Owners;
                        if (owners == null || owners.ContainsUser(artist)) continue;
                        frames++;
                        pictures.Add(tex);
                        if (!deedsPerArtist.TryGetValue(artist, out var d)) deedsPerArtist[artist] = d = new HashSet<int>();
                        d.Add(deed.Id);
                        if (!artistsPerDeed.TryGetValue(deed, out var a)) artistsPerDeed[deed] = a = new HashSet<User>();
                        a.Add(artist);
                    }
                }

                var wanted = new Dictionary<string, (IHasReputation target, float points)>();
                if (s.ArtistPointsPerDeed > 0f)
                    foreach (var kv in deedsPerArtist) wanted["U\t" + kv.Key.Id] = (kv.Key, s.ArtistPointsPerDeed * Math.Min(kv.Value.Count, Math.Max(0, s.ArtistMaxDeeds)));
                if (s.PicturePoints > 0f)
                    foreach (var tex in pictures) wanted["T\t" + tex.Id] = (tex, s.PicturePoints);
                if (s.DeedPointsPerArtist > 0f)
                    foreach (var kv in artistsPerDeed) wanted["D\t" + kv.Key.Id] = (kv.Key, s.DeedPointsPerArtist * Math.Min(kv.Value.Count, Math.Max(0, s.DeedMaxArtists)));

                var state = ReadState();
                int changed = 0; float total = 0f;
                foreach (var key in state.Keys.Union(wanted.Keys).ToList())
                {
                    state.TryGetValue(key, out var given);
                    var target = wanted.TryGetValue(key, out var w) ? w.target : Resolve(key);
                    var want = wanted.ContainsKey(key) ? w.points : 0f;
                    if (target == null) { state.Remove(key); continue; } // picture, deed or player no longer exists
                    var delta = want - given;
                    if (Math.Abs(delta) > 0.0001f)
                    {
                        var rep = ReputationManager.Obj.GetReputation(target);
                        // Players can also hold Eco's own "speaking well of others" bonus on this giver: never go below zero and keep its text.
                        if (delta < 0f) delta = -Math.Min(-delta, Math.Max(0f, rep.GetRepFromSource(giver)));
                        var oldNote = rep.Relationships.TryGetValue(giver, out var rating) ? rating.Review : null;
                        rep.AdjustRelationship(giver, delta, target is User ? oldNote : Note, true);
                        changed++;
                    }
                    state[key] = want;
                    total += want;
                }
                WriteState(state);
                status = $"{frames} picture(s) on other players' deeds, {deedsPerArtist.Count} artist(s), {artistsPerDeed.Count} deed(s); {total:0.##} bonus points in total";
                if (changed > 0 || removeAll) Say((removeAll ? "all bonuses removed. " : "") + status + $" ({changed} changed)");
                return status;
            }
        }

        public static string Mine(User user)
        {
            lock (Sync)
            {
                var state = ReadState();
                state.TryGetValue("U\t" + user.Id, out var own);
                var s = Settings;
                return $"Artist Bonus: you get +{own:0.##} reputation because your art hangs on other players' properties "
                     + $"(+{s.ArtistPointsPerDeed:0.##} per property, max {s.ArtistMaxDeeds}). A picture of another artist on your property gives that picture +{s.PicturePoints:0.##} "
                     + $"and your deed +{s.DeedPointsPerArtist:0.##} per artist (max {s.DeedMaxArtists}). Checked every {Math.Max(5, s.CheckIntervalMinutes)} minutes.";
            }
        }
    }

    [ChatCommandHandler]
    public static class ArtistBonusCommands
    {
        [ChatCommand("Artist Bonus: shows your bonus. Admins: /artistbonus refresh, /artistbonus remove.", ChatAuthorizationLevel.User)]
        public static void ArtistBonus(User user, string action = "")
        {
            try
            {
                action = (action ?? "").Trim().ToLowerInvariant();
                if (action == "refresh" || action == "remove")
                {
                    if (!user.IsAdmin) { user.MsgLocStr("Only admins can do that."); return; }
                    user.MsgLocStr("Artist Bonus: " + ArtistBonusPlugin.Refresh(action == "remove"));
                    return;
                }
                user.MsgLocStr(ArtistBonusPlugin.Mine(user));
            }
            catch (Exception e)
            {
                user.MsgLocStr("Artist Bonus failed, please tell the server admin.");
                Log.WriteLine(Localizer.DoStr("[ArtistBonus] Error: " + e));
            }
        }
    }
}
