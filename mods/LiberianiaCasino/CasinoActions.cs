// Game actions for Eco's law system. Towns can write laws on these, like on any vanilla action:
// prevent them (ban gambling, or allow it only with a title such as "Casino licence"), or tax them.
// Every casino money movement also is an ordinary Eco transfer, so laws on "Transfer Money" keep working too.
namespace LiberianiaCasino
{
    using System.Collections.Generic;
    using System.Linq;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Settlements;
    using Eco.Shared.Localization;
    using Eco.Shared.Networking;

    public abstract class CasinoGameAction : GameAction, IUserGameAction
    {
        [Eco, LocDescription("The citizen doing it."), CanAutoAssign] public User Citizen { get; set; }
        [Eco, LocDescription("The bank account of the casino.")] public BankAccount CasinoAccount { get; set; }
        [Eco, LocDescription("The currency used.")] public Currency Currency { get; set; }

        /// <summary>Laws of the settlements the citizen belongs to, and of the settlement that owns the casino account.</summary>
        public override IEnumerable<Settlement> SettlementScopes
        {
            get
            {
                var list = new List<Settlement>();
                try { if (Citizen != null) list.AddRange(Citizen.AllCitizenships.Where(s => s != null)); } catch { }
                try { if (CasinoAccount?.Settlement != null) list.Add(CasinoAccount.Settlement); } catch { }
                return list.Distinct();
            }
        }
    }

    [Eco, LocCategory("Casino"), LocDescription("A citizen opened a casino (Liberiania Casino). Laws can prevent it, for example without a casino licence title.")]
    public class OpenCasino : CasinoGameAction
    {
    }

    [Eco, LocCategory("Casino"), LocDescription("A citizen bought lottery tickets at a casino (Liberiania Casino).")]
    public class BuyLotteryTickets : CasinoGameAction
    {
        [Eco, LocDescription("Number of tickets bought.")] public float Tickets { get; set; }
        [Eco, LocDescription("The money paid for the tickets.")] public float CurrencyAmount { get; set; }
    }

    [Eco, LocCategory("Casino"), LocDescription("A lottery of a casino was drawn (Liberiania Casino). The citizen is the casino owner. Use it to tax what the casino keeps.")]
    public class CasinoLotteryResult : CasinoGameAction
    {
        [Eco, LocDescription("Ticket money of this round.")] public float Stakes { get; set; }
        [Eco, LocDescription("Prizes paid out this round.")] public float Prizes { get; set; }
        [Eco, LocDescription("What the casino keeps from this round (its share).")] public float CasinoKeeps { get; set; }
    }

    [Eco, LocCategory("Casino"), LocDescription("A citizen won a prize at a casino (Liberiania Casino). The prize is before any gambling tax.")]
    public class WinGamblingPrize : CasinoGameAction
    {
        [Eco, LocDescription("The prize won, before gambling tax.")] public float Prize { get; set; }
    }
}
