// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Labor recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AdobeBulkRecipe (Labor/AdobeBulk.cs).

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

    // [Ecopedia("Blocks", "Building Materials", subPageName: "Adobe Tiny Bulk Item")]


    [RequiresSkill(typeof(SelfImprovementSkill), 5)]	// 0
    public partial class AdobeMediumBulkRecipe : RecipeFamily
    {
        public AdobeMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AdobeTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Adobe Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DirtItem), 1f*BulkRecipeSizes.MediumMultiplier,typeof(Skill)),
                    new IngredientElement("Wood", 1f*BulkRecipeSizes.MediumMultiplier,typeof(Skill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AdobeItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.MediumMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(0.16f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Adobe Medium Bulk"), recipeType: typeof(AdobeMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WorkbenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SelfImprovementSkill), 7)]	// 0
    public partial class AdobeLargeBulkRecipe : RecipeFamily
    {
        public AdobeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AdobeTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Adobe Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DirtItem), 1f*BulkRecipeSizes.LargeMultiplier,typeof(Skill)),
                    new IngredientElement("Wood", 1f*BulkRecipeSizes.LargeMultiplier,typeof(Skill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AdobeItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.LargeMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(0.16f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Adobe Large Bulk"), recipeType: typeof(AdobeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WorkbenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CoarseStoneBulkRecipe (Labor/CoarseStoneBulk.cs).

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
    // [Ecopedia("Items", "Products", subPageName: "Coarse Stone Tiny Bulk Item")]


    [RequiresSkill(typeof(SelfImprovementSkill), 5)]	// 0
    public partial class CoarseStoneMediumBulkRecipe : RecipeFamily
    {
        public CoarseStoneMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CoarseStoneTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Coarse Stone Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CoarseStoneItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.MediumMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(0.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Coarse Stone Medium Bulk"), recipeType: typeof(CoarseStoneMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ToolBenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SelfImprovementSkill), 7)]	// 0
    public partial class CoarseStoneLargeBulkRecipe : RecipeFamily
    {
        public CoarseStoneLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CoarseStoneTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Coarse Stone Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CoarseStoneItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.LargeMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Coarse Stone Large Bulk"), recipeType: typeof(CoarseStoneLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ToolBenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ParticipationTrophyBulkRecipe (Labor/ParticipationTrophyBulk.cs).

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


    [RequiresSkill(typeof(SelfImprovementSkill), 5)]	// 0
    public partial class ParticipationTrophyMediumBulkRecipe : RecipeFamily
    {
        public ParticipationTrophyMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ParticipationTrophyTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Participation Trophy Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RedwoodLogItem), 4f*BulkRecipeSizes.MediumMultiplier,typeof(Skill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParticipationTrophyItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(7f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Participation Trophy Medium Bulk"), recipeType: typeof(ParticipationTrophyMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SelfImprovementSkill), 7)]	// 0
    public partial class ParticipationTrophyLargeBulkRecipe : RecipeFamily
    {
        public ParticipationTrophyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ParticipationTrophyTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Participation Trophy Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RedwoodLogItem), 4f*BulkRecipeSizes.LargeMultiplier,typeof(Skill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParticipationTrophyItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(7f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Participation Trophy Large Bulk"), recipeType: typeof(ParticipationTrophyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
