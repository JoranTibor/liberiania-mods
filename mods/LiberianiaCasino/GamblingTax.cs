// Kansspelbelasting (gambling tax) as building blocks, the way Eco builds laws.
// Pure rules, no Eco API: easy to test. The server sets the rules in Configs/LiberianiaCasino.eco.
namespace LiberianiaCasino
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>What a rule taxes.</summary>
    public enum TaxBase
    {
        /// <summary>The prize a player wins (as with Dutch lottery prizes).</summary>
        Prize,
        /// <summary>The part of a prize above the threshold.</summary>
        PrizeAboveThreshold,
        /// <summary>Every stake or ticket a player buys.</summary>
        Stake,
        /// <summary>What the casino keeps: stakes minus prizes (gross gaming result).</summary>
        CasinoResult,
    }

    /// <summary>Who pays the tax. The money always leaves the casino account; "Winner" means it comes off the prize.</summary>
    public enum TaxPayer { Winner, Casino }

    /// <summary>One rule: "[Percent]% of [Base] (above [Threshold]) for [Games], paid by [PaidBy]".</summary>
    public class TaxRule
    {
        public string Name { get; set; } = "Gambling tax";
        public bool Enabled { get; set; } = true;
        /// <summary>Games this rule covers: lottery, blackjack, slots, poker or * for all.</summary>
        public List<string> Games { get; set; } = new List<string> { "*" };
        public TaxBase Base { get; set; } = TaxBase.PrizeAboveThreshold;
        public double Percent { get; set; } = 0;
        public double Threshold { get; set; } = 0;
        public TaxPayer PaidBy { get; set; } = TaxPayer.Winner;

        public bool Covers(string game) => Enabled && Percent > 0 && Games != null &&
            Games.Any(g => g == "*" || string.Equals(g, game, StringComparison.OrdinalIgnoreCase));

        public string Describe(string currency)
        {
            string what = Base switch
            {
                TaxBase.Prize => "every prize",
                TaxBase.PrizeAboveThreshold => "the part of a prize above " + Money(Threshold) + " " + currency,
                TaxBase.Stake => "every stake and ticket",
                _ => "what the casino keeps (stakes minus prizes)",
            };
            return $"{Name}: {Money(Percent)}% of {what}, " + (Games == null || Games.Contains("*") ? "all games" : string.Join(", ", Games)) +
                   ", paid by the " + (PaidBy == TaxPayer.Winner ? "winner (taken off the prize)" : "casino") + ".";
        }

        public static string Money(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>The tax due on one event. Amounts are never negative and never more than the base.</summary>
    public struct TaxDue
    {
        public double FromWinner;
        public double FromCasino;
        public double Total => FromWinner + FromCasino;
        public List<string> Lines;
    }

    public static class GamblingTax
    {
        public const double MaxPercent = 100;

        public static string Check(TaxRule r)
        {
            if (r == null) return "empty rule";
            if (r.Percent < 0 || r.Percent > MaxPercent) return "percent must be 0 to 100";
            if (r.Threshold < 0) return "threshold cannot be negative";
            if (r.Games == null || r.Games.Count == 0) return "no games";
            return null;
        }

        /// <summary>Tax for one game event: a stake placed, a prize won, and what the casino kept.</summary>
        public static TaxDue For(IEnumerable<TaxRule> rules, string game, double stake, double prize, double casinoResult)
        {
            var due = new TaxDue { Lines = new List<string>() };
            if (rules == null) return due;
            foreach (var r in rules.Where(x => x != null && x.Covers(game) && Check(x) == null))
            {
                double baseAmount = r.Base switch
                {
                    TaxBase.Prize => Math.Max(0, prize),
                    TaxBase.PrizeAboveThreshold => Math.Max(0, prize - r.Threshold),
                    TaxBase.Stake => Math.Max(0, stake),
                    _ => Math.Max(0, casinoResult),
                };
                double t = Math.Round(baseAmount * r.Percent / 100.0, 2);
                if (t <= 0) continue;
                if (r.PaidBy == TaxPayer.Winner)
                {
                    // never more than what is left of the prize
                    t = Math.Min(t, Math.Max(0, prize - due.FromWinner));
                    due.FromWinner += t;
                }
                else due.FromCasino += t;
                if (t > 0) due.Lines.Add($"{r.Name}: {TaxRule.Money(t)}");
            }
            return due;
        }
    }
}
