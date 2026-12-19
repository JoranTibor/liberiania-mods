// Activities (0.7.0): what a company does, next to its legal form (how it is run and owned).
// One company can run several activities: a hotel, rental flats, a shop, a casino. A hotel can be a cooperative or a limited company;
// the two do not depend on each other.
// Hotels and flats use plain Eco rent and residency (deed > rent, move-in fee, residents). The mod adds no rent system of its own.
// It shows what each deed does, keeps a "<activity> Guests" or "<activity> Tenants" Eco title in step with the residents (give that
// title access to doors and beds), and on request of the board makes the company account receive the rent.
// Casinos stay in the separate mod Liberiania Casino. A casino paid into or out of this company's account is shown here by itself
// (found by reflection, so Companies also works without the casino mod).
// 0.9.1: residency changes reach the resident titles at once (Residency.ResidencyStatusChangedEvent); the rent of running tenancies
// follows the company account; each deed shows who pays rent now. Prepared for the Hotel/Flat residency types Strange Loop Games is
// working on (PR #16341, not public yet): when a deed's residency gets a type,
// the type is shown, read by reflection, so this compiles and runs on 0.14.3.1 without it.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Economy.Jobs;
    using Eco.Shared.Utils;
    using Eco.Simulation.Time;
    using Eco.Shared.Math;

    public class Activity
    {
        public int Id { get; set; }
        /// <summary>hotel, flats, shop or other. Casinos come from Liberiania Casino and are not stored here.</summary>
        public string Kind { get; set; } = "hotel";
        public string Name { get; set; } = "";
        /// <summary>Ids of the Eco deeds of this activity. They also count as company property for the wage rules.</summary>
        public List<int> Deeds { get; set; } = new List<int>();
        /// <summary>Id of the "&lt;name&gt; Guests" or "&lt;name&gt; Tenants" Eco title (hotels and flats), 0 = not made yet.</summary>
        public int GuestsTitleId { get; set; }
        public string Created { get; set; } = "";
    }

    public static partial class Companies
    {
        public static readonly string[] ActivityKinds = { "hotel", "flats", "shop", "other" };

        public static string KindLabel(string kind)
        {
            switch ((kind ?? "").ToLowerInvariant())
            {
                case "hotel": return "Hotel";
                case "flats": return "Flats (rented homes)";
                case "shop": return "Shop";
                case "casino": return "Casino";
                default: return "Other";
            }
        }

        public static bool HasResidents(Activity a) => a != null && (a.Kind == "hotel" || a.Kind == "flats");
        public static string GuestsTitleName(Activity a) => a.Name + (a.Kind == "flats" ? " Tenants" : " Guests");

        /// <summary>0.9.1: when someone moves in or out of a deed of a hotel or flats activity, the resident title follows at once
        /// (before: within 5 minutes). Called once at start; the 15-minute sync stays as a safety net.</summary>
        public static void HookResidencyEvents()
        {
            try { Residency.ResidencyStatusChangedEvent.Add(d => OnResidencyChanged(d)); }
            catch (Exception e) { CompaniesPlugin.Note("residency event not available, titles sync every 15 minutes instead: " + e.Message); }
        }

        static void OnResidencyChanged(Deed d)
        {
            try
            {
                if (d == null || !S.ActivitiesEnabled || !S.UseEcoTitles) return;
                Company hit;
                lock (CompaniesPlugin.Lock)
                    hit = D.Companies.FirstOrDefault(c => !c.Closed && c.Activities != null && c.Activities.Any(a => HasResidents(a) && a.Deeds.Contains(d.Id)));
                if (hit == null) return;
                if (CompanyTitles.Sync(hit)) CompaniesPlugin.SaveData();
            }
            catch (Exception e) { CompaniesPlugin.Note("residency sync failed: " + e.Message); }
        }

        /// <summary>0.9.1: what kind of stay a deed is for, as far as the game says. Today the game has one residency; when the
        /// Hotel/Flat types arrive this reads them (see ResidencyType) and the rest of the mod only needs this one place changed.
        /// Returns "temporary" (hotel), "permanent" (flats), the game's own word, or null when the game says nothing.</summary>
        public static string ResidencyKind(Deed d)
        {
            var type = ResidencyType(d);
            if (string.IsNullOrEmpty(type)) return null;
            if (type.IndexOf("Hotel", StringComparison.OrdinalIgnoreCase) >= 0) return "temporary";
            if (type.IndexOf("Flat", StringComparison.OrdinalIgnoreCase) >= 0 || type.IndexOf("Apartment", StringComparison.OrdinalIgnoreCase) >= 0) return "permanent";
            return type.ToLowerInvariant();
        }

        /// <summary>The kind of stay an activity expects: hotel = temporary, flats = permanent.</summary>
        public static string ExpectedKind(Activity a) => a.Kind == "hotel" ? "temporary" : a.Kind == "flats" ? "permanent" : null;

        public static Activity FindActivity(Company c, string name) =>
            c?.Activities?.FirstOrDefault(a => string.Equals(a.Name, (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

        static string ActivitiesOff() => S.ActivitiesEnabled ? null : "Activities are switched off on this server.";

        static Deed DeedUnder(User user)
        {
            try { var pos = user.Position; return PropertyManager.GetDeedWorldPos(new Vector2i((int)Math.Floor(pos.X), (int)Math.Floor(pos.Z))); }
            catch { return null; }
        }

        static Deed DeedById(int id) { try { return PropertyManager.GetDeed(id); } catch { return null; } }

        static bool OwnsDeed(Deed d, User u) { try { return u.IsAdmin || d.ContainsOwner(u); } catch { return false; } }

        /// <summary>The board adds an activity: /company activity &lt;company&gt;, &lt;hotel|flats|shop|other&gt;, &lt;name&gt;.</summary>
        public static string AddActivity(User user, string company, string kind, string name)
        {
            var off = ActivitiesOff(); if (off != null) return off;
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsBoard(c, user) && !user.IsAdmin) return "Only the board of " + c.Name + " can add an activity.";
                kind = (kind ?? "").Trim().ToLowerInvariant();
                if (kind == "casino") return "A casino is opened with /casino (Liberiania Casino). Open it with the account of " + c.Name + " and it shows up here by itself.";
                if (!ActivityKinds.Contains(kind)) return "Unknown kind. Choose: " + string.Join(", ", ActivityKinds) + ".";
                name = (name ?? "").Trim();
                if (name.Length < 3 || name.Length > 40) return "The name must be 3 to 40 characters long.";
                if (FindActivity(c, name) != null) return c.Name + " already has an activity with that name.";
                var a = new Activity { Id = D.NextId++, Kind = kind, Name = name, Created = Now };
                c.Activities.Add(a);
                LogLine(c, "activity \"" + name + "\" (" + KindLabel(kind) + ") added by " + user.Name);
                CompaniesPlugin.SaveData();
                return "Added " + name + " (" + KindLabel(kind) + ") to " + c.Name + ". Stand on its deed and use \"Add the deed I stand on\" in the menu, or /company activitydeed " + c.Name + ", " + name + ".";
            }
        }

        public static string RemoveActivity(User user, string company, string name)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsBoard(c, user) && !user.IsAdmin) return "Only the board of " + c.Name + " can remove an activity.";
                var a = FindActivity(c, name); if (a == null) return c.Name + " has no activity with that name.";
                CompanyTitles.EmptyTitle(a.GuestsTitleId);
                c.Activities.Remove(a);
                LogLine(c, "activity \"" + a.Name + "\" removed by " + user.Name);
                CompaniesPlugin.SaveData();
                return "Removed " + a.Name + ". Its deeds stay company property for the wage rules (remove them with \"Remove the deed I stand on\"). Its Eco title stays, empty.";
            }
        }

        /// <summary>Add or remove the deed the user stands on to or from an activity.</summary>
        public static string ActivityDeedHere(User user, string company, string name, bool add)
        {
            var off = ActivitiesOff(); if (off != null && add) return off;
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsBoard(c, user) && !user.IsAdmin) return "Only the board of " + c.Name + " can change the deeds of an activity.";
                var a = FindActivity(c, name); if (a == null) return c.Name + " has no activity with that name.";
                var d = DeedUnder(user); if (d == null) return "You are not standing on a deed.";
                if (!add)
                {
                    bool had = a.Deeds.Remove(d.Id);
                    CompaniesPlugin.SaveData();
                    return had ? "\"" + d.Name + "\" is no longer part of " + a.Name + ". It still counts as company property for the wage rules." : "That deed is not part of " + a.Name + ".";
                }
                if (!OwnsDeed(d, user)) return "You must be an owner of this deed.";
                if (c.Activities.Any(x => x != a && x.Deeds.Contains(d.Id))) return "That deed already belongs to another activity of " + c.Name + ".";
                if (!a.Deeds.Contains(d.Id)) a.Deeds.Add(d.Id);
                if (!c.Deeds.Contains(d.Id)) { c.Deeds.Add(d.Id); RefreshEmployeeNames(); }
                LogLine(c, "deed \"" + d.Name + "\" added to " + a.Name + " by " + user.Name);
                CompaniesPlugin.SaveData();
                var msg = "\"" + d.Name + "\" is now part of " + a.Name + ".";
                if (HasResidents(a))
                {
                    bool rentable = false; try { rentable = d.IsRentable; } catch { }
                    msg += rentable ? " Residents get the title " + GuestsTitleName(a) + " as soon as they move in; give that title access to doors and beds."
                                    : " Set rent on the deed (open the deed, Residency) so people can move in.";
                }
                return msg;
            }
        }

        /// <summary>The board lets the company account receive the rent of every deed of an activity. Only deeds the user owns (or all, for an admin).</summary>
        public static string RentToCompany(User user, string company, string name)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsBoard(c, user) && !user.IsAdmin) return "Only the board of " + c.Name + " can change where the rent goes.";
                var a = FindActivity(c, name); if (a == null) return c.Name + " has no activity with that name.";
                var account = Account(c); if (account == null) return "The account of " + c.Name + " is missing.";
                int changed = 0, already = 0, notOwner = 0, noRent = 0;
                foreach (var id in a.Deeds)
                {
                    var d = DeedById(id); var r = d?.Rent;
                    if (r == null) { noRent++; continue; }
                    if (r.ReceivedRentAccount != null && r.ReceivedRentAccount.Id == account.Id) { already++; continue; }
                    if (!OwnsDeed(d, user)) { notOwner++; continue; }
                    try
                    {
                        r.ReceivedRentAccount = account; changed++;
                        LogLine(c, "rent of \"" + d.Name + "\" now goes to the company account (by " + user.Name + ")");
                        // 0.9.1: rent is a recurring transfer per resident (RentForProperty is an IRecurringTransferService). Tell Eco the
                        // service changed, so the transfers of people who already live there also pay the company from now on.
                        try { RecurringTransferManager.Obj.OnTransferPropertiesUpdated(r); }
                        catch (Exception e) { CompaniesPlugin.Note("rent of deed " + id + ": could not refresh running transfers (" + e.Message + "); they follow at the next change of the rent settings"); }
                    }
                    catch (Exception e) { CompaniesPlugin.Note("rent account of deed " + id + " failed: " + e.Message); }
                }
                CompaniesPlugin.SaveData();
                var parts = new List<string> { changed + " deed(s) now pay rent into \"" + account.Name + "\"" };
                if (already > 0) parts.Add(already + " already did");
                if (notOwner > 0) parts.Add(notOwner + " skipped because you are not an owner");
                if (noRent > 0) parts.Add(noRent + " have no rent settings");
                return string.Join("; ", parts) + ".";
            }
        }

        static string ResidencyType(Deed d)
        {
            // PR #16341 (not in 0.14.3.1): residencies get a type, Hotel or Flat. Read any enum property with "Type" in its name.
            try
            {
                var res = d?.Residency; if (res == null) return null;
                foreach (var p in res.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                    if (p.PropertyType.IsEnum && p.Name.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0 && p.GetIndexParameters().Length == 0)
                        return p.GetValue(res)?.ToString();
            }
            catch { }
            return null;
        }

        /// <summary>0.9.1: who pays rent on this deed right now, from Eco's own recurring transfers (one per resident), and when
        /// rent was last paid. Read only; empty when Eco does not expose it.</summary>
        static string RentPayers(RentForProperty r)
        {
            try
            {
                var all = r.RecurringTransfers; if (all == null) return "";
                var active = all.Where(t => t != null && t.Active && t.Customer != null).ToList();
                if (active.Count == 0) return all.Count > 0 ? ", nobody is paying rent at the moment" : "";
                var who = string.Join(", ", active.Select(t => t.Customer.Name).Distinct().Take(6));
                double now = WorldTime.Seconds, last = active.Select(t => t.TimeLastPaid).DefaultIfEmpty(0).Max();
                var when = last > 0 && last <= now ? " (last rent " + Ago(now - last) + ")" : "";
                return ", paying rent: " + who + when;
            }
            catch { return ""; }
        }

        static string Ago(double seconds)
        {
            if (seconds < 90) return "just now";
            if (seconds < 5400) return (int)Math.Round(seconds / 60) + " min ago";
            if (seconds < 172800) return (int)Math.Round(seconds / 3600) + " h ago";
            return (int)Math.Round(seconds / 86400) + " days ago";
        }

        /// <summary>The residents of all deeds of an activity.</summary>
        public static List<User> Residents(Activity a)
        {
            var list = new List<User>();
            foreach (var id in a.Deeds)
            {
                try { var res = DeedById(id)?.Residency?.Residents; if (res != null) foreach (var u in res) if (u != null && !list.Contains(u)) list.Add(u); }
                catch { }
            }
            return list;
        }

        public static string ActivitiesText(Company c)
        {
            var sb = new StringBuilder();
            var account = Account(c);
            foreach (var a in c.Activities)
            {
                sb.AppendLine("<b>" + a.Name + "</b> (" + KindLabel(a.Kind) + "), since " + a.Created);
                if (a.Deeds.Count == 0) sb.AppendLine("  no deeds yet: stand on one and add it");
                foreach (var id in a.Deeds)
                {
                    var d = DeedById(id);
                    if (d == null) { sb.AppendLine("  deed " + id + ": not found (removed?)"); continue; }
                    var line = "  " + d.Name;
                    if (HasResidents(a))
                    {
                        int residents = 0; try { residents = d.Residency?.Residents?.Count() ?? 0; } catch { }
                        line += ": " + residents + " resident(s)";
                        var type = ResidencyType(d);
                        if (!string.IsNullOrEmpty(type))
                        {
                            line += ", type " + type;
                            var kind = ResidencyKind(d); var want = ExpectedKind(a);
                            if (kind != null && want != null && kind != want) line += " (note: the game has this deed as " + kind + " housing, this activity is for " + want + " stays)";
                        }
                        try
                        {
                            var r = d.Rent;
                            if (r != null && d.IsRentable)
                            {
                                if (!string.IsNullOrWhiteSpace(r.RentCompactDescription)) line += ", rent " + r.RentCompactDescription;
                                if (!string.IsNullOrWhiteSpace(r.MoveInCompactDescription)) line += ", move-in " + r.MoveInCompactDescription;
                                var to = r.ReceivedRentAccount;
                                line += to == null ? ", rent goes to: nobody set" : account != null && to.Id == account.Id ? ", rent goes to the company ✓" : ", rent goes to \"" + to.Name + "\" (not the company)";
                                line += RentPayers(r);
                            }
                            else line += ", not rented out";
                        }
                        catch { }
                    }
                    sb.AppendLine(line);
                }
                if (HasResidents(a) && S.UseEcoTitles) sb.AppendLine("  Eco title for residents: " + GuestsTitleName(a));
            }
            foreach (var k in CasinoLink.For(c))
                sb.AppendLine("<b>" + k.Name + "</b> (Casino, Liberiania Casino" + (k.Closed ? ", closed" : "") + "): stakes " + Money(k.Stakes) + ", prizes " + Money(k.Prizes) + ", tax " + Money(k.Tax) + ", owner's share " + Money(k.Profit));
            if (sb.Length == 0) sb.AppendLine("No activities yet. The board adds one: a hotel, rented flats, a shop or something else.");
            sb.AppendLine();
            sb.AppendLine("The legal form says how the company is run; activities say what it does. Rent, move-in fees and evictions are normal Eco deed settings.");
            return sb.ToString();
        }
    }

    /// <summary>Casinos of Liberiania Casino that use this company's account. Read by reflection; empty without that mod.</summary>
    public static class CasinoLink
    {
        public class Info { public string Name = ""; public bool Closed; public double Stakes, Prizes, Tax, Profit; }

        static Type pluginType; static bool looked;

        static Type Plugin()
        {
            if (looked) return pluginType;
            looked = true;
            try
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type t = null;
                    try { t = asm.GetType("LiberianiaCasino.CasinoPlugin", false); } catch { }
                    if (t != null) { pluginType = t; break; }
                }
            }
            catch { }
            return pluginType;
        }

        static object Get(object o, string name) { try { return o?.GetType().GetProperty(name)?.GetValue(o); } catch { return null; } }
        static double Num(object o, string name) { try { return Convert.ToDouble(Get(o, name) ?? 0.0); } catch { return 0; } }

        public static List<Info> For(Company c)
        {
            var list = new List<Info>();
            try
            {
                var t = Plugin(); if (t == null || c == null || c.AccountId == 0) return list;
                var data = t.GetField("Data", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
                if (!(Get(data, "Casinos") is IEnumerable casinos)) return list;
                foreach (var k in casinos.Cast<object>().ToList())
                {
                    int acc = 0, profitAcc = 0;
                    try { acc = Convert.ToInt32(Get(k, "AccountId") ?? 0); profitAcc = Convert.ToInt32(Get(k, "ProfitAccountId") ?? 0); } catch { }
                    if (acc != c.AccountId && profitAcc != c.AccountId) continue;
                    list.Add(new Info
                    {
                        Name = Get(k, "Name") as string ?? "?",
                        Closed = Get(k, "Closed") is bool b && b,
                        Stakes = Num(k, "TotalStakes"), Prizes = Num(k, "TotalPrizes"), Tax = Num(k, "TotalTax"), Profit = Num(k, "TotalProfit"),
                    });
                }
            }
            catch { }
            return list;
        }
    }
}
