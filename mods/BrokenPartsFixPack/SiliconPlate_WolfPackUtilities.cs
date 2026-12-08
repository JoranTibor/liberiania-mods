// Broken Parts Fix Pack - for WolfPack Utilities (Silicon Plate, part of the Solar Panel).
// Delete this file if you don't have WolfPack Utilities.
// Silicon Plate: 5 Silicon -> 5 plates, so a full repair costs about 1 Silicon. Recycles into Glass Scrap.
namespace Eco.Mods.TechTree
{
    using System.Collections.Generic;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Skills;

    [RepairRequiresSkill(typeof(SmeltingSkill), 0)]
    [SalvageCost(typeof(GlassScrap), 0.5f)]
    public partial class SiliconPlateItem
    {
        public override int FullRepairAmount => 1;
        public override IEnumerable<RepairingItem> RepairItems { get
        {
            yield return RepairingItem.Resolve("Silicon", 1);
        } }
    }
}
