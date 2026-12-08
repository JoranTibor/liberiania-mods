// Draft Title Cleanup 1.0.0 for Eco 0.14.2.1 (by JoranTibor, Liberiania)
// Removes leftover DRAFT elected titles in bulk. On some worlds dozens of drafts such as "Town Mayor 7 ... Town Mayor 79 (draft)"
// pile up (for example after repeated drafting through the civics window). Deleting them one by one in the Government
// Office is slow; these admin commands do it in one go.
//   /draftTitleList <name part>      lists the draft elected titles whose name contains the name part (changes nothing)
//   /draftTitleCleanup <name part>   removes only those titles that are still in the state Draft
// Titles that are active, proposed (in an election), removed or of another type are never touched. The name part must be at
// least 3 characters, so a typo cannot remove every draft at once. Each removal is written to the server log.
// Server-side only (UserCode), no client download, works on a running world. Remove the folder to uninstall.
namespace DraftTitleCleanup
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Systems;
    using Eco.Gameplay.Civics.Misc;
    using Eco.Gameplay.Civics.Titles;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class DraftTitleCleanupMod : IModInit
    {
        /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
        public static ModRegistration Register() => new()
        {
            ModName = "DraftTitleCleanup",
            ModDisplayName = "Draft Title Cleanup",
            ModDescription = "Admin commands to list and remove leftover draft elected titles in bulk.",
        };
    }

    [ChatCommandHandler]
    public static class DraftTitleCleanupCommands
    {
        const int MinNamePart = 3;

        // Eco registers titles in Registrar<Title>; Registrars.Get<ElectedTitle>() would throw an InvalidCastException.
        static List<ElectedTitle> Find(string part) =>
            Registrars.Get<Title>().All().OfType<ElectedTitle>()
                .Where(t => t.State == ProposableState.Draft && !string.IsNullOrEmpty(t.Name)
                         && t.Name.IndexOf(part ?? "", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

        static bool Valid(User user, string namePart)
        {
            if (!string.IsNullOrWhiteSpace(namePart) && namePart.Trim().Length >= MinNamePart) return true;
            user.MsgLocStr($"Give a name part of at least {MinNamePart} characters, e.g. \"Mayor\".");
            return false;
        }

        [ChatCommand("Draft Title Cleanup: list draft elected titles whose name contains a name part (changes nothing).", ChatAuthorizationLevel.Admin)]
        public static void DraftTitleList(User user, string namePart)
        {
            if (!Valid(user, namePart)) return;
            var list = Find(namePart.Trim());
            user.MsgLocStr($"{list.Count} draft titles match \"{namePart.Trim()}\": " + string.Join(", ", list.Take(20).Select(t => t.Name)) + (list.Count > 20 ? " ..." : ""));
        }

        [ChatCommand("Draft Title Cleanup: remove DRAFT elected titles whose name contains a name part.", ChatAuthorizationLevel.Admin)]
        public static void DraftTitleCleanup(User user, string namePart)
        {
            if (!Valid(user, namePart)) return;
            int ok = 0, failed = 0;
            foreach (var t in Find(namePart.Trim()))
            {
                try
                {
                    string name = t.Name;
                    if (CivicsUtils.TryDestroyProposable(t, user.Player) || Registrars.Get<Title>().Remove(t))
                    {
                        ok++;
                        Log.WriteLine(Localizer.DoStr($"[Draft Title Cleanup] removed draft \"{name}\" (by {user.Name})"));
                    }
                    else failed++;
                }
                catch (Exception e) { failed++; Log.WriteLine(Localizer.DoStr("[Draft Title Cleanup] remove failed: " + t.Name + " " + e.Message)); }
            }
            user.MsgLocStr($"Removed {ok} draft titles, {failed} failed.");
            Log.WriteLine(Localizer.DoStr($"[Draft Title Cleanup] \"{namePart.Trim()}\" by {user.Name}: {ok} removed, {failed} failed."));
        }
    }
}
