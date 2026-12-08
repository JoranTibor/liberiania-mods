// Market Stall Storage & Rules - add-on for MarketMod [14.0] by bushusuper (mod.io 5239183), Eco 0.14.2.1.
// Version 1.0.2 (28-10-2026): FIX - settings via Eco's PluginConfig (Configs/MarketStallAddon.eco); 1.0.0/1.0.1 used
// System.Text.Json, which the Eco mod compiler does not reference, so servers failed to start. Registered Mods added. Credits: MarketMod and its markets by bushusuper (https://mod.io/g/eco/m/marketmod); the own-storage
// idea follows the vanilla Wood Shop Cart and the store auth rule follows vanilla StoreObject.cs (Strange Loop Games).
// Requires MarketMod. Does not copy or replace any MarketMod file: it extends the market base classes through
// their partial classes and the ModsPostInitialize() hook they provide.
//
// What it adds to the 8 profession markets:
//  1. Own storage on every market (default 16 slots, max 3000 kg), like the Wood Shop Cart. The market keeps its
//     normal link to storage nearby, so it can also still sell from chests around it.
//  2. Each market only stores goods that fit its profession (configurable). An item fits when it has one of the
//     market's tags, or its type is listed, or it derives from a listed base type (FoodItem for the Chef), or it is
//     the main product of a recipe that needs a specialty of that profession (so items from other mods count too,
//     e.g. an Electrician specialty counts for the Engineer).
//  3. Food markets (Chef, Farmer, Hunter): goods in the market's own storage spoil 50% slower (configurable).
//  4. (1.0.1) MarketMod gives everyone consumer access to a market. With its own storage that let anyone take goods out,
//     so that is taken back; everyone can still look at the market (up to consumer level), open it and trade, like the
//     Wood Shop Cart. Prices, bank account, on/off and the storage stay with whoever has access through the deed.
// The Food Tuktuk is not changed (it already has its own storage).
//
// Settings: Configs/MarketStallAddon.eco (created on first start; restart to apply).
namespace MarketStallAddon
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Civics.Demographics;
    using Eco.Gameplay.Components.Auth;
    using Eco.Shared.Utils;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class MarketStallAddonSettings
    {
        public int SlotCount { get; set; } = 16;
        public double MaxWeightKg { get; set; } = 3000;
        public float FoodShelfLifeMultiplier { get; set; } = 1.5f;
        /// <summary>false = every market accepts every item in its own storage.</summary>
        public bool ProfessionRules { get; set; } = true;
    }

    public sealed class StallRule
    {
        public string Label;                                   // text in the message ("Carpenter goods")
        public string Profession;                              // profession skill name, e.g. "CarpenterSkill"
        public HashSet<string> Tags = new();
        public HashSet<string> Names = new();                  // exact type names, e.g. "ClayItem"
        public string[] NameSuffixes = Array.Empty<string>();  // e.g. "CarcassItem"
        public string[] BaseTypes = Array.Empty<string>();     // e.g. "FoodItem"
    }

    public class MarketStallAddonPlugin : IModInit
    {
        const string ConfigName = "MarketStallAddon";
        static PluginConfig<MarketStallAddonSettings> config;
        internal static MarketStallAddonSettings Settings = new();

        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "MarketStallAddon",
            ModDisplayName = "Market Stall Storage & Rules (MarketMod add-on)",
            ModDescription = "Add-on for bushusuper's MarketMod: own storage, profession rules and longer food shelf life for the eight markets.",
        };

        public static void PostInitialize()
        {
            try
            {
                bool existed = File.Exists(Path.Combine("Configs", ConfigName + ".eco"));
                config = new PluginConfig<MarketStallAddonSettings>(ConfigName);
                Settings = config.Config ?? new MarketStallAddonSettings();
                if (!existed) config.SaveAsync().Wait();
                Log.WriteLine(Localizer.DoStr($"[MarketStallAddon] Active: {Settings.SlotCount} slots, {Settings.MaxWeightKg} kg, food x{Settings.FoodShelfLifeMultiplier}, profession rules {(Settings.ProfessionRules ? "on" : "off")}."));
            }
            catch (Exception e)
            {
                Settings = new MarketStallAddonSettings();
                Log.WriteLine(Localizer.DoStr("[MarketStallAddon] Could not read settings, using defaults: " + e.Message));
            }
        }
    }

    public static class MarketStallRules
    {
        static HashSet<string> S(params string[] v) => new(v);

        // Key = name of the market's WorldObject class.
        public static readonly Dictionary<string, StallRule> Rules = new()
        {
            ["CarpenterMarketObject"] = new StallRule { Label = "Carpenter goods (wood, lumber, carpentry)", Profession = "CarpenterSkill",
                Tags = S("Wood", "Softwood", "Hardwood", "HewnLog", "Lumber", "SoftwoodLumber", "HardwoodLumber", "CompositeLumber", "WoodBoard") },
            ["MasonMarketObject"] = new StallRule { Label = "Mason goods (stone, bricks, mortar, glass, pottery)", Profession = "MasonSkill",
                Tags = S("Rock", "CrushedRock", "AshlarStone", "MortaredStone", "Concrete", "Silica", "Coal", "Ore"),
                Names = S("SandItem", "ClayItem", "GlassScrapItem") },
            ["SmithMarketObject"] = new StallRule { Label = "Smith goods (ore, metal, tools)", Profession = "SmithSkill",
                Tags = S("Ore", "ConcentratedOre", "Metal", "Coal") },
            ["EngineerMarketObject"] = new StallRule { Label = "Engineer goods (parts, machines, electronics)", Profession = "EngineerSkill",
                Tags = S("Gear") },
            ["TailorMarketObject"] = new StallRule { Label = "Tailor goods (fabric, yarn, clothes, rugs)", Profession = "TailorSkill",
                Tags = S("Fabric", "NaturalFiber", "Clothes", "Rug", "Animal Skin"),
                Names = S("ShornWoolItem", "CottonLintItem", "CottonBollItem") },
            ["FarmerMarketObject"] = new StallRule { Label = "Farmer goods (crops, seeds, flour, fertilizer)", Profession = "FarmerSkill",
                Tags = S("Crop", "Crop Seed", "Vegetable", "Fruit", "Grain", "Greens", "Root", "Fungus", "Petals", "NaturalFiber",
                         "Fertilizer", "FertilizerFiller", "Raw Food", "Plants", "HerbivoreFeed"),
                BaseTypes = new[] { "SeedItem", "SeedPackItem", "FertilizerItem" } },
            ["HunterMarketObject"] = new StallRule { Label = "Hunter goods (carcasses, meat, fish, hides)", Profession = "HunterSkill",
                Tags = S("SmallCarcass", "MediumCarcass", "TinyCarcass", "MediumLeatherCarcass", "TinyLeatherCarcass", "TinyFurCarcass",
                         "MediumWoolyCarcass", "Fish", "SmallFish", "MediumFish", "LargeFish", "Animal Skin", "Fat", "Marine Life"),
                NameSuffixes = new[] { "CarcassItem" },
                Names = S("RawMeatItem", "RawFishItem", "ScrapMeatItem", "PreparedMeatItem", "TallowItem") },
            ["ChefMarketObject"] = new StallRule { Label = "food (meals and ingredients)", Profession = "ChefSkill",
                BaseTypes = new[] { "FoodItem" } },
        };


        public static void SetupStorage(WorldObject obj, PublicStorageComponent storage, bool food)
        {
            try
            {
                // 1.0.1: MarketMod's SetPublic() gives everyone consumer access, which would let anyone take goods out of
                // the market's own storage. Take it back; looking, opening and trading are granted by MarketStallAuth.
                var everyone = Singleton<DemographicManager>.Obj?.Get(SpecialDemographics.Everyone);
                var auth = obj.GetComponent<AuthComponent>();
                if (everyone != null && auth?.UsersWithConsumerAccess != null && auth.UsersWithConsumerAccess.ContainsExactAlias(everyone))
                    auth.UsersWithConsumerAccess.Delete(everyone);
                if (storage == null) return;
                var s = MarketStallAddonPlugin.Settings;
                storage.Initialize(Math.Max(1, s.SlotCount), (int)Math.Max(1000, s.MaxWeightKg * 1000));
                if (s.ProfessionRules && Rules.TryGetValue(obj.GetType().Name, out var rule))
                    storage.Storage.AddInvRestriction(new MarketStallRestriction(rule));
                if (food) storage.ShelfLifeMultiplier = s.FoodShelfLifeMultiplier;
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[MarketStallAddon] Storage setup failed for " + obj?.GetType().Name + ": " + e.Message));
            }
        }

        // ---- per item type check (cached) ----
        static readonly ConcurrentDictionary<(StallRule, Type), bool> Cache = new();
        static readonly ConcurrentDictionary<Type, string[]> SkillProfessions = new();

        public static bool IsAllowed(StallRule rule, Type itemType)
        {
            if (itemType == null) return false;
            return Cache.GetOrAdd((rule, itemType), k => Evaluate(k.Item1, k.Item2));
        }

        static bool Evaluate(StallRule rule, Type t)
        {
            try
            {
                if (rule.Names.Contains(t.Name)) return true;
                if (rule.NameSuffixes.Any(s => t.Name.EndsWith(s, StringComparison.Ordinal))) return true;
                for (var b = t.BaseType; b != null; b = b.BaseType)
                    if (rule.BaseTypes.Contains(b.Name)) return true;
                if (rule.Tags.Count > 0 && TagManager.TypeToTags.TryGetValue(t, out var tags) && tags.Any(tag => rule.Tags.Contains(tag.Name))) return true;
                if (!string.IsNullOrEmpty(rule.Profession))
                {
                    foreach (var recipe in RecipeManager.GetRecipesForItemProduct(t))
                    {
                        // only when this item is the main product (not a by-product or returned item such as an empty Barrel)
                        var main = recipe?.Products?.FirstOrDefault();
                        if (main?.Item == null || main.Item.Type != t) continue;
                        var skills = recipe.Family?.SkillsNeeded();
                        if (skills == null) continue;
                        foreach (var skill in skills)
                            if (skill.Name == rule.Profession || ProfessionsOf(skill).Contains(rule.Profession)) return true;
                    }
                }
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[MarketStallAddon] Rule check failed for " + t.Name + ": " + e.Message));
            }
            return false;
        }

        // Specialty -> profession, via the [RequiresSkill(typeof(<Profession>Skill), 0)] attribute on the skill class.
        static string[] ProfessionsOf(Type skillType) => SkillProfessions.GetOrAdd(skillType, st =>
        {
            try
            {
                return st.GetCustomAttributes(typeof(RequiresSkillAttribute), true)
                         .OfType<RequiresSkillAttribute>()
                         .Select(a => a.SkillType?.Name)
                         .Where(n => n != null).ToArray();
            }
            catch { return Array.Empty<string>(); }
        });
    }

    public static class MarketStallAuth
    {
        /// <summary>Everyone may look at a market (up to consumer level, so its settings stay with the owner), open it and
        /// trade, like the Wood Shop Cart in Eco 0.14.2.1. Everything else follows the deed; components that grant something
        /// themselves (such as a for-sale sign) still can.</summary>
        public static Eco.Core.Utils.LazyResult ShouldOverrideAuth(WorldObject obj, Eco.Gameplay.GameActions.GameAction action)
        {
            if (action is Eco.Gameplay.GameActions.QueryAction { AccessNeeded: <= Eco.Shared.Items.AccessType.ConsumerAccess }
                || action is Eco.Gameplay.GameActions.OpenAction
                || action is Eco.Gameplay.GameActions.TradeAction)
                return Eco.Core.Utils.LazyResult.Succeeded;
            return WorldObjectUtil.ShouldOverrideAuth(obj, action);
        }
    }

    public class MarketStallRestriction : InventoryRestriction
    {
        readonly StallRule rule;
        public MarketStallRestriction(StallRule rule) { this.rule = rule; }
        public override LocString Message => Localizer.Do($"This market only stores {this.rule.Label}.");
        public override int MaxAccepted(Item item) => item != null && MarketStallRules.IsAllowed(this.rule, item.Type) ? -1 : 0;
    }
}

namespace Eco.Mods.TechTree
{
    using Eco.Core.Utils;
    using Eco.Gameplay.Aliases;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Property;

    // Extends MarketMod's base classes (partial) - no MarketMod file is changed.
    [RequireComponent(typeof(PublicStorageComponent))]
    public abstract partial class SimpleMarketObjectBase<TObject> : ICanOverrideAuth
    {
        partial void ModsPostInitialize() => global::MarketStallAddon.MarketStallRules.SetupStorage(this, this.GetComponent<PublicStorageComponent>(), false);
        public LazyResult ShouldOverrideAuth(IAlias alias, IOwned property, GameAction action) => global::MarketStallAddon.MarketStallAuth.ShouldOverrideAuth(this, action);
    }

    [RequireComponent(typeof(PublicStorageComponent))]
    public abstract partial class FoodMarketObjectBase<TObject> : ICanOverrideAuth
    {
        partial void ModsPostInitialize() => global::MarketStallAddon.MarketStallRules.SetupStorage(this, this.GetComponent<PublicStorageComponent>(), true);
        public LazyResult ShouldOverrideAuth(IAlias alias, IOwned property, GameAction action) => global::MarketStallAddon.MarketStallAuth.ShouldOverrideAuth(this, action);
    }
}
