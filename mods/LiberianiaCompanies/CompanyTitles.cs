// Companies as Eco titles (0.6.0). Every company gets two ordinary appointed titles: "<company> Board" and "<company> Staff".
// The mod keeps their holders in step with the company (board members; employees and members). The board title also manages
// the company's bank account. Because they are normal Eco titles, everything in the game that accepts a title works with them:
// deed and store access ("Who can access"), bank account permissions, laws that require a title, and wages through the title.
// The titles stay when the mod is removed (they are normal titles then). Switch off with "UseEcoTitles": false.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Eco.Core.Systems;
    using Eco.Gameplay.Civics.Titles;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Aliases;

    public static class CompanyTitles
    {
        static DateTime lastSync = DateTime.MinValue;

        /// <summary>Called from the sampler: at most once every 15 minutes (0.9.1; moving in and out is handled at once by the residency event), and once right after the start.</summary>
        public static void SyncSometimes()
        {
            if (!CompaniesPlugin.Settings.UseEcoTitles || (DateTime.UtcNow - lastSync).TotalMinutes < 15) return;
            lastSync = DateTime.UtcNow;
            SyncAll();
        }

        public static void SyncAll()
        {
            List<Company> list;
            lock (CompaniesPlugin.Lock) list = CompaniesPlugin.Data.Companies.ToList();
            bool changed = false;
            foreach (var c in list)
            {
                try { changed |= Sync(c); }
                catch (Exception e) { CompaniesPlugin.Note("titles for " + c.Name + " failed: " + e.Message); }
            }
            if (changed) CompaniesPlugin.SaveData();
        }

        static AppointedTitle Get(int id) { try { return id == 0 ? null : Registrars.Get<Title>().Items.OfType<AppointedTitle>().FirstOrDefault(t => t.Id == id); } catch { return null; } }

        static AppointedTitle Ensure(ref int id, string name, ref bool changed)
        {
            var t = Get(id);
            if (t != null) return t;
            // All titles share one registrar (Registrar<Title>).
            var reg = Registrars.Get<Title>();
            t = reg.GetByName(name) as AppointedTitle ?? Registrars.Add<AppointedTitle>(null, reg.GetUniqueName(name));
            if (t != null) { id = t.Id; changed = true; CompaniesPlugin.Note("created Eco title " + t.Name); }
            return t;
        }

        /// <summary>Makes the titles' holders match the company. Returns true when something was created or changed.</summary>
        public static bool Sync(Company c)
        {
            bool changed = false;
            if (c.Closed)
            {
                // a closed company: empty its titles, keep them (players may still reference them)
                foreach (var t in new[] { Get(c.BoardTitleId), Get(c.StaffTitleId) }.Concat((c.Activities ?? new List<Activity>()).Select(a => Get(a.GuestsTitleId))).Where(t => t != null))
                    foreach (var u in t.DualPermissions.UserSet.ToUsers().ToList()) { t.DualPermissions.UserSet.Remove(u); changed = true; }
                return changed;
            }
            int boardId = c.BoardTitleId, staffId = c.StaffTitleId;
            var board = Ensure(ref boardId, c.Name + " Board", ref changed);
            var staff = Ensure(ref staffId, c.Name + " Staff", ref changed);
            c.BoardTitleId = boardId; c.StaffTitleId = staffId;
            var boardUsers = Users(c.Board);
            var staffUsers = Users(c.Employees.Select(e => e.Name).Concat(c.Units.Where(u => u.Value > 0).Select(u => u.Key)).Concat(c.Board));
            if (board != null) { changed |= Match(board, boardUsers); changed |= Managers(board, boardUsers); }
            if (staff != null) { changed |= Match(staff, staffUsers); changed |= Managers(staff, boardUsers); }
            // the board title also manages the company account (the individual board members stay too)
            var account = Companies.Account(c);
            if (account != null && board != null && !account.DualPermissions.ManagerSet.Contains(board)) { account.DualPermissions.ManagerSet.Add(board); changed = true; }
            // 0.7.0: hotels and flats get a title for their residents ("<activity> Guests" or "<activity> Tenants"); the board manages it.
            if (CompaniesPlugin.Settings.ActivitiesEnabled && c.Activities != null)
                foreach (var a in c.Activities.Where(Companies.HasResidents))
                {
                    int gid = a.GuestsTitleId;
                    var guests = Ensure(ref gid, Companies.GuestsTitleName(a), ref changed);
                    a.GuestsTitleId = gid;
                    if (guests != null) { changed |= Match(guests, Companies.Residents(a)); changed |= Managers(guests, boardUsers); }
                }
            return changed;
        }

        /// <summary>Takes everyone out of a title and keeps the title (players may still use it in access lists).</summary>
        public static void EmptyTitle(int id)
        {
            try { var t = Get(id); if (t == null) return; foreach (var u in t.DualPermissions.UserSet.ToUsers().ToList()) t.DualPermissions.UserSet.Remove(u); }
            catch (Exception e) { CompaniesPlugin.Note("emptying title " + id + " failed: " + e.Message); }
        }

        static List<User> Users(IEnumerable<string> names) =>
            names.Distinct(StringComparer.OrdinalIgnoreCase).Select(n => { try { return UserManager.FindUserByName(n); } catch { return null; } }).Where(u => u != null).ToList();

        static bool Match(AppointedTitle t, List<User> wanted)
        {
            bool changed = false;
            var now = t.DualPermissions.UserSet.ToUsers().ToList();
            foreach (var u in wanted.Where(u => !now.Contains(u))) { t.DualPermissions.UserSet.Add(u); changed = true; }
            foreach (var u in now.Where(u => !wanted.Contains(u))) { t.DualPermissions.UserSet.Remove(u); changed = true; }
            return changed;
        }

        static bool Managers(AppointedTitle t, List<User> wanted)
        {
            bool changed = false;
            foreach (var u in wanted.Where(u => !t.DualPermissions.ManagerSet.Contains(u))) { t.DualPermissions.ManagerSet.Add(u); changed = true; }
            return changed;
        }

        public static string Describe(Company c)
        {
            if (!CompaniesPlugin.Settings.UseEcoTitles) return "";
            var b = Get(c.BoardTitleId); var s = Get(c.StaffTitleId);
            if (b == null && s == null) return "";
            return "Eco titles: " + string.Join(" and ", new[] { b?.Name, s?.Name }.Where(x => x != null)) +
                   ". Give them access to deeds, stores and doors, or use them in laws, like any other title.";
        }
    }
}
