// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Chef recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BearclawBulkRecipe (Chef/Advanced Baking/BearclawBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 4)]  // 2
    // [Ecopedia("Food", "Baking", subPageName: "Bearclaw Item")]
    public partial class BearclawSmallBulkRecipe : RecipeFamily
    {
        public BearclawSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BearclawSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bearclaw Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SugarItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BearclawItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BearclawSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bearclaw Small Bulk"), recipeType: typeof(BearclawSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 2
    // [Ecopedia("Food", "Baking", subPageName: "Bearclaw Item")]
    public partial class BearclawLargeBulkRecipe : RecipeFamily
    {
        public BearclawLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BearclawSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bearclaw Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SugarItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BearclawItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BearclawLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bearclaw Large Bulk"), recipeType: typeof(BearclawLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ElkWellingtonBulkRecipe (Chef/Advanced Baking/ElkWellingtonBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 6
    // [Ecopedia("Food", "Baking", subPageName: "Elk Wellington Item")]
    public partial class ElkWellingtonSmallBulkRecipe : RecipeFamily
    {
        public ElkWellingtonSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkWellingtonSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Elk Wellington Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkWellingtonItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkWellingtonSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Wellington Small Bulk"), recipeType: typeof(ElkWellingtonSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 6
    // [Ecopedia("Food", "Baking", subPageName: "Elk Wellington Item")]
    public partial class ElkWellingtonLargeBulkRecipe : RecipeFamily
    {
        public ElkWellingtonLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkWellingtonSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Elk Wellington Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkWellingtonItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkWellingtonLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Wellington Large Bulk"), recipeType: typeof(ElkWellingtonLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FantasticForestPizzaBulkRecipe (Chef/Advanced Baking/FantasticForestPizzaBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 5)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Fantastic Forest Pizza Item")]
    public partial class FantasticForestPizzaSmallBulkRecipe : RecipeFamily
    {
        public FantasticForestPizzaSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FantasticForestPizzaSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fantastic Forest Pizza Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement("Greens", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FantasticForestPizzaItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FantasticForestPizzaSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fantastic Forest Pizza Small Bulk"), recipeType: typeof(FantasticForestPizzaSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Fantastic Forest Pizza Item")]
    public partial class FantasticForestPizzaLargeBulkRecipe : RecipeFamily
    {
        public FantasticForestPizzaLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FantasticForestPizzaSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fantastic Forest Pizza Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement("Greens", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FantasticForestPizzaItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FantasticForestPizzaLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fantastic Forest Pizza Large Bulk"), recipeType: typeof(FantasticForestPizzaLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FruitTartBulkRecipe (Chef/Advanced Baking/FruitTartBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Fruit Tart Item")]
    public partial class FruitTartSmallBulkRecipe : RecipeFamily
    {
        public FruitTartSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FruitTartSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fruit Tart Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement("Fruit", 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitTartItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FruitTartSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fruit Tart Small Bulk"), recipeType: typeof(FruitTartSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 5)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Fruit Tart Item")]
    public partial class FruitTartMediumBulkRecipe : RecipeFamily
    {
        public FruitTartMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FruitTartMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fruit Tart Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement("Fruit", 4.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedBakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitTartItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FruitTartMediumBulkRecipe), start: 2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fruit Tart Medium Bulk"), recipeType: typeof(FruitTartMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HeartyHometownPizzaBulkRecipe (Chef/Advanced Baking/HeartyHometownPizzaBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 5)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Hearty Hometown Pizza Item")]
    public partial class HeartyHometownPizzaSmallBulkRecipe : RecipeFamily
    {
        public HeartyHometownPizzaSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HeartyHometownPizzaSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Hearty Hometown Pizza Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(CriminiMushroomsItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(RawSausageItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeartyHometownPizzaItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HeartyHometownPizzaSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hearty Hometown Pizza Small Bulk"), recipeType: typeof(HeartyHometownPizzaSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Hearty Hometown Pizza Item")]
    public partial class HeartyHometownPizzaLargeBulkRecipe : RecipeFamily
    {
        public HeartyHometownPizzaLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HeartyHometownPizzaSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Hearty Hometown Pizza Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(CriminiMushroomsItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(RawSausageItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeartyHometownPizzaItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HeartyHometownPizzaLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hearty Hometown Pizza Large Bulk"), recipeType: typeof(HeartyHometownPizzaLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MacaronsBulkRecipe (Chef/Advanced Baking/MacaronsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Macarons Item")]
    public partial class MacaronsSmallBulkRecipe : RecipeFamily
    {
        public MacaronsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MacaronsSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Macarons Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SugarItem), 5.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(HuckleberryExtractItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MacaronsItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MacaronsSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Macarons Small Bulk"), recipeType: typeof(MacaronsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Macarons Item")]
    public partial class MacaronsLargeBulkRecipe : RecipeFamily
    {
        public MacaronsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MacaronsSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Macarons Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SugarItem), 5.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(HuckleberryExtractItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MacaronsItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MacaronsLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Macarons Large Bulk"), recipeType: typeof(MacaronsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PirozhokBulkRecipe (Chef/Advanced Baking/PirozhokBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Pirozhok Item")]
    public partial class PirozhokSmallBulkRecipe : RecipeFamily
    {
        public PirozhokSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PirozhokSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pirozhok Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement("Fungus", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PirozhokItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PirozhokSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pirozhok Small Bulk"), recipeType: typeof(PirozhokSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Pirozhok Item")]
    public partial class PirozhokLargeBulkRecipe : RecipeFamily
    {
        public PirozhokLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PirozhokSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pirozhok Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement("Fungus", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PirozhokItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PirozhokLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pirozhok Large Bulk"), recipeType: typeof(PirozhokLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SensuousSeaPizzaBulkRecipe (Chef/Advanced Baking/SensuousSeaPizzaBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 5)]  // 3
    //[Ecopedia("Food", "Baking", subPageName: "Sensuous Sea Pizza Item")]
    public partial class SensuousSeaPizzaSmallBulkRecipe : RecipeFamily
    {
        public SensuousSeaPizzaSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SensuousSeaPizzaSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sensuous Sea Pizza Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(RawFishItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SensuousSeaPizzaItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SensuousSeaPizzaSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sensuous Sea Pizza Small Bulk"), recipeType: typeof(SensuousSeaPizzaSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 3
    //[Ecopedia("Food", "Baking", subPageName: "Sensuous Sea Pizza Item")]
    public partial class SensuousSeaPizzaLargeBulkRecipe : RecipeFamily
    {
        public SensuousSeaPizzaLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SensuousSeaPizzaSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sensuous Sea Pizza Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(RawFishItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SensuousSeaPizzaItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SensuousSeaPizzaLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sensuous Sea Pizza Large Bulk"), recipeType: typeof(SensuousSeaPizzaLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for StuffedTurkeyBulkRecipe (Chef/Advanced Baking/StuffedTurkeyBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 6)]  // 4
    // [Ecopedia("Food", "Baking", subPageName: "Stuffed Turkey Item")]
    public partial class StuffedTurkeySmallBulkRecipe : RecipeFamily
    {
        public StuffedTurkeySmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StuffedTurkeySmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Stuffed Turkey Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(BreadItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(VegetableMedleyItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StuffedTurkeyItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StuffedTurkeySmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Stuffed Turkey Small Bulk"), recipeType: typeof(StuffedTurkeySmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 4
    // [Ecopedia("Food", "Baking", subPageName: "Stuffed Turkey Item")]
    public partial class StuffedTurkeyLargeBulkRecipe : RecipeFamily
    {
        public StuffedTurkeyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StuffedTurkeySmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Stuffed Turkey Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(BreadItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(VegetableMedleyItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StuffedTurkeyItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StuffedTurkeyLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Stuffed Turkey Large Bulk"), recipeType: typeof(StuffedTurkeyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TastyTropicalPizzaBulkRecipe (Chef/Advanced Baking/TastyTropicalPizzaBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedBakingSkill), 5)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Tasty Tropical Pizza Bulk Item")]
    public partial class TastyTropicalPizzaSmallBulkRecipe : RecipeFamily
    {
        public TastyTropicalPizzaSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TastyTropicalPizzaSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Tasty Tropical Pizza Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(RawBaconItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(PineappleItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TastyTropicalPizzaItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TastyTropicalPizzaSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tasty Tropical Pizza Small Bulk"), recipeType: typeof(TastyTropicalPizzaSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedBakingSkill), 7)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Tasty Tropical Pizza Bulk Item")]
    public partial class TastyTropicalPizzaLargeBulkRecipe : RecipeFamily
    {
        public TastyTropicalPizzaLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TastyTropicalPizzaSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Tasty Tropical Pizza Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(RawBaconItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(PineappleItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TastyTropicalPizzaItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedBakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TastyTropicalPizzaLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedBakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tasty Tropical Pizza Large Bulk"), recipeType: typeof(TastyTropicalPizzaLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AgoutiEnchiladasBulkRecipe (Chef/Advanced Cooking/AgoutiEnchiladasBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 6)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Agouti Enchiladas Item")]
    public partial class AgoutiEnchiladasSmallBulkRecipe : RecipeFamily
    {
        public AgoutiEnchiladasSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AgoutiEnchiladasSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Agouti Enchiladas Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PapayaItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PrimeCutItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AgoutiEnchiladasItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AgoutiEnchiladasSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Agouti Enchiladas Small Bulk"), recipeType: typeof(AgoutiEnchiladasSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Agouti Enchiladas Item")]
    public partial class AgoutiEnchiladasLargeBulkRecipe : RecipeFamily
    {
        public AgoutiEnchiladasLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AgoutiEnchiladasSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Agouti Enchiladas Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PapayaItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PrimeCutItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AgoutiEnchiladasItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AgoutiEnchiladasLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Agouti Enchiladas Large Bulk"), recipeType: typeof(AgoutiEnchiladasLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BanhXeoBulkRecipe (Chef/Advanced Cooking/BanhXeoBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 6)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Banh Xeo Item")]
    public partial class BanhXeoSmallBulkRecipe : RecipeFamily
    {
        public BanhXeoSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BanhXeoSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Banh Xeo Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceFlourItem), 8.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BeanSproutItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CrabCarcassItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BanhXeoItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BanhXeoSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Banh Xeo Small Bulk"), recipeType: typeof(BanhXeoSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Banh Xeo Item")]
    public partial class BanhXeoLargeBulkRecipe : RecipeFamily
    {
        public BanhXeoLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BanhXeoSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Banh Xeo Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceFlourItem), 8.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BeanSproutItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CrabCarcassItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BanhXeoItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BanhXeoLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Banh Xeo Large Bulk"), recipeType: typeof(BanhXeoLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BearSUPREMEBulkRecipe (Chef/Advanced Cooking/BearSUPREMEBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 6
    // [Ecopedia("Food", "Cooking", subPageName: "Bear S U P R E M E Item")]
    public partial class BearSUPREMESmallBulkRecipe : RecipeFamily
    {
        public BearSUPREMESmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BearSUPREMESmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bear S U P R E M E Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(VegetableMedleyItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(MeatStockItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(InfusedOilItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BearSUPREMEItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BearSUPREMESmallBulkRecipe), start: 8.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bear S U P R E M E Small Bulk"), recipeType: typeof(BearSUPREMESmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 6
    // [Ecopedia("Food", "Cooking", subPageName: "Bear S U P R E M E Item")]
    public partial class BearSUPREMELargeBulkRecipe : RecipeFamily
    {
        public BearSUPREMELargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BearSUPREMESmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bear S U P R E M E Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PrimeCutItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(VegetableMedleyItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(MeatStockItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(InfusedOilItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BearSUPREMEItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BearSUPREMELargeBulkRecipe), start: 8.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bear S U P R E M E Large Bulk"), recipeType: typeof(BearSUPREMELargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BisonChowFunBulkRecipe (Chef/Advanced Cooking/BisonChowFunBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 6)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Bison Chow Fun Item")]
    public partial class BisonChowFunSmallBulkRecipe : RecipeFamily
    {
        public BisonChowFunSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BisonChowFunSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bison Chow Fun Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceNoodlesItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BeanSproutItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BisonCarcassItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BisonChowFunItem>(4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BisonChowFunSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bison Chow Fun Small Bulk"), recipeType: typeof(BisonChowFunSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Bison Chow Fun Item")]
    public partial class BisonChowFunLargeBulkRecipe : RecipeFamily
    {
        public BisonChowFunLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BisonChowFunSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bison Chow Fun Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceNoodlesItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BeanSproutItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BisonCarcassItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BisonChowFunItem>(4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BisonChowFunLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bison Chow Fun Large Bulk"), recipeType: typeof(BisonChowFunLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BoiledRiceBulkRecipe (Chef/Advanced Cooking/BoiledRiceBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 3)]  // 1
    public partial class BoiledRiceSmallBulkRecipe : RecipeFamily
    {
        public BoiledRiceSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoiledRiceSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Boiled Rice Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoiledRiceItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoiledRiceSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiled Rice Small Bulk"), recipeType: typeof(BoiledRiceSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 1
    public partial class BoiledRiceLargeBulkRecipe : RecipeFamily
    {
        public BoiledRiceLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoiledRiceSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Boiled Rice Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoiledRiceItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoiledRiceLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiled Rice Large Bulk"), recipeType: typeof(BoiledRiceLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BoiledSausageBulkRecipe (Chef/Advanced Cooking/BoiledSausageBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 4)]	// 2
    // [Ecopedia("Food", "Cooking", subPageName: "Boiled Sausage Item")]
    public partial class BoiledSausageSmallBulkRecipe : RecipeFamily
    {
        public BoiledSausageSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoiledSausageSmallBulk",  //noloc
                displayName: Localizer.DoStr("Boiled Sausage Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawSausageItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(MeatStockItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoiledSausageItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoiledSausageSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiled Sausage Small Bulk"), recipeType: typeof(BoiledSausageSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 6)]	// 2
    // [Ecopedia("Food", "Cooking", subPageName: "Boiled Sausage Item")]
    public partial class BoiledSausageMediumBulkRecipe : RecipeFamily
    {
        public BoiledSausageMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoiledSausageMediumBulk",  //noloc
                displayName: Localizer.DoStr("Boiled Sausage Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawSausageItem), 4.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(MeatStockItem), 4.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoiledSausageItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoiledSausageMediumBulkRecipe), start: 4.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiled Sausage Medium Bulk"), recipeType: typeof(BoiledSausageMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CornFrittersBulkRecipe (Chef/Advanced Cooking/CornFrittersBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 3)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Corn Fritters Item")]
    public partial class CornFrittersSmallBulkRecipe : RecipeFamily
    {
        public CornFrittersSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornFrittersSmallBulk",  //noloc
                displayName: Localizer.DoStr("Corn Fritters Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CornItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Fat", 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornFrittersItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornFrittersSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corn Fritters Small Bulk"), recipeType: typeof(CornFrittersSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Corn Fritters Item")]
    public partial class CornFrittersMediumBulkRecipe : RecipeFamily
    {
        public CornFrittersMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornFrittersMediumBulk",  //noloc
                displayName: Localizer.DoStr("Corn Fritters Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 6.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CornItem), 4.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Fat", 4.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornFrittersItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornFrittersMediumBulkRecipe), start: 2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corn Fritters Medium Bulk"), recipeType: typeof(CornFrittersMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrimsonSaladBulkRecipe (Chef/Advanced Cooking/CrimsonSaladBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Crimson Salad Item")]
    public partial class CrimsonSaladSmallBulkRecipe : RecipeFamily
    {
        public CrimsonSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrimsonSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crimson Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicSaladItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(InfusedOilItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CharredBeetItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrimsonSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrimsonSaladSmallBulkRecipe), start: 6.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crimson Salad Small Bulk"), recipeType: typeof(CrimsonSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Crimson Salad Item")]
    public partial class CrimsonSaladLargeBulkRecipe : RecipeFamily
    {
        public CrimsonSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrimsonSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crimson Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicSaladItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(InfusedOilItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CharredBeetItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrimsonSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrimsonSaladLargeBulkRecipe), start: 6.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crimson Salad Large Bulk"), recipeType: typeof(CrimsonSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ElkTacoBulkRecipe (Chef/Advanced Cooking/ElkTacoBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 4)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Elk Taco Item")]
    public partial class ElkTacoSmallBulkRecipe : RecipeFamily
    {
        public ElkTacoSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkTacoSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Elk Taco Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TortillaItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(WildMixItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkTacoItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkTacoSmallBulkRecipe), start: 6.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Taco Small Bulk"), recipeType: typeof(ElkTacoSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Elk Taco Item")]
    public partial class ElkTacoLargeBulkRecipe : RecipeFamily
    {
        public ElkTacoLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ElkTacoSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Elk Taco Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TortillaItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(WildMixItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ElkTacoItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ElkTacoLargeBulkRecipe), start: 6.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Elk Taco Large Bulk"), recipeType: typeof(ElkTacoLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FishNChipsBulkRecipe (Chef/Advanced Cooking/FishNChipsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 3)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Fish N Chips Item")]
    public partial class FishNChipsSmallBulkRecipe : RecipeFamily
    {
        public FishNChipsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishNChipsSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fish N Chips Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 8.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TaroFriesItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FishNChipsItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishNChipsSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish N Chips Small Bulk"), recipeType: typeof(FishNChipsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Fish N Chips Item")]
    public partial class FishNChipsLargeBulkRecipe : RecipeFamily
    {
        public FishNChipsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishNChipsSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fish N Chips Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 8.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TaroFriesItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FishNChipsItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishNChipsLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish N Chips Large Bulk"), recipeType: typeof(FishNChipsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FriedHareHaunchesBulkRecipe (Chef/Advanced Cooking/FriedHareHaunchesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 4)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Fried Hare Haunches Item")]
    public partial class FriedHareHaunchesSmallBulkRecipe : RecipeFamily
    {
        public FriedHareHaunchesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedHareHaunchesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fried Hare Haunches Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 8.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedHareHaunchesItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedHareHaunchesSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Hare Haunches Small Bulk"), recipeType: typeof(FriedHareHaunchesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Fried Hare Haunches Item")]
    public partial class FriedHareHaunchesLargeBulkRecipe : RecipeFamily
    {
        public FriedHareHaunchesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedHareHaunchesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fried Hare Haunches Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 8.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedHareHaunchesItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedHareHaunchesLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Hare Haunches Large Bulk"), recipeType: typeof(FriedHareHaunchesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HosomakiBulkRecipe (Chef/Advanced Cooking/HosomakiBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Hosomaki Item")]
    public partial class HosomakiSmallBulkRecipe : RecipeFamily
    {
        public HosomakiSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HosomakiSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Hosomaki Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 5.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(RawFishItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HosomakiItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HosomakiSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hosomaki Small Bulk"), recipeType: typeof(HosomakiSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Hosomaki Item")]
    public partial class HosomakiLargeBulkRecipe : RecipeFamily
    {
        public HosomakiLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HosomakiSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Hosomaki Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 5.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(RawFishItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HosomakiItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HosomakiLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hosomaki Large Bulk"), recipeType: typeof(HosomakiLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for InfusedOilBulkRecipe (Chef/Advanced Cooking/InfusedOilBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 3)]	// 1
    [Ecopedia("Food", "Ingredients", subPageName: "Infused Oil Item Small Bulk")]
    public partial class InfusedOilSmallBulkRecipe : RecipeFamily
    {
        public InfusedOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "InfusedOilSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Infused Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberryExtractItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<InfusedOilItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(InfusedOilSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Infused Oil Small Bulk"), recipeType: typeof(InfusedOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]	// 1
    [Ecopedia("Food", "Ingredients", subPageName: "Infused Oil Item Small Bulk")]
    public partial class InfusedOilLargeBulkRecipe : RecipeFamily
    {
        public InfusedOilLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "InfusedOilSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Infused Oil Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberryExtractItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<InfusedOilItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(InfusedOilLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Infused Oil Large Bulk"), recipeType: typeof(InfusedOilLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for KelpyCrabRollBulkRecipe (Chef/Advanced Cooking/KelpyCrabRollBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Kelpy Crab Roll Item")]
    public partial class KelpyCrabRollSmallBulkRecipe : RecipeFamily
    {
        public KelpyCrabRollSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "KelpyCrabRollSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Kelpy Crab Roll Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CrabCarcassItem), 1.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<KelpyCrabRollItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(KelpyCrabRollSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Kelpy Crab Roll Small Bulk"), recipeType: typeof(KelpyCrabRollSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Kelpy Crab Roll Item")]
    public partial class KelpyCrabRollLargeBulkRecipe : RecipeFamily
    {
        public KelpyCrabRollLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "KelpyCrabRollSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Kelpy Crab Roll Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CrabCarcassItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<KelpyCrabRollItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(KelpyCrabRollLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Kelpy Crab Roll Large Bulk"), recipeType: typeof(KelpyCrabRollLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MillionairesSaladBulkRecipe (Chef/Advanced Cooking/MillionairesSaladBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 6
    // [Ecopedia("Food", "Cooking", subPageName: "Millionaires Salad Item")]
    public partial class MillionairesSaladSmallBulkRecipe : RecipeFamily
    {
        public MillionairesSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MillionairesSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Millionaires Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CookeinaMushroomsItem), 8.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PapayaItem), 12.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PineappleItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MillionairesSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MillionairesSaladSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Millionaires Salad Small Bulk"), recipeType: typeof(MillionairesSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 6
    // [Ecopedia("Food", "Cooking", subPageName: "Millionaires Salad Item")]
    public partial class MillionairesSaladLargeBulkRecipe : RecipeFamily
    {
        public MillionairesSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MillionairesSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Millionaires Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CookeinaMushroomsItem), 8.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PapayaItem), 12.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(PineappleItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MillionairesSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MillionairesSaladLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Millionaires Salad Large Bulk"), recipeType: typeof(MillionairesSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PineappleFriendRiceBulkRecipe (Chef/Advanced Cooking/PineappleFriendRiceBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 5
    // [Ecopedia("Food", "Cooking", subPageName: "Pineapple Friend Rice Item")]
    public partial class PineappleFriendRiceSmallBulkRecipe : RecipeFamily
    {
        public PineappleFriendRiceSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PineappleFriendRiceSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pineapple Friend Rice Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredPineappleItem), 5.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BoiledRiceItem), 5.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PineappleFriendRiceItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PineappleFriendRiceSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pineapple Friend Rice Small Bulk"), recipeType: typeof(PineappleFriendRiceSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 5
    // [Ecopedia("Food", "Cooking", subPageName: "Pineapple Friend Rice Item")]
    public partial class PineappleFriendRiceLargeBulkRecipe : RecipeFamily
    {
        public PineappleFriendRiceLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PineappleFriendRiceSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pineapple Friend Rice Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredPineappleItem), 5.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BoiledRiceItem), 5.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PineappleFriendRiceItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PineappleFriendRiceLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pineapple Friend Rice Large Bulk"), recipeType: typeof(PineappleFriendRiceLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PokeBowlBulkRecipe (Chef/Advanced Cooking/PokeBowlBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 6)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Poke Bowl Item")]
    public partial class PokeBowlSmallBulkRecipe : RecipeFamily
    {
        public PokeBowlSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PokeBowlSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Poke Bowl Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BeansItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TunaItem), 1.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PokeBowlItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PokeBowlSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Poke Bowl Small Bulk"), recipeType: typeof(PokeBowlSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Poke Bowl Item")]
    public partial class PokeBowlLargeBulkRecipe : RecipeFamily
    {
        public PokeBowlLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PokeBowlSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Poke Bowl Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(BeansItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(TunaItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PokeBowlItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PokeBowlLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Poke Bowl Large Bulk"), recipeType: typeof(PokeBowlLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RefineTallowBulkRecipe (Chef/Advanced Cooking/RefineTallowBulk.cs).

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


    [RequiresSkill(typeof(AdvancedCookingSkill), 3)]	// 1
    public partial class RefineTallowSmallBulkRecipe : RecipeFamily
    {
        public RefineTallowSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RefineTallowSmallBulk",  //noloc
                displayName: Localizer.DoStr("Refine Tallow Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TallowItem), 18.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
			this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RefineTallowSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Refine Tallow Small Bulk"), recipeType: typeof(RefineTallowSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]	// 1
    public partial class RefineTallowMediumBulkRecipe : RecipeFamily
    {
        public RefineTallowMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RefineTallowMediumBulk",  //noloc
                displayName: Localizer.DoStr("Refine Tallow Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TallowItem), 18.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
			this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RefineTallowMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Refine Tallow Medium Bulk"), recipeType: typeof(RefineTallowMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SearedMeatBulkRecipe (Chef/Advanced Cooking/SearedMeatBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 3)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Seared Meat Item")]
    public partial class SearedMeatSmallBulkRecipe : RecipeFamily
    {
        public SearedMeatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SearedMeatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Seared Meat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PrimeCutItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(InfusedOilItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SearedMeatItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SearedMeatSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Seared Meat Small Bulk"), recipeType: typeof(SearedMeatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Seared Meat Item")]
    public partial class SearedMeatLargeBulkRecipe : RecipeFamily
    {
        public SearedMeatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SearedMeatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Seared Meat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PrimeCutItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(InfusedOilItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SearedMeatItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SearedMeatLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Seared Meat Large Bulk"), recipeType: typeof(SearedMeatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SeededCamasRollBulkRecipe (Chef/Advanced Cooking/SeededCamasRollBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Seeded Camas Roll Item")]
    public partial class SeededCamasRollSmallBulkRecipe : RecipeFamily
    {
        public SeededCamasRollSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SeededCamasRollSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Seeded Camas Roll Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CamasPasteItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(FiddleheadsItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SeededCamasRollItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SeededCamasRollSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Seeded Camas Roll Small Bulk"), recipeType: typeof(SeededCamasRollSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Seeded Camas Roll Item")]
    public partial class SeededCamasRollLargeBulkRecipe : RecipeFamily
    {
        public SeededCamasRollLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SeededCamasRollSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Seeded Camas Roll Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(KelpItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(CamasPasteItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(FiddleheadsItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SeededCamasRollItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SeededCamasRollLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Seeded Camas Roll Large Bulk"), recipeType: typeof(SeededCamasRollLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SpikyRollBulkRecipe (Chef/Advanced Cooking/SpikyRollBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Spiky Roll Item")]
    public partial class SpikyRollSmallBulkRecipe : RecipeFamily
    {
        public SpikyRollSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SpikyRollSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Spiky Roll Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(UrchinItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SpikyRollItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SpikyRollSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Spiky Roll Small Bulk"), recipeType: typeof(SpikyRollSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Spiky Roll Item")]
    public partial class SpikyRollLargeBulkRecipe : RecipeFamily
    {
        public SpikyRollLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SpikyRollSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Spiky Roll Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledRiceItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(UrchinItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SpikyRollItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SpikyRollLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Spiky Roll Large Bulk"), recipeType: typeof(SpikyRollLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SweetSaladBulkRecipe (Chef/Advanced Cooking/SweetSaladBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Sweet Salad Item")]
    public partial class SweetSaladSmallBulkRecipe : RecipeFamily
    {
        public SweetSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SweetSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sweet Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicSaladItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(FruitSaladItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(SimpleSyrupItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SweetSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SweetSaladSmallBulkRecipe), start: 6.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sweet Salad Small Bulk"), recipeType: typeof(SweetSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Sweet Salad Item")]
    public partial class SweetSaladLargeBulkRecipe : RecipeFamily
    {
        public SweetSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SweetSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sweet Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicSaladItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(FruitSaladItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(SimpleSyrupItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SweetSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(65.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SweetSaladLargeBulkRecipe), start: 6.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sweet Salad Large Bulk"), recipeType: typeof(SweetSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TortillaBulkRecipe (Chef/Advanced Cooking/TortillaBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 4)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Tortilla Item")]
    public partial class TortillaSmallBulkRecipe : RecipeFamily
    {
        public TortillaSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TortillaSmallBulk",  //noloc
                displayName: Localizer.DoStr("Tortilla Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TortillaItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TortillaSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tortilla Small Bulk"), recipeType: typeof(TortillaSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 6)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Tortilla Item")]
    public partial class TortillaMediumBulkRecipe : RecipeFamily
    {
        public TortillaMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TortillaMediumBulk",  //noloc
                displayName: Localizer.DoStr("Tortilla Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TortillaItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TortillaMediumBulkRecipe), start: 2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tortilla Medium Bulk"), recipeType: typeof(TortillaMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WildMixBulkRecipe (Chef/Advanced Cooking/WildMixBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(AdvancedCookingSkill), 3)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Wild Mix Item")]
    public partial class WildMixSmallBulkRecipe : RecipeFamily
    {
        public WildMixSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WildMixSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wild Mix Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicSaladItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(HuckleberryExtractItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WildMixItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WildMixSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wild Mix Small Bulk"), recipeType: typeof(WildMixSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedCookingSkill), 7)]  // 1
    // [Ecopedia("Food", "Cooking", subPageName: "Wild Mix Item")]
    public partial class WildMixLargeBulkRecipe : RecipeFamily
    {
        public WildMixLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WildMixSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wild Mix Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasicSaladItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                    new IngredientElement(typeof(HuckleberryExtractItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WildMixItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45.0f*BulkRecipeSizes.LargeMultiplier, typeof(AdvancedCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WildMixLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(AdvancedCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wild Mix Large Bulk"), recipeType: typeof(WildMixLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KitchenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedAgaveBulkRecipe (Chef/Baking/BakedAgaveBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Agave Small Bulk Item")]
    public partial class BakedAgaveSmallBulkRecipe : RecipeFamily
    {
        public BakedAgaveSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedAgaveSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Agave Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AgaveLeavesItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedAgaveItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedAgaveSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Agave Small Bulk"), recipeType: typeof(BakedAgaveSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Agave Small Bulk Item")]
    public partial class BakedAgaveLargeBulkRecipe : RecipeFamily
    {
        public BakedAgaveLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedAgaveSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Agave Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AgaveLeavesItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedAgaveItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedAgaveLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Agave Large Bulk"), recipeType: typeof(BakedAgaveLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedBeetBulkRecipe (Chef/Baking/BakedBeetBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Beet Small Bulk Item")]
    public partial class BakedBeetSmallBulkRecipe : RecipeFamily
    {
        public BakedBeetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedBeetSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Beet Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedBeetItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedBeetSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Beet Small Bulk"), recipeType: typeof(BakedBeetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Beet Small Bulk Item")]
    public partial class BakedBeetLargeBulkRecipe : RecipeFamily
    {
        public BakedBeetLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedBeetSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Beet Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedBeetItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedBeetLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Beet Large Bulk"), recipeType: typeof(BakedBeetLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedCornBulkRecipe (Chef/Baking/BakedCornBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Corn Small Bulk Item")]
    public partial class BakedCornSmallBulkRecipe : RecipeFamily
    {
        public BakedCornSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedCornSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Corn Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedCornItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedCornSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Corn Small Bulk"), recipeType: typeof(BakedCornSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Corn Small Bulk Item")]
    public partial class BakedCornLargeBulkRecipe : RecipeFamily
    {
        public BakedCornLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedCornSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Corn Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedCornItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedCornLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Corn Large Bulk"), recipeType: typeof(BakedCornLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedHeartOfPalmBulkRecipe (Chef/Baking/BakedHeartOfPalmBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Heart Of Palm Small Bulk Item")]
    public partial class BakedHeartOfPalmSmallBulkRecipe : RecipeFamily
    {
        public BakedHeartOfPalmSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedHeartOfPalmSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Heart Of Palm Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedHeartOfPalmItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedHeartOfPalmSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Heart Of Palm Small Bulk"), recipeType: typeof(BakedHeartOfPalmSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Heart Of Palm Small Bulk Item")]
    public partial class BakedHeartOfPalmLargeBulkRecipe : RecipeFamily
    {
        public BakedHeartOfPalmLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedHeartOfPalmSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Heart Of Palm Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedHeartOfPalmItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedHeartOfPalmLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Heart Of Palm Large Bulk"), recipeType: typeof(BakedHeartOfPalmLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedMeatBulkRecipe (Chef/Baking/BakedMeatBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Meat Small Bulk Item")]
    public partial class BakedMeatSmallBulkRecipe : RecipeFamily
    {
        public BakedMeatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedMeatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Meat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedMeatItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedMeatSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Meat Small Bulk"), recipeType: typeof(BakedMeatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Meat Small Bulk Item")]
    public partial class BakedMeatLargeBulkRecipe : RecipeFamily
    {
        public BakedMeatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedMeatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Meat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedMeatItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedMeatLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Meat Large Bulk"), recipeType: typeof(BakedMeatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedRoastBulkRecipe (Chef/Baking/BakedRoastBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 5)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Baked Roast Item")]
    public partial class BakedRoastSmallBulkRecipe : RecipeFamily
    {
        public BakedRoastSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedRoastSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Roast Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawRoastItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedRoastItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedRoastSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Roast Small Bulk"), recipeType: typeof(BakedRoastSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Baked Roast Item")]
    public partial class BakedRoastLargeBulkRecipe : RecipeFamily
    {
        public BakedRoastLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedRoastSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Roast Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawRoastItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedRoastItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedRoastLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Roast Large Bulk"), recipeType: typeof(BakedRoastLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedTaroBulkRecipe (Chef/Baking/BakedTaroBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Taro Small Bulk Item")]
    public partial class BakedTaroSmallBulkRecipe : RecipeFamily
    {
        public BakedTaroSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedTaroSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Taro Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedTaroItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedTaroSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Taro Small Bulk"), recipeType: typeof(BakedTaroSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Taro Small Bulk Item")]
    public partial class BakedTaroLargeBulkRecipe : RecipeFamily
    {
        public BakedTaroLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedTaroSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Taro Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedTaroItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedTaroLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Taro Large Bulk"), recipeType: typeof(BakedTaroLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedTomatoBulkRecipe (Chef/Baking/BakedTomatoBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Tomato Small Bulk Item")]
    public partial class BakedTomatoSmallBulkRecipe : RecipeFamily
    {
        public BakedTomatoSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedTomatoSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Tomato Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedTomatoItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedTomatoSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Tomato Small Bulk"), recipeType: typeof(BakedTomatoSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Baked Tomato Small Bulk Item")]
    public partial class BakedTomatoLargeBulkRecipe : RecipeFamily
    {
        public BakedTomatoLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedTomatoSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Tomato Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BakedTomatoItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedTomatoLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Tomato Large Bulk"), recipeType: typeof(BakedTomatoLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BreadBulkRecipe (Chef/Baking/BreadBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 6)]	// 4
    [Ecopedia("Food", "Baking", subPageName: "Bread Item Small Bulk")]
    public partial class BreadSmallBulkRecipe : RecipeFamily
    {
        public BreadSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BreadSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bread Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BreadItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BreadSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bread Small Bulk"), recipeType: typeof(BreadSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]	// 4
    [Ecopedia("Food", "Baking", subPageName: "Bread Item Small Bulk")]
    public partial class BreadLargeBulkRecipe : RecipeFamily
    {
        public BreadLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BreadSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bread Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeavenedDoughItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BreadItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BreadLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bread Large Bulk"), recipeType: typeof(BreadLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CamasBreadBulkRecipe (Chef/Baking/CamasBreadBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Camas Bread Item")]
    public partial class CamasBreadSmallBulkRecipe : RecipeFamily
    {
        public CamasBreadSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasBreadSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Camas Bread Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasPasteItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(LeavenedDoughItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasBreadItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasBreadSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Bread Small Bulk"), recipeType: typeof(CamasBreadSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Camas Bread Item")]
    public partial class CamasBreadLargeBulkRecipe : RecipeFamily
    {
        public CamasBreadLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasBreadSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Camas Bread Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasPasteItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(LeavenedDoughItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasBreadItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasBreadLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Bread Large Bulk"), recipeType: typeof(CamasBreadLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CamasBulbBakeBulkRecipe (Chef/Baking/CamasBulbBakeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Camas Bulb Bake Small Bulk Item")]
    public partial class CamasBulbBakeSmallBulkRecipe : RecipeFamily
    {
        public CamasBulbBakeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasBulbBakeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Camas Bulb Bake Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasBulbBakeItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasBulbBakeSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Bulb Bake Small Bulk"), recipeType: typeof(CamasBulbBakeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Camas Bulb Bake Small Bulk Item")]
    public partial class CamasBulbBakeLargeBulkRecipe : RecipeFamily
    {
        public CamasBulbBakeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasBulbBakeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Camas Bulb Bake Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasBulbBakeItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasBulbBakeLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Bulb Bake Large Bulk"), recipeType: typeof(CamasBulbBakeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlatbreadBulkRecipe (Chef/Baking/FlatbreadBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Flatbread Item")]
    public partial class FlatbreadSmallBulkRecipe : RecipeFamily
    {
        public FlatbreadSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlatbreadSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flatbread Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlatbreadItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlatbreadSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flatbread Small Bulk"), recipeType: typeof(FlatbreadSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 1
    // [Ecopedia("Food", "Baking", subPageName: "Flatbread Item")]
    public partial class FlatbreadLargeBulkRecipe : RecipeFamily
    {
        public FlatbreadLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlatbreadSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Flatbread Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlatbreadItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlatbreadLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flatbread Large Bulk"), recipeType: typeof(FlatbreadLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FruitMuffinBulkRecipe (Chef/Baking/FruitMuffinBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 4)]  // 2
    // [Ecopedia("Food", "Baking", subPageName: "Fruit Muffin Item")]
    public partial class FruitMuffinSmallBulkRecipe : RecipeFamily
    {
        public FruitMuffinSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FruitMuffinSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fruit Muffin Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fruit", 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitMuffinItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FruitMuffinSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fruit Muffin Small Bulk"), recipeType: typeof(FruitMuffinSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 2
    // [Ecopedia("Food", "Baking", subPageName: "Fruit Muffin Item")]
    public partial class FruitMuffinLargeBulkRecipe : RecipeFamily
    {
        public FruitMuffinLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FruitMuffinSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fruit Muffin Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fruit", 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitMuffinItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FruitMuffinLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fruit Muffin Large Bulk"), recipeType: typeof(FruitMuffinLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HuckleberryFritterBulkRecipe (Chef/Baking/HuckleberryFritterBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Huckleberry Fritter Item")]
    public partial class HuckleberryFritterSmallBulkRecipe : RecipeFamily
    {
        public HuckleberryFritterSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberryFritterSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Fritter Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(HuckleberryExtractItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryFritterItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberryFritterSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Fritter Small Bulk"), recipeType: typeof(HuckleberryFritterSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Huckleberry Fritter Item")]
    public partial class HuckleberryFritterLargeBulkRecipe : RecipeFamily
    {
        public HuckleberryFritterLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberryFritterSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Fritter Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(HuckleberryExtractItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryFritterItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberryFritterLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Fritter Large Bulk"), recipeType: typeof(HuckleberryFritterLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HuckleberryPieBulkRecipe (Chef/Baking/HuckleberryPieBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Huckleberry Pie Item")]
    public partial class HuckleberryPieSmallBulkRecipe : RecipeFamily
    {
        public HuckleberryPieSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberryPieSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Pie Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(HuckleberriesItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fat", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryPieItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberryPieSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Pie Small Bulk"), recipeType: typeof(HuckleberryPieSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Huckleberry Pie Item")]
    public partial class HuckleberryPieLargeBulkRecipe : RecipeFamily
    {
        public HuckleberryPieLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberryPieSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Pie Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(HuckleberriesItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fat", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryPieItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberryPieLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Pie Large Bulk"), recipeType: typeof(HuckleberryPieLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LeavenedDoughBulkRecipe (Chef/Baking/LeavenedDoughBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]	// 1
    [Ecopedia("Food", "Baking", subPageName: "Leavened Dough Item Small Bulk")]
    public partial class LeavenedDoughSmallBulkRecipe : RecipeFamily
    {
        public LeavenedDoughSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LeavenedDoughSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Leavened Dough Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(YeastItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LeavenedDoughItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LeavenedDoughSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Leavened Dough Small Bulk"), recipeType: typeof(LeavenedDoughSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]	// 1
    [Ecopedia("Food", "Baking", subPageName: "Leavened Dough Item Small Bulk")]
    public partial class LeavenedDoughLargeBulkRecipe : RecipeFamily
    {
        public LeavenedDoughLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LeavenedDoughSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Leavened Dough Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(YeastItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LeavenedDoughItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LeavenedDoughLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Leavened Dough Large Bulk"), recipeType: typeof(LeavenedDoughLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MeatPieBulkRecipe (Chef/Baking/MeatPieBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Meat Pie Item")]
    public partial class MeatPieSmallBulkRecipe : RecipeFamily
    {
        public MeatPieSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeatPieSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Meat Pie Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 12.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fat", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatPieItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeatPieSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Meat Pie Small Bulk"), recipeType: typeof(MeatPieSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 5
    // [Ecopedia("Food", "Baking", subPageName: "Meat Pie Item")]
    public partial class MeatPieLargeBulkRecipe : RecipeFamily
    {
        public MeatPieLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeatPieSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Meat Pie Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 12.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fat", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatPieItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeatPieLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Meat Pie Large Bulk"), recipeType: typeof(MeatPieLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MeltingFatBulkRecipe (Chef/Baking/MeltingFatBulk.cs).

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


    [RequiresSkill(typeof(BakingSkill), 4)]		// 2
    public partial class MeltingFatSmallBulkRecipe : RecipeFamily
    {
        public MeltingFatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeltingFatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Melting Fat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TallowItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeltingFatSmallBulkRecipe), start: 0.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Melting Fat Small Bulk"), recipeType: typeof(MeltingFatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]		// 2
    public partial class MeltingFatLargeBulkRecipe : RecipeFamily
    {
        public MeltingFatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeltingFatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Melting Fat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TallowItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeltingFatLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Melting Fat Large Bulk"), recipeType: typeof(MeltingFatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PastryDoughBulkRecipe (Chef/Baking/PastryDoughBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 3)]	// 1
    // [Ecopedia("Food", "Baking", subPageName: "Pastry Dough Item Small Bulk")]
    public partial class PastryDoughSmallBulkRecipe : RecipeFamily
    {
        public PastryDoughSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PastryDoughSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pastry Dough Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(YeastItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fat", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PastryDoughItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PastryDoughSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pastry Dough Small Bulk"), recipeType: typeof(PastryDoughSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]	// 1
    // [Ecopedia("Food", "Baking", subPageName: "Pastry Dough Item Small Bulk")]
    public partial class PastryDoughLargeBulkRecipe : RecipeFamily
    {
        public PastryDoughLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PastryDoughSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pastry Dough Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlourItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(YeastItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Fat", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PastryDoughItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PastryDoughLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pastry Dough Large Bulk"), recipeType: typeof(PastryDoughLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RoastPumpkinBulkRecipe (Chef/Baking/RoastPumpkinBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 5)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Roast Pumpkin Item")]
    public partial class RoastPumpkinSmallBulkRecipe : RecipeFamily
    {
        public RoastPumpkinSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RoastPumpkinSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Roast Pumpkin Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PumpkinItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RoastPumpkinItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RoastPumpkinSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Roast Pumpkin Small Bulk"), recipeType: typeof(RoastPumpkinSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 3
    // [Ecopedia("Food", "Baking", subPageName: "Roast Pumpkin Item")]
    public partial class RoastPumpkinLargeBulkRecipe : RecipeFamily
    {
        public RoastPumpkinLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RoastPumpkinSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Roast Pumpkin Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PumpkinItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RoastPumpkinItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RoastPumpkinLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Roast Pumpkin Large Bulk"), recipeType: typeof(RoastPumpkinLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WorldlyDonutBulkRecipe (Chef/Baking/WorldlyDonutBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(BakingSkill), 6)]  // 4
    // [Ecopedia("Food", "Baking", subPageName: "Worldly Donut Item")]
    public partial class WorldlyDonutSmallBulkRecipe : RecipeFamily
    {
        public WorldlyDonutSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WorldlyDonutSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Worldly Donut Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WorldlyDonutItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WorldlyDonutSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Worldly Donut Small Bulk"), recipeType: typeof(WorldlyDonutSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(BakingSkill), 7)]  // 4
    // [Ecopedia("Food", "Baking", subPageName: "Worldly Donut Item")]
    public partial class WorldlyDonutLargeBulkRecipe : RecipeFamily
    {
        public WorldlyDonutLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WorldlyDonutSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Worldly Donut Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement(typeof(PastryDoughItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WorldlyDonutItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(BakingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WorldlyDonutLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(BakingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Worldly Donut Large Bulk"), recipeType: typeof(WorldlyDonutLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BannockBulkRecipe (Chef/Campfire/BannockBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Bannock Item")]
    public partial class BannockMediumBulkRecipe : RecipeFamily
    {
        public BannockMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BannockTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Bannock Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BannockItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.00f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BannockMediumBulkRecipe), start: 0.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bannock Medium Bulk"), recipeType: typeof(BannockMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Bannock Item")]
    public partial class BannockLargeBulkRecipe : RecipeFamily
    {
        public BannockLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BannockTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bannock Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BannockItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.00f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BannockLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bannock Large Bulk"), recipeType: typeof(BannockLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BeetCampfireSaladBulkRecipe (Chef/Campfire/BeetCampfireSaladBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 1
    public partial class BeetCampfireSaladMediumBulkRecipe : RecipeFamily
    {
        public BeetCampfireSaladMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeetCampfireSaladTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Beet Campfire Salad Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fruit", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                    new IngredientElement("Greens", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeetCampfireSaladItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeetCampfireSaladMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Beet Campfire Salad Medium Bulk"), recipeType: typeof(BeetCampfireSaladMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 1
    public partial class BeetCampfireSaladLargeBulkRecipe : RecipeFamily
    {
        public BeetCampfireSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeetCampfireSaladTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Beet Campfire Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fruit", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                    new IngredientElement("Greens", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeetCampfireSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeetCampfireSaladLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Beet Campfire Salad Large Bulk"), recipeType: typeof(BeetCampfireSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BoiledGrainsBulkRecipe (Chef/Campfire/BoiledGrainsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 2)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Boiled Grains Item")]
    public partial class BoiledGrainsSmallBulkRecipe : RecipeFamily
    {
        public BoiledGrainsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoiledGrainsSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Boiled Grains Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Grain", 1.0f*BulkRecipeSizes.SmallMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoiledGrainsItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.SmallMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoiledGrainsSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiled Grains Small Bulk"), recipeType: typeof(BoiledGrainsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Boiled Grains Item")]
    public partial class BoiledGrainsLargeBulkRecipe : RecipeFamily
    {
        public BoiledGrainsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoiledGrainsSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Boiled Grains Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Grain", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoiledGrainsItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoiledGrainsLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Boiled Grains Large Bulk"), recipeType: typeof(BoiledGrainsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireAnimalMediumBulkRecipe (Chef/Campfire/CampfireAnimalMediumBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfireAnimalMediumMediumBulkRecipe : RecipeFamily
    {
        public CampfireAnimalMediumMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireAnimalMediumTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Animal Medium Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("MediumCarcass", 1.0f*BulkRecipeSizes.MediumMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(4.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<TallowItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireAnimalMediumMediumBulkRecipe), start: 1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Animal Medium Medium Bulk"), recipeType: typeof(CampfireAnimalMediumMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfireAnimalMediumLargeBulkRecipe : RecipeFamily
    {
        public CampfireAnimalMediumLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireAnimalMediumTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Animal Medium Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("MediumCarcass", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<TallowItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireAnimalMediumLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Animal Medium Large Bulk"), recipeType: typeof(CampfireAnimalMediumLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireAnimalSmallBulkRecipe (Chef/Campfire/CampfireAnimalSmallBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfireAnimalSmallMediumBulkRecipe : RecipeFamily
    {
        public CampfireAnimalSmallMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireAnimalSmallTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Animal Small Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("SmallCarcass", 1.0f*BulkRecipeSizes.MediumMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireAnimalSmallMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Animal Small Medium Bulk"), recipeType: typeof(CampfireAnimalSmallMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfireAnimalSmallLargeBulkRecipe : RecipeFamily
    {
        public CampfireAnimalSmallLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireAnimalSmallTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Animal Small Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("SmallCarcass", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireAnimalSmallLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Animal Small Large Bulk"), recipeType: typeof(CampfireAnimalSmallLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireAnimalTinyBulkRecipe (Chef/Campfire/CampfireAnimalTinyBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfireAnimalTinyMediumBulkRecipe : RecipeFamily
    {
        public CampfireAnimalTinyMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireAnimalTinyTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Animal Tiny Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("TinyCarcass", 1.0f*BulkRecipeSizes.MediumMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireAnimalTinyMediumBulkRecipe), start: 0.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Animal Tiny Medium Bulk"), recipeType: typeof(CampfireAnimalTinyMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfireAnimalTinyLargeBulkRecipe : RecipeFamily
    {
        public CampfireAnimalTinyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireAnimalTinyTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Animal Tiny Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("TinyCarcass", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireAnimalTinyLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Animal Tiny Large Bulk"), recipeType: typeof(CampfireAnimalTinyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireBisonBulkRecipe (Chef/Campfire/CampfireBisonBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfireBisonMediumBulkRecipe : RecipeFamily
    {
        public CampfireBisonMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireBisonTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Bison Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BisonCarcassItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(8.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<TallowItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireBisonMediumBulkRecipe), start: 1.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Bison Medium Bulk"), recipeType: typeof(CampfireBisonMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfireBisonLargeBulkRecipe : RecipeFamily
    {
        public CampfireBisonLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireBisonTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Bison Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BisonCarcassItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(8.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<TallowItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireBisonLargeBulkRecipe), start: 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Bison Large Bulk"), recipeType: typeof(CampfireBisonLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireFishLargeBulkRecipe (Chef/Campfire/CampfireFishLargeBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfireFishLargeMediumBulkRecipe : RecipeFamily
    {
        public CampfireFishLargeMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireFishLargeTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Fish Large Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("LargeFish", 1.0f*BulkRecipeSizes.MediumMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(5.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireFishLargeMediumBulkRecipe), start: 1.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Fish Large Medium Bulk"), recipeType: typeof(CampfireFishLargeMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfireFishLargeLargeBulkRecipe : RecipeFamily
    {
        public CampfireFishLargeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireFishLargeTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Fish Large Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("LargeFish", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(5.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireFishLargeLargeBulkRecipe), start: 1.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Fish Large Large Bulk"), recipeType: typeof(CampfireFishLargeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireFishMediumBulkRecipe (Chef/Campfire/CampfireFishMediumBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfireFishMediumMediumBulkRecipe : RecipeFamily
    {
        public CampfireFishMediumMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireFishMediumTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Fish Medium Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("MediumFish", 1.0f*BulkRecipeSizes.MediumMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireFishMediumMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Fish Medium Medium Bulk"), recipeType: typeof(CampfireFishMediumMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfireFishMediumLargeBulkRecipe : RecipeFamily
    {
        public CampfireFishMediumLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireFishMediumTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Fish Medium Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("MediumFish", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireFishMediumLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Fish Medium Large Bulk"), recipeType: typeof(CampfireFishMediumLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireFishSmallBulkRecipe (Chef/Campfire/CampfireFishSmallBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfireFishSmallMediumBulkRecipe : RecipeFamily
    {
        public CampfireFishSmallMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireFishSmallTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Fish Small Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("SmallFish", 1.0f*BulkRecipeSizes.MediumMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireFishSmallMediumBulkRecipe), start: 0.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Fish Small Medium Bulk"), recipeType: typeof(CampfireFishSmallMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfireFishSmallLargeBulkRecipe : RecipeFamily
    {
        public CampfireFishSmallLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireFishSmallTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Fish Small Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("SmallFish", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireFishSmallLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Fish Small Large Bulk"), recipeType: typeof(CampfireFishSmallLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfirePacificSardineBulkRecipe (Chef/Campfire/CampfirePacificSardineBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CampfirePacificSardineMediumBulkRecipe : RecipeFamily
    {
        public CampfirePacificSardineMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfirePacificSardineTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Pacific Sardine Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PacificSardineItem), 3.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfirePacificSardineMediumBulkRecipe), start: 0.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Pacific Sardine Medium Bulk"), recipeType: typeof(CampfirePacificSardineMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CampfirePacificSardineLargeBulkRecipe : RecipeFamily
    {
        public CampfirePacificSardineLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfirePacificSardineTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Pacific Sardine Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PacificSardineItem), 3.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfirePacificSardineLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Pacific Sardine Large Bulk"), recipeType: typeof(CampfirePacificSardineLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CampfireRoastBulkRecipe (Chef/Campfire/CampfireRoastBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 2
    public partial class CampfireRoastMediumBulkRecipe : RecipeFamily
    {
        public CampfireRoastMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireRoastTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Roast Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawRoastItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CampfireRoastItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireRoastMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Roast Medium Bulk"), recipeType: typeof(CampfireRoastMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 2
    public partial class CampfireRoastLargeBulkRecipe : RecipeFamily
    {
        public CampfireRoastLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CampfireRoastTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Campfire Roast Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawRoastItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CampfireRoastItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CampfireRoastLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Campfire Roast Large Bulk"), recipeType: typeof(CampfireRoastLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredAgaveBulkRecipe (Chef/Campfire/CharredAgaveBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Agave Item")]
    public partial class CharredAgaveMediumBulkRecipe : RecipeFamily
    {
        public CharredAgaveMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredAgaveTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Agave Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AgaveLeavesItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredAgaveItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredAgaveMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Agave Medium Bulk"), recipeType: typeof(CharredAgaveMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Agave Item")]
    public partial class CharredAgaveLargeBulkRecipe : RecipeFamily
    {
        public CharredAgaveLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredAgaveTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Agave Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AgaveLeavesItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredAgaveItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredAgaveLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Agave Large Bulk"), recipeType: typeof(CharredAgaveLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredBeansBulkRecipe (Chef/Campfire/CharredBeansBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Beans Item")]
    public partial class CharredBeansMediumBulkRecipe : RecipeFamily
    {
        public CharredBeansMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredBeansTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Beans Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredBeansItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredBeansMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Beans Medium Bulk"), recipeType: typeof(CharredBeansMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Beans Item")]
    public partial class CharredBeansLargeBulkRecipe : RecipeFamily
    {
        public CharredBeansLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredBeansTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Beans Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredBeansItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredBeansLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Beans Large Bulk"), recipeType: typeof(CharredBeansLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredBeetBulkRecipe (Chef/Campfire/CharredBeetBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Beet Item")]
    public partial class CharredBeetMediumBulkRecipe : RecipeFamily
    {
        public CharredBeetMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredBeetTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Beet Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredBeetItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredBeetMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Beet Medium Bulk"), recipeType: typeof(CharredBeetMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Beet Item")]
    public partial class CharredBeetLargeBulkRecipe : RecipeFamily
    {
        public CharredBeetLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredBeetTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Beet Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredBeetItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredBeetLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Beet Large Bulk"), recipeType: typeof(CharredBeetLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredCactusFruitBulkRecipe (Chef/Campfire/CharredCactusFruitBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Cactus Fruit Item")]
    public partial class CharredCactusFruitMediumBulkRecipe : RecipeFamily
    {
        public CharredCactusFruitMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredCactusFruitTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Cactus Fruit Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GiantCactusFruitItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredCactusFruitItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredCactusFruitMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Cactus Fruit Medium Bulk"), recipeType: typeof(CharredCactusFruitMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Cactus Fruit Item")]
    public partial class CharredCactusFruitLargeBulkRecipe : RecipeFamily
    {
        public CharredCactusFruitLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredCactusFruitTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Cactus Fruit Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GiantCactusFruitItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredCactusFruitItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredCactusFruitLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Cactus Fruit Large Bulk"), recipeType: typeof(CharredCactusFruitLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredCamasBulbBulkRecipe (Chef/Campfire/CharredCamasBulbBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Camas Bulb Item")]
    public partial class CharredCamasBulbMediumBulkRecipe : RecipeFamily
    {
        public CharredCamasBulbMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredCamasBulbTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Camas Bulb Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredCamasBulbItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredCamasBulbMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Camas Bulb Medium Bulk"), recipeType: typeof(CharredCamasBulbMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Camas Bulb Item")]
    public partial class CharredCamasBulbLargeBulkRecipe : RecipeFamily
    {
        public CharredCamasBulbLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredCamasBulbTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Camas Bulb Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredCamasBulbItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredCamasBulbLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Camas Bulb Large Bulk"), recipeType: typeof(CharredCamasBulbLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredCornBulkRecipe (Chef/Campfire/CharredCornBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Corn Item")]
    public partial class CharredCornMediumBulkRecipe : RecipeFamily
    {
        public CharredCornMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredCornTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Corn Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredCornItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredCornMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Corn Medium Bulk"), recipeType: typeof(CharredCornMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Corn Item")]
    public partial class CharredCornLargeBulkRecipe : RecipeFamily
    {
        public CharredCornLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredCornTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Corn Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredCornItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredCornLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Corn Large Bulk"), recipeType: typeof(CharredCornLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredFireweedShootsBulkRecipe (Chef/Campfire/CharredFireweedShootsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Fireweed Shoots Item")]
    public partial class CharredFireweedShootsMediumBulkRecipe : RecipeFamily
    {
        public CharredFireweedShootsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredFireweedShootsTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Fireweed Shoots Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FireweedShootsItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFireweedShootsItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredFireweedShootsMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Fireweed Shoots Medium Bulk"), recipeType: typeof(CharredFireweedShootsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Fireweed Shoots Item")]
    public partial class CharredFireweedShootsLargeBulkRecipe : RecipeFamily
    {
        public CharredFireweedShootsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredFireweedShootsTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Fireweed Shoots Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FireweedShootsItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFireweedShootsItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredFireweedShootsLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Fireweed Shoots Large Bulk"), recipeType: typeof(CharredFireweedShootsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredFishBulkRecipe (Chef/Campfire/CharredFishBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Fish Item")]
    public partial class CharredFishMediumBulkRecipe : RecipeFamily
    {
        public CharredFishMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredFishTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Fish Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredFishMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Fish Medium Bulk"), recipeType: typeof(CharredFishMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Charred Fish Item")]
    public partial class CharredFishLargeBulkRecipe : RecipeFamily
    {
        public CharredFishLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredFishTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Fish Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredFishItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredFishLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Fish Large Bulk"), recipeType: typeof(CharredFishLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredHeartOfPalmBulkRecipe (Chef/Campfire/CharredHeartOfPalmBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
	// [Ecopedia("Food", "Charred Food", subPageName: "Charred Heart Of Palm Item")]
    public partial class CharredHeartOfPalmMediumBulkRecipe : RecipeFamily
    {
        public CharredHeartOfPalmMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredHeartOfPalmTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Heart Of Palm Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredHeartOfPalmItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredHeartOfPalmMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Heart Of Palm Medium Bulk"), recipeType: typeof(CharredHeartOfPalmMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
	// [Ecopedia("Food", "Charred Food", subPageName: "Charred Heart Of Palm Item")]
    public partial class CharredHeartOfPalmLargeBulkRecipe : RecipeFamily
    {
        public CharredHeartOfPalmLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredHeartOfPalmTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Heart Of Palm Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredHeartOfPalmItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredHeartOfPalmLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Heart Of Palm Large Bulk"), recipeType: typeof(CharredHeartOfPalmLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredMeatBulkRecipe (Chef/Campfire/CharredMeatBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CharredMeatMediumBulkRecipe : RecipeFamily
    {
        public CharredMeatMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredMeatTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Meat Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredMeatMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Meat Medium Bulk"), recipeType: typeof(CharredMeatMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CharredMeatLargeBulkRecipe : RecipeFamily
    {
        public CharredMeatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredMeatTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Meat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMeatItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredMeatLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Meat Large Bulk"), recipeType: typeof(CharredMeatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredMushroomsBulkRecipe (Chef/Campfire/CharredMushroomsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CharredMushroomsMediumBulkRecipe : RecipeFamily
    {
        public CharredMushroomsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredMushroomsTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Mushrooms Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Fungus", 1.0f*BulkRecipeSizes.MediumMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMushroomsItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredMushroomsMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Mushrooms Medium Bulk"), recipeType: typeof(CharredMushroomsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CharredMushroomsLargeBulkRecipe : RecipeFamily
    {
        public CharredMushroomsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredMushroomsTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Mushrooms Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Fungus", 1.0f*BulkRecipeSizes.LargeMultiplier, true), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredMushroomsItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredMushroomsLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Mushrooms Large Bulk"), recipeType: typeof(CharredMushroomsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredPapayaBulkRecipe (Chef/Campfire/CharredPapayaBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CharredPapayaMediumBulkRecipe : RecipeFamily
    {
        public CharredPapayaMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredPapayaTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Papaya Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredPapayaItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredPapayaMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Papaya Medium Bulk"), recipeType: typeof(CharredPapayaMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CharredPapayaLargeBulkRecipe : RecipeFamily
    {
        public CharredPapayaLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredPapayaTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Papaya Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredPapayaItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredPapayaLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Papaya Large Bulk"), recipeType: typeof(CharredPapayaLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredPineappleBulkRecipe (Chef/Campfire/CharredPineappleBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CharredPineappleMediumBulkRecipe : RecipeFamily
    {
        public CharredPineappleMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredPineappleTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Pineapple Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PineappleItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredPineappleItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredPineappleMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Pineapple Medium Bulk"), recipeType: typeof(CharredPineappleMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CharredPineappleLargeBulkRecipe : RecipeFamily
    {
        public CharredPineappleLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredPineappleTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Pineapple Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PineappleItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredPineappleItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredPineappleLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Pineapple Large Bulk"), recipeType: typeof(CharredPineappleLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredSausageBulkRecipe (Chef/Campfire/CharredSausageBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 1
    public partial class CharredSausageMediumBulkRecipe : RecipeFamily
    {
        public CharredSausageMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredSausageTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Sausage Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawSausageItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredSausageItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredSausageMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Sausage Medium Bulk"), recipeType: typeof(CharredSausageMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 1
    public partial class CharredSausageLargeBulkRecipe : RecipeFamily
    {
        public CharredSausageLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredSausageTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Sausage Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawSausageItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredSausageItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredSausageLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Sausage Large Bulk"), recipeType: typeof(CharredSausageLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredTaroBulkRecipe (Chef/Campfire/CharredTaroBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CharredTaroMediumBulkRecipe : RecipeFamily
    {
        public CharredTaroMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredTaroTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Taro Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredTaroItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredTaroMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Taro Medium Bulk"), recipeType: typeof(CharredTaroMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CharredTaroLargeBulkRecipe : RecipeFamily
    {
        public CharredTaroLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredTaroTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Taro Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredTaroItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredTaroLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Taro Large Bulk"), recipeType: typeof(CharredTaroLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredTomatoBulkRecipe (Chef/Campfire/CharredTomatoBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    public partial class CharredTomatoMediumBulkRecipe : RecipeFamily
    {
        public CharredTomatoMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredTomatoTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Tomato Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredTomatoItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredTomatoMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Tomato Medium Bulk"), recipeType: typeof(CharredTomatoMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    public partial class CharredTomatoLargeBulkRecipe : RecipeFamily
    {
        public CharredTomatoLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredTomatoTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Tomato Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CharredTomatoItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CharredTomatoLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Tomato Large Bulk"), recipeType: typeof(CharredTomatoLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FernCampfireSaladBulkRecipe (Chef/Campfire/FernCampfireSaladBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 1
    public partial class FernCampfireSaladMediumBulkRecipe : RecipeFamily
    {
        public FernCampfireSaladMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FernCampfireSaladTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fern Campfire Salad Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(HuckleberriesItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Vegetable", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FernCampfireSaladItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FernCampfireSaladMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fern Campfire Salad Medium Bulk"), recipeType: typeof(FernCampfireSaladMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 1
    public partial class FernCampfireSaladLargeBulkRecipe : RecipeFamily
    {
        public FernCampfireSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FernCampfireSaladTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fern Campfire Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(HuckleberriesItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Vegetable", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FernCampfireSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FernCampfireSaladLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fern Campfire Salad Large Bulk"), recipeType: typeof(FernCampfireSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FieldCampfireStewBulkRecipe (Chef/Campfire/FieldCampfireStewBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 4
    public partial class FieldCampfireStewMediumBulkRecipe : RecipeFamily
    {
        public FieldCampfireStewMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FieldCampfireStewTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Field Campfire Stew Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FieldCampfireStewItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FieldCampfireStewMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Field Campfire Stew Medium Bulk"), recipeType: typeof(FieldCampfireStewMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 4
    public partial class FieldCampfireStewLargeBulkRecipe : RecipeFamily
    {
        public FieldCampfireStewLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FieldCampfireStewTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Field Campfire Stew Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FieldCampfireStewItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FieldCampfireStewLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Field Campfire Stew Large Bulk"), recipeType: typeof(FieldCampfireStewLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FishStewBulkRecipe (Chef/Campfire/FishStewBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 3
    public partial class FishStewMediumBulkRecipe : RecipeFamily
    {
        public FishStewMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishStewTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fish Stew Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredFishItem), 4.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatyStewItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishStewMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Stew Medium Bulk"), recipeType: typeof(FishStewMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 3
    public partial class FishStewLargeBulkRecipe : RecipeFamily
    {
        public FishStewLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishStewTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fish Stew Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredFishItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatyStewItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishStewLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Stew Large Bulk"), recipeType: typeof(FishStewLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FriedCamasBulkRecipe (Chef/Campfire/FriedCamasBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Camas Item")]
    public partial class FriedCamasMediumBulkRecipe : RecipeFamily
    {
        public FriedCamasMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedCamasTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fried Camas Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedCamasItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedCamasMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Camas Medium Bulk"), recipeType: typeof(FriedCamasMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Camas Item")]
    public partial class FriedCamasLargeBulkRecipe : RecipeFamily
    {
        public FriedCamasLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedCamasTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fried Camas Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedCamasItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedCamasLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Camas Large Bulk"), recipeType: typeof(FriedCamasLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FriedFiddleheadsBulkRecipe (Chef/Campfire/FriedFiddleheadsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Fiddleheads Item")]
    public partial class FriedFiddleheadsMediumBulkRecipe : RecipeFamily
    {
        public FriedFiddleheadsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedFiddleheadsTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fried Fiddleheads Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedFiddleheadsItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedFiddleheadsMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Fiddleheads Medium Bulk"), recipeType: typeof(FriedFiddleheadsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Fiddleheads Item")]
    public partial class FriedFiddleheadsLargeBulkRecipe : RecipeFamily
    {
        public FriedFiddleheadsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedFiddleheadsTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fried Fiddleheads Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedFiddleheadsItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedFiddleheadsLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Fiddleheads Large Bulk"), recipeType: typeof(FriedFiddleheadsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FriedHeartsOfPalmBulkRecipe (Chef/Campfire/FriedHeartsOfPalmBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Hearts Of Palm Item")]
    public partial class FriedHeartsOfPalmMediumBulkRecipe : RecipeFamily
    {
        public FriedHeartsOfPalmMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedHeartsOfPalmTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fried Hearts Of Palm Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedHeartsOfPalmItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedHeartsOfPalmMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Hearts Of Palm Medium Bulk"), recipeType: typeof(FriedHeartsOfPalmMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Hearts Of Palm Item")]
    public partial class FriedHeartsOfPalmLargeBulkRecipe : RecipeFamily
    {
        public FriedHeartsOfPalmLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedHeartsOfPalmTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fried Hearts Of Palm Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HeartOfPalmItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedHeartsOfPalmItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedHeartsOfPalmLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Hearts Of Palm Large Bulk"), recipeType: typeof(FriedHeartsOfPalmLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FriedTaroBulkRecipe (Chef/Campfire/FriedTaroBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Taro Item")]
    public partial class FriedTaroMediumBulkRecipe : RecipeFamily
    {
        public FriedTaroMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedTaroTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fried Taro Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedTaroItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedTaroMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Taro Medium Bulk"), recipeType: typeof(FriedTaroMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Taro Item")]
    public partial class FriedTaroLargeBulkRecipe : RecipeFamily
    {
        public FriedTaroLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedTaroTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fried Taro Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedTaroItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedTaroLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Taro Large Bulk"), recipeType: typeof(FriedTaroLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FriedTomatoesBulkRecipe (Chef/Campfire/FriedTomatoesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Tomatoes Item")]
    public partial class FriedTomatoesMediumBulkRecipe : RecipeFamily
    {
        public FriedTomatoesMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedTomatoesTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fried Tomatoes Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedTomatoesItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedTomatoesMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Tomatoes Medium Bulk"), recipeType: typeof(FriedTomatoesMediumBulkRecipe));
            this.ModsPostInitialize();

            // Register our RecipeFamily instance with the crafting system so it can be crafted.
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }

        /// <summary>Hook for mods to customize RecipeFamily before initialization. You can change recipes, xp, labor, time here.</summary>
        partial void ModsPreInitialize();

        /// <summary>Hook for mods to customize RecipeFamily after initialization, but before registration. You can change skill requirements here.</summary>
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Campfire", subPageName: "Fried Tomatoes Item")]
    public partial class FriedTomatoesLargeBulkRecipe : RecipeFamily
    {
        public FriedTomatoesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FriedTomatoesTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fried Tomatoes Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FriedTomatoesItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FriedTomatoesLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fried Tomatoes Large Bulk"), recipeType: typeof(FriedTomatoesLargeBulkRecipe));
            this.ModsPostInitialize();

            // Register our RecipeFamily instance with the crafting system so it can be crafted.
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }

        /// <summary>Hook for mods to customize RecipeFamily before initialization. You can change recipes, xp, labor, time here.</summary>
        partial void ModsPreInitialize();

        /// <summary>Hook for mods to customize RecipeFamily after initialization, but before registration. You can change skill requirements here.</summary>
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for JungleCampfireSaladBulkRecipe (Chef/Campfire/JungleCampfireSaladBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 1
    public partial class JungleCampfireSaladMediumBulkRecipe : RecipeFamily
    {
        public JungleCampfireSaladMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "JungleCampfireSaladTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Jungle Campfire Salad Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(PineappleItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(HeartOfPalmItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Greens", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<JungleCampfireSaladItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(JungleCampfireSaladMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Jungle Campfire Salad Medium Bulk"), recipeType: typeof(JungleCampfireSaladMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 1
    public partial class JungleCampfireSaladLargeBulkRecipe : RecipeFamily
    {
        public JungleCampfireSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "JungleCampfireSaladTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Jungle Campfire Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(PineappleItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(HeartOfPalmItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Greens", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<JungleCampfireSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(JungleCampfireSaladLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Jungle Campfire Salad Large Bulk"), recipeType: typeof(JungleCampfireSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for JungleCampfireStewBulkRecipe (Chef/Campfire/JungleCampfireStewBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 4
    public partial class JungleCampfireStewMediumBulkRecipe : RecipeFamily
    {
        public JungleCampfireStewMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "JungleCampfireStewTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Jungle Campfire Stew Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                    new IngredientElement("Fungus", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<JungleCampfireStewItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(JungleCampfireStewMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Jungle Campfire Stew Medium Bulk"), recipeType: typeof(JungleCampfireStewMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 4
    public partial class JungleCampfireStewLargeBulkRecipe : RecipeFamily
    {
        public JungleCampfireStewLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "JungleCampfireStewTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Jungle Campfire Stew Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                    new IngredientElement("Fungus", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<JungleCampfireStewItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(JungleCampfireStewLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Jungle Campfire Stew Large Bulk"), recipeType: typeof(JungleCampfireStewLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MeatyStewBulkRecipe (Chef/Campfire/MeatyStewBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 6)]  // 3
    public partial class MeatyStewMediumBulkRecipe : RecipeFamily
    {
        public MeatyStewMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeatyStewTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Meaty Stew Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredMeatItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatyStewItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeatyStewMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Meaty Stew Medium Bulk"), recipeType: typeof(MeatyStewMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 3
    public partial class MeatyStewLargeBulkRecipe : RecipeFamily
    {
        public MeatyStewLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeatyStewTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Meaty Stew Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredMeatItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatyStewItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeatyStewLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Meaty Stew Large Bulk"), recipeType: typeof(MeatyStewLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RenderFatBulkRecipe (Chef/Campfire/RenderFatBulk.cs).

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


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]	// 1
    public partial class RenderFatMediumBulkRecipe : RecipeFamily
    {
        public RenderFatMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RenderFatTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Render Fat Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 10.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TallowItem>(5.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RenderFatMediumBulkRecipe), start: 0.8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Render Fat Medium Bulk"), recipeType: typeof(RenderFatMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]	// 1
    public partial class RenderFatLargeBulkRecipe : RecipeFamily
    {
        public RenderFatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RenderFatTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Render Fat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TallowItem>(5.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RenderFatLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Render Fat Large Bulk"), recipeType: typeof(RenderFatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RootCampfireSaladBulkRecipe (Chef/Campfire/RootCampfireSaladBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 1
    public partial class RootCampfireSaladMediumBulkRecipe : RecipeFamily
    {
        public RootCampfireSaladMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RootCampfireSaladTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Root Campfire Salad Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(TaroRootItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Greens", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RootCampfireSaladItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RootCampfireSaladMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Root Campfire Salad Medium Bulk"), recipeType: typeof(RootCampfireSaladMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 1
    public partial class RootCampfireSaladLargeBulkRecipe : RecipeFamily
    {
        public RootCampfireSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RootCampfireSaladTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Root Campfire Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(TaroRootItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Greens", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RootCampfireSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RootCampfireSaladLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Root Campfire Salad Large Bulk"), recipeType: typeof(RootCampfireSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RootCampfireStewBulkRecipe (Chef/Campfire/RootCampfireStewBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 4
    public partial class RootCampfireStewMediumBulkRecipe : RecipeFamily
    {
        public RootCampfireStewMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RootCampfireStewTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Root Campfire Stew Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RootCampfireStewItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RootCampfireStewMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Root Campfire Stew Medium Bulk"), recipeType: typeof(RootCampfireStewMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 4
    public partial class RootCampfireStewLargeBulkRecipe : RecipeFamily
    {
        public RootCampfireStewLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RootCampfireStewTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Root Campfire Stew Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(CamasBulbItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(ScrapMeatItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fat", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RootCampfireStewItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RootCampfireStewLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Root Campfire Stew Large Bulk"), recipeType: typeof(RootCampfireStewLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ToppedPorridgeBulkRecipe (Chef/Campfire/ToppedPorridgeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 1
    public partial class ToppedPorridgeMediumBulkRecipe : RecipeFamily
    {
        public ToppedPorridgeMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ToppedPorridgeTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Topped Porridge Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledGrainsItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fruit", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ToppedPorridgeItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ToppedPorridgeMediumBulkRecipe), start: 0.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Topped Porridge Medium Bulk"), recipeType: typeof(ToppedPorridgeMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 1
    public partial class ToppedPorridgeLargeBulkRecipe : RecipeFamily
    {
        public ToppedPorridgeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ToppedPorridgeTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Topped Porridge Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoiledGrainsItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Fruit", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ToppedPorridgeItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ToppedPorridgeLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Topped Porridge Large Bulk"), recipeType: typeof(ToppedPorridgeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WildStewBulkRecipe (Chef/Campfire/WildStewBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 6
    public partial class WildStewMediumBulkRecipe : RecipeFamily
    {
        public WildStewMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WildStewTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wild Stew Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 2.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(BeansItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Vegetable", 1.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WildStewItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WildStewMediumBulkRecipe), start: 0.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wild Stew Medium Bulk"), recipeType: typeof(WildStewMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 6
    public partial class WildStewLargeBulkRecipe : RecipeFamily
    {
        public WildStewLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WildStewTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wild Stew Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(BeansItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(BeetItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement(typeof(FlourItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)),
                    new IngredientElement("Vegetable", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WildStewItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WildStewLargeBulkRecipe), start: 0.6f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wild Stew Large Bulk"), recipeType: typeof(WildStewLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WiltedFiddleheadsBulkRecipe (Chef/Campfire/WiltedFiddleheadsBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CampfireCookingSkill), 5)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Wilted Fiddleheads Item")]
    public partial class WiltedFiddleheadsMediumBulkRecipe : RecipeFamily
    {
        public WiltedFiddleheadsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WiltedFiddleheadsTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wilted Fiddleheads Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 1.0f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WiltedFiddleheadsItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.MediumMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WiltedFiddleheadsMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wilted Fiddleheads Medium Bulk"), recipeType: typeof(WiltedFiddleheadsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CampfireCookingSkill), 7)]  // 0
    // [Ecopedia("Food", "Charred Food", subPageName: "Wilted Fiddleheads Item")]
    public partial class WiltedFiddleheadsLargeBulkRecipe : RecipeFamily
    {
        public WiltedFiddleheadsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WiltedFiddleheadsTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wilted Fiddleheads Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WiltedFiddleheadsItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CampfireCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WiltedFiddleheadsLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CampfireCookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wilted Fiddleheads Large Bulk"), recipeType: typeof(WiltedFiddleheadsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AutumnStewBulkRecipe (Chef/Cooking/AutumnStewBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 4)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Autumn Stew Item")]
    public partial class AutumnStewSmallBulkRecipe : RecipeFamily
    {
        public AutumnStewSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AutumnStewSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Autumn Stew Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PumpkinItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeansItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Greens", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AutumnStewItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AutumnStewSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Autumn Stew Small Bulk"), recipeType: typeof(AutumnStewSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 2
    // [Ecopedia("Food", "Cooking", subPageName: "Autumn Stew Item")]
    public partial class AutumnStewLargeBulkRecipe : RecipeFamily
    {
        public AutumnStewLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AutumnStewSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Autumn Stew Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PumpkinItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeansItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Greens", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AutumnStewItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AutumnStewLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Autumn Stew Large Bulk"), recipeType: typeof(AutumnStewLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ClamChowderBulkRecipe (Chef/Cooking/ClamChowderBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 7)]  // 5
    // [Ecopedia("Food", "Cooking", subPageName: "Clam Chowder Item")]
    public partial class ClamChowderSmallBulkRecipe : RecipeFamily
    {
        public ClamChowderSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ClamChowderSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Clam Chowder Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClamItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TaroRootItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ClamChowderItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ClamChowderSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Clam Chowder Small Bulk"), recipeType: typeof(ClamChowderSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 5
    // [Ecopedia("Food", "Cooking", subPageName: "Clam Chowder Item")]
    public partial class ClamChowderLargeBulkRecipe : RecipeFamily
    {
        public ClamChowderLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ClamChowderSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Clam Chowder Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClamItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TaroRootItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ClamChowderItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ClamChowderLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Clam Chowder Large Bulk"), recipeType: typeof(ClamChowderLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrispyBaconBulkRecipe (Chef/Cooking/CrispyBaconBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Crispy Bacon Item")]
    public partial class CrispyBaconSmallBulkRecipe : RecipeFamily
    {
        public CrispyBaconSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrispyBaconSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crispy Bacon Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawBaconItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrispyBaconItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<TallowItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrispyBaconSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crispy Bacon Small Bulk"), recipeType: typeof(CrispyBaconSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Crispy Bacon Item")]
    public partial class CrispyBaconLargeBulkRecipe : RecipeFamily
    {
        public CrispyBaconLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrispyBaconSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crispy Bacon Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawBaconItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrispyBaconItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<TallowItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrispyBaconLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crispy Bacon Large Bulk"), recipeType: typeof(CrispyBaconLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ExoticFruitSaladBulkRecipe (Chef/Cooking/ExoticFruitSaladBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class ExoticFruitSaladSmallBulkRecipe : RecipeFamily
    {
        public ExoticFruitSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ExoticFruitSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Exotic Fruit Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PricklyPearFruitItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PumpkinItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ExoticFruitSaladSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Exotic Fruit Salad Small Bulk"), recipeType: typeof(ExoticFruitSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class ExoticFruitSaladLargeBulkRecipe : RecipeFamily
    {
        public ExoticFruitSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ExoticFruitSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Exotic Fruit Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PricklyPearFruitItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PumpkinItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ExoticFruitSaladLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Exotic Fruit Salad Large Bulk"), recipeType: typeof(ExoticFruitSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ExoticSaladBulkRecipe (Chef/Cooking/ExoticSaladBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class ExoticSaladSmallBulkRecipe : RecipeFamily
    {
        public ExoticSaladSmallBulkRecipe()
        {
			var recipe = new Recipe();
            recipe.Init(
                name: "ExoticSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Exotic Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PricklyPearFruitItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CriminiMushroomsItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(RiceItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ExoticSaladSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Exotic Salad Small Bulk"), recipeType: typeof(ExoticSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class ExoticSaladLargeBulkRecipe : RecipeFamily
    {
        public ExoticSaladLargeBulkRecipe()
        {
			var recipe = new Recipe();
            recipe.Init(
                name: "ExoticSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Exotic Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PricklyPearFruitItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CriminiMushroomsItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(RiceItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ExoticSaladLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Exotic Salad Large Bulk"), recipeType: typeof(ExoticSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ExoticVegetableMedleyBulkRecipe (Chef/Cooking/ExoticVegetableMedleyBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class ExoticVegetableMedleySmallBulkRecipe : RecipeFamily
    {
        public ExoticVegetableMedleySmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ExoticVegetableMedleySmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Exotic Vegetable Medley Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 8.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeetItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableMedleyItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ExoticVegetableMedleySmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Exotic Vegetable Medley Small Bulk"), recipeType: typeof(ExoticVegetableMedleySmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class ExoticVegetableMedleyLargeBulkRecipe : RecipeFamily
    {
        public ExoticVegetableMedleyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ExoticVegetableMedleySmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Exotic Vegetable Medley Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 8.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeetItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableMedleyItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ExoticVegetableMedleyLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Exotic Vegetable Medley Large Bulk"), recipeType: typeof(ExoticVegetableMedleyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FishStockBulkRecipe (Chef/Cooking/FishStockBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 7)]	// 5
    public partial class FishStockSmallBulkRecipe : RecipeFamily
    {
        public FishStockSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishStockSmallSmallBulk",
                displayName: Localizer.DoStr("Fish Stock Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatStockItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishStockSmallBulkRecipe), start: 8.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Stock Small Bulk"), recipeType: typeof(FishStockSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]	// 5
    public partial class FishStockLargeBulkRecipe : RecipeFamily
    {
        public FishStockLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishStockSmallLargeBulk",
                displayName: Localizer.DoStr("Fish Stock Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatStockItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishStockLargeBulkRecipe), start: 8.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Stock Large Bulk"), recipeType: typeof(FishStockLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ForestSaladBulkRecipe (Chef/Cooking/ForestSaladBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class ForestSaladSmallBulkRecipe : RecipeFamily
    {
        public ForestSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ForestSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Forest Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(HuckleberriesItem), 8.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeansItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ForestSaladSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Forest Salad Small Bulk"), recipeType: typeof(ForestSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class ForestSaladLargeBulkRecipe : RecipeFamily
    {
        public ForestSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ForestSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Forest Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(HuckleberriesItem), 8.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeansItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ForestSaladLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Forest Salad Large Bulk"), recipeType: typeof(ForestSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GrasslandSaladBulkRecipe (Chef/Cooking/GrasslandSaladBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class GrasslandSaladSmallBulkRecipe : RecipeFamily
    {
        public GrasslandSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GrasslandSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Grassland Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 5.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeetItem), 5.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GrasslandSaladSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Grassland Salad Small Bulk"), recipeType: typeof(GrasslandSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class GrasslandSaladLargeBulkRecipe : RecipeFamily
    {
        public GrasslandSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GrasslandSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Grassland Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 5.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeetItem), 5.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GrasslandSaladLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Grassland Salad Large Bulk"), recipeType: typeof(GrasslandSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LoadedTaroFriesBulkRecipe (Chef/Cooking/LoadedTaroFriesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 7)]  // 5
    // [Ecopedia("Food", "Cooking", subPageName: "Loaded Taro Fries Item")]
    public partial class LoadedTaroFriesSmallBulkRecipe : RecipeFamily
    {
        public LoadedTaroFriesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LoadedTaroFriesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Loaded Taro Fries Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroFriesItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LoadedTaroFriesItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LoadedTaroFriesSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Loaded Taro Fries Small Bulk"), recipeType: typeof(LoadedTaroFriesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 5
    // [Ecopedia("Food", "Cooking", subPageName: "Loaded Taro Fries Item")]
    public partial class LoadedTaroFriesLargeBulkRecipe : RecipeFamily
    {
        public LoadedTaroFriesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LoadedTaroFriesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Loaded Taro Fries Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroFriesItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LoadedTaroFriesItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LoadedTaroFriesLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Loaded Taro Fries Large Bulk"), recipeType: typeof(LoadedTaroFriesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MeatStockBulkRecipe (Chef/Cooking/MeatStockBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 4)]	// 2
    // [Ecopedia("Food", "Ingredients", subPageName: "Meat Stock Item Small Bulk")]
    public partial class MeatStockSmallBulkRecipe : RecipeFamily
    {
        public MeatStockSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeatStockSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Meat Stock Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 32.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatStockItem>(4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeatStockSmallBulkRecipe), start: 10.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Meat Stock Small Bulk"), recipeType: typeof(MeatStockSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]	// 2
    // [Ecopedia("Food", "Ingredients", subPageName: "Meat Stock Item Small Bulk")]
    public partial class MeatStockLargeBulkRecipe : RecipeFamily
    {
        public MeatStockLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MeatStockSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Meat Stock Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 32.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MeatStockItem>(4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MeatStockLargeBulkRecipe), start: 10.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Meat Stock Large Bulk"), recipeType: typeof(MeatStockLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MixedFruitSaladBulkRecipe (Chef/Cooking/MixedFruitSaladBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class MixedFruitSaladSmallBulkRecipe : RecipeFamily
    {
        public MixedFruitSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MixedFruitSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Mixed Fruit Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeetItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MixedFruitSaladSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mixed Fruit Salad Small Bulk"), recipeType: typeof(MixedFruitSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class MixedFruitSaladLargeBulkRecipe : RecipeFamily
    {
        public MixedFruitSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MixedFruitSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mixed Fruit Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeetItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MixedFruitSaladLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mixed Fruit Salad Large Bulk"), recipeType: typeof(MixedFruitSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MixedSaladBulkRecipe (Chef/Cooking/MixedSaladBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class MixedSaladSmallBulkRecipe : RecipeFamily
    {
        public MixedSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MixedSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Mixed Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(FireweedShootsItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MixedSaladSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mixed Salad Small Bulk"), recipeType: typeof(MixedSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class MixedSaladLargeBulkRecipe : RecipeFamily
    {
        public MixedSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MixedSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mixed Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(FireweedShootsItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasicSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MixedSaladLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mixed Salad Large Bulk"), recipeType: typeof(MixedSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MixedVegetableMedleyBulkRecipe (Chef/Cooking/MixedVegetableMedleyBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class MixedVegetableMedleySmallBulkRecipe : RecipeFamily
    {
        public MixedVegetableMedleySmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MixedVegetableMedleySmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Mixed Vegetable Medley Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CamasBulbItem), 6.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableMedleyItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MixedVegetableMedleySmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mixed Vegetable Medley Small Bulk"), recipeType: typeof(MixedVegetableMedleySmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class MixedVegetableMedleyLargeBulkRecipe : RecipeFamily
    {
        public MixedVegetableMedleyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MixedVegetableMedleySmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mixed Vegetable Medley Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CamasBulbItem), 6.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableMedleyItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MixedVegetableMedleyLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mixed Vegetable Medley Large Bulk"), recipeType: typeof(MixedVegetableMedleyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MochiBulkRecipe (Chef/Cooking/MochiBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 6)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Mochi Item")]
    public partial class MochiSmallBulkRecipe : RecipeFamily
    {
        public MochiSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MochiSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Mochi Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceFlourItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CornmealItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MochiItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MochiSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mochi Small Bulk"), recipeType: typeof(MochiSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Mochi Item")]
    public partial class MochiLargeBulkRecipe : RecipeFamily
    {
        public MochiLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MochiSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mochi Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceFlourItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CornmealItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MochiItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MochiLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mochi Large Bulk"), recipeType: typeof(MochiLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MushroomMedleyBulkRecipe (Chef/Cooking/MushroomMedleyBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class MushroomMedleySmallBulkRecipe : RecipeFamily
    {
        public MushroomMedleySmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MushroomMedleySmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Mushroom Medley Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CriminiMushroomsItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CookeinaMushroomsItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BoleteMushroomsItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableMedleyItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MushroomMedleySmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mushroom Medley Small Bulk"), recipeType: typeof(MushroomMedleySmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class MushroomMedleyLargeBulkRecipe : RecipeFamily
    {
        public MushroomMedleyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MushroomMedleySmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mushroom Medley Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CriminiMushroomsItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(CookeinaMushroomsItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BoleteMushroomsItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableMedleyItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MushroomMedleyLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mushroom Medley Large Bulk"), recipeType: typeof(MushroomMedleyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PhadThaiBulkRecipe (Chef/Cooking/PhadThaiBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 7)]  // 6
    // [Ecopedia("Food", "Cooking", subPageName: "Phad Thai Item")]
    public partial class PhadThaiSmallBulkRecipe : RecipeFamily
    {
        public PhadThaiSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PhadThai Small SmallBulk",  //noloc
                displayName: Localizer.DoStr("Phad Thai Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceNoodlesItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeanSproutItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(AcornItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Oil", 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PhadThaiItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PhadThaiSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Phad Thai Small Bulk"), recipeType: typeof(PhadThaiSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 6
    // [Ecopedia("Food", "Cooking", subPageName: "Phad Thai Item")]
    public partial class PhadThaiLargeBulkRecipe : RecipeFamily
    {
        public PhadThaiLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PhadThai Small LargeBulk",  //noloc
                displayName: Localizer.DoStr("Phad Thai Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceNoodlesItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeanSproutItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SugarItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(AcornItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Oil", 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PhadThaiItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PhadThaiLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Phad Thai Large Bulk"), recipeType: typeof(PhadThaiLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PupusasBulkRecipe (Chef/Cooking/PupusasBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 6)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Pupusas Item")]
    public partial class PupusasSmallBulkRecipe : RecipeFamily
    {
        public PupusasSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PupusasSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pupusas Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeansItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PupusasItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PupusasSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pupusas Small Bulk"), recipeType: typeof(PupusasSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Pupusas Item")]
    public partial class PupusasLargeBulkRecipe : RecipeFamily
    {
        public PupusasLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PupusasSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pupusas Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornmealItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(TomatoItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BeansItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(SunCheeseItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PupusasItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PupusasLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pupusas Large Bulk"), recipeType: typeof(PupusasLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RainforestFruitSaladBulkRecipe (Chef/Cooking/RainForestFruitSaladBulk.cs).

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


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class RainforestFruitSaladSmallBulkRecipe : RecipeFamily
    {
        public RainforestFruitSaladSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RainforestFruitSaladSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rainforest Fruit Salad Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PineappleItem), 8.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitSaladItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RainforestFruitSaladSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rainforest Fruit Salad Small Bulk"), recipeType: typeof(RainforestFruitSaladSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class RainforestFruitSaladLargeBulkRecipe : RecipeFamily
    {
        public RainforestFruitSaladLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RainforestFruitSaladSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rainforest Fruit Salad Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 10.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PineappleItem), 8.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FruitSaladItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RainforestFruitSaladLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rainforest Fruit Salad Large Bulk"), recipeType: typeof(RainforestFruitSaladLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RiceNoodlesBulkRecipe (Chef/Cooking/RiceNoodlesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 3)]  // 1
    public partial class RiceNoodlesSmallBulkRecipe : RecipeFamily
    {
        public RiceNoodlesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RiceNoodlesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rice Noodles Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceFlourItem), 3.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RiceNoodlesItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RiceNoodlesSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rice Noodles Small Bulk"), recipeType: typeof(RiceNoodlesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 1
    public partial class RiceNoodlesLargeBulkRecipe : RecipeFamily
    {
        public RiceNoodlesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RiceNoodlesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rice Noodles Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceFlourItem), 3.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RiceNoodlesItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RiceNoodlesLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rice Noodles Large Bulk"), recipeType: typeof(RiceNoodlesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SharkFilletSoupBulkRecipe (Chef/Cooking/SharkFilletSoupBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 4)]  // 2
    public partial class SharkFilletSoupSmallBulkRecipe : RecipeFamily
    {
        public SharkFilletSoupSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SharkFilletSoupSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Shark Fillet Soup Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(MeatStockItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BlueSharkItem), 1.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SharkFilletSoupItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SharkFilletSoupSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Shark Fillet Soup Small Bulk"), recipeType: typeof(SharkFilletSoupSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 2
    public partial class SharkFilletSoupLargeBulkRecipe : RecipeFamily
    {
        public SharkFilletSoupLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SharkFilletSoupSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Shark Fillet Soup Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(MeatStockItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(BlueSharkItem), 1.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SharkFilletSoupItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SharkFilletSoupLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Shark Fillet Soup Large Bulk"), recipeType: typeof(SharkFilletSoupLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SimmeredMeatBulkRecipe (Chef/Cooking/SimmeredMeatBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 4)]  // 2
    public partial class SimmeredMeatSmallBulkRecipe : RecipeFamily
    {
        public SimmeredMeatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SimmeredMeatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Simmered Meat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(MeatStockItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SimmeredMeatItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SimmeredMeatSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Simmered Meat Small Bulk"), recipeType: typeof(SimmeredMeatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 2
    public partial class SimmeredMeatLargeBulkRecipe : RecipeFamily
    {
        public SimmeredMeatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SimmeredMeatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Simmered Meat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PreparedMeatItem), 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(MeatStockItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SimmeredMeatItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SimmeredMeatLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Simmered Meat Large Bulk"), recipeType: typeof(SimmeredMeatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmoothGutNoodleRollBulkRecipe (Chef/Cooking/SmoothGutNoodleRollBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 6)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Smooth Gut Noodle Roll Item")]
    public partial class SmoothGutNoodleRollSmallBulkRecipe : RecipeFamily
    {
        public SmoothGutNoodleRollSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmoothGutNoodleRollSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Smooth Gut Noodle Roll Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceNoodlesItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmoothGutNoodleRollItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmoothGutNoodleRollSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smooth Gut Noodle Roll Small Bulk"), recipeType: typeof(SmoothGutNoodleRollSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 4
    // [Ecopedia("Food", "Cooking", subPageName: "Smooth Gut Noodle Roll Item")]
    public partial class SmoothGutNoodleRollLargeBulkRecipe : RecipeFamily
    {
        public SmoothGutNoodleRollLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmoothGutNoodleRollSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Smooth Gut Noodle Roll Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceNoodlesItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(PreparedMeatItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmoothGutNoodleRollItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmoothGutNoodleRollLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Smooth Gut Noodle Roll Large Bulk"), recipeType: typeof(SmoothGutNoodleRollLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TaroFriesBulkRecipe (Chef/Cooking/TaroFriesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Taro Fries Item")]
    public partial class TaroFriesSmallBulkRecipe : RecipeFamily
    {
        public TaroFriesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TaroFriesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Taro Fries Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TaroFriesItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TaroFriesSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Taro Fries Small Bulk"), recipeType: typeof(TaroFriesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Taro Fries Item")]
    public partial class TaroFriesLargeBulkRecipe : RecipeFamily
    {
        public TaroFriesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TaroFriesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Taro Fries Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement("Oil", 2.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TaroFriesItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TaroFriesLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Taro Fries Large Bulk"), recipeType: typeof(TaroFriesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for VegetableSoupBulkRecipe (Chef/Cooking/VegetableSoupBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 5)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Vegetable Soup Item")]
    public partial class VegetableSoupSmallBulkRecipe : RecipeFamily
    {
        public VegetableSoupSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "VegetableSoupSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Vegetable Soup Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(VegetableStockItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(VegetableMedleyItem), 1.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableSoupItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(VegetableSoupSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Vegetable Soup Small Bulk"), recipeType: typeof(VegetableSoupSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]  // 3
    // [Ecopedia("Food", "Cooking", subPageName: "Vegetable Soup Item")]
    public partial class VegetableSoupLargeBulkRecipe : RecipeFamily
    {
        public VegetableSoupLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "VegetableSoupSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Vegetable Soup Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(VegetableStockItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                    new IngredientElement(typeof(VegetableMedleyItem), 1.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableSoupItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(VegetableSoupLargeBulkRecipe), start: 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Vegetable Soup Large Bulk"), recipeType: typeof(VegetableSoupLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for VegetableStockBulkRecipe (Chef/Cooking/VegetableStockBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(CookingSkill), 5)]	// 3
    [Ecopedia("Food", "Ingredients", subPageName: "Vegetable Stock Item Small Bulk")]
    public partial class VegetableStockSmallBulkRecipe : RecipeFamily
    {
        public VegetableStockSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "VegetableStockSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Vegetable Stock Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(VegetableMedleyItem), 4.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableStockItem>(4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(VegetableStockSmallBulkRecipe), start: 10.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Vegetable Stock Small Bulk"), recipeType: typeof(VegetableStockSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CookingSkill), 7)]	// 3
    [Ecopedia("Food", "Ingredients", subPageName: "Vegetable Stock Item Small Bulk")]
    public partial class VegetableStockLargeBulkRecipe : RecipeFamily
    {
        public VegetableStockLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "VegetableStockSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Vegetable Stock Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(VegetableMedleyItem), 4.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<VegetableStockItem>(4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 4.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier, typeof(CookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(VegetableStockLargeBulkRecipe), start: 10.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(CookingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Vegetable Stock Large Bulk"), recipeType: typeof(VegetableStockLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CastIronStoveObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CornEthanolBulkRecipe (Chef/Cuttingedge Cooking/CornEthanolBulk.cs).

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


    [RequiresSkill(typeof(CuttingEdgeCookingSkill), 2)]  // 0
    public partial class CornEthanolSmallBulkRecipe : RecipeFamily
    {
        public CornEthanolSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornEthanolSmallBulk",  //noloc
                displayName: Localizer.DoStr("Corn Ethanol Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EthanolItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier, typeof(CuttingEdgeCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornEthanolSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingFocusedSpeedTalent), typeof(CuttingEdgeCookingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corn Ethanol Small Bulk"), recipeType: typeof(CornEthanolSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LaboratoryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CuttingEdgeCookingSkill), 5)]  // 0
    public partial class CornEthanolMediumBulkRecipe : RecipeFamily
    {
        public CornEthanolMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornEthanolMediumBulk",  //noloc
                displayName: Localizer.DoStr("Corn Ethanol Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 10.0f*BulkRecipeSizes.MediumMultiplier, typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EthanolItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.MediumMultiplier, typeof(CuttingEdgeCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornEthanolMediumBulkRecipe), start: 1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingFocusedSpeedTalent), typeof(CuttingEdgeCookingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corn Ethanol Medium Bulk"), recipeType: typeof(CornEthanolMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LaboratoryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WheatEthanolBulkRecipe (Chef/Cuttingedge Cooking/WheatEthanolBulk.cs).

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


    [RequiresSkill(typeof(CuttingEdgeCookingSkill), 2)]  // 0
    public partial class WheatEthanolSmallBulkRecipe : RecipeFamily
    {
        public WheatEthanolSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WheatEthanolSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wheat Ethanol Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 10.0f*BulkRecipeSizes.SmallMultiplier, typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EthanolItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier, typeof(CuttingEdgeCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WheatEthanolSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingFocusedSpeedTalent), typeof(CuttingEdgeCookingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wheat Ethanol Small Bulk"), recipeType: typeof(WheatEthanolSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LaboratoryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(CuttingEdgeCookingSkill), 5)]  // 0
    public partial class WheatEthanolMediumBulkRecipe : RecipeFamily
    {
        public WheatEthanolMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WheatEthanolMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wheat Ethanol Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 10.0f*BulkRecipeSizes.MediumMultiplier, typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EthanolItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.MediumMultiplier, typeof(CuttingEdgeCookingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WheatEthanolMediumBulkRecipe), start: 1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(CuttingEdgeCookingSkill), typeof(CuttingEdgeCookingFocusedSpeedTalent), typeof(CuttingEdgeCookingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wheat Ethanol Medium Bulk"), recipeType: typeof(WheatEthanolMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LaboratoryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
