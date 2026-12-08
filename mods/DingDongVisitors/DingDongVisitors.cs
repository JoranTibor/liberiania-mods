// DingDong Visitors 1.0.1 - add-on for DingDong! by bushusuper (EcoPulse)
// Original mod: DingDong! by bushusuper - https://mod.io/g/eco/u/bushusuper (Ko-fi: https://ko-fi.com/ecopulse)
// Made by JoranTibor for Liberiania [Sv Liber] - https://discord.gg/sQHU6FVXKV
//
// What it does: in DingDong 1.x, knocking on a door (Ctrl + right click) and ringing a doorbell only work for players
// who have FULL access to the building - so the people who actually need to knock (visitors) cannot.
// This add-on adds a second "Knock" / "Ring" interaction that needs no access at all, and simply calls DingDong's own
// knock/ring code. Owners keep using DingDong's original interaction (it has a higher priority); visitors get this one.
// No DingDong file is replaced or included: this add-on only extends DingDong's partial classes, so DingDong must be installed.
//
// Requires: DingDong! (EcoPulse) installed in Mods/UserCode/EcoPulse/DingDong. Eco 0.14.2.1.
// Version 1.0.1 (29-10-2026): registered for Strange Loop Games' Registered Mods programme (no gameplay change).
// Support (voluntary, never in-game advantages): first the original maker https://ko-fi.com/ecopulse, then https://ko-fi.com/jorantibor
namespace EcoPulse.DingDong
{
    using Eco.Gameplay.Interactions.Interactors;
    using Eco.Gameplay.Players;
    using Eco.Shared.Items;
    using Eco.Shared.SharedTypes;

    public partial class KnockDoorComponent
    {
        /// <summary> Visitors (no access) may knock too. Same effect as DingDong's own OnKnock. </summary>
        [Interaction(InteractionTrigger.RightClick, "Knock", InteractionModifier.Ctrl, priority: -1f, authRequired: AccessType.None)]
        public void OnVisitorKnock(Player player, InteractionTriggerInfo trigger, InteractionTarget target) => this.OnKnock(player, trigger, target);
    }

    public partial class DoorbellInteractionComponent
    {
        /// <summary> Visitors (no access) may ring too. Same effect as DingDong's own OnRing. </summary>
        [Interaction(InteractionTrigger.RightClick, "Ring", InteractionModifier.Ctrl, priority: -1f, authRequired: AccessType.None)]
        public void OnVisitorRing(Player player, InteractionTriggerInfo trigger, InteractionTarget target) => this.OnRing(player, trigger, target);
    }
}

namespace DingDongVisitors
{
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;

    /// <summary>Registration for Strange Loop Games' Registered Mods programme (https://wiki.play.eco/en/Registered_Mods).</summary>
    public class DingDongVisitorsMod : IModInit
    {
        public static ModRegistration Register() => new()
        {
            ModName = "DingDongVisitors",
            ModDisplayName = "DingDong Visitors",
            ModDescription = "Add-on for DingDong! by bushusuper: visitors without access can knock on doors and ring doorbells too.",
        };
    }
}
