// Broken Parts Fix Pack - for Electrician V13 (Command Cluster / GrapeDeCommande, part of the Nuclear Reactor).
// Delete this file if you don't have the Electrician mod.
// Crafted from 12 Steel Axles, so a full repair costs about 4 Steel Axles. Recycles into Iron Scrap.
namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Skills;

    [RepairRequiresSkill(typeof(BlacksmithSkill), 0)]
    [SalvageCost(typeof(IronScrap), 3f)]
    public partial class GrapeDeCommandeItem
    {
        public override int FullRepairAmount => 4;
        public float ReduceMaxDurabilityByPercent => 0.05f;
        public override IEnumerable<RepairingItem> RepairItems { get
        {
            yield return RepairingItem.Resolve("SteelAxle", 1);
        } }
    }
}
