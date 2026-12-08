// Broken Parts Fix Pack 1.0.1 - add-on for other mods (Eco 0.14.2.1)
// 1.0.1 (8 Dec 2026): Aero Club salvage removed. Aero Club 1.2.0 adds its own salvage for its
//        propellers and rotor; [SalvageCost] can only be set once per item, so keeping ours
//        would stop UserCode from compiling. Using Aero Club older than 1.2.0? Update Aero Club.
// Some machine parts from mods break but can't be repaired, and can't go into the Recycler
// either, so players end up with chests full of broken parts. This pack adds the missing
// repair materials and/or salvage values with partial classes. The original mods are not changed.
// KEEP ONLY THE FILES FOR MODS YOU HAVE INSTALLED (see README.txt). A file for a missing mod
// stops the server from compiling (it would "override" in a class that does not exist).
// Exception: DeadQueenBee_Beekeeping.cs is safe without the Beekeeping mod.
// Made by JoranTibor for Liberiania [Sv Liber]. MIT licence. Credits to the original makers in README.txt.
namespace BrokenPartsFixPack
{
    using Eco.Core.Plugins.Interfaces;

    public class BrokenPartsFixPackMod : IModInit
    {
        public static ModRegistration Register() => new()
        {
            ModName = "BrokenPartsFixPack",
            ModDisplayName = "Broken Parts Fix Pack (add-on)",
            ModDescription = "Repair and recycling for mod parts that had neither (Silicon Plate, Command Cluster, Early Boats), and dead Queen Bees turn into Spoiled Food.",
        };
    }
}
