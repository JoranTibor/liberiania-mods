// StorageMore Waste Fix - add-on for "StorageMore | 14.0" by Plex_ (https://mod.io/g/eco/m/stockagemore-9, mod.io ID 4358905),
// tested with StorageMore 2.3.2 (English files) on Eco 0.14.2.1.
// Version 1.0.0 by JoranTibor (Liberiania). Made for and first run on the Liberiania server (https://discord.gg/sQHU6FVXKV).
// Credits: StorageMore, its containers, models and code are made by Plex_ (https://mod.io/g/eco/u/plex1633253728). This add-on does not copy or replace any
// StorageMore file: it only adds to StorageMore's partial classes and fills the ModsPostInitialize() hook StorageMore provides.
// The waste rules follow vanilla Eco 0.14 (Strange Loop Games): [WasteRetention(x)] on a container sets how much
// pollution from the waste inside still LEAKS (vanilla: Primitive Bin 0.8, Wooden Dumpster 0.7, Steel Bin 0.6,
// Modern Garbage Bin 0.4, Dumpster 0.1). StorageMore's containers have no such attribute, so they hold back nothing.
//
// What it changes:
//  1. Polluting Waste Container: holds back 95% (5% leaks), and accepts all kinds of waste: besides tag "Waste Product"
//     (Tailings, Wet Tailings, Slag) also tag "Garbage" (Garbage, mixed garbage, scrap, chemical waste, pollutants, ...).
//  2. Green Trash Bin: holds back 60% (40% leaks), the same as the vanilla Modern Garbage Bin.
// Requires StorageMore. Not configurable (the leak values are attributes, fixed at compile time); change the numbers
// below if you want other values.
namespace Eco.Mods.TechTree
{
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Garbage;
    using Eco.Gameplay.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class StorageMoreWasteFixPlugin : IModInit
    {
        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "StorageMoreWasteFix",
            ModDisplayName = "StorageMore Waste Fix (StorageMore add-on)",
            ModDescription = "Add-on for Plex's StorageMore: the Polluting Waste Container and Green Trash Bin hold back pollution like vanilla bins, and the waste container accepts all garbage.",
        };

        public static void PostInitialize() =>
            Log.WriteLine(Localizer.DoStr("[StorageMoreWasteFix] Active: Polluting Waste Container 5% leak + all garbage, Green Trash Bin 40% leak."));
    }

    // Polluting Waste Container: holds back 95% -> 5% leaks.
    [WasteRetention(0.05f)]
    public partial class Shipping_dechetObject
    {
        partial void ModsPostInitialize()
        {
            var inv = this.GetComponent<PublicStorageComponent>()?.Storage;
            if (inv == null) return;
            inv.RemoveAllRestrictions(r => r is TagRestriction);           // StorageMore: only "Waste Product"
            inv.AddInvRestriction(new TagRestriction("Waste Product", "Garbage"));
        }
    }

    // Green Trash Bin: holds back 60% -> 40% leaks (same as the vanilla Modern Garbage Bin).
    [WasteRetention(0.4f)]
    public partial class PoubelleObject { }
}
