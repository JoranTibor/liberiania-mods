// Artist Self Rating 1.0.1 - by JoranTibor (Liberiania [Sv Liber], https://discord.gg/sQHU6FVXKV)
// Idea: Carkorak (mod.io comment on Artist Bonus, 27-10-2026): on small worlds there are too few players to rate
// paintings, so an artist should be able to rate their own work a little, e.g. 1 point per day.
//
// What it does: the chat command /rateownart gives +PointsPerDay reputation from the artist to their OWN artwork
// that hangs in the nearest picture frame (within SearchRadius metres). Once per real day per artist, and never more
// than MaxSelfRating in total per artwork. Other players' ratings work exactly as in vanilla.
// Settings: Configs/ArtistSelfRating.eco (created on first use).
//
// Credits: uses the vanilla reputation and picture frame systems of Eco by Strange Loop Games (no vanilla files replaced).
// Support: https://ko-fi.com/jorantibor (voluntary, never in-game advantages).
// Version 1.0.1 (29-10-2026): registered for Strange Loop Games' Registered Mods programme (no gameplay change).
namespace ArtistSelfRating
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Numerics;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Culture.CultureItems;
    using Eco.Gameplay.Economy.Reputation;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
    public class ArtistSelfRatingMod : IModInit
    {
        public static ModRegistration Register() => new()
        {
            ModName = "ArtistSelfRating",
            ModDisplayName = "Artist Self Rating",
            ModDescription = "Lets an artist give their own artwork a small rating (/rateownart, once per day, capped), for small worlds with few players.",
        };
    }

    public class ArtistSelfRatingSettings
    {
        /// <summary> Reputation an artist may give to one of their own artworks per use (once per real day). </summary>
        public float PointsPerDay { get; set; } = 1f;
        /// <summary> Maximum total self-rating per artwork. </summary>
        public float MaxSelfRating { get; set; } = 5f;
        /// <summary> Hours an artist has to wait between two uses. </summary>
        public double CooldownHours { get; set; } = 24;
        /// <summary> How close (metres) the player must stand to the picture frame. </summary>
        public float SearchRadius { get; set; } = 6f;
    }

    public static class ArtistSelfRating
    {
        const string ConfigName = "ArtistSelfRating";
        const string StateFile = "Configs/ArtistSelfRating.state.txt"; // artist name <tab> last use (UTC ticks)
        static readonly object Sync = new();
        static ArtistSelfRatingSettings settings;
        static Dictionary<string, long> lastUse;

        public static ArtistSelfRatingSettings Settings
        {
            get
            {
                if (settings != null) return settings;
                try
                {
                    bool existed = File.Exists(Path.Combine("Configs", ConfigName + ".eco"));
                    var config = new PluginConfig<ArtistSelfRatingSettings>(ConfigName);
                    settings = config.Config ?? new ArtistSelfRatingSettings();
                    if (!existed) config.SaveAsync().Wait();
                }
                catch (Exception e)
                {
                    Log.WriteLine(Localizer.DoStr("[ArtistSelfRating] Could not read settings, using defaults: " + e.Message));
                    settings = new ArtistSelfRatingSettings();
                }
                return settings;
            }
        }

        static Dictionary<string, long> LastUse
        {
            get
            {
                if (lastUse != null) return lastUse;
                lastUse = new Dictionary<string, long>();
                try
                {
                    if (File.Exists(StateFile))
                        foreach (var line in File.ReadAllLines(StateFile))
                        {
                            var parts = line.Split('\t');
                            if (parts.Length == 2 && long.TryParse(parts[1], out var ticks)) lastUse[parts[0]] = ticks;
                        }
                }
                catch (Exception e) { Log.WriteLine(Localizer.DoStr("[ArtistSelfRating] Could not read state: " + e.Message)); }
                return lastUse;
            }
        }

        static void SaveState()
        {
            try { File.WriteAllLines(StateFile, LastUse.Select(kv => kv.Key + "\t" + kv.Value)); }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[ArtistSelfRating] Could not save state: " + e.Message)); }
        }

        public static void RateOwnArt(User user)
        {
            var s = Settings;
            lock (Sync)
            {
                var now = DateTime.UtcNow;
                if (LastUse.TryGetValue(user.Name, out var ticks))
                {
                    var wait = new DateTime(ticks, DateTimeKind.Utc).AddHours(s.CooldownHours) - now;
                    if (wait > TimeSpan.Zero)
                    {
                        user.MsgLocStr($"You already rated your own artwork. You can do it again in {Math.Ceiling(wait.TotalHours)} hour(s).");
                        return;
                    }
                }

                // Nearest picture frame with a picture made by this player.
                var pos = user.Position;
                var frame = ServiceHolder<IWorldObjectManager>.Obj.All
                    .Where(o => o != null && !o.IsDestroyed)
                    .Select(o => (obj: o, comp: o.GetComponent<PictureFrameComponent>()))
                    .Where(x => x.comp != null && x.comp.CurrentTex != null && x.comp.CurrentTex.Creator == user)
                    .Select(x => (x.obj, x.comp, dist: Vector3.Distance(x.obj.Position, pos)))
                    .Where(x => x.dist <= s.SearchRadius)
                    .OrderBy(x => x.dist)
                    .FirstOrDefault();

                if (frame.obj == null)
                {
                    user.MsgLocStr($"Stand within {s.SearchRadius:0} m of a picture frame with one of YOUR artworks in it, then use /rateownart again.");
                    return;
                }

                var texture = frame.comp.CurrentTex;
                var reputation = ReputationManager.Obj.GetReputation(texture);
                var already = reputation.GetRepFromSource(user);
                var room = s.MaxSelfRating - already;
                if (room <= 0f)
                {
                    user.MsgLocStr($"This artwork already has the maximum self-rating ({s.MaxSelfRating:0.#}). Ask other players to rate it!");
                    return;
                }

                var points = Math.Min(s.PointsPerDay, room);
                var (given, _) = reputation.AdjustRelationship(user, points, "Artist self-rating (ArtistSelfRating mod)", false);
                if (given <= 0f)
                {
                    user.MsgLocStr("The game did not accept the rating right now (daily reputation limit?). Try again later.");
                    return;
                }

                LastUse[user.Name] = now.Ticks;
                SaveState();
                user.MsgLocStr($"You gave your own artwork +{given:0.##} rating ({already + given:0.##} of max {s.MaxSelfRating:0.#} from you).");
                Log.WriteLine(Localizer.DoStr($"[ArtistSelfRating] {user.Name} rated own artwork +{given:0.##} at {frame.obj.Position}."));
            }
        }
    }

    [ChatCommandHandler]
    public static class ArtistSelfRatingCommands
    {
        [ChatCommand("Give one of your own artworks (in the nearest picture frame) a small rating, once per day.", ChatAuthorizationLevel.User)]
        public static void RateOwnArt(User user)
        {
            try { ArtistSelfRating.RateOwnArt(user); }
            catch (Exception e)
            {
                user.MsgLocStr("Rating failed, please tell the server admin.");
                Log.WriteLine(Localizer.DoStr("[ArtistSelfRating] Error: " + e));
            }
        }
    }
}
