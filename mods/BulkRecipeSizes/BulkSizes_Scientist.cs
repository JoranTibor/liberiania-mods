// Bulk Recipe Sizes - extra sizes for the Bulk Recipes Scientist recipes (generated).

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BiodieselBulkRecipe (Scientist/OilDrilling/BiodieselBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 7)]  // 5
    [Ecopedia("Blocks", "Liquids", subPageName: "Biodiesel Bulk Item")]
    public partial class BiodieselSmallBulkRecipe : RecipeFamily
    {
        public BiodieselSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BiodieselSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Biodiesel Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EthanolItem), 4f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                    new IngredientElement("Fat", 5f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)), //noloc
                    new IngredientElement(typeof(BarrelItem), 1f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BiodieselItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BiodieselSmallBulkRecipe), start: 0.8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Biodiesel Small Bulk"), recipeType: typeof(BiodieselSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 7)]  // 5
    [Ecopedia("Blocks", "Liquids", subPageName: "Biodiesel Bulk Item")]
    public partial class BiodieselLargeBulkRecipe : RecipeFamily
    {
        public BiodieselLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BiodieselSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Biodiesel Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(EthanolItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill)),
                    new IngredientElement("Fat", 5f *BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill)), //noloc
                    new IngredientElement(typeof(BarrelItem), 1f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BiodieselItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BiodieselLargeBulkRecipe), start: 0.8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Biodiesel Large Bulk"), recipeType: typeof(BiodieselLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for EpoxyBulkRecipe (Scientist/OilDrilling/EpoxyBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Epoxy Bulk Item")]
    public partial class EpoxySmallBulkRecipe : RecipeFamily
    {
        public EpoxySmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Epoxy SmallBulk",  //noloc
                displayName: Localizer.DoStr("Epoxy Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EpoxyItem>(8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EpoxySmallBulkRecipe), start: 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Epoxy Small Bulk"), recipeType: typeof(EpoxySmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 5)]	// 1
    // [Ecopedia("Items", "Products", subPageName: "Epoxy Bulk Item")]
    public partial class EpoxyMediumBulkRecipe : RecipeFamily
    {
        public EpoxyMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "Epoxy MediumBulk",  //noloc
                displayName: Localizer.DoStr("Epoxy Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f*BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EpoxyItem>(8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EpoxyMediumBulkRecipe), start: 1.5f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Epoxy Medium Bulk"), recipeType: typeof(EpoxyMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GasolineBulkRecipe (Scientist/OilDrilling/GasolineBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 4)]  // 2
    // [Ecopedia("Blocks", "Liquids", subPageName: "Gasoline Small Bulk Item")]
    public partial class GasolineSmallBulkRecipe : RecipeFamily
    {
        public GasolineSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GasolineSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Gasoline Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 4f*BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GasolineItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GasolineSmallBulkRecipe), start: 0.8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gasoline Small Bulk"), recipeType: typeof(GasolineSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 7)]  // 2
    // [Ecopedia("Blocks", "Liquids", subPageName: "Gasoline Small Bulk Item")]
    public partial class GasolineLargeBulkRecipe : RecipeFamily
    {
        public GasolineLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GasolineSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Gasoline Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 4f*BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GasolineItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f*BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GasolineLargeBulkRecipe), start: 0.8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gasoline Large Bulk"), recipeType: typeof(GasolineLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LubricantBulkRecipe (Scientist/OilDrilling/LubricantBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Lubricant Small Bulk Item")]
    public partial class LubricantSmallBulkRecipe : RecipeFamily
    {
        public LubricantSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LubricantSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Lubricant Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LubricantItem>(8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LubricantSmallBulkRecipe), start: 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Lubricant Small Bulk"), recipeType: typeof(LubricantSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 7)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Lubricant Small Bulk Item")]
    public partial class LubricantLargeBulkRecipe : RecipeFamily
    {
        public LubricantLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LubricantSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Lubricant Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f*BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LubricantItem>(8f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput), // Byproducts should not be affected by Lavish Workspace talent
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f*BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LubricantLargeBulkRecipe), start: 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Lubricant Large Bulk"), recipeType: typeof(LubricantLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for LubricantLv2BulkRecipe (Scientist/OilDrilling/LubricantLv2Bulk.cs).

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


	[RequiresSkill(typeof(OilDrillingSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Lubricant Bulk Item")]
    public partial class LubricantLv2SmallBulkRecipe : RecipeFamily
    {
        public LubricantLv2SmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LubricantSmallBulk",  //noloc
                displayName: Localizer.DoStr("Lubricant Lv2 Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LubricantItem>(8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LubricantLv2SmallBulkRecipe), start: 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Lubricant Lv2 Small Bulk"), recipeType: typeof(LubricantLv2SmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


	[RequiresSkill(typeof(OilDrillingSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Lubricant Bulk Item")]
    public partial class LubricantLv2MediumBulkRecipe : RecipeFamily
    {
        public LubricantLv2MediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "LubricantMediumBulk",  //noloc
                displayName: Localizer.DoStr("Lubricant Lv2 Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LubricantItem>(8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(LubricantLv2MediumBulkRecipe), start: 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Lubricant Lv2 Medium Bulk"), recipeType: typeof(LubricantLv2MediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NitricAcidBulkRecipe (Scientist/OilDrilling/NitricAcidBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 5)]  //1
    // [Ecopedia("Items", "Products", subPageName: "Nitric Acid Tiny Bulk Item")]
    public partial class NitricAcidMediumBulkRecipe : RecipeFamily
    {
        public NitricAcidMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NitricAcidTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Nitric Acid Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CompostFertilizerItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                    new IngredientElement(typeof(CrushedCopperOreItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NitricAcidItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NitricAcidMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nitric Acid Medium Bulk"), recipeType: typeof(NitricAcidMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 7)]  //1
    // [Ecopedia("Items", "Products", subPageName: "Nitric Acid Tiny Bulk Item")]
    public partial class NitricAcidLargeBulkRecipe : RecipeFamily
    {
        public NitricAcidLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NitricAcidTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Nitric Acid Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CompostFertilizerItem), 3f *BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill)),
                    new IngredientElement(typeof(CrushedCopperOreItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NitricAcidItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NitricAcidLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nitric Acid Large Bulk"), recipeType: typeof(NitricAcidLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for NylonBulkRecipe (Scientist/OilDrilling/NylonBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Nylon Bulk Item")]
    public partial class NylonSmallBulkRecipe : RecipeFamily
    {
        public NylonSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonSmallBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f*BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonItem>(8f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonSmallBulkRecipe), start: 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Small Bulk"), recipeType: typeof(NylonSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 5)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Nylon Bulk Item")]
    public partial class NylonMediumBulkRecipe : RecipeFamily
    {
        public NylonMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "NylonMediumBulk",  //noloc
                displayName: Localizer.DoStr("Nylon Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f*BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<NylonItem>(8f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(NylonMediumBulkRecipe), start: 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Nylon Medium Bulk"), recipeType: typeof(NylonMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ParaffinBulkRecipe (Scientist/OilDrilling/ParaffinBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Paraffin Item")]
    public partial class ParaffinSmallBulkRecipe : RecipeFamily
    {
        public ParaffinSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ParaffinSmallBulk",  //noloc
                displayName: Localizer.DoStr("Paraffin Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 1f *BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 0.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParaffinItem>(6f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.25f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ParaffinSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Paraffin Small Bulk"), recipeType: typeof(ParaffinSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Paraffin Item")]
    public partial class ParaffinMediumBulkRecipe : RecipeFamily
    {
        public ParaffinMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ParaffinMediumBulk",  //noloc
                displayName: Localizer.DoStr("Paraffin Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 1f *BulkRecipeSizes.MediumMultiplier,typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ParaffinItem>(6f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.25f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80f *BulkRecipeSizes.MediumMultiplier,typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ParaffinMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Paraffin Medium Bulk"), recipeType: typeof(ParaffinMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PetroleumBulkRecipe (Scientist/OilDrilling/PetroleumBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]  // 1
    // [Ecopedia("Blocks", "Liquids", subPageName: "Petroleum Small Bulk Item")]
    public partial class PetroleumSmallBulkRecipe : RecipeFamily
    {
        public PetroleumSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PetroleumSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Petroleum Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BarrelItem), 1f *BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PetroleumItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = new MultiDynamicValue(MultiDynamicOps.Multiply,
                CreateCraftTimeValue(beneficiary: typeof(PetroleumSmallBulkRecipe), start: 30f *BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill)),
                new LayerModifiedValue(Eco.Simulation.WorldLayers.LayerNames.Oilfield,3)            );
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Petroleum Small Bulk"), recipeType: typeof(PetroleumSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PumpJackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 7)]  // 1
    // [Ecopedia("Blocks", "Liquids", subPageName: "Petroleum Small Bulk Item")]
    public partial class PetroleumLargeBulkRecipe : RecipeFamily
    {
        public PetroleumLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PetroleumSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Petroleum Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BarrelItem), 1f *BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PetroleumItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60f *BulkRecipeSizes.LargeMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = new MultiDynamicValue(MultiDynamicOps.Multiply,
                CreateCraftTimeValue(beneficiary: typeof(PetroleumLargeBulkRecipe), start: 30f *BulkRecipeSizes.LargeCraft, skillType: typeof(OilDrillingSkill)),
                new LayerModifiedValue(Eco.Simulation.WorldLayers.LayerNames.Oilfield,3)            );
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Petroleum Large Bulk"), recipeType: typeof(PetroleumLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PumpJackObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PlasticBulkRecipe (Scientist/OilDrilling/PlasticBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Plastic Bulk Item")]
    public partial class PlasticSmallBulkRecipe : RecipeFamily
    {
        public PlasticSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticSmallBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 0.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticItem>(8f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticSmallBulkRecipe), start: 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Small Bulk"), recipeType: typeof(PlasticSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Plastic Bulk Item")]
    public partial class PlasticMediumBulkRecipe : RecipeFamily
    {
        public PlasticMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticMediumBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 0.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticItem>(8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                    new CraftingElement<SulfurItem>(typeof(OilDrillingSkill), 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticMediumBulkRecipe), start: 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Medium Bulk"), recipeType: typeof(PlasticMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PlasticUtensilsBulkRecipe (Scientist/OilDrilling/PlasticUtensilsBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]  // 1
    public partial class PlasticUtensilsSmallBulkRecipe : RecipeFamily
    {
        public PlasticUtensilsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticUtensilsSmallBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Utensils Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CookingUtensilsItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticUtensilsSmallBulkRecipe), start: 0.4f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Utensils Small Bulk"), recipeType: typeof(PlasticUtensilsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 5)]  // 1
    public partial class PlasticUtensilsMediumBulkRecipe : RecipeFamily
    {
        public PlasticUtensilsMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PlasticUtensilsMediumBulk",  //noloc
                displayName: Localizer.DoStr("Plastic Utensils Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CookingUtensilsItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(50f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PlasticUtensilsMediumBulkRecipe), start: 0.4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Plastic Utensils Medium Bulk"), recipeType: typeof(PlasticUtensilsMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for PolishingPasteBulkRecipe (Scientist/OilDrilling/PolishingPasteBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Polishing Paste Bulk Item")]
    public partial class PolishingPasteSmallBulkRecipe : RecipeFamily
    {
        public PolishingPasteSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PolishingPasteSmallBulk",  //noloc
                displayName: Localizer.DoStr("Polishing Paste Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LubricantItem), 1f *BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill)),
                    new IngredientElement("Silica", 3f *BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PolishingPasteItem>(1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PolishingPasteSmallBulkRecipe), start: 0.2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Polishing Paste Small Bulk"), recipeType: typeof(PolishingPasteSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 5)]  // 1
    // [Ecopedia("Items", "Products", subPageName: "Polishing Paste Bulk Item")]
    public partial class PolishingPasteMediumBulkRecipe : RecipeFamily
    {
        public PolishingPasteMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "PolishingPasteMediumBulk",  //noloc
                displayName: Localizer.DoStr("Polishing Paste Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(LubricantItem), 1f *BulkRecipeSizes.MediumMultiplier,typeof(OilDrillingSkill)),
                    new IngredientElement("Silica", 3f *BulkRecipeSizes.MediumMultiplier,typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PolishingPasteItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier,typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(PolishingPasteMediumBulkRecipe), start: 0.2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Polishing Paste Medium Bulk"), recipeType: typeof(PolishingPasteMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SyntheticPhosphateFertilizerBulkRecipe (Scientist/OilDrilling/SyntheticPhosphateFertilizerBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 5)]  // 3
    public partial class SyntheticPhosphateFertilizerSmallBulkRecipe : RecipeFamily
    {
        public SyntheticPhosphateFertilizerSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SyntheticPhosphateFertilizerSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Synthetic Phosphate Fertilizer Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfuricAcidItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill)),
                    new IngredientElement(typeof(CrushedLimestoneItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill)),
                    new IngredientElement("FertilizerFiller", 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PhosphateFertilizerItem>(3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.SmallMultiplier,typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SyntheticPhosphateFertilizerSmallBulkRecipe), start: 0.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Synthetic Phosphate Fertilizer Small Bulk"), recipeType: typeof(SyntheticPhosphateFertilizerSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 7)]  // 3
    public partial class SyntheticPhosphateFertilizerLargeBulkRecipe : RecipeFamily
    {
        public SyntheticPhosphateFertilizerLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SyntheticPhosphateFertilizerSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Synthetic Phosphate Fertilizer Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfuricAcidItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(OilDrillingSkill)),
                    new IngredientElement(typeof(CrushedLimestoneItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(OilDrillingSkill)),
                    new IngredientElement("FertilizerFiller", 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(OilDrillingSkill)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PhosphateFertilizerItem>(3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(25.0f*BulkRecipeSizes.LargeMultiplier,typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SyntheticPhosphateFertilizerLargeBulkRecipe), start: 0.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Synthetic Phosphate Fertilizer Large Bulk"), recipeType: typeof(SyntheticPhosphateFertilizerLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SyntheticRubberBulkRecipe (Scientist/OilDrilling/SyntheticRubberBulk.cs).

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


    [RequiresSkill(typeof(OilDrillingSkill), 3)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Synthetic Rubber Bulk Item")]
    public partial class SyntheticRubberSmallBulkRecipe : RecipeFamily
    {
        public SyntheticRubberSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SyntheticRubberSmallBulk",  //noloc
                displayName: Localizer.DoStr("Synthetic Rubber Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SyntheticRubberItem>(6f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SyntheticRubberSmallBulkRecipe), start: 1.5f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Synthetic Rubber Small Bulk"), recipeType: typeof(SyntheticRubberSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(OilDrillingSkill), 5)]		// 1
    // [Ecopedia("Items", "Products", subPageName: "Synthetic Rubber Bulk Item")]
    public partial class SyntheticRubberMediumBulkRecipe : RecipeFamily
    {
        public SyntheticRubberMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SyntheticRubberMediumBulk",  //noloc
                displayName: Localizer.DoStr("Synthetic Rubber Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PetroleumItem), 3f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SyntheticRubberItem>(6f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SyntheticRubberMediumBulkRecipe), start: 1.5f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(OilDrillingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Synthetic Rubber Medium Bulk"), recipeType: typeof(SyntheticRubberMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AnatomyBookBulkRecipe (Scientist/Painting/AnatomyBookBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 6)]  // 3
    public partial class AnatomyBookMediumBulkRecipe : RecipeFamily
    {
        public AnatomyBookMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AnatomyBookTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Anatomy Book Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AnatomyBookItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AnatomyBookMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Anatomy Book Medium Bulk"), recipeType: typeof(AnatomyBookMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 3
    public partial class AnatomyBookLargeBulkRecipe : RecipeFamily
    {
        public AnatomyBookLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AnatomyBookTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Anatomy Book Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AnatomyBookItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AnatomyBookLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Anatomy Book Large Bulk"), recipeType: typeof(AnatomyBookLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ArtSuppliesBulkRecipe (Scientist/Painting/ArtSuppliesBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 5)]  // 1
    public partial class ArtSuppliesMediumBulkRecipe : RecipeFamily
    {
        public ArtSuppliesMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ArtSuppliesTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Art Supplies Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CanvasItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(OilPaintItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ArtSuppliesItem>(8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ArtSuppliesMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Art Supplies Medium Bulk"), recipeType: typeof(ArtSuppliesMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 1
    public partial class ArtSuppliesLargeBulkRecipe : RecipeFamily
    {
        public ArtSuppliesLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ArtSuppliesTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Art Supplies Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CanvasItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(OilPaintItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement("WoodBoard", 4f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ArtSuppliesItem>(8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ArtSuppliesLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Art Supplies Large Bulk"), recipeType: typeof(ArtSuppliesLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for AtlasBookBulkRecipe (Scientist/Painting/AtlasBookBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 6)]  // 3
    public partial class AtlasBookMediumBulkRecipe : RecipeFamily
    {
        public AtlasBookMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AtlasBookTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Atlas Book Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AtlasBookItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AtlasBookMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Atlas Book Medium Bulk"), recipeType: typeof(AtlasBookMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 3
    public partial class AtlasBookLargeBulkRecipe : RecipeFamily
    {
        public AtlasBookLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "AtlasBookTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Atlas Book Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<AtlasBookItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(AtlasBookLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Atlas Book Large Bulk"), recipeType: typeof(AtlasBookLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BasePaintBulkRecipe (Scientist/Painting/BasePaintBase.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 5)]  // 1
    public partial class BasePaintMediumBulkRecipe : RecipeFamily
    {
        public BasePaintMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BasePaintTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Base Paint Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WhitePowderItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(IronBarItem), 0.5f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement("Oil", 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasePaintItem>(10f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BasePaintMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Base Paint Medium Bulk"), recipeType: typeof(BasePaintMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 1
    public partial class BasePaintLargeBulkRecipe : RecipeFamily
    {
        public BasePaintLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BasePaintTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Base Paint Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WhitePowderItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(IronBarItem), 0.5f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement("Oil", 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)), //noloc
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BasePaintItem>(10f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BasePaintLargeBulkRecipe), start: 1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Base Paint Large Bulk"), recipeType: typeof(BasePaintLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BotanicalBookBulkRecipe (Scientist/Painting/BotanicalBookBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 4
    public partial class BotanicalBookMediumBulkRecipe : RecipeFamily
    {
        public BotanicalBookMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BotanicalBookTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Botanical Book Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(SunflowerItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BotanicalBookItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 7f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BotanicalBookMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Botanical Book Medium Bulk"), recipeType: typeof(BotanicalBookMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 4
    public partial class BotanicalBookLargeBulkRecipe : RecipeFamily
    {
        public BotanicalBookLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BotanicalBookTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Botanical Book Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(SunflowerItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<BotanicalBookItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 7f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BotanicalBookLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Botanical Book Large Bulk"), recipeType: typeof(BotanicalBookLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for EcoBookBulkRecipe (Scientist/Painting/EcoBookBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 6)]  // 3
    public partial class EcoBookMediumBulkRecipe : RecipeFamily
    {
        public EcoBookMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "EcoBookTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Eco Book Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EcoBookItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EcoBookMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Eco Book Medium Bulk"), recipeType: typeof(EcoBookMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 3
    public partial class EcoBookLargeBulkRecipe : RecipeFamily
    {
        public EcoBookLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "EcoBookTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Eco Book Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<EcoBookItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 5f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(EcoBookLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Eco Book Large Bulk"), recipeType: typeof(EcoBookLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for GoldTrimBookBulkRecipe (Scientist/Painting/GoldTrimBookBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 5
    public partial class GoldTrimBookMediumBulkRecipe : RecipeFamily
    {
        public GoldTrimBookMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldTrimBookTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Gold Trim Book Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(GoldBarItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldTrimBookItem>(1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldTrimBookMediumBulkRecipe), start: 2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Trim Book Medium Bulk"), recipeType: typeof(GoldTrimBookMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 5
    public partial class GoldTrimBookLargeBulkRecipe : RecipeFamily
    {
        public GoldTrimBookLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "GoldTrimBookTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Gold Trim Book Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PaperItem), 25f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(InkItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(LeatherHideItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(GoldBarItem), 1f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldTrimBookItem>(1f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 10f *BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(GoldTrimBookLargeBulkRecipe), start: 2f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Gold Trim Book Large Bulk"), recipeType: typeof(GoldTrimBookLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for InkBulkRecipe (Scientist/Painting/InkBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 4)]	// 2
    [Ecopedia("Items", "Products", subPageName: "Ink Item Bulk")]
    public partial class InkSmallBulkRecipe : RecipeFamily
    {
        public InkSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "InkSmallBulk",  //noloc
                displayName: Localizer.DoStr("Ink Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharcoalPowderItem), 2f *BulkRecipeSizes.SmallMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(GlassItem), 1f *BulkRecipeSizes.SmallMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement("Oil", 1f *BulkRecipeSizes.SmallMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<InkItem>(2f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.SmallMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(InkSmallBulkRecipe), start: 1f *BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ink Small Bulk"), recipeType: typeof(InkSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 6)]	// 2
    [Ecopedia("Items", "Products", subPageName: "Ink Item Bulk")]
    public partial class InkMediumBulkRecipe : RecipeFamily
    {
        public InkMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "InkMediumBulk",  //noloc
                displayName: Localizer.DoStr("Ink Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CharcoalPowderItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(GlassItem), 1f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement("Oil", 1f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<InkItem>(2f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f *BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(180f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(InkMediumBulkRecipe), start: 1f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Ink Medium Bulk"), recipeType: typeof(InkMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for OilPaintBulkRecipe (Scientist/Painting/OilPaintBulk.cs).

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


    [RequiresSkill(typeof(PaintingSkill), 5)]  // 1
    public partial class OilPaintMediumBulkRecipe : RecipeFamily
    {
        public OilPaintMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OilPaintTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Oil Paint Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ColoredPowderItem), 4f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(FlaxseedOilItem), 2f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilPaintItem>(4f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.MediumMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.MediumMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OilPaintMediumBulkRecipe), start: 0.8f *BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Oil Paint Medium Bulk"), recipeType: typeof(OilPaintMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(PaintingSkill), 7)]  // 1
    public partial class OilPaintLargeBulkRecipe : RecipeFamily
    {
        public OilPaintLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "OilPaintTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Oil Paint Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ColoredPowderItem), 4f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                    new IngredientElement(typeof(FlaxseedOilItem), 2f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill), typeof(PaintingLavishResourcesTalent)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<OilPaintItem>(4f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 0.5f *BulkRecipeSizes.LargeMultiplier; // Defines how much experience is gained when crafted.
            this.LaborInCalories = CreateLaborInCaloriesValue(40f *BulkRecipeSizes.LargeMultiplier, typeof(PaintingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(OilPaintLargeBulkRecipe), start: 0.8f *BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(PaintingSkill), typeof(PaintingFocusedSpeedTalent), typeof(PaintingParallelSpeedTalent));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Oil Paint Large Bulk"), recipeType: typeof(OilPaintLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(PaintMixerObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for BioGasolineBulkRecipe (Scientist/Recycling/BioGasolineBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 4)]  // 2
    public partial class BioGasolineSmallBulkRecipe : RecipeFamily
    {
        public BioGasolineSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BioGasolineSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Bio Gasoline Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BioResidueItem), 2f*BulkRecipeSizes.SmallMultiplier, typeof(RecyclingSkill)),
                    new IngredientElement(typeof(CornmealItem), 8f*BulkRecipeSizes.SmallMultiplier, typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PetroleumItem), 1f*BulkRecipeSizes.SmallMultiplier, typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GasolineItem>(1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f* BulkRecipeSizes.SmallMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.SmallMultiplier, typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BioGasolineSmallBulkRecipe), start: 1f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bio Gasoline Small Bulk"), recipeType: typeof(BioGasolineSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 2
    public partial class BioGasolineLargeBulkRecipe : RecipeFamily
    {
        public BioGasolineLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "BioGasolineSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Bio Gasoline Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BioResidueItem), 2f*BulkRecipeSizes.LargeMultiplier, typeof(RecyclingSkill)),
                    new IngredientElement(typeof(CornmealItem), 8f*BulkRecipeSizes.LargeMultiplier, typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PetroleumItem), 1f*BulkRecipeSizes.LargeMultiplier, typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GasolineItem>(1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1f* BulkRecipeSizes.LargeMultiplier; 
            this.LaborInCalories = CreateLaborInCaloriesValue(80f*BulkRecipeSizes.LargeMultiplier, typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(BioGasolineLargeBulkRecipe), start: 1f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Bio Gasoline Large Bulk"), recipeType: typeof(BioGasolineLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(OilRefineryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CompostBioResidueBulkRecipe (Scientist/Recycling/CompostBioResidueBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 3)]  // 1
    public partial class CompostBioResidueSmallBulkRecipe : RecipeFamily
    {
        public CompostBioResidueSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompostBioResidueSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Compost Bio Residue Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BioResidueItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompostItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompostBioResidueSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Compost Bio Residue Small Bulk"), recipeType: typeof(CompostBioResidueSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 1
    public partial class CompostBioResidueLargeBulkRecipe : RecipeFamily
    {
        public CompostBioResidueLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompostBioResidueSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Compost Bio Residue Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BioResidueItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompostItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompostBioResidueLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Compost Bio Residue Large Bulk"), recipeType: typeof(CompostBioResidueLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for CompostFoodScrapBulkRecipe (Scientist/Recycling/CompostFoodScrapBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 3)]  // 1
    public partial class CompostFoodScrapSmallBulkRecipe : RecipeFamily
    {
        public CompostFoodScrapSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompostFoodScrapSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Compost Food Scrap Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FoodScrapItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompostItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompostFoodScrapSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Compost Food Scrap Small Bulk"), recipeType: typeof(CompostFoodScrapSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 1
    public partial class CompostFoodScrapLargeBulkRecipe : RecipeFamily
    {
        public CompostFoodScrapLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CompostFoodScrapSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Compost Food Scrap Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(FoodScrapItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CompostItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(20.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CompostFoodScrapLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Compost Food Scrap Large Bulk"), recipeType: typeof(CompostFoodScrapLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FarmersTableObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for DissolveElectronicScrapBulkRecipe (Scientist/Recycling/DissolveElectronicScrapBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 5
    public partial class DissolveElectronicScrapSmallBulkRecipe : RecipeFamily
    {
        public DissolveElectronicScrapSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DissolveElectronicScrapSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Dissolve Electronic Scrap Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ElectronicScrapItem), 2.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CopperScrap), 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                    new GarbageOutput(typeof(GoldScrap), 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                    new GarbageOutput(typeof(ChemicalPollutant), 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GarbageItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DissolveElectronicScrapSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dissolve Electronic Scrap Small Bulk"), recipeType: typeof(DissolveElectronicScrapSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 5
    public partial class DissolveElectronicScrapLargeBulkRecipe : RecipeFamily
    {
        public DissolveElectronicScrapLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "DissolveElectronicScrapSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Dissolve Electronic Scrap Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ElectronicScrapItem), 2.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CopperScrap), 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                    new GarbageOutput(typeof(GoldScrap), 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                    new GarbageOutput(typeof(ChemicalPollutant), 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GarbageItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(DissolveElectronicScrapLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Dissolve Electronic Scrap Large Bulk"), recipeType: typeof(DissolveElectronicScrapLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for IncinerateGarbageBulkRecipe (Scientist/Recycling/IncinerateGarbageBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 5
    public partial class IncinerateGarbageSmallBulkRecipe : RecipeFamily
    {
        public IncinerateGarbageSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IncinerateGarbageSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Incinerate Garbage Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GarbageItem), 4.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DirtItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IncinerateGarbageSmallBulkRecipe), start: 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Incinerate Garbage Small Bulk"), recipeType: typeof(IncinerateGarbageSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IncineratorObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 5
    public partial class IncinerateGarbageLargeBulkRecipe : RecipeFamily
    {
        public IncinerateGarbageLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "IncinerateGarbageSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Incinerate Garbage Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GarbageItem), 4.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<DirtItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(120.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(IncinerateGarbageLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Incinerate Garbage Large Bulk"), recipeType: typeof(IncinerateGarbageLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(IncineratorObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ModernCompostBinBulkRecipe (Scientist/Recycling/ModernCompostBinBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 4
    public partial class ModernCompostBinMediumBulkRecipe : RecipeFamily
    {
        public ModernCompostBinMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernCompostBinTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Modern Compost Bin Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperHydroxideItem), 4.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PlasticItem), 12.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernCompostBinItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(320.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernCompostBinMediumBulkRecipe), start: 2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Compost Bin Medium Bulk"), recipeType: typeof(ModernCompostBinMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 4
    public partial class ModernCompostBinLargeBulkRecipe : RecipeFamily
    {
        public ModernCompostBinLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernCompostBinTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Modern Compost Bin Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperHydroxideItem), 4.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PlasticItem), 12.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernCompostBinItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(320.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernCompostBinLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Compost Bin Large Bulk"), recipeType: typeof(ModernCompostBinLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ModernGarbageBinBulkRecipe (Scientist/Recycling/ModernGarbageBinBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 4
    public partial class ModernGarbageBinMediumBulkRecipe : RecipeFamily
    {
        public ModernGarbageBinMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernGarbageBinTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Modern Garbage Bin Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperHydroxideItem), 4.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PlasticItem), 12.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernGarbageBinItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(320.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernGarbageBinMediumBulkRecipe), start: 2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Garbage Bin Medium Bulk"), recipeType: typeof(ModernGarbageBinMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 4
    public partial class ModernGarbageBinLargeBulkRecipe : RecipeFamily
    {
        public ModernGarbageBinLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernGarbageBinTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Modern Garbage Bin Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperHydroxideItem), 4.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PlasticItem), 12.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernGarbageBinItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(320.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernGarbageBinLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Garbage Bin Large Bulk"), recipeType: typeof(ModernGarbageBinLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ModernRecyclingBinBulkRecipe (Scientist/Recycling/ModernRecyclingBinBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 4
    public partial class ModernRecyclingBinMediumBulkRecipe : RecipeFamily
    {
        public ModernRecyclingBinMediumBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernRecyclingBinTinyMediumBulk",  //noloc
                displayName: Localizer.DoStr("Modern Recycling Bin Medium Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperHydroxideItem), 4.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PlasticItem), 12.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernRecyclingBinItem>(1.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.MediumMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(320.0f*BulkRecipeSizes.MediumMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernRecyclingBinMediumBulkRecipe), start: 2.0f*BulkRecipeSizes.MediumMultiplier*BulkRecipeSizes.MediumCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Recycling Bin Medium Bulk"), recipeType: typeof(ModernRecyclingBinMediumBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 4
    public partial class ModernRecyclingBinLargeBulkRecipe : RecipeFamily
    {
        public ModernRecyclingBinLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ModernRecyclingBinTinyLargeBulk",  //noloc
                displayName: Localizer.DoStr("Modern Recycling Bin Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperHydroxideItem), 4.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(PlasticItem), 12.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<ModernRecyclingBinItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(320.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ModernRecyclingBinLargeBulkRecipe), start: 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Modern Recycling Bin Large Bulk"), recipeType: typeof(ModernRecyclingBinLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledCelluloseFiberBulkRecipe (Scientist/Recycling/RecycledCelluloseFiberBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 3)]  // 1
    public partial class RecycledCelluloseFiberSmallBulkRecipe : RecipeFamily
    {
        public RecycledCelluloseFiberSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledCelluloseFiberSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Cellulose Fiber Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodScrapItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CelluloseFiberItem>(4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledCelluloseFiberSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Cellulose Fiber Small Bulk"), recipeType: typeof(RecycledCelluloseFiberSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 1
    public partial class RecycledCelluloseFiberLargeBulkRecipe : RecipeFamily
    {
        public RecycledCelluloseFiberLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledCelluloseFiberSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Cellulose Fiber Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(WoodScrapItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CelluloseFiberItem>(4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledCelluloseFiberLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Cellulose Fiber Large Bulk"), recipeType: typeof(RecycledCelluloseFiberLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(SmallPaperMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledCopperBarBulkRecipe (Scientist/Recycling/RecycledCopperBarBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 4)]  // 2
    public partial class RecycledCopperBarSmallBulkRecipe : RecipeFamily
    {
        public RecycledCopperBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledCopperBarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Copper Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperScrapItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperBarItem>(6.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledCopperBarSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Copper Bar Small Bulk"), recipeType: typeof(RecycledCopperBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 2
    public partial class RecycledCopperBarLargeBulkRecipe : RecipeFamily
    {
        public RecycledCopperBarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledCopperBarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Copper Bar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(CopperScrapItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CopperBarItem>(6.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledCopperBarLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Copper Bar Large Bulk"), recipeType: typeof(RecycledCopperBarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledFabricBulkRecipe (Scientist/Recycling/RecycledFabricBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 3)]  // 1
    public partial class RecycledFabricSmallBulkRecipe : RecipeFamily
    {
        public RecycledFabricSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledFabricSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Fabric Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TextilesItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenFabricItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledFabricSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Fabric Small Bulk"), recipeType: typeof(RecycledFabricSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 1
    public partial class RecycledFabricLargeBulkRecipe : RecipeFamily
    {
        public RecycledFabricLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledFabricSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Fabric Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(TextilesItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<LinenFabricItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledFabricLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Fabric Large Bulk"), recipeType: typeof(RecycledFabricLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(AutomaticLoomObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledGlassBulkRecipe (Scientist/Recycling/RecycledGlassBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 3)]  // 1
    public partial class RecycledGlassSmallBulkRecipe : RecipeFamily
    {
        public RecycledGlassSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledGlassSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Glass Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassScrapItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GlassItem>(1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledGlassSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Glass Small Bulk"), recipeType: typeof(RecycledGlassSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 1
    public partial class RecycledGlassLargeBulkRecipe : RecipeFamily
    {
        public RecycledGlassLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledGlassSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Glass Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GlassScrapItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GlassItem>(1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledGlassLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Glass Large Bulk"), recipeType: typeof(RecycledGlassLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(GlassworksObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledGoldBarBulkRecipe (Scientist/Recycling/RecycledGoldBarBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 4)]  // 2
    public partial class RecycledGoldBarSmallBulkRecipe : RecipeFamily
    {
        public RecycledGoldBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledGoldBarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Gold Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldScrapItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldBarItem>(3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledGoldBarSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Gold Bar Small Bulk"), recipeType: typeof(RecycledGoldBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 2
    public partial class RecycledGoldBarLargeBulkRecipe : RecipeFamily
    {
        public RecycledGoldBarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledGoldBarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Gold Bar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(GoldScrapItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<GoldBarItem>(3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledGoldBarLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Gold Bar Large Bulk"), recipeType: typeof(RecycledGoldBarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledIronBarBulkRecipe (Scientist/Recycling/RecycledIronBarBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 4)]  // 2
    public partial class RecycledIronBarSmallBulkRecipe : RecipeFamily
    {
        public RecycledIronBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledIronBarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Iron Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronScrapItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronBarItem>(6.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledIronBarSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Iron Bar Small Bulk"), recipeType: typeof(RecycledIronBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 2
    public partial class RecycledIronBarLargeBulkRecipe : RecipeFamily
    {
        public RecycledIronBarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledIronBarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Iron Bar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronScrapItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(ClayMoldItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.5f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<IronBarItem>(6.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledIronBarLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Iron Bar Large Bulk"), recipeType: typeof(RecycledIronBarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledPlasticBulkRecipe (Scientist/Recycling/RecycledPlasticBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 6)]  // 4
    public partial class RecycledPlasticSmallBulkRecipe : RecipeFamily
    {
        public RecycledPlasticSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledPlasticSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Plastic Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticScrapItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticItem>(4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledPlasticSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Plastic Small Bulk"), recipeType: typeof(RecycledPlasticSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 4
    public partial class RecycledPlasticLargeBulkRecipe : RecipeFamily
    {
        public RecycledPlasticLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledPlasticSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Plastic Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(PlasticScrapItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<PlasticItem>(4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledPlasticLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Plastic Large Bulk"), recipeType: typeof(RecycledPlasticLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for RecycledSteelBarBulkRecipe (Scientist/Recycling/RecycledSteelBarBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 5)]  // 3
    public partial class RecycledSteelBarSmallBulkRecipe : RecipeFamily
    {
        public RecycledSteelBarSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledSteelBarSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Steel Bar Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronScrapItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(CeramicMoldItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 4.0f*BulkRecipeSizes.SmallMultiplier, true),
                    new IngredientElement(typeof(CrushedCoalItem), 4.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBarItem>(4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 4.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledSteelBarSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Steel Bar Small Bulk"), recipeType: typeof(RecycledSteelBarSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 3
    public partial class RecycledSteelBarLargeBulkRecipe : RecipeFamily
    {
        public RecycledSteelBarLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "RecycledSteelBarSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Recycled Steel Bar Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(IronScrapItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(CeramicMoldItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(QuicklimeItem), 4.0f*BulkRecipeSizes.LargeMultiplier, true),
                    new IngredientElement(typeof(CrushedCoalItem), 4.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(CeramicScrap), 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SteelBarItem>(4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                    new CraftingElement<SlagItem>(typeof(RecyclingSkill), 4.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(60.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(RecycledSteelBarLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Recycled Steel Bar Large Bulk"), recipeType: typeof(RecycledSteelBarLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(BlastFurnaceObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ReprocessDryTailingsBulkRecipe (Scientist/Recycling/ReprocessDryTailingsBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 7)] // 5
    public partial class ReprocessDryTailingsSmallBulkRecipe : RecipeFamily
    {
        public ReprocessDryTailingsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ReprocessDryTailingsSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Reprocess Dry Tailings Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfuricAcidItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(TailingsItem), 4.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 0.4f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ReprocessDryTailingsSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Reprocess Dry Tailings Small Bulk"), recipeType: typeof(ReprocessDryTailingsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)] // 5
    public partial class ReprocessDryTailingsLargeBulkRecipe : RecipeFamily
    {
        public ReprocessDryTailingsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ReprocessDryTailingsSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Reprocess Dry Tailings Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfuricAcidItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(TailingsItem), 4.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(IronScrap), 0.4f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ReprocessDryTailingsLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Reprocess Dry Tailings Large Bulk"), recipeType: typeof(ReprocessDryTailingsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for ReprocessWetTailingsBulkRecipe (Scientist/Recycling/ReprocessWetTailingsBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 5
    public partial class ReprocessWetTailingsSmallBulkRecipe : RecipeFamily
    {
        public ReprocessWetTailingsSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ReprocessWetTailingsSmallSmallBulk",  //noloc
                displayName: Localizer.DoStr("Reprocess Wet Tailings Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfuricAcidItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(WetTailingsItem), 4.0f*BulkRecipeSizes.SmallMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(GoldScrap), 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                    new GarbageOutput(typeof(CopperScrap), 0.2f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(2.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ReprocessWetTailingsSmallBulkRecipe), start: 3.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Reprocess Wet Tailings Small Bulk"), recipeType: typeof(ReprocessWetTailingsSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 5
    public partial class ReprocessWetTailingsLargeBulkRecipe : RecipeFamily
    {
        public ReprocessWetTailingsLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "ReprocessWetTailingsSmallLargeBulk",  //noloc
                displayName: Localizer.DoStr("Reprocess Wet Tailings Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(SulfuricAcidItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(WetTailingsItem), 4.0f*BulkRecipeSizes.LargeMultiplier, true),
                },
                garbages: new List<GarbageOutput>
                {
                    new GarbageOutput(typeof(GoldScrap), 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                    new GarbageOutput(typeof(CopperScrap), 0.2f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeGarbage),
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<CrushedMixedRockItem>(2.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput),
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 2.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(80.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(ReprocessWetTailingsLargeBulkRecipe), start: 3.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Reprocess Wet Tailings Large Bulk"), recipeType: typeof(ReprocessWetTailingsLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(FrothFloatationCellObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}

// Bulk Recipe Sizes (add-on for Bulk Recipes by GadgetPapa) - generated, do not edit by hand.
// Extra sizes for SulfuricAcidBulkRecipe (Scientist/Recycling/SulfuricAcidBulk.cs).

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


    [RequiresSkill(typeof(RecyclingSkill), 5)]  // 3
    public partial class SulfuricAcidSmallBulkRecipe : RecipeFamily
    {
        public SulfuricAcidSmallBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SulfuricAcidSmallBulk",  //noloc
                displayName: Localizer.DoStr("Sulfuric Acid Small Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BarrelItem), 1.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SulfuricAcidItem>(6.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.SmallMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90.0f*BulkRecipeSizes.SmallMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SulfuricAcidSmallBulkRecipe), start: 1.0f*BulkRecipeSizes.SmallMultiplier*BulkRecipeSizes.SmallCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sulfuric Acid Small Bulk"), recipeType: typeof(SulfuricAcidSmallBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LaboratoryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }


    [RequiresSkill(typeof(RecyclingSkill), 7)]  // 3
    public partial class SulfuricAcidLargeBulkRecipe : RecipeFamily
    {
        public SulfuricAcidLargeBulkRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "SulfuricAcidLargeBulk",  //noloc
                displayName: Localizer.DoStr("Sulfuric Acid Large Bulk"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(BarrelItem), 1.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                    new IngredientElement(typeof(CrushedSulfurItem), 2.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill)),
                },
                garbages: new List<GarbageOutput>
                {
                },
                items: new List<CraftingElement>
                {
                    new CraftingElement<SulfuricAcidItem>(6.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeOutput)
                });
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1.0f*BulkRecipeSizes.LargeMultiplier;
            this.LaborInCalories = CreateLaborInCaloriesValue(90.0f*BulkRecipeSizes.LargeMultiplier,typeof(RecyclingSkill));
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(SulfuricAcidLargeBulkRecipe), start: 1.0f*BulkRecipeSizes.LargeMultiplier*BulkRecipeSizes.LargeCraft, skillType: typeof(RecyclingSkill));
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("Sulfuric Acid Large Bulk"), recipeType: typeof(SulfuricAcidLargeBulkRecipe));
            this.ModsPostInitialize();
            CraftingComponent.AddRecipe(tableType: typeof(LaboratoryObject), recipeFamily: this);
        }
        partial void ModsPreInitialize();
        partial void ModsPostInitialize();
    }
}
