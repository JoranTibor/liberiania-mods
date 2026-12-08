// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Smith recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BarrelBulkRecipe (Smith/AdvancedSmelting/BarrelBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 3)]	// 1
    // [Ecopedia("Blocks", "Liquids", subPageName: "Barrel Bulk Item")]
    public partial class BarrelSmallBulkRecipe : RecipeFamily
    {
        public BarrelSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BarrelSmallBulk",  //noloc
                displayName: Localizer.DoStr("Barrel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BarrelItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BarrelSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Barrel Small Bulk"), recipeType: typeof(BarrelSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RollingMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 5)]	// 1
    // [Ecopedia("Blocks", "Liquids", subPageName: "Barrel Bulk Item")]
    public partial class BarrelMediumBulkRecipe : RecipeFamily
    {
        public BarrelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BarrelMediumBulk",  //noloc
                displayName: Localizer.DoStr("Barrel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BarrelItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BarrelMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Barrel Medium Bulk"), recipeType: typeof(BarrelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RollingMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharcoalSteelBulkRecipe (Smith/AdvancedSmelting/CharcoalSteelBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Core.Controller;
    using Eco.Gameplay.Settlements.ClaimStakes;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 3)]  // 1
    public partial class CharcoalSteelSmallBulkRecipe : RecipeFamily
    {
        public CharcoalSteelSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharcoalSteelSmallBulk",  //noloc
                displayName: Localizer.DoStr("Charcoal Steel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(CeramicMoldItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 4f *BulkRecipeSizes.SmallMultiplier, true),
                    new IngredientElement(typeof(CharcoalItem), 8f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.0f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBarItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(AdvancedSmeltingSkill), 4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this .ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharcoalSteelSmallBulkRecipe), start: 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charcoal Steel Small Bulk"), recipeType: typeof(CharcoalSteelSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 5)]  // 1
    public partial class CharcoalSteelMediumBulkRecipe : RecipeFamily
    {
        public CharcoalSteelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharcoalSteelMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charcoal Steel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(CeramicMoldItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 4f *BulkRecipeSizes.MediumMultiplier, true),
                    new IngredientElement(typeof(CharcoalItem), 8f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.0f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBarItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SlagItem>(typeof(AdvancedSmeltingSkill), 4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this .ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharcoalSteelMediumBulkRecipe), start: 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charcoal Steel Medium Bulk"), recipeType: typeof(CharcoalSteelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CorrugatedSteelBulkRecipe (Smith/AdvancedSmelting/CorrugatedSteelBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 4)]		// 2
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Corrugated Steel Bulk Item")]
    public partial class CorrugatedSteelSmallBulkRecipe : RecipeFamily
    {
        public CorrugatedSteelSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CorrugatedSteelSmallBulk",  //noloc
                displayName: Localizer.DoStr("Corrugated Steel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CorrugatedSteelItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CorrugatedSteelSmallBulkRecipe), start: 0.32f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corrugated Steel Small Bulk"), recipeType: typeof(CorrugatedSteelSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RollingMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 6)]		// 2
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Corrugated Steel Bulk Item")]
    public partial class CorrugatedSteelMediumBulkRecipe : RecipeFamily
    {
        public CorrugatedSteelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CorrugatedSteelMediumBulk",  //noloc
                displayName: Localizer.DoStr("Corrugated Steel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CorrugatedSteelItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CorrugatedSteelMediumBulkRecipe), start: 0.32f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corrugated Steel Medium Bulk"), recipeType: typeof(CorrugatedSteelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RollingMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlatSteelBulkRecipe (Smith/AdvancedSmelting/FlatSteelBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 7)]		// 5
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Flat Steel Bulk Item")]
    public partial class FlatSteelSmallBulkRecipe : RecipeFamily
    {
        public FlatSteelSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlatSteelSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flat Steel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlatSteelItem>(3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlatSteelSmallBulkRecipe), start: 0.64f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flat Steel Small Bulk"), recipeType: typeof(FlatSteelSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RollingMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 7)]		// 5
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Flat Steel Bulk Item")]
    public partial class FlatSteelMediumBulkRecipe : RecipeFamily
    {
        public FlatSteelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlatSteelMediumBulk",  //noloc
                displayName: Localizer.DoStr("Flat Steel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlatSteelItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlatSteelMediumBulkRecipe), start: 0.64f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flat Steel Medium Bulk"), recipeType: typeof(FlatSteelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RollingMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RebarBulkRecipe (Smith/AdvancedSmelting/RebarBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 4)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Rebar Item Bulk")]
    public partial class RebarSmallBulkRecipe : RecipeFamily
    {
        public RebarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RebarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rebar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RebarItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RebarSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rebar Small Bulk"), recipeType: typeof(RebarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 6)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Rebar Item Bulk")]
    public partial class RebarMediumBulkRecipe : RecipeFamily
    {
        public RebarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RebarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Rebar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RebarItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RebarMediumBulkRecipe), start: 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rebar Medium Bulk"), recipeType: typeof(RebarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RivetBulkRecipe (Smith/AdvancedSmelting/RivetBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 4)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Rivet Item Bulk")]
    public partial class RivetSmallBulkRecipe : RecipeFamily
    {
        public RivetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Rivet Small SmallBulk",  //noloc
                displayName: Localizer.DoStr("Rivet Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
					new CraftingElement<RivetItem>(3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(85f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RivetSmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rivet Small Bulk"), recipeType: typeof(RivetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 6)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Rivet Item Bulk")]
    public partial class RivetMediumBulkRecipe : RecipeFamily
    {
        public RivetMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Rivet Small MediumBulk",  //noloc
                displayName: Localizer.DoStr("Rivet Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
					new CraftingElement<RivetItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(85f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RivetMediumBulkRecipe), start: 0.8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rivet Medium Bulk"), recipeType: typeof(RivetMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelBarBulkRecipe (Smith/AdvancedSmelting/SteelBarBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 3)]		// 1
    // [Ecopedia("Blocks", "Metals", subPageName: "Steel Bar Bulk Item")]
    public partial class SteelBarSmallBulkRecipe : RecipeFamily
    {
        public SteelBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelBarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(CeramicMoldItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 4f *BulkRecipeSizes.SmallMultiplier, true),
                    new IngredientElement(typeof(CrushedCoalItem), 4f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBarItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(AdvancedSmeltingSkill), 4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelBarSmallBulkRecipe), start: 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Bar Small Bulk"), recipeType: typeof(SteelBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedSmeltingSkill), 5)]		// 1
    // [Ecopedia("Blocks", "Metals", subPageName: "Steel Bar Bulk Item")]
    public partial class SteelBarMediumBulkRecipe : RecipeFamily
    {
        public SteelBarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelBarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Steel Bar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(CeramicMoldItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 4f *BulkRecipeSizes.MediumMultiplier, true),
                    new IngredientElement(typeof(CrushedCoalItem), 4f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBarItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SlagItem>(typeof(AdvancedSmeltingSkill), 4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelBarMediumBulkRecipe), start: 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Bar Medium Bulk"), recipeType: typeof(SteelBarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelPipeBulkRecipe (Smith/AdvancedSmelting/SteelPipeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 3)]	// 1
    // [Ecopedia("Blocks", "Pipes", subPageName: "Steel Pipe Item Small Bulk")]
    public partial class SteelPipeSmallBulkRecipe : RecipeFamily
    {
        public SteelPipeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelPipeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Pipe Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelPipeItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelPipeSmallBulkRecipe), start: 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Pipe Small Bulk"), recipeType: typeof(SteelPipeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 7)]	// 1
    // [Ecopedia("Blocks", "Pipes", subPageName: "Steel Pipe Item Small Bulk")]
    public partial class SteelPipeLargeBulkRecipe : RecipeFamily
    {
        public SteelPipeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelPipeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Pipe Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelPipeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelPipeLargeBulkRecipe), start: 1.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Pipe Large Bulk"), recipeType: typeof(SteelPipeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelSpringBulkRecipe (Smith/AdvancedSmelting/SteelSpringBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 6)]  // 2
    [Ecopedia("Items", "Products", subPageName: "Steel Spring Tiny Bulk Item")]
    public partial class SteelSpringMediumBulkRecipe : RecipeFamily
    {
        public SteelSpringMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelSpringTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Steel Spring Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelSpringItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(85f *BulkRecipeSizes.MediumMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelSpringMediumBulkRecipe), start: 0.8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Spring Medium Bulk"), recipeType: typeof(SteelSpringMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(PowerHammerObject))]
    [RequiresSkill(typeof(AdvancedSmeltingSkill), 7)]  // 2
    [Ecopedia("Items", "Products", subPageName: "Steel Spring Tiny Bulk Item")]
    public partial class SteelSpringLargeBulkRecipe : RecipeFamily
    {
        public SteelSpringLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelSpringTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Spring Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(AdvancedSmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelSpringItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(85f *BulkRecipeSizes.LargeMultiplier, typeof(AdvancedSmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelSpringLargeBulkRecipe), start: 0.8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedSmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Spring Large Bulk"), recipeType: typeof(SteelSpringLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CookingUtensilsBulkRecipe (Smith/Blacksmith/CookingUtensilsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresSkill(typeof(BlacksmithSkill), 5)]  // 1
    [Ecopedia("Items", "Products", subPageName: "Cooking Utensils Tiny Bulk Item")]
    public partial class CookingUtensilsMediumBulkRecipe : RecipeFamily
    {
        public CookingUtensilsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CookingUtensilsTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cooking Utensils Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CookingUtensilsItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CookingUtensilsMediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cooking Utensils Medium Bulk"), recipeType: typeof(CookingUtensilsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 1
    [Ecopedia("Items", "Products", subPageName: "Cooking Utensils Tiny Bulk Item")]
    public partial class CookingUtensilsLargeBulkRecipe : RecipeFamily
    {
        public CookingUtensilsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CookingUtensilsTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cooking Utensils Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CookingUtensilsItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CookingUtensilsLargeBulkRecipe), start: 0.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cooking Utensils Large Bulk"), recipeType: typeof(CookingUtensilsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CopperPlateBulkRecipe (Smith/Blacksmith/CopperPlateBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresSkill(typeof(BlacksmithSkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Copper Plate Item Bulk")]
    public partial class CopperPlateSmallBulkRecipe : RecipeFamily
    {
        public CopperPlateSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperPlateSmallBulk",  //noloc
                displayName: Localizer.DoStr("Copper Plate Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperBarItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperPlateItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperPlateSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Plate Small Bulk"), recipeType: typeof(CopperPlateSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 5)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Copper Plate Item Bulk")]
    public partial class CopperPlateMediumBulkRecipe : RecipeFamily
    {
        public CopperPlateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperPlateMediumBulk",  //noloc
                displayName: Localizer.DoStr("Copper Plate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperBarItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperPlateItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperPlateMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Plate Medium Bulk"), recipeType: typeof(CopperPlateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DecorativeAnchorBulkRecipe (Smith/Blacksmith/DecorativeAnchorBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresModule(typeof(AnvilObject))]
    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 4
    // [Ecopedia("Housing Objects", "Decoration", subPageName: "Decorative Anchor Item")]
    public partial class DecorativeAnchorMediumBulkRecipe : RecipeFamily
    {
        public DecorativeAnchorMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DecorativeAnchorTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Decorative Anchor Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f *BulkRecipeSizes.MediumMultiplier,typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DecorativeAnchorItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f *BulkRecipeSizes.MediumMultiplier,typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DecorativeAnchorMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Decorative Anchor Medium Bulk"), recipeType: typeof(DecorativeAnchorMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(AnvilObject))]
    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 4
    // [Ecopedia("Housing Objects", "Decoration", subPageName: "Decorative Anchor Item")]
    public partial class DecorativeAnchorLargeBulkRecipe : RecipeFamily
    {
        public DecorativeAnchorLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DecorativeAnchorTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Decorative Anchor Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f *BulkRecipeSizes.LargeMultiplier,typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DecorativeAnchorItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f *BulkRecipeSizes.LargeMultiplier,typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DecorativeAnchorLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Decorative Anchor Large Bulk"), recipeType: typeof(DecorativeAnchorLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ElkGongBulkRecipe (Smith/Blacksmith/ElkGongBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 5
    public partial class ElkGongMediumBulkRecipe : RecipeFamily
    {
        public ElkGongMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkGongTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Elk Gong Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)), //noloc
                    new IngredientElement(typeof(SteelBarItem), 4f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkGongItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkGongMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Gong Medium Bulk"), recipeType: typeof(ElkGongMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PowerHammerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 5
    public partial class ElkGongLargeBulkRecipe : RecipeFamily
    {
        public ElkGongLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkGongTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Elk Gong Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)), //noloc
                    new IngredientElement(typeof(SteelBarItem), 4f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkGongItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkGongLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Gong Large Bulk"), recipeType: typeof(ElkGongLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PowerHammerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HourglassBulkRecipe (Smith/Blacksmith/HourglassBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 5
    public partial class HourglassMediumBulkRecipe : RecipeFamily
    {
        public HourglassMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HourglassTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("HourglassTiny Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 8f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HourglassItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HourglassMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("HourglassTiny Medium Bulk"), recipeType: typeof(HourglassMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 5
    public partial class HourglassLargeBulkRecipe : RecipeFamily
    {
        public HourglassLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HourglassTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("HourglassTiny Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HourglassItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HourglassLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("HourglassTiny Large Bulk"), recipeType: typeof(HourglassLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronAnchorBulkRecipe (Smith/Blacksmith/IronAnchorBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresModule(typeof(AnvilObject))]
    [RequiresSkill(typeof(BlacksmithSkill), 6)] // 2
    // [Ecopedia("Items", "Products", subPageName: "Iron Anchor Item")]
    public partial class IronAnchorMediumBulkRecipe : RecipeFamily
    {
        public IronAnchorMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronAnchorTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Iron Anchor Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 16f *BulkRecipeSizes.MediumMultiplier,typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronAnchorItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier,typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronAnchorMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Anchor Medium Bulk"), recipeType: typeof(IronAnchorMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(AnvilObject))]
    [RequiresSkill(typeof(BlacksmithSkill), 7)] // 2
    // [Ecopedia("Items", "Products", subPageName: "Iron Anchor Item")]
    public partial class IronAnchorLargeBulkRecipe : RecipeFamily
    {
        public IronAnchorLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronAnchorTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Iron Anchor Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 16f *BulkRecipeSizes.LargeMultiplier,typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronAnchorItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier,typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronAnchorLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Anchor Large Bulk"), recipeType: typeof(IronAnchorLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronPlateBulkRecipe (Smith/Blacksmith/IronPlateBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresSkill(typeof(BlacksmithSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Iron Plate Item Bulk")]
    public partial class IronPlateSmallBulkRecipe : RecipeFamily
    {
        public IronPlateSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronPlateSmallBulk",  //noloc
                displayName: Localizer.DoStr("Iron Plate Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronPlateItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronPlateSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Plate Small Bulk"), recipeType: typeof(IronPlateSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Iron Plate Item Bulk")]
    public partial class IronPlateMediumBulkRecipe : RecipeFamily
    {
        public IronPlateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronPlateMediumBulk",  //noloc
                displayName: Localizer.DoStr("Iron Plate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronPlateItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronPlateMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Plate Medium Bulk"), recipeType: typeof(IronPlateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronSawBladeBulkRecipe (Smith/Blacksmith/IronSawBladeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresModule(typeof(BloomeryObject))]
    [RequiresSkill(typeof(BlacksmithSkill), 4)]  // 2
    [Ecopedia("Items", "Products", subPageName: "Iron Saw Blade Small Bulk Item")]
    public partial class IronSawBladeSmallBulkRecipe : RecipeFamily
    {
        public IronSawBladeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronSawBladeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Iron Saw Blade Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronSawBladeItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronSawBladeSmallBulkRecipe), start: 1.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Saw Blade Small Bulk"), recipeType: typeof(IronSawBladeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(BloomeryObject))]
    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 2
    [Ecopedia("Items", "Products", subPageName: "Iron Saw Blade Small Bulk Item")]
    public partial class IronSawBladeLargeBulkRecipe : RecipeFamily
    {
        public IronSawBladeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronSawBladeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Iron Saw Blade Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronSawBladeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronSawBladeLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Saw Blade Large Bulk"), recipeType: typeof(IronSawBladeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NailBulkRecipe (Smith/Blacksmith/NailsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresSkill(typeof(BlacksmithSkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Nail Item Bulk")]
    public partial class NailSmallBulkRecipe : RecipeFamily
    {
        public NailSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NailSmallBulk",  //noloc
                displayName: Localizer.DoStr("Nail Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NailItem>(16f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NailSmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nail Small Bulk"), recipeType: typeof(NailSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 5)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Nail Item Bulk")]
    public partial class NailMediumBulkRecipe : RecipeFamily
    {
        public NailMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NailMediumBulk",  //noloc
                displayName: Localizer.DoStr("Nail Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NailItem>(16f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NailMediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nail Medium Bulk"), recipeType: typeof(NailMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for OrreryBulkRecipe (Smith/Blacksmith/OrreryBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 6
    public partial class OrreryMediumBulkRecipe : RecipeFamily
    {
        public OrreryMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OrreryTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Orrery Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OrreryItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OrreryMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Orrery Medium Bulk"), recipeType: typeof(OrreryRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 6
    public partial class OrreryLargeBulkRecipe : RecipeFamily
    {
        public OrreryLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OrreryTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Orrery Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OrreryItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OrreryLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Orrery Large Bulk"), recipeType: typeof(OrreryRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RotatingCubeBulkRecipe (Smith/Blacksmith/RotatingCubeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 5
    public partial class RotatingCubeMediumBulkRecipe : RecipeFamily
    {
        public RotatingCubeMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RotatingCubeTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Rotating Cube Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 8f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RotatingCubeItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RotatingCubeMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rotating Cube Medium Bulk"), recipeType: typeof(RotatingCubeMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 5
    public partial class RotatingCubeLargeBulkRecipe : RecipeFamily
    {
        public RotatingCubeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RotatingCubeTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rotating Cube Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RotatingCubeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RotatingCubeLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rotating Cube Large Bulk"), recipeType: typeof(RotatingCubeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlacksmithTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SharpeningSteelBulkRecipe (Smith/Blacksmith/SharpeningSteelBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresSkill(typeof(BlacksmithSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Sharpening Steel Tiny Bulk Item")]
    public partial class SharpeningSteelMediumBulkRecipe : RecipeFamily
    {
        public SharpeningSteelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SharpeningSteelTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Sharpening Steel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.MediumMultiplier,typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SharpeningSteelItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier,typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SharpeningSteelMediumBulkRecipe), start: 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sharpening Steel Medium Bulk"), recipeType: typeof(SharpeningSteelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Sharpening Steel Tiny Bulk Item")]
    public partial class SharpeningSteelLargeBulkRecipe : RecipeFamily
    {
        public SharpeningSteelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SharpeningSteelTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sharpening Steel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 1f *BulkRecipeSizes.LargeMultiplier,typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SharpeningSteelItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier,typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SharpeningSteelLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sharpening Steel Large Bulk"), recipeType: typeof(SharpeningSteelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallFacetedSteelPotBulkRecipe (Smith/Blacksmith/SmallFacetedSteelPotBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;


    [RequiresSkill(typeof(BlacksmithSkill), 6)]  // 3
    public partial class SmallFacetedSteelPotMediumBulkRecipe : RecipeFamily
    {
        public SmallFacetedSteelPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallFacetedSteelPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Faceted Steel Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallFacetedSteelPotItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallFacetedSteelPotMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Faceted Steel Pot Medium Bulk"), recipeType: typeof(SmallFacetedSteelPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 3
    public partial class SmallFacetedSteelPotLargeBulkRecipe : RecipeFamily
    {
        public SmallFacetedSteelPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallFacetedSteelPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Faceted Steel Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallFacetedSteelPotItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallFacetedSteelPotLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Faceted Steel Pot Large Bulk"), recipeType: typeof(SmallFacetedSteelPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallSteelPotBulkRecipe (Smith/Blacksmith/SmallSteelPotBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BlacksmithSkill), 6)]  // 3
    public partial class SmallSteelPotMediumBulkRecipe : RecipeFamily
    {
        public SmallSteelPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSteelPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Steel Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSteelPotItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSteelPotMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Steel Pot Medium Bulk"), recipeType: typeof(SmallSteelPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 3
    public partial class SmallSteelPotLargeBulkRecipe : RecipeFamily
    {
        public SmallSteelPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSteelPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Steel Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSteelPotItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSteelPotLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Steel Pot Large Bulk"), recipeType: typeof(SmallSteelPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for StandingBasaltPotBulkRecipe (Smith/Blacksmith/StandingBasaltPotBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Housing;
    using Eco.Gameplay.Interactions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Minimap;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Pipes.Gases;
    using Eco.Shared;
    using Eco.Shared.Math;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.View;
    using Eco.Shared.Items;
    using Eco.Shared.Networking;
    using Eco.Gameplay.Pipes;
    using Eco.World.Blocks;
    using Eco.Gameplay.Housing.PropertyValues;
    using Eco.Gameplay.Civics.Objects;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Core.Controller;
    using Eco.Core.Utils;
	using Eco.Gameplay.Components.Storage;
    using static Eco.Gameplay.Housing.PropertyValues.HomeFurnishingValue;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BlacksmithSkill), 6)]  // 3
    public partial class StandingBasaltPotMediumBulkRecipe : RecipeFamily
    {
        public StandingBasaltPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StandingBasaltPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Standing Basalt Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement(typeof(SmallRoughBasaltPotItem), 1f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StandingBasaltPotItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StandingBasaltPotMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Standing Basalt Pot Medium Bulk"), recipeType: typeof(StandingBasaltPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]  // 3
    public partial class StandingBasaltPotLargeBulkRecipe : RecipeFamily
    {
        public StandingBasaltPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StandingBasaltPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Standing Basalt Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                    new IngredientElement(typeof(SmallRoughBasaltPotItem), 1f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StandingBasaltPotItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StandingBasaltPotLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Standing Basalt Pot Large Bulk"), recipeType: typeof(StandingBasaltPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelSawBladeBulkRecipe (Smith/Blacksmith/SteelSawBladeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Core.Items;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
	using Eco.Gameplay.Housing.PropertyValues;


    [RequiresSkill(typeof(BlacksmithSkill), 6)]	// 4
    // [Ecopedia("Items", "Products", subPageName: "Steel Saw Blade Small Bulk Item")]
    public partial class SteelSawBladeSmallBulkRecipe : RecipeFamily
    {
        public SteelSawBladeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelSawBladeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Saw Blade Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 10f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelSawBladeItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelSawBladeSmallBulkRecipe), start: 1.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Saw Blade Small Bulk"), recipeType: typeof(SteelSawBladeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PowerHammerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BlacksmithSkill), 7)]	// 4
    // [Ecopedia("Items", "Products", subPageName: "Steel Saw Blade Small Bulk Item")]
    public partial class SteelSawBladeLargeBulkRecipe : RecipeFamily
    {
        public SteelSawBladeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelSawBladeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Saw Blade Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 10f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelSawBladeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.LargeMultiplier, typeof(BlacksmithSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelSawBladeLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BlacksmithSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Saw Blade Large Bulk"), recipeType: typeof(SteelSawBladeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PowerHammerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CopperBarBulkRecipe (Smith/Smelting/CopperBarBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


    [RequiresSkill(typeof(SmeltingSkill), 3)]  // 1
    // [Ecopedia("Blocks", "Metals", subPageName: "Copper Bar Bulk Item")]
    public partial class CopperBarSmallBulkRecipe : RecipeFamily
    {
        public CopperBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperBarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Copper Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperConcentrateItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperBarItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperBarSmallBulkRecipe), start: 0.6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Bar Small Bulk"), recipeType: typeof(CopperBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SmeltingSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Metals", subPageName: "Copper Bar Bulk Item")]
    public partial class CopperBarMediumBulkRecipe : RecipeFamily
    {
        public CopperBarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperBarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Copper Bar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperConcentrateItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperBarItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperBarMediumBulkRecipe), start: 0.6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Bar Medium Bulk"), recipeType: typeof(CopperBarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CopperPipeBulkRecipe (Smith/Smelting/CopperPipeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


	[RequiresSkill(typeof(SmeltingSkill), 4)]	// 2
    // [Ecopedia("Blocks", "Pipes", subPageName: "Copper Pipe Item Small Bulk")]
    public partial class CopperPipeSmallBulkRecipe : RecipeFamily
    {
        public CopperPipeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperPipeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Copper Pipe Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperBarItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperPipeItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperPipeSmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Pipe Small Bulk"), recipeType: typeof(CopperPipeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(SmeltingSkill), 7)]	// 2
    // [Ecopedia("Blocks", "Pipes", subPageName: "Copper Pipe Item Small Bulk")]
    public partial class CopperPipeLargeBulkRecipe : RecipeFamily
    {
        public CopperPipeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperPipeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Copper Pipe Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperBarItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperPipeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperPipeLargeBulkRecipe), start: 0.8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Pipe Large Bulk"), recipeType: typeof(CopperPipeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GoldBarBulkRecipe (Smith/Smelting/GoldBarBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


    [RequiresSkill(typeof(SmeltingSkill), 6)]  // 4
    // [Ecopedia("Blocks", "Metals", subPageName: "Gold Bar Bulk Item")]
    public partial class GoldBarSmallBulkRecipe : RecipeFamily
    {
        public GoldBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldBarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Gold Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldConcentrateItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldBarItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldBarSmallBulkRecipe), start: 0.6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Bar Small Bulk"), recipeType: typeof(GoldBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SmeltingSkill), 7)]  // 4
    // [Ecopedia("Blocks", "Metals", subPageName: "Gold Bar Bulk Item")]
    public partial class GoldBarMediumBulkRecipe : RecipeFamily
    {
        public GoldBarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldBarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Gold Bar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldConcentrateItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldBarItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldBarMediumBulkRecipe), start: 0.6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Bar Medium Bulk"), recipeType: typeof(GoldBarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronBarBulkRecipe (Smith/Smelting/IronBarBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


	[RequiresSkill(typeof(SmeltingSkill), 3)]	// 1
    // [Ecopedia("Blocks", "Metals", subPageName: "Iron Bar Bulk Item")]
    public partial class IronBarSmallBulkRecipe : RecipeFamily
    {
        public IronBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronBarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Iron Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronBarItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronBarSmallBulkRecipe), start: 0.6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Bar Small Bulk"), recipeType: typeof(IronBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(SmeltingSkill), 5)]	// 1
    // [Ecopedia("Blocks", "Metals", subPageName: "Iron Bar Bulk Item")]
    public partial class IronBarMediumBulkRecipe : RecipeFamily
    {
        public IronBarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronBarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Iron Bar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronBarItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronBarMediumBulkRecipe), start: 0.6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Bar Medium Bulk"), recipeType: typeof(IronBarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronPipeSBulkRecipe (Smith/Smelting/IronPipeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.World;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Pipes;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;
    using Eco.Shared.Graphics;
    using Eco.World.Color;


	[RequiresSkill(typeof(SmeltingSkill), 3)]	// 1
    // [Ecopedia("Blocks", "Pipes", subPageName: "Iron Pipe Item Small Bulk")]
    public partial class IronPipeSSmallBulkRecipe : RecipeFamily
    {
        public IronPipeSSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronPipeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Iron Pipe Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronPipeItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronPipeSSmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Pipe Small Bulk"), recipeType: typeof(IronPipeSSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(SmeltingSkill), 7)]	// 1
    // [Ecopedia("Blocks", "Pipes", subPageName: "Iron Pipe Item Small Bulk")]
    public partial class IronPipeSLargeBulkRecipe : RecipeFamily
    {
        public IronPipeSLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronPipeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Iron Pipe Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronPipeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronPipeSLargeBulkRecipe), start: 0.8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Pipe Large Bulk"), recipeType: typeof(IronPipeSLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AnvilObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmeltCopperBulkRecipe (Smith/Smelting/SmeltCopperBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Core.Controller;
    using Eco.Gameplay.Settlements.ClaimStakes;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(SmeltingSkill), 3)]		// 1
    public partial class SmeltCopperSmallBulkRecipe : RecipeFamily
    {
        public SmeltCopperSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmeltCopperSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Smelt Copper Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperConcentrateItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperBarItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmeltCopperSmallBulkRecipe), start: 6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smelt Copper Small Bulk"), recipeType: typeof(SmeltCopperSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BloomeryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SmeltingSkill), 7)]		// 1
    public partial class SmeltCopperLargeBulkRecipe : RecipeFamily
    {
        public SmeltCopperLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmeltCopperSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Smelt Copper Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperConcentrateItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperBarItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmeltCopperLargeBulkRecipe), start: 6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smelt Copper Large Bulk"), recipeType: typeof(SmeltCopperLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BloomeryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmeltGoldBulkRecipe (Smith/Smelting/SmeltGoldBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Core.Controller;
    using Eco.Gameplay.Settlements.ClaimStakes;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


	[RequiresSkill(typeof(SmeltingSkill), 6)]		// 4
    public partial class SmeltGoldSmallBulkRecipe : RecipeFamily
    {
        public SmeltGoldSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmeltGoldSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Smelt Gold Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldConcentrateItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldBarItem>(3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmeltGoldSmallBulkRecipe), start: 6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smelt Gold Small Bulk"), recipeType: typeof(SmeltGoldSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BloomeryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(SmeltingSkill), 7)]		// 4
    public partial class SmeltGoldLargeBulkRecipe : RecipeFamily
    {
        public SmeltGoldLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmeltGoldSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Smelt Gold Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldConcentrateItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldBarItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmeltGoldLargeBulkRecipe), start: 6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smelt Gold Large Bulk"), recipeType: typeof(SmeltGoldLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BloomeryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmeltIronBulkRecipe (Smith/Smelting/SmeltIronBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Core.Controller;
    using Eco.Gameplay.Settlements.ClaimStakes;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


	[RequiresSkill(typeof(SmeltingSkill), 3)]		// 1
    public partial class SmeltIronSmallBulkRecipe : RecipeFamily
    {
        public SmeltIronSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmeltIronSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Smelt Iron Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronBarItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmeltIronSmallBulkRecipe), start: 5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smelt Iron Small Bulk"), recipeType: typeof(SmeltIronSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BloomeryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(SmeltingSkill), 7)]		// 1
    public partial class SmeltIronLargeBulkRecipe : RecipeFamily
    {
        public SmeltIronLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmeltIronSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Smelt Iron Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronConcentrateItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronBarItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SlagItem>(typeof(SmeltingSkill), 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(SmeltingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmeltIronLargeBulkRecipe), start: 5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(SmeltingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smelt Iron Large Bulk"), recipeType: typeof(SmeltIronLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BloomeryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
