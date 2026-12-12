// Wages as building blocks, the way Eco builds laws: a wage is a list of rules, and every rule reads
//   per [online | offline | always] [hours]  the employee gets  [formula]   when [conditions]
// The formula is plain arithmetic over values of the period, so a fixed amount, a percentage and a bonus are all the same thing.
// Eco's own title wages have two of these blocks (online hours or all hours, an amount per hour); this adds the rest.
// No Eco API in this file, so it can be unit tested on its own.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    public enum WageTime { Online, Offline, Always }

    public class WageRule
    {
        /// <summary>Which time fills the period.</summary>
        public WageTime Time { get; set; } = WageTime.Online;
        /// <summary>Length of one period in hours of that time.</summary>
        public double PerHours { get; set; } = 1;
        /// <summary>What one full period pays. Numbers, + - * / ( ), min(a,b), max(a,b) and the values listed in WageFormula.Values.</summary>
        public string Formula { get; set; } = "0";
        /// <summary>Condition: only time spent on a deed of the company fills the period.</summary>
        public bool OnlyOnCompanyDeed { get; set; }
        /// <summary>Condition: the period only pays when the employee did at least this many actions on company property in it.</summary>
        public int MinActions { get; set; }
        /// <summary>Condition: this rule pays at most this much per real day (0 = no cap).</summary>
        public double MaxPerDay { get; set; }

        public string Describe(string currency) =>
            "per " + Hours(PerHours) + " " + (Time == WageTime.Always ? "(online or offline)" : Time.ToString().ToLowerInvariant()) +
            (OnlyOnCompanyDeed ? " on a company deed" : "") + ": " + Formula + " " + currency +
            (MinActions > 0 ? ", only with " + MinActions + "+ actions on company property" : "") +
            (MaxPerDay > 0 ? ", at most " + MaxPerDay.ToString("0.##", CultureInfo.InvariantCulture) + " per day" : "");

        static string Hours(double h) => h == 1 ? "hour" : h.ToString("0.##", CultureInfo.InvariantCulture) + " hours";
    }

    /// <summary>Progress of one employee on one rule.</summary>
    public class WageProgress
    {
        /// <summary>Seconds counted towards the current period.</summary>
        public double Seconds { get; set; }
        /// <summary>Of those, seconds spent on a company deed.</summary>
        public double DeedSeconds { get; set; }
        public int Actions { get; set; }
        public string CapDay { get; set; } = "";
        public double PaidToday { get; set; }
    }

    public static class WageFormula
    {
        /// <summary>Values a formula may use, with what they mean.</summary>
        public static readonly Dictionary<string, string> Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "hours", "hours in the period" },
            { "deedshare", "share of the period spent on a company deed (0 to 1)" },
            { "actions", "actions done on company property in the period" },
            { "balance", "money in the company account right now" },
            { "employees", "number of employees of the company" },
            { "members", "number of members of the company" },
        };

        /// <summary>null when the formula is fine, otherwise what is wrong with it.</summary>
        public static string Check(string formula)
        {
            var vars = Values.Keys.ToDictionary(k => k, k => 1.0, StringComparer.OrdinalIgnoreCase);
            return TryEval(formula, vars, out _, out var error) ? null : error;
        }

        public static bool TryEval(string formula, IReadOnlyDictionary<string, double> vars, out double value, out string error)
        {
            value = 0; error = null;
            try
            {
                var p = new Parser(formula ?? "", vars);
                value = p.Expression();
                p.SkipSpace();
                if (!p.AtEnd) throw new FormatException("unexpected \"" + p.Rest + "\"");
                if (double.IsNaN(value) || double.IsInfinity(value)) throw new FormatException("the result is not a number");
                return true;
            }
            catch (FormatException e) { error = e.Message; return false; }
        }

        sealed class Parser
        {
            readonly string s; readonly IReadOnlyDictionary<string, double> vars; int i;
            public Parser(string text, IReadOnlyDictionary<string, double> v) { s = text; vars = v; }
            public bool AtEnd => i >= s.Length;
            public string Rest => s.Substring(i);
            public void SkipSpace() { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
            bool Take(char c) { SkipSpace(); if (i < s.Length && s[i] == c) { i++; return true; } return false; }

            public double Expression()
            {
                double v = Term();
                while (true) { if (Take('+')) v += Term(); else if (Take('-')) v -= Term(); else return v; }
            }
            double Term()
            {
                double v = Factor();
                while (true)
                {
                    if (Take('*')) v *= Factor();
                    else if (Take('/')) { double d = Factor(); if (d == 0) throw new FormatException("division by zero"); v /= d; }
                    else if (Take('%')) v /= 100.0;           // "5%" means 0.05, so "balance * 1%" reads naturally
                    else return v;
                }
            }
            double Factor()
            {
                SkipSpace();
                if (Take('-')) return -Factor();
                if (Take('(')) { double v = Expression(); if (!Take(')')) throw new FormatException("missing )"); return v; }
                if (i >= s.Length) throw new FormatException("the formula ends too early");
                if (char.IsDigit(s[i]) || s[i] == '.')
                {
                    int start = i; while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
                    if (!double.TryParse(s.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out var n)) throw new FormatException("not a number: " + s.Substring(start, i - start));
                    return n;
                }
                if (char.IsLetter(s[i]))
                {
                    int start = i; while (i < s.Length && char.IsLetter(s[i])) i++;
                    string name = s.Substring(start, i - start);
                    if (name.Equals("min", StringComparison.OrdinalIgnoreCase) || name.Equals("max", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!Take('(')) throw new FormatException(name + " needs (a, b)");
                        double a = Expression(); if (!Take(',') && !Take(';')) throw new FormatException(name + " needs two values");
                        double b = Expression(); if (!Take(')')) throw new FormatException("missing )");
                        return name.Equals("min", StringComparison.OrdinalIgnoreCase) ? Math.Min(a, b) : Math.Max(a, b);
                    }
                    if (vars.TryGetValue(name, out var v)) return v;
                    throw new FormatException("unknown value \"" + name + "\" (known: " + string.Join(", ", Values.Keys) + ")");
                }
                throw new FormatException("unexpected \"" + s[i] + "\"");
            }
        }
    }

    public static class WageRules
    {
        /// <summary>Count a slice of time for one rule and return what it earned (0 while the period is not full).
        /// seconds: length of the slice; online: was the employee online; onDeed: on a deed of the company; newActions: actions on company property since the last slice.
        /// company: values for the formula (balance, employees, members). today: real date as yyyy-MM-dd, for the daily cap.</summary>
        public static double Advance(WageRule rule, WageProgress p, double seconds, bool online, bool onDeed, int newActions, IReadOnlyDictionary<string, double> company, string today)
        {
            p.Actions += Math.Max(0, newActions);
            bool counts = rule.Time == WageTime.Always || (rule.Time == WageTime.Online) == online;
            if (counts && rule.OnlyOnCompanyDeed && !(online && onDeed)) counts = false;
            if (counts && seconds > 0) { p.Seconds += seconds; if (online && onDeed) p.DeedSeconds += seconds; }

            double period = Math.Max(60, rule.PerHours * 3600.0), earned = 0;
            int guard = 0;
            while (p.Seconds + 1e-6 >= period && guard++ < 1000)
            {
                double share = Math.Min(1.0, p.DeedSeconds / period);
                if (p.Actions >= rule.MinActions)
                {
                    var vars = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { { "hours", rule.PerHours }, { "deedshare", share }, { "actions", p.Actions } };
                    foreach (var k in new[] { "balance", "employees", "members" }) vars[k] = company != null && company.TryGetValue(k, out var v) ? v : 0;
                    if (WageFormula.TryEval(rule.Formula, vars, out var pay, out _) && pay > 0)
                    {
                        if (p.CapDay != today) { p.CapDay = today; p.PaidToday = 0; }
                        if (rule.MaxPerDay > 0) pay = Math.Max(0, Math.Min(pay, rule.MaxPerDay - p.PaidToday));
                        p.PaidToday += pay; earned += pay;
                    }
                }
                p.Seconds -= period;
                p.DeedSeconds = Math.Max(0, p.DeedSeconds - period);
                p.Actions = 0;
            }
            return Math.Floor(earned * 100.0 + 1e-6) / 100.0;
        }

        /// <summary>Read the optional conditions of the /company wage command: "deed", "actions=5", "cap=100" in any order, separated by spaces.</summary>
        public static string ReadConditions(string text, WageRule rule)
        {
            foreach (var raw in (text ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var t = raw.Trim().ToLowerInvariant();
                if (t == "deed" || t == "ondeed") { rule.OnlyOnCompanyDeed = true; continue; }
                var kv = t.Split('=');
                if (kv.Length == 2 && kv[0] == "actions" && int.TryParse(kv[1], out var n) && n >= 0) { rule.MinActions = n; continue; }
                if (kv.Length == 2 && kv[0] == "cap" && double.TryParse(kv[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var c) && c >= 0) { rule.MaxPerDay = c; continue; }
                return "Unknown condition \"" + raw + "\". Use: deed, actions=<number>, cap=<amount per day>.";
            }
            return null;
        }
    }
}
