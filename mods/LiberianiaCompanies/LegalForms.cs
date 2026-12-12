// Legal forms as data: ONE unit register for every form; the form sets the rules for joining, leaving,
// transfer, voting, profit, liability and listing. Servers edit, remove or add forms in the config.
// No Eco API in this file, so it can be unit tested on its own.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public enum ShareTransfer { None, BoardApproval, MemberVote, OfferToMembersFirst, Free }
    public enum VotingRule { BoardOnly, OneMemberOneVote, PerShare }
    public enum ProfitRule { None, PerShare, EqualPerMember, ByWagesPaid }
    public enum Liability { CompanyAccountOnly, OwnersToo }
    public enum Admission { FoundersOnly, BoardApproval, MemberVote, EmploymentContract, Open }
    public enum ExitRule { None, BuyBackAtBuyIn, BuyBackAtBookValue, SellToMembers, SellOnMarket }
    public enum Surplus { ToMembersPerShare, ToMembersEqually, ToTreasuryOrFoundation }
    public enum Decision { Ordinary, Board, Dividend, NewShares, ChangeForm, ApplyForListing, Delist, Dissolve }

    public class LegalForm
    {
        public string Key { get; set; } = "";
        public string DisplayName { get; set; } = "";
        // ownership
        public bool HasShares { get; set; }
        public ShareTransfer Transfer { get; set; } = ShareTransfer.None;
        /// <summary>Cap on the share of all units one member may hold (1.0 = no cap).</summary>
        public double MaxStakePerMember { get; set; } = 1.0;
        /// <summary>May another company hold units (holding structures)?</summary>
        public bool CompaniesMayHoldUnits { get; set; } = true;
        // people
        public Admission Admission { get; set; } = Admission.FoundersOnly;
        public ExitRule Exit { get; set; } = ExitRule.None;
        public int MinMembers { get; set; } = 1;
        public int MaxMembers { get; set; } = 0;              // 0 = no limit
        // decisions
        public VotingRule Voting { get; set; } = VotingRule.BoardOnly;
        /// <summary>Majority needed per kind of decision (0.5 = more than half of the votes cast). Missing = 0.5.</summary>
        public Dictionary<Decision, double> Majority { get; set; } = new Dictionary<Decision, double>();
        /// <summary>Share of all votes that must take part, so a few active members cannot decide for an absent majority (0 = none).</summary>
        public double Quorum { get; set; } = 0;
        /// <summary>Members who were offline longer than this many days do not count towards the quorum (0 = everyone counts).</summary>
        public int AbsentAfterDays { get; set; } = 0;
        // money
        public ProfitRule Profit { get; set; } = ProfitRule.None;
        /// <summary>Share of every payout that must stay in the company as a reserve.</summary>
        public double RetainShare { get; set; } = 0;
        public Liability Liability { get; set; } = Liability.CompanyAccountOnly;
        public bool CanGoInsolvent { get; set; }
        public Surplus OnDissolution { get; set; } = Surplus.ToMembersPerShare;
        public double MinCapital { get; set; }
        public double FoundingFee { get; set; }
        // openness
        public bool PublicBooks { get; set; }
        /// <summary>May apply for a listing (the opt-in step). The order book also needs an accepted listing.</summary>
        public bool MayList { get; set; }
        /// <summary>Forms this one may change into after a ChangeForm decision.</summary>
        public List<string> MayConvertTo { get; set; } = new List<string>();

        public double MajorityFor(Decision d) => Majority != null && Majority.TryGetValue(d, out var m) ? m : 0.5;

        public static List<LegalForm> Presets() => new List<LegalForm>
        {
            new LegalForm { Key = "sole", DisplayName = "Sole proprietorship", HasShares = false, MaxMembers = 1, Liability = Liability.OwnersToo,
                MayConvertTo = { "partner", "private" } },
            new LegalForm { Key = "partner", DisplayName = "Partnership", HasShares = true, Transfer = ShareTransfer.MemberVote, Admission = Admission.MemberVote, Exit = ExitRule.SellToMembers,
                MinMembers = 2, Voting = VotingRule.OneMemberOneVote, Profit = ProfitRule.PerShare, Liability = Liability.OwnersToo,
                Majority = { { Decision.ChangeForm, 1.0 }, { Decision.Dissolve, 1.0 } }, MayConvertTo = { "private", "coop" } },
            new LegalForm { Key = "coop", DisplayName = "Cooperative", HasShares = true, Transfer = ShareTransfer.None, Admission = Admission.EmploymentContract, Exit = ExitRule.BuyBackAtBuyIn,
                MinMembers = 3, MaxStakePerMember = 0.34, CompaniesMayHoldUnits = false, Voting = VotingRule.OneMemberOneVote, Quorum = 0.5, AbsentAfterDays = 14,
                Profit = ProfitRule.ByWagesPaid, RetainShare = 0.2, OnDissolution = Surplus.ToMembersEqually,
                Majority = { { Decision.ChangeForm, 2.0 / 3 }, { Decision.Dissolve, 2.0 / 3 } }, MayConvertTo = { "private" } },
            new LegalForm { Key = "private", DisplayName = "Private limited company", HasShares = true, Transfer = ShareTransfer.OfferToMembersFirst, Admission = Admission.BoardApproval, Exit = ExitRule.SellToMembers,
                Voting = VotingRule.PerShare, Profit = ProfitRule.PerShare, MinCapital = 100,
                Majority = { { Decision.ChangeForm, 2.0 / 3 }, { Decision.NewShares, 2.0 / 3 }, { Decision.Dissolve, 2.0 / 3 } }, MayConvertTo = { "public", "coop" } },
            new LegalForm { Key = "public", DisplayName = "Public company", HasShares = true, Transfer = ShareTransfer.Free, Admission = Admission.Open, Exit = ExitRule.SellOnMarket,
                Voting = VotingRule.PerShare, Profit = ProfitRule.PerShare, CanGoInsolvent = true, PublicBooks = true, MayList = true, MinCapital = 1000,
                Majority = { { Decision.ApplyForListing, 2.0 / 3 }, { Decision.Delist, 0.75 }, { Decision.ChangeForm, 0.75 }, { Decision.Dissolve, 0.75 } }, MayConvertTo = { "private" } },
            new LegalForm { Key = "foundation", DisplayName = "Foundation", HasShares = false, Admission = Admission.BoardApproval, Profit = ProfitRule.None, PublicBooks = true,
                OnDissolution = Surplus.ToTreasuryOrFoundation },
            new LegalForm { Key = "association", DisplayName = "Association", HasShares = true, Transfer = ShareTransfer.None, Admission = Admission.Open, Exit = ExitRule.None, MaxStakePerMember = 0.34,
                CompaniesMayHoldUnits = false, Voting = VotingRule.OneMemberOneVote, Quorum = 0.3, AbsentAfterDays = 14, Profit = ProfitRule.None, OnDissolution = Surplus.ToTreasuryOrFoundation },
        };
    }

    public static class LegalFormRules
    {
        public static Dictionary<string, double> Votes(LegalForm form, IReadOnlyDictionary<string, long> holdings, IEnumerable<string> board)
        {
            switch (form.Voting)
            {
                case VotingRule.PerShare: return holdings.Where(h => h.Value > 0).ToDictionary(h => h.Key, h => (double)h.Value);
                case VotingRule.OneMemberOneVote: return holdings.Where(h => h.Value > 0).ToDictionary(h => h.Key, h => 1.0);
                default: return (board ?? Enumerable.Empty<string>()).Distinct().ToDictionary(b => b, b => 1.0);
            }
        }

        /// <summary>Outcome of a vote. ballots: voter -> yes/no. absent: members who have been away too long (ignored for the quorum, their votes still count if cast).</summary>
        public static (bool Passed, string Why) Tally(LegalForm form, Decision decision, IReadOnlyDictionary<string, double> votes, IReadOnlyDictionary<string, bool> ballots, ISet<string> absent)
        {
            double eligible = votes.Where(v => absent == null || !absent.Contains(v.Key) || ballots.ContainsKey(v.Key)).Sum(v => v.Value);
            double yes = 0, no = 0;
            foreach (var b in ballots) if (votes.TryGetValue(b.Key, out var w)) { if (b.Value) yes += w; else no += w; }
            if (eligible <= 0 || yes + no <= 0) return (false, "No valid votes.");
            if ((yes + no) / eligible + 1e-9 < form.Quorum) return (false, "Quorum not reached.");
            var need = form.MajorityFor(decision);
            var share = yes / (yes + no);
            // Unanimous means every eligible vote said yes, not merely that nobody who showed up objected.
            bool passed = need >= 1.0 ? no <= 0 && yes + 1e-9 >= eligible : share > need - 1e-9 && (need > 0.5 || yes > no);
            return (passed, passed ? "Passed." : "Majority not reached.");
        }

        /// <summary>Split a payout after the reserve. wagesPaid: member -> wages received in the period (ByWagesPaid only). Rounds down to cents.</summary>
        public static (Dictionary<string, double> Payouts, double Retained) SplitProfit(LegalForm form, double amount, IReadOnlyDictionary<string, long> holdings, IReadOnlyDictionary<string, double> wagesPaid)
        {
            var result = new Dictionary<string, double>();
            if (amount <= 0 || form.Profit == ProfitRule.None) return (result, Math.Max(0, amount));
            var pot = amount * (1 - Math.Min(1, Math.Max(0, form.RetainShare)));
            Dictionary<string, double> weights;
            switch (form.Profit)
            {
                case ProfitRule.PerShare: weights = holdings.Where(h => h.Value > 0).ToDictionary(h => h.Key, h => (double)h.Value); break;
                case ProfitRule.EqualPerMember: weights = holdings.Where(h => h.Value > 0).ToDictionary(h => h.Key, h => 1.0); break;
                default: weights = (wagesPaid ?? new Dictionary<string, double>()).Where(w => w.Value > 0 && holdings.TryGetValue(w.Key, out var u) && u > 0).ToDictionary(w => w.Key, w => w.Value); break;
            }
            var total = weights.Values.Sum();
            if (total <= 0) return (result, amount);
            foreach (var w in weights) result[w.Key] = Math.Floor(pot * w.Value / total * 100.0) / 100.0;
            return (result, Math.Round(amount - result.Values.Sum(), 2));
        }

        /// <summary>null when allowed, otherwise the reason.</summary>
        public static string TransferBlockedBecause(LegalForm form, IReadOnlyDictionary<string, long> holdings, string from, string to, long units, bool toIsCompany, bool boardApproved, bool membersApproved, bool offeredToMembersFirst)
        {
            if (!form.HasShares) return "This legal form has no shares.";
            if (units <= 0 || !holdings.TryGetValue(from, out var has) || has < units) return "Not enough units.";
            if (toIsCompany && !form.CompaniesMayHoldUnits) return "Only people can be members of this legal form.";
            bool newMember = !holdings.TryGetValue(to, out var toHas) || toHas <= 0;
            switch (form.Transfer)
            {
                case ShareTransfer.None: return "Units of this legal form cannot be transferred; leave and let the company buy them back.";
                case ShareTransfer.BoardApproval: if (!boardApproved) return "The board must approve this transfer."; break;
                case ShareTransfer.MemberVote: if (!membersApproved) return "The members must approve this transfer by vote."; break;
                case ShareTransfer.OfferToMembersFirst: if (newMember && !offeredToMembersFirst) return "Offer the units to the existing members first."; break;
            }
            int members = holdings.Count(h => h.Value > 0);
            if (newMember && form.MaxMembers > 0 && members + (has == units ? 0 : 1) > form.MaxMembers) return "This legal form allows no more members.";
            var all = holdings.Values.Sum();
            if (all > 0 && (toHas + units) / (double)all > form.MaxStakePerMember + 1e-9) return "This would exceed the maximum stake per member.";
            return null;
        }

        /// <summary>What a leaving member receives per unit under the form's exit rule; null = units cannot be handed in.</summary>
        public static double? ExitPricePerUnit(LegalForm form, double buyInPerUnit, double bookValue, long totalUnits)
        {
            switch (form.Exit)
            {
                case ExitRule.BuyBackAtBuyIn: return buyInPerUnit;
                case ExitRule.BuyBackAtBookValue: return totalUnits > 0 ? Math.Max(0, bookValue) / totalUnits : 0;
                default: return null;
            }
        }

        /// <summary>Unpaid debts: how much each owner owes when the form makes owners liable too. Empty for limited forms.</summary>
        public static Dictionary<string, double> OwnersShareOfDebt(LegalForm form, double unpaid, IReadOnlyDictionary<string, long> holdings, string soleOwner)
        {
            var result = new Dictionary<string, double>();
            if (unpaid <= 0 || form.Liability != Liability.OwnersToo) return result;
            var owners = holdings.Where(h => h.Value > 0).ToList();
            if (owners.Count == 0) { if (!string.IsNullOrEmpty(soleOwner)) result[soleOwner] = Math.Round(unpaid, 2); return result; }
            var total = owners.Sum(o => (double)o.Value);
            foreach (var o in owners) result[o.Key] = Math.Round(unpaid * o.Value / total, 2);
            return result;
        }

        public static string ConversionBlockedBecause(LegalForm from, LegalForm to, int members, double capital, bool listed)
        {
            if (!from.MayConvertTo.Contains(to.Key)) return from.DisplayName + " cannot change into " + to.DisplayName + ".";
            if (listed && !to.MayList) return "Delist first.";
            if (members < to.MinMembers) return to.DisplayName + " needs at least " + to.MinMembers + " members.";
            if (to.MaxMembers > 0 && members > to.MaxMembers) return to.DisplayName + " allows at most " + to.MaxMembers + " members.";
            if (capital + 0.005 < to.MinCapital) return to.DisplayName + " needs a capital of at least " + to.MinCapital + ".";
            return null;
        }

        public static bool MayTradeOnExchange(LegalForm form, bool listingAccepted) => form.HasShares && form.MayList && form.Transfer == ShareTransfer.Free && listingAccepted;
    }
}
