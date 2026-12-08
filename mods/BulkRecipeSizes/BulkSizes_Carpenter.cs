// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Carpenter recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CoffeeTableBulkRecipe (Carpenter/Carpentry/CoffeeTableBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 6)]  // 3
    public partial class CoffeeTableMediumBulkRecipe : RecipeFamily
    {
        public CoffeeTableMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CoffeeTableTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Coffee Table Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Lumber", 14f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)), //noloc
                    new IngredientElement("WoodBoard", 16f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CoffeeTableItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CoffeeTableMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Coffee Table Medium Bulk"), recipeType: typeof(CoffeeTableMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 3
    public partial class CoffeeTableLargeBulkRecipe : RecipeFamily
    {
        public CoffeeTableLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CoffeeTableTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Coffee Table Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Lumber", 14f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)), //noloc
                    new IngredientElement("WoodBoard", 16f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CoffeeTableItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CoffeeTableLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Coffee Table Large Bulk"), recipeType: typeof(CoffeeTableLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ElkStatuetteBulkRecipe (Carpenter/Carpentry/ElkStatuetteBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 4
    public partial class ElkStatuetteMediumBulkRecipe : RecipeFamily
    {
        public ElkStatuetteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkStatuetteTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Elk Statuette Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)), //noloc
                    new IngredientElement("Rock", 10f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)), //noloc
                    new IngredientElement(typeof(ElkCarcassItem), 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkStatuetteItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkStatuetteMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Statuette Medium Bulk"), recipeType: typeof(ElkStatuetteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 4
    public partial class ElkStatuetteLargeBulkRecipe : RecipeFamily
    {
        public ElkStatuetteLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkStatuetteTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Elk Statuette Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)), //noloc
                    new IngredientElement("Rock", 10f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)), //noloc
                    new IngredientElement(typeof(ElkCarcassItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkStatuetteItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkStatuetteLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Statuette Large Bulk"), recipeType: typeof(ElkStatuetteLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FarEastLumberBulkRecipe (Carpenter/Carpentry/FarEastLumberBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 3)]  // 1
    //[ForceCreateView]
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Far East Lumber Bulk Item")]
    // public partial class FarEastLumberSmallBulkRecipe : Recipe
    public partial class FarEastLumberSmallBulkRecipe : RecipeFamily
    {
        public FarEastLumberSmallBulkRecipe()
        {
			var recipe = new Recipe();
            //this.Init(
			recipe.Init(
                name: "FarEastLumberSmallBulk",  //noloc
                displayName: Localizer.DoStr("Far East Lumber Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 2f*BulkRecipeSizes.SmallMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(FlaxseedOilItem), 0.5f*BulkRecipeSizes.SmallMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 10f*BulkRecipeSizes.SmallMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FarEastLumberItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput*FELMSettings.FELMultiplier)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier*FELMSettings.FELMultiplier;	// 1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill));	// 60 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LumberBulkRecipe), start: 0.32f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft*FELMSettings.FELMultiplier, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Far East Lumber Small Bulk"), recipeType: typeof(FarEastLumberSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
            // CraftingComponent.AddTagProduct(typeof(SawmillObject), typeof(LumberBulkRecipe), this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 5)]  // 1
    //[ForceCreateView]
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Far East Lumber Bulk Item")]
    // public partial class FarEastLumberMediumBulkRecipe : Recipe
    public partial class FarEastLumberMediumBulkRecipe : RecipeFamily
    {
        public FarEastLumberMediumBulkRecipe()
        {
			var recipe = new Recipe();
            //this.Init(
			recipe.Init(
                name: "FarEastLumberMediumBulk",  //noloc
                displayName: Localizer.DoStr("Far East Lumber Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 2f*BulkRecipeSizes.MediumMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(FlaxseedOilItem), 0.5f*BulkRecipeSizes.MediumMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 10f*BulkRecipeSizes.MediumMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FarEastLumberItem>(2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput*FELMSettings.FELMultiplier)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier*FELMSettings.FELMultiplier;	// 1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier*FELMSettings.FELMultiplier, typeof(CarpentrySkill));	// 60 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LumberBulkRecipe), start: 0.32f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft*FELMSettings.FELMultiplier, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Far East Lumber Medium Bulk"), recipeType: typeof(FarEastLumberMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
            // CraftingComponent.AddTagProduct(typeof(SawmillObject), typeof(LumberBulkRecipe), this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LumberBulkRecipe (Carpenter/Carpentry/LumberBulk.cs).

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
    using Eco.Shared.Graphics;
    using Eco.World.Color;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CarpentrySkill), 3)]		// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "Lumber Bulk Item")]
    public partial class LumberSmallBulkRecipe : RecipeFamily
    {
        public LumberSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LumberSmallBulk",  //noloc
                displayName: Localizer.DoStr("Lumber Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(FlaxseedOilItem), 0.5f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 10f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LumberItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;	// 1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LumberSmallBulkRecipe), start: 0.32f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Lumber Small Bulk"), recipeType: typeof(LumberSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 5)]		// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "Lumber Bulk Item")]
    public partial class LumberMediumBulkRecipe : RecipeFamily
    {
        public LumberMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LumberMediumBulk",  //noloc
                displayName: Localizer.DoStr("Lumber Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(FlaxseedOilItem), 0.5f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 10f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LumberItem>(2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;	// 1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LumberMediumBulkRecipe), start: 0.32f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Lumber Medium Bulk"), recipeType: typeof(LumberMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SquareLumberPotBulkRecipe (Carpenter/Carpentry/SquareLumberPotBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 6)]  // 3
    public partial class SquareLumberPotMediumBulkRecipe : RecipeFamily
    {
        public SquareLumberPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SquareLumberPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Square Lumber Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LumberItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SquareLumberPotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SquareLumberPotMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Square Lumber Pot Medium Bulk"), recipeType: typeof(SquareLumberPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 3
    public partial class SquareLumberPotLargeBulkRecipe : RecipeFamily
    {
        public SquareLumberPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SquareLumberPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Square Lumber Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LumberItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SquareLumberPotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SquareLumberPotLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Square Lumber Pot Large Bulk"), recipeType: typeof(SquareLumberPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenCeilingLightBulkRecipe (Carpenter/Carpentry/WoodenCeilingLightBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Wooden Ceiling Light Item")]
    public partial class WoodenCeilingLightSmallBulkRecipe : RecipeFamily
    {
        public WoodenCeilingLightSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenCeilingLightSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Ceiling Light Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 6f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Fabric", 6f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenCeilingLightItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenCeilingLightSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Ceiling Light Small Bulk"), recipeType: typeof(WoodenCeilingLightSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Wooden Ceiling Light Item")]
    public partial class WoodenCeilingLightLargeBulkRecipe : RecipeFamily
    {
        public WoodenCeilingLightLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenCeilingLightSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Ceiling Light Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 6f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Fabric", 6f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenCeilingLightItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenCeilingLightLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Ceiling Light Large Bulk"), recipeType: typeof(WoodenCeilingLightLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenFabricBedBulkRecipe (Carpenter/Carpentry/WoodenFabricBedBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 6
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Wooden Fabric Bed Item")]
    public partial class WoodenFabricBedSmallBulkRecipe : RecipeFamily
    {
        public WoodenFabricBedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenFabricBedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Fabric Bed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 10f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 10f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement("Fabric", 10f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenFabricBedItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenFabricBedSmallBulkRecipe), start: 6f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Fabric Bed Small Bulk"), recipeType: typeof(WoodenFabricBedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 6
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Wooden Fabric Bed Item")]
    public partial class WoodenFabricBedLargeBulkRecipe : RecipeFamily
    {
        public WoodenFabricBedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenFabricBedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Fabric Bed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 10f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 10f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement("Fabric", 10f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenFabricBedItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenFabricBedLargeBulkRecipe), start: 6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Fabric Bed Large Bulk"), recipeType: typeof(WoodenFabricBedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenFloorLampBulkRecipe (Carpenter/Carpentry/WoodenFloorLampBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Wooden Floor Lamp Item")]
    public partial class WoodenFloorLampSmallBulkRecipe : RecipeFamily
    {
        public WoodenFloorLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenFloorLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Floor Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 8f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 10f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Fabric", 8f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenFloorLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenFloorLampSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Floor Lamp Small Bulk"), recipeType: typeof(WoodenFloorLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Wooden Floor Lamp Item")]
    public partial class WoodenFloorLampLargeBulkRecipe : RecipeFamily
    {
        public WoodenFloorLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenFloorLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Floor Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 8f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("WoodBoard", 10f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Fabric", 8f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenFloorLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenFloorLampLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Floor Lamp Large Bulk"), recipeType: typeof(WoodenFloorLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenKitchenLampBulkRecipe (Carpenter/Carpentry/WoodenKitchenLampBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 6
    //[Ecopedia("Housing Objects", "Kitchen", subPageName: "Wooden Kitchen Lamp Item")]
    public partial class WoodenKitchenLampSmallBulkRecipe : RecipeFamily
    {
        public WoodenKitchenLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenKitchenLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Kitchen Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 6f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenKitchenLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier,typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenKitchenLampSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Kitchen Lamp Small Bulk"), recipeType: typeof(WoodenKitchenLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 6
    //[Ecopedia("Housing Objects", "Kitchen", subPageName: "Wooden Kitchen Lamp Item")]
    public partial class WoodenKitchenLampLargeBulkRecipe : RecipeFamily
    {
        public WoodenKitchenLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenKitchenLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Kitchen Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 2f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 6f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenKitchenLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenKitchenLampLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Kitchen Lamp Large Bulk"), recipeType: typeof(WoodenKitchenLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenRudderBulkRecipe (Carpenter/Carpentry/WoodenRudderBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 4
    [Ecopedia("Items", "Products", subPageName: "Wooden Rudder Tiny Bulk Item")]
    public partial class WoodenRudderMediumBulkRecipe : RecipeFamily
    {
        public WoodenRudderMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenRudderTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Rudder Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronGearItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 4f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenRudderItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.MediumMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenRudderMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Rudder Medium Bulk"), recipeType: typeof(WoodenRudderMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 4
    [Ecopedia("Items", "Products", subPageName: "Wooden Rudder Tiny Bulk Item")]
    public partial class WoodenRudderLargeBulkRecipe : RecipeFamily
    {
        public WoodenRudderLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenRudderTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Rudder Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronGearItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenRudderItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenRudderLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Rudder Large Bulk"), recipeType: typeof(WoodenRudderLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenStrawBedBulkRecipe (Carpenter/Carpentry/WoodenStrawBedBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 5)]  // 1
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Wooden Straw Bed Item")]
    public partial class WoodenStrawBedMediumBulkRecipe : RecipeFamily
    {
        public WoodenStrawBedMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenStrawBedTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Straw Bed Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 40f*BulkRecipeSizes.MediumMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement("HewnLog", 15f*BulkRecipeSizes.MediumMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement("WoodBoard", 15f*BulkRecipeSizes.MediumMultiplier,typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenStrawBedItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier,typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenStrawBedMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Straw Bed Medium Bulk"), recipeType: typeof(WoodenStrawBedMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]  // 1
    // [Ecopedia("Housing Objects", "Bedroom", subPageName: "Wooden Straw Bed Item")]
    public partial class WoodenStrawBedLargeBulkRecipe : RecipeFamily
    {
        public WoodenStrawBedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenStrawBedTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Straw Bed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 40f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)),
                    new IngredientElement("HewnLog", 15f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)), //noloc
                    new IngredientElement("WoodBoard", 15f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenStrawBedItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier,typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenStrawBedLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Straw Bed Large Bulk"), recipeType: typeof(WoodenStrawBedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenTableLampBulkRecipe (Carpenter/Carpentry/WoodenTableLampBulk.cs).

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


    [RequiresSkill(typeof(CarpentrySkill), 7)]	// 6
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Wooden Table Lamp Small Bulk Item")]
    public partial class WoodenTableLampSmallBulkRecipe : RecipeFamily
    {
        public WoodenTableLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenTableLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Table Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 10f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)), // 10 x 10
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Fabric", 6f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenTableLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenTableLampSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Table Lamp Small Bulk"), recipeType: typeof(WoodenTableLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CarpentrySkill), 7)]	// 6
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Wooden Table Lamp Small Bulk Item")]
    public partial class WoodenTableLampLargeBulkRecipe : RecipeFamily
    {
        public WoodenTableLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenTableLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Table Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Lumber", 10f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)), // 10 x 10
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement("Fabric", 6f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenTableLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(CarpentrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenTableLampLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CarpentrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Table Lamp Large Bulk"), recipeType: typeof(WoodenTableLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CompositeLumberBulkRecipe (Carpenter/Composites/CompositeLumberBulk.cs).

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
	//  Composite Lumber in Bulk


    [RequiresSkill(typeof(CompositesSkill), 3)]		// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "Composite Lumber Bulk Item")]
    public partial class CompositeLumberSmallBulkRecipe : RecipeFamily
    {
        public CompositeLumberSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompositeLumberSmallBulk",  //noloc
                displayName: Localizer.DoStr("Composite Lumber Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(CompositesSkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(CompositesSkill)),
                    new IngredientElement("Wood", 1f*BulkRecipeSizes.SmallMultiplier, typeof(CompositesSkill)), //noloc
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.SmallMultiplier, typeof(CompositesSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompositeLumberItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(CompositesSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompositeLumberSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CompositesSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Composite Lumber Small Bulk"), recipeType: typeof(CompositeLumberSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedCarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CompositesSkill), 5)]		// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "Composite Lumber Bulk Item")]
    public partial class CompositeLumberMediumBulkRecipe : RecipeFamily
    {
        public CompositeLumberMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompositeLumberMediumBulk",  //noloc
                displayName: Localizer.DoStr("Composite Lumber Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(CompositesSkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(CompositesSkill)),
                    new IngredientElement("Wood", 1f*BulkRecipeSizes.MediumMultiplier, typeof(CompositesSkill)), //noloc
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.MediumMultiplier, typeof(CompositesSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompositeLumberItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(CompositesSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompositeLumberMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CompositesSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Composite Lumber Medium Bulk"), recipeType: typeof(CompositeLumberMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedCarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BoardBulkRecipe (Carpenter/Logging/BoardBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 3)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Board Bulk Small Item")]
    public partial class BoardSmallBulkRecipe : RecipeFamily
    {
        public BoardSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoardSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Board Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 1f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill)), //noloc	// 1 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)		// 1 x 10 x 2 Boosted
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.6f*BulkRecipeSizes.SmallMultiplier;	// 0.6 x 10
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill));	// 25 x 10
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoardSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill)); 	// 0.2 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Board Small Bulk"), recipeType: typeof(BoardSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 7)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Board Bulk Small Item")]
    public partial class BoardLargeBulkRecipe : RecipeFamily
    {
        public BoardLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoardSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Board Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 1f*BulkRecipeSizes.LargeMultiplier, typeof(LoggingSkill)), //noloc	// 1 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)		// 1 x 10 x 2 Boosted
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.6f*BulkRecipeSizes.LargeMultiplier;	// 0.6 x 10
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier, typeof(LoggingSkill));	// 25 x 10
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoardLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(LoggingSkill)); 	// 0.2 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Board Large Bulk"), recipeType: typeof(BoardLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BoardsBulkRecipe (Carpenter/Logging/BoardsBulk.cs).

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


    [RequiresSkill(typeof(SelfImprovementSkill), 2)]	// 0
    public partial class BoardsSmallBulkRecipe : RecipeFamily
    {
        public BoardsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoardsSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Boards Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.SmallMultiplier,typeof(Skill)), // 2 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),	// 1 x 10 x 2
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.SmallMultiplier);	// 40 x 10
            this.CraftMinutes = CreateCraftTimeValue(0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft);	// 0.2 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boards Small Bulk"), recipeType: typeof(BoardsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WorkbenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SelfImprovementSkill), 7)]	// 0
    public partial class BoardsLargeBulkRecipe : RecipeFamily
    {
        public BoardsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoardsSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Boards Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.LargeMultiplier,typeof(Skill)), // 2 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),	// 1 x 10 x 2
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.LargeMultiplier);	// 40 x 10
            this.CraftMinutes = CreateCraftTimeValue(0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft);	// 0.2 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boards Large Bulk"), recipeType: typeof(BoardsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WorkbenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharcoalBulkRecipe (Carpenter/Logging/CharcoalBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 5)]	// 3
    // [Ecopedia("Items", "Products", subPageName: "Charcoal Bulk Item")]
    public partial class CharcoalSmallBulkRecipe : RecipeFamily
    {
        public CharcoalSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Charcoal SmallBulk",  //noloc
                displayName: Localizer.DoStr("Charcoal Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 7f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharcoalItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharcoalSmallBulkRecipe), start: 1.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charcoal Small Bulk"), recipeType: typeof(CharcoalSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 6)]	// 3
    // [Ecopedia("Items", "Products", subPageName: "Charcoal Bulk Item")]
    public partial class CharcoalMediumBulkRecipe : RecipeFamily
    {
        public CharcoalMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Charcoal MediumBulk",  //noloc
                displayName: Localizer.DoStr("Charcoal Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 7f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharcoalItem>(2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharcoalMediumBulkRecipe), start: 1.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charcoal Medium Bulk"), recipeType: typeof(CharcoalMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DenseCharcoalBulkRecipe (Carpenter/Logging/DenseCharcoalBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 7)]	// 5
    public partial class DenseCharcoalSmallBulkRecipe : RecipeFamily
    {
        public DenseCharcoalSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DenseCharcoalSmallBulk",
                displayName: Localizer.DoStr("Dense Charcoal Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 7f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharcoalItem>(4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DenseCharcoalSmallBulkRecipe), start: 2.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dense Charcoal Small Bulk"), recipeType: typeof(DenseCharcoalSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 7)]	// 5
    public partial class DenseCharcoalMediumBulkRecipe : RecipeFamily
    {
        public DenseCharcoalMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DenseCharcoalMediumBulk",
                displayName: Localizer.DoStr("Dense Charcoal Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 7f*BulkRecipeSizes.MediumMultiplier,typeof(LoggingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharcoalItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.MediumMultiplier,typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DenseCharcoalMediumBulkRecipe), start: 2.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dense Charcoal Medium Bulk"), recipeType: typeof(DenseCharcoalMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DowelBulkRecipe (Carpenter/Logging/DowelBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Dowel Bulk Item")]
    public partial class DowelSmallBulkRecipe : RecipeFamily
    {
        public DowelSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DowelSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Dowel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DowelItem>(16f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DowelSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dowel Small Bulk"), recipeType: typeof(DowelSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 7)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Dowel Bulk Item")]
    public partial class DowelLargeBulkRecipe : RecipeFamily
    {
        public DowelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DowelSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Dowel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.LargeMultiplier,typeof(LoggingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DowelItem>(16f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.LargeMultiplier,typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DowelLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dowel Large Bulk"), recipeType: typeof(DowelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HewnLogBulkRecipe (Carpenter/Logging/HewnLogBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 3)]	// 1
    public partial class HewnLogSmallBulkRecipe : RecipeFamily
    {
        public HewnLogSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HewnLogSmallBulk",  //noloc
                displayName: Localizer.DoStr("Hewn Log Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DowelItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill)),
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HewnLogItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HewnLogSmallBulkRecipe), start: 0.16f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hewn Log Small Bulk"), recipeType: typeof(HewnLogSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 5)]	// 1
    public partial class HewnLogMediumBulkRecipe : RecipeFamily
    {
        public HewnLogMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HewnLogMediumBulk",  //noloc
                displayName: Localizer.DoStr("Hewn Log Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DowelItem), 2f*BulkRecipeSizes.MediumMultiplier,typeof(LoggingSkill)),
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HewnLogItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HewnLogMediumBulkRecipe), start: 0.16f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hewn Log Medium Bulk"), recipeType: typeof(HewnLogMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ParticleBoardsBulkRecipe (Carpenter/Logging/ParticleBoardsBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 7)]	// 5
    public partial class ParticleBoardsSmallBulkRecipe : RecipeFamily
    {
        public ParticleBoardsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ParticleBoardsSmallBulk",  //noloc
                displayName: Localizer.DoStr("Particle Boards Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodPulpItem), 5f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill)),	// 5 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),	// 1 x 25 x 3
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f*BulkRecipeSizes.SmallMultiplier; // 0.1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill));	// 20 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ParticleBoardsSmallBulkRecipe), start: 0.16f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));	// 0.16 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Particle Boards Small Bulk"), recipeType: typeof(ParticleBoardsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 7)]	// 5
    public partial class ParticleBoardsMediumBulkRecipe : RecipeFamily
    {
        public ParticleBoardsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ParticleBoardsMediumBulk",  //noloc
                displayName: Localizer.DoStr("Particle Boards Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodPulpItem), 5f*BulkRecipeSizes.MediumMultiplier,typeof(LoggingSkill)),	// 5 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),	// 1 x 25 x 3
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f*BulkRecipeSizes.MediumMultiplier; // 0.1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.MediumMultiplier,typeof(LoggingSkill));	// 20 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ParticleBoardsMediumBulkRecipe), start: 0.16f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));	// 0.16 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Particle Boards Medium Bulk"), recipeType: typeof(ParticleBoardsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PeatCharcoalBulkRecipe (Carpenter/Logging/PeatCharcoalBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 6)]  // 4
    public partial class PeatCharcoalSmallBulkRecipe : RecipeFamily
    {
        public PeatCharcoalSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PeatCharcoalSmallBulk",  //noloc
                displayName: Localizer.DoStr("Peat Charcoal Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PeatItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharcoalItem>(4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.SmallMultiplier,typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PeatCharcoalSmallBulkRecipe), start: 2.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Peat Charcoal Small Bulk"), recipeType: typeof(PeatCharcoalSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 7)]  // 4
    public partial class PeatCharcoalMediumBulkRecipe : RecipeFamily
    {
        public PeatCharcoalMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PeatCharcoalMediumBulk",  //noloc
                displayName: Localizer.DoStr("Peat Charcoal Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PeatItem), 1f*BulkRecipeSizes.MediumMultiplier,typeof(LoggingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharcoalItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.MediumMultiplier,typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PeatCharcoalMediumBulkRecipe), start: 2.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Peat Charcoal Medium Bulk"), recipeType: typeof(PeatCharcoalMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SawBoardsBulkRecipe (Carpenter/Logging/SawBoardsBulk.cs).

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


	[RequiresSkill(typeof(LoggingSkill), 3)]		// 1
    public partial class SawBoardsSmallBulkRecipe : RecipeFamily
    {
        public SawBoardsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SawBoardsSmallBulk",  //noloc
                displayName: Localizer.DoStr("Saw Boards Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill)), //noloc	// 2 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),		// 3 x 25 x 3 Boosted
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;	// 0.5 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill));	// 20 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SawBoardsSmallBulkRecipe), start: 0.16f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));	// .16 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Saw Boards Small Bulk"), recipeType: typeof(SawBoardsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(LoggingSkill), 5)]		// 1
    public partial class SawBoardsMediumBulkRecipe : RecipeFamily
    {
        public SawBoardsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SawBoardsMediumBulk",  //noloc
                displayName: Localizer.DoStr("Saw Boards Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill)), //noloc	// 2 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoardItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),		// 3 x 25 x 3 Boosted
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;	// 0.5 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill));	// 20 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SawBoardsMediumBulkRecipe), start: 0.16f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));	// .16 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Saw Boards Medium Bulk"), recipeType: typeof(SawBoardsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SawmillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenKeelBulkRecipe (Carpenter/Logging/WoodenKeelBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 6)]  // 2
    public partial class WoodenKeelMediumBulkRecipe : RecipeFamily
    {
        public WoodenKeelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenKeelTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Keel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 8f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenKeelItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenKeelMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Keel Medium Bulk"), recipeType: typeof(WoodenKeelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 7)]  // 2
    public partial class WoodenKeelLargeBulkRecipe : RecipeFamily
    {
        public WoodenKeelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenKeelTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Keel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 8f*BulkRecipeSizes.LargeMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenKeelItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenKeelLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Keel Large Bulk"), recipeType: typeof(WoodenKeelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenMoldBulkRecipe (Carpenter/Logging/WoodenMoldBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 5)]		// 3
    // [Ecopedia("Items", "Products", subPageName: "Wooden Mold Bulk Item")]
    public partial class WoodenMoldSmallBulkRecipe : RecipeFamily
    {
        public WoodenMoldSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenMoldSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Mold Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 2F*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill)),
                    new IngredientElement("WoodBoard", 8F*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenMoldItem>(4F*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1F*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120F*BulkRecipeSizes.SmallMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenMoldSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Mold Small Bulk"), recipeType: typeof(WoodenMoldSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 6)]		// 3
    // [Ecopedia("Items", "Products", subPageName: "Wooden Mold Bulk Item")]
    public partial class WoodenMoldMediumBulkRecipe : RecipeFamily
    {
        public WoodenMoldMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenMoldMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Mold Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NailItem), 2F*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill)),
                    new IngredientElement("WoodBoard", 8F*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenMoldItem>(4F*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1F*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120F*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenMoldMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Mold Medium Bulk"), recipeType: typeof(WoodenMoldMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenOarBulkRecipe (Carpenter/Logging/WoodenOarBulk.cs).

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


    [RequiresSkill(typeof(LoggingSkill), 6)]  // 2
    public partial class WoodenOarMediumBulkRecipe : RecipeFamily
    {
        public WoodenOarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenOarTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Oar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 4f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenOarItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenOarMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Oar Medium Bulk"), recipeType: typeof(WoodenOarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(LoggingSkill), 7)]  // 2
    public partial class WoodenOarLargeBulkRecipe : RecipeFamily
    {
        public WoodenOarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenOarTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Oar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 4f*BulkRecipeSizes.LargeMultiplier, typeof(LoggingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenOarItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(LoggingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenOarLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(LoggingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Oar Large Bulk"), recipeType: typeof(WoodenOarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CelluloseFiberBulkRecipe (Carpenter/PaperMilling/CelluloseFiberBulk.cs).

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


	[RequiresSkill(typeof(PaperMillingSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Cellulose Fiber Item Bulk")]
    public partial class CelluloseFiberSmallBulkRecipe : RecipeFamily
    {
        public CelluloseFiberSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CelluloseFiberBlukSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cellulose Fiber Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("NaturalFiber", 12f*BulkRecipeSizes.SmallMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CelluloseFiberItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CelluloseFiberSmallBulkRecipe), start: 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cellulose Fiber Small Bulk"), recipeType: typeof(CelluloseFiberSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    // removed in 1.0.2 (duplicate size): CelluloseFiberMediumBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CelluloseFiberSBulkRecipe (Carpenter/PaperMilling/CelluloseFiberBulk.cs).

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


    // removed in 1.0.2 (duplicate size): CelluloseFiberSSmallBulkRecipe



    // removed in 1.0.2 (duplicate size): CelluloseFiberSLargeBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LargeFestivePaperLanternBulkRecipe (Carpenter/PaperMilling/LargeFestivePaperLanternBulk.cs).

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


    [RequiresSkill(typeof(PaperMillingSkill), 5)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Large Festive Paper Lantern Tiny Bulk Item")]
    public partial class LargeFestivePaperLanternMediumBulkRecipe : RecipeFamily
    {
        public LargeFestivePaperLanternMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LargeFestivePaperLanternTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Large Festive Paper Lantern Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(CottonFabricItem), 8f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargeFestivePaperLanternItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LargeFestivePaperLanternMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Large Festive Paper Lantern Medium Bulk"), recipeType: typeof(LargeFestivePaperLanternMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaperMillingSkill), 7)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Large Festive Paper Lantern Tiny Bulk Item")]
    public partial class LargeFestivePaperLanternLargeBulkRecipe : RecipeFamily
    {
        public LargeFestivePaperLanternLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LargeFestivePaperLanternTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Large Festive Paper Lantern Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 20f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(CottonFabricItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargeFestivePaperLanternItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LargeFestivePaperLanternLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Large Festive Paper Lantern Large Bulk"), recipeType: typeof(LargeFestivePaperLanternLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LargePaperLanternBulkRecipe (Carpenter/PaperMilling/LargePaperLanternBulk.cs).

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


    [RequiresSkill(typeof(PaperMillingSkill), 5)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Large Paper Lantern Tiny Bulk Item")]
    public partial class LargePaperLanternMediumBulkRecipe : RecipeFamily
    {
        public LargePaperLanternMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LargePaperLanternTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Large Paper Lantern Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(CottonFabricItem), 8f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargePaperLanternItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LargePaperLanternMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Large Paper Lantern Medium Bulk"), recipeType: typeof(LargePaperLanternMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaperMillingSkill), 7)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Large Paper Lantern Tiny Bulk Item")]
    public partial class LargePaperLanternLargeBulkRecipe : RecipeFamily
    {
        public LargePaperLanternLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LargePaperLanternTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Large Paper Lantern Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 20f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(CottonFabricItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LargePaperLanternItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LargePaperLanternLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Large Paper Lantern Large Bulk"), recipeType: typeof(LargePaperLanternLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PaperBulkRecipe (Carpenter/PaperMilling/PaperBulk.cs).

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


    [RequiresSkill(typeof(PaperMillingSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Paper Bulk Item")]
    public partial class PaperSmallBulkRecipe : RecipeFamily
    {
        public PaperSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PaperSmallBulk",  //noloc
                displayName: Localizer.DoStr("Paper Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),	// 2 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PaperItem>(6f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)	// 1 x 25 x 3
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier; // 1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.SmallMultiplier, typeof(PaperMillingSkill)); // 20 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PaperSmallBulkRecipe), start: 0.1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));	// 0.1 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Paper Small Bulk"), recipeType: typeof(PaperSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaperMillingSkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Paper Bulk Item")]
    public partial class PaperMediumBulkRecipe : RecipeFamily
    {
        public PaperMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PaperMediumBulk",  //noloc
                displayName: Localizer.DoStr("Paper Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CelluloseFiberItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),	// 2 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PaperItem>(6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)	// 1 x 25 x 3
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier; // 1 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill)); // 20 x 25
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PaperMediumBulkRecipe), start: 0.1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));	// 0.1 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Paper Medium Bulk"), recipeType: typeof(PaperMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallPaperLanternBulkRecipe (Carpenter/PaperMilling/SmallPaperLanternBulk.cs).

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


    [RequiresSkill(typeof(PaperMillingSkill), 5)]	// 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Small Paper Lantern Tiny Bulk Item")]
    public partial class SmallPaperLanternMediumBulkRecipe : RecipeFamily
    {
        public SmallPaperLanternMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallPaperLanternTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Paper Lantern Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 10f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(CottonFabricItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallPaperLanternItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallPaperLanternMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Paper Lantern Medium Bulk"), recipeType: typeof(SmallPaperLanternMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaperMillingSkill), 7)]	// 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Small Paper Lantern Tiny Bulk Item")]
    public partial class SmallPaperLanternLargeBulkRecipe : RecipeFamily
    {
        public SmallPaperLanternLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallPaperLanternTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Paper Lantern Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 10f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(CottonFabricItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallPaperLanternItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallPaperLanternLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Paper Lantern Large Bulk"), recipeType: typeof(SmallPaperLanternLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WaxedPaperBulkRecipe (Carpenter/PaperMilling/WaxedPaperBulk.cs).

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


    [RequiresSkill(typeof(PaperMillingSkill), 4)]  // 2
    // [Ecopedia("Items", "Products", subPageName: "Waxed Paper Item")]
    public partial class WaxedPaperSmallBulkRecipe : RecipeFamily
    {
        public WaxedPaperSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WaxedPaperSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Waxed Paper Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 10f*BulkRecipeSizes.SmallMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(ParaffinItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WaxedPaperItem>(4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.25f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WaxedPaperSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Waxed Paper Small Bulk"), recipeType: typeof(WaxedPaperSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaperMillingSkill), 7)]  // 2
    // [Ecopedia("Items", "Products", subPageName: "Waxed Paper Item")]
    public partial class WaxedPaperLargeBulkRecipe : RecipeFamily
    {
        public WaxedPaperLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WaxedPaperSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Waxed Paper Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 10f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                    new IngredientElement(typeof(ParaffinItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill), typeof(PaperMillingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WaxedPaperItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.25f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier, typeof(PaperMillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WaxedPaperLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaperMillingSkill), typeof(PaperMillingFocusedSpeedTalent), typeof(PaperMillingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Waxed Paper Large Bulk"), recipeType: typeof(WaxedPaperLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DecorativeHangingBuoyBulkRecipe (Carpenter/Shipwright/DecorativeHangingBuoyBulk.cs).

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


    [RequiresSkill(typeof(ShipwrightSkill), 7)]	// 4
    // [Ecopedia("Housing Objects", "Decoration", subPageName: "Decorative Hanging Buoy Tiny Bulk Item")]
    public partial class DecorativeHangingBuoyMediumBulkRecipe : RecipeFamily
    {
        public DecorativeHangingBuoyMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DecorativeHangingBuoyTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Decorative Hanging Buoy Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 5f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DecorativeHangingBuoyItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DecorativeHangingBuoyMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Decorative Hanging Buoy Medium Bulk"), recipeType: typeof(DecorativeHangingBuoyMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]	// 4
    // [Ecopedia("Housing Objects", "Decoration", subPageName: "Decorative Hanging Buoy Tiny Bulk Item")]
    public partial class DecorativeHangingBuoyLargeBulkRecipe : RecipeFamily
    {
        public DecorativeHangingBuoyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DecorativeHangingBuoyTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Decorative Hanging Buoy Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DecorativeHangingBuoyItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DecorativeHangingBuoyLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Decorative Hanging Buoy Large Bulk"), recipeType: typeof(DecorativeHangingBuoyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DecorativeLifePreserverBulkRecipe (Carpenter/Shipwright/DecorativeLifePreserverBulk.cs).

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


    [RequiresSkill(typeof(ShipwrightSkill), 6)]	// 2
    // [Ecopedia("Housing Objects", "Decoration", subPageName: "Decorative Life Preserver Tiny Bulk Item")]
    public partial class DecorativeLifePreserverMediumBulkRecipe : RecipeFamily
    {
        public DecorativeLifePreserverMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DecorativeLifePreserverTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Decorative Life Preserver Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 5f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DecorativeLifePreserverItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DecorativeLifePreserverMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Decorative Life Preserver Medium Bulk"), recipeType: typeof(DecorativeLifePreserverMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]	// 2
    // [Ecopedia("Housing Objects", "Decoration", subPageName: "Decorative Life Preserver Tiny Bulk Item")]
    public partial class DecorativeLifePreserverLargeBulkRecipe : RecipeFamily
    {
        public DecorativeLifePreserverLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DecorativeLifePreserverTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Decorative Life Preserver Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DecorativeLifePreserverItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DecorativeLifePreserverLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Decorative Life Preserver Large Bulk"), recipeType: typeof(DecorativeLifePreserverLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HempMooringRopeBulkRecipe (Carpenter/Shipwright/HempMooringRopeBulk.cs).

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


    [RequiresSkill(typeof(ShipwrightSkill), 3)]  // 1
    public partial class HempMooringRopeSmallBulkRecipe : RecipeFamily
    {
        public HempMooringRopeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HempMooringRopeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Hemp Mooring Rope Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HempMooringRopeItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HempMooringRopeSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hemp Mooring Rope Small Bulk"), recipeType: typeof(HempMooringRopeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]  // 1
    public partial class HempMooringRopeLargeBulkRecipe : RecipeFamily
    {
        public HempMooringRopeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HempMooringRopeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Hemp Mooring Rope Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HempMooringRopeItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HempMooringRopeLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hemp Mooring Rope Large Bulk"), recipeType: typeof(HempMooringRopeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronHullSheetBulkRecipe (Carpenter/Shipwright/IronHullSheetBulk.cs).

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


    [RequiresSkill(typeof(ShipwrightSkill), 7)]  // 5
    // [Ecopedia("Items", "Products", subPageName: "Iron Hull Sheet Item")]
    public partial class IronHullSheetSmallBulkRecipe : RecipeFamily
    {
        public IronHullSheetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronHullSheetSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Iron Hull Sheet Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(ShipwrightSkill)),
                    new IngredientElement(typeof(ScrewsItem), 4f*BulkRecipeSizes.SmallMultiplier,typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronHullSheetItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier,typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronHullSheetSmallBulkRecipe), start: 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Hull Sheet Small Bulk"), recipeType: typeof(IronHullSheetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MediumShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]  // 5
    // [Ecopedia("Items", "Products", subPageName: "Iron Hull Sheet Item")]
    public partial class IronHullSheetLargeBulkRecipe : RecipeFamily
    {
        public IronHullSheetLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronHullSheetSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Iron Hull Sheet Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 2f*BulkRecipeSizes.LargeMultiplier,typeof(ShipwrightSkill)),
                    new IngredientElement(typeof(ScrewsItem), 4f*BulkRecipeSizes.LargeMultiplier,typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronHullSheetItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier,typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronHullSheetLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Hull Sheet Large Bulk"), recipeType: typeof(IronHullSheetLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MediumShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MetalRudderBulkRecipe (Carpenter/Shipwright/MetalRudderBulk.cs).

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


    [RequiresSkill(typeof(ShipwrightSkill), 7)]  // 5
    public partial class MetalRudderMediumBulkRecipe : RecipeFamily
    {
        public MetalRudderMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MetalRudderTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Metal Rudder Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill)),
                    new IngredientElement(typeof(ScrewsItem), 8f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill)),
                    new IngredientElement(typeof(IronGearItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MetalRudderItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MetalRudderMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Metal Rudder Medium Bulk"), recipeType: typeof(MetalRudderMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MediumShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]  // 5
    public partial class MetalRudderLargeBulkRecipe : RecipeFamily
    {
        public MetalRudderLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MetalRudderTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Metal Rudder Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                    new IngredientElement(typeof(ScrewsItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                    new IngredientElement(typeof(IronGearItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MetalRudderItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MetalRudderLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Metal Rudder Large Bulk"), recipeType: typeof(MetalRudderLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MediumShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NylonMooringRopeBulkRecipe (Carpenter/Shipwright/NylonMooringRopeBulk.cs).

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


    [RequiresSkill(typeof(ShipwrightSkill), 5)]  // 3
    // [Ecopedia("Items", "Products", subPageName: "Nylon Mooring Rope Item")]
    public partial class NylonMooringRopeSmallBulkRecipe : RecipeFamily
    {
        public NylonMooringRopeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonMooringRopeSmallBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Mooring Rope Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonThreadItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonMooringRopeItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(220f*BulkRecipeSizes.SmallMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonMooringRopeSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Mooring Rope Small Bulk"), recipeType: typeof(NylonMooringRopeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]  // 3
    // [Ecopedia("Items", "Products", subPageName: "Nylon Mooring Rope Item")]
    public partial class NylonMooringRopeLargeBulkRecipe : RecipeFamily
    {
        public NylonMooringRopeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonMooringRopeLargeBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Mooring Rope Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonThreadItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonMooringRopeItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(220f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonMooringRopeLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Mooring Rope Large Bulk"), recipeType: typeof(NylonMooringRopeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for OutpostNettingBulkRecipe (Carpenter/Shipwright/OutpostNettingBulk.cs).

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
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(ShipwrightSkill), 5)]  // 1
    // [Ecopedia("Crafted Objects", "Storage", subPageName: "Outpost Netting Item")]
    public partial class OutpostNettingMediumBulkRecipe : RecipeFamily
    {
        public OutpostNettingMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OutpostNettingTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Outpost Netting Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HempMooringRopeItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill)),
                    new IngredientElement("HewnLog", 8f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OutpostNettingItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OutpostNettingMediumBulkRecipe), start: 5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Outpost Netting Medium Bulk"), recipeType: typeof(OutpostNettingMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]  // 1
    // [Ecopedia("Crafted Objects", "Storage", subPageName: "Outpost Netting Item")]
    public partial class OutpostNettingLargeBulkRecipe : RecipeFamily
    {
        public OutpostNettingLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OutpostNettingTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Outpost Netting Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HempMooringRopeItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                    new IngredientElement("HewnLog", 8f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OutpostNettingItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OutpostNettingLargeBulkRecipe), start: 5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Outpost Netting Large Bulk"), recipeType: typeof(OutpostNettingLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenHullPlanksBulkRecipe (Carpenter/Shipwright/WoodenHullPlanksBulk.cs).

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


    [RequiresSkill(typeof(ShipwrightSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Wooden Hull Planks Bulk Item")]
    public partial class WoodenHullPlanksSmallBulkRecipe : RecipeFamily
    {
        public WoodenHullPlanksSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenHullPlanksSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Hull Planks Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 4f*BulkRecipeSizes.SmallMultiplier,typeof(ShipwrightSkill)),
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.SmallMultiplier,typeof(ShipwrightSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenHullPlanksItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenHullPlanksSmallBulkRecipe), start: 1F*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Hull Planks Small Bulk"), recipeType: typeof(WoodenHullPlanksSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ShipwrightSkill), 7)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Wooden Hull Planks Bulk Item")]
    public partial class WoodenHullPlanksLargeBulkRecipe : RecipeFamily
    {
        public WoodenHullPlanksLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenHullPlanksLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Hull Planks Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 4f*BulkRecipeSizes.LargeMultiplier,typeof(ShipwrightSkill)),
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.LargeMultiplier,typeof(ShipwrightSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenHullPlanksItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(ShipwrightSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenHullPlanksLargeBulkRecipe), start: 1F*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ShipwrightSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Hull Planks Large Bulk"), recipeType: typeof(WoodenHullPlanksLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallShipyardObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
