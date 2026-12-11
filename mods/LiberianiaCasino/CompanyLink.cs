// Optional link with Liberiania Companies. When that mod is on the server, a casino can belong to a company:
// open it with the company's bank account, and every board member of that company runs the casino.
// The owner's share then stays in (or goes to) the company account, where the company's own wages and profit payouts share it.
// Found by reflection, so Liberiania Casino still works on its own without Liberiania Companies.
namespace LiberianiaCasino
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    public static class CompanyLink
    {
        public class CompanyInfo { public string Name = ""; public int AccountId; public List<string> Board = new List<string>(); }

        static Type pluginType;
        static bool looked;

        static Type Plugin()
        {
            if (looked) return pluginType;
            looked = true;
            try
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type t = null;
                    try { t = asm.GetType("LiberianiaCompanies.CompaniesPlugin", false); } catch { }
                    if (t != null) { pluginType = t; break; }
                }
            }
            catch { }
            return pluginType;
        }

        public static bool Available => Plugin() != null;

        /// <summary>All open companies, read from Liberiania Companies. Empty when that mod is not there.</summary>
        public static List<CompanyInfo> All()
        {
            var list = new List<CompanyInfo>();
            try
            {
                var t = Plugin(); if (t == null) return list;
                var data = t.GetField("Data", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
                var lockObj = t.GetField("Lock", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) ?? new object();
                var companies = data?.GetType().GetProperty("Companies")?.GetValue(data) as IEnumerable;
                if (companies == null) return list;
                lock (lockObj)
                    foreach (var c in companies)
                    {
                        var ct = c.GetType();
                        if (ct.GetProperty("Closed")?.GetValue(c) is bool closed && closed) continue;
                        var info = new CompanyInfo
                        {
                            Name = ct.GetProperty("Name")?.GetValue(c) as string ?? "",
                            AccountId = ct.GetProperty("AccountId")?.GetValue(c) is int id ? id : 0,
                        };
                        if (ct.GetProperty("Board")?.GetValue(c) is IEnumerable<string> board) info.Board = board.ToList();
                        list.Add(info);
                    }
            }
            catch (Exception e) { CasinoPlugin.Note("company link failed: " + e.Message); }
            return list;
        }

        public static CompanyInfo ByAccount(int accountId) => accountId == 0 ? null : All().FirstOrDefault(c => c.AccountId == accountId);

        public static bool OnBoard(CompanyInfo c, string player) => c != null && c.Board.Any(b => string.Equals(b, player, StringComparison.OrdinalIgnoreCase));
    }
}
