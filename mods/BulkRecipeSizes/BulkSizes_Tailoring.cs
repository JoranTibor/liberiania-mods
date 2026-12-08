// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Tailoring recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CanvasBulkRecipe (Tailoring/CanvasBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]  // 2
    // [Ecopedia("Items", "Products", subPageName: "Canvas Tiny Bulk Item")]
    public partial class CanvasMediumBulkRecipe : RecipeFamily
    {
        public CanvasMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CanvasTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Canvas Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 6f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CanvasMediumBulkRecipe), start: 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Canvas Medium Bulk"), recipeType: typeof(CanvasMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 2
    // [Ecopedia("Items", "Products", subPageName: "Canvas Tiny Bulk Item")]
    public partial class CanvasLargeBulkRecipe : RecipeFamily
    {
        public CanvasLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CanvasTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Canvas Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 6f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CanvasLargeBulkRecipe), start: 0.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Canvas Large Bulk"), recipeType: typeof(CanvasLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CastIronBedBulkRecipe (Tailoring/CastIronBedBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Cast Iron Bed Item")]
    public partial class CastIronBedMediumBulkRecipe : RecipeFamily
    {
        public CastIronBedMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CastIronBedTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cast Iron Bed Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 40f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(IronBarItem), 16f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CastIronBedItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CastIronBedMediumBulkRecipe), start: 6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cast Iron Bed Medium Bulk"), recipeType: typeof(CastIronBedMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Cast Iron Bed Item")]
    public partial class CastIronBedLargeBulkRecipe : RecipeFamily
    {
        public CastIronBedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CastIronBedTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cast Iron Bed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 40f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(IronBarItem), 16f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CastIronBedItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CastIronBedLargeBulkRecipe), start: 6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cast Iron Bed Large Bulk"), recipeType: typeof(CastIronBedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CastIronRoyalBedBulkRecipe (Tailoring/CastIronRoyalBedBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 7
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Cast Iron Royal Bed Item")]
    public partial class CastIronRoyalBedMediumBulkRecipe : RecipeFamily
    {
        public CastIronRoyalBedMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CastIronRoyalBedTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cast Iron Royal Bed Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 80f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(IronBarItem), 24f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(GoldBarItem), 6f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CastIronRoyalBedItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 20f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(300f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CastIronRoyalBedMediumBulkRecipe), start: 8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cast Iron Royal Bed Medium Bulk"), recipeType: typeof(CastIronRoyalBedMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 7
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Cast Iron Royal Bed Item")]
    public partial class CastIronRoyalBedLargeBulkRecipe : RecipeFamily
    {
        public CastIronRoyalBedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CastIronRoyalBedTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cast Iron Royal Bed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 80f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(IronBarItem), 24f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(GoldBarItem), 6f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CastIronRoyalBedItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 20f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(300f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CastIronRoyalBedLargeBulkRecipe), start: 8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cast Iron Royal Bed Large Bulk"), recipeType: typeof(CastIronRoyalBedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CottonCanvasBulkRecipe (Tailoring/CottonCanvasBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]  // 2
    public partial class CottonCanvasMediumBulkRecipe : RecipeFamily
    {
        public CottonCanvasMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonCanvasTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Canvas Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 6f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonCanvasMediumBulkRecipe), start: 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Canvas Medium Bulk"), recipeType: typeof(CottonCanvasMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 2
    public partial class CottonCanvasLargeBulkRecipe : RecipeFamily
    {
        public CottonCanvasLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonCanvasTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Canvas Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 6f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonCanvasLargeBulkRecipe), start: 0.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Canvas Large Bulk"), recipeType: typeof(CottonCanvasLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CottonCarpetBulkRecipe (Tailoring/CottonCarpetBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]		// 4
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Cotton Carpet Bulk Item")]
    public partial class CottonCarpetSmallBulkRecipe : RecipeFamily
    {
        public CottonCarpetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonCarpetSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Carpet Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CottonFabricItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonCarpetItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonCarpetSmallBulkRecipe), start: 0.64f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Carpet Small Bulk"), recipeType: typeof(CottonCarpetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]		// 4
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Cotton Carpet Bulk Item")]
    public partial class CottonCarpetMediumBulkRecipe : RecipeFamily
    {
        public CottonCarpetMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonCarpetMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Carpet Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CottonFabricItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonCarpetItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonCarpetMediumBulkRecipe), start: 0.64f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Carpet Medium Bulk"), recipeType: typeof(CottonCarpetMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CottonFabricBulkRecipe (Tailoring/CottonFabricBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Cotton Fabric Item Small Bulk")]
    public partial class CottonFabricSmallBulkRecipe : RecipeFamily
    {
        public CottonFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonFabricSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonThreadItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonFabricItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonFabricSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Fabric Small Bulk"), recipeType: typeof(CottonFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Cotton Fabric Item Small Bulk")]
    public partial class CottonFabricLargeBulkRecipe : RecipeFamily
    {
        public CottonFabricLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonFabricSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Fabric Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonThreadItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonFabricItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonFabricLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Fabric Large Bulk"), recipeType: typeof(CottonFabricLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CottonThreadBulkRecipe (Tailoring/CottonThreadBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Cotton Thread Item")]
    public partial class CottonThreadSmallBulkRecipe : RecipeFamily
    {
        public CottonThreadSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonThreadSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Thread Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonLintItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonThreadItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonThreadSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Thread Small Bulk"), recipeType: typeof(CottonThreadSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Cotton Thread Item")]
    public partial class CottonThreadMediumBulkRecipe : RecipeFamily
    {
        public CottonThreadMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonThreadMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Thread Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonLintItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonThreadItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonThreadMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Thread Medium Bulk"), recipeType: typeof(CottonThreadMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CouchBulkRecipe (Tailoring/CouchBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]  // 3
    public partial class CouchMediumBulkRecipe : RecipeFamily
    {
        public CouchMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CouchTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Couch Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Lumber", 10f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 15f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("Fabric", 15f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CouchItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(160f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CouchMediumBulkRecipe), start: 10f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Couch Medium Bulk"), recipeType: typeof(CouchMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 3
    public partial class CouchLargeBulkRecipe : RecipeFamily
    {
        public CouchLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CouchTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Couch Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Lumber", 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("Fabric", 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CouchItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(160f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CouchLargeBulkRecipe), start: 10f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Couch Large Bulk"), recipeType: typeof(CouchLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LargeBathMatBulkRecipe (Tailoring/LargeBathMatBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class LargeBathMatMediumBulkRecipe : RecipeFamily
    {
        public LargeBathMatMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LargeBathMatTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Large Bath Mat Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CelluloseFiberItem), 15f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CottonFabricItem), 40f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargeBathMatItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LargeBathMatMediumBulkRecipe), start: 10f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Large Bath Mat Medium Bulk"), recipeType: typeof(LargeBathMatMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class LargeBathMatLargeBulkRecipe : RecipeFamily
    {
        public LargeBathMatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LargeBathMatTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Large Bath Mat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CelluloseFiberItem), 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CottonFabricItem), 40f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargeBathMatItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LargeBathMatLargeBulkRecipe), start: 10f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Large Bath Mat Large Bulk"), recipeType: typeof(LargeBathMatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LinenFabricBulkRecipe (Tailoring/LinenFabricBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Linen Fabric Item Small Bulk")]
    public partial class LinenFabricSmallBulkRecipe : RecipeFamily
    {
        public LinenFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LinenFabricSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Linen Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenFabricItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LinenFabricSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Linen Fabric Small Bulk"), recipeType: typeof(LinenFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Linen Fabric Item Small Bulk")]
    public partial class LinenFabricLargeBulkRecipe : RecipeFamily
    {
        public LinenFabricLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LinenFabricSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Linen Fabric Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenFabricItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LinenFabricLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Linen Fabric Large Bulk"), recipeType: typeof(LinenFabricLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LinenYarnBulkRecipe (Tailoring/LinenYarnBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Linen Yarn Item Bulk")]
    public partial class LinenYarnSmallBulkRecipe : RecipeFamily
    {
        public LinenYarnSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LinenYarnSmallBulk",  //noloc
                displayName: Localizer.DoStr("Linen Yarn Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxFiberItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenYarnItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LinenYarnSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Linen Yarn Small Bulk"), recipeType: typeof(LinenYarnSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Linen Yarn Item Bulk")]
    public partial class LinenYarnMediumBulkRecipe : RecipeFamily
    {
        public LinenYarnMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LinenYarnMediumBulk",  //noloc
                displayName: Localizer.DoStr("Linen Yarn Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxFiberItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenYarnItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LinenYarnMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Linen Yarn Medium Bulk"), recipeType: typeof(LinenYarnMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MeshFilterBulkRecipe (Tailoring/MeshFilterBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]  // 1
    public partial class MeshFilterSmallBulkRecipe : RecipeFamily
    {
        public MeshFilterSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeshFilterSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Mesh Filter Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeshFilterItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90.0f*BulkRecipeSizes.SmallMultiplier,typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeshFilterSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mesh Filter Small Bulk"), recipeType: typeof(MeshFilterSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 1
    public partial class MeshFilterLargeBulkRecipe : RecipeFamily
    {
        public MeshFilterLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeshFilterSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mesh Filter Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeshFilterItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90.0f*BulkRecipeSizes.LargeMultiplier,typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeshFilterLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mesh Filter Large Bulk"), recipeType: typeof(MeshFilterLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NylonCarpetBulkRecipe (Tailoring/NylonCarpetBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]		// 4
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Nylon Carpet Bulk Item")]
    public partial class NylonCarpetSmallBulkRecipe : RecipeFamily
    {
        public NylonCarpetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonCarpetSmallBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Carpet Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(NylonFabricItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonCarpetItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonCarpetSmallBulkRecipe), start: 0.64f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Carpet Small Bulk"), recipeType: typeof(NylonCarpetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]		// 4
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Nylon Carpet Bulk Item")]
    public partial class NylonCarpetMediumBulkRecipe : RecipeFamily
    {
        public NylonCarpetMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonCarpetMediumBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Carpet Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(NylonFabricItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonCarpetItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonCarpetMediumBulkRecipe), start: 0.64f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Carpet Medium Bulk"), recipeType: typeof(NylonCarpetMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NylonFutonBedBulkRecipe (Tailoring/NylonFutonBedBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class NylonFutonBedMediumBulkRecipe : RecipeFamily
    {
        public NylonFutonBedMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonFutonBedTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Futon Bed Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonFabricItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 8f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 6f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 12f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonFutonBedItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 6f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonFutonBedMediumBulkRecipe), start: 6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Futon Bed Medium Bulk"), recipeType: typeof(NylonFutonBedMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class NylonFutonBedLargeBulkRecipe : RecipeFamily
    {
        public NylonFutonBedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonFutonBedTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Futon Bed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonFabricItem), 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 6f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 12f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonFutonBedItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 6f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonFutonBedLargeBulkRecipe), start: 6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Futon Bed Large Bulk"), recipeType: typeof(NylonFutonBedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NylonFutonCouchBulkRecipe (Tailoring/NylonFutonCouchBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]  // 3
    public partial class NylonFutonCouchMediumBulkRecipe : RecipeFamily
    {
        public NylonFutonCouchMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonFutonCouchTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Futon Couch Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonFabricItem), 15f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 8f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 20f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonFutonCouchItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonFutonCouchMediumBulkRecipe), start: 6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Futon Couch Medium Bulk"), recipeType: typeof(NylonFutonCouchMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 3
    public partial class NylonFutonCouchLargeBulkRecipe : RecipeFamily
    {
        public NylonFutonCouchLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonFutonCouchTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Futon Couch Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonFabricItem), 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 8f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonFutonCouchItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonFutonCouchLargeBulkRecipe), start: 6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Futon Couch Large Bulk"), recipeType: typeof(NylonFutonCouchLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NylonThreadBulkRecipe (Tailoring/NylonThreadBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Nylon Thread Item Bulk")]
    public partial class NylonThreadSmallBulkRecipe : RecipeFamily
    {
        public NylonThreadSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonThreadSmallBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Thread Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonThreadItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonThreadSmallBulkRecipe), start: 0.75f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Thread Small Bulk"), recipeType: typeof(NylonThreadSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SpinMelterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Nylon Thread Item Bulk")]
    public partial class NylonThreadMediumBulkRecipe : RecipeFamily
    {
        public NylonThreadMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonThreadMediumBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Thread Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonThreadItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonThreadMediumBulkRecipe), start: 0.75f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Thread Medium Bulk"), recipeType: typeof(NylonThreadMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SpinMelterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PaddedChairBulkRecipe (Tailoring/PaddedChairBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 5)]  // 1
    public partial class PaddedChairMediumBulkRecipe : RecipeFamily
    {
        public PaddedChairMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PaddedChairTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Padded Chair Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 10f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 20f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("Fabric", 10f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PaddedChairItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PaddedChairMediumBulkRecipe), start: 8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Padded Chair Medium Bulk"), recipeType: typeof(PaddedChairMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 1
    public partial class PaddedChairLargeBulkRecipe : RecipeFamily
    {
        public PaddedChairLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PaddedChairTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Padded Chair Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("Fabric", 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PaddedChairItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PaddedChairLargeBulkRecipe), start: 8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Padded Chair Large Bulk"), recipeType: typeof(PaddedChairLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RugLargeBulkRecipe (Tailoring/RugLargeBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class RugLargeMediumBulkRecipe : RecipeFamily
    {
        public RugLargeMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugLargeTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Rug Large Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 15f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 40f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 20f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugLargeItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.MediumMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugLargeMediumBulkRecipe), start: 10f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Large Medium Bulk"), recipeType: typeof(RugLargeMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            // CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class RugLargeLargeBulkRecipe : RecipeFamily
    {
        public RugLargeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugLargeTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rug Large Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 40f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugLargeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.LargeMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugLargeLargeBulkRecipe), start: 10f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Large Large Bulk"), recipeType: typeof(RugLargeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            // CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RugLargeLv2BulkRecipe (Tailoring/RugLargeLv2Bulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class RugLargeLv2SmallBulkRecipe : RecipeFamily
    {
        public RugLargeLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugLargeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rug Large Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 15f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 40f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 20f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugLargeItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.SmallMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugLargeLv2SmallBulkRecipe), start: 10f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Large Lv2 Small Bulk"), recipeType: typeof(RugLargeLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            // CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class RugLargeLv2LargeBulkRecipe : RecipeFamily
    {
        public RugLargeLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugLargeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rug Large Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 40f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugLargeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.LargeMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugLargeLv2LargeBulkRecipe), start: 10f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Large Lv2 Large Bulk"), recipeType: typeof(RugLargeLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            // CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RugMediumBulkRecipe (Tailoring/RugMediumBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]  // 3
    public partial class RugMediumMediumBulkRecipe : RecipeFamily
    {
        public RugMediumMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugMediumTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Rug Medium Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 5f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 10f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugMediumItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugMediumMediumBulkRecipe), start: 6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Medium Medium Bulk"), recipeType: typeof(RugMediumMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            // CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 3
    public partial class RugMediumLargeBulkRecipe : RecipeFamily
    {
        public RugMediumLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugMediumTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rug Medium Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 5f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugMediumItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugMediumLargeBulkRecipe), start: 6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Medium Large Bulk"), recipeType: typeof(RugMediumLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            // CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RugMediumLv2BulkRecipe (Tailoring/RugMediumLv2Bulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 5)]  // 3
    public partial class RugMediumLv2SmallBulkRecipe : RecipeFamily
    {
        public RugMediumLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugMediumSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rug Medium Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 5f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 10f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugMediumItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugMediumLv2SmallBulkRecipe), start: 6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Medium Lv2 Small Bulk"), recipeType: typeof(RugMediumLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            // CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 3
    public partial class RugMediumLv2LargeBulkRecipe : RecipeFamily
    {
        public RugMediumLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugMediumSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rug Medium Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 5f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Fabric", 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugMediumItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugMediumLv2LargeBulkRecipe), start: 6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Medium Lv2 Large Bulk"), recipeType: typeof(RugMediumLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            // CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RugSmallBulkRecipe (Tailoring/RugSmallBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 5)]  // 1
    public partial class RugSmallMediumBulkRecipe : RecipeFamily
    {
        public RugSmallMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugSmallTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Rug Small Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugSmallItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugSmallMediumBulkRecipe), start: 4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Small Medium Bulk"), recipeType: typeof(RugSmallMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            // CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 1
    public partial class RugSmallLargeBulkRecipe : RecipeFamily
    {
        public RugSmallLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugSmallTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rug Small Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugSmallItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugSmallLargeBulkRecipe), start: 4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Small Large Bulk"), recipeType: typeof(RugSmallLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            // CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RugSmallLv2BulkRecipe (Tailoring/RugSmallLv2Bulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]  // 1
    public partial class RugSmallLv2SmallBulkRecipe : RecipeFamily
    {
        public RugSmallLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugSmallSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rug Small Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugSmallItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugSmallLv2SmallBulkRecipe), start: 4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Small Lv2 Small Bulk"), recipeType: typeof(RugSmallLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            // CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 1
    public partial class RugSmallLv2LargeBulkRecipe : RecipeFamily
    {
        public RugSmallLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RugSmallSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rug Small Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RugSmallItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RugSmallLv2LargeBulkRecipe), start: 4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rug Small Lv2 Large Bulk"), recipeType: typeof(RugSmallLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            // CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallBathMatBulkRecipe (Tailoring/SmallBathMatBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]  // 3
    public partial class SmallBathMatMediumBulkRecipe : RecipeFamily
    {
        public SmallBathMatMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallBathMatTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Bath Mat Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallBathMatItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallBathMatMediumBulkRecipe), start: 4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Bath Mat Medium Bulk"), recipeType: typeof(SmallBathMatMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 3
    public partial class SmallBathMatLargeBulkRecipe : RecipeFamily
    {
        public SmallBathMatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallBathMatTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Bath Mat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 20f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallBathMatItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallBathMatLargeBulkRecipe), start: 4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Bath Mat Large Bulk"), recipeType: typeof(SmallBathMatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SpinWoolYarnBulkRecipe (Tailoring/SpinWoolYarnBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]		// 1
    public partial class SpinWoolYarnSmallBulkRecipe : RecipeFamily
    {
        public SpinWoolYarnSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SpinWoolYarnSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Spin Wool Yarn Small Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShornWoolItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolYarnItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SpinWoolYarnSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Spin Wool Yarn Small Small Bulk"), recipeType: typeof(SpinWoolYarnSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]		// 1
    public partial class SpinWoolYarnLargeBulkRecipe : RecipeFamily
    {
        public SpinWoolYarnLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SpinWoolYarnSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Spin Wool Yarn Small Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShornWoolItem), 3f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolYarnItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SpinWoolYarnLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Spin Wool Yarn Small Large Bulk"), recipeType: typeof(SpinWoolYarnLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for UpholsteredChairBulkRecipe (Tailoring/UpholsteredChairBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class UpholsteredChairMediumBulkRecipe : RecipeFamily
    {
        public UpholsteredChairMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "UpholsteredChairTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Upholstered Chair Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 8f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 8f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 10f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<UpholsteredChairItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(UpholsteredChairMediumBulkRecipe), start: 5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Upholstered Chair Medium Bulk"), recipeType: typeof(UpholsteredChairMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class UpholsteredChairLargeBulkRecipe : RecipeFamily
    {
        public UpholsteredChairLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "UpholsteredChairTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Upholstered Chair Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 8f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<UpholsteredChairItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(UpholsteredChairLargeBulkRecipe), start: 5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Upholstered Chair Large Bulk"), recipeType: typeof(UpholsteredChairLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for UpholsteredCouchBulkRecipe (Tailoring/UpholsteredCouchBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class UpholsteredCouchMediumBulkRecipe : RecipeFamily
    {
        public UpholsteredCouchMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "UpholsteredCouchTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Upholstered Couch Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 15f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 12f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 15f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<UpholsteredCouchItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(UpholsteredCouchMediumBulkRecipe), start: 10f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Upholstered Couch Medium Bulk"), recipeType: typeof(UpholsteredCouchMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class UpholsteredCouchLargeBulkRecipe : RecipeFamily
    {
        public UpholsteredCouchLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "UpholsteredCouchTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Upholstered Couch Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(SteelSpringItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("Lumber", 12f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                    new IngredientElement("WoodBoard", 15f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<UpholsteredCouchItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(UpholsteredCouchLargeBulkRecipe), start: 10f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Upholstered Couch Large Bulk"), recipeType: typeof(UpholsteredCouchLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WashboardBulkRecipe (Tailoring/WashboardBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]  // 3
    public partial class WashboardMediumBulkRecipe : RecipeFamily
    {
        public WashboardMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WashboardTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Washboard Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 10f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WashboardItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WashboardMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Washboard Medium Bulk"), recipeType: typeof(WashboardMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 3
    public partial class WashboardLargeBulkRecipe : RecipeFamily
    {
        public WashboardLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WashboardTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Washboard Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WashboardItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WashboardLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Washboard Large Bulk"), recipeType: typeof(WashboardLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(TailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveCottonCanvasBulkRecipe (Tailoring/WeaveCottonCanvasBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 4)]  // 2
    public partial class WeaveCottonCanvasSmallBulkRecipe : RecipeFamily
    {
        public WeaveCottonCanvasSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveCottonCanvasSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Cotton Canvas Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveCottonCanvasSmallBulkRecipe), start: 0.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Cotton Canvas Small Bulk"), recipeType: typeof(WeaveCottonCanvasSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 2
    public partial class WeaveCottonCanvasLargeBulkRecipe : RecipeFamily
    {
        public WeaveCottonCanvasLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveCottonCanvasSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Weave Cotton Canvas Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveCottonCanvasLargeBulkRecipe), start: 0.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Cotton Canvas Large Bulk"), recipeType: typeof(WeaveCottonCanvasLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveCottonFabricBulkRecipe (Tailoring/WeaveCottonFabricBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]	// 1
    public partial class WeaveCottonFabricSmallBulkRecipe : RecipeFamily
    {
        public WeaveCottonFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveCottonFabricSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Cotton Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonThreadItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonFabricItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveCottonFabricSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Cotton Fabric Small Bulk"), recipeType: typeof(WeaveCottonFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]	// 1
    public partial class WeaveCottonFabricMediumBulkRecipe : RecipeFamily
    {
        public WeaveCottonFabricMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveCottonFabricMediumBulk",  //noloc
                displayName: Localizer.DoStr("Weave Cotton Fabric Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonThreadItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonFabricItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveCottonFabricMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Cotton Fabric Medium Bulk"), recipeType: typeof(WeaveCottonFabricMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveLargeBathMatBulkRecipe (Tailoring/WeaveLargeBathMatBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class WeaveLargeBathMatSmallBulkRecipe : RecipeFamily
    {
        public WeaveLargeBathMatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveLargeBathMatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Large Bath Mat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 10f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CottonFabricItem), 35f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargeBathMatItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveLargeBathMatSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Large Bath Mat Small Bulk"), recipeType: typeof(WeaveLargeBathMatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class WeaveLargeBathMatLargeBulkRecipe : RecipeFamily
    {
        public WeaveLargeBathMatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveLargeBathMatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Weave Large Bath Mat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 10f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(CottonFabricItem), 35f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargeBathMatItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveLargeBathMatLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Large Bath Mat Large Bulk"), recipeType: typeof(WeaveLargeBathMatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveLinenCanvasBulkRecipe (Tailoring/WeaveLinenCanvasBulk.cs).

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


	[RequiresSkill(typeof(TailoringSkill), 4)]  // 2
    public partial class WeaveLinenCanvasSmallBulkRecipe : RecipeFamily
    {
        public WeaveLinenCanvasSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveLinenCanvasSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Linen Canvas Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveLinenCanvasSmallBulkRecipe), start: 0.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Linen Canvas Small Bulk"), recipeType: typeof(WeaveLinenCanvasSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(TailoringSkill), 7)]  // 2
    public partial class WeaveLinenCanvasLargeBulkRecipe : RecipeFamily
    {
        public WeaveLinenCanvasLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveLinenCanvasSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Weave Linen Canvas Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CanvasItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveLinenCanvasLargeBulkRecipe), start: 0.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Linen Canvas Large Bulk"), recipeType: typeof(WeaveLinenCanvasLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveLinenFabricBulkRecipe (Tailoring/WeaveLinenFabricBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]	// 1
    public partial class WeaveLinenFabricSmallBulkRecipe : RecipeFamily
    {
        public WeaveLinenFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveLinenFabricSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Linen Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenFabricItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveLinenFabricSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Linen Fabric Small Bulk"), recipeType: typeof(WeaveLinenFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]	// 1
    public partial class WeaveLinenFabricMediumBulkRecipe : RecipeFamily
    {
        public WeaveLinenFabricMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveLinenFabricMediumBulk",  //noloc
                displayName: Localizer.DoStr("Weave Linen Fabric Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenFabricItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveLinenFabricMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Linen Fabric Medium Bulk"), recipeType: typeof(WeaveLinenFabricMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveNylonFabricBulkRecipe (Tailoring/WeaveNylonFabricBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]	// 1
    public partial class WeaveNylonFabricSmallBulkRecipe : RecipeFamily
    {
        public WeaveNylonFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveNylonFabricSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Nylon Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonThreadItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonFabricItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveNylonFabricSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Nylon Fabric Small Bulk"), recipeType: typeof(WeaveNylonFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]	// 1
    public partial class WeaveNylonFabricMediumBulkRecipe : RecipeFamily
    {
        public WeaveNylonFabricMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveNylonFabricMediumBulk",  //noloc
                displayName: Localizer.DoStr("Weave Nylon Fabric Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonThreadItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonFabricItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveNylonFabricMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Nylon Fabric Medium Bulk"), recipeType: typeof(WeaveNylonFabricMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveSmallBathMatBulkRecipe (Tailoring/WeaveSmallBathMatBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class WeaveSmallBathMatSmallBulkRecipe : RecipeFamily
    {
        public WeaveSmallBathMatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveSmallBathMatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Small Bath Mat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 16f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallBathMatItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveSmallBathMatSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Small Bath Mat Small Bulk"), recipeType: typeof(WeaveSmallBathMatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]  // 6
    public partial class WeaveSmallBathMatLargeBulkRecipe : RecipeFamily
    {
        public WeaveSmallBathMatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveSmallBathMatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Weave Small Bath Mat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonFabricItem), 16f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallBathMatItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveSmallBathMatLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Small Bath Mat Large Bulk"), recipeType: typeof(WeaveSmallBathMatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WeaveWoolFabricBulkRecipe (Tailoring/WeaveWoolFabricBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]	// 1
    public partial class WeaveWoolFabricSmallBulkRecipe : RecipeFamily
    {
        public WeaveWoolFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveWoolFabricSmallBulk",  //noloc
                displayName: Localizer.DoStr("Weave Wool Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolFabricItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveWoolFabricSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Wool Fabric Small Bulk"), recipeType: typeof(WeaveWoolFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]	// 1
    public partial class WeaveWoolFabricMediumBulkRecipe : RecipeFamily
    {
        public WeaveWoolFabricMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WeaveWoolFabricMediumBulk",  //noloc
                displayName: Localizer.DoStr("Weave Wool Fabric Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolFabricItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WeaveWoolFabricMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Weave Wool Fabric Medium Bulk"), recipeType: typeof(WeaveWoolFabricMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoolCarpetBulkRecipe (Tailoring/WoolCarpetBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 6)]		// 4
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Wool Carpet Bulk Item")]
    public partial class WoolCarpetSmallBulkRecipe : RecipeFamily
    {
        public WoolCarpetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoolCarpetSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wool Carpet Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolFabricItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolCarpetItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoolCarpetSmallBulkRecipe), start: 0.64f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wool Carpet Small Bulk"), recipeType: typeof(WoolCarpetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]		// 4
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Wool Carpet Bulk Item")]
    public partial class WoolCarpetMediumBulkRecipe : RecipeFamily
    {
        public WoolCarpetMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoolCarpetMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wool Carpet Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EpoxyItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement(typeof(WoolFabricItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolCarpetItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoolCarpetMediumBulkRecipe), start: 0.64f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wool Carpet Medium Bulk"), recipeType: typeof(WoolCarpetMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoolFabricBulkRecipe (Tailoring/WoolFabricBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]		// 1
    [Ecopedia("Items", "Products", subPageName: "Wool Fabric Item Small Bulk")]
    public partial class WoolFabricSmallBulkRecipe : RecipeFamily
    {
        public WoolFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoolFabricSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wool Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolFabricItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoolFabricRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wool Fabric Small Bulk"), recipeType: typeof(WoolFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 7)]		// 1
    [Ecopedia("Items", "Products", subPageName: "Wool Fabric Item Small Bulk")]
    public partial class WoolFabricLargeBulkRecipe : RecipeFamily
    {
        public WoolFabricLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoolFabricSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wool Fabric Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoolYarnItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoolFabricItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoolFabricRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wool Fabric Large Bulk"), recipeType: typeof(WoolFabricLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoolYarnBulkRecipe (Tailoring/WoolYarnBulk.cs).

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


    [RequiresSkill(typeof(TailoringSkill), 3)]		// 1
    public partial class WoolYarnSmallBulkRecipe : RecipeFamily
    {
        public WoolYarnSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoolYarnSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wool Yarn Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShornWoolItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
				{
                    new CraftingElement<WoolYarnItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoolYarnSmallBulkRecipe), start: 0.75f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wool Yarn Small Bulk"), recipeType: typeof(WoolYarnSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(TailoringSkill), 5)]		// 1
    public partial class WoolYarnMediumBulkRecipe : RecipeFamily
    {
        public WoolYarnMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoolYarnMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wool Yarn Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShornWoolItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
				{
                    new CraftingElement<WoolYarnItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(TailoringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoolYarnMediumBulkRecipe), start: 0.75f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(TailoringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wool Yarn Medium Bulk"), recipeType: typeof(WoolYarnMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedTailoringTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
