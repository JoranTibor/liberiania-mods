// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Hunter recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GreaseBulkRecipe (Hunter/Butchery/GreaseBulk.cs).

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


    [RequiresSkill(typeof(ButcherySkill), 5)]  //1
    public partial class GreaseMediumBulkRecipe : RecipeFamily
    {
        public GreaseMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GreaseTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Grease Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TallowItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LubricantItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GreaseMediumBulkRecipe), start: 1.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Grease Medium Bulk"), recipeType: typeof(GreaseMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ButcherySkill), 7)]  //1
    public partial class GreaseLargeBulkRecipe : RecipeFamily
    {
        public GreaseLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GreaseTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Grease Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TallowItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LubricantItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GreaseLargeBulkRecipe), start: 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Grease Large Bulk"), recipeType: typeof(GreaseLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PreparedMeatBulkRecipe (Hunter/Butchery/PreparedMeatBulk.cs).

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


    [RequiresSkill(typeof(ButcherySkill), 6)]	// 4
    public partial class PreparedMeatSmallBulkRecipe : RecipeFamily
    {
        public PreparedMeatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PreparedMeatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Prepared Meat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PreparedMeatItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<ScrapMeatItem>(4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PreparedMeatSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Prepared Meat Small Bulk"), recipeType: typeof(PreparedMeatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ButcherySkill), 7)]	// 4
    public partial class PreparedMeatLargeBulkRecipe : RecipeFamily
    {
        public PreparedMeatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PreparedMeatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Prepared Meat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PreparedMeatItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<ScrapMeatItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PreparedMeatLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Prepared Meat Large Bulk"), recipeType: typeof(PreparedMeatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PrimeCutBulkRecipe (Hunter/Butchery/PrimeCutBulk.cs).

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


    [RequiresSkill(typeof(ButcherySkill), 7)]	// 6
    //[Ecopedia("Food", "Raw Meat", subPageName: "Prime Cut Small Bulk Item")]
    public partial class PrimeCutSmallBulkRecipe : RecipeFamily
    {
        public PrimeCutSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PrimeCutSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Prime Cut Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 10f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PrimeCutItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PrimeCutSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Prime Cut Small Bulk"), recipeType: typeof(PrimeCutSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ButcherySkill), 7)]	// 6
    //[Ecopedia("Food", "Raw Meat", subPageName: "Prime Cut Small Bulk Item")]
    public partial class PrimeCutLargeBulkRecipe : RecipeFamily
    {
        public PrimeCutLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PrimeCutSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Prime Cut Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 10f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PrimeCutItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PrimeCutLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Prime Cut Large Bulk"), recipeType: typeof(PrimeCutLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RawBaconBulkRecipe (Hunter/Butchery/RawBaconBulk.cs).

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


    [RequiresSkill(typeof(ButcherySkill), 5)]	// 3
    // [Ecopedia("Food", "Raw Meat", subPageName: "Raw Bacon Small Bulk Item")]
    public partial class RawBaconSmallBulkRecipe : RecipeFamily
    {
        public RawBaconSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RawBaconSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Raw Bacon Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RawBaconItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<ScrapMeatItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RawBaconSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Raw Bacon Small Bulk"), recipeType: typeof(RawBaconSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ButcherySkill), 7)]	// 3
    // [Ecopedia("Food", "Raw Meat", subPageName: "Raw Bacon Small Bulk Item")]
    public partial class RawBaconLargeBulkRecipe : RecipeFamily
    {
        public RawBaconLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RawBaconSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Raw Bacon Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 3f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RawBaconItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<ScrapMeatItem>(3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RawBaconLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Raw Bacon Large Bulk"), recipeType: typeof(RawBaconLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RawRoastBulkRecipe (Hunter/Butchery/RawRoastBulk.cs).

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


    [RequiresSkill(typeof(ButcherySkill), 5)]	// 3
    // [Ecopedia("Food", "Raw Meat", subPageName: "Raw Roast Small Bulk Item")]
    public partial class RawRoastSmallBulkRecipe : RecipeFamily
    {
        public RawRoastSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RawRoastSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Raw Roast Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RawRoastItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<ScrapMeatItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RawRoastSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Raw Roast Small Bulk"), recipeType: typeof(RawRoastSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ButcherySkill), 7)]	// 3
    // [Ecopedia("Food", "Raw Meat", subPageName: "Raw Roast Small Bulk Item")]
    public partial class RawRoastLargeBulkRecipe : RecipeFamily
    {
        public RawRoastLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RawRoastSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Raw Roast Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RawRoastItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<ScrapMeatItem>(2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RawRoastLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Raw Roast Large Bulk"), recipeType: typeof(RawRoastLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RawSausageBulkRecipe (Hunter/Butchery/RawSausageBulk.cs).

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


    [RequiresSkill(typeof(ButcherySkill), 4)]	// 2
    // [Ecopedia("Food", "Raw Meat", subPageName: "Raw Sausage Small Bulk Item")]
    public partial class RawSausageSmallBulkRecipe : RecipeFamily
    {
        public RawSausageSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RawSausageSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Raw Sausage Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RawSausageItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RawSausageSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Raw Sausage Small Bulk"), recipeType: typeof(RawSausageSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ButcherySkill), 7)]	// 2
    // [Ecopedia("Food", "Raw Meat", subPageName: "Raw Sausage Small Bulk Item")]
    public partial class RawSausageLargeBulkRecipe : RecipeFamily
    {
        public RawSausageLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RawSausageSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Raw Sausage Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 3f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RawSausageItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RawSausageLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Raw Sausage Large Bulk"), recipeType: typeof(RawSausageLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ScrapMeatBulkRecipe (Hunter/Butchery/ScrapMeatBulk.cs).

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


    [RequiresSkill(typeof(ButcherySkill), 3)]	// 1
    // [Ecopedia("Food", "Raw Meat", subPageName: "Scrap Meat Small Bulk Item")]
    public partial class ScrapMeatSmallBulkRecipe : RecipeFamily
    {
        public ScrapMeatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ScrapMeatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Scrap Meat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrapMeatItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.SmallMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ScrapMeatSmallBulkRecipe), start: 0.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Scrap Meat Small Bulk"), recipeType: typeof(ScrapMeatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(ButcherySkill), 7)]	// 1
    // [Ecopedia("Food", "Raw Meat", subPageName: "Scrap Meat Small Bulk Item")]
    public partial class ScrapMeatLargeBulkRecipe : RecipeFamily
    {
        public ScrapMeatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ScrapMeatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Scrap Meat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrapMeatItem>(3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.LargeMultiplier, typeof(ButcherySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ScrapMeatLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(ButcherySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Scrap Meat Large Bulk"), recipeType: typeof(ScrapMeatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ButcheryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ArrowBulkRecipe (Hunter/Hunting/ArrowBulk.cs).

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
	

    // [Ecopedia("Items", "Tools", subPageName: "Arrow Item Tiny Bulk")]


    [RequiresSkill(typeof(SelfImprovementSkill), 5)]	// Added so you can't just make them
    public partial class ArrowMediumBulkRecipe : RecipeFamily
    {
        public ArrowMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ArrowTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Arrow Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.MediumMultiplier, typeof(Skill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ArrowItem>(4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.MediumMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ArrowMediumBulkRecipe), start: 0.1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(Skill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Arrow Medium Bulk"), recipeType: typeof(ArrowMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ToolBenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SelfImprovementSkill), 7)]	// Added so you can't just make them
    public partial class ArrowLargeBulkRecipe : RecipeFamily
    {
        public ArrowLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ArrowTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Arrow Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 2f*BulkRecipeSizes.LargeMultiplier, typeof(Skill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ArrowItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.LargeMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ArrowLargeBulkRecipe), start: 0.1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(Skill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Arrow Large Bulk"), recipeType: typeof(ArrowLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ToolBenchObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ArrowBundleBulkRecipe (Hunter/Hunting/ArrowBundleBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 3)]	// 1
    public partial class ArrowBundleSmallBulkRecipe : RecipeFamily
    {
        public ArrowBundleSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ArrowBundleSmallBulk",  //noloc
                displayName: Localizer.DoStr("Arrow Bundle Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 10f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ArrowItem>(20f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ArrowBundleSmallBulkRecipe), start: 0.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));	//0.5 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Arrow Bundle Small Bulk"), recipeType: typeof(ArrowBundleSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FletchingTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]	// 1
    public partial class ArrowBundleLargeBulkRecipe : RecipeFamily
    {
        public ArrowBundleLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ArrowBundleLargeBulk",  //noloc
                displayName: Localizer.DoStr("Arrow Bundle Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 10f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ArrowItem>(20f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ArrowBundleLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));	//0.5 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Arrow Bundle Large Bulk"), recipeType: typeof(ArrowBundleLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FletchingTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrabPotBulkRecipe (Hunter/Hunting/CrabPotBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 6)]  // 3
    public partial class CrabPotMediumBulkRecipe : RecipeFamily
    {
        public CrabPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrabPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crab Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 30f*BulkRecipeSizes.MediumMultiplier, typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrabPotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrabPotMediumBulkRecipe), start: 4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crab Pot Medium Bulk"), recipeType: typeof(CrabPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 3
    public partial class CrabPotLargeBulkRecipe : RecipeFamily
    {
        public CrabPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrabPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crab Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("HewnLog", 30f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrabPotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrabPotLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crab Pot Large Bulk"), recipeType: typeof(CrabPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DryFishBulkRecipe (Hunter/Hunting/DryFishBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 4)]  // 2
    public partial class DryFishSmallBulkRecipe : RecipeFamily
    {
        public DryFishSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DryFishSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Dry Fish Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DriedFishItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DryFishSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dry Fish Small Bulk"), recipeType: typeof(DryFishSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 2
    public partial class DryFishLargeBulkRecipe : RecipeFamily
    {
        public DryFishLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DryFishSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Dry Fish Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DriedFishItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DryFishLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dry Fish Large Bulk"), recipeType: typeof(DryFishLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DryMeatBulkRecipe (Hunter/Hunting/DryMeatBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 4)]  // 2
    public partial class DryMeatSmallBulkRecipe : RecipeFamily
    {
        public DryMeatSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DryMeatSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Dry Meat Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DriedMeatItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DryMeatSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dry Meat Small Bulk"), recipeType: typeof(DryMeatSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 2
    public partial class DryMeatLargeBulkRecipe : RecipeFamily
    {
        public DryMeatLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DryMeatSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Dry Meat Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DriedMeatItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DryMeatLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dry Meat Large Bulk"), recipeType: typeof(DryMeatLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FishTrapBulkRecipe (Hunter/Hunting/FishTrapBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 5)]  // 1
    public partial class FishTrapMediumBulkRecipe : RecipeFamily
    {
        public FishTrapMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishTrapTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fish Trap Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 15f*BulkRecipeSizes.MediumMultiplier, typeof(HuntingSkill)),
                    new IngredientElement("HewnLog", 20f*BulkRecipeSizes.MediumMultiplier, typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FishTrapItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishTrapMediumBulkRecipe), start: 4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Trap Medium Bulk"), recipeType: typeof(FishTrapMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 1
    public partial class FishTrapLargeBulkRecipe : RecipeFamily
    {
        public FishTrapLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishTrapTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fish Trap Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 15f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill)),
                    new IngredientElement("HewnLog", 20f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FishTrapItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishTrapLargeBulkRecipe), start: 4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Trap Large Bulk"), recipeType: typeof(FishTrapLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlaxTrawlerNetBulkRecipe (Hunter/Hunting/FlaxTrawlerNetBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 4)]  // 2
    public partial class FlaxTrawlerNetSmallBulkRecipe : RecipeFamily
    {
        public FlaxTrawlerNetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxTrawlerNetSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flax Trawler Net Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 40f*BulkRecipeSizes.SmallMultiplier, typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxTrawlerNetItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxTrawlerNetSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Trawler Net Small Bulk"), recipeType: typeof(FlaxTrawlerNetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 2
    public partial class FlaxTrawlerNetLargeBulkRecipe : RecipeFamily
    {
        public FlaxTrawlerNetLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxTrawlerNetSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Flax Trawler Net Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LinenYarnItem), 40f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxTrawlerNetItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxTrawlerNetLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Trawler Net Large Bulk"), recipeType: typeof(FlaxTrawlerNetLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NylonTrawlerNetBulkRecipe (Hunter/Hunting/NylonTrawlerNetBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 5)]  // 3
    public partial class NylonTrawlerNetSmallBulkRecipe : RecipeFamily
    {
        public NylonTrawlerNetSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonTrawlerNetSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Trawler Net Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonThreadItem), 40f*BulkRecipeSizes.SmallMultiplier, typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonTrawlerNetItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(200f*BulkRecipeSizes.SmallMultiplier, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonTrawlerNetSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Trawler Net Small Bulk"), recipeType: typeof(NylonTrawlerNetSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 3
    public partial class NylonTrawlerNetLargeBulkRecipe : RecipeFamily
    {
        public NylonTrawlerNetLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonTrawlerNetSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Trawler Net Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(NylonThreadItem), 40f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonTrawlerNetItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(200f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonTrawlerNetLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Trawler Net Large Bulk"), recipeType: typeof(NylonTrawlerNetLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ShredKelpBulkRecipe (Hunter/Hunting/ShredKelpBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 2)]	// 0
    public partial class ShredKelpSmallBulkRecipe : RecipeFamily
    {
        public ShredKelpSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ShredKelpSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Shred Kelp Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(KelpItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(HuntingSkill)),	// 8 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlantFibersItem>(7f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),	// 7 x 10 x 2
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(HuntingSkill));	// 25 x 10
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ShredKelpSmallBulkRecipe), start: 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));	// 1 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Shred Kelp Small Bulk"), recipeType: typeof(ShredKelpSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]	// 0
    public partial class ShredKelpLargeBulkRecipe : RecipeFamily
    {
        public ShredKelpLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ShredKelpSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Shred Kelp Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(KelpItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill)),	// 8 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlantFibersItem>(7f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),	// 7 x 10 x 2
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier, typeof(HuntingSkill));	// 25 x 10
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ShredKelpLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));	// 1 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Shred Kelp Large Bulk"), recipeType: typeof(ShredKelpLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FisheryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SweetJerkyBulkRecipe (Hunter/Hunting/SweetJerkyBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 6)]  // 4
    public partial class SweetJerkySmallBulkRecipe : RecipeFamily
    {
        public SweetJerkySmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SweetJerkySmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sweet JerkySmall Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)),
                    new IngredientElement(typeof(SugarItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)),
                    new IngredientElement("Oil", 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)), //noloc
                    new IngredientElement("Fruit", 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SweetDeerJerkyItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SweetJerkySmallBulkRecipe), start: 3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sweet JerkySmall Small Bulk"), recipeType: typeof(SweetJerkySmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 4
    public partial class SweetJerkyLargeBulkRecipe : RecipeFamily
    {
        public SweetJerkyLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SweetJerkySmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sweet JerkySmall Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawMeatItem), 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)),
                    new IngredientElement(typeof(SugarItem), 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)),
                    new IngredientElement("Oil", 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)), //noloc
                    new IngredientElement("Fruit", 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SweetDeerJerkyItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SweetJerkyLargeBulkRecipe), start: 3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sweet JerkySmall Large Bulk"), recipeType: typeof(SweetJerkyLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TrimmingSmallAnimalBulkRecipe (Hunter/Hunting/TrimmingSmallAnimalBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 3)]  // 1
    public partial class TrimmingSmallAnimalSmallBulkRecipe : RecipeFamily
    {
        public TrimmingSmallAnimalSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TrimmingSmallAnimalSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Trimming Small Animal Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("SmallCarcass", 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrapMeatItem>(4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TrimmingSmallAnimalSmallBulkRecipe), start: 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Trimming Small Animal Small Bulk"), recipeType: typeof(TrimmingSmallAnimalSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 1
    public partial class TrimmingSmallAnimalLargeBulkRecipe : RecipeFamily
    {
        public TrimmingSmallAnimalLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TrimmingSmallAnimalSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Trimming Small Animal Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("SmallCarcass", 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrapMeatItem>(4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TrimmingSmallAnimalLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Trimming Small Animal Large Bulk"), recipeType: typeof(TrimmingSmallAnimalLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TrimmingTinyAnimalBulkRecipe (Hunter/Hunting/TrimmingTinyAnimalBulk.cs).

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


    [RequiresSkill(typeof(HuntingSkill), 3)]  // 1
    public partial class TrimmingTinyAnimalSmallBulkRecipe : RecipeFamily
    {
        public TrimmingTinyAnimalSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TrimmingTinyAnimalSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Trimming Tiny Animal Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("TinyCarcass", 1f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrapMeatItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TrimmingTinyAnimalSmallBulkRecipe), start: 0.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Trimming Tiny Animal Small Bulk"), recipeType: typeof(TrimmingTinyAnimalSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(HuntingSkill), 7)]  // 1
    public partial class TrimmingTinyAnimalLargeBulkRecipe : RecipeFamily
    {
        public TrimmingTinyAnimalLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TrimmingTinyAnimalSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Trimming Tiny Animal Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("TinyCarcass", 1f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScrapMeatItem>(2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier,typeof(HuntingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TrimmingTinyAnimalLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(HuntingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Trimming Tiny Animal Large Bulk"), recipeType: typeof(TrimmingTinyAnimalLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FishRackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
