// 0.10.0: units for sale. A member offers units for a price to one player or to all members; the buyer accepts in /companies.
// The legal form decides what happens then: a vote of the members (partnership), the members' right of first refusal (private
// limited company), or the sale goes through at once. Money moves as an ordinary Eco transfer from buyer to seller (taxes and laws
// apply); the units move right after. Never units without payment, never payment without units: if the units cannot move after
// the payment, the money goes straight back. Leaving a form with "SellToMembers" means offering all your units to the members.
// Switched on with UnitsEnabled (off by default); nothing here runs while it is off.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Players;

    /// <summary>Units one member offers for sale.</summary>
    public class UnitOffer
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Seller { get; set; } = "";
        /// <summary>The player who may buy; "" = any member of the company.</summary>
        public string Buyer { get; set; } = "";
        public long Units { get; set; }
        public double PricePerUnit { get; set; }
        public string Created { get; set; } = "";
        /// <summary>Private limited company: until this time (yyyy-MM-dd HH:mm) only members may accept an offer made to an outsider.</summary>
        public string MembersFirstUntil { get; set; } = "";
        /// <summary>The seller leaves the company when this offer is accepted (exit rule SellToMembers).</summary>
        public bool Leaving { get; set; }
        public bool Done { get; set; }
        public string Outcome { get; set; } = "";
    }

    /// <summary>What happened to a payment. Paid and Skipped (nothing to pay) both mean "carry on"; Refused and Error mean "stop".</summary>
    public enum PayStatus { Paid, Skipped, Refused, Error }

    public struct PayResult
    {
        public PayStatus Status;
        public string Message;
        public bool Ok => this.Status == PayStatus.Paid || this.Status == PayStatus.Skipped;
        public static PayResult Paid() => new PayResult { Status = PayStatus.Paid, Message = null };
        public static PayResult Skipped(string why = null) => new PayResult { Status = PayStatus.Skipped, Message = why };
        public static PayResult Refused(string why) => new PayResult { Status = PayStatus.Refused, Message = why };
        public static PayResult Failed(string why) => new PayResult { Status = PayStatus.Error, Message = why };
    }

    public static partial class Companies
    {
        static List<UnitOffer> Offers { get { if (D.Offers == null) D.Offers = new List<UnitOffer>(); return D.Offers; } }

        public static double OfferTotal(UnitOffer o) => Math.Round(o.Units * o.PricePerUnit, 2);

        static bool SameName(string a, string b) => string.Equals(a ?? "", b ?? "", StringComparison.OrdinalIgnoreCase);

        static DateTime? ParseStamp(string s) =>
            DateTime.TryParseExact(s ?? "", "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var t) ? t : (DateTime?)null;

        static bool MembersFirstActive(UnitOffer o) { var t = ParseStamp(o.MembersFirstUntil); return t != null && DateTime.Now < t.Value; }

        /// <summary>Open offers of a company.</summary>
        public static List<UnitOffer> OffersOf(Company c) => Offers.Where(o => !o.Done && o.CompanyId == c.Id).ToList();

        /// <summary>null when the user may accept this offer now, otherwise why not.</summary>
        public static string CannotAcceptBecause(UnitOffer o, Company c, LegalForm f, User user)
        {
            if (o.Done) return "This offer is closed.";
            if (SameName(o.Seller, user.Name)) return "This is your own offer.";
            bool member = IsMember(c, f, user);
            if (o.Buyer == "") return member ? null : "This offer is for the members of " + c.Name + " only.";
            if (SameName(o.Buyer, user.Name)) return MembersFirstActive(o) && !member ? "The members of " + c.Name + " have first refusal until " + o.MembersFirstUntil + "; after that you can accept." : null;
            if (member && MembersFirstActive(o)) return null;     // right of first refusal: a member may step in at the same terms
            return "This offer is for " + o.Buyer + ".";
        }

        /// <summary>Offers this user can accept right now, over all companies.</summary>
        public static List<UnitOffer> OffersFor(User user)
        {
            var result = new List<UnitOffer>();
            foreach (var o in Offers.Where(x => !x.Done))
            {
                var c = D.Companies.FirstOrDefault(x => x.Id == o.CompanyId && !x.Closed); var f = c == null ? null : Form(c.Form);
                if (c != null && f != null && CannotAcceptBecause(o, c, f, user) == null) result.Add(o);
            }
            return result;
        }

        public static string OfferLine(UnitOffer o)
        {
            var c = D.Companies.FirstOrDefault(x => x.Id == o.CompanyId);
            return "#" + o.Id + " " + (c?.Name ?? "?") + ": " + o.Units + " units of " + o.Seller + " for " + Money(o.PricePerUnit) + " each (" + Money(OfferTotal(o)) + " " + (c?.Currency ?? "") + " in all), "
                 + (o.Buyer == "" ? "for any member" : "for " + o.Buyer + (MembersFirstActive(o) ? ", members first until " + o.MembersFirstUntil : ""))
                 + (o.Leaving ? ", the seller leaves the company" : "");
        }

        /// <summary>A member offers units for sale. buyer = "" offers them to every member.</summary>
        public static string Offer(User user, string company, long units, double pricePerUnit, string buyer, bool leaving = false)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!S.UnitsEnabled) return "Trading units is not switched on yet on this server.";
                if (!f.HasShares) return f.DisplayName + " has no units.";
                if (f.Transfer == ShareTransfer.None) return "Units of a " + f.DisplayName.ToLowerInvariant() + " cannot be sold; leave and let the company buy them back.";
                long has = c.Units.TryGetValue(user.Name, out var h) ? h : 0;
                if (has <= 0) return "You hold no units of " + c.Name + ".";
                if (units <= 0 || units > has) return "You hold " + has + " units; offer between 1 and " + has + ".";
                long alreadyOffered = OffersOf(c).Where(o => SameName(o.Seller, user.Name)).Sum(o => o.Units);
                if (alreadyOffered + units > has) return "You already offer " + alreadyOffered + " of your " + has + " units; withdraw an offer first.";
                if (pricePerUnit < 0 || double.IsNaN(pricePerUnit) || double.IsInfinity(pricePerUnit)) return "Give a price of 0 or more per unit.";
                if (pricePerUnit > 0 && (string.IsNullOrEmpty(c.Currency) || Cur(c.Currency) == null)) return c.Name + " has no currency, so units can only be handed over for free.";
                User target = null; string to = "";
                if (!string.IsNullOrWhiteSpace(buyer))
                {
                    target = UserByName(buyer); if (target == null) return "Player not found.";
                    if (SameName(target.Name, user.Name)) return "You cannot sell units to yourself.";
                    to = target.Name;
                    var why = LegalFormRules.TransferBlockedBecause(f, c.Units, user.Name, target.Name, units, false, true, true, true);
                    if (why != null) return "Not offered: " + why;
                }
                else if (Holdings(c, f).Count(m => !SameName(m.Key, user.Name)) == 0) return "There is no other member to offer the units to. Name a player instead.";
                var o = new UnitOffer { Id = D.NextId++, CompanyId = c.Id, Seller = user.Name, Buyer = to, Units = units, PricePerUnit = Math.Round(pricePerUnit, 2), Created = Now, Leaving = leaving };
                bool outsider = target != null && !IsMember(c, f, target);
                if (outsider && f.Transfer == ShareTransfer.OfferToMembersFirst && S.MembersFirstHours > 0)
                    o.MembersFirstUntil = DateTime.Now.AddHours(S.MembersFirstHours).ToString("yyyy-MM-dd HH:mm");
                Offers.Add(o);
                LogLine(c, "offer #" + o.Id + " by " + user.Name + ": " + units + " units at " + Money(o.PricePerUnit) + (to == "" ? " to any member" : " to " + to) + (leaving ? " (leaving)" : ""));
                try { if (target != null) target.Player?.InfoBoxLocStr(user.Name + " offers you " + units + " units of " + c.Name + " for " + Money(OfferTotal(o)) + " " + c.Currency + ". Type /companies to accept or decline."); } catch { }
                CompaniesPlugin.SaveData();
                string how = f.Transfer == ShareTransfer.MemberVote ? " When the buyer accepts, the members vote on the sale." :
                             f.Transfer == ShareTransfer.BoardApproval ? " When the buyer accepts, the board votes on the sale." :
                             o.MembersFirstUntil != "" ? " The members of " + c.Name + " may take it at the same terms until " + o.MembersFirstUntil + "; after that " + to + " can accept." : "";
                return "Offer #" + o.Id + ": " + units + " units of " + c.Name + " for " + Money(o.PricePerUnit) + " " + c.Currency + " each (" + Money(OfferTotal(o)) + " in all) to " + (to == "" ? "any member" : to) + "." + how
                     + (S.OfferHours > 0 ? " It expires after " + Money(S.OfferHours) + " hours unless withdrawn." : "");
            }
        }

        public static string Withdraw(User user, int offerId)
        {
            lock (CompaniesPlugin.Lock)
            {
                var o = Offers.FirstOrDefault(x => x.Id == offerId && !x.Done);
                if (o == null) return "No open offer with that number.";
                var c = D.Companies.FirstOrDefault(x => x.Id == o.CompanyId);
                if (!SameName(o.Seller, user.Name) && !user.IsAdmin) return "Only the seller can withdraw this offer.";
                o.Done = true; o.Outcome = "withdrawn by " + user.Name;
                if (c != null) LogLine(c, "offer #" + o.Id + " withdrawn by " + user.Name);
                CompaniesPlugin.SaveData();
                return "Offer #" + o.Id + " is withdrawn.";
            }
        }

        /// <summary>The buyer accepts. Depending on the legal form the sale goes through now, or becomes a proposal the members or the board vote on.</summary>
        public static string Accept(User user, int offerId)
        {
            lock (CompaniesPlugin.Lock)
            {
                if (!S.UnitsEnabled) return "Trading units is not switched on yet on this server.";
                var o = Offers.FirstOrDefault(x => x.Id == offerId && !x.Done);
                if (o == null) return "No open offer with that number.";
                var c = D.Companies.FirstOrDefault(x => x.Id == o.CompanyId && !x.Closed); var f = c == null ? null : Form(c.Form);
                if (c == null || f == null) return "That company no longer exists.";
                var why = CannotAcceptBecause(o, c, f, user); if (why != null) return why;
                bool member = IsMember(c, f, user);
                var hard = LegalFormRules.TransferBlockedBecause(f, c.Units, o.Seller, user.Name, o.Units, false, true, true, true);
                if (hard != null) { o.Done = true; o.Outcome = "failed: " + hard; CompaniesPlugin.SaveData(); return "This sale is not possible any more: " + hard; }
                if (D.Proposals.Any(p => !p.Done && p.What == "sale" && p.Units == o.Id)) return "The sale is already waiting for the vote.";
                string result;
                if (f.Transfer == ShareTransfer.MemberVote || f.Transfer == ShareTransfer.BoardApproval)
                {
                    var total = OfferTotal(o);
                    result = "You accepted offer #" + o.Id + ". " + Propose(user, c, f, f.Transfer == ShareTransfer.BoardApproval ? Decision.Board : Decision.Ordinary, "sale", o.Seller, user.Name, total, o.Id,
                             "sale of " + o.Units + " units from " + o.Seller + " to " + user.Name + " for " + Money(total) + " " + c.Currency + (o.Leaving ? " (" + o.Seller + " leaves)" : ""))
                           + " You pay when the vote passes; keep " + Money(total) + " " + c.Currency + " on your account.";
                }
                else result = Settle(o, c, f, user, !member || !MembersFirstActive(o));
                CompaniesPlugin.SaveData();
                return result;
            }
        }

        /// <summary>Pay and move the units. Called at acceptance, or when the vote on the sale passes.</summary>
        static string Settle(UnitOffer o, Company c, LegalForm f, User buyer, bool offeredToMembersFirst)
        {
            if (o.Done) return "Offer #" + o.Id + " is closed (" + o.Outcome + ").";
            var seller = UserByName(o.Seller);
            if (seller == null) { o.Done = true; o.Outcome = "seller not found"; return "Not sold: the seller was not found."; }
            var why = LegalFormRules.TransferBlockedBecause(f, c.Units, seller.Name, buyer.Name, o.Units, false, true, true, offeredToMembersFirst);
            if (why != null) { o.Done = true; o.Outcome = "failed: " + why; return "Not sold: " + why; }
            double total = OfferTotal(o); var cur = Cur(c.Currency);
            if (total > 0)
            {
                var pay = TryPay(buyer.BankAccount, seller.BankAccount, cur, total, "Units of " + c.Name + " (#" + o.Id + ")", buyer);
                if (!pay.Ok) return "Not sold: " + Money(total) + " " + c.Currency + " could not be paid (" + pay.Message + "). The offer stays open.";
            }
            // the money has moved; now the units. Should that fail after all, the money goes straight back.
            try { MoveUnits(c, seller.Name, buyer.Name, o.Units); }
            catch (Exception e)
            {
                if (total > 0) TryPay(seller.BankAccount, buyer.BankAccount, cur, total, "Refund units of " + c.Name + " (#" + o.Id + ")", null);
                o.Done = true; o.Outcome = "failed: " + e.Message;
                return "Not sold: the units could not be moved (" + e.Message + "); the payment was returned.";
            }
            o.Done = true; o.Outcome = "sold to " + buyer.Name + (total > 0 ? " for " + Money(total) : "");
            LogLine(c, o.Units + " units from " + seller.Name + " to " + buyer.Name + (total > 0 ? " for " + Money(total) + " " + c.Currency : " for free") + " (offer #" + o.Id + ")");
            foreach (var other in OffersOf(c).Where(x => SameName(x.Seller, seller.Name) && !c.Units.ContainsKey(seller.Name))) { other.Done = true; other.Outcome = "seller has no units left"; }
            string left = "";
            if (o.Leaving && !c.Units.ContainsKey(seller.Name)) left = " " + FinishLeaving(c, f, seller);
            try { seller.Player?.InfoBoxLocStr(buyer.Name + " bought " + o.Units + " units of " + c.Name + (total > 0 ? " for " + Money(total) + " " + c.Currency : "") + "." + left); } catch { }
            return "You bought " + o.Units + " units of " + c.Name + " from " + seller.Name + (total > 0 ? " for " + Money(total) + " " + c.Currency : "") + ". You now hold " + c.Units[buyer.Name] + " of " + c.Units.Values.Sum() + " units." + left;
        }

        /// <summary>The seller's last units are sold: take them off the board and close their dues. Returns a short note.</summary>
        static string FinishLeaving(Company c, LegalForm f, User who)
        {
            c.Board.RemoveAll(b => SameName(b, who.Name));                     // someone who sold all units is no longer on the board
            if (c.Board.Count == 0 && Holdings(c, f).Count > 0) c.Board.Add(Holdings(c, f).Keys.First());
            try { var account = Account(c); if (account != null && !c.Board.Contains(who.Name, StringComparer.OrdinalIgnoreCase)) account.DualPermissions.ManagerSet.Remove(who); } catch { }
            string owed = c.Dues.TryGetValue(who.Name, out var dues) && dues.Owed >= 0.01 ? " (membership fee still owed: " + Money(dues.Owed) + ")" : "";
            c.Dues.Remove(who.Name);
            LogLine(c, who.Name + " left after selling the last units" + owed);
            return who.Name + " has left " + c.Name + "." + owed;
        }

        /// <summary>Close offers whose time is up or whose seller lost the units. Called from Sweep.</summary>
        public static bool SweepOffers()
        {
            bool changed = false;
            foreach (var o in Offers.Where(x => !x.Done).ToList())
            {
                var c = D.Companies.FirstOrDefault(x => x.Id == o.CompanyId && !x.Closed);
                string outcome = null;
                if (c == null) outcome = "company gone";
                else if (!c.Units.TryGetValue(o.Seller, out var has) || has < o.Units) outcome = "seller no longer holds these units";
                else if (S.OfferHours > 0) { var t = ParseStamp(o.Created); if (t != null && (DateTime.Now - t.Value).TotalHours >= S.OfferHours && !D.Proposals.Any(p => !p.Done && p.What == "sale" && p.Units == o.Id)) outcome = "expired"; }
                if (outcome == null) continue;
                o.Done = true; o.Outcome = outcome; changed = true;
                if (c != null) LogLine(c, "offer #" + o.Id + " closed: " + outcome);
            }
            if (Offers.Count > 300) { var old = new HashSet<UnitOffer>(Offers.Where(x => x.Done).Take(Offers.Count - 200)); Offers.RemoveAll(old.Contains); changed = true; }
            return changed;
        }

        public static string OffersText(Company c, LegalForm f, User user)
        {
            var sb = new StringBuilder();
            long all = c.Units.Values.Sum(); long mine = c.Units.TryGetValue(user.Name, out var h) ? h : 0;
            sb.AppendLine("<b>Units of " + c.Name + "</b>: " + all + " in all; you hold " + mine + (all > 0 ? " (" + Math.Round(100.0 * mine / all, 1) + " %)" : "") + ".");
            sb.AppendLine("Transfer rule of a " + f.DisplayName.ToLowerInvariant() + ": " + TransferRuleText(f) + (c.BuyIn > 0 ? " Buy-in for new members: " + Money(c.BuyIn) + " " + c.Currency + " per unit." : ""));
            var open = OffersOf(c);
            sb.AppendLine();
            sb.AppendLine(open.Count == 0 ? "No units are on offer right now." : "On offer:");
            foreach (var o in open) sb.AppendLine("  " + OfferLine(o) + (CannotAcceptBecause(o, c, f, user) == null ? "  <- you can accept this" : ""));
            sb.AppendLine();
            sb.AppendLine("Payment is an ordinary Eco transfer from buyer to seller (taxes and laws apply); the units move right after. " + (S.OfferHours > 0 ? "An offer expires after " + Money(S.OfferHours) + " hours." : ""));
            return sb.ToString();
        }

        public static string TransferRuleText(LegalForm f)
        {
            switch (f.Transfer)
            {
                case ShareTransfer.None: return "units cannot be sold or handed over; a member leaves and the company buys the units back.";
                case ShareTransfer.BoardApproval: return "every sale needs the yes of the board.";
                case ShareTransfer.MemberVote: return "every sale is voted on by the members.";
                case ShareTransfer.OfferToMembersFirst: return "units sold to an outsider are first offered to the members" + (S.MembersFirstHours > 0 ? " for " + Money(S.MembersFirstHours) + " hours" : "") + "; sales between members go through at once.";
                default: return "units can be sold freely.";
            }
        }
    }
}
