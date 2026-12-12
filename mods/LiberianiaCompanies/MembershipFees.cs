// Membership fees as building blocks, the same way as the wage rules:
//   membership costs [amount] [once | every [hours]]
// The members decide the fee by vote; every change (also an increase) is a new vote.
// No Eco API in this file, so it can be unit tested on its own.
namespace LiberianiaCompanies
{
    using System;
    using System.Globalization;

    public class FeeRule
    {
        /// <summary>What membership costs (0 = no fee).</summary>
        public double Amount { get; set; }
        /// <summary>false: paid once, on joining. true: paid by every member at the start of every period.</summary>
        public bool Periodic { get; set; }
        /// <summary>Length of one period in real hours (periodic fees only).</summary>
        public double PeriodHours { get; set; } = 168;

        public bool Active => this.Amount > 0;

        public string Describe(string currency) =>
            !this.Active ? "no membership fee"
            : this.Amount.ToString("0.##", CultureInfo.InvariantCulture) + " " + currency + (this.Periodic ? " every " + Period(this.PeriodHours) + ", from every member" : " once, on joining");

        public static string Period(double hours)
        {
            if (hours == 24) return "day";
            if (hours == 168) return "week";
            if (hours == 720) return "30 days";
            if (hours > 24 && hours % 24 == 0) return (hours / 24).ToString("0", CultureInfo.InvariantCulture) + " days";
            return hours == 1 ? "hour" : hours.ToString("0.##", CultureInfo.InvariantCulture) + " hours";
        }
    }

    /// <summary>What one member paid and owes.</summary>
    public class MemberDues
    {
        public string Since { get; set; } = "";
        /// <summary>When the next period becomes due (UTC).</summary>
        public DateTime NextDue { get; set; } = DateTime.MinValue;
        /// <summary>Last time the member was seen online (UTC); periods that fall due long after this are not charged.</summary>
        public DateTime LastSeen { get; set; } = DateTime.MinValue;
        public double Owed { get; set; }
        public double PaidTotal { get; set; }
    }

    public static class MembershipFees
    {
        /// <summary>A member never owes more than this many periods; older arrears are not added.</summary>
        public const int MaxArrearsPeriods = 12;

        /// <summary>null when the rule is fine, otherwise what is wrong with it.</summary>
        public static string Check(double amount, bool periodic, double hours)
        {
            if (double.IsNaN(amount) || amount < 0 || amount > 100000000) return "The amount must be 0 or more.";
            if (periodic && (double.IsNaN(hours) || hours < 1 || hours > 24 * 365)) return "The period must be between 1 hour and 365 days.";
            return null;
        }

        /// <summary>Add the periods that became due up to now and return what was added.
        /// The fee is due at the start of a period. A period that falls due more than pauseDays after the member was last seen is skipped (0 = never skip),
        /// so somebody who is away for a long time does not come back to a pile of arrears.</summary>
        public static double Accrue(FeeRule rule, MemberDues dues, DateTime now, int pauseDays)
        {
            if (rule == null || !rule.Active || !rule.Periodic) return 0;
            var period = TimeSpan.FromHours(Math.Max(1, rule.PeriodHours));
            if (dues.NextDue == DateTime.MinValue) dues.NextDue = now;
            if (dues.LastSeen == DateTime.MinValue) dues.LastSeen = now;
            double added = 0; int guard = 0;
            while (dues.NextDue <= now && guard++ < 100000)
            {
                bool away = pauseDays > 0 && dues.NextDue > dues.LastSeen.AddDays(pauseDays);
                if (!away && dues.Owed + added + rule.Amount <= rule.Amount * MaxArrearsPeriods + 1e-9) added += rule.Amount;
                dues.NextDue += period;
            }
            dues.Owed += added;
            return added;
        }

        /// <summary>What a new member pays on joining: the buy-in (forms with units) plus a one-time fee. A periodic fee starts with its first period right after joining.</summary>
        public static double JoinCost(FeeRule rule, double buyIn, bool hasUnits) =>
            (hasUnits ? Math.Max(0, buyIn) : 0) + (rule != null && rule.Active && !rule.Periodic ? rule.Amount : 0);

        /// <summary>Cost per hour of membership, to tell an increase from a decrease when the period changes too.</summary>
        public static double PerHour(FeeRule rule) => rule == null || !rule.Active || !rule.Periodic ? 0 : rule.Amount / Math.Max(1, rule.PeriodHours);
    }
}
