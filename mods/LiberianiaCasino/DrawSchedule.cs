// When a lottery is drawn: every N hours, or at a set time on chosen days (server time). Pure code, easy to test.
namespace LiberianiaCasino
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    public static class DrawSchedule
    {
        static readonly string[] Names = { "sun", "mon", "tue", "wed", "thu", "fri", "sat" };

        /// <summary>"20:00" -> minutes after midnight; null when not a valid time.</summary>
        public static int? ParseTime(string text)
        {
            var parts = (text ?? "").Trim().Replace('.', ':').Split(':');
            if (parts.Length != 2 || !int.TryParse(parts[0], out var h) || !int.TryParse(parts[1], out var m) || h < 0 || h > 23 || m < 0 || m > 59) return null;
            return h * 60 + m;
        }

        /// <summary>"daily", "sat", "mon,thu", "ma,do" (Dutch also works) -> list of days (empty = every day); null when not understood.</summary>
        public static List<DayOfWeek> ParseDays(string text)
        {
            var t = (text ?? "").Trim().ToLowerInvariant();
            if (t == "" || t == "daily" || t == "every day" || t == "dagelijks" || t == "elke dag") return new List<DayOfWeek>();
            var nl = new Dictionary<string, string> { { "zo", "sun" }, { "ma", "mon" }, { "di", "tue" }, { "wo", "wed" }, { "do", "thu" }, { "vr", "fri" }, { "za", "sat" } };
            var list = new List<DayOfWeek>();
            foreach (var raw in t.Split(new[] { ',', ' ', '/', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var k = raw.Length >= 2 && nl.TryGetValue(raw.Substring(0, 2), out var e) ? e : raw.Length >= 3 ? raw.Substring(0, 3) : raw;
                int i = Array.IndexOf(Names, k);
                if (i < 0) return null;
                if (!list.Contains((DayOfWeek)i)) list.Add((DayOfWeek)i);
            }
            return list.OrderBy(d => ((int)d + 6) % 7).ToList();
        }

        public static string DaysText(List<DayOfWeek> days) =>
            days == null || days.Count == 0 ? "every day" : string.Join(", ", days.Select(d => CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedDayName(d)));

        /// <summary>Next draw strictly after 'after' (local server time).</summary>
        public static DateTime NextAt(DateTime afterLocal, int minuteOfDay, List<DayOfWeek> days)
        {
            var day = afterLocal.Date;
            for (int i = 0; i < 8; i++, day = day.AddDays(1))
            {
                var t = day.AddMinutes(minuteOfDay);
                if (t <= afterLocal) continue;
                if (days == null || days.Count == 0 || days.Contains(t.DayOfWeek)) return t;
            }
            return afterLocal.Date.AddDays(1).AddMinutes(minuteOfDay);   // not reached with a valid list
        }
    }
}
