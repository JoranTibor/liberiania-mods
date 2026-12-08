// Market Stalls Full - add-on for MarketMod [14.0] by bushusuper (mod.io 5239183), Eco 0.14.2.1.
// Version 1.0.1 (28-10-2026): FIX - settings via Eco's PluginConfig (Configs/MarketStallsFull.eco); 1.0.0 used System.Text.Json, which the Eco mod compiler does not reference, so servers failed to start.
// Registered Mods added. Requires MarketMod. Does not copy or replace any MarketMod file.
//
// This is the complete market setup that runs on the Liberiania server, as an add-on. On top of what the smaller
// add-on "Market Stall Storage & Rules" does (own storage, profession rules, food keeps longer), it makes a market
// work like the vanilla Wood Shop Cart:
//  1. The market belongs to the player who placed it (it gets its own deed, like a cart), not to the land it stands on.
//     It can be placed on unclaimed land, so a town can have a public market square.
//  2. Everyone can look at the market, open it and trade. Only the owner (and whoever the owner gives access) can
//     change prices, the bank account and the on/off switch, take goods out of its storage or pick it up.
//  3. The market sells from its own storage. Chests nearby are not used unless the owner links them by hand in the
//     Storage tab (links start switched off, like a cart).
//  4. Own storage (default 16 slots, max 3000 kg), only goods of the market's profession (configurable), and goods in
//     the Chef, Farmer and Hunter markets spoil 50% slower (configurable).
// The Food Tuktuk is not changed.
//
// How it works without editing MarketMod: Eco replaces a required component by a required subclass of it. This
// add-on requires MarketStallAuthComponent (a PropertyAuthComponent with its own deed) and SharedMovableLinkComponent
// (a LinkComponent, the one the Wood Shop Cart uses) on MarketMod's two base classes, through their partial classes.
//
// Settings: Configs/MarketStallsFull.eco (created on first start; restart to apply).
// Do not install together with "Market Stall Storage & Rules": both use MarketMod's ModsPostInitialize() hook.
namespace MarketStallsFull
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Eco.Core.Controller;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Civics.Demographics;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;

    public class MarketStallsFullSettings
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

    public class MarketStallsFullPlugin : IModInit
    {
        const string ConfigName = "MarketStallsFull";
        static PluginConfig<MarketStallsFullSettings> config;
        internal static MarketStallsFullSettings Settings = new();

        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "MarketStallsFull",
            ModDisplayName = "Market Stalls Full (MarketMod add-on)",
            ModDescription = "Add-on for bushusuper's MarketMod: the eight markets work like the Wood Shop Cart, with their own deed, own storage and profession rules.",
        };

        public static void PostInitialize()
        {
            try
            {
                bool existed = File.Exists(Path.Combine("Configs", ConfigName + ".eco"));
                config = new PluginConfig<MarketStallsFullSettings>(ConfigName);
                Settings = config.Config ?? new MarketStallsFullSettings();
                if (!existed) config.SaveAsync().Wait();
                Log.WriteLine(Localizer.DoStr($"[MarketStallsFull] Active: own deed per market, sells from own storage, {Settings.SlotCount} slots, {Settings.MaxWeightKg} kg, food x{Settings.FoodShelfLifeMultiplier}, profession rules {(Settings.ProfessionRules ? "on" : "off")}."));
            }
            catch (Exception e)
            {
                Settings = new MarketStallsFullSettings();
                Log.WriteLine(Localizer.DoStr("[MarketStallsFull] Could not read settings, using defaults: " + e.Message));
            }
        }
    }

    public static class MarketStallSetup
    {
        /// <summary>Called from MarketMod's ModsPostInitialize() hook, right after MarketMod's own Initialize().</summary>
        public static void Apply(WorldObject obj, bool food)
        {
            try
            {
                // MarketMod gives everyone consumer access (SetPublic). With own storage that would let anyone take goods
                // out of the market, so it is taken back; looking, opening and trading are granted by ShouldOverrideAuth.
                var everyone = Singleton<DemographicManager>.Obj?.Get(SpecialDemographics.Everyone);
                var auth = obj.GetComponent<AuthComponent>();
                if (everyone != null && auth?.UsersWithConsumerAccess != null && auth.UsersWithConsumerAccess.ContainsExactAlias(everyone))
                    auth.UsersWithConsumerAccess.Delete(everyone);

                // MarketMod sets a link range of 15 blocks; use the normal range, as the Wood Shop Cart does.
                obj.GetComponent<LinkComponent>()?.Initialize(LinkComponent.DefaultConnectionRadius);

                MarketStallRules.SetupStorage(obj, obj.GetComponent<PublicStorageComponent>(), food);
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[MarketStallsFull] Setup failed for " + obj?.GetType().Name + ": " + e.Message));
            }
        }
    }

    /// <summary>Auth for a market: like the Wood Shop Cart's StandaloneAuthComponent, the market gets its own deed for the
    /// player who placed it. It derives from PropertyAuthComponent so that Eco uses it in place of the PropertyAuthComponent
    /// MarketMod requires. Markets placed before this add-on was installed have no own deed yet and keep following the land
    /// they stand on, until they are picked up and placed again.</summary>
    [Serialized]
    [HasIcon("AuthComponent")]
    [RequireComponent(typeof(AuthDataTrackerComponent))]
    public class MarketStallAuthComponent : PropertyAuthComponent, IAuthChangeListenerComponent, IPostAddListenerComponent
    {
        [Serialized] Deed ownDeed;
        [Serialized] bool createdOwnDeed;

        public override Deed Deed => this.ownDeed ?? base.Deed;

        public void PostAdd()
        {
            try
            {
                var creator = this.Parent?.Creator;
                if (creator == null || this.ownDeed != null) return; // no placer (spawned by an admin): follow the land
                var deed = DeedFactory.CreateDeed(creator, creator, $"{creator.Name}'s {this.Parent.DisplayName} Deed");
                this.createdOwnDeed = true;
                deed.AddOwnable(new WorldObjectHandle(this.Parent)); // calls OnPropertyAuthSet(deed)
                if (this.ownDeed != deed) this.SetOwnDeed(deed);
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[MarketStallsFull] Could not create a deed for " + this.Parent?.Name + ": " + e.Message));
            }
        }

        public override void Initialize()
        {
            base.Initialize();
            this.Subscribe(true);
        }

        public void OnPropertyAuthSet(Deed deed)
        {
            if (deed == null || deed == this.ownDeed) return;
            this.createdOwnDeed = this.createdOwnDeed && this.ownDeed == null; // a deed handed over by a player is not ours to remove
            this.SetOwnDeed(deed);
        }

        void SetOwnDeed(Deed deed)
        {
            this.Subscribe(false);
            this.ownDeed = deed;
            this.Changed(nameof(this.UsersWithFullAccess));
            this.OnAuthChanged();
            this.OnOwnerChanged(OwnerChangeType.Normal);
            this.Subscribe(true);
            this.Parent?.SetDirty();
        }

        void Subscribe(bool add)
        {
            var deed = this.ownDeed;
            if (deed == null) return;
            if (add)
            {
                deed.OwnerChangedEvent.AddUnique(this.OnOwnerChanged);
                deed.NameChangedEvent.AddUnique(this.NotifyNameChanged);
                deed.ChangedEvent.AddUnique(this.OnAuthChanged);
            }
            else
            {
                deed.OwnerChangedEvent.Remove(this.OnOwnerChanged);
                deed.NameChangedEvent.Remove(this.NotifyNameChanged);
                deed.ChangedEvent.Remove(this.OnAuthChanged);
            }
        }

        public override void Destroy()
        {
            base.Destroy();
            var deed = this.ownDeed;
            if (deed == null) return;
            try
            {
                this.Subscribe(false);
                deed.RemoveOwnable(new WorldObjectHandle(this.Parent));
                if (this.createdOwnDeed && !Enumerable.Any((IEnumerable<IOwnableHandle>)deed.OwnedObjects)) PropertyManager.ForceRemoveDeed(deed);
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[MarketStallsFull] Could not clean up the deed of " + this.Parent?.Name + ": " + e.Message));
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
                if (storage == null) return;
                var s = MarketStallsFullPlugin.Settings;
                storage.Initialize(Math.Max(1, s.SlotCount), (int)Math.Max(1000, s.MaxWeightKg * 1000));
                if (s.ProfessionRules && Rules.TryGetValue(obj.GetType().Name, out var rule))
                    storage.Storage.AddInvRestriction(new MarketStallRestriction(rule));
                if (food) storage.ShelfLifeMultiplier = s.FoodShelfLifeMultiplier;
            }
            catch (Exception e)
            {
                Log.WriteLine(Localizer.DoStr("[MarketStallsFull] Storage setup failed for " + obj?.GetType().Name + ": " + e.Message));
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
                Log.WriteLine(Localizer.DoStr("[MarketStallsFull] Rule check failed for " + t.Name + ": " + e.Message));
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

    public class MarketStallRestriction : InventoryRestriction
    {
        readonly StallRule rule;
        public MarketStallRestriction(StallRule rule) { this.rule = rule; }
        public override LocString Message => Localizer.Do($"This market only stores {this.rule.Label}.");
        public override int MaxAccepted(Item item) => item != null && MarketStallRules.IsAllowed(this.rule, item.Type) ? -1 : 0;
    }

    public static class MarketStallAuth
    {
        /// <summary>Everyone may look at a market (up to consumer level, so its settings stay with the owner), open it and
        /// trade, like the Wood Shop Cart in Eco 0.14.2.1. Everything else follows the market's own deed; components that
        /// grant something themselves (such as a for-sale sign) still can.</summary>
        public static Eco.Core.Utils.LazyResult ShouldOverrideAuth(WorldObject obj, Eco.Gameplay.GameActions.GameAction action)
        {
            if (action is Eco.Gameplay.GameActions.QueryAction { AccessNeeded: <= Eco.Shared.Items.AccessType.ConsumerAccess }
                || action is Eco.Gameplay.GameActions.OpenAction
                || action is Eco.Gameplay.GameActions.TradeAction)
                return Eco.Core.Utils.LazyResult.Succeeded;
            return WorldObjectUtil.ShouldOverrideAuth(obj, action);
        }
    }
}

namespace Eco.Mods.TechTree
{
    using Eco.Core.Items;
    using Eco.Core.Utils;
    using Eco.Gameplay.Aliases;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Property;
    using global::MarketStallsFull;

    // Extends MarketMod's base classes (partial) - no MarketMod file is changed. The two subclass components replace the
    // PropertyAuthComponent and LinkComponent that MarketMod requires.
    [RequireComponent(typeof(MarketStallAuthComponent))]
    [RequireComponent(typeof(SharedMovableLinkComponent))]
    [RequireComponent(typeof(PublicStorageComponent))]
    public abstract partial class SimpleMarketObjectBase<TObject> : ICanOverrideAuth
    {
        partial void ModsPostInitialize() => MarketStallSetup.Apply(this, false);
        public LazyResult ShouldOverrideAuth(IAlias alias, IOwned property, GameAction action) => MarketStallAuth.ShouldOverrideAuth(this, action);
    }

    [RequireComponent(typeof(MarketStallAuthComponent))]
    [RequireComponent(typeof(SharedMovableLinkComponent))]
    [RequireComponent(typeof(PublicStorageComponent))]
    public abstract partial class FoodMarketObjectBase<TObject> : ICanOverrideAuth
    {
        partial void ModsPostInitialize() => MarketStallSetup.Apply(this, true);
        public LazyResult ShouldOverrideAuth(IAlias alias, IOwned property, GameAction action) => MarketStallAuth.ShouldOverrideAuth(this, action);
    }

    // Markets may stand on unclaimed land, like the Starter Camp (and the Wood Shop Cart, which can be driven anywhere).
    [Tag("PlaceableOnUnownedLand")] public partial class CarpenterMarketItem { }
    [Tag("PlaceableOnUnownedLand")] public partial class ChefMarketItem { }
    [Tag("PlaceableOnUnownedLand")] public partial class EngineerMarketItem { }
    [Tag("PlaceableOnUnownedLand")] public partial class FarmerMarketItem { }
    [Tag("PlaceableOnUnownedLand")] public partial class HunterMarketItem { }
    [Tag("PlaceableOnUnownedLand")] public partial class MasonMarketItem { }
    [Tag("PlaceableOnUnownedLand")] public partial class SmithMarketItem { }
    [Tag("PlaceableOnUnownedLand")] public partial class TailorMarketItem { }
}
