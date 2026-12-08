// Spoiled Food Is Garbage 1.0.0 for Eco 0.14.2.1 (by JoranTibor, Liberiania)
// In vanilla, Spoiled Food has no "Garbage" tag, so it does not fit in the bins and waste containers that only accept
// Garbage (Primitive Bin, Garbage Storage, Polluting Waste Container ...). This mod gives Spoiled Food the tag "Garbage",
// the same way vanilla does it for Compost (CompostItem.cs, Strange Loop Games). Everything else stays the same:
// it is still compostable, still a crafting ingredient (e.g. Bee Eggs in some mods) and still spoils food stats as before.
// Server-side only (UserCode), no client download, works on a running world. Remove the folder to undo.
namespace Eco.Mods.TechTree
{
    using Eco.Core.Items;
    using Eco.Gameplay.Items;

    [Tag("Garbage")]
    public partial class SpoiledFoodItem { }
}

namespace SpoiledFoodGarbage
{
    using Eco.Core.Plugins.Interfaces;

    public class SpoiledFoodGarbageMod : IModInit
    {
        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "SpoiledFoodGarbage",
            ModDisplayName = "Spoiled Food Is Garbage",
            ModDescription = "Spoiled Food gets the Garbage tag, so it fits in every garbage bin and waste container.",
        };
    }
}
