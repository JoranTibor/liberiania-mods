// Butchery Mastery Talents 1.0.0 (Eco 0.14.2.1) - server side only, no other mods needed.
// Butchery has vanilla talents at level 3 and 6. This adds a choice at level 7 (max), like vanilla talent groups:
//   Tanner         : Butchery recipes give 50% more Leather Hides and Fur Pelts
//   Master Butcher : Butchery recipes give 40% more Raw Meat
// A player picks one of the two. It works on every recipe that uses the Butchery skill, also recipes added by
// other mods (bulk recipes, for example). Rounding is done by Eco, so an output of 1 stays 1.
// Tuning: change the numbers in "this.Value = 1.5f" (Tanner) and "this.Value = 1.4f" (Master Butcher)
// and the text in LocDescription. Made by JoranTibor for Liberiania [Sv Liber]. MIT licence.
namespace ButcheryMastery
{
    using System;
    using System.Linq;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Serialization;

    public abstract partial class ButcheryMasteryTalent : Talent
    {
        public override bool Base => true;
        public override Type TalentType => typeof(CraftingTalent);
    }

    [Serialized, LocDisplayName("Tanner: Butchery"), LocDescription("Butchery recipes give 50% more Leather Hides and Fur Pelts.")]
    public partial class ButcheryTannerTalentGroup : TalentGroup
    {
        public ButcheryTannerTalentGroup()
        {
            this.Talents = new Type[] { typeof(ButcheryTannerTalent) };
            this.OwningSkill = typeof(ButcherySkill);
            this.Level = 7;
        }
    }

    [Serialized]
    public partial class ButcheryTannerTalent : ButcheryMasteryTalent
    {
        public ButcheryTannerTalent() { this.Value = 1.5f; }
        public override bool Base => false;
        public override Type TalentGroupType => typeof(ButcheryTannerTalentGroup);
    }

    [Serialized, LocDisplayName("Master Butcher: Butchery"), LocDescription("Butchery recipes give 40% more Raw Meat.")]
    public partial class ButcheryMeatTalentGroup : TalentGroup
    {
        public ButcheryMeatTalentGroup()
        {
            this.Talents = new Type[] { typeof(ButcheryMeatTalent) };
            this.OwningSkill = typeof(ButcherySkill);
            this.Level = 7;
        }
    }

    [Serialized]
    public partial class ButcheryMeatTalent : ButcheryMasteryTalent
    {
        public ButcheryMeatTalent() { this.Value = 1.4f; } // 1.4: 5 -> 7, 10 -> 14
        public override bool Base => false;
        public override Type TalentGroupType => typeof(ButcheryMeatTalentGroup);
    }

    public class ButcheryMasteryInit : IModInit
    {
        static readonly System.Reflection.PropertyInfo QuantityProp = typeof(CraftingElement).GetProperty(nameof(CraftingElement.Quantity));

        public static void PostInitialize()
        {
            int hides = 0, meat = 0;
            try
            {
                foreach (var family in RecipeManager.GetRecipeFamiliesBySkill(typeof(ButcherySkill)).ToList())
                    foreach (var recipe in family.Recipes)
                        foreach (var product in recipe.Products)
                        {
                            var t = product.Item?.GetType();
                            Type talent = null;
                            if (t == typeof(LeatherHideItem) || t == typeof(FurPeltItem)) { talent = typeof(ButcheryTannerTalent); hides++; }
                            else if (t == typeof(RawMeatItem)) { talent = typeof(ButcheryMeatTalent); meat++; }
                            if (talent == null) continue;
                            // Quantity has a protected setter (0.14.2.1), so it is set by reflection.
                            QuantityProp.SetValue(product, new MultiDynamicValue(MultiDynamicOps.Multiply,
                                product.Quantity,
                                new TalentModifiedValue(family.GetType(), talent, 1f)));
                        }
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[ButcheryMastery] failed: " + e.Message)); }
            Log.WriteLine(Localizer.DoStr($"[ButcheryMastery] {hides} hide/pelt and {meat} meat outputs linked to the level 7 talents."));
        }
    }
}
