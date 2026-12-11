// The lottery itself, without Eco API: tickets, pot, draw and prize split. Easy to test.
namespace LiberianiaCasino
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class LotteryDraw
    {
        public double Pot;          // all ticket money of this round (+ rollover)
        public double CasinoCut;    // what the casino keeps
        public double PrizePool;    // pot - cut
        public List<(string Player, double Prize, int Place)> Winners = new List<(string, double, int)>();
        public double RollOver;     // prize money nobody won (fewer players than prizes), carried to the next round
    }

    public static class LotteryRules
    {
        public const int MaxPrizes = 5;

        public static string CheckSplit(List<double> split)
        {
            if (split == null || split.Count == 0) return "at least one prize";
            if (split.Count > MaxPrizes) return "at most " + MaxPrizes + " prizes";
            if (split.Any(s => s <= 0)) return "every prize needs a share above 0";
            if (Math.Abs(split.Sum() - 100) > 0.01) return "the shares must add up to 100%";
            return null;
        }

        /// <summary>Draws winners: every ticket is one chance; one player wins at most one prize.</summary>
        /// <param name="cutBase">What the casino's share is taken from: this round's ticket money (a rollover is not taxed twice). Default: the whole pot.</param>
        public static LotteryDraw Draw(Dictionary<string, int> tickets, double pot, double casinoCutPercent, List<double> split, Random rng, double cutBase = -1)
        {
            var d = new LotteryDraw { Pot = Math.Max(0, pot) };
            d.CasinoCut = Math.Round(Math.Min(d.Pot, cutBase < 0 ? d.Pot : cutBase) * Math.Clamp(casinoCutPercent, 0, 100) / 100.0, 2);
            d.PrizePool = d.Pot - d.CasinoCut;
            var pool = new List<string>();
            foreach (var kv in tickets.Where(t => t.Value > 0).OrderBy(t => t.Key, StringComparer.OrdinalIgnoreCase))
                for (int i = 0; i < kv.Value; i++) pool.Add(kv.Key);
            var won = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            double paid = 0;
            for (int place = 0; place < split.Count; place++)
            {
                var left = pool.Where(p => !won.Contains(p)).ToList();
                if (left.Count == 0) break;
                var who = left[rng.Next(left.Count)];
                won.Add(who);
                double prize = place == split.Count - 1 && won.Count == split.Count
                    ? Math.Round(d.PrizePool - paid, 2)                       // last prize takes the rounding rest
                    : Math.Round(d.PrizePool * split[place] / 100.0, 2);
                paid += prize;
                d.Winners.Add((who, prize, place + 1));
            }
            d.RollOver = Math.Round(Math.Max(0, d.PrizePool - paid), 2);
            return d;
        }

        /// <summary>Chance to win a prize with n of total tickets (for the info screen).</summary>
        public static double ChanceFirst(int mine, int total) => total <= 0 ? 0 : (double)mine / total;
    }
}
