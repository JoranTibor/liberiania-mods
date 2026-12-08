// Broken Parts Fix Pack - for Early Boats (Wooden Gearbox).
// Delete this file if you don't have Early Boats. The gearbox can already be repaired;
// this only lets a worn-out gearbox go into the Recycler.
namespace Eco.Mods.TechTree
{
    using Eco.Gameplay.Items;

    [SalvageCost(typeof(WoodScrap), 1f)] public partial class WoodenGearboxItem { }
}
