// Artist Bonus 1.1.0 (Eco 0.14.3) by JoranTibor - https://mod.io/g/eco/m/artist-bonus
//
// Not needed any more from Eco 0.14.3 on. Update 14.3 reworked culture: paintings on cultural properties give culture
// directly (with Eco's own setting for repeated works by one artist, Settlements.eco CulturalRoomDiminishingReturnRate),
// and in homes a painting only counts for a share of its value (ResidentialPictureFurnishingShare). The old version of
// this mod replaced Eco's PictureFrame.cs and would undo those 14.3 rules, so 1.1.0 removes that file and does nothing.
// You can uninstall this mod. If you still have Mods/UserCode/Items/PictureFrame.override.cs from 1.0.x, delete it.
namespace ArtistBonus
{
    using System.IO;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class ArtistBonusPlugin : IModInit
    {
        public static ModRegistration Register() => new()
        {
            ModName = "ArtistBonus",
            ModDescription = "Not needed from Eco 0.14.3: vanilla culture rules now handle paintings. This version does nothing.",
            ModDisplayName = "Artist Bonus",
        };

        public static void PostInitialize()
        {
            var leftover = Path.Combine("Mods", "UserCode", "Items", "PictureFrame.override.cs");
            Log.WriteLine(Localizer.DoStr("[ArtistBonus] 1.1.0: not needed on Eco 0.14.3+, this mod does nothing and can be removed."
                + (File.Exists(leftover) ? " Please delete " + leftover + " (left from 1.0.x), it replaces Eco's 14.3 picture rules." : "")));
        }
    }
}
