// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Engineer recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AsphaltConcreteBulkRecipe (Engineer/BasicEngineer/AsphaltConcreteBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 3)]	// 1
    // [Ecopedia("Blocks", "Roads", subPageName: "Asphalt Concrete Item")]
    public partial class AsphaltConcreteSmallBulkRecipe : RecipeFamily
    {
        public AsphaltConcreteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Asphalt Concrete SmallBulk",  //noloc
                displayName: Localizer.DoStr("Asphalt Concrete Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CementItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement("CrushedRock", 10f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AsphaltConcreteItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput*2)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AsphaltConcreteSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Asphalt Concrete Small Bulk"), recipeType: typeof(AsphaltConcreteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BasicEngineeringSkill), 5)]	// 1
    // [Ecopedia("Blocks", "Roads", subPageName: "Asphalt Concrete Item")]
    public partial class AsphaltConcreteMediumBulkRecipe : RecipeFamily
    {
        public AsphaltConcreteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Asphalt Concrete MediumBulk",  //noloc
                displayName: Localizer.DoStr("Asphalt Concrete Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CementItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement("CrushedRock", 10f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AsphaltConcreteItem>(2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput*2)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AsphaltConcreteMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Asphalt Concrete Medium Bulk"), recipeType: typeof(AsphaltConcreteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CarbonFilterBulkRecipe (Engineer/BasicEngineer/CarbonFilterBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Carbon Filter Item")]
    public partial class CarbonFilterSmallBulkRecipe : RecipeFamily
    {
        public CarbonFilterSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CarbonFilterSmallBulk",  //noloc
                displayName: Localizer.DoStr("Carbon Filter Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(LinenFabricItem), 6f*BulkRecipeSizes.SmallMultiplier,typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(CharcoalPowderItem), 20f*BulkRecipeSizes.SmallMultiplier,typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CarbonFilterItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier,typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CarbonFilterSmallBulkRecipe), start: 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Carbon Filter Small Bulk"), recipeType: typeof(CarbonFilterSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BasicEngineeringSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Carbon Filter Item")]
    public partial class CarbonFilterMediumBulkRecipe : RecipeFamily
    {
        public CarbonFilterMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CarbonFilterMediumBulk",  //noloc
                displayName: Localizer.DoStr("Carbon Filter Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 2f*BulkRecipeSizes.MediumMultiplier,typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(LinenFabricItem), 6f*BulkRecipeSizes.MediumMultiplier,typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(CharcoalPowderItem), 20f*BulkRecipeSizes.MediumMultiplier,typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CarbonFilterItem>(2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier,typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CarbonFilterMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Carbon Filter Medium Bulk"), recipeType: typeof(CarbonFilterMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronWheelBulkRecipe (Engineer/BasicEngineer/IronWheelBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 6)]  // 3
    // [Ecopedia("Items", "Products", subPageName: "Iron Wheel Tiny Bulk Item")]
    public partial class IronWheelMediumBulkRecipe : RecipeFamily
    {
        public IronWheelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronWheelTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Iron Wheel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronWheelItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronWheelMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Wheel Medium Bulk"), recipeType: typeof(IronWheelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BasicEngineeringSkill), 7)]  // 3
    // [Ecopedia("Items", "Products", subPageName: "Iron Wheel Tiny Bulk Item")]
    public partial class IronWheelLargeBulkRecipe : RecipeFamily
    {
        public IronWheelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronWheelTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Iron Wheel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronWheelItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f*BulkRecipeSizes.LargeMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronWheelLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Wheel Large Bulk"), recipeType: typeof(IronWheelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MagnetBulkRecipe (Engineer/BasicEngineer/MagnetBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 3)] // 1
    public partial class MagnetSmallBulkRecipe : RecipeFamily
    {
        public MagnetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MagnetSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Magnet Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 4.0f*BulkRecipeSizes.SmallMultiplier,typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(IronOxideItem), 4.0f*BulkRecipeSizes.SmallMultiplier,typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MagnetItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90.0f*BulkRecipeSizes.SmallMultiplier,typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MagnetSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Magnet Small Bulk"), recipeType: typeof(MagnetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BasicEngineeringSkill), 7)] // 1
    public partial class MagnetLargeBulkRecipe : RecipeFamily
    {
        public MagnetLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MagnetSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Magnet Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 4.0f*BulkRecipeSizes.LargeMultiplier,typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(IronOxideItem), 4.0f*BulkRecipeSizes.LargeMultiplier,typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MagnetItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90.0f*BulkRecipeSizes.LargeMultiplier,typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MagnetLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Magnet Large Bulk"), recipeType: typeof(MagnetLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for StoneRoadBulkRecipe (Engineer/BasicEngineer/StoneRoadBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 3)]	// 1
    // [Ecopedia("Blocks", "Roads", subPageName: "Stone Road Item")]
    public partial class StoneRoadSmallBulkRecipe : RecipeFamily
    {
        public StoneRoadSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StoneRoadSmallBulk",  //noloc
                displayName: Localizer.DoStr("Stone Road Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(MortarItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement("CrushedRock", 2f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StoneRoadItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StoneRoadSmallBulkRecipe), start: 0.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Stone Road Small Bulk"), recipeType: typeof(StoneRoadSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BasicEngineeringSkill), 5)]	// 1
    // [Ecopedia("Blocks", "Roads", subPageName: "Stone Road Item")]
    public partial class StoneRoadMediumBulkRecipe : RecipeFamily
    {
        public StoneRoadMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StoneRoadMediumBulk",  //noloc
                displayName: Localizer.DoStr("Stone Road Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(MortarItem), 3f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement("CrushedRock", 2f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StoneRoadItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StoneRoadMediumBulkRecipe), start: 0.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Stone Road Medium Bulk"), recipeType: typeof(StoneRoadMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WaterwheelBulkRecipe (Engineer/BasicEngineer/WaterwheelBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 3)]	// 1
    // [Ecopedia("Crafted Objects", "Power Generation", subPageName: "Waterwheel Item Bulk")]
    public partial class WaterwheelSmallBulkRecipe : RecipeFamily
    {
        public WaterwheelSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WaterwheelSmallBulk",  //noloc
                displayName: Localizer.DoStr("Waterwheel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodenHullPlanksItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(LubricantItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement("HewnLog", 10f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WaterwheelItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WaterwheelSmallBulkRecipe), start: 5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Waterwheel Small Bulk"), recipeType: typeof(WaterwheelSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    // removed in 1.0.2 (duplicate size): WaterwheelMediumBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WaterwheelSBulkRecipe (Engineer/BasicEngineer/WaterwheelSmallBulk.cs).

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


    // removed in 1.0.2 (duplicate size): WaterwheelSSmallBulkRecipe



    // removed in 1.0.2 (duplicate size): WaterwheelSLargeBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WindmillBulkRecipe (Engineer/BasicEngineer/WindmillBulk.cs).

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
    using static Eco.Gameplay.Components.PartsComponent;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BasicEngineeringSkill), 3)]	// 1
    [Ecopedia("Crafted Objects", "Power Generation", subPageName: "Windmill Item Bulk")]
    public partial class WindmillSmallBulkRecipe : RecipeFamily
    {
        public WindmillSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WindmillSmallBulk",  //noloc
                displayName: Localizer.DoStr("Windmill Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenFabricItem), 12f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement(typeof(LubricantItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)),
                    new IngredientElement("HewnLog", 15f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill)), //noloc
				},
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WindmillItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WindmillSmallBulkRecipe), start: 5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Windmill Small Bulk"), recipeType: typeof(WindmillSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    // removed in 1.0.2 (duplicate size): WindmillMediumBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WindmillSBulkRecipe (Engineer/BasicEngineer/WindmillSmallBulk.cs).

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
    using static Eco.Gameplay.Components.PartsComponent;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    // removed in 1.0.2 (duplicate size): WindmillSSmallBulkRecipe



    // removed in 1.0.2 (duplicate size): WindmillSLargeBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenGearBulkRecipe (Engineer/BasicEngineer/WoodenGearBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Wooden Gear Bulk Item")]
    public partial class WoodenGearMediumBulkRecipe : RecipeFamily
    {
        public WoodenGearMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenGearTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Gear Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 4f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenGearItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenGearMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Gear Medium Bulk"), recipeType: typeof(WoodenGearMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BasicEngineeringSkill), 7)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Wooden Gear Bulk Item")]
    public partial class WoodenGearLargeBulkRecipe : RecipeFamily
    {
        public WoodenGearLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenGearTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Gear Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 4f*BulkRecipeSizes.LargeMultiplier, typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenGearItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.LargeMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenGearLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Gear Large Bulk"), recipeType: typeof(WoodenGearLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CarpentryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodenWheelBulkRecipe (Engineer/BasicEngineer/WoodenWheelBulk.cs).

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


    [RequiresSkill(typeof(BasicEngineeringSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Wooden Wheel Tiny Bulk Item")]
    public partial class WoodenWheelMediumBulkRecipe : RecipeFamily
    {
        public WoodenWheelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenWheelTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Wheel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 4f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenWheelItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.MediumMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenWheelMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Wheel Medium Bulk"), recipeType: typeof(WoodenWheelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BasicEngineeringSkill), 7)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Wooden Wheel Tiny Bulk Item")]
    public partial class WoodenWheelLargeBulkRecipe : RecipeFamily
    {
        public WoodenWheelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodenWheelTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wooden Wheel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 4f*BulkRecipeSizes.LargeMultiplier, typeof(BasicEngineeringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodenWheelItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.LargeMultiplier, typeof(BasicEngineeringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodenWheelLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BasicEngineeringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wooden Wheel Large Bulk"), recipeType: typeof(WoodenWheelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(WainwrightTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AdvancedCircuitBulkRecipe (Engineer/Electronics/AdvancedCircuitBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 4)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Advanced Circuit Bulk Item")]
    public partial class AdvancedCircuitSmallBulkRecipe : RecipeFamily
    {
        public AdvancedCircuitSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AdvancedCircuitSmallBulk",  //noloc
                displayName: Localizer.DoStr("Advanced Circuit Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(InsulatedCopperWiringItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldWiringItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 10f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SubstrateItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(ChemicalWaste), 0.1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AdvancedCircuitItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(85f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AdvancedCircuitSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Advanced Circuit Small Bulk"), recipeType: typeof(AdvancedCircuitSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 6)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Advanced Circuit Bulk Item")]
    public partial class AdvancedCircuitMediumBulkRecipe : RecipeFamily
    {
        public AdvancedCircuitMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AdvancedCircuitMediumBulk",  //noloc
                displayName: Localizer.DoStr("Advanced Circuit Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(InsulatedCopperWiringItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldWiringItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 10f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SubstrateItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(ChemicalWaste), 0.1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AdvancedCircuitItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(85f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AdvancedCircuitMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Advanced Circuit Medium Bulk"), recipeType: typeof(AdvancedCircuitMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BasicCircuitBulkRecipe (Engineer/Electronics/BasicCircuitBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Basic Circuit Item")]
    public partial class BasicCircuitSmallBulkRecipe : RecipeFamily
    {
        public BasicCircuitSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BasicCircuitSmallBulk",  //noloc
                displayName: Localizer.DoStr("Basic Circuit Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 10f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicCircuitItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BasicCircuitSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Basic Circuit Small Bulk"), recipeType: typeof(BasicCircuitSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 5)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Basic Circuit Item")]
    public partial class BasicCircuitMediumBulkRecipe : RecipeFamily
    {
        public BasicCircuitMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BasicCircuitMediumBulk",  //noloc
                displayName: Localizer.DoStr("Basic Circuit Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 10f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement("WoodBoard", 4f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicCircuitItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BasicCircuitMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Basic Circuit Medium Bulk"), recipeType: typeof(BasicCircuitMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BlastingCapBulkRecipe (Engineer/Electronics/BlastingCapBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 6)]  // 2
    // [Ecopedia("Items", "Products", subPageName: "Blasting Cap Item")]
    public partial class BlastingCapMediumBulkRecipe : RecipeFamily
    {
        public BlastingCapMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BlastingCapTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Blasting Cap Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperPlateItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(InsulatedCopperWiringItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(EthanolItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(NitricAcidItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BlastingCapItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BlastingCapMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Blasting Cap Medium Bulk"), recipeType: typeof(BlastingCapMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]  // 2
    // [Ecopedia("Items", "Products", subPageName: "Blasting Cap Item")]
    public partial class BlastingCapLargeBulkRecipe : RecipeFamily
    {
        public BlastingCapLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BlastingCapTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Blasting Cap Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperPlateItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(InsulatedCopperWiringItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(EthanolItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(NitricAcidItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BlastingCapItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BlastingCapLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Blasting Cap Large Bulk"), recipeType: typeof(BlastingCapLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CeramicFuseBulkRecipe (Engineer/Electronics/FuseBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 5)]  // 1
    public partial class CeramicFuseMediumBulkRecipe : RecipeFamily
    {
        public CeramicFuseMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicFuseTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Fuse Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 1f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 2f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FuseItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicFuseMediumBulkRecipe), start: 0.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Fuse Medium Bulk"), recipeType: typeof(CeramicFuseMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]  // 1
    public partial class CeramicFuseLargeBulkRecipe : RecipeFamily
    {
        public CeramicFuseLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicFuseTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Fuse Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 1f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 2f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FuseItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicFuseLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Fuse Large Bulk"), recipeType: typeof(CeramicFuseLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ElectricMotorBulkRecipe (Engineer/Electronics/ElectricMotorBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Electric Motor Small Bulk Item")]
    public partial class ElectricMotorSmallBulkRecipe : RecipeFamily
    {
        public ElectricMotorSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElectricMotorSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Electric Motor Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicCircuitItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 10f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElectricMotorItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElectricMotorSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Electric Motor Small Bulk"), recipeType: typeof(ElectricMotorSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Electric Motor Small Bulk Item")]
    public partial class ElectricMotorLargeBulkRecipe : RecipeFamily
    {
        public ElectricMotorLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElectricMotorSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Electric Motor Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicCircuitItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 10f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElectricMotorItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElectricMotorLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Electric Motor Large Bulk"), recipeType: typeof(ElectricMotorLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ElectricWallLampBulkRecipe (Engineer/Electronics/ElectricWallLampBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 3)]	// 1
    [Ecopedia("Housing Objects", "Lighting", subPageName: "Electric Wall Lamp Item Small Bulk")]
    public partial class ElectricWallLampSmallBulkRecipe : RecipeFamily
    {
        public ElectricWallLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElectricWallLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Electric Wall Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElectricWallLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElectricWallLampSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Electric Wall Lamp Small Bulk"), recipeType: typeof(ElectricWallLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 1
    [Ecopedia("Housing Objects", "Lighting", subPageName: "Electric Wall Lamp Item Small Bulk")]
    public partial class ElectricWallLampLargeBulkRecipe : RecipeFamily
    {
        public ElectricWallLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElectricWallLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Electric Wall Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElectricWallLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElectricWallLampLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Electric Wall Lamp Large Bulk"), recipeType: typeof(ElectricWallLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for EtchedAdvancedCircuitBulkRecipe (Engineer/Electronics/EtchedAdvancedCircuitBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 5)]  // 3
    public partial class EtchedAdvancedCircuitSmallBulkRecipe : RecipeFamily
    {
        public EtchedAdvancedCircuitSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "EtchedAdvancedCircuitSmallBulk",  //noloc
                displayName: Localizer.DoStr("Etched Advanced Circuit Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(InsulatedCopperWiringItem), 8f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldWiringItem), 8f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 20f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SubstrateItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(NitricAcidItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                },
                  garbages: new List<GarbageOutput>
                {
                },
              items: new List<CraftingElement>
                {
                    new CraftingElement<AdvancedCircuitItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EtchedAdvancedCircuitSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Etched Advanced Circuit Small Bulk"), recipeType: typeof(EtchedAdvancedCircuitSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 6)]  // 3
    public partial class EtchedAdvancedCircuitMediumBulkRecipe : RecipeFamily
    {
        public EtchedAdvancedCircuitMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "EtchedAdvancedCircuitMediumBulk",  //noloc
                displayName: Localizer.DoStr("Etched Advanced Circuit Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(InsulatedCopperWiringItem), 8f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldWiringItem), 8f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 20f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SubstrateItem), 2f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(NitricAcidItem), 2f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                },
                  garbages: new List<GarbageOutput>
                {
                },
              items: new List<CraftingElement>
                {
                    new CraftingElement<AdvancedCircuitItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EtchedAdvancedCircuitMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Etched Advanced Circuit Medium Bulk"), recipeType: typeof(EtchedAdvancedCircuitMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for EtchedBasicCircuitBulkRecipe (Engineer/Electronics/EtchedBasicCircuitBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 5)]  // 3
    public partial class EtchedBasicCircuitSmallBulkRecipe : RecipeFamily
    {
        public EtchedBasicCircuitSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "EtchedBasicCircuitSmallBulk",  //noloc
                displayName: Localizer.DoStr("Etched Basic Circuit Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 12f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 20f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(NitricAcidItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement("WoodBoard", 6f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicCircuitItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(90f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EtchedBasicCircuitSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Etched Basic Circuit Small Bulk"), recipeType: typeof(EtchedBasicCircuitSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 6)]  // 3
    public partial class EtchedBasicCircuitMediumBulkRecipe : RecipeFamily
    {
        public EtchedBasicCircuitMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "EtchedBasicCircuitMediumBulk",  //noloc
                displayName: Localizer.DoStr("Etched Basic Circuit Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperWiringItem), 12f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GoldFlakesItem), 20f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(NitricAcidItem), 1f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement("WoodBoard", 6f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicCircuitItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(90f*BulkRecipeSizes.MediumMultiplier,typeof(ElectronicsSkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EtchedBasicCircuitMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Etched Basic Circuit Medium Bulk"), recipeType: typeof(EtchedBasicCircuitMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FuseBulkRecipe (Engineer/Electronics/FuseBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 5)]  // 1
    [Ecopedia("Items", "Products", subPageName: "Fuse Tiny Bulk Item")]
    public partial class FuseMediumBulkRecipe : RecipeFamily
    {
        public FuseMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FuseTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fuse Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FuseItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FuseMediumBulkRecipe), start: 0.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fuse Medium Bulk"), recipeType: typeof(FuseMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]  // 1
    [Ecopedia("Items", "Products", subPageName: "Fuse Tiny Bulk Item")]
    public partial class FuseLargeBulkRecipe : RecipeFamily
    {
        public FuseLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FuseTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fuse Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FuseItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FuseLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fuse Large Bulk"), recipeType: typeof(FuseLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GoldFlakesBulkRecipe (Engineer/Electronics/GoldFlakesBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Gold Flakes Item Bulk")]
    public partial class GoldFlakesSmallBulkRecipe : RecipeFamily
    {
        public GoldFlakesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldFlakesSmallBulk",  //noloc
                displayName: Localizer.DoStr("Gold Flakes Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldBarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldFlakesItem>(8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldFlakesSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Flakes Small Bulk"), recipeType: typeof(GoldFlakesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Gold Flakes Item Bulk")]
    public partial class GoldFlakesMediumBulkRecipe : RecipeFamily
    {
        public GoldFlakesMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldFlakesMediumBulk",  //noloc
                displayName: Localizer.DoStr("Gold Flakes Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldBarItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldFlakesItem>(8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldFlakesMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Flakes Medium Bulk"), recipeType: typeof(GoldFlakesMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ModernDoubleStreetLightSBulkRecipe (Engineer/Electronics/ModernDoubleStreetLightBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Modern Double Street Light Item Small Bulk")]
    public partial class ModernDoubleStreetLightSSmallBulkRecipe : RecipeFamily
    {
        public ModernDoubleStreetLightSSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernDoubleStreetLightSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Modern Double Street Light Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPlateItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 10f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 2f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernDoubleStreetLightItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(140f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernDoubleStreetLightSSmallBulkRecipe), start: 6f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Double Street Light Small Bulk"), recipeType: typeof(ModernDoubleStreetLightSSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Modern Double Street Light Item Small Bulk")]
    public partial class ModernDoubleStreetLightSLargeBulkRecipe : RecipeFamily
    {
        public ModernDoubleStreetLightSLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernDoubleStreetLightSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Modern Double Street Light Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPlateItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 10f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 2f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernDoubleStreetLightItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(140f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernDoubleStreetLightSLargeBulkRecipe), start: 6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Double Street Light Large Bulk"), recipeType: typeof(ModernDoubleStreetLightSLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ModernStreetLightBulkRecipe (Engineer/Electronics/ModernStreetLightBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Modern Street Light Item Bulk")]
    public partial class ModernStreetLightSmallBulkRecipe : RecipeFamily
    {
        public ModernStreetLightSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernStreetLightSmallBulk",  //noloc
                displayName: Localizer.DoStr("Modern Street Light Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPlateItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernStreetLightItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernStreetLightSmallBulkRecipe), start: 6f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Street Light Small Bulk"), recipeType: typeof(ModernStreetLightSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Modern Street Light Item Bulk")]
    public partial class ModernStreetLightMediumBulkRecipe : RecipeFamily
    {
        public ModernStreetLightMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernStreetLightMediumBulk",  //noloc
                displayName: Localizer.DoStr("Modern Street Light Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPlateItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernStreetLightItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernStreetLightMediumBulkRecipe), start: 6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Street Light Medium Bulk"), recipeType: typeof(ModernStreetLightMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelAbstractFixtureBulkRecipe (Engineer/Electronics/SteelAbstractFixtureBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 5)]  // 3
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Abstract Fixture Item")]
    public partial class SteelAbstractFixtureSmallBulkRecipe : RecipeFamily
    {
        public SteelAbstractFixtureSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelAbstractFixtureSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Abstract Fixture Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement("CompositeLumber", 8f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)), //noloc
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelAbstractFixtureItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelAbstractFixtureSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Abstract Fixture Small Bulk"), recipeType: typeof(SteelAbstractFixtureSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]  // 3
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Abstract Fixture Item")]
    public partial class SteelAbstractFixtureLargeBulkRecipe : RecipeFamily
    {
        public SteelAbstractFixtureLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelAbstractFixtureSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Abstract Fixture Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement("CompositeLumber", 8f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)), //noloc
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelAbstractFixtureItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelAbstractFixtureLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Abstract Fixture Large Bulk"), recipeType: typeof(SteelAbstractFixtureLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelCeilingLightBulkRecipe (Engineer/Electronics/SteelCeilingLightBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 3)]	// 1
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Ceiling Light Item Bulk")]
    public partial class SteelCeilingLightSmallBulkRecipe : RecipeFamily
    {
        public SteelCeilingLightSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelCeilingLightSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Ceiling Light Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelCeilingLightItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier; // 5 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelCeilingLightSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Ceiling Light Small Bulk"), recipeType: typeof(SteelCeilingLightSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 5)]	// 1
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Ceiling Light Item Bulk")]
    public partial class SteelCeilingLightMediumBulkRecipe : RecipeFamily
    {
        public SteelCeilingLightMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelCeilingLightMediumBulk",  //noloc
                displayName: Localizer.DoStr("Steel Ceiling Light Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelCeilingLightItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.MediumMultiplier; // 5 x 25
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelCeilingLightMediumBulkRecipe), start: 4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Ceiling Light Medium Bulk"), recipeType: typeof(SteelCeilingLightMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelFloorLampBulkRecipe (Engineer/Electronics/SteelFloorLampBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 4)]	// 2
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Floor Lamp Item Small Bulk")]
    public partial class SteelFloorLampSmallBulkRecipe : RecipeFamily
    {
        public SteelFloorLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelFloorLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Floor Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelFloorLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)	// 1 x 10 x 2
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelFloorLampSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Floor Lamp Small Bulk"), recipeType: typeof(SteelFloorLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 2
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Floor Lamp Item Small Bulk")]
    public partial class SteelFloorLampLargeBulkRecipe : RecipeFamily
    {
        public SteelFloorLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelFloorLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Floor Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelFloorLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)	// 1 x 10 x 2
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelFloorLampLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Floor Lamp Large Bulk"), recipeType: typeof(SteelFloorLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelHangingLampBulkRecipe (Engineer/Electronics/SteelHangingLampBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 6)]  // 4
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Hanging Lamp Item")]
    public partial class SteelHangingLampSmallBulkRecipe : RecipeFamily
    {
        public SteelHangingLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelHangingLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Hanging Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement("CompositeLumber", 6f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)), //noloc
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelHangingLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelHangingLampSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Hanging Lamp Small Bulk"), recipeType: typeof(SteelHangingLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]  // 4
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Hanging Lamp Item")]
    public partial class SteelHangingLampLargeBulkRecipe : RecipeFamily
    {
        public SteelHangingLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelHangingLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Hanging Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement("CompositeLumber", 6f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)), //noloc
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelHangingLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelHangingLampLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Hanging Lamp Large Bulk"), recipeType: typeof(SteelHangingLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelKitchenLampBulkRecipe (Engineer/Electronics/SteelKitchenLampBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 5)]  // 3
    // [Ecopedia("Housing Objects", "Kitchen", subPageName: "Steel Kitchen Lamp Item")]
    public partial class SteelKitchenLampSmallBulkRecipe : RecipeFamily
    {
        public SteelKitchenLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelKitchenLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Kitchen Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 6f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 4f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelKitchenLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelKitchenLampSmallBulkRecipe), start: 3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Kitchen Lamp Small Bulk"), recipeType: typeof(SteelKitchenLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]  // 3
    // [Ecopedia("Housing Objects", "Kitchen", subPageName: "Steel Kitchen Lamp Item")]
    public partial class SteelKitchenLampLargeBulkRecipe : RecipeFamily
    {
        public SteelKitchenLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelKitchenLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Kitchen Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 6f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 4f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelKitchenLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelKitchenLampLargeBulkRecipe), start: 3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Kitchen Lamp Large Bulk"), recipeType: typeof(SteelKitchenLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelTableLampBulkRecipe (Engineer/Electronics/SteelTableLampBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 4)]	// 2
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Table Lamp Item Small Bulk")]
    public partial class SteelTableLampSmallBulkRecipe : RecipeFamily
    {
        public SteelTableLampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelTableLampSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Table Lamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelTableLampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelTableLampSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Table Lamp Small Bulk"), recipeType: typeof(SteelTableLampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 2
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Steel Table Lamp Item Small Bulk")]
    public partial class SteelTableLampLargeBulkRecipe : RecipeFamily
    {
        public SteelTableLampLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelTableLampSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Table Lamp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelTableLampItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelTableLampLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Table Lamp Large Bulk"), recipeType: typeof(SteelTableLampLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for StreetlampBulkRecipe (Engineer/Electronics/StreetlampBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Streetlamp Item Bulk")]
    public partial class StreetlampSmallBulkRecipe : RecipeFamily
    {
        public StreetlampSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StreetlampSmallBulk",  //noloc
                displayName: Localizer.DoStr("Streetlamp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 12f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GlassItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StreetlampItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StreetlampSmallBulkRecipe), start: 6f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Streetlamp Small Bulk"), recipeType: typeof(StreetlampSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Housing Objects", "Lighting", subPageName: "Streetlamp Item Bulk")]
    public partial class StreetlampMediumBulkRecipe : RecipeFamily
    {
        public StreetlampMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StreetlampMediumBulk",  //noloc
                displayName: Localizer.DoStr("Streetlamp Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 12f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(GlassItem), 5f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LightBulbItem), 1f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StreetlampItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StreetlampMediumBulkRecipe), start: 6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Streetlamp Medium Bulk"), recipeType: typeof(StreetlampMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SubstrateBulkRecipe (Engineer/Electronics/SubstrateBulk.cs).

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


    [RequiresSkill(typeof(ElectronicsSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Substrate Bulk Item")]
    public partial class SubstrateSmallBulkRecipe : RecipeFamily
    {
        public SubstrateSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Substrate SmallBulk",  //noloc
                displayName: Localizer.DoStr("Substrate Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiberglassItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(EpoxyItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SubstrateItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SubstrateSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Substrate Small Bulk"), recipeType: typeof(SubstrateSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Substrate Bulk Item")]
    public partial class SubstrateMediumBulkRecipe : RecipeFamily
    {
        public SubstrateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Substrate MediumBulk",  //noloc
                displayName: Localizer.DoStr("Substrate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiberglassItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(EpoxyItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SubstrateItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SubstrateMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Substrate Medium Bulk"), recipeType: typeof(SubstrateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectronicsAssemblyObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WindTurbineBulkRecipe (Engineer/Electronics/WindTurbineBulk.cs).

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
    using static Eco.Gameplay.Components.PartsComponent;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Crafted Objects", "Power Generation", subPageName: "Wind Turbine Item Small Bulk")]
    public partial class WindTurbineSmallBulkRecipe : RecipeFamily
    {
        public WindTurbineSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WindTurbineSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wind Turbine Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPlateItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SteelGearboxItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(AdvancedCircuitItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(ServoItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LubricantItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(FuseItem), 8f*BulkRecipeSizes.SmallMultiplier,typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WindTurbineItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 15f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(1200f*BulkRecipeSizes.SmallMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WindTurbineSmallBulkRecipe), start: 20f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wind Turbine Small Bulk"), recipeType: typeof(WindTurbineSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ElectronicsSkill), 7)]	// 5
    // [Ecopedia("Crafted Objects", "Power Generation", subPageName: "Wind Turbine Item Small Bulk")]
    public partial class WindTurbineLargeBulkRecipe : RecipeFamily
    {
        public WindTurbineLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WindTurbineSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wind Turbine Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPlateItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(SteelGearboxItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(AdvancedCircuitItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(ServoItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(LubricantItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill)),
                    new IngredientElement(typeof(FuseItem), 8f*BulkRecipeSizes.LargeMultiplier,typeof(ElectronicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WindTurbineItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 15f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(1200f*BulkRecipeSizes.LargeMultiplier, typeof(ElectronicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WindTurbineLargeBulkRecipe), start: 20f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ElectronicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wind Turbine Large Bulk"), recipeType: typeof(WindTurbineLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PlasticBuoyBulkRecipe (Engineer/Industry/PlasticBuoyBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 7)] // 4
    public partial class PlasticBuoyMediumBulkRecipe : RecipeFamily
    {
        public PlasticBuoyMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticBuoyTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Buoy Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticBuoyItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticBuoyMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Buoy Medium Bulk"), recipeType: typeof(PlasticBuoyMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 7)] // 4
    public partial class PlasticBuoyLargeBulkRecipe : RecipeFamily
    {
        public PlasticBuoyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticBuoyTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Buoy Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(PlasticItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(CopperWiringItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticBuoyItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticBuoyLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Buoy Large Bulk"), recipeType: typeof(PlasticBuoyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RadiatorBulkRecipe (Engineer/Industry/RadiatorBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Radiator Item Small Bulk")]
    public partial class RadiatorSmallBulkRecipe : RecipeFamily
    {
        public RadiatorSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RadiatorSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Radiator Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeatSinkItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(CopperWiringItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RadiatorItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(35f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RadiatorSmallBulkRecipe), start: 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Radiator Small Bulk"), recipeType: typeof(RadiatorSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricStampingPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 7)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Radiator Item Small Bulk")]
    public partial class RadiatorLargeBulkRecipe : RecipeFamily
    {
        public RadiatorLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RadiatorSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Radiator Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeatSinkItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(CopperWiringItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RadiatorItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(35f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RadiatorLargeBulkRecipe), start: 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Radiator Large Bulk"), recipeType: typeof(RadiatorLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricStampingPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RubberWheelBulkRecipe (Engineer/Industry/RubberWheelBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 3)]  // 1
    public partial class RubberWheelSmallBulkRecipe : RecipeFamily
    {
        public RubberWheelSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RubberWheelSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rubber Wheel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SyntheticRubberItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RubberWheelItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RubberWheelSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rubber Wheel Small Bulk"), recipeType: typeof(RubberWheelSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricLatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 7)]  // 1
    public partial class RubberWheelLargeBulkRecipe : RecipeFamily
    {
        public RubberWheelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RubberWheelSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rubber Wheel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SyntheticRubberItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RubberWheelItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RubberWheelLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rubber Wheel Large Bulk"), recipeType: typeof(RubberWheelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricLatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelAxleBulkRecipe (Engineer/Industry/SteelAxleBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 3)]	// 1
    public partial class SteelAxleSmallBulkRecipe : RecipeFamily
    {
        public SteelAxleSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelAxleSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Axle Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(EpoxyItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelAxleItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelAxleSmallBulkRecipe), start: 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Axle Small Bulk"), recipeType: typeof(SteelAxleSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricLatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 7)]	// 1
    public partial class SteelAxleLargeBulkRecipe : RecipeFamily
    {
        public SteelAxleLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelAxleSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Axle Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(EpoxyItem), 3f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelAxleItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelAxleLargeBulkRecipe), start: 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Axle Large Bulk"), recipeType: typeof(SteelAxleLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricLatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelGearBulkRecipe (Engineer/Industry/SteelGearBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Steel Gear Item Bulk")]
    public partial class SteelGearSmallBulkRecipe : RecipeFamily
    {
        public SteelGearSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelGearSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Gear Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelGearItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelGearSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Gear Small Bulk"), recipeType: typeof(SteelGearSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricPlanerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 5)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Steel Gear Item Bulk")]
    public partial class SteelGearMediumBulkRecipe : RecipeFamily
    {
        public SteelGearMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelGearMediumBulk",  //noloc
                displayName: Localizer.DoStr("Steel Gear Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelGearItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelGearMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Gear Medium Bulk"), recipeType: typeof(SteelGearMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricPlanerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelGearboxBulkRecipe (Engineer/Industry/SteelGearboxBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 4)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Steel Gearbox Item Small Bulk")]
    public partial class SteelGearboxSmallBulkRecipe : RecipeFamily
    {
        public SteelGearboxSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelGearboxSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Gearbox Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelGearItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelGearboxItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelGearboxSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Gearbox Small Bulk"), recipeType: typeof(SteelGearboxSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricPlanerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 7)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Steel Gearbox Item Small Bulk")]
    public partial class SteelGearboxLargeBulkRecipe : RecipeFamily
    {
        public SteelGearboxLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelGearboxSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Gearbox Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                    new IngredientElement(typeof(SteelGearItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelGearboxItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f*BulkRecipeSizes.LargeMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelGearboxLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Gearbox Large Bulk"), recipeType: typeof(SteelGearboxLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricPlanerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelPlateBulkRecipe (Engineer/Industry/SteelPlateBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Steel Plate Item Bulk")]
    public partial class SteelPlateSmallBulkRecipe : RecipeFamily
    {
        public SteelPlateSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelPlateSmallBulk",  //noloc
                displayName: Localizer.DoStr("Steel Plate Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelPlateItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelPlateSmallBulkRecipe), start: 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Plate Small Bulk"), recipeType: typeof(SteelPlateSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricStampingPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 5)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Steel Plate Item Bulk")]
    public partial class SteelPlateMediumBulkRecipe : RecipeFamily
    {
        public SteelPlateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelPlateMediumBulk",  //noloc
                displayName: Localizer.DoStr("Steel Plate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 3f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelPlateItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelPlateMediumBulkRecipe), start: 1.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Plate Medium Bulk"), recipeType: typeof(SteelPlateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricStampingPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WashingMachineBulkRecipe (Engineer/Industry/WashingMachineBulk.cs).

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


    [RequiresSkill(typeof(IndustrySkill), 5)]  // 3
    // [Ecopedia("Housing Objects", "Bathroom", subPageName: "Washing Machine Item")]
    public partial class WashingMachineSmallBulkRecipe : RecipeFamily
    {
        public WashingMachineSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WashingMachineSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Washing Machine Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 12f*BulkRecipeSizes.SmallMultiplier,typeof(IndustrySkill)),
                    new IngredientElement(typeof(BasicCircuitItem), 6f*BulkRecipeSizes.SmallMultiplier,typeof(IndustrySkill)),
                    new IngredientElement(typeof(FuseItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WashingMachineItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f*BulkRecipeSizes.SmallMultiplier,typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WashingMachineSmallBulkRecipe), start: 10f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Washing Machine Small Bulk"), recipeType: typeof(WashingMachineSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(IndustrySkill), 7)]  // 3
    // [Ecopedia("Housing Objects", "Bathroom", subPageName: "Washing Machine Item")]
    public partial class WashingMachineLargeBulkRecipe : RecipeFamily
    {
        public WashingMachineLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WashingMachineSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Washing Machine Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 12f*BulkRecipeSizes.LargeMultiplier,typeof(IndustrySkill)),
                    new IngredientElement(typeof(BasicCircuitItem), 6f*BulkRecipeSizes.LargeMultiplier,typeof(IndustrySkill)),
                    new IngredientElement(typeof(FuseItem), 2f*BulkRecipeSizes.LargeMultiplier,typeof(IndustrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WashingMachineItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f*BulkRecipeSizes.LargeMultiplier,typeof(IndustrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WashingMachineLargeBulkRecipe), start: 10f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(IndustrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Washing Machine Large Bulk"), recipeType: typeof(WashingMachineLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RoboticAssemblyLineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BoilerSBulkRecipe (Engineer/Mechanics/BoilerBulk.cs).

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


    [RequiresModule(typeof(ShaperObject))]
    [RequiresSkill(typeof(MechanicsSkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Boiler Item Small Bulk")]
    public partial class BoilerSSmallBulkRecipe : RecipeFamily
    {
        public BoilerSSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoilerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Boiler Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 15f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(ScrewsItem), 10f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperPlateItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoilerItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoilerSSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiler Small Bulk"), recipeType: typeof(BoilerSSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(ShaperObject))]
    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Boiler Item Small Bulk")]
    public partial class BoilerSLargeBulkRecipe : RecipeFamily
    {
        public BoilerSLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoilerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Boiler Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 15f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(ScrewsItem), 10f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperPlateItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoilerItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoilerSLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiler Large Bulk"), recipeType: typeof(BoilerSLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CopperWiringBulkRecipe (Engineer/Mechanics/CopperWiringBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Copper Wiring Item Bulk")]
    public partial class CopperWiringSmallBulkRecipe : RecipeFamily
    {
        public CopperWiringSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperWiringSmallBulk",  //noloc
                displayName: Localizer.DoStr("Copper Wiring Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperBarItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperWiringItem>(12f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperWiringSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Wiring Small Bulk"), recipeType: typeof(CopperWiringSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScrewPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Copper Wiring Item Bulk")]
    public partial class CopperWiringMediumBulkRecipe : RecipeFamily
    {
        public CopperWiringMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperWiringMediumBulk",  //noloc
                displayName: Localizer.DoStr("Copper Wiring Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperBarItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperWiringItem>(12f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperWiringMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Wiring Medium Bulk"), recipeType: typeof(CopperWiringMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScrewPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DesalinatorBulkRecipe (Engineer/Mechanics/DesalinatorBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 3)]  // 1
    public partial class DesalinatorSmallBulkRecipe : RecipeFamily
    {
        public DesalinatorSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DesalinatorSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("DesalinatorSmall Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 8.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperPipeItem), 4.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 12.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(GearboxItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DesalinatorItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DesalinatorSmallBulkRecipe), start: 5.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("DesalinatorSmall Small Bulk"), recipeType: typeof(DesalinatorSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]  // 1
    public partial class DesalinatorLargeBulkRecipe : RecipeFamily
    {
        public DesalinatorLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DesalinatorSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("DesalinatorSmall Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 8.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperPipeItem), 4.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 12.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(GearboxItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DesalinatorItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DesalinatorLargeBulkRecipe), start: 5.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("DesalinatorSmall Large Bulk"), recipeType: typeof(DesalinatorLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ElectroStaticFilterBulkRecipe (Engineer/Mechanics/ElectroStaticFilterBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 3)]  // 1
    public partial class ElectroStaticFilterSmallBulkRecipe : RecipeFamily
    {
        public ElectroStaticFilterSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElectroStaticFilterSmallBulk",  //noloc
                displayName: Localizer.DoStr("Electro Static Filter Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(MagnetItem), 4.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 8.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(LinenFabricItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElectroStaticFilterItem>(4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElectroStaticFilterSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Electro Static Filter Small Bulk"), recipeType: typeof(ElectroStaticFilterSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 5)]  // 1
    public partial class ElectroStaticFilterMediumBulkRecipe : RecipeFamily
    {
        public ElectroStaticFilterMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElectroStaticFilterMediumBulk",  //noloc
                displayName: Localizer.DoStr("Electro Static Filter Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(MagnetItem), 4.0f*BulkRecipeSizes.MediumMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 8.0f*BulkRecipeSizes.MediumMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(LinenFabricItem), 1.0f*BulkRecipeSizes.MediumMultiplier,typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElectroStaticFilterItem>(4.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.MediumMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElectroStaticFilterMediumBulkRecipe), start: 1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Electro Static Filter Medium Bulk"), recipeType: typeof(ElectroStaticFilterMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GearboxBulkRecipe (Engineer/Mechanics/GearboxBulk.cs).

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


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Gearbox Item Small Bulk")]
    public partial class GearboxSmallBulkRecipe : RecipeFamily
    {
        public GearboxSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GearboxSmallBulk",  //noloc
                displayName: Localizer.DoStr("Gearbox Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(IronGearItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(LubricantItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GearboxItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GearboxSmallBulkRecipe), start: 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gearbox Small Bulk"), recipeType: typeof(GearboxSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ShaperObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Gearbox Item Small Bulk")]
    public partial class GearboxLargeBulkRecipe : RecipeFamily
    {
        public GearboxLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GearboxLargeBulk",  //noloc
                displayName: Localizer.DoStr("Gearbox Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(IronGearItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(LubricantItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GearboxItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GearboxLargeBulkRecipe), start: 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gearbox Large Bulk"), recipeType: typeof(GearboxLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ShaperObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GoldWiringSBulkRecipe (Engineer/Mechanics/GoldWiringBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 6)]	// 4
    // [Ecopedia("Items", "Products", subPageName: "Gold Wiring Item Small Bulk")]
    public partial class GoldWiringSSmallBulkRecipe : RecipeFamily
    {
        public GoldWiringSSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldWiringSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Gold Wiring Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldBarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldWiringItem>(4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldWiringSSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Wiring Small Bulk"), recipeType: typeof(GoldWiringSSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 4
    // [Ecopedia("Items", "Products", subPageName: "Gold Wiring Item Small Bulk")]
    public partial class GoldWiringSLargeBulkRecipe : RecipeFamily
    {
        public GoldWiringSLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldWiringSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Gold Wiring Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldBarItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldWiringItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldWiringSLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Wiring Large Bulk"), recipeType: typeof(GoldWiringSLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HeatSinkBulkRecipe (Engineer/Mechanics/HeatSinkBulk.cs).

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


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 4)]	// 2
    [Ecopedia("Items", "Products", subPageName: "Heat Sink Item Small Bulk")]
    public partial class HeatSinkSmallBulkRecipe : RecipeFamily
    {
        public HeatSinkSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HeatSinkSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Heat Sink Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperPlateItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeatSinkItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HeatSinkSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Heat Sink Small Bulk"), recipeType: typeof(HeatSinkSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ShaperObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 2
    [Ecopedia("Items", "Products", subPageName: "Heat Sink Item Small Bulk")]
    public partial class HeatSinkLargeBulkRecipe : RecipeFamily
    {
        public HeatSinkLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HeatSinkSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Heat Sink Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperPlateItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeatSinkItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HeatSinkLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Heat Sink Large Bulk"), recipeType: typeof(HeatSinkLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ShaperObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for InsulatedCopperWiringBulkRecipe (Engineer/Mechanics/InsulatedCopperWiringBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 5)]  // 3
    // [Ecopedia("Items", "Products", subPageName: "Insulated Copper Wiring Item Bulk")]
    public partial class InsulatedCopperWiringSmallBulkRecipe : RecipeFamily
    {
        public InsulatedCopperWiringSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "InsulatedCopperWiringSmallBulk",  //noloc
                displayName: Localizer.DoStr("Insulated Copper Wiring Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WaxedPaperItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<InsulatedCopperWiringItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(InsulatedCopperWiringSmallBulkRecipe), start: 0.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Insulated Copper Wiring Small Bulk"), recipeType: typeof(InsulatedCopperWiringSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScrewPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 6)]  // 3
    // [Ecopedia("Items", "Products", subPageName: "Insulated Copper Wiring Item Bulk")]
    public partial class InsulatedCopperWiringMediumBulkRecipe : RecipeFamily
    {
        public InsulatedCopperWiringMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "InsulatedCopperWiringMediumBulk",  //noloc
                displayName: Localizer.DoStr("Insulated Copper Wiring Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WaxedPaperItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<InsulatedCopperWiringItem>(2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(InsulatedCopperWiringMediumBulkRecipe), start: 0.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Insulated Copper Wiring Medium Bulk"), recipeType: typeof(InsulatedCopperWiringMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScrewPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronAxleBulkRecipe (Engineer/Mechanics/IronAxleBulk.cs).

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


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Iron Axle Item Small Bulk")]
    public partial class IronAxleSmallBulkRecipe : RecipeFamily
    {
        public IronAxleSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronAxleSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Iron Axle Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronAxleItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronAxleSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Axle Small Bulk"), recipeType: typeof(IronAxleSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Iron Axle Item Small Bulk")]
    public partial class IronAxleLargeBulkRecipe : RecipeFamily
    {
        public IronAxleLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronAxleSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Iron Axle Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronAxleItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronAxleLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Axle Large Bulk"), recipeType: typeof(IronAxleLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronGearBulkRecipe (Engineer/Mechanics/IronGearBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 3)]	// 1
    public partial class IronGearSmallBulkRecipe : RecipeFamily
    {
        public IronGearSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronGearSmallBulk",  //noloc
                displayName: Localizer.DoStr("Iron Gear Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronGearItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronGearSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Gear Small Bulk"), recipeType: typeof(IronGearSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ShaperObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    // removed in 1.0.2 (duplicate size): IronGearMediumBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronGearSBulkRecipe (Engineer/Mechanics/IronGearSmallBulk.cs).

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


    // removed in 1.0.2 (duplicate size): IronGearSSmallBulkRecipe



    // removed in 1.0.2 (duplicate size): IronGearSLargeBulkRecipe

}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MetalKeelBulkRecipe (Engineer/Mechanics/MetalKeelBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 7)]  // 4
    public partial class MetalKeelMediumBulkRecipe : RecipeFamily
    {
        public MetalKeelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MetalKeelTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Metal Keel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 8f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MetalKeelItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MetalKeelMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Metal Keel Medium Bulk"), recipeType: typeof(MetalKeelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ShaperObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]  // 4
    public partial class MetalKeelLargeBulkRecipe : RecipeFamily
    {
        public MetalKeelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MetalKeelTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Metal Keel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MetalKeelItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MetalKeelLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Metal Keel Large Bulk"), recipeType: typeof(MetalKeelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ShaperObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PistonBulkRecipe (Engineer/Mechanics/PistonBulk.cs).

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


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 3)]	// 1
    public partial class PistonSmallBulkRecipe : RecipeFamily
    {
        public PistonSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PistonSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Piston Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPipeItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(IronBarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PistonItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PistonSmallBulkRecipe), start: 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Piston Small Bulk"), recipeType: typeof(PistonSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScrewPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 1
    public partial class PistonLargeBulkRecipe : RecipeFamily
    {
        public PistonLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PistonSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Piston Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPipeItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(IronBarItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PistonItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PistonLargeBulkRecipe), start: 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Piston Large Bulk"), recipeType: typeof(PistonLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScrewPressObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ScrewsBulkRecipe (Engineer/Mechanics/ScrewsBulk.cs).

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


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Screws Item Small Bulk")]
    public partial class ScrewsSmallBulkRecipe : RecipeFamily
    {
        public ScrewsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ScrewsSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Screws Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrewsItem>(4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ScrewsSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Screws Small Bulk"), recipeType: typeof(ScrewsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresModule(typeof(MachinistTableObject))]
    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Screws Item Small Bulk")]
    public partial class ScrewsLargeBulkRecipe : RecipeFamily
    {
        public ScrewsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ScrewsSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Screws Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrewsItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ScrewsLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Screws Large Bulk"), recipeType: typeof(ScrewsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LatheObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ServoBulkRecipe (Engineer/Mechanics/ServoBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 4)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Servo Item Small Bulk")]
    public partial class ServoSmallBulkRecipe : RecipeFamily
    {
        public ServoSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ServoSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Servo Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicCircuitItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(FiberglassItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ServoItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ServoSmallBulkRecipe), start: 3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Servo Small Bulk"), recipeType: typeof(ServoSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Servo Item Small Bulk")]
    public partial class ServoLargeBulkRecipe : RecipeFamily
    {
        public ServoLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ServoSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Servo Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicCircuitItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(FiberglassItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ServoItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ServoLargeBulkRecipe), start: 3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Servo Large Bulk"), recipeType: typeof(ServoLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SteelBuoyBulkRecipe (Engineer/Mechanics/SteelBuoyBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 7)]  // 4
    public partial class SteelBuoyMediumBulkRecipe : RecipeFamily
    {
        public SteelBuoyMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelBuoyTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Steel Buoy Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBuoyItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f*BulkRecipeSizes.MediumMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelBuoyMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Buoy Medium Bulk"), recipeType: typeof(SteelBuoyMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]  // 4
    public partial class SteelBuoyLargeBulkRecipe : RecipeFamily
    {
        public SteelBuoyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SteelBuoyTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Steel Buoy Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelBarItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBuoyItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(240f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SteelBuoyLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Steel Buoy Large Bulk"), recipeType: typeof(SteelBuoyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TransmissionPoleBulkRecipe (Engineer/Mechanics/TransmissionPoleBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 6)]  // 4
    // [Ecopedia("Crafted Objects", "Specialty", subPageName: "Transmission Pole Item")]
    public partial class TransmissionPoleSmallBulkRecipe : RecipeFamily
    {
        public TransmissionPoleSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TransmissionPoleSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Transmission Pole Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 8f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(BasicCircuitItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement("Lumber", 10f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TransmissionPoleItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(480f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TransmissionPoleSmallBulkRecipe), start: 4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Transmission Pole Small Bulk"), recipeType: typeof(TransmissionPoleSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]  // 4
    // [Ecopedia("Crafted Objects", "Specialty", subPageName: "Transmission Pole Item")]
    public partial class TransmissionPoleLargeBulkRecipe : RecipeFamily
    {
        public TransmissionPoleLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TransmissionPoleSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Transmission Pole Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronBarItem), 6f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 8f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(BasicCircuitItem), 1f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement("Lumber", 10f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TransmissionPoleItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(480f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TransmissionPoleLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Transmission Pole Large Bulk"), recipeType: typeof(TransmissionPoleLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ValveBulkRecipe (Engineer/Mechanics/ValveBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 4)]	// 2
    [Ecopedia("Items", "Products", subPageName: "Valve Item Small Bulk")]
    public partial class ValveSmallBulkRecipe : RecipeFamily
    {
        public ValveSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ValveSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Valve Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPipeItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(SteelPlateItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(SteelGearboxItem), 1f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ValveItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ValveSmallBulkRecipe), start: 3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Valve Small Bulk"), recipeType: typeof(ValveSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]	// 2
    [Ecopedia("Items", "Products", subPageName: "Valve Item Small Bulk")]
    public partial class ValveLargeBulkRecipe : RecipeFamily
    {
        public ValveLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ValveSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Valve Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SteelPipeItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(SteelPlateItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill)),
                    new IngredientElement(typeof(SteelGearboxItem), 1f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ValveItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ValveLargeBulkRecipe), start: 3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Valve Large Bulk"), recipeType: typeof(ValveLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WaterFilterBulkRecipe (Engineer/Mechanics/WaterFilterBulk.cs).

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


    [RequiresSkill(typeof(MechanicsSkill), 6)]  // 4
    public partial class WaterFilterSmallBulkRecipe : RecipeFamily
    {
        public WaterFilterSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WaterFilterSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Water Filter Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 8.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperPipeItem), 6.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(PistonItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WaterFilterItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(280.0f*BulkRecipeSizes.SmallMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WaterFilterSmallBulkRecipe), start: 12.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Water Filter Small Bulk"), recipeType: typeof(WaterFilterSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MechanicsSkill), 7)]  // 4
    public partial class WaterFilterLargeBulkRecipe : RecipeFamily
    {
        public WaterFilterLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WaterFilterSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Water Filter Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronPlateItem), 8.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(CopperPipeItem), 6.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                    new IngredientElement(typeof(PistonItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WaterFilterItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 8.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(280.0f*BulkRecipeSizes.LargeMultiplier,typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WaterFilterLargeBulkRecipe), start: 12.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MechanicsSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Water Filter Large Bulk"), recipeType: typeof(WaterFilterLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
