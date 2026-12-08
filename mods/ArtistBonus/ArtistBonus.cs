// Artist Bonus - Eco 0.14.2.1 server mod by JoranTibor (Liberiania). Version 1.0.1.
// Made for and first run on the Liberiania server (https://discord.gg/sQHU6FVXKV).
//
// Vanilla Eco halves the value of every further painting by the same artist on a property
// (DiminishingMultiplierAcrossFullProperty 0.5). That punishes museums and galleries that collect one artist.
// This mod:
//  1. removes that same-artist penalty (factor 1 for every item that has one), and
//  2. rewards variety instead: every painting in a room is worth +10% per extra different artist in that room,
//     up to +50% (from 6 artists). A painting added to a room can never make the room worth less.
// The bonus shows in the room's value list ("Artwork Value (+20% for 3 different artists in this room)").
//
// Files: this file plus Mods/UserCode/Items/PictureFrame.override.cs (a copy of the vanilla 0.14.2.1 file with two
// lines changed). That override conflicts with any other mod that overrides Items/PictureFrame.cs.
// Settings: Configs/ArtistBonus.eco (created on first start; restart to apply). Uses Eco's own PluginConfig, because
// the Eco mod compiler does not reference System.Text.Json (1.0.0 failed to compile on servers because of that).
// Credits: PictureFrame.cs and the art value rules are by Strange Loop Games (Eco). Room lookup follows vanilla RoomData.
namespace ArtistBonus
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Culture.CultureItems;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Rooms;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Utils;

    public class ArtistBonusSettings
    {
        /// <summary>Bonus per extra different artist in a room (0.10 = +10%).</summary>
        public float BonusPerExtraArtist { get; set; } = 0.10f;
        /// <summary>Highest total bonus (0.50 = +50%).</summary>
        public float MaxBonus { get; set; } = 0.50f;
        /// <summary>true = remove vanilla's same-artist penalty across a property (0.5 -> 1).</summary>
        public bool RemoveSameArtistPenalty { get; set; } = true;
    }

    public class ArtistBonusPlugin : IModInit
    {
        const string ConfigName = "ArtistBonus";
        static PluginConfig<ArtistBonusSettings> config;

        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "ArtistBonus",
            ModDisplayName = "Artist Bonus",
            ModDescription = "No more penalty for paintings by the same artist; instead a bonus per different artist in a room (+10% each, max +50%).",
        };

        public static void PostInitialize()
        {
            try
            {
                bool existed = File.Exists(Path.Combine("Configs", ConfigName + ".eco"));
                config = new PluginConfig<ArtistBonusSettings>(ConfigName);
                ArtistBonusLogic.Settings = config.Config ?? new ArtistBonusSettings();
                if (!existed) config.SaveAsync().Wait();
            }
            catch (Exception e)
            {
                ArtistBonusLogic.Settings = new ArtistBonusSettings();
                Log.WriteLine(Localizer.DoStr("[ArtistBonus] Could not read settings, using defaults: " + e.Message));
            }

            int reset = 0;
            if (ArtistBonusLogic.Settings.RemoveSameArtistPenalty)
            {
                try
                {
                    var pAcross = typeof(HomeFurnishingValue).GetProperty("DiminishingMultiplierAcrossFullProperty");
                    foreach (var item in Item.AllItemsIncludingHidden)
                    {
                        var hv = (item as WorldObjectItem)?.HomeValue;
                        if (hv == null || hv.DiminishingMultiplierAcrossFullProperty == 1f) continue;
                        pAcross.SetValue(hv, 1f);
                        reset++;
                    }
                }
                catch (Exception e) { Log.WriteLine(Localizer.DoStr("[ArtistBonus] Removing the same-artist penalty failed: " + e.Message)); }
            }
            var s = ArtistBonusLogic.Settings;
            Log.WriteLine(Localizer.DoStr($"[ArtistBonus] Active: +{Math.Round(s.BonusPerExtraArtist * 100)}% per extra artist, max +{Math.Round(s.MaxBonus * 100)}%; same-artist penalty removed on {reset} items."));
        }
    }

    /// <summary>Called from PictureFrame.override.cs.</summary>
    public static class ArtistBonusLogic
    {
        internal static ArtistBonusSettings Settings = new();
        static readonly ConditionalWeakTable<WorldObject, StrongBox<int>> roomCache = new();

        public static float Multiplier(WorldObject frame, out int artists)
        {
            artists = 0;
            try
            {
                var room = FindRoom(frame);
                if (room?.RoomStats == null) return 1f;
                artists = room.RoomStats.ContainedWorldObjects
                    .OfType<PictureFrameObject>()
                    .Select(f => f.GetComponent<PictureFrameComponent>())
                    .Where(c => c != null && c.HasPicture && c.CalcArtValue > 0f && c.CurrentTex?.Creator != null)
                    .Select(c => c.CurrentTex.Creator)
                    .Distinct()
                    .Count();
                if (artists <= 1) return 1f;
                return 1f + Math.Max(0f, Math.Min(Settings.MaxBonus, Settings.BonusPerExtraArtist * (artists - 1)));
            }
            catch { return 1f; }
        }

        public static LocString Title(WorldObject frame, LocString baseTitle)
        {
            var mult = Multiplier(frame, out var artists);
            if (mult <= 1f) return baseTitle;
            return Localizer.Do($"{baseTitle} (+{Math.Round((mult - 1f) * 100f)}% for {artists} different artists in this room)");
        }

        static Room FindRoom(WorldObject frame)
        {
            var rd = Singleton<RoomData>.Obj;
            if (rd == null) return null;
            Room room = null;
            try { room = rd.GetEnclosedRoomForWorldObject(frame); } catch { }
            if (room != null) return room;
            if (roomCache.TryGetValue(frame, out var box))
            {
                var cached = rd.GetRoomById(box.Value);
                if (cached?.RoomStats != null && cached.RoomStats.ContainedWorldObjects.Contains(frame)) return cached;
            }
            foreach (var r in rd.Rooms)
            {
                if (r?.RoomStats != null && r.RoomStats.ContainedWorldObjects.Contains(frame))
                {
                    roomCache.AddOrUpdate(frame, new StrongBox<int>(r.Id));
                    return r;
                }
            }
            return null;
        }
    }
}
