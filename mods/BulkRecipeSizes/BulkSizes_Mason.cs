// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Mason recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AshlarBasaltBulkRecipe (Mason/AdvancedMasonry/AshlarBasaltBulk.cs).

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


    [RequiresSkill(typeof(AdvancedMasonrySkill), 3)]	// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Ashlar Basalt Bulk Item")]
    public partial class AshlarBasaltSmallBulkRecipe : RecipeFamily
    {
        public AshlarBasaltSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarBasaltSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Basalt Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 20f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarBasaltItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedBasaltItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarBasaltSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Basalt Small Bulk"), recipeType: typeof(AshlarBasaltSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedMasonrySkill), 5)]	// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Ashlar Basalt Bulk Item")]
    public partial class AshlarBasaltMediumBulkRecipe : RecipeFamily
    {
        public AshlarBasaltMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarBasaltMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Basalt Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarBasaltItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedBasaltItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarBasaltMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Basalt Medium Bulk"), recipeType: typeof(AshlarBasaltMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AshlarGneissBulkRecipe (Mason/AdvancedMasonry/AshlarGneissBulk.cs).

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


    [RequiresSkill(typeof(AdvancedMasonrySkill), 3)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "BulkAshlar Gneiss Bulk Item")]
    public partial class AshlarGneissSmallBulkRecipe : RecipeFamily
    {
        public AshlarGneissSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarGneissSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Gneiss Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GneissItem), 20f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),		// 20 x 25
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),		// 6 x 25
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),	// 1 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarGneissItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),	// 2 x 25 x 3 Boosted
                    new CraftingElement<CrushedGneissItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not e affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarGneissSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Gneiss Small Bulk"), recipeType: typeof(AshlarGneissSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedMasonrySkill), 5)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "BulkAshlar Gneiss Bulk Item")]
    public partial class AshlarGneissMediumBulkRecipe : RecipeFamily
    {
        public AshlarGneissMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarGneissMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Gneiss Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GneissItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),		// 20 x 25
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),		// 6 x 25
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),	// 1 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarGneissItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),	// 2 x 25 x 3 Boosted
                    new CraftingElement<CrushedGneissItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput), // Byproducts should not e affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarGneissMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Gneiss Medium Bulk"), recipeType: typeof(AshlarGneissMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AshlarGraniteBulkRecipe (Mason/AdvancedMasonry/AshlarGraniteBulk.cs).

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


    [RequiresSkill(typeof(AdvancedMasonrySkill), 3)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "BulkAshlar Granite Bulk Item")]
    public partial class AshlarGraniteSmallBulkRecipe : RecipeFamily
    {
        public AshlarGraniteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "kAshlarGraniteSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Granite Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 20f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarGraniteItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedGraniteItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarGraniteSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Granite Small Bulk"), recipeType: typeof(AshlarGraniteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedMasonrySkill), 5)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "BulkAshlar Granite Bulk Item")]
    public partial class AshlarGraniteMediumBulkRecipe : RecipeFamily
    {
        public AshlarGraniteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "kAshlarGraniteMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Granite Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarGraniteItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedGraniteItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarGraniteMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Granite Medium Bulk"), recipeType: typeof(AshlarGraniteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AshlarLimestoneBulkRecipe (Mason/AdvancedMasonry/AshlarLimestoneBulk.cs).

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


    [RequiresSkill(typeof(AdvancedMasonrySkill), 3)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Ashlar Limestone Bulk Item")]
    public partial class AshlarLimestoneSmallBulkRecipe : RecipeFamily
    {
        public AshlarLimestoneSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarLimestoneSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Limestone Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 20f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarLimestoneItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedLimestoneItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarLimestoneSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Limestone Small Bulk"), recipeType: typeof(AshlarLimestoneSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedMasonrySkill), 5)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Ashlar Limestone Bulk Item")]
    public partial class AshlarLimestoneMediumBulkRecipe : RecipeFamily
    {
        public AshlarLimestoneMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarLimestoneMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Limestone Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarLimestoneItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedLimestoneItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarLimestoneMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Limestone Medium Bulk"), recipeType: typeof(AshlarLimestoneMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AshlarSandstoneBulkRecipe (Mason/AdvancedMasonry/AshlarSandstoneBulk.cs).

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


    [RequiresSkill(typeof(AdvancedMasonrySkill), 3)]	// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "BulkAshlar Sandstone Bulk Item")]
    public partial class AshlarSandstoneSmallBulkRecipe : RecipeFamily
    {
        public AshlarSandstoneSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarSandstoneSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Sandstone Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 20f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarSandstoneItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedSandstoneItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarSandstoneSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Sandstone Small Bulk"), recipeType: typeof(AshlarSandstoneSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedMasonrySkill), 5)]	// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "BulkAshlar Sandstone Bulk Item")]
    public partial class AshlarSandstoneMediumBulkRecipe : RecipeFamily
    {
        public AshlarSandstoneMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarSandstoneMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Sandstone Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarSandstoneItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedSandstoneItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarSandstoneMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Sandstone Medium Bulk"), recipeType: typeof(AshlarSandstoneMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AshlarShaleBulkRecipe (Mason/AdvancedMasonry/AshlarShaleBulk.cs).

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


    [RequiresSkill(typeof(AdvancedMasonrySkill), 3)]	// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Ashlar Shale Bulk Item")]
    public partial class AshlarShaleSmallBulkRecipe : RecipeFamily
    {
        public AshlarShaleSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarShaleSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Shale Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 20f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarShaleItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedShaleItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarShaleSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Shale Small Bulk"), recipeType: typeof(AshlarShaleSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(AdvancedMasonrySkill), 5)]	// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Ashlar Shale Bulk Item")]
    public partial class AshlarShaleMediumBulkRecipe : RecipeFamily
    {
        public AshlarShaleMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AshlarShaleMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ashlar Shale Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 20f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(CementItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AshlarShaleItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedShaleItem>(typeof(AdvancedMasonrySkill), 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(AdvancedMasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AshlarShaleMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(AdvancedMasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ashlar Shale Medium Bulk"), recipeType: typeof(AshlarShaleMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AdvancedMasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FiberglassBulkRecipe (Mason/Glassworking/FiberglassBulk.cs).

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


    [RequiresSkill(typeof(GlassworkingSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Fiberglass Bulk Item")]
    public partial class FiberglassSmallBulkRecipe : RecipeFamily
    {
        public FiberglassSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Fiberglass SmallBulk",  //noloc
                displayName: Localizer.DoStr("Fiberglass Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(GlassItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FiberglassItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FiberglassSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fiberglass Small Bulk"), recipeType: typeof(FiberglassSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SpinMelterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GlassworkingSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Fiberglass Bulk Item")]
    public partial class FiberglassMediumBulkRecipe : RecipeFamily
    {
        public FiberglassMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Fiberglass MediumBulk",  //noloc
                displayName: Localizer.DoStr("Fiberglass Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(GlassItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FiberglassItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FiberglassMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fiberglass Medium Bulk"), recipeType: typeof(FiberglassMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SpinMelterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FramedGlassBulkRecipe (Mason/Glassworking/FramedGlassBulk.cs).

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


    [RequiresSkill(typeof(GlassworkingSkill), 7)]		// 5
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Framed Glass Bulk Item")]
    public partial class FramedGlassSmallBulkRecipe : RecipeFamily
    {
        public FramedGlassSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FramedGlassSmallBulk",  //noloc
                displayName: Localizer.DoStr("Framed Glass Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(SteelBarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FramedGlassItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FramedGlassSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Framed Glass Small Bulk"), recipeType: typeof(FramedGlassSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GlassworkingSkill), 7)]		// 5
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Framed Glass Bulk Item")]
    public partial class FramedGlassMediumBulkRecipe : RecipeFamily
    {
        public FramedGlassMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FramedGlassMediumBulk",  //noloc
                displayName: Localizer.DoStr("Framed Glass Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassItem), 5f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(SteelBarItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(EpoxyItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<FramedGlassItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FramedGlassMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Framed Glass Medium Bulk"), recipeType: typeof(FramedGlassMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LightBulbBulkRecipe (Mason/Glassworking/LightBulbBulk.cs).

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


    [RequiresSkill(typeof(GlassworkingSkill), 4)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Light Bulb Item Bulk")]
    public partial class LightBulbSmallBulkRecipe : RecipeFamily
    {
        public LightBulbSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LightBulbSmallBulk",  //noloc
                displayName: Localizer.DoStr("Light Bulb Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LightBulbItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LightBulbSmallBulkRecipe), start: 2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Light Bulb Small Bulk"), recipeType: typeof(LightBulbSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GlassworkingSkill), 6)]	// 2
    // [Ecopedia("Items", "Products", subPageName: "Light Bulb Item Bulk")]
    public partial class LightBulbMediumBulkRecipe : RecipeFamily
    {
        public LightBulbMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LightBulbMediumBulk",  //noloc
                displayName: Localizer.DoStr("Light Bulb Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(CopperWiringItem), 6f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LightBulbItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LightBulbMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Light Bulb Medium Bulk"), recipeType: typeof(LightBulbMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for QuicklimeGlassBulkRecipe (Mason/Glassworking/QuicklimeGlassBulk.cs).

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


    [RequiresSkill(typeof(GlassworkingSkill), 6)]		// 4
    public partial class QuicklimeGlassSmallBulkRecipe : RecipeFamily
    {
        public QuicklimeGlassSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "QuicklimeGlassSmallBulk",  //noloc
                displayName: Localizer.DoStr("Quicklime Glass Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GlassItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.SmallMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(QuicklimeGlassSmallBulkRecipe), start: 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Quicklime Glass Small Bulk"), recipeType: typeof(QuicklimeGlassSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(GlassworkingSkill), 7)]		// 4
    public partial class QuicklimeGlassMediumBulkRecipe : RecipeFamily
    {
        public QuicklimeGlassMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "QuicklimeGlassMediumBulk",  //noloc
                displayName: Localizer.DoStr("Quicklime Glass Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 3f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GlassItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(GlassworkingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(QuicklimeGlassMediumBulkRecipe), start: 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(GlassworkingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Quicklime Glass Medium Bulk"), recipeType: typeof(QuicklimeGlassMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BakedMortarBulkRecipe (Mason/Masonry/BakedMortarBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 3)]  // 1
    public partial class BakedMortarSmallBulkRecipe : RecipeFamily
    {
        public BakedMortarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedMortarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Baked Mortar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodPulpItem), 5f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedMortarSmallBulkRecipe), start: 0.1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Mortar Small Bulk"), recipeType: typeof(BakedMortarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 1
    public partial class BakedMortarLargeBulkRecipe : RecipeFamily
    {
        public BakedMortarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BakedMortarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Baked Mortar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodPulpItem), 5f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BakedMortarLargeBulkRecipe), start: 0.1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Baked Mortar Large Bulk"), recipeType: typeof(BakedMortarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CementBulkRecipe (Mason/Masonry/CementBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]	// 4
    // [Ecopedia("Items", "Products", subPageName: "Cement Item")]
    public partial class CementSmallBulkRecipe : RecipeFamily
    {
        public CementSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CementSmallBulk",  //noloc
                displayName: Localizer.DoStr("Cement Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(QuicklimeItem), 2.5f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(ClayItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CementItem>(2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CementSmallBulkRecipe), start: 1.6f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cement Small Bulk"), recipeType: typeof(CementSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]	// 4
    // [Ecopedia("Items", "Products", subPageName: "Cement Item")]
    public partial class CementMediumBulkRecipe : RecipeFamily
    {
        public CementMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CementMediumBulk",  //noloc
                displayName: Localizer.DoStr("Cement Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(QuicklimeItem), 2.5f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(ClayItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CementItem>(2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CementMediumBulkRecipe), start: 1.6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Cement Medium Bulk"), recipeType: typeof(CementMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CharredMortarBulkRecipe (Mason/Masonry/CharredMortarBulk.cs).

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


    [RequiresSkill(typeof(SelfImprovementSkill), 5)]	// 0
    public partial class CharredMortarMediumBulkRecipe : RecipeFamily
    {
        public CharredMortarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredMortarTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Charred Mortar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("NaturalFiber", 5f*BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.MediumMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(0.16f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Mortar Medium Bulk"), recipeType: typeof(CharredMortarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(SelfImprovementSkill), 7)]	// 0
    public partial class CharredMortarLargeBulkRecipe : RecipeFamily
    {
        public CharredMortarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CharredMortarTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Charred Mortar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("NaturalFiber", 5f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.LargeMultiplier);
            this.CraftMinutes = CreateCraftTimeValue(0.16f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft);
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Charred Mortar Large Bulk"), recipeType: typeof(CharredMortarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CampfireObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for FiberReinforcedConcreteBulkRecipe (Mason/Masonry/FiberReinforcedConcreteBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 4
    public partial class FiberReinforcedConcreteSmallBulkRecipe : RecipeFamily
    {
        public FiberReinforcedConcreteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FiberReinforcedConcreteSmallBulk",  //noloc
                displayName: Localizer.DoStr("Fiber Reinforced Concrete Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiberglassItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(MasonrySkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.SmallMultiplier,typeof(MasonrySkill)),
                    new IngredientElement(typeof(CementItem), 1f*BulkRecipeSizes.SmallMultiplier,typeof(MasonrySkill)),
                    new IngredientElement("CrushedRock", 10f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ReinforcedConcreteItem>(5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier,typeof(MasonrySkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FiberReinforcedConcreteSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fiber Reinforced Concrete Small Bulk"), recipeType: typeof(FiberReinforcedConcreteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 4
    public partial class FiberReinforcedConcreteMediumBulkRecipe : RecipeFamily
    {
        public FiberReinforcedConcreteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "FiberReinforcedConcreteMediumBulk",  //noloc
                displayName: Localizer.DoStr("Fiber Reinforced Concrete Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FiberglassItem), 2f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill)),
                    new IngredientElement(typeof(CementItem), 1f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill)),
                    new IngredientElement("CrushedRock", 10f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ReinforcedConcreteItem>(5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill));
            this.RequiresTalentUnlock = true;
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(FiberReinforcedConcreteMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Fiber Reinforced Concrete Medium Bulk"), recipeType: typeof(FiberReinforcedConcreteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MasonryMortarBulkRecipe (Mason/Masonry/MasonryMortarBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 3)]	// 1
    public partial class MasonryMortarSmallBulkRecipe : RecipeFamily
    {
        public MasonryMortarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MasonryMortarSmallBulk",  //noloc
                displayName: Localizer.DoStr("Masonry Mortar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MasonryMortarSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Masonry Mortar Small Bulk"), recipeType: typeof(MasonryMortarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 5)]	// 1
    public partial class MasonryMortarMediumBulkRecipe : RecipeFamily
    {
        public MasonryMortarMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MasonryMortarMediumBulk",  //noloc
                displayName: Localizer.DoStr("Masonry Mortar Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(3f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MasonryMortarMediumBulkRecipe), start: 0.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Masonry Mortar Medium Bulk"), recipeType: typeof(MasonryMortarMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MillStoneBulkRecipe (Mason/Masonry/MillStoneBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Mill Stone Tiny Bulk Item")]
    public partial class MillStoneMediumBulkRecipe : RecipeFamily
    {
        public MillStoneMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MillStoneTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Mill Stone Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 5f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MillStoneItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MillStoneMediumBulkRecipe), start: 0.4f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mill Stone Medium Bulk"), recipeType: typeof(MillStoneMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Mill Stone Tiny Bulk Item")]
    public partial class MillStoneLargeBulkRecipe : RecipeFamily
    {
        public MillStoneLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MillStoneTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mill Stone Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 5f*BulkRecipeSizes.LargeMultiplier,typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MillStoneItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier,typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MillStoneLargeBulkRecipe), start: 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mill Stone Large Bulk"), recipeType: typeof(MillStoneLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MortaredStoneBulkRecipe (Mason/Masonry/MortaredStoneBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 3)]		// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Mortared Stone Bulk Item")]
    public partial class MortaredStoneSmallBulkRecipe : RecipeFamily
    {
        public MortaredStoneSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MortaredStoneSmallBulk",  //noloc
                displayName: Localizer.DoStr("Mortared Stone Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 4f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)), //noloc
                    new IngredientElement(typeof(MortarItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortaredStoneItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MortaredStoneSmallBulkRecipe), start: 0.16f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mortared Stone Small Bulk"), recipeType: typeof(MortaredStoneSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 5)]		// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Mortared Stone Bulk Item")]
    public partial class MortaredStoneMediumBulkRecipe : RecipeFamily
    {
        public MortaredStoneMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MortaredStoneMediumBulk",  //noloc
                displayName: Localizer.DoStr("Mortared Stone Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 4f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)), //noloc
                    new IngredientElement(typeof(MortarItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortaredStoneItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MortaredStoneMediumBulkRecipe), start: 0.16f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mortared Stone Medium Bulk"), recipeType: typeof(MortaredStoneMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for QuicklimeBulkRecipe (Mason/Masonry/QuicklimeBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Quicklime Bulk Item")]
    public partial class QuicklimeSmallBulkRecipe : RecipeFamily
    {
        public QuicklimeSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "QuicklimeSmallBulk",  //noloc
                displayName: Localizer.DoStr("Quicklime Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedLimestoneItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<QuicklimeItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(QuicklimeSmallBulkRecipe), start: 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Quicklime Small Bulk"), recipeType: typeof(QuicklimeSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Quicklime Bulk Item")]
    public partial class QuicklimeMediumBulkRecipe : RecipeFamily
    {
        public QuicklimeMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "QuicklimeMediumBulk",  //noloc
                displayName: Localizer.DoStr("Quicklime Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedLimestoneItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<QuicklimeItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(QuicklimeMediumBulkRecipe), start: 0.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Quicklime Medium Bulk"), recipeType: typeof(QuicklimeMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ReinforcedConcreteBulkRecipe (Mason/Masonry/ReinforcedConcreteBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 3)]	// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "Reinforced Concrete Item")]
    public partial class ReinforcedConcreteSmallBulkRecipe : RecipeFamily
    {
        public ReinforcedConcreteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ReinforcedConcreteSmallBulk",  //noloc
                displayName: Localizer.DoStr("Reinforced Concrete Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CementItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                    new IngredientElement("CrushedRock", 10f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ReinforcedConcreteItem>(5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ReinforcedConcreteSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Reinforced Concrete Small Bulk"), recipeType: typeof(ReinforcedConcreteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 5)]	// 1
    [Ecopedia("Blocks", "Building Materials", subPageName: "Reinforced Concrete Item")]
    public partial class ReinforcedConcreteMediumBulkRecipe : RecipeFamily
    {
        public ReinforcedConcreteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ReinforcedConcreteMediumBulk",  //noloc
                displayName: Localizer.DoStr("Reinforced Concrete Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CementItem), 1f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(RebarItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                    new IngredientElement("CrushedRock", 10f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ReinforcedConcreteItem>(5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ReinforcedConcreteMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Reinforced Concrete Medium Bulk"), recipeType: typeof(ReinforcedConcreteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RiceMortarBulkRecipe (Mason/Masonry/RiceMortarBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 3)]  // 1
    public partial class RiceMortarSmallBulkRecipe : RecipeFamily
    {
        public RiceMortarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RiceMortarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Rice Mortar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RiceMortarSmallBulkRecipe), start: 0.1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rice Mortar Small Bulk"), recipeType: typeof(RiceMortarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 1
    public partial class RiceMortarLargeBulkRecipe : RecipeFamily
    {
        public RiceMortarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RiceMortarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Rice Mortar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RiceItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RiceMortarLargeBulkRecipe), start: 0.1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Rice Mortar Large Bulk"), recipeType: typeof(RiceMortarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallRoughBasaltPotBulkRecipe (Mason/Masonry/SmallRoughBasaltPotBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 3
    public partial class SmallRoughBasaltPotMediumBulkRecipe : RecipeFamily
    {
        public SmallRoughBasaltPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallRoughBasaltPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Rough Basalt Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallRoughBasaltPotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallRoughBasaltPotMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Rough Basalt Pot Medium Bulk"), recipeType: typeof(SmallRoughBasaltPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 3
    public partial class SmallRoughBasaltPotLargeBulkRecipe : RecipeFamily
    {
        public SmallRoughBasaltPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallRoughBasaltPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Rough Basalt Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallRoughBasaltPotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallRoughBasaltPotLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Rough Basalt Pot Large Bulk"), recipeType: typeof(SmallRoughBasaltPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallRoughLimestonePotBulkRecipe (Mason/Masonry/SmallRoughLimestonePotBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 3
    public partial class SmallRoughLimestonePotMediumBulkRecipe : RecipeFamily
    {
        public SmallRoughLimestonePotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallRoughLimestonePotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Rough Limestone Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallRoughLimestonePotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallRoughLimestonePotMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Rough Limestone Pot Medium Bulk"), recipeType: typeof(SmallRoughLimestonePotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 3
    public partial class SmallRoughLimestonePotLargeBulkRecipe : RecipeFamily
    {
        public SmallRoughLimestonePotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallRoughLimestonePotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Rough Limestone Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallRoughLimestonePotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallRoughLimestonePotLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Rough Limestone Pot Large Bulk"), recipeType: typeof(SmallRoughLimestonePotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallRoundLimestonePotBulkRecipe (Mason/Masonry/SmallRoundLimestonePotBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 3
    public partial class SmallRoundLimestonePotMediumBulkRecipe : RecipeFamily
    {
        public SmallRoundLimestonePotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallRoundLimestonePotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Round Limestone Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallRoundLimestonePotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallRoundLimestonePotMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Round Limestone Pot Medium Bulk"), recipeType: typeof(SmallRoundLimestonePotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 3
    public partial class SmallRoundLimestonePotLargeBulkRecipe : RecipeFamily
    {
        public SmallRoundLimestonePotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallRoundLimestonePotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Round Limestone Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallRoundLimestonePotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallRoundLimestonePotLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Round Limestone Pot Large Bulk"), recipeType: typeof(SmallRoundLimestonePotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallSquareBasaltPotBulkRecipe (Mason/Masonry/SmallSquareBasaltPotBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 3
    public partial class SmallSquareBasaltPotMediumBulkRecipe : RecipeFamily
    {
        public SmallSquareBasaltPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSquareBasaltPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Square Basalt Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSquareBasaltPotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSquareBasaltPotMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Square Basalt Pot Medium Bulk"), recipeType: typeof(SmallSquareBasaltPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 3
    public partial class SmallSquareBasaltPotLargeBulkRecipe : RecipeFamily
    {
        public SmallSquareBasaltPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSquareBasaltPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Square Basalt Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSquareBasaltPotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSquareBasaltPotLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Square Basalt Pot Large Bulk"), recipeType: typeof(SmallSquareBasaltPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallSquareLimestonePotBulkRecipe (Mason/Masonry/SmallSquareLimestonePotBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 3
    public partial class SmallSquareLimestonePotMediumBulkRecipe : RecipeFamily
    {
        public SmallSquareLimestonePotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSquareLimestonePotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Square Limestone Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 4f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSquareLimestonePotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSquareLimestonePotMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Square Limestone Pot Medium Bulk"), recipeType: typeof(SmallSquareLimestonePotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 3
    public partial class SmallSquareLimestonePotLargeBulkRecipe : RecipeFamily
    {
        public SmallSquareLimestonePotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSquareLimestonePotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Square Limestone Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSquareLimestonePotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSquareLimestonePotLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Square Limestone Pot Large Bulk"), recipeType: typeof(SmallSquareLimestonePotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SulfurcreteBulkRecipe (Mason/Masonry/SulferCreteBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 4
    public partial class SulfurcreteSmallBulkRecipe : RecipeFamily
    {
        public SulfurcreteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SulfurcreteSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sulfurcrete Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RebarItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                    new IngredientElement("CrushedRock", 10,typeof(MasonrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ReinforcedConcreteItem>(5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SulfurcreteSmallBulkRecipe), start: 0.64f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sulfurcrete Small Bulk"), recipeType: typeof(SulfurcreteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 4
    public partial class SulfurcreteMediumBulkRecipe : RecipeFamily
    {
        public SulfurcreteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SulfurcreteMediumBulk",  //noloc
                displayName: Localizer.DoStr("Sulfurcrete Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(RebarItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(SandItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                    new IngredientElement("CrushedRock", 10,typeof(MasonrySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ReinforcedConcreteItem>(5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SulfurcreteMediumBulkRecipe), start: 0.64f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sulfurcrete Medium Bulk"), recipeType: typeof(SulfurcreteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(CementKilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for TallLimestonePotBulkRecipe (Mason/Masonry/TallLimestonePotBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 6)]  // 3
    public partial class TallLimestonePotMediumBulkRecipe : RecipeFamily
    {
        public TallLimestonePotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TallLimestonePotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Tall Limestone Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 12f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TallLimestonePotItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.MediumMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TallLimestonePotMediumBulkRecipe), start: 2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tall Limestone Pot Medium Bulk"), recipeType: typeof(TallLimestonePotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 3
    public partial class TallLimestonePotLargeBulkRecipe : RecipeFamily
    {
        public TallLimestonePotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "TallLimestonePotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Tall Limestone Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 12f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<TallLimestonePotItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(TallLimestonePotLargeBulkRecipe), start: 2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Tall Limestone Pot Large Bulk"), recipeType: typeof(TallLimestonePotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WheatMortarBulkRecipe (Mason/Masonry/WheatMortarBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 3)]  // 1
    public partial class WheatMortarSmallBulkRecipe : RecipeFamily
    {
        public WheatMortarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WheatMortarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wheat Mortar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(3f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.SmallMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WheatMortarSmallBulkRecipe), start: 0.1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wheat Mortar Small Bulk"), recipeType: typeof(WheatMortarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 1
    public partial class WheatMortarLargeBulkRecipe : RecipeFamily
    {
        public WheatMortarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WheatMortarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Wheat Mortar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WheatItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MortarItem>(3f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25f*BulkRecipeSizes.LargeMultiplier, typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WheatMortarLargeBulkRecipe), start: 0.1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wheat Mortar Large Bulk"), recipeType: typeof(WheatMortarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BakeryOvenObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WhetstoneBulkRecipe (Mason/Masonry/WhetstoneBulk.cs).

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


    [RequiresSkill(typeof(MasonrySkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Whetstone Tiny Bulk Item")]
    public partial class WhetstoneMediumBulkRecipe : RecipeFamily
    {
        public WhetstoneMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WhetstoneTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Whetstone Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 3f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WhetstoneItem>(1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f*BulkRecipeSizes.MediumMultiplier,typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WhetstoneMediumBulkRecipe), start: 0.2f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Whetstone Medium Bulk"), recipeType: typeof(WhetstoneMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MasonrySkill), 7)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Whetstone Tiny Bulk Item")]
    public partial class WhetstoneLargeBulkRecipe : RecipeFamily
    {
        public WhetstoneLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WhetstoneTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Whetstone Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 3f*BulkRecipeSizes.LargeMultiplier,typeof(MasonrySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WhetstoneItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f*BulkRecipeSizes.LargeMultiplier,typeof(MasonrySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WhetstoneLargeBulkRecipe), start: 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MasonrySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Whetstone Large Bulk"), recipeType: typeof(WhetstoneLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MasonryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ConcentrateCopperLv2BulkRecipe (Mason/Mining/ConcentrateCopperLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 6)]		// 4
    public partial class ConcentrateCopperLv2SmallBulkRecipe : RecipeFamily
    {
        public ConcentrateCopperLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateCopperLv2SmallBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Copper Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedCopperOreItem), 7f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WetTailings), 1.25f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperConcentrateItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateCopperLv2SmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Copper Lv2 Small Bulk"), recipeType: typeof(ConcentrateCopperLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 4
    public partial class ConcentrateCopperLv2MediumBulkRecipe : RecipeFamily
    {
        public ConcentrateCopperLv2MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateCopperLv2MediumBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Copper Lv2 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedCopperOreItem), 7f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WetTailings), 1.25f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperConcentrateItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateCopperLv2MediumBulkRecipe), start: 0.8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Copper Lv2 Medium Bulk"), recipeType: typeof(ConcentrateCopperLv2MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ConcentrateDryIronBulkRecipe (Mason/Mining/ConcentrateDryIronBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]		// 2
    public partial class ConcentrateDryIronSmallBulkRecipe : RecipeFamily
    {
        public ConcentrateDryIronSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateDryIronSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Dry Iron Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 0.75f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateDryIronSmallBulkRecipe), start: 1.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Dry Iron Small Bulk"), recipeType: typeof(ConcentrateDryIronSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScreeningMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 2
    public partial class ConcentrateDryIronLargeBulkRecipe : RecipeFamily
    {
        public ConcentrateDryIronLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateDryIronSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Dry Iron Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 3f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 0.75f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateDryIronLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Dry Iron Large Bulk"), recipeType: typeof(ConcentrateDryIronLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScreeningMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ConcentrateDryIronLv2BulkRecipe (Mason/Mining/ConcentrateDryIronLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 7)]		// 6
    public partial class ConcentrateDryIronLv2SmallBulkRecipe : RecipeFamily
    {
        public ConcentrateDryIronLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateDryIronLv2SmallBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Dry Iron Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 5f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 0.75f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateDryIronLv2SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Dry Iron Lv2 Small Bulk"), recipeType: typeof(ConcentrateDryIronLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SensorBasedBeltSorterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 6
    public partial class ConcentrateDryIronLv2MediumBulkRecipe : RecipeFamily
    {
        public ConcentrateDryIronLv2MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateDryIronLv2MediumBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Dry Iron Lv2 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 5f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 0.75f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateDryIronLv2MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Dry Iron Lv2 Medium Bulk"), recipeType: typeof(ConcentrateDryIronLv2MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SensorBasedBeltSorterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ConcentrateGoldLv2BulkRecipe (Mason/Mining/ConcentrateGoldLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 6)]		// 4
    public partial class ConcentrateGoldLv2SmallBulkRecipe : RecipeFamily
    {
        public ConcentrateGoldLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateGoldLv2SmallBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Gold Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedGoldOreItem), 10f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WetTailings), 2.0f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldConcentrateItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateGoldLv2SmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Gold Lv2 Small Bulk"), recipeType: typeof(ConcentrateGoldLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 4
    public partial class ConcentrateGoldLv2MediumBulkRecipe : RecipeFamily
    {
        public ConcentrateGoldLv2MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateGoldLv2MediumBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Gold Lv2 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedGoldOreItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WetTailings), 2.0f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldConcentrateItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateGoldLv2MediumBulkRecipe), start: 0.8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Gold Lv2 Medium Bulk"), recipeType: typeof(ConcentrateGoldLv2MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ConcentrateIronLv2BulkRecipe (Mason/Mining/ConcentrateIronLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 6)]		// 4
    public partial class ConcentrateIronLv2SmallBulkRecipe : RecipeFamily
    {
        public ConcentrateIronLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateIronLv2SmallBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Iron Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 5f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WetTailings), 0.75f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateIronLv2SmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));	// 0.8 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Iron Lv2 Small Bulk"), recipeType: typeof(ConcentrateIronLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 4
    public partial class ConcentrateIronLv2MediumBulkRecipe : RecipeFamily
    {
        public ConcentrateIronLv2MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ConcentrateIronLv2MediumBulk",  //noloc
                displayName: Localizer.DoStr("Concentrate Iron Lv2 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 5f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WetTailings), 0.75f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ConcentrateIronLv2MediumBulkRecipe), start: 0.8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));	// 0.8 x 25
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Concentrate Iron Lv2 Medium Bulk"), recipeType: typeof(ConcentrateIronLv2MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CopperConcentrateBulkRecipe (Mason/Mining/CopperConcentrateBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Copper Concentrate Tiny Bulk Item")]
    public partial class CopperConcentrateMediumBulkRecipe : RecipeFamily
    {
        public CopperConcentrateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperConcentrateTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Copper Concentrate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedCopperOreItem), 7f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 2.25f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperConcentrateItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperConcentrateMediumBulkRecipe), start: 1.125f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Concentrate Medium Bulk"), recipeType: typeof(CopperConcentrateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Copper Concentrate Tiny Bulk Item")]
    public partial class CopperConcentrateLargeBulkRecipe : RecipeFamily
    {
        public CopperConcentrateLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CopperConcentrateTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Copper Concentrate Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedCopperOreItem), 7f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 2.25f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperConcentrateItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CopperConcentrateLargeBulkRecipe), start: 1.125f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Copper Concentrate Large Bulk"), recipeType: typeof(CopperConcentrateLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedBasaltBulkRecipe (Mason/Mining/CrushedBasaltBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]	//1
    [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Basalt Tiny Bulk Item")]
    public partial class CrushedBasaltMediumBulkRecipe : RecipeFamily
    {
        public CrushedBasaltMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedBasaltTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Basalt Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedBasaltItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedBasaltMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Basalt Medium Bulk"), recipeType: typeof(CrushedBasaltMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	//1
    [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Basalt Tiny Bulk Item")]
    public partial class CrushedBasaltLargeBulkRecipe : RecipeFamily
    {
        public CrushedBasaltLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedBasaltTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Basalt Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedBasaltItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedBasaltLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Basalt Large Bulk"), recipeType: typeof(CrushedBasaltLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedBasaltLv2BulkRecipe (Mason/Mining/CrushedBasaltLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]	// 1
    public partial class CrushedBasaltLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedBasaltLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedBasaltLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Basalt Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedBasaltItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedBasaltLv2SmallBulkRecipe), start: 3.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Basalt Lv2 Small Bulk"), recipeType: typeof(CrushedBasaltLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    public partial class CrushedBasaltLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedBasaltLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedBasaltLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Basalt Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedBasaltItem>(5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedBasaltLv2LargeBulkRecipe), start: 3.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Basalt Lv2 Large Bulk"), recipeType: typeof(CrushedBasaltLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedBasaltLv3BulkRecipe (Mason/Mining/CrushedBasaltLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]	// 2
    public partial class CrushedBasaltLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedBasaltLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedBasaltLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Basalt Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedBasaltItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedBasaltLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Basalt Lv3 Small Bulk"), recipeType: typeof(CrushedBasaltLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]	// 2
    public partial class CrushedBasaltLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedBasaltLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedBasaltLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Basalt Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BasaltItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedBasaltItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedBasaltLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Basalt Lv3 Medium Bulk"), recipeType: typeof(CrushedBasaltLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedCoalBulkRecipe (Mason/Mining/CrushedCoalBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Coal Small Bulk Item")]
    public partial class CrushedCoalMediumBulkRecipe : RecipeFamily
    {
        public CrushedCoalMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCoalTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Coal Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CoalItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(StoneRubble), 1.0f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCoalItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCoalMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Coal Medium Bulk"), recipeType: typeof(CrushedCoalMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Coal Small Bulk Item")]
    public partial class CrushedCoalLargeBulkRecipe : RecipeFamily
    {
        public CrushedCoalLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCoalTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Coal Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CoalItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(StoneRubble), 1.0f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCoalItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCoalLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Coal Large Bulk"), recipeType: typeof(CrushedCoalLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedCoalLv2BulkRecipe (Mason/Mining/CrushedCoalLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]	// 2
    public partial class CrushedCoalLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedCoalLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCoalLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Coal Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CoalItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCoalItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCoalLv2Recipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Coal Lv2 Small Bulk"), recipeType: typeof(CrushedCoalLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 2
    public partial class CrushedCoalLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedCoalLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCoalLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Coal Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CoalItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCoalItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCoalLv2Recipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Coal Lv2 Large Bulk"), recipeType: typeof(CrushedCoalLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedCoalLv3BulkRecipe (Mason/Mining/CrushedCoalLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 6)]		// 4
    public partial class CrushedCoalLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedCoalLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCoalLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Coal Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CoalItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCoalItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCoalLv3SmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Coal Lv3 Small Bulk"), recipeType: typeof(CrushedCoalLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 4
    public partial class CrushedCoalLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedCoalLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCoalLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Coal Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CoalItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCoalItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCoalLv3MediumBulkRecipe), start: 0.8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Coal Lv3 Medium Bulk"), recipeType: typeof(CrushedCoalLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedCopperLv2BulkRecipe (Mason/Mining/CrushedCopperLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]  // 1
    public partial class CrushedCopperLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedCopperLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCopperLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Copper Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperOreItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCopperOreItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCopperLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Copper Lv2 Small Bulk"), recipeType: typeof(CrushedCopperLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    public partial class CrushedCopperLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedCopperLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCopperLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Copper Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperOreItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCopperOreItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCopperLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Copper Lv2 Large Bulk"), recipeType: typeof(CrushedCopperLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedCopperLv3BulkRecipe (Mason/Mining/CrushedCopperLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]		// 2
    public partial class CrushedCopperLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedCopperLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCopperLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Copper Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperOreItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCopperOreItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCopperLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Copper Lv3 Small Bulk"), recipeType: typeof(CrushedCopperLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]		// 2
    public partial class CrushedCopperLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedCopperLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCopperLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Copper Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperOreItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCopperOreItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCopperLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Copper Lv3 Medium Bulk"), recipeType: typeof(CrushedCopperLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedCopperOreBulkRecipe (Mason/Mining/CrushedCopperOreBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]		// 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Copper Ore Small Bulk Item")]
    public partial class CrushedCopperOreMediumBulkRecipe : RecipeFamily
    {
        public CrushedCopperOreMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCopperOreTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Copper Ore Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperOreItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCopperOreItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCopperOreMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Copper Ore Medium Bulk"), recipeType: typeof(CrushedCopperOreMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Copper Ore Small Bulk Item")]
    public partial class CrushedCopperOreLargeBulkRecipe : RecipeFamily
    {
        public CrushedCopperOreLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedCopperOreTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Copper Ore Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperOreItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedCopperOreItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedCopperOreLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Copper Ore Large Bulk"), recipeType: typeof(CrushedCopperOreLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedGneissLv2BulkRecipe (Mason/Mining/CrushedGneissLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]		// 1
    public partial class CrushedGneissLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedGneissLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGneissLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gneiss Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GneissItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGneissItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGneissLv2SmallBulkRecipe), start: 1.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gneiss Lv2 Small Bulk"), recipeType: typeof(CrushedGneissLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 1
    public partial class CrushedGneissLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedGneissLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGneissLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gneiss Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GneissItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGneissItem>(5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGneissLv2LargeBulkRecipe), start: 1.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gneiss Lv2 Large Bulk"), recipeType: typeof(CrushedGneissLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedGneissLv3BulkRecipe (Mason/Mining/CrushedGneissLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]	// 2
    public partial class CrushedGneissLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedGneissLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGneissLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gneiss Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GneissItem), 20f *BulkRecipeSizes.SmallMultiplier, true),	// 20 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGneissItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGneissLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gneiss Lv3 Small Bulk"), recipeType: typeof(CrushedGneissLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]	// 2
    public partial class CrushedGneissLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedGneissLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGneissLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gneiss Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GneissItem), 20f *BulkRecipeSizes.MediumMultiplier, true),	// 20 x 25
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGneissItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGneissLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gneiss Lv3 Medium Bulk"), recipeType: typeof(CrushedGneissLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedGoldLv2BulkRecipe (Mason/Mining/CrushedGoldLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]		// 1
    public partial class CrushedGoldLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedGoldLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGoldLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gold Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldOreItem), 20f *BulkRecipeSizes.SmallMultiplier, true),	// 20 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGoldOreItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGoldLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gold Lv2 Small Bulk"), recipeType: typeof(CrushedGoldLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 1
    public partial class CrushedGoldLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedGoldLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGoldLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gold Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldOreItem), 20f *BulkRecipeSizes.LargeMultiplier, true),	// 20 x 10
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGoldOreItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGoldLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gold Lv2 Large Bulk"), recipeType: typeof(CrushedGoldLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedGoldOreBulkRecipe (Mason/Mining/CrushedGoldOreBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Gold Ore Small Bulk Item")]
    public partial class CrushedGoldOreMediumBulkRecipe : RecipeFamily
    {
        public CrushedGoldOreMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGoldOreTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gold Ore Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldOreItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGoldOreItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGoldOreMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gold Ore Medium Bulk"), recipeType: typeof(CrushedGoldOreMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Gold Ore Small Bulk Item")]
    public partial class CrushedGoldOreLargeBulkRecipe : RecipeFamily
    {
        public CrushedGoldOreLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGoldOreTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Gold Ore Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldOreItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGoldOreItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedGraniteItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGoldOreLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Gold Ore Large Bulk"), recipeType: typeof(CrushedGoldOreLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedGraniteBulkRecipe (Mason/Mining/CrushedGraniteBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]	//1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Granite Small Bulk Item")]
    public partial class CrushedGraniteMediumBulkRecipe : RecipeFamily
    {
        public CrushedGraniteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGraniteTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Granite Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGraniteItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGraniteMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Granite Medium Bulk"), recipeType: typeof(CrushedGraniteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	//1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Granite Small Bulk Item")]
    public partial class CrushedGraniteLargeBulkRecipe : RecipeFamily
    {
        public CrushedGraniteLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGraniteTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Granite Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGraniteItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGraniteLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Granite Large Bulk"), recipeType: typeof(CrushedGraniteLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedGraniteLv2BulkRecipe (Mason/Mining/CrushedGraniteLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]	// 1
    public partial class CrushedGraniteLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedGraniteLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGraniteLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Granite Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGraniteItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGraniteLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Granite Lv2 Small Bulk"), recipeType: typeof(CrushedGraniteLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    public partial class CrushedGraniteLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedGraniteLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGraniteLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Granite Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGraniteItem>(5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGraniteLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Granite Lv2 Large Bulk"), recipeType: typeof(CrushedGraniteLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedGraniteLv3BulkRecipe (Mason/Mining/CrushedGraniteLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]	// 2
    public partial class CrushedGraniteLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedGraniteLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGraniteLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Granite Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGraniteItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGraniteLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Granite Lv3 Small Bulk"), recipeType: typeof(CrushedGraniteLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]	// 2
    public partial class CrushedGraniteLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedGraniteLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedGraniteLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Granite Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GraniteItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedGraniteItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedGraniteLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Granite Lv3 Medium Bulk"), recipeType: typeof(CrushedGraniteLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedIronLv2BulkRecipe (Mason/Mining/CrushedIronLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]		// 1
    public partial class CrushedIronLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedIronLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedIronLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Iron Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOreItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedIronOreItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedSandstoneItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedIronLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Iron Lv2 Small Bulk"), recipeType: typeof(CrushedIronLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 1
    public partial class CrushedIronLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedIronLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedIronLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Iron Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOreItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedIronOreItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedSandstoneItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedIronLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Iron Lv2 Large Bulk"), recipeType: typeof(CrushedIronLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedIronLv3BulkRecipe (Mason/Mining/CrushedIronLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]		// 2
    public partial class CrushedIronLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedIronLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedIronLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Iron Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOreItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedIronOreItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedIronLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Iron Lv3 Small Bulk"), recipeType: typeof(CrushedIronLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]		// 2
    public partial class CrushedIronLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedIronLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedIronLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Iron Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOreItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedIronOreItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedIronLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Iron Lv3 Medium Bulk"), recipeType: typeof(CrushedIronLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedIronOreBulkRecipe (Mason/Mining/CrushedIronOreBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Iron Ore Small Bulk Item")]
    public partial class CrushedIronOreMediumBulkRecipe : RecipeFamily
    {
        public CrushedIronOreMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedIronOreTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Iron Ore Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOreItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedIronOreItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedSandstoneItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedIronOreMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Iron Ore Medium Bulk"), recipeType: typeof(CrushedIronOreMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Iron Ore Small Bulk Item")]
    public partial class CrushedIronOreLargeBulkRecipe : RecipeFamily
    {
        public CrushedIronOreLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedIronOreTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Iron Ore Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronOreItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedIronOreItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedSandstoneItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedIronOreLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Iron Ore Large Bulk"), recipeType: typeof(CrushedIronOreLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedLimestoneLv2BulkRecipe (Mason/Mining/CrushedLimestoneLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]		// 1
    public partial class CrushedLimestoneLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedLimestoneLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedLimestoneLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Limestone Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedLimestoneItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedLimestoneLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Limestone Lv2 Small Bulk"), recipeType: typeof(CrushedLimestoneLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 1
    public partial class CrushedLimestoneLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedLimestoneLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedLimestoneLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Limestone Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedLimestoneItem>(5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedLimestoneLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Limestone Lv2 Large Bulk"), recipeType: typeof(CrushedLimestoneLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedLimestoneLv3BulkRecipe (Mason/Mining/CrushedLimestoneLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]		// 2
    public partial class CrushedLimestoneLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedLimestoneLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedLimestoneLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Limestone Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedLimestoneItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedLimestoneLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Limestone Lv3 Small Bulk"), recipeType: typeof(CrushedLimestoneLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]		// 2
    public partial class CrushedLimestoneLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedLimestoneLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedLimestoneLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Limestone Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LimestoneItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedLimestoneItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedLimestoneLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Limestone Lv3 Medium Bulk"), recipeType: typeof(CrushedLimestoneLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSandstoneBulkRecipe (Mason/Mining/CrushedSandstoneBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]	// 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Sandstone Small Bulk Item")]
    public partial class CrushedSandstoneMediumBulkRecipe : RecipeFamily
    {
        public CrushedSandstoneMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSandstoneTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sandstone Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSandstoneItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSandstoneMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sandstone Medium Bulk"), recipeType: typeof(CrushedSandstoneMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Sandstone Small Bulk Item")]
    public partial class CrushedSandstoneLargeBulkRecipe : RecipeFamily
    {
        public CrushedSandstoneLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSandstoneTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sandstone Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSandstoneItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSandstoneLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sandstone Large Bulk"), recipeType: typeof(CrushedSandstoneLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSandstoneLv2BulkRecipe (Mason/Mining/CrushedSandstoneLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]	// 1
    public partial class CrushedSandstoneLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedSandstoneLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSandstoneLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sandstone Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSandstoneItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSandstoneLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sandstone Lv2 Small Bulk"), recipeType: typeof(CrushedSandstoneLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    public partial class CrushedSandstoneLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedSandstoneLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSandstoneLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sandstone Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSandstoneItem>(5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSandstoneLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sandstone Lv2 Large Bulk"), recipeType: typeof(CrushedSandstoneLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSandstoneLv3BulkRecipe (Mason/Mining/CrushedSandstoneLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]	// 2
    public partial class CrushedSandstoneLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedSandstoneLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSandstoneLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sandstone Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSandstoneItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSandstoneLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sandstone Lv3 Small Bulk"), recipeType: typeof(CrushedSandstoneLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]	// 2
    public partial class CrushedSandstoneLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedSandstoneLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSandstoneLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sandstone Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandstoneItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSandstoneItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSandstoneLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sandstone Lv3 Medium Bulk"), recipeType: typeof(CrushedSandstoneLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedShaleBulkRecipe (Mason/Mining/CrushedShaleBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]	// 1
    [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Shale Small Bulk Item")]
    public partial class CrushedShaleMediumBulkRecipe : RecipeFamily
    {
        public CrushedShaleMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedShaleTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Shale Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedShaleItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedShaleMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Shale Medium Bulk"), recipeType: typeof(CrushedShaleMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Shale Small Bulk Item")]
    public partial class CrushedShaleLargeBulkRecipe : RecipeFamily
    {
        public CrushedShaleLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedShaleTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Shale Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedShaleItem>(3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedShaleLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Shale Large Bulk"), recipeType: typeof(CrushedShaleLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedShaleLv2BulkRecipe (Mason/Mining/CrushedShaleLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]	// 1
    public partial class CrushedShaleLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedShaleLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedShaleLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Shale Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedShaleItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedShaleLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Shale Lv2 Small Bulk"), recipeType: typeof(CrushedShaleLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    public partial class CrushedShaleLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedShaleLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedShaleLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Shale Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedShaleItem>(5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedShaleLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Shale Lv2 Large Bulk"), recipeType: typeof(CrushedShaleLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedShaleLv3BulkRecipe (Mason/Mining/CrushedShaleLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]	// 2
    public partial class CrushedShaleLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedShaleLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedShaleLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Shale Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedShaleItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedShaleLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Shale Lv3 Small Bulk"), recipeType: typeof(CrushedShaleLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]	// 2
    public partial class CrushedShaleLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedShaleLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedShaleLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Shale Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ShaleItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedShaleItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedShaleLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Shale Lv3 Medium Bulk"), recipeType: typeof(CrushedShaleLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSlagLv2BulkRecipe (Mason/Mining/CrushedSlagLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]	// 1
    public partial class CrushedSlagLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedSlagLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSlagLv2SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Slag Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SlagItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSlagItem>(5f *BulkRecipeSizes.SmallMultiplier),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSlagLv2SmallBulkRecipe), start: 1.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Slag Lv2 Small Bulk"), recipeType: typeof(CrushedSlagLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    public partial class CrushedSlagLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedSlagLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSlagLv2LargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Slag Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SlagItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSlagItem>(5f *BulkRecipeSizes.LargeMultiplier),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSlagLv2LargeBulkRecipe), start: 1.4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Slag Lv2 Large Bulk"), recipeType: typeof(CrushedSlagLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSlagLv3BulkRecipe (Mason/Mining/CrushedSlagLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]	// 2
    public partial class CrushedSlagLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedSlagLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSlagLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Slag Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SlagItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSlagItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSlagLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Slag Lv3 Small Bulk"), recipeType: typeof(CrushedSlagLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]	// 2
    public partial class CrushedSlagLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedSlagLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSlagLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Slag Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SlagItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSlagItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSlagLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Slag Lv3 Medium Bulk"), recipeType: typeof(CrushedSlagLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedStoneRoadBulkRecipe (Mason/Mining/CrushedStoneRoadBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 6)]	// 4
    public partial class CrushedStoneRoadSmallBulkRecipe : RecipeFamily
    {
        public CrushedStoneRoadSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedStoneRoadSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Stone Road Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(StoneRoadItem), 3f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedStoneRoadSmallBulkRecipe), start: 0.25f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Stone Road Small Bulk"), recipeType: typeof(CrushedStoneRoadSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 4
    public partial class CrushedStoneRoadLargeBulkRecipe : RecipeFamily
    {
        public CrushedStoneRoadLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedStoneRoadSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Stone Road Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(StoneRoadItem), 3f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedStoneRoadLargeBulkRecipe), start: 0.25f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Stone Road Large Bulk"), recipeType: typeof(CrushedStoneRoadLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedStoneRoadLv2BulkRecipe (Mason/Mining/CrushedStoneRoadLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 7)]	// 6
    public partial class CrushedStoneRoadLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedStoneRoadLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedStoneRoadLv2SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Stone Road Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(StoneRoadItem), 5f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedStoneRoadLv2SmallBulkRecipe), start: 0.16f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Stone Road Lv2 Small Bulk"), recipeType: typeof(CrushedStoneRoadLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 6
    public partial class CrushedStoneRoadLv2MediumBulkRecipe : RecipeFamily
    {
        public CrushedStoneRoadLv2MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedStoneRoadLv2MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Stone Road Lv2 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(StoneRoadItem), 5f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedStoneRoadLv2MediumBulkRecipe), start: 0.16f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Stone Road Lv2 Medium Bulk"), recipeType: typeof(CrushedStoneRoadLv2MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSulfurBulkRecipe (Mason/Mining/CrushedSulfurBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Sulfur Tiny Bulk Item")]
    public partial class CrushedSulfurMediumBulkRecipe : RecipeFamily
    {
        public CrushedSulfurMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSulfurTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sulfur Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfurItem), 12f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSulfurItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSulfurMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sulfur Medium Bulk"), recipeType: typeof(CrushedSulfurMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    [Ecopedia("Blocks", "Processed Rock", subPageName: "Crushed Sulfur Tiny Bulk Item")]
    public partial class CrushedSulfurLargeBulkRecipe : RecipeFamily
    {
        public CrushedSulfurLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSulfurTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sulfur Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfurItem), 12f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSulfurItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSulfurLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sulfur Large Bulk"), recipeType: typeof(CrushedSulfurLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSulfurLv2BulkRecipe (Mason/Mining/CrushedSulfurLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]  // 1
    public partial class CrushedSulfurLv2SmallBulkRecipe : RecipeFamily
    {
        public CrushedSulfurLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSulfurLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sulfur Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfurItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSulfurItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSulfurLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sulfur Lv2 Small Bulk"), recipeType: typeof(CrushedSulfurLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    public partial class CrushedSulfurLv2LargeBulkRecipe : RecipeFamily
    {
        public CrushedSulfurLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSulfurLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sulfur Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfurItem), 20f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSulfurItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<CrushedMixedRockItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSulfurLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sulfur Lv2 Large Bulk"), recipeType: typeof(CrushedSulfurLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CrushedSulfurLv3BulkRecipe (Mason/Mining/CrushedSulfurLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]  // 2
    public partial class CrushedSulfurLv3SmallBulkRecipe : RecipeFamily
    {
        public CrushedSulfurLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSulfurLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sulfur Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfurItem), 20f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSulfurItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSulfurLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sulfur Lv3 Small Bulk"), recipeType: typeof(CrushedSulfurLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 6)]  // 2
    public partial class CrushedSulfurLv3MediumBulkRecipe : RecipeFamily
    {
        public CrushedSulfurLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CrushedSulfurLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Crushed Sulfur Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfurItem), 20f *BulkRecipeSizes.MediumMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedSulfurItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CrushedSulfurLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Crushed Sulfur Lv3 Medium Bulk"), recipeType: typeof(CrushedSulfurLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DynamiteBulkRecipe (Mason/Mining/DynamiteBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 6)]  // 3
    public partial class DynamiteMediumBulkRecipe : RecipeFamily
    {
        public DynamiteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DynamiteTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Dynamite Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BlackPowderItem), 4f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(PaperItem), 12f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DynamiteItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(300f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DynamiteMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dynamite Medium Bulk"), recipeType: typeof(DynamiteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 3
    public partial class DynamiteLargeBulkRecipe : RecipeFamily
    {
        public DynamiteLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DynamiteTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Dynamite Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BlackPowderItem), 4f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(PaperItem), 12f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DynamiteItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(300f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DynamiteLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dynamite Large Bulk"), recipeType: typeof(DynamiteLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GardenGravelBulkRecipe (Mason/Mining/GardenGravelBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Garden Gravel Tiny Bulk Item")]
    public partial class GardenGravelMediumBulkRecipe : RecipeFamily
    {
        public GardenGravelMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenGravelTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Garden Gravel Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 4f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenGravelItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelMediumBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Gravel Medium Bulk"), recipeType: typeof(GardenGravelMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Garden Gravel Tiny Bulk Item")]
    public partial class GardenGravelLargeBulkRecipe : RecipeFamily
    {
        public GardenGravelLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenGravelTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Garden Gravel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 4f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenGravelItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLargeBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Gravel Large Bulk"), recipeType: typeof(GardenGravelLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GardenGravelLv2BulkRecipe (Mason/Mining/GardenGravelL2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Garden Gravel Small Bulk Item")]
    public partial class GardenGravelLv2SmallBulkRecipe : RecipeFamily
    {
        public GardenGravelLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenGravelSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Garden Gravel Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 8f *BulkRecipeSizes.SmallMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenGravelItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv3BulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Gravel Lv2 Small Bulk"), recipeType: typeof(GardenGravelLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Garden Gravel Small Bulk Item")]
    public partial class GardenGravelLv2LargeBulkRecipe : RecipeFamily
    {
        public GardenGravelLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenGravelSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Garden Gravel Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 8f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenGravelItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv3BulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Gravel Lv2 Large Bulk"), recipeType: typeof(GardenGravelLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GardenGravelLv3BulkRecipe (Mason/Mining/GardenGravelL3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 3)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Garden Gravel Bulk Item")]
    public partial class GardenGravelLv3SmallBulkRecipe : RecipeFamily
    {
        public GardenGravelLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenGravelSmallBulk",  //noloc
                displayName: Localizer.DoStr("Garden Gravel Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 8f *BulkRecipeSizes.SmallMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenGravelItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv3SmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Gravel Lv3 Small Bulk"), recipeType: typeof(GardenGravelLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Garden Gravel Bulk Item")]
    public partial class GardenGravelLv3MediumBulkRecipe : RecipeFamily
    {
        public GardenGravelLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GardenGravelMediumBulk",  //noloc
                displayName: Localizer.DoStr("Garden Gravel Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 8f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GardenGravelItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv3MediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Garden Gravel Lv3 Medium Bulk"), recipeType: typeof(GardenGravelLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GoldConcentrateBulkRecipe (Mason/Mining/GoldConcentrateBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Gold Concentrate Tiny Bulk Item")]
    public partial class GoldConcentrateMediumBulkRecipe : RecipeFamily
    {
        public GoldConcentrateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldConcentrateTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Gold Concentrate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedGoldOreItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 3.0f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldConcentrateItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldConcentrateMediumBulkRecipe), start: 1.125f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Concentrate Medium Bulk"), recipeType: typeof(GoldConcentrateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Gold Concentrate Tiny Bulk Item")]
    public partial class GoldConcentrateLargeBulkRecipe : RecipeFamily
    {
        public GoldConcentrateLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldConcentrateTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Gold Concentrate Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedGoldOreItem), 10f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 3.0f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldConcentrateItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldConcentrateLargeBulkRecipe), start: 1.125f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Concentrate Large Bulk"), recipeType: typeof(GoldConcentrateLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IronConcentrateBulkRecipe (Mason/Mining/IronConcentrateBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Iron Concentrate Small Bulk Item")]
    public partial class IronConcentrateMediumBulkRecipe : RecipeFamily
    {
        public IronConcentrateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronConcentrateTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Iron Concentrate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 5f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronConcentrateMediumBulkRecipe), start: 1.125f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Concentrate Medium Bulk"), recipeType: typeof(IronConcentrateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Processed Rock", subPageName: "Iron Concentrate Small Bulk Item")]
    public partial class IronConcentrateLargeBulkRecipe : RecipeFamily
    {
        public IronConcentrateLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IronConcentrateTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Iron Concentrate Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CrushedIronOreItem), 5f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(Tailings), 1.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronConcentrateItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IronConcentrateLargeBulkRecipe), start: 1.125f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Iron Concentrate Large Bulk"), recipeType: typeof(IronConcentrateLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for MiningChargeBulkRecipe (Mason/Mining/MiningChargeBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 7)]  // 5
    public partial class MiningChargeMediumBulkRecipe : RecipeFamily
    {
        public MiningChargeMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MiningChargeTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Mining ChargeTiny Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DynamiteItem), 2f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(BlastingCapItem), 2f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(PlasticItem), 4f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(BasicCircuitItem), 1f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MiningChargeItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(300f *BulkRecipeSizes.MediumMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MiningChargeMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mining ChargeTiny Medium Bulk"), recipeType: typeof(MiningChargeMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]  // 5
    public partial class MiningChargeLargeBulkRecipe : RecipeFamily
    {
        public MiningChargeLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "MiningChargeTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Mining ChargeTiny Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DynamiteItem), 2f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(BlastingCapItem), 2f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(PlasticItem), 4f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                    new IngredientElement(typeof(BasicCircuitItem), 1f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<MiningChargeItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(300f *BulkRecipeSizes.LargeMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(MiningChargeLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Mining ChargeTiny Large Bulk"), recipeType: typeof(MiningChargeLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ElectricMachinistTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SandConcentrateBulkRecipe (Mason/Mining/SandConcentrateBulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 5)]	// 1
    public partial class SandConcentrateMediumBulkRecipe : RecipeFamily
    {
        public SandConcentrateMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SandConcentrateTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Sand Concentrate Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Silica", 2f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SandItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SandConcentrateMediumBulkRecipe), start: 0.7f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sand Concentrate Medium Bulk"), recipeType: typeof(SandConcentrateMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]	// 1
    public partial class SandConcentrateLargeBulkRecipe : RecipeFamily
    {
        public SandConcentrateLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SandConcentrateTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sand Concentrate Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Silica", 2f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SandItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SandConcentrateLargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sand Concentrate Large Bulk"), recipeType: typeof(SandConcentrateLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(RockerBoxObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SandConcentrateLv2BulkRecipe (Mason/Mining/SandConcentrateLv2Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 4)]		// 2
    public partial class SandConcentrateLv2SmallBulkRecipe : RecipeFamily
    {
        public SandConcentrateLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SandConcentrateLv2SmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sand Concentrate Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Silica", 4f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SandItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SandConcentrateLv2SmallBulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sand Concentrate Lv2 Small Bulk"), recipeType: typeof(SandConcentrateLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScreeningMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 2
    public partial class SandConcentrateLv2LargeBulkRecipe : RecipeFamily
    {
        public SandConcentrateLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SandConcentrateLv2SmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sand Concentrate Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Silica", 4f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SandItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.LargeMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SandConcentrateLv2LargeBulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sand Concentrate Lv2 Large Bulk"), recipeType: typeof(SandConcentrateLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ScreeningMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SandConcentrateLv3BulkRecipe (Mason/Mining/SandConcentrateLv3Bulk.cs).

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


    [RequiresSkill(typeof(MiningSkill), 7)]		// 6
    public partial class SandConcentrateLv3SmallBulkRecipe : RecipeFamily
    {
        public SandConcentrateLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SandConcentrateLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Sand Concentrate Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Silica", 6f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SandItem>(3f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.SmallMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SandConcentrateLv3SmallBulkRecipe), start: 0.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sand Concentrate Lv3 Small Bulk"), recipeType: typeof(SandConcentrateLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SensorBasedBeltSorterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(MiningSkill), 7)]		// 6
    public partial class SandConcentrateLv3MediumBulkRecipe : RecipeFamily
    {
        public SandConcentrateLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SandConcentrateLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Sand Concentrate Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Silica", 6f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SandItem>(3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(150f *BulkRecipeSizes.MediumMultiplier, typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SandConcentrateLv3MediumBulkRecipe), start: 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sand Concentrate Lv3 Medium Bulk"), recipeType: typeof(SandConcentrateLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SensorBasedBeltSorterObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ZenGardenBulkRecipe (Mason/Mining/ZenGardenBulk.cs).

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


	// Zen Garder Settings


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    [ForceCreateView]
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Zen Garden Tint Bulk Item")]
    public partial class ZenGardenMediumBulkRecipe : RecipeFamily
    {
        public ZenGardenMediumBulkRecipe()
        {
            var recipe = new Recipe();
			//this.Init(
			recipe.Init(
                name: "ZenGardenMediumBulk",  //noloc
                displayName: Localizer.DoStr("Zen Garden Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 4f *BulkRecipeSizes.MediumMultiplier*ZGSettings.ZGTMultiplier,typeof(MiningSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
																																				 
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ZenGardenItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput*ZGSettings.ZGTMultiplier)  // 2 x 10 x 1.5 = 30   250/30 = 8.33333333
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier*ZGSettings.ZGTMultiplier; // 0.5 x 10
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier*ZGSettings.ZGTMultiplier,typeof(MiningSkill));  // 50 x 10
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelBulkRecipe), start: 1.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft*ZGSettings.ZGTMultiplier, skillType: typeof(MiningSkill));  // 2 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Zen Garden Medium Bulk"), recipeType: typeof(ZenGardenMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    [ForceCreateView]
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Zen Garden Tint Bulk Item")]
    public partial class ZenGardenLargeBulkRecipe : RecipeFamily
    {
        public ZenGardenLargeBulkRecipe()
        {
            var recipe = new Recipe();
			//this.Init(
			recipe.Init(
                name: "ZenGardenLargeBulk",  //noloc
                displayName: Localizer.DoStr("Zen Garden Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 4f *BulkRecipeSizes.LargeMultiplier*ZGSettings.ZGTMultiplier,typeof(MiningSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
																																				 
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ZenGardenItem>(2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput*ZGSettings.ZGTMultiplier)  // 2 x 10 x 1.5 = 30   250/30 = 8.33333333
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier*ZGSettings.ZGTMultiplier; // 0.5 x 10
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier*ZGSettings.ZGTMultiplier,typeof(MiningSkill));  // 50 x 10
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelBulkRecipe), start: 1.2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft*ZGSettings.ZGTMultiplier, skillType: typeof(MiningSkill));  // 2 x 10
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Zen Garden Large Bulk"), recipeType: typeof(ZenGardenLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(ArrastraObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ZenGardenLv2BulkRecipe (Mason/Mining/ZenGardenLv2Bulk.cs).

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


	// Zen Garden Stamp Mill Bulk


    [RequiresSkill(typeof(MiningSkill), 3)]  // 1
    [ForceCreateView]
    [Ecopedia("Blocks", "Building Materials", subPageName: "Zen Garden Small Bulk Item")]
    public partial class ZenGardenLv2SmallBulkRecipe : RecipeFamily
    {
        public ZenGardenLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            // this.Init(
			recipe.Init(
                name: "ZenGardenLv2SmallBulk",  //noloc
                displayName: Localizer.DoStr("Zen Garden Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 7f *BulkRecipeSizes.SmallMultiplier*ZGSettings.ZGSMultiplier,typeof(MiningSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ZenGardenItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput*ZGSettings.ZGSMultiplier)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier*ZGSettings.ZGSMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.SmallMultiplier*ZGSettings.ZGSMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv2BulkRecipe), start: 0.7f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft*ZGSettings.ZGSMultiplier, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Zen Garden Lv2 Small Bulk"), recipeType: typeof(ZenGardenLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}


    [RequiresSkill(typeof(MiningSkill), 7)]  // 1
    [ForceCreateView]
    [Ecopedia("Blocks", "Building Materials", subPageName: "Zen Garden Small Bulk Item")]
    public partial class ZenGardenLv2LargeBulkRecipe : RecipeFamily
    {
        public ZenGardenLv2LargeBulkRecipe()
        {
            var recipe = new Recipe();
            // this.Init(
			recipe.Init(
                name: "ZenGardenLv2LargeBulk",  //noloc
                displayName: Localizer.DoStr("Zen Garden Lv2 Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 7f *BulkRecipeSizes.LargeMultiplier*ZGSettings.ZGSMultiplier,typeof(MiningSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ZenGardenItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput*ZGSettings.ZGSMultiplier)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier*ZGSettings.ZGSMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(70f *BulkRecipeSizes.LargeMultiplier*ZGSettings.ZGSMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv2BulkRecipe), start: 0.7f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft*ZGSettings.ZGSMultiplier, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Zen Garden Lv2 Large Bulk"), recipeType: typeof(ZenGardenLv2LargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(StampMillObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ZenGardenLv3BulkRecipe (Mason/Mining/ZenGardenLv3Bulk.cs).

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


	// Zen Garden Jaw Crusher Bulk


    [RequiresSkill(typeof(MiningSkill), 3)]  // 1
    [ForceCreateView]
    [Ecopedia("Blocks", "Building Materials", subPageName: "Zen Garden Bulk Item")]
    public partial class ZenGardenLv3SmallBulkRecipe : RecipeFamily
    {
        public ZenGardenLv3SmallBulkRecipe()
        {
            var recipe = new Recipe();
            // this.Init(
			recipe.Init(
                name: "ZenGardenLv3SmallBulk",  //noloc
                displayName: Localizer.DoStr("Zen Garden Lv3 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 7f *BulkRecipeSizes.SmallMultiplier*ZGSettings.ZGBMultiplier,typeof(MiningSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ZenGardenItem>(5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput*ZGSettings.ZGBMultiplier)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier*ZGSettings.ZGBMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.SmallMultiplier*ZGSettings.ZGBMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv3BulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft*ZGSettings.ZGBMultiplier, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Zen Garden Lv3 Small Bulk"), recipeType: typeof(ZenGardenLv3SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}


    [RequiresSkill(typeof(MiningSkill), 5)]  // 1
    [ForceCreateView]
    [Ecopedia("Blocks", "Building Materials", subPageName: "Zen Garden Bulk Item")]
    public partial class ZenGardenLv3MediumBulkRecipe : RecipeFamily
    {
        public ZenGardenLv3MediumBulkRecipe()
        {
            var recipe = new Recipe();
            // this.Init(
			recipe.Init(
                name: "ZenGardenLv3MediumBulk",  //noloc
                displayName: Localizer.DoStr("Zen Garden Lv3 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement("Rock", 7f *BulkRecipeSizes.MediumMultiplier*ZGSettings.ZGBMultiplier,typeof(MiningSkill)), //noloc
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ZenGardenItem>(5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput*ZGSettings.ZGBMultiplier)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier*ZGSettings.ZGBMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90f *BulkRecipeSizes.MediumMultiplier*ZGSettings.ZGBMultiplier,typeof(MiningSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GardenGravelLv3BulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft*ZGSettings.ZGBMultiplier, skillType: typeof(MiningSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Zen Garden Lv3 Medium Bulk"), recipeType: typeof(ZenGardenLv3MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(JawCrusherObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
	}
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BrickBulkRecipe (Mason/Pottery/BrickBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 3)]	// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Brick Bulk Item")]
    public partial class BrickSmallBulkRecipe : RecipeFamily
    {
        public BrickSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BrickSmallBulk",  //noloc
                displayName: Localizer.DoStr("Brick Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WetBrickItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(MortarItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BrickItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BrickSmallBulkRecipe), start: 0.32f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Brick Small Bulk"), recipeType: typeof(BrickSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 5)]	// 1
    // [Ecopedia("Blocks", "Building Materials", subPageName: "Brick Bulk Item")]
    public partial class BrickMediumBulkRecipe : RecipeFamily
    {
        public BrickMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BrickMediumBulk",  //noloc
                displayName: Localizer.DoStr("Brick Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WetBrickItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(MortarItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BrickItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(15f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BrickMediumBulkRecipe), start: 0.32f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Brick Medium Bulk"), recipeType: typeof(BrickMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CeramicMoldBulkRecipe (Mason/Pottery/CeramicMoldBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Ceramic Mold Bulk Item")]
    public partial class CeramicMoldSmallBulkRecipe : RecipeFamily
    {
        public CeramicMoldSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicMoldSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Mold Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(SandItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement("Silica", 1f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicMoldItem>(8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(200f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicMoldSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Mold Small Bulk"), recipeType: typeof(CeramicMoldSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Ceramic Mold Bulk Item")]
    public partial class CeramicMoldMediumBulkRecipe : RecipeFamily
    {
        public CeramicMoldMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicMoldMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Mold Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(SandItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement("Silica", 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicMoldItem>(8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(200f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicMoldMediumBulkRecipe), start: 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Mold Medium Bulk"), recipeType: typeof(CeramicMoldMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CeramicTeaCupBulkRecipe (Mason/Pottery/CeramicTeaCup.cs).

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


    [RequiresSkill(typeof(PotterySkill), 7)]  // 4
    public partial class CeramicTeaCupMediumBulkRecipe : RecipeFamily
    {
        public CeramicTeaCupMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicTeaCupTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Tea Cup Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 5f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WhitePowderItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(BluePowderItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicTeaCupItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicTeaCupMediumBulkRecipe), start: 3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Tea Cup Medium Bulk"), recipeType: typeof(CeramicTeaCupMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 4
    public partial class CeramicTeaCupLargeBulkRecipe : RecipeFamily
    {
        public CeramicTeaCupLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicTeaCupTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Tea Cup Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 5f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WhitePowderItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(BluePowderItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicTeaCupItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(30f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicTeaCupLargeBulkRecipe), start: 3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Tea Cup Large Bulk"), recipeType: typeof(CeramicTeaCupLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CeramicTeaPotBulkRecipe (Mason/Pottery/CeramicTeaPot.cs).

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


    [RequiresSkill(typeof(PotterySkill), 7)]  // 4
    public partial class CeramicTeaPotMediumBulkRecipe : RecipeFamily
    {
        public CeramicTeaPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicTeaPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Tea Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 10f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WhitePowderItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(BluePowderItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicTeaPotItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicTeaPotMediumBulkRecipe), start: 3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Tea Pot Medium Bulk"), recipeType: typeof(CeramicTeaPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 4
    public partial class CeramicTeaPotLargeBulkRecipe : RecipeFamily
    {
        public CeramicTeaPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicTeaPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Tea Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 10f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WhitePowderItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(BluePowderItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicTeaPotItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicTeaPotLargeBulkRecipe), start: 3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Tea Pot Large Bulk"), recipeType: typeof(CeramicTeaPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CeramicTrayBulkRecipe (Mason/Pottery/CeramicTray.cs).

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


    [RequiresSkill(typeof(PotterySkill), 7)]  // 4
    public partial class CeramicTrayMediumBulkRecipe : RecipeFamily
    {
        public CeramicTrayMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicTrayTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Tray Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 5f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WhitePowderItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(BluePowderItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicTrayItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicTrayMediumBulkRecipe), start: 3f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Tray Medium Bulk"), recipeType: typeof(CeramicTrayMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 4
    public partial class CeramicTrayLargeBulkRecipe : RecipeFamily
    {
        public CeramicTrayLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CeramicTrayTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Ceramic Tray Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 5f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WhitePowderItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(BluePowderItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CeramicTrayItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CeramicTrayLargeBulkRecipe), start: 3f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ceramic Tray Large Bulk"), recipeType: typeof(CeramicTrayLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(KilnObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for HangingBasketBulkRecipe (Mason/Pottery/HangingBasketBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 6)]  // 3
    public partial class HangingBasketMediumBulkRecipe : RecipeFamily
    {
        public HangingBasketMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HangingBasketTinyMediumBulk",
                displayName: Localizer.DoStr("Hanging Basket Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HangingBasketItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HangingBasketMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hanging Basket Medium Bulk"), recipeType: typeof(HangingBasketMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 3
    public partial class HangingBasketLargeBulkRecipe : RecipeFamily
    {
        public HangingBasketLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "HangingBasketTinyLargeBulk",
                displayName: Localizer.DoStr("Hanging Basket Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<HangingBasketItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(HangingBasketLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Hanging Basket Large Bulk"), recipeType: typeof(HangingBasketLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PlanterPotRoundBulkRecipe (Mason/Pottery/PlanterPotRoundBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 6)]  // 3
    public partial class PlanterPotRoundMediumBulkRecipe : RecipeFamily
    {
        public PlanterPotRoundMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlanterPotRoundTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Round Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlanterPotRoundItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlanterPotRoundMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Round Pot Medium Bulk"), recipeType: typeof(PlanterPotRoundMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 3
    public partial class PlanterPotRoundLargeBulkRecipe : RecipeFamily
    {
        public PlanterPotRoundLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlanterPotRoundTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Round Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlanterPotRoundItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlanterPotRoundLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Round Pot Large Bulk"), recipeType: typeof(PlanterPotRoundLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PlanterPotSquareBulkRecipe (Mason/Pottery/PlanterPotSquareBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 6)]  // 3
    public partial class PlanterPotSquareMediumBulkRecipe : RecipeFamily
    {
        public PlanterPotSquareMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlanterPotSquareTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Square Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlanterPotSquareItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlanterPotSquareMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Square Pot Medium Bulk"), recipeType: typeof(PlanterPotSquareMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 3
    public partial class PlanterPotSquareLargeBulkRecipe : RecipeFamily
    {
        public PlanterPotSquareLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlanterPotSquareTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Square Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlanterPotSquareItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlanterPotSquareLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Square Pot Large Bulk"), recipeType: typeof(PlanterPotSquareLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ShaleBrickBulkRecipe (Mason/Pottery/ShaleBrickBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 3)] // 1
    public partial class ShaleBrickSmallBulkRecipe : RecipeFamily
    {
        public ShaleBrickSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ShaleBrickSmallBulk",  //noloc
                displayName: Localizer.DoStr("Shale Brick Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 6f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(CrushedShaleItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(ClayItem), 12f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WoodenMoldItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WoodScrap), 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WetBrickItem>(8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(200f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ShaleBrickSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Shale Brick Small Bulk"), recipeType: typeof(ShaleBrickSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 5)] // 1
    public partial class ShaleBrickMediumBulkRecipe : RecipeFamily
    {
        public ShaleBrickMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ShaleBrickMediumBulk",  //noloc
                displayName: Localizer.DoStr("Shale Brick Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 6f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(CrushedShaleItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(ClayItem), 12f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WoodenMoldItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WoodScrap), 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WetBrickItem>(8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(200f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ShaleBrickMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Shale Brick Medium Bulk"), recipeType: typeof(ShaleBrickMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallClayPotBulkRecipe (Mason/Pottery/SmallClayPotBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 6)]  // 3
    public partial class SmallClayPotMediumBulkRecipe : RecipeFamily
    {
        public SmallClayPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallClayPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Clay Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallClayPotItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallClayPotMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Clay Pot Medium Bulk"), recipeType: typeof(SmallClayPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 3
    public partial class SmallClayPotLargeBulkRecipe : RecipeFamily
    {
        public SmallClayPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallClayPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Clay Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallClayPotItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallClayPotLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Clay Pot Large Bulk"), recipeType: typeof(SmallClayPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SmallSquareClayPotBulkRecipe (Mason/Pottery/SmallSquareClayPotBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 6)]  // 3
    public partial class SmallSquareClayPotMediumBulkRecipe : RecipeFamily
    {
        public SmallSquareClayPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSquareClayPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Small Square Clay Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSquareClayPotItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSquareClayPotMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Square Clay Pot Medium Bulk"), recipeType: typeof(SmallSquareClayPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 3
    public partial class SmallSquareClayPotLargeBulkRecipe : RecipeFamily
    {
        public SmallSquareClayPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SmallSquareClayPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Small Square Clay Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SmallSquareClayPotItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SmallSquareClayPotLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Small Square Clay Pot Large Bulk"), recipeType: typeof(SmallSquareClayPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for StandingClayPotBulkRecipe (Mason/Pottery/StandingClayPotBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 6)]  // 3
    public partial class StandingClayPotMediumBulkRecipe : RecipeFamily
    {
        public StandingClayPotMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StandingClayPotTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Standing Clay Pot Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LumberItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StandingClayPotItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StandingClayPotMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Standing Clay Pot Medium Bulk"), recipeType: typeof(StandingClayPotMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 7)]  // 3
    public partial class StandingClayPotLargeBulkRecipe : RecipeFamily
    {
        public StandingClayPotLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "StandingClayPotTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Standing Clay Pot Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LumberItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(ClayItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<StandingClayPotItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(45f *BulkRecipeSizes.LargeMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(StandingClayPotLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Standing Clay Pot Large Bulk"), recipeType: typeof(StandingClayPotLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for WetBrickBulkRecipe (Mason/Pottery/WetBrickBulk.cs).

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


    [RequiresSkill(typeof(PotterySkill), 3)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Wet Brick Bulk Item")]
    public partial class WetBrickSmallBulkRecipe : RecipeFamily
    {
        public WetBrickSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WetBrickSmallBulk",  //noloc
                displayName: Localizer.DoStr("Wet Brick Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(ClayItem), 12f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WoodenMoldItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WoodScrap), 0.1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WetBrickItem>(4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.SmallMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WetBrickSmallBulkRecipe), start: 0.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wet Brick Small Bulk"), recipeType: typeof(WetBrickSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PotterySkill), 5)]	// 1
    [Ecopedia("Items", "Products", subPageName: "Wet Brick Bulk Item")]
    public partial class WetBrickMediumBulkRecipe : RecipeFamily
    {
        public WetBrickMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "WetBrickMediumBulk",  //noloc
                displayName: Localizer.DoStr("Wet Brick Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SandItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(ClayItem), 12f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                    new IngredientElement(typeof(WoodenMoldItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(WoodScrap), 0.1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<WetBrickItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(100f *BulkRecipeSizes.MediumMultiplier, typeof(PotterySkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(WetBrickMediumBulkRecipe), start: 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PotterySkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Wet Brick Medium Bulk"), recipeType: typeof(WetBrickMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PotteryTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
