// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Farmer recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AgaveSeedBulkRecipe (Farmer/Farming/AgaveSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class AgaveSeedSmallBulkRecipe : RecipeFamily
    {
        public AgaveSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AgaveSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Agave Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AgaveLeavesItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AgaveSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AgaveSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Agave Seed Small Bulk"), recipeType: typeof(AgaveSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class AgaveSeedLargeBulkRecipe : RecipeFamily
    {
        public AgaveSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AgaveSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Agave Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AgaveLeavesItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AgaveSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AgaveSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Agave Seed Large Bulk"), recipeType: typeof(AgaveSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AmanitaMushroomSporesBulkRecipe (Farmer/Farming/AmanitaMushroomSporesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class AmanitaMushroomSporesSmallBulkRecipe : RecipeFamily
    {
        public AmanitaMushroomSporesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AmanitaMushroomSporesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Amanita Mushroom Spores Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AmanitaMushroomsItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AmanitaMushroomSporesItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AmanitaMushroomSporesSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Amanita Mushroom Spores Small Bulk"), recipeType: typeof(AmanitaMushroomSporesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class AmanitaMushroomSporesLargeBulkRecipe : RecipeFamily
    {
        public AmanitaMushroomSporesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AmanitaMushroomSporesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Amanita Mushroom Spores Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AmanitaMushroomsItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AmanitaMushroomSporesItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AmanitaMushroomSporesLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Amanita Mushroom Spores Large Bulk"), recipeType: typeof(AmanitaMushroomSporesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BeanSproutBulkRecipe (Farmer/Farming/BeanSproutBulk.cs).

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


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class BeanSproutSmallBulkRecipe : RecipeFamily
    {
        public BeanSproutSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeanSproutSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bean Sprout Small Bulk"),
                ingredients: new List<IngredientElement>
					{
						new IngredientElement(typeof(BeansItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeanSproutItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeanSproutSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bean Sprout Small Bulk"), recipeType: typeof(BeanSproutSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class BeanSproutLargeBulkRecipe : RecipeFamily
    {
        public BeanSproutLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeanSproutSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bean Sprout Large Bulk"),
                ingredients: new List<IngredientElement>
					{
						new IngredientElement(typeof(BeansItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeanSproutItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeanSproutLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bean Sprout Large Bulk"), recipeType: typeof(BeanSproutLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BeetSeedBulkRecipe (Farmer/Farming/BeetSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class BeetSeedSmallBulkRecipe : RecipeFamily
    {
        public BeetSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeetSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Beet Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeetSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeetSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Beet Seed Small Bulk"), recipeType: typeof(BeetSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class BeetSeedLargeBulkRecipe : RecipeFamily
    {
        public BeetSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeetSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Beet Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeetSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeetSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Beet Seed Large Bulk"), recipeType: typeof(BeetSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BoleteMushroomSporesBulkRecipe (Farmer/Farming/BoleteMushroomSporesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class BoleteMushroomSporesSmallBulkRecipe : RecipeFamily
    {
        public BoleteMushroomSporesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoleteMushroomSporesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bolete Mushroom Spores Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoleteMushroomsItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoleteMushroomSporesItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoleteMushroomSporesSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bolete Mushroom Spores Small Bulk"), recipeType: typeof(BoleteMushroomSporesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class BoleteMushroomSporesLargeBulkRecipe : RecipeFamily
    {
        public BoleteMushroomSporesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BoleteMushroomSporesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bolete Mushroom Spores Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BoleteMushroomsItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BoleteMushroomSporesItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BoleteMushroomSporesLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bolete Mushroom Spores Large Bulk"), recipeType: typeof(BoleteMushroomSporesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CookeinaMushroomSporesBulkRecipe (Farmer/Farming/CookeinaMushroomSporesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class CookeinaMushroomSporesSmallBulkRecipe : RecipeFamily
    {
        public CookeinaMushroomSporesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CookeinaMushroomSporesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cookeina Mushroom Spores Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CookeinaMushroomsItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CookeinaMushroomSporesItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CookeinaMushroomSporesSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cookeina Mushroom Spores Small Bulk"), recipeType: typeof(CookeinaMushroomSporesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class CookeinaMushroomSporesLargeBulkRecipe : RecipeFamily
    {
        public CookeinaMushroomSporesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CookeinaMushroomSporesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cookeina Mushroom Spores Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CookeinaMushroomsItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CookeinaMushroomSporesItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CookeinaMushroomSporesLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cookeina Mushroom Spores Large Bulk"), recipeType: typeof(CookeinaMushroomSporesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CornSeedBulkRecipe (Farmer/Farming/CornSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class CornSeedSmallBulkRecipe : RecipeFamily
    {
        public CornSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Corn Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornSeedSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corn Seed Small Bulk"), recipeType: typeof(CornSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class CornSeedLargeBulkRecipe : RecipeFamily
    {
        public CornSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Corn Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornSeedLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Corn Seed Large Bulk"), recipeType: typeof(CornSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CottonSeedBulkRecipe (Farmer/Farming/CottonSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class CottonSeedSmallBulkRecipe : RecipeFamily
    {
        public CottonSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonBollItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Seed Small Bulk"), recipeType: typeof(CottonSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class CottonSeedLargeBulkRecipe : RecipeFamily
    {
        public CottonSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonBollItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Seed Large Bulk"), recipeType: typeof(CottonSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CreosoteBushSeedBulkRecipe (Farmer/Farming/CreosoteBushSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class CreosoteBushSeedSmallBulkRecipe : RecipeFamily
    {
        public CreosoteBushSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CreosoteBushSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Creosote Bush Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CreosoteFlowerItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CreosoteBushSeedItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CreosoteBushSeedSmallBulkRecipe), start: 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Creosote Bush Seed Small Bulk"), recipeType: typeof(CreosoteBushSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class CreosoteBushSeedLargeBulkRecipe : RecipeFamily
    {
        public CreosoteBushSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CreosoteBushSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Creosote Bush Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CreosoteFlowerItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CreosoteBushSeedItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CreosoteBushSeedLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Creosote Bush Seed Large Bulk"), recipeType: typeof(CreosoteBushSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CriminiMushroomSporesBulkRecipe (Farmer/Farming/CriminiMushroomSporesBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class CriminiMushroomSporesSmallBulkRecipe : RecipeFamily
    {
        public CriminiMushroomSporesSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CriminiMushroomSporesSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crimini Mushroom Spores Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CriminiMushroomsItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CriminiMushroomSporesItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CriminiMushroomSporesSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crimini Mushroom Spores Small Bulk"), recipeType: typeof(CriminiMushroomSporesSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class CriminiMushroomSporesLargeBulkRecipe : RecipeFamily
    {
        public CriminiMushroomSporesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CriminiMushroomSporesSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crimini Mushroom Spores Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CriminiMushroomsItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CriminiMushroomSporesItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CriminiMushroomSporesLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crimini Mushroom Spores Large Bulk"), recipeType: typeof(CriminiMushroomSporesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DaisySeedBulkRecipe (Farmer/Farming/DaisySeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class DaisySeedSmallBulkRecipe : RecipeFamily
    {
        public DaisySeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DaisySeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Daisy Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DaisyItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DaisySeedItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DaisySeedSmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Daisy Seed Small Bulk"), recipeType: typeof(DaisySeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class DaisySeedLargeBulkRecipe : RecipeFamily
    {
        public DaisySeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DaisySeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Daisy Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DaisyItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DaisySeedItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DaisySeedLargeBulkRecipe), start: 0.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Daisy Seed Large Bulk"), recipeType: typeof(DaisySeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FernSporeBulkRecipe (Farmer/Farming/FernSporeBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class FernSporeSmallBulkRecipe : RecipeFamily
    {
        public FernSporeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FernSporeSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fern Spore Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FernSporeItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FernSporeSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fern Spore Small Bulk"), recipeType: typeof(FernSporeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class FernSporeLargeBulkRecipe : RecipeFamily
    {
        public FernSporeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FernSporeSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fern Spore Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiddleheadsItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FernSporeItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FernSporeLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fern Spore Large Bulk"), recipeType: typeof(FernSporeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FireweedSeedBulkRecipe (Farmer/Farming/FireweedSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class FireweedSeedSmallBulkRecipe : RecipeFamily
    {
        public FireweedSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FireweedSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fireweed Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FireweedShootsItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FireweedSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FireweedSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fireweed Seed Small Bulk"), recipeType: typeof(FireweedSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class FireweedSeedLargeBulkRecipe : RecipeFamily
    {
        public FireweedSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FireweedSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fireweed Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FireweedShootsItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FireweedSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FireweedSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fireweed Seed Large Bulk"), recipeType: typeof(FireweedSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlaxSeedBulkRecipe (Farmer/Farming/FlaxSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class FlaxSeedSmallBulkRecipe : RecipeFamily
    {
        public FlaxSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flax Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxStemItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Seed Small Bulk"), recipeType: typeof(FlaxSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class FlaxSeedLargeBulkRecipe : RecipeFamily
    {
        public FlaxSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Flax Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxStemItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Seed Large Bulk"), recipeType: typeof(FlaxSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlaxSeedLv2BulkRecipe (Farmer/Farming/FlaxSeedLv2Bulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class FlaxSeedLv2SmallBulkRecipe : RecipeFamily
    {
        public FlaxSeedLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxSeedSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flax Seed Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxStemItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxSeedLv2SmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Seed Lv2 Small Bulk"), recipeType: typeof(FlaxSeedLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 5)]  // 1
    public partial class FlaxSeedLv2MediumBulkRecipe : RecipeFamily
    {
        public FlaxSeedLv2MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxSeedMediumBulk",  //noloc
                displayName: Localizer.DoStr("Flax Seed Lv2 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxStemItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxSeedItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxSeedLv2MediumBulkRecipe), start: 0.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Seed Lv2 Medium Bulk"), recipeType: typeof(FlaxSeedLv2MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GardenPondBulkRecipe (Farmer/Farming/GardenPondBulk.cs).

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


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 4
    public partial class GardenPondMediumBulkRecipe : RecipeFamily
    {
        public GardenPondMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenPondTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Garden Pond Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("CrushedRock", 15f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill)), //noloc
                    new IngredientElement("WoodBoard", 10f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenPondItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenPondMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Pond Medium Bulk"), recipeType: typeof(GardenPondMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 4
    public partial class GardenPondLargeBulkRecipe : RecipeFamily
    {
        public GardenPondLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenPondTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Garden Pond Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("CrushedRock", 15f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)), //noloc
                    new IngredientElement("WoodBoard", 10f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenPondItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenPondLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Pond Large Bulk"), recipeType: typeof(GardenPondLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HuckleberrySeedBulkRecipe (Farmer/Farming/HuckleberrySeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class HuckleberrySeedSmallBulkRecipe : RecipeFamily
	{
        public HuckleberrySeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberrySeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberrySeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberrySeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Seed Small Bulk"), recipeType: typeof(HuckleberrySeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class HuckleberrySeedLargeBulkRecipe : RecipeFamily
	{
        public HuckleberrySeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberrySeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberrySeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberrySeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Seed Large Bulk"), recipeType: typeof(HuckleberrySeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for OrchidSeedBulkRecipe (Farmer/Farming/OrchidSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class OrchidSeedSmallBulkRecipe : RecipeFamily
    {
        public OrchidSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OrchidSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Orchid Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(OrchidItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OrchidSeedItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OrchidSeedSmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Orchid Seed Small Bulk"), recipeType: typeof(OrchidSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class OrchidSeedLargeBulkRecipe : RecipeFamily
    {
        public OrchidSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OrchidSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Orchid Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(OrchidItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OrchidSeedItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OrchidSeedLargeBulkRecipe), start: 0.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Orchid Seed Large Bulk"), recipeType: typeof(OrchidSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PapayaSeedBulkRecipe (Farmer/Farming/PapayaSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class PapayaSeedSmallBulkRecipe : RecipeFamily
    {
        public PapayaSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PapayaSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Papaya Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PapayaSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PapayaSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Papaya Seed Small Bulk"), recipeType: typeof(PapayaSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class PapayaSeedLargeBulkRecipe : RecipeFamily
    {
        public PapayaSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PapayaSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Papaya Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PapayaItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PapayaSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PapayaSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Papaya Seed Large Bulk"), recipeType: typeof(PapayaSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PineappleSeedBulkRecipe (Farmer/Farming/PineappleSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class PineappleSeedSmallBulkRecipe : RecipeFamily
	{
        public PineappleSeedSmallBulkRecipe()
        {
           var recipe = new Recipe();
            recipe.Init(
                name: "PineappleSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pineapple Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PineappleItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PineappleSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PineappleSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pineapple Seed Small Bulk"), recipeType: typeof(PineappleSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class PineappleSeedLargeBulkRecipe : RecipeFamily
	{
        public PineappleSeedLargeBulkRecipe()
        {
           var recipe = new Recipe();
            recipe.Init(
                name: "PineappleSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pineapple Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PineappleItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PineappleSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PineappleSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pineapple Seed Large Bulk"), recipeType: typeof(PineappleSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PricklyPearSeedBulkRecipe (Farmer/Farming/PricklyPearSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class PricklyPearSeedSmallBulkRecipe : RecipeFamily
    {
        public PricklyPearSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PricklyPearSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Prickly Pear Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PricklyPearFruitItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PricklyPearSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PricklyPearSeedSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Prickly Pear Seed Small Bulk"), recipeType: typeof(PricklyPearSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class PricklyPearSeedLargeBulkRecipe : RecipeFamily
    {
        public PricklyPearSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PricklyPearSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Prickly Pear Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PricklyPearFruitItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PricklyPearSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PricklyPearSeedLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Prickly Pear Seed Large Bulk"), recipeType: typeof(PricklyPearSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PumpkinSeedBulkRecipe (Farmer/Farming/PumpkinSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class PumpkinSeedSmallBulkRecipe : RecipeFamily
    {
        public PumpkinSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PumpkinSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pumpkin Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PumpkinItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PumpkinSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PumpkinSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pumpkin Seed Small Bulk"), recipeType: typeof(PumpkinSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class PumpkinSeedLargeBulkRecipe : RecipeFamily
    {
        public PumpkinSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PumpkinSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pumpkin Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PumpkinItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PumpkinSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PumpkinSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pumpkin Seed Large Bulk"), recipeType: typeof(PumpkinSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RoseSeedBulkRecipe (Farmer/Farming/RoseSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class RoseSeedSmallBulkRecipe : RecipeFamily
    {
        public RoseSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RoseSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rose Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RoseItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RoseSeedItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RoseSeedSmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rose Seed Small Bulk"), recipeType: typeof(RoseSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class RoseSeedLargeBulkRecipe : RecipeFamily
    {
        public RoseSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RoseSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rose Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RoseItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RoseSeedItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RoseSeedLargeBulkRecipe), start: 0.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rose Seed Large Bulk"), recipeType: typeof(RoseSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SaltBasketBulkRecipe (Farmer/Farming/SaltBasketBulk.cs).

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


    [RequiresSkill(typeof(FarmingSkill), 6)]  // 3
    public partial class SaltBasketMediumBulkRecipe : RecipeFamily
    {
        public SaltBasketMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SaltBasketTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Salt Basket Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 20f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SaltBasketItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SaltBasketMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Salt Basket Medium Bulk"), recipeType: typeof(SaltBasketMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 3
    public partial class SaltBasketLargeBulkRecipe : RecipeFamily
    {
        public SaltBasketLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SaltBasketTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Salt Basket Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("WoodBoard", 20f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SaltBasketItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 3f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SaltBasketLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Salt Basket Large Bulk"), recipeType: typeof(SaltBasketLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ScarecrowBulkRecipe (Farmer/Farming/ScarecrowBulk.cs).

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


    [RequiresSkill(typeof(FarmingSkill), 5)]  // 1
    public partial class ScarecrowMediumBulkRecipe : RecipeFamily
    {
        public ScarecrowMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ScarecrowTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Scarecrow Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 35f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill)),
                    new IngredientElement("Fabric", 15f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill)), //noloc
                    new IngredientElement("Wood", 6f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScarecrowItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.MediumMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ScarecrowMediumBulkRecipe), start: 5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Scarecrow Medium Bulk"), recipeType: typeof(ScarecrowMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class ScarecrowLargeBulkRecipe : RecipeFamily
    {
        public ScarecrowLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ScarecrowTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Scarecrow Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 35f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                    new IngredientElement("Fabric", 15f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)), //noloc
                    new IngredientElement("Wood", 6f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ScarecrowItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ScarecrowLargeBulkRecipe), start: 5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Scarecrow Large Bulk"), recipeType: typeof(ScarecrowLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SunflowerSeedBulkRecipe (Farmer/Farming/SunflowerSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class SunflowerSeedSmallBulkRecipe : RecipeFamily
    {
        public SunflowerSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SunflowerSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sunflower Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SunflowerSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SunflowerSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sunflower Seed Small Bulk"), recipeType: typeof(SunflowerSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class SunflowerSeedLargeBulkRecipe : RecipeFamily
    {
        public SunflowerSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SunflowerSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sunflower Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SunflowerSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SunflowerSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sunflower Seed Large Bulk"), recipeType: typeof(SunflowerSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TaroSeedBulkRecipe (Farmer/Farming/TaroSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class TaroSeedSmallBulkRecipe : RecipeFamily
    {
        public TaroSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TaroSeedSmall SmallBulk",  //noloc
                displayName: Localizer.DoStr("Taro Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TaroSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TaroSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Taro Seed Small Bulk"), recipeType: typeof(TaroSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class TaroSeedLargeBulkRecipe : RecipeFamily
    {
        public TaroSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TaroSeedSmall LargeBulk",  //noloc
                displayName: Localizer.DoStr("Taro Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TaroRootItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TaroSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TaroSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Taro Seed Large Bulk"), recipeType: typeof(TaroSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TomatoSeedBulkRecipe (Farmer/Farming/TomatoSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class TomatoSeedSmallBulkRecipe : RecipeFamily
    {
        public TomatoSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TomatoSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Tomato Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TomatoSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TomatoSeedSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tomato Seed Small Bulk"), recipeType: typeof(TomatoSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class TomatoSeedLargeBulkRecipe : RecipeFamily
    {
        public TomatoSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TomatoSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Tomato Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TomatoItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TomatoSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TomatoSeedLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tomato Seed Large Bulk"), recipeType: typeof(TomatoSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TrilliumSeedBulkRecipe (Farmer/Farming/TrilliumSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class TrilliumSeedSmallBulkRecipe : RecipeFamily
    {
        public TrilliumSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TrilliumSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Trillium Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TrilliumFlowerItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TrilliumSeedItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TrilliumSeedSmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Trillium Seed Small Bulk"), recipeType: typeof(TrilliumSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class TrilliumSeedLargeBulkRecipe : RecipeFamily
    {
        public TrilliumSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TrilliumSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Trillium Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TrilliumFlowerItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TrilliumSeedItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TrilliumSeedLargeBulkRecipe), start: 0.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Trillium Seed Large Bulk"), recipeType: typeof(TrilliumSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TulipSeedBulkRecipe (Farmer/Farming/TulipSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class TulipSeedSmallBulkRecipe : RecipeFamily
    {
        public TulipSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TulipSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Tulip Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TulipItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TulipSeedItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TulipSeedSmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tulip Seed Small Bulk"), recipeType: typeof(TulipSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class TulipSeedLargeBulkRecipe : RecipeFamily
    {
        public TulipSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TulipSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Tulip Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TulipItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TulipSeedItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TulipSeedLargeBulkRecipe), start: 0.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tulip Seed Large Bulk"), recipeType: typeof(TulipSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WheatSeedBulkRecipe (Farmer/Farming/WheatSeedBulk.cs).

namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.SearchAndSelect;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;
    using Eco.World;
    using Eco.World.Blocks;
    using Gameplay.Players;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FarmingSkill), 3)]  // 1
    public partial class WheatSeedSmallBulkRecipe : RecipeFamily
    {
        public WheatSeedSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WheatSeedSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wheat Seed Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WheatSeedItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WheatSeedSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wheat Seed Small Bulk"), recipeType: typeof(WheatSeedSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FarmingSkill), 7)]  // 1
    public partial class WheatSeedLargeBulkRecipe : RecipeFamily
    {
        public WheatSeedLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WheatSeedSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wheat Seed Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WheatSeedItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(FarmingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WheatSeedLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FarmingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wheat Seed Large Bulk"), recipeType: typeof(WheatSeedLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BerryExtractFertilizerBulkRecipe (Farmer/Fertilizer/BerryExtractFertilizerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 5)]	// 3
    [Ecopedia("Items", "Fertilizers", subPageName: "Berry Extract Fertilizer Item Small Bulk")]
    public partial class BerryExtractFertilizerSmallBulkRecipe : RecipeFamily
    {
        public BerryExtractFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BerryExtractFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Berry Extract Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberryExtractItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BerryExtractFertilizerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BerryExtractFertilizerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Berry Extract Fertilizer Small Bulk"), recipeType: typeof(BerryExtractFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]	// 3
    [Ecopedia("Items", "Fertilizers", subPageName: "Berry Extract Fertilizer Item Small Bulk")]
    public partial class BerryExtractFertilizerLargeBulkRecipe : RecipeFamily
    {
        public BerryExtractFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BerryExtractFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Berry Extract Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberryExtractItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BerryExtractFertilizerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BerryExtractFertilizerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Berry Extract Fertilizer Large Bulk"), recipeType: typeof(BerryExtractFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BloodMealFertilizerBulkRecipe (Farmer/Fertilizer/BloodMealFertilizerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 3)]	// 1
    [Ecopedia("Items", "Fertilizers", subPageName: "Blood Meal Fertilizer Item Small Bulk")]
    public partial class BloodMealFertilizerSmallBulkRecipe : RecipeFamily
    {
        public BloodMealFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BloodMealFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Blood Meal Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 12f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BloodMealFertilizerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BloodMealFertilizerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Blood Meal Fertilizer Small Bulk"), recipeType: typeof(BloodMealFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]	// 1
    [Ecopedia("Items", "Fertilizers", subPageName: "Blood Meal Fertilizer Item Small Bulk")]
    public partial class BloodMealFertilizerLargeBulkRecipe : RecipeFamily
    {
        public BloodMealFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BloodMealFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Blood Meal Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ScrapMeatItem), 12f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BloodMealFertilizerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BloodMealFertilizerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Blood Meal Fertilizer Large Bulk"), recipeType: typeof(BloodMealFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CamasAshFertilizerBulkRecipe (Farmer/Fertilizer/CamasAshFertilizerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 4)]  // 2
    public partial class CamasAshFertilizerSmallBulkRecipe : RecipeFamily
    {
        public CamasAshFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasAshFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Camas Ash Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredCamasBulbItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasAshFertilizerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasAshFertilizerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Ash Fertilizer Small Bulk"), recipeType: typeof(CamasAshFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 2
    public partial class CamasAshFertilizerLargeBulkRecipe : RecipeFamily
    {
        public CamasAshFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasAshFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Camas Ash Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharredCamasBulbItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasAshFertilizerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasAshFertilizerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Ash Fertilizer Large Bulk"), recipeType: typeof(CamasAshFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ChemicalDecontaminantBulkRecipe (Farmer/Fertilizer/ChemicalDecontaminantBulk.cs).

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


    [RequiresSkill(typeof(FertilizersSkill), 6)]  // 4
    public partial class ChemicalDecontaminantSmallBulkRecipe : RecipeFamily
    {
        public ChemicalDecontaminantSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ChemicalDecontaminantSmallBulk",  //noloc
                displayName: Localizer.DoStr("Chemical Neutralizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOxideItem), 4.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(CharcoalItem), 6.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(PlasticItem), 0.5f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ChemicalDecontaminantItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(240.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ChemicalDecontaminantSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Chemical Neutralizer Small Bulk"), recipeType: typeof(ChemicalDecontaminantSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 4
    public partial class ChemicalDecontaminantMediumBulkRecipe : RecipeFamily
    {
        public ChemicalDecontaminantMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ChemicalDecontaminantMediumBulk",  //noloc
                displayName: Localizer.DoStr("Chemical Neutralizer Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOxideItem), 4.0f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(CharcoalItem), 6.0f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(PlasticItem), 0.5f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ChemicalDecontaminantItem>(2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(240.0f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ChemicalDecontaminantMediumBulkRecipe), start: 2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Chemical Neutralizer Medium Bulk"), recipeType: typeof(ChemicalDecontaminantMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CompositeFillerBulkRecipe (Farmer/Fertilizer/CompositeFillerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 5)]	// 3
    // [Ecopedia("Items", "Fertilizers", subPageName: "Composite Filler Item Small Bulk")]
    public partial class CompositeFillerSmallBulkRecipe : RecipeFamily
    {
        public CompositeFillerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompositeFillerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Composite Filler Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DirtItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("NaturalFiber", 15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompositeFillerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompositeFillerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Composite Filler Small Bulk"), recipeType: typeof(CompositeFillerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]	// 3
    // [Ecopedia("Items", "Fertilizers", subPageName: "Composite Filler Item Small Bulk")]
    public partial class CompositeFillerLargeBulkRecipe : RecipeFamily
    {
        public CompositeFillerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompositeFillerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Composite Filler Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DirtItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("NaturalFiber", 15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompositeFillerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompositeFillerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Composite Filler Large Bulk"), recipeType: typeof(CompositeFillerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CompostFertilizerBulkRecipe (Farmer/Fertilizer/CompostFertilizerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 5
    public partial class CompostFertilizerSmallBulkRecipe : RecipeFamily
    {
        public CompostFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompostFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Compost Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CompostItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompostFertilizerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompostFertilizerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Compost Fertilizer Small Bulk"), recipeType: typeof(CompostFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 5
    public partial class CompostFertilizerLargeBulkRecipe : RecipeFamily
    {
        public CompostFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompostFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Compost Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CompostItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompostFertilizerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompostFertilizerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Compost Fertilizer Large Bulk"), recipeType: typeof(CompostFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FiberFillerBulkRecipe (Farmer/Fertilizer/FiberFillerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 4)]	// 2
    // [Ecopedia("Items", "Fertilizers", subPageName: "Fiber Filler Item Small Bulk")]
    public partial class FiberFillerSmallBulkRecipe : RecipeFamily
    {
        public FiberFillerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FiberFillerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fiber Filler Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement(typeof(DirtItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FiberFillerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FiberFillerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fiber Filler Small Bulk"), recipeType: typeof(FiberFillerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]	// 2
    // [Ecopedia("Items", "Fertilizers", subPageName: "Fiber Filler Item Small Bulk")]
    public partial class FiberFillerLargeBulkRecipe : RecipeFamily
    {
        public FiberFillerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FiberFillerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fiber Filler Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlantFibersItem), 15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement(typeof(DirtItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FiberFillerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FiberFillerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fiber Filler Large Bulk"), recipeType: typeof(FiberFillerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HeavyMineralDecontaminantBulkRecipe (Farmer/Fertilizer/HeavyMineralDecontaminantBulk.cs).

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


    [RequiresSkill(typeof(FertilizersSkill), 6)]  // 4
    public partial class HeavyMineralDecontaminantSmallBulkRecipe : RecipeFamily
    {
        public HeavyMineralDecontaminantSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HeavyMineralDecontaminantSmallBulk",  //noloc
                displayName: Localizer.DoStr("Heavy Mineral Decontaminant Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 10.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(CharcoalItem), 4.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(PlasticItem), 0.5f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeavyMineralDecontaminantItem>(3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HeavyMineralDecontaminantSmallBulkRecipe), start: 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Heavy Mineral Decontaminant Small Bulk"), recipeType: typeof(HeavyMineralDecontaminantSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 4
    public partial class HeavyMineralDecontaminantMediumBulkRecipe : RecipeFamily
    {
        public HeavyMineralDecontaminantMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HeavyMineralDecontaminantMediumBulk",  //noloc
                displayName: Localizer.DoStr("Heavy Mineral Decontaminant Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 10.0f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(CharcoalItem), 4.0f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(PlasticItem), 0.5f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeavyMineralDecontaminantItem>(3.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.MediumMultiplier,typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HeavyMineralDecontaminantMediumBulkRecipe), start: 4.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Heavy Mineral Decontaminant Medium Bulk"), recipeType: typeof(HeavyMineralDecontaminantMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HideAshFertilizerBulkRecipe (Farmer/Fertilizer/HideAshFertilizerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 3)]	// 1
    // [Ecopedia("Items", "Fertilizers", subPageName: "Hide Ash Fertilizer Item Small Bulk")]
    public partial class HideAshFertilizerSmallBulkRecipe : RecipeFamily
    {
        public HideAshFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HideAshFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Hide Ash Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeatherHideItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HideAshFertilizerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HideAshFertilizerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hide Ash Fertilizer Small Bulk"), recipeType: typeof(HideAshFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]	// 1
    // [Ecopedia("Items", "Fertilizers", subPageName: "Hide Ash Fertilizer Item Small Bulk")]
    public partial class HideAshFertilizerLargeBulkRecipe : RecipeFamily
    {
        public HideAshFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HideAshFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Hide Ash Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LeatherHideItem), 3f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HideAshFertilizerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HideAshFertilizerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hide Ash Fertilizer Large Bulk"), recipeType: typeof(HideAshFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PeltFertilizerBulkRecipe (Farmer/Fertilizer/PeltFertilizerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 4)]	// 2
    // [Ecopedia("Items", "Fertilizers", subPageName: "Pelt Fertilizer Item Small Bulk")]
    public partial class PeltFertilizerSmallBulkRecipe : RecipeFamily
    {
        public PeltFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PeltFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pelt Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FurPeltItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PeltFertilizerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PeltFertilizerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pelt Fertilizer Small Bulk"), recipeType: typeof(PeltFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]	// 2
    // [Ecopedia("Items", "Fertilizers", subPageName: "Pelt Fertilizer Item Small Bulk")]
    public partial class PeltFertilizerLargeBulkRecipe : RecipeFamily
    {
        public PeltFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PeltFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pelt Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FurPeltItem), 3f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PeltFertilizerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PeltFertilizerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pelt Fertilizer Large Bulk"), recipeType: typeof(PeltFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PhosphateFertilizerBulkRecipe (Farmer/Fertilizer/PhosphateFertilizerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 5)]  // 3
    public partial class PhosphateFertilizerSmallBulkRecipe : RecipeFamily
    {
        public PhosphateFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PhosphateFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Phosphate Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedLimestoneItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PhosphateFertilizerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PhosphateFertilizerSmallBulkRecipe), start: 0.3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Phosphate Fertilizer Small Bulk"), recipeType: typeof(PhosphateFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 3
    public partial class PhosphateFertilizerLargeBulkRecipe : RecipeFamily
    {
        public PhosphateFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PhosphateFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Phosphate Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedLimestoneItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement("FertilizerFiller", 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PhosphateFertilizerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PhosphateFertilizerLargeBulkRecipe), start: 0.3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Phosphate Fertilizer Large Bulk"), recipeType: typeof(PhosphateFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PlasticWindowPlanterBulkRecipe (Farmer/Fertilizer/WindowPlantersBulk.cs).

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


    [RequiresSkill(typeof(FertilizersSkill), 5)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Plastic Window Planter Item")]
    public partial class PlasticWindowPlanterMediumBulkRecipe : RecipeFamily
    {
        public PlasticWindowPlanterMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticWindowPlanterTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Window Planter Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 10f*BulkRecipeSizes.MediumMultiplier, typeof(FertilizersSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticWindowPlanterItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.MediumMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticWindowPlanterMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Window Planter Medium Bulk"), recipeType: typeof(PlasticWindowPlanterMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Plastic Window Planter Item")]
    public partial class PlasticWindowPlanterLargeBulkRecipe : RecipeFamily
    {
        public PlasticWindowPlanterLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticWindowPlanterTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Window Planter Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 10f*BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticWindowPlanterItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticWindowPlanterLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Window Planter Large Bulk"), recipeType: typeof(PlasticWindowPlanterLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PulpFillerBulkRecipe (Farmer/Fertilizer/PulpFillerBulk.cs).

namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.World;
    using Eco.World.Blocks;
    using System.ComponentModel;
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Garbage;


    [RequiresSkill(typeof(FertilizersSkill), 3)]	// 1
    // [Ecopedia("Items", "Fertilizers", subPageName: "Pulp Filler Item Small Bulk")]
    public partial class PulpFillerSmallBulkRecipe : RecipeFamily
    {
        public PulpFillerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PulpFillerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Pulp Filler Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodPulpItem), 15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement(typeof(DirtItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PulpFillerItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PulpFillerSmallBulkRecipe), start: 0.3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pulp Filler Small Bulk"), recipeType: typeof(PulpFillerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]	// 1
    // [Ecopedia("Items", "Fertilizers", subPageName: "Pulp Filler Item Small Bulk")]
    public partial class PulpFillerLargeBulkRecipe : RecipeFamily
    {
        public PulpFillerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PulpFillerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Pulp Filler Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodPulpItem), 15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                    new IngredientElement(typeof(DirtItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PulpFillerItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PulpFillerLargeBulkRecipe), start: 0.3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Pulp Filler Large Bulk"), recipeType: typeof(PulpFillerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RusticWindowPlanterBulkRecipe (Farmer/Fertilizer/WindowPlantersBulk.cs).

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


    [RequiresSkill(typeof(FertilizersSkill), 5)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Rustic Window Planter Item")]
    public partial class RusticWindowPlanterMediumBulkRecipe : RecipeFamily
    {
        public RusticWindowPlanterMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RusticWindowPlanterTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Rustic Window Planter Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 5f*BulkRecipeSizes.MediumMultiplier, typeof(FertilizersSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RusticWindowPlanterItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.MediumMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RusticWindowPlanterMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rustic Window Planter Medium Bulk"), recipeType: typeof(RusticWindowPlanterMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Rustic Window Planter Item")]
    public partial class RusticWindowPlanterLargeBulkRecipe : RecipeFamily
    {
        public RusticWindowPlanterLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RusticWindowPlanterTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rustic Window Planter Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 5f*BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RusticWindowPlanterItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RusticWindowPlanterLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rustic Window Planter Large Bulk"), recipeType: typeof(RusticWindowPlanterLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SoilDecontaminantBulkRecipe (Farmer/Fertilizer/SoilDecontaminantBulk.cs).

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


    [RequiresSkill(typeof(FertilizersSkill), 3)]  // 1
    public partial class SoilDecontaminantSmallBulkRecipe : RecipeFamily
    {
        public SoilDecontaminantSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SoilDecontaminantSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Soil Decontaminant Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CompostItem), 5.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(DirtItem), 10.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SoilDecontaminantItem>(5.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SoilDecontaminantSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Soil Decontaminant Small Bulk"), recipeType: typeof(SoilDecontaminantSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 1
    public partial class SoilDecontaminantLargeBulkRecipe : RecipeFamily
    {
        public SoilDecontaminantLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SoilDecontaminantSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Soil Decontaminant Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CompostItem), 5.0f*BulkRecipeSizes.LargeMultiplier,typeof(FertilizersSkill)),
                    new IngredientElement(typeof(DirtItem), 10.0f*BulkRecipeSizes.LargeMultiplier,typeof(FertilizersSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SoilDecontaminantItem>(5.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SoilDecontaminantLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Soil Decontaminant Large Bulk"), recipeType: typeof(SoilDecontaminantLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WoodWindowPlanterBulkRecipe (Farmer/Fertilizer/WindowPlantersBulk.cs).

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


    [RequiresSkill(typeof(FertilizersSkill), 5)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Wood Window Planter Item")]
    public partial class WoodWindowPlanterMediumBulkRecipe : RecipeFamily
    {
        public WoodWindowPlanterMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodWindowPlanterTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wood Window Planter Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 5f*BulkRecipeSizes.MediumMultiplier, typeof(FertilizersSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodWindowPlanterItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.MediumMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodWindowPlanterMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wood Window Planter Medium Bulk"), recipeType: typeof(WoodWindowPlanterMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(FertilizersSkill), 7)]  // 1
    // [Ecopedia("Housing Objects", "Outdoor", subPageName: "Wood Window Planter Item")]
    public partial class WoodWindowPlanterLargeBulkRecipe : RecipeFamily
    {
        public WoodWindowPlanterLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WoodWindowPlanterTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wood Window Planter Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Wood", 5f*BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WoodWindowPlanterItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(360f*BulkRecipeSizes.LargeMultiplier, typeof(FertilizersSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WoodWindowPlanterLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(FertilizersSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wood Window Planter Large Bulk"), recipeType: typeof(WoodWindowPlanterLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ClayMoldBulkRecipe (Farmer/Gathering/ClayMoldBulk.cs).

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


    [RequiresSkill(typeof(GatheringSkill), 3)]	// 1
    public partial class ClayMoldSmallBulkRecipe : RecipeFamily
    {
        public ClayMoldSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ClayMoldSmallBulk",  //noloc
                displayName: Localizer.DoStr("Clay Mold Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(GatheringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ClayMoldItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ClayMoldSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Clay Mold Small Bulk"), recipeType: typeof(ClayMoldSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GatheringSkill), 5)]	// 1
    public partial class ClayMoldMediumBulkRecipe : RecipeFamily
    {
        public ClayMoldMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ClayMoldMediumBulk",  //noloc
                displayName: Localizer.DoStr("Clay Mold Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ClayMoldItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ClayMoldMediumBulkRecipe), start: 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Clay Mold Medium Bulk"), recipeType: typeof(ClayMoldMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CottonLintBulkRecipe (Farmer/Gathering/CottonLintBulk.cs).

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


    [RequiresSkill(typeof(GatheringSkill), 4)]		// 2
    public partial class CottonLintSmallBulkRecipe : RecipeFamily
    {
        public CottonLintSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonLintSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Lint Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonBollItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(GatheringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonLintItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<PlantFibersItem>(0.25f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(35f *BulkRecipeSizes.SmallMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonLintSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Lint Small Bulk"), recipeType: typeof(CottonLintSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FiberScutchingStationObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GatheringSkill), 6)]		// 2
    public partial class CottonLintMediumBulkRecipe : RecipeFamily
    {
        public CottonLintMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonLintMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cotton Lint Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonBollItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CottonLintItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<PlantFibersItem>(0.25f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(35f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonLintMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cotton Lint Medium Bulk"), recipeType: typeof(CottonLintMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FiberScutchingStationObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlaxFiberBulkRecipe (Farmer/Gathering/FlaxFiberBulk.cs).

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


    [RequiresSkill(typeof(GatheringSkill), 4)]	// 2
    public partial class FlaxFiberSmallBulkRecipe : RecipeFamily
    {
        public FlaxFiberSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxFiberSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flax Fiber Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxStemItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(GatheringSkill)),
                },
                 garbages: new List<GarbageOutput>
                {
                },
               items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxFiberItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<PlantFibersItem>(0.25f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.2f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(35f *BulkRecipeSizes.SmallMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxFiberSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Fiber Small Bulk"), recipeType: typeof(FlaxFiberSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FiberScutchingStationObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GatheringSkill), 6)]	// 2
    public partial class FlaxFiberMediumBulkRecipe : RecipeFamily
    {
        public FlaxFiberMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxFiberMediumBulk",  //noloc
                displayName: Localizer.DoStr("Flax Fiber Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxStemItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill)),
                },
                 garbages: new List<GarbageOutput>
                {
                },
               items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxFiberItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<PlantFibersItem>(0.25f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(35f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxFiberMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flax Fiber Medium Bulk"), recipeType: typeof(FlaxFiberMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FiberScutchingStationObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RefineHeartOfPalmBulkRecipe (Farmer/Gathering/RefineHeartOfPalmBulk.cs).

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


    [RequiresSkill(typeof(GatheringSkill), 5)]  // 1
    public partial class RefineHeartOfPalmMediumBulkRecipe : RecipeFamily
    {
        public RefineHeartOfPalmMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RefineHeartOfPalmTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Refine Heart Of Palm Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PalmLogItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeartOfPalmItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<WoodPulpItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RefineHeartOfPalmMediumBulkRecipe), start: 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Refine Heart Of Palm Medium Bulk"), recipeType: typeof(RefineHeartOfPalmMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FiberScutchingStationObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GatheringSkill), 7)]  // 1
    public partial class RefineHeartOfPalmLargeBulkRecipe : RecipeFamily
    {
        public RefineHeartOfPalmLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RefineHeartOfPalmTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Refine Heart Of Palm Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PalmLogItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(GatheringSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HeartOfPalmItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<WoodPulpItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(GatheringSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RefineHeartOfPalmLargeBulkRecipe), start: 0.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(GatheringSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Refine Heart Of Palm Large Bulk"), recipeType: typeof(RefineHeartOfPalmLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FiberScutchingStationObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AcornPowderBulkRecipe (Farmer/Milled/AcornPowderBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 7)]	// 5
    public partial class AcornPowderSmallBulkRecipe : RecipeFamily
    {
        public AcornPowderSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AcornPowderSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Acorn Powder Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AcornItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AcornPowderItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AcornPowderSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Acorn Powder Small Bulk"), recipeType: typeof(AcornPowderSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 5
    public partial class AcornPowderLargeBulkRecipe : RecipeFamily
    {
        public AcornPowderLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AcornPowderSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Acorn Powder Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AcornItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AcornPowderItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AcornPowderLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Acorn Powder Large Bulk"), recipeType: typeof(AcornPowderLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BeanPasteBulkRecipe (Farmer/Milled/BeanPasteBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 5)]  // 3
    public partial class BeanPasteSmallBulkRecipe : RecipeFamily
    {
        public BeanPasteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeanPasteSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bean Paste Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 6f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeanPasteItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeanPasteSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bean Paste Small Bulk"), recipeType: typeof(BeanPasteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 3
    public partial class BeanPasteLargeBulkRecipe : RecipeFamily
    {
        public BeanPasteLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeanPasteSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bean Paste Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 6f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeanPasteItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeanPasteLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bean Paste Large Bulk"), recipeType: typeof(BeanPasteLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BeetSugarBulkRecipe (Farmer/Milled/BeetSugarBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 7)]	// 6
    public partial class BeetSugarSmallBulkRecipe : RecipeFamily
    {
        public BeetSugarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeetSugarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Beet Sugar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 6f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            // Defines if a recipe requires a talent or not , and if so which one.
			this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeetSugarSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Beet Sugar Small Bulk"), recipeType: typeof(BeetSugarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 6
    public partial class BeetSugarLargeBulkRecipe : RecipeFamily
    {
        public BeetSugarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BeetSugarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Beet Sugar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 6f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            // Defines if a recipe requires a talent or not , and if so which one.
			this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BeetSugarLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Beet Sugar Large Bulk"), recipeType: typeof(BeetSugarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CamasPasteBulkRecipe (Farmer/Milled/CamasPasteBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 4)]	// 2
    public partial class CamasPasteSmallBulkRecipe : RecipeFamily
    {
        public CamasPasteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasPasteSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Camas Paste Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasPasteItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasPasteSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Paste Small Bulk"), recipeType: typeof(CamasPasteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 2
    public partial class CamasPasteLargeBulkRecipe : RecipeFamily
    {
        public CamasPasteLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CamasPasteSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Camas Paste Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CamasBulbItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CamasPasteItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CamasPasteLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Camas Paste Large Bulk"), recipeType: typeof(CamasPasteLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CornmealBulkRecipe (Farmer/Milled/CornmealBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]	// 1
    public partial class CornmealSmallBulkRecipe : RecipeFamily
    {
        public CornmealSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornmealSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cornmeal Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornmealItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CerealGermItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornmealRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cornmeal Small Bulk"), recipeType: typeof(CornmealSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 1
    public partial class CornmealLargeBulkRecipe : RecipeFamily
    {
        public CornmealLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CornmealSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cornmeal Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornmealItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CerealGermItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CornmealRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cornmeal Large Bulk"), recipeType: typeof(CornmealLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CottonseedOilBulkRecipe (Farmer/Milled/CottonSeedOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]	// 4
    public partial class CottonseedOilSmallBulkRecipe : RecipeFamily
    {
        public CottonseedOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonseedOilSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cottonseed Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonSeedItem), 16f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonseedOilSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cottonseed Oil Small Bulk"), recipeType: typeof(CottonseedOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 4
    public partial class CottonseedOilLargeBulkRecipe : RecipeFamily
    {
        public CottonseedOilLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CottonseedOilSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Cottonseed Oil Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonSeedItem), 16f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CottonseedOilLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cottonseed Oil Large Bulk"), recipeType: typeof(CottonseedOilLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FishOilBulkRecipe (Farmer/Milled/FishOilBulk.cs).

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
    using Eco.Core.Controller;
    using Eco.Gameplay.Items.Recipes;


    [RequiresSkill(typeof(MillingSkill), 7)]	// 6
    public partial class FishOilSmallBulkRecipe : RecipeFamily
    {
        public FishOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishOilSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fish Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
         // this.RequiresTalentUnlock = true;  // Defines if a recipe requires a talent or not , and if so which one.
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishOilSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Oil Small Bulk"), recipeType: typeof(FishOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 6
    public partial class FishOilLargeBulkRecipe : RecipeFamily
    {
        public FishOilLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FishOilSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Fish Oil Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 6f*BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20f*BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
         // this.RequiresTalentUnlock = true;  // Defines if a recipe requires a talent or not , and if so which one.
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FishOilLargeBulkRecipe), start: 0.64f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fish Oil Large Bulk"), recipeType: typeof(FishOilLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlaxseedOilBulkRecipe (Farmer/Milled/FlaxseedOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 5)]	// 3
    public partial class FlaxseedOilSmallBulkRecipe : RecipeFamily
    {
        public FlaxseedOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxseedOilSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flaxseed Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxSeedItem), 16f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxseedOilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxseedOilSmallBulkRecipe), start: 0.64f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flaxseed Oil Small Bulk"), recipeType: typeof(FlaxseedOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 3
    public partial class FlaxseedOilLargeBulkRecipe : RecipeFamily
    {
        public FlaxseedOilLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlaxseedOilSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Flaxseed Oil Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxSeedItem), 16f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxseedOilItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlaxseedOilLargeBulkRecipe), start: 0.64f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flaxseed Oil Large Bulk"), recipeType: typeof(FlaxseedOilLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FlourBulkRecipe (Farmer/Milled/FlourBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]	// 1
    [Ecopedia("Food", "Ingredients", subPageName: "Flour Item Small Bulk")]
    public partial class FlourSmallBulkRecipe : RecipeFamily
    {
        public FlourSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlourSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Flour Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlourItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CerealGermItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlourSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flour Small Bulk"), recipeType: typeof(FlourSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 1
    [Ecopedia("Food", "Ingredients", subPageName: "Flour Item Small Bulk")]
    public partial class FlourLargeBulkRecipe : RecipeFamily
    {
        public FlourLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FlourSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Flour Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlourItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CerealGermItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FlourLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Flour Large Bulk"), recipeType: typeof(FlourLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HuckleberryExtractBulkRecipe (Farmer/Milled/HuckleberryExtractBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 4)]	// 2
    public partial class HuckleberryExtractSmallBulkRecipe : RecipeFamily
    {
        public HuckleberryExtractSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberryExtractSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Extract Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 20f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryExtractItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberryExtractSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Extract Small Bulk"), recipeType: typeof(HuckleberryExtractSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 2
    public partial class HuckleberryExtractLargeBulkRecipe : RecipeFamily
    {
        public HuckleberryExtractLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HuckleberryExtractSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Huckleberry Extract Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 20f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryExtractItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HuckleberryExtractLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Huckleberry Extract Large Bulk"), recipeType: typeof(HuckleberryExtractLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for OilBulkRecipe (Farmer/Milled/OilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]	// 1
    public partial class OilSmallBulkRecipe : RecipeFamily
    {
        public OilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OilSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CerealGermItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OilSmallBulkRecipe), start: 0.64f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Oil Small Bulk"), recipeType: typeof(OilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 1
    public partial class OilLargeBulkRecipe : RecipeFamily
    {
        public OilLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OilSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Oil Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CerealGermItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OilLargeBulkRecipe), start: 0.64f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Oil Large Bulk"), recipeType: typeof(OilLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedAcornPowderBulkRecipe (Farmer/Milled/ProcessedAcornPowderBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 7)]  // 5
    public partial class ProcessedAcornPowderSmallBulkRecipe : RecipeFamily
    {
        public ProcessedAcornPowderSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedAcornPowderSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Acorn Powder Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AcornItem), 20f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AcornPowderItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedAcornPowderSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Acorn Powder Small Bulk"), recipeType: typeof(ProcessedAcornPowderSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 5
    public partial class ProcessedAcornPowderMediumBulkRecipe : RecipeFamily
    {
        public ProcessedAcornPowderMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedAcornPowderMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Acorn Powder Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(AcornItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AcornPowderItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedAcornPowderMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Acorn Powder Medium Bulk"), recipeType: typeof(ProcessedAcornPowderMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedBeanPasteBulkRecipe (Farmer/Milled/ProcessedBeanPasteBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 5)]  // 3
    public partial class ProcessedBeanPasteSmallBulkRecipe : RecipeFamily
    {
        public ProcessedBeanPasteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedBeanPasteSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Bean Paste Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 18f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeanPasteItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedBeanPasteSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Bean Paste Small Bulk"), recipeType: typeof(ProcessedBeanPasteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 6)]  // 3
    public partial class ProcessedBeanPasteMediumBulkRecipe : RecipeFamily
    {
        public ProcessedBeanPasteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedBeanPasteMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Bean Paste Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeansItem), 18f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BeanPasteItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedBeanPasteMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Bean Paste Medium Bulk"), recipeType: typeof(ProcessedBeanPasteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedBeetSugarBulkRecipe (Farmer/Milled/ProcessedBeetSugarBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 7)]  // 6
    public partial class ProcessedBeetSugarSmallBulkRecipe : RecipeFamily
    {
        public ProcessedBeetSugarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedBeetSugarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Beet Sugar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 20f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(12f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            // Defines if a recipe requires a talent or not , and if so which one.
			this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedBeetSugarSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Beet Sugar Small Bulk"), recipeType: typeof(ProcessedBeetSugarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 6
    public partial class ProcessedBeetSugarMediumBulkRecipe : RecipeFamily
    {
        public ProcessedBeetSugarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedBeetSugarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Beet Sugar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeetItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(12f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            // Defines if a recipe requires a talent or not , and if so which one.
			this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedBeetSugarMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Beet Sugar Medium Bulk"), recipeType: typeof(ProcessedBeetSugarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedCornmealBulkRecipe (Farmer/Milled/ProcessedCornmealBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]  // 1
    public partial class ProcessedCornmealSmallBulkRecipe : RecipeFamily
    {
        public ProcessedCornmealSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedCornmealSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Cornmeal Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 20f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornmealItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CerealGermItem>(12f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedCornmealSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Cornmeal Small Bulk"), recipeType: typeof(ProcessedCornmealSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 5)]  // 1
    public partial class ProcessedCornmealMediumBulkRecipe : RecipeFamily
    {
        public ProcessedCornmealMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedCornmealMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Cornmeal Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CornItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CornmealItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CerealGermItem>(12f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedCornmealMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Cornmeal Medium Bulk"), recipeType: typeof(ProcessedCornmealMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedCottonseedOilBulkRecipe (Farmer/Milled/ProcessedCottonSeedOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]  // 4
    public partial class ProcessedCottonseedOilSmallBulkRecipe : RecipeFamily
    {
        public ProcessedCottonseedOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedCottonseedOilSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Cottonseed Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonSeedItem), 13f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedCottonseedOilSmallBulkRecipe), start: 0.32f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Cottonseed Oil Small Bulk"), recipeType: typeof(ProcessedCottonseedOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 4
    public partial class ProcessedCottonseedOilMediumBulkRecipe : RecipeFamily
    {
        public ProcessedCottonseedOilMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedCottonseedOilMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Cottonseed Oil Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CottonSeedItem), 13f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedCottonseedOilMediumBulkRecipe), start: 0.32f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Cottonseed Oil Medium Bulk"), recipeType: typeof(ProcessedCottonseedOilMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedFishOilBulkRecipe (Farmer/Milled/ProcessedFishOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]  // 4
    public partial class ProcessedFishOilSmallBulkRecipe : RecipeFamily
    {
        public ProcessedFishOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedFishOilSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Fish Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedFishOilSmallBulkRecipe), start: 0.32f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Fish Oil Small Bulk"), recipeType: typeof(ProcessedFishOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 4
    public partial class ProcessedFishOilMediumBulkRecipe : RecipeFamily
    {
        public ProcessedFishOilMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedFishOilMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Fish Oil Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RawFishItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
			// Defines if a recipe requires a talent or not , and if so which one.
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedFishOilMediumBulkRecipe), start: 0.32f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Fish Oil Medium Bulk"), recipeType: typeof(ProcessedFishOilMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedFlaxseedOilBulkRecipe (Farmer/Milled/ProcessedFlaxseedOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 5)]  // 3
    public partial class ProcessedFlaxseedOilSmallBulkRecipe : RecipeFamily
    {
        public ProcessedFlaxseedOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedFlaxseedOilSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Flaxseed Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxSeedItem), 12f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxseedOilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedFlaxseedOilSmallBulkRecipe), start: 0.32f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Flaxseed Oil Small Bulk"), recipeType: typeof(ProcessedFlaxseedOilSmallBulkRecipe));
            this.ModsPostInitialize();
           CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 6)]  // 3
    public partial class ProcessedFlaxseedOilMediumBulkRecipe : RecipeFamily
    {
        public ProcessedFlaxseedOilMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedFlaxseedOilMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Flaxseed Oil Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FlaxSeedItem), 12f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FlaxseedOilItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedFlaxseedOilMediumBulkRecipe), start: 0.32f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Flaxseed Oil Medium Bulk"), recipeType: typeof(ProcessedFlaxseedOilMediumBulkRecipe));
            this.ModsPostInitialize();
           CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedHuckleberryExtractBulkRecipe (Farmer/Milled/ProcessedHuckleberryExtractBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 4)]  // 2
    public partial class ProcessedHuckleberryExtractSmallBulkRecipe : RecipeFamily
    {
        public ProcessedHuckleberryExtractSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedHuckleberryExtractSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Huckleberry Extract Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 50f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryExtractItem>(3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f  *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedHuckleberryExtractSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Huckleberry Extract Small Bulk"), recipeType: typeof(ProcessedHuckleberryExtractSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 6)]  // 2
    public partial class ProcessedHuckleberryExtractMediumBulkRecipe : RecipeFamily
    {
        public ProcessedHuckleberryExtractMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedHuckleberryExtractMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Huckleberry Extract Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 50f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HuckleberryExtractItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f  *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedHuckleberryExtractMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Huckleberry Extract Medium Bulk"), recipeType: typeof(ProcessedHuckleberryExtractMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedOilBulkRecipe (Farmer/Milled/ProcessedOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]  // 1
    public partial class ProcessedOilSmallBulkRecipe : RecipeFamily
    {
        public ProcessedOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedOilSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CerealGermItem), 25f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedOilSmallBulkRecipe), start: 0.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Oil Small Bulk"), recipeType: typeof(ProcessedOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 5)]  // 1
    public partial class ProcessedOilMediumBulkRecipe : RecipeFamily
    {
        public ProcessedOilMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedOilMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Oil Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CerealGermItem), 25f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(75f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedOilMediumBulkRecipe), start: 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Oil Medium Bulk"), recipeType: typeof(ProcessedOilMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedRiceFlourBulkRecipe (Farmer/Milled/ProcessedRiceFlourBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]  // 1
    public partial class ProcessedRiceFlourSmallBulkRecipe : RecipeFamily
    {
        public ProcessedRiceFlourSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedRiceFlourSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Rice Flour Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 10f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RiceFlourItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CerealGermItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedRiceFlourSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Rice Flour Small Bulk"), recipeType: typeof(ProcessedRiceFlourSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 5)]  // 1
    public partial class ProcessedRiceFlourMediumBulkRecipe : RecipeFamily
    {
        public ProcessedRiceFlourMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedRiceFlourMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Rice Flour Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RiceFlourItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CerealGermItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedRiceFlourMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Rice Flour Medium Bulk"), recipeType: typeof(ProcessedRiceFlourMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedSimpleSyrupBulkRecipe (Farmer/Milled/ProcessedSimpleSyrupBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 7)]  // 5
    public partial class ProcessedSimpleSyrupSmallBulkRecipe : RecipeFamily
    {
        public ProcessedSimpleSyrupSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSimpleSyrupSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Simple Syrup Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 25f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
				garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>                
                {
                    new CraftingElement<SimpleSyrupItem>(3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSimpleSyrupSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Simple Syrup Small Bulk"), recipeType: typeof(ProcessedSimpleSyrupSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 5
    public partial class ProcessedSimpleSyrupLargeBulkRecipe : RecipeFamily
    {
        public ProcessedSimpleSyrupLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSimpleSyrupSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Processed Simple Syrup Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 25f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
				garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>                
                {
                    new CraftingElement<SimpleSyrupItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSimpleSyrupLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Simple Syrup Large Bulk"), recipeType: typeof(ProcessedSimpleSyrupLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedSugarBulkRecipe (Farmer/Milled/ProcessedSugarBulk.cs).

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


	[RequiresSkill(typeof(MillingSkill), 3)]  // 1 
    public partial class ProcessedSugarSmallBulkRecipe : RecipeFamily
    {
        public ProcessedSugarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSugarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Sugar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 20f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSugarSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Sugar Small Bulk"), recipeType: typeof(ProcessedSugarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(MillingSkill), 5)]  // 1 
    public partial class ProcessedSugarMediumBulkRecipe : RecipeFamily
    {
        public ProcessedSugarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSugarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Sugar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 20f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSugarMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Sugar Medium Bulk"), recipeType: typeof(ProcessedSugarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedSunCheeseBulkRecipe (Farmer/Milled/ProcessedSunCheeseBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 5)]  // 3
    public partial class ProcessedSunCheeseSmallBulkRecipe : RecipeFamily
    {
        public ProcessedSunCheeseSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSunCheeseSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Sun Cheese Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 18f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(YeastItem), 6f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(RiceItem), 12f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                    new IngredientElement("Oil", 6f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SunCheeseItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSunCheeseSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Sun Cheese Small Bulk"), recipeType: typeof(ProcessedSunCheeseSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 6)]  // 3
    public partial class ProcessedSunCheeseMediumBulkRecipe : RecipeFamily
    {
        public ProcessedSunCheeseMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSunCheeseMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Sun Cheese Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 18f *BulkRecipeSizes.MediumMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(YeastItem), 6f *BulkRecipeSizes.MediumMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(RiceItem), 12f *BulkRecipeSizes.MediumMultiplier,typeof(MillingSkill)),
                    new IngredientElement("Oil", 6f *BulkRecipeSizes.MediumMultiplier,typeof(MillingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SunCheeseItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSunCheeseMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Sun Cheese Medium Bulk"), recipeType: typeof(ProcessedSunCheeseMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedSunflowerOilBulkRecipe (Farmer/Milled/ProcessedSunflowerOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]  // 4
    public partial class ProcessedSunflowerOilSmallBulkRecipe : RecipeFamily
    {
        public ProcessedSunflowerOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSunflowerOilSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Sunflower Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 10f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSunflowerOilSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Sunflower Oil Small Bulk"), recipeType: typeof(ProcessedSunflowerOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 4
    public partial class ProcessedSunflowerOilMediumBulkRecipe : RecipeFamily
    {
        public ProcessedSunflowerOilMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedSunflowerOilMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Sunflower Oil Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedSunflowerOilMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Sunflower Oil Medium Bulk"), recipeType: typeof(ProcessedSunflowerOilMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedWaxBulkRecipe (Farmer/Milled/ProcessedWaxBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]  // 4
    public partial class ProcessedWaxSmallBulkRecipe : RecipeFamily
    {
        public ProcessedWaxSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedWaxSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Wax Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeanPasteItem), 5f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParaffinItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedWaxSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Wax Small Bulk"), recipeType: typeof(ProcessedWaxSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 4
    public partial class ProcessedWaxLargeBulkRecipe : RecipeFamily
    {
        public ProcessedWaxLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedWaxLargeBulk",  //noloc
                displayName: Localizer.DoStr("Processed Wax Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeanPasteItem), 5f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParaffinItem>(6f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedWaxLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Wax Large Bulk"), recipeType: typeof(ProcessedWaxLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ProcessedYeastBulkRecipe (Farmer/Milled/ProcessedYeastBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]  // 4
    public partial class ProcessedYeastSmallBulkRecipe : RecipeFamily
    {
        public ProcessedYeastSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedYeastSmallBulk",  //noloc
                displayName: Localizer.DoStr("Processed Yeast Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 10f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<YeastItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedYeastSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Yeast Small Bulk"), recipeType: typeof(ProcessedYeastSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 4
    public partial class ProcessedYeastMediumBulkRecipe : RecipeFamily
    {
        public ProcessedYeastMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ProcessedYeastMediumBulk",  //noloc
                displayName: Localizer.DoStr("Processed Yeast Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<YeastItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ProcessedYeastMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Processed Yeast Medium Bulk"), recipeType: typeof(ProcessedYeastMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IndustrialMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RiceFlourBulkRecipe (Farmer/Milled/RiceFlourBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]	// 1
    public partial class RiceFlourSmallBulkRecipe : RecipeFamily
    {
        public RiceFlourSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RiceFlourSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rice Flour Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RiceFlourItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CerealGermItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RiceFlourSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rice Flour Small Bulk"), recipeType: typeof(RiceFlourSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 1
    public partial class RiceFlourLargeBulkRecipe : RecipeFamily
    {
        public RiceFlourLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RiceFlourSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rice Flour Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<RiceFlourItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CerealGermItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RiceFlourLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rice Flour Large Bulk"), recipeType: typeof(RiceFlourLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SimpleSyrupBulkRecipe (Farmer/Milled/SimpleSyrupBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]	// 2
    [Ecopedia("Food", "Ingredients", subPageName: "Simple Syrup Tiny Bulk Item")]
    public partial class SimpleSyrupMediumBulkRecipe : RecipeFamily
    {
        public SimpleSyrupMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SimpleSyrupTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Simple Syrup Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SimpleSyrupItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.MediumMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SimpleSyrupMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Simple Syrup Medium Bulk"), recipeType: typeof(SimpleSyrupMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 2
    [Ecopedia("Food", "Ingredients", subPageName: "Simple Syrup Tiny Bulk Item")]
    public partial class SimpleSyrupLargeBulkRecipe : RecipeFamily
    {
        public SimpleSyrupLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SimpleSyrupTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Simple Syrup Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 10f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SimpleSyrupItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SimpleSyrupLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Simple Syrup Large Bulk"), recipeType: typeof(SimpleSyrupLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SugarBulkRecipe (Farmer/Milled/SugarBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 3)]	// 1
    public partial class SugarSmallBulkRecipe : RecipeFamily
    {
        public SugarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SugarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sugar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 8f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SugarSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sugar Small Bulk"), recipeType: typeof(SugarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 1
    public partial class SugarLargeBulkRecipe : RecipeFamily
    {
        public SugarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SugarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sugar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(HuckleberriesItem), 8f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SugarItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SugarLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sugar Large Bulk"), recipeType: typeof(SugarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SunCheeseBulkRecipe (Farmer/Milled/SunCheeseBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 5)]  // 3
    // [Ecopedia("Food", "Ingredients", subPageName: "Sun Cheese Item")]
    public partial class SunCheeseSmallBulkRecipe : RecipeFamily
    {
        public SunCheeseSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SunCheeseSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sun Cheese Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 6f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(YeastItem), 2f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(RiceItem), 4f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                    new IngredientElement("Oil", 2f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SunCheeseItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SunCheeseSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sun Cheese Small Bulk"), recipeType: typeof(SunCheeseSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 3
    // [Ecopedia("Food", "Ingredients", subPageName: "Sun Cheese Item")]
    public partial class SunCheeseLargeBulkRecipe : RecipeFamily
    {
        public SunCheeseLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SunCheeseSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sun Cheese Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 6f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(YeastItem), 2f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill)),
                    new IngredientElement(typeof(RiceItem), 4f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill)),
                    new IngredientElement("Oil", 2f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SunCheeseItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SunCheeseLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sun Cheese Large Bulk"), recipeType: typeof(SunCheeseLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SunflowerOilBulkRecipe (Farmer/Milled/SunflowerOilBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]	// 4
    public partial class SunflowerOilSmallBulkRecipe : RecipeFamily
    {
        public SunflowerOilSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SunflowerOilSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sunflower Oil Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 12f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SunflowerOilSmallBulkRecipe), start: 0.64f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sunflower Oil Small Bulk"), recipeType: typeof(SunflowerOilSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 4
    public partial class SunflowerOilLargeBulkRecipe : RecipeFamily
    {
        public SunflowerOilLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SunflowerOilSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sunflower Oil Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SunflowerSeedItem), 12f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SunflowerOilLargeBulkRecipe), start: 0.64f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sunflower Oil Large Bulk"), recipeType: typeof(SunflowerOilLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WaxBulkRecipe (Farmer/Milled/WaxBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]  // 4
    public partial class WaxSmallBulkRecipe : RecipeFamily
    {
        public WaxSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WaxSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wax Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeanPasteItem), 1f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParaffinItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WaxSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wax Small Bulk"), recipeType: typeof(WaxSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]  // 4
    public partial class WaxLargeBulkRecipe : RecipeFamily
    {
        public WaxLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WaxSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wax Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BeanPasteItem), 1f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParaffinItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier,typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WaxLargeBulkRecipe), start: 0.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wax Large Bulk"), recipeType: typeof(WaxLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for YeastBulkRecipe (Farmer/Milled/YeastBulk.cs).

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


    [RequiresSkill(typeof(MillingSkill), 6)]	// 4
    public partial class YeastSmallBulkRecipe : RecipeFamily
    {
        public YeastSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "YeastSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Yeast Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<YeastItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(YeastSmallBulkRecipe), start: 2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Yeast Small Bulk"), recipeType: typeof(YeastSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MillingSkill), 7)]	// 4
    public partial class YeastLargeBulkRecipe : RecipeFamily
    {
        public YeastLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "YeastSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Yeast Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SugarItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<YeastItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.LargeMultiplier, typeof(MillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(YeastLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Yeast Large Bulk"), recipeType: typeof(YeastLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
