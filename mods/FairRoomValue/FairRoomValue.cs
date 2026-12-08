// Fair Room Value - Eco 0.14.2.1 server mod by JoranTibor (Liberiania). Version 1.0.1.
// Made for and first run on the Liberiania server (https://discord.gg/sQHU6FVXKV).
//
// The problem (vanilla Eco 0.14.2): inside a room, the 2nd, 3rd ... item of the same room category + room limit
// (TypeForRoomLimit) counts for BaseValue x dim^n, sorted by value, where every item uses ITS OWN diminishing factor
// (DiminishingReturnMultiplier). When items in one group have different factors (common with modded furniture, and
// even between some vanilla items), placing one more item can LOWER the room's value.
// The fix: at server start, every group (category + room limit) gets one shared factor. By default the highest factor
// found in that group, so no existing room loses value and adding furniture can never make a room worth less.
// Works for every item that has a home value: vanilla, source mods and compiled (DLL) mods alike. BaseValue, category
// and room limit are not changed (unless you add a BaseValueOverride yourself).
//
// Settings: Configs/FairRoomValue.eco (created on first start; restart to apply). Uses Eco's own PluginConfig, because
// the Eco mod compiler does not reference System.Text.Json (1.0.0 failed to compile on servers because of that).
// Credits: room-value rules from Eco by Strange Loop Games (HomeFurnishingValue). No code of other mods is included.
namespace FairRoomValue
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class FairRoomValueSettings
    {
        /// <summary>false = the mod does nothing.</summary>
        public bool Enabled { get; set; } = true;
        /// <summary>"Highest" (default): no room ever loses value. "Lowest": stricter, existing rooms can lose value.</summary>
        public string AlignTo { get; set; } = "Highest";
        /// <summary>Item class names that keep their own factor, e.g. "TownBellItem".</summary>
        public List<string> ExcludedItems { get; set; } = new();
        /// <summary>Optional: give items a new BaseValue, e.g. { "TownFoundationItem": 15 }. Empty by default.</summary>
        public Dictionary<string, float> BaseValueOverrides { get; set; } = new();
        /// <summary>Write one log line per changed group.</summary>
        public bool LogEachGroup { get; set; } = true;
    }

    public class FairRoomValuePlugin : IModInit
    {
        const string ConfigName = "FairRoomValue";
        static PluginConfig<FairRoomValueSettings> config;
        internal static FairRoomValueSettings Settings = new();

        // Hidden placeholder items (cannot be obtained) and the empty picture frame do not take part.
        static readonly HashSet<string> Skip = new()
        {
            "BathroomItem", "BedroomItem", "KitchenroomItem", "LivingroomItem", "CultureItem", "IndustrialItem", "PictureFrameItem",
        };

        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "FairRoomValue",
            ModDisplayName = "Fair Room Value",
            ModDescription = "One diminishing-returns factor per room category and limit, so adding furniture can never lower a room's value. Works with modded furniture.",
        };

        public static void PostInitialize()
        {
            LoadSettings();
            if (!Settings.Enabled) { Log.WriteLine(Localizer.DoStr("[FairRoomValue] Disabled in settings.")); return; }
            ApplyBaseValueOverrides();
            AlignFactors();
        }

        static void LoadSettings()
        {
            try
            {
                bool existed = File.Exists(Path.Combine("Configs", ConfigName + ".eco"));
                config = new PluginConfig<FairRoomValueSettings>(ConfigName);
                Settings = config.Config ?? new FairRoomValueSettings();
                if (!existed) config.SaveAsync().Wait();
            }
            catch (Exception e)
            {
                Settings = new FairRoomValueSettings();
                Log.WriteLine(Localizer.DoStr("[FairRoomValue] Could not read settings, using defaults: " + e.Message));
            }
        }

        static void ApplyBaseValueOverrides()
        {
            if (Settings.BaseValueOverrides == null || Settings.BaseValueOverrides.Count == 0) return;
            int ok = 0, missing = 0;
            var pBase = typeof(HomeFurnishingValue).GetProperty("BaseValue");
            foreach (var kv in Settings.BaseValueOverrides)
            {
                try
                {
                    var hv = (Item.Get(kv.Key) as WorldObjectItem)?.HomeValue;
                    if (hv == null) { missing++; continue; }
                    pBase.SetValue(hv, kv.Value);
                    ok++;
                }
                catch (Exception e) { Log.WriteLine(Localizer.DoStr($"[FairRoomValue] Base value override {kv.Key} failed: {e.Message}")); }
            }
            Log.WriteLine(Localizer.DoStr($"[FairRoomValue] Base value overrides: {ok} applied, {missing} not found."));
        }

        static void AlignFactors()
        {
            int changed = 0, groupsChanged = 0;
            bool lowest = string.Equals(Settings.AlignTo, "Lowest", StringComparison.OrdinalIgnoreCase);
            var excluded = new HashSet<string>(Settings.ExcludedItems ?? new List<string>());
            try
            {
                var pDim = typeof(HomeFurnishingValue).GetProperty("DiminishingReturnMultiplier");
                var values = new List<(string Name, HomeFurnishingValue Hv)>();
                foreach (var item in Item.AllItemsIncludingHidden)
                {
                    var name = item.GetType().Name;
                    if (item is not WorldObjectItem woi || Skip.Contains(name) || excluded.Contains(name)) continue;
                    var hv = woi.HomeValue;
                    if (hv?.Category == null) continue;
                    values.Add((name, hv));
                }
                foreach (var group in values.GroupBy(v => v.Hv.Category.Name + "|" + v.Hv.TypeForRoomLimit.ToString()))
                {
                    float target = lowest ? group.Min(v => v.Hv.DiminishingReturnMultiplier) : group.Max(v => v.Hv.DiminishingReturnMultiplier);
                    var differ = group.Where(v => v.Hv.DiminishingReturnMultiplier != target).Select(v => v.Hv).Distinct().ToList();
                    if (differ.Count == 0) continue;
                    groupsChanged++;
                    foreach (var hv in differ) { pDim.SetValue(hv, target); changed++; }
                    if (Settings.LogEachGroup)
                        Log.WriteLine(Localizer.DoStr($"[FairRoomValue] {group.Key}: {differ.Count} items -> {target}"));
                }
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[FairRoomValue] Aligning failed: " + e.Message));
            }
            Log.WriteLine(Localizer.DoStr($"[FairRoomValue] Active ({(lowest ? "lowest" : "highest")} factor): {changed} items in {groupsChanged} groups aligned."));
        }
    }
}
