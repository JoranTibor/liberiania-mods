// The menu: everything the commands can do, step by step in pop-ups, so nobody has to remember a command.
// /companies opens it (0.5.1; /company with nothing after it shows Eco's list of sub commands). The commands stay for people who prefer typing.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.UI;
    using Eco.Shared.Localization;


    public static class CompaniesMenu
    {
        static CompaniesSettings S => CompaniesPlugin.Settings;

        public static void Open(User user)
        {
            var p = user?.Player;
            if (p == null) return;
            Task.Run(async () =>
            {
                try { await Main(p, user); Flush(p); }
                catch (Exception e) { CompaniesPlugin.Note("menu failed for " + user.Name + ": " + e.Message); }
            });
        }

        // ---------- small helpers ----------
        /// <summary>0.9.0: every choice list is a window with a button per choice when WindowMenu is on; the pop-up with a drop-down list otherwise.</summary>
        static async Task<int> Pick(Player p, string text, List<string> options)
        {
            if (S.WindowMenu && p?.User != null)
            {
                var rows = new List<(string Text, string Button)>();
                foreach (var line in (text ?? "").Split('\n')) if (!string.IsNullOrWhiteSpace(line)) rows.Add((line, null));
                int offset = rows.Count;
                foreach (var o in options) rows.Add((o, o == "Back" || o == "Close" || o.StartsWith("Decide later") ? "Back" : "Choose"));
                int w = await PickWindow(p, p.User, "Companies", rows);
                if (w == -1) return -1;
                if (w >= offset) return w - offset;
                if (w >= 0) return -1;
            }
            return await PickPopup(p, text, options);
        }

        static async Task<int> PickPopup(Player p, string text, List<string> options)
        {
            try { int i = await p.OptionBox(Localizer.DoStr(text), options); return i >= 0 && i < options.Count ? i : -1; }
            catch (Exception e) { CompaniesPlugin.Note("menu pop-up failed: " + e.Message); return -1; }
        }
        /// <summary>0.9.0: one Eco window with a row per choice. Rows with Button == null are plain text (headings, facts). Returns the index of the
        /// clicked row, -1 when the window was closed, or -2 when the window could not be shown (the caller then uses the pop-up).</summary>
        static async Task<int> PickWindow(Player p, User user, string title, List<(string Text, string Button)> rows)
        {
            if (!S.WindowMenu) return -2;
            try
            {
                var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
                // the answer to the previous action goes on top of this window
                int shift = 0; var note = TakePending(user);
                if (!string.IsNullOrEmpty(note))
                {
                    var top = new List<(string Text, string Button)> { ("<b>Result</b>", null) };
                    foreach (var line in note.Split('\n')) if (!string.IsNullOrWhiteSpace(line)) top.Add((line, null));
                    shift = top.Count; top.AddRange(rows); rows = top;
                }
                if (!NativeList.Pick(user, title, rows, i => tcs.TrySetResult(i))) { if (!string.IsNullOrEmpty(note)) ShowNow(p, note); return -2; }
                var done = await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromMinutes(20)));
                if (done == tcs.Task) { int r = tcs.Task.Result; return r < 0 ? r : r < shift ? -1 : r - shift; }
                tcs.TrySetResult(-1);
                try { Eco.Gameplay.Systems.ViewEditor.CloseForUser(user, Eco.Gameplay.Systems.ViewEditor.WindowType.Simple); } catch { }
                return -1;
            }
            catch (Exception e) { CompaniesPlugin.Note("menu window failed, using pop-ups: " + e.Message); return -2; }
        }

        /// <summary>0.9.0: a menu as a window (rows grouped under headings) or, when that is off or fails, as the old pop-up. Returns the act of the choice, or null.</summary>
        static async Task<string> Menu(Player p, User user, string title, string header, List<(string Text, string Button, string Act)> rows)
        {
            var win = new List<(string Text, string Button)>();
            foreach (var line in (header ?? "").Split('\n')) if (!string.IsNullOrWhiteSpace(line)) win.Add((line, null));
            win.AddRange(rows.Select(r => (r.Text, r.Button)));
            int offset = win.Count - rows.Count;
            int i = await PickWindow(p, user, title, win);
            if (i == -1) return null;
            if (i >= offset) return rows[i - offset].Act;
            if (i >= 0) return null;
            // pop-up fallback: only the rows with a button are choices
            var choices = rows.Where(r => r.Button != null).ToList();
            int k = await PickPopup(p, string.IsNullOrWhiteSpace(header) ? "<b>" + title + "</b>" : header, choices.Select(r => r.Text).ToList());
            return k < 0 ? null : choices[k].Act;
        }

        static async Task<string> Ask(Player p, string question, string preset = "")
        {
            try { var s = await p.InputString(Localizer.DoStr(question), Localizer.DoStr(preset)); return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }
            catch { return null; }
        }
        static async Task<double?> Number(Player p, string text, string unit, double preset, double min, double max, bool whole)
        {
            try
            {
                float v = await p.PopupNumberBox(text, unit, "OK", (int)Math.Round(Math.Min(max, Math.Max(min, preset))), new Eco.Shared.Math.Range((float)min, (float)max), whole);
                if (float.IsNaN(v) || v < min - 1e-6 || v > max + 1e-6) return null;
                return Math.Round(v, 2);
            }
            catch { return null; }
        }
        static async Task<bool> Confirm(Player p, string text) { try { return await p.ConfirmBox(Localizer.DoStr(text)); } catch { return false; } }
        // 0.8.0: long answers in a window that stays until closed (feedback 17-12: the pop-up disappeared too fast).
        // 0.9.0 (feedback 17-12: the info window opened behind the menu and closed it): while the window menu is on, the answer to an
        // action is kept and shown at the top of the next menu window, instead of in a second window on top of it.
        static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> Pending = new System.Collections.Concurrent.ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        static string TakePending(User user) => user != null && Pending.TryRemove(user.Name, out var t) ? t : null;
        static void Flush(Player p) { var t = TakePending(p?.User); if (!string.IsNullOrEmpty(t)) ShowNow(p, t); }

        static void Say(Player p, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (S.WindowMenu && p?.User != null) { Pending.AddOrUpdate(p.User.Name, text, (k, old) => old + "\n" + text); return; }
            ShowNow(p, text);
        }

        /// <summary>0.9.0: a text the player reads inside the menu window; "Back" returns to the menu. Falls back to Eco's info panel.</summary>
        static async Task Read(Player p, User user, string title, string text)
        {
            var rows = new List<(string Text, string Button)>();
            foreach (var line in (text ?? "").Split('\n')) if (!string.IsNullOrWhiteSpace(line)) rows.Add((line, null));
            rows.Add(("Back to the menu", "Back"));
            if (await PickWindow(p, user, title, rows) == -2) Panel(p, title, text);
        }

        static void ShowNow(Player p, string text)
        {
            try
            {
                if (string.IsNullOrEmpty(text)) return;
                if (text.Length > 120 || text.Contains("\n")) p.OpenInfoPanel("Companies", text, "LiberianiaCompanies");
                else p.InfoBoxLocStr(text);
            }
            catch { }
        }
        static void Panel(Player p, string title, string text) { try { p.OpenInfoPanel(title, text, "LiberianiaCompanies"); } catch { } }
        static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

        static async Task<string> PickPlayer(Player p, string question)
        {
            var online = UserManager.Users.Where(u => u.IsOnline).Select(u => u.Name).OrderBy(n => n).Take(20).ToList();
            var options = new List<string>(online) { "Someone who is offline (type the name)", "Cancel" };
            int i = await Pick(p, question, options);
            if (i < 0 || i == options.Count - 1) return null;
            if (i < online.Count) return online[i];
            var name = await Ask(p, "Type the player's name exactly:");
            var found = name == null ? null : Companies.UserByName(name);
            if (found == null) { if (name != null) Say(p, "No player with that name."); return null; }
            return found.Name;
        }

        // ---------- main menu ----------
        static async Task Main(Player p, User user)
        {
            var later = new HashSet<string>(StringComparer.OrdinalIgnoreCase);   // invitations the player wants to decide on later: asked once per menu
            while (true)
            {
                List<Company> mine; int open, offers; List<string> invites, boardInvites;
                lock (CompaniesPlugin.Lock)
                {
                    mine = CompaniesPlugin.Data.Companies.Where(c => !c.Closed && Involved(c, user)).OrderBy(c => c.Name).ToList();
                    open = VotableProposals(user).Count;
                    offers = S.UnitsEnabled ? Companies.OffersFor(user).Count : 0;
                    invites = Companies.InvitesFor(user).Where(n => !later.Contains(n)).ToList();
                    boardInvites = Companies.BoardInvitesFor(user).Where(n => !later.Contains("board:" + n)).ToList();
                }
                if (invites.Count > 0) { later.Add(invites[0]); await InviteWizard(p, user, invites[0]); continue; }
                if (boardInvites.Count > 0) { later.Add("board:" + boardInvites[0]); await BoardInviteWizard(p, user, boardInvites[0]); continue; }
                bool feedback = !string.IsNullOrWhiteSpace(S.FeedbackText);
                var rows = new List<(string Text, string Button, string Act)>();
                if (mine.Count > 0) rows.Add(("<b>Your companies</b>", null, null));
                for (int n = 0; n < mine.Count; n++)
                {
                    var c = mine[n]; string what;
                    lock (CompaniesPlugin.Lock)
                    {
                        var f = Companies.Form(c.Form);
                        what = c.Name + " · " + (f?.DisplayName ?? c.Form) + " · you: " + string.Join(", ", new[] { Companies.IsBoard(c, user) ? "board" : null, f != null && Companies.IsMember(c, f, user) ? "member" : null, Companies.IsEmployee(c, user) ? "employee" : null }.Where(x => x != null));
                    }
                    rows.Add((what, "Open", "c" + n));
                }
                rows.Add(("<b>Start or join</b>", null, null));
                rows.Add(("Found a company", "Found", "m0"));
                rows.Add(("Ask to join a company", "Join", "m1"));
                rows.Add(("All companies on this server", "List", "m2"));
                rows.Add(("<b>Decide</b>", null, null));
                rows.Add(("Vote on proposals: " + (open == 0 ? "nothing waits for your vote" : open + " waiting for your vote"), "Vote", "m3"));
                if (S.UnitsEnabled && offers > 0) rows.Add(("Units offered to you: " + offers + " offer" + (offers == 1 ? "" : "s"), "View", "m7"));
                rows.Add(("<b>Help</b>", null, null));
                rows.Add(("How wages work", "Read", "m4"));
                rows.Add(("The legal forms", "Read", "m5"));
                if (feedback) rows.Add(("Give feedback on this test", "Read", "m6"));
                rows.Add(("Close this window", "Close", "close"));
                string act = await Menu(p, user, "Companies", mine.Count == 0 ? "You are not part of a company yet." : "", rows);
                if (act == null || act == "close") return;
                if (act[0] == 'c') { await CompanyMenu(p, user, mine[int.Parse(act.Substring(1))].Name); continue; }
                switch (int.Parse(act.Substring(1)))
                {
                    case 0: await FoundWizard(p, user); break;
                    case 1: await JoinWizard(p, user); break;
                    case 2:
                        {
                            List<Company> all;
                            lock (CompaniesPlugin.Lock) all = CompaniesPlugin.Data.Companies.Where(c => !c.Closed).OrderBy(c => c.Name).ToList();
                            var items = all.Select(c => (c.Name + " · " + (Companies.Form(c.Form)?.DisplayName ?? c.Form) + " · board: " + string.Join(", ", c.Board), "Info",
                                                         (Action<Player>)(pl => Panel(pl, c.Name, Companies.InfoText(c))))).ToList();
                            if (all.Count == 0 || !NativeList.Show(user, "Companies", items)) CompaniesCommands.List(user);
                            return;
                        }
                    case 3: await VoteWizard(p, user); break;
                    case 4: CompaniesCommands.WageHelp(user); return;
                    case 5: CompaniesCommands.Forms(user); return;
                    case 6: if (feedback) Panel(p, "Feedback", S.FeedbackText); return;
                    case 7: await OffersWizard(p, user); break;
                }
            }
        }

        static bool Involved(Company c, User u)
        {
            var f = Companies.Form(c.Form);
            return Companies.IsBoard(c, u) || Companies.IsEmployee(c, u) || (f != null && Companies.IsMember(c, f, u));
        }

        static List<Proposal> VotableProposals(User user)
        {
            var result = new List<Proposal>();
            foreach (var pr in CompaniesPlugin.Data.Proposals.Where(x => !x.Done))
            {
                var c = CompaniesPlugin.Data.Companies.FirstOrDefault(x => x.Id == pr.CompanyId && !x.Closed);
                var f = c == null ? null : Companies.Form(c.Form);
                if (c != null && f != null && LegalFormRules.Votes(f, Companies.Holdings(c, f), c.Board).ContainsKey(user.Name)) result.Add(pr);
            }
            return result;
        }

        static string ProposalLine(Proposal pr)
        {
            var c = CompaniesPlugin.Data.Companies.FirstOrDefault(x => x.Id == pr.CompanyId);
            if (pr.What == "sale") return "#" + pr.Id + " " + (c?.Name ?? "?") + ": sale of units from " + pr.A + " to " + pr.B + " for " + N(pr.Amount) + " (offer #" + pr.Units + ") (" + pr.Ballots.Count(b => b.Value) + " yes, " + pr.Ballots.Count(b => !b.Value) + " no)";
            return "#" + pr.Id + " " + (c?.Name ?? "?") + ": " + pr.What + " " + pr.A + (pr.Amount > 0 ? " " + N(pr.Amount) : "") + (pr.Units > 0 ? " " + pr.Units + " units" : "") +
                   " (" + pr.Ballots.Count(b => b.Value) + " yes, " + pr.Ballots.Count(b => !b.Value) + " no)";
        }

        static async Task VoteWizard(Player p, User user)
        {
            List<Proposal> list; List<string> lines;
            lock (CompaniesPlugin.Lock) { list = VotableProposals(user); lines = list.Select(ProposalLine).ToList(); }
            if (list.Count == 0) { Say(p, "Nothing to vote on."); return; }
            lines.Add("Back");
            int i = await Pick(p, "Which proposal?", lines);
            if (i < 0 || i >= list.Count) return;
            int v = await Pick(p, lines[i], new List<string> { "Vote yes", "Vote no", "Back" });
            if (v == 0 || v == 1) Say(p, Companies.Vote(user, list[i].Id, v == 0));
        }

        static async Task FoundWizard(Player p, User user)
        {
            var forms = S.Forms.ToList();
            var options = forms.Select(f => f.DisplayName).ToList(); options.Add("What do the forms mean?"); options.Add("Back");
            int i = await Pick(p, "Which legal form?", options);
            if (i == forms.Count) { CompaniesCommands.Forms(user); return; }
            if (i < 0 || i > forms.Count) return;
            var name = await Ask(p, "Name of the company (3 to 40 characters):");
            if (name == null) return;
            Say(p, Companies.Found(user, forms[i].Key, name, ""));
        }

        // ---------- activities (0.7.0) ----------
        static async Task ActivitiesWizard(Player p, User user, string companyName, bool board)
        {
            while (true)
            {
                List<string> names;
                lock (CompaniesPlugin.Lock) { var c = Companies.Find(companyName); if (c == null) return; names = c.Activities.Select(a => a.Name).ToList(); }
                var options = new List<string>(); var acts = new List<string>();
                void Add(string text, string act) { options.Add(text); acts.Add(act); }
                Add("Overview: deeds, residents, rent, casinos", "show");
                if (board)
                {
                    Add("Add an activity", "add");
                    if (names.Count > 0)
                    {
                        Add("Add the deed I stand on to an activity", "deed");
                        Add("Take the deed I stand on out of an activity", "undeed");
                        Add("Let the company account receive the rent", "rent");
                        Add("Remove an activity", "remove");
                    }
                }
                Add("Back", "back");
                int i = await Pick(p, "Activities of " + companyName + ": what the company does. The legal form says how it is run.", options);
                if (i < 0 || acts[i] == "back") return;
                switch (acts[i])
                {
                    case "show": CompaniesCommands.Activities(user, companyName); return;
                    case "add":
                    {
                        var kinds = Companies.ActivityKinds.ToList();
                        var o = kinds.Select(Companies.KindLabel).ToList(); o.Add("A casino (opened with /casino)"); o.Add("Back");
                        int k = await Pick(p, "What kind of activity?", o);
                        if (k == kinds.Count) { Say(p, "Open a casino with /casino and choose the account of " + companyName + ". It then shows up here by itself."); break; }
                        if (k < 0 || k > kinds.Count) break;
                        var name = await Ask(p, "Name of the activity (3 to 40 characters), for example the name of the hotel:");
                        if (name == null) break;
                        Say(p, Companies.AddActivity(user, companyName, kinds[k], name));
                        break;
                    }
                    default:
                    {
                        if (names.Count == 0) break;
                        string pick = names.Count == 1 ? names[0] : null;
                        if (pick == null) { var o = new List<string>(names) { "Back" }; int k = await Pick(p, "Which activity?", o); if (k < 0 || k >= names.Count) break; pick = names[k]; }
                        if (acts[i] == "deed") Say(p, Companies.ActivityDeedHere(user, companyName, pick, true));
                        else if (acts[i] == "undeed") Say(p, Companies.ActivityDeedHere(user, companyName, pick, false));
                        else if (acts[i] == "rent") { if (await Confirm(p, "Let the account of " + companyName + " receive the rent of every deed of " + pick + " that you own?")) Say(p, Companies.RentToCompany(user, companyName, pick)); }
                        else if (acts[i] == "remove") { if (await Confirm(p, "Remove the activity " + pick + "? Its deeds stay company property.")) Say(p, Companies.RemoveActivity(user, companyName, pick)); }
                        break;
                    }
                }
            }
        }

        // ---------- one company ----------
        static async Task CompanyMenu(Player p, User user, string companyName)
        {
            while (true)
            {
                bool board, member, employee, hasShares, pays, solo; string header; int nMembers, nBoard, nEmployees, nRules, nDeeds, nActivities, nOpen, nInvites, nOffers; string feeText;
                lock (CompaniesPlugin.Lock)
                {
                    var c = Companies.Find(companyName); var f = c == null ? null : Companies.Form(c.Form);
                    if (c == null || f == null) return;
                    board = Companies.IsBoard(c, user); member = Companies.IsMember(c, f, user); employee = Companies.IsEmployee(c, user);
                    hasShares = f.HasShares; pays = f.Profit != ProfitRule.None; solo = f.MaxMembers == 1 && !f.HasShares;
                    nMembers = Companies.Holdings(c, f).Count; nBoard = c.Board.Count; nEmployees = c.Employees.Count; nRules = c.Employees.Sum(e => e.Rules?.Count ?? 0);
                    nDeeds = c.Deeds.Count; nActivities = c.Activities?.Count ?? 0; nInvites = c.Invites.Count + (c.BoardInvites?.Count ?? 0);
                    nOpen = CompaniesPlugin.Data.Proposals.Count(x => !x.Done && x.CompanyId == c.Id);
                    nOffers = S.UnitsEnabled ? Companies.OffersOf(c).Count : 0;
                    feeText = S.FeesEnabled && c.Fee != null && c.Fee.Active ? c.Fee.Describe(c.Currency) : "none";
                    header = "<b>" + c.Name + "</b> (" + f.DisplayName + ")\n" + (string.IsNullOrEmpty(c.Currency) ? "" : "In the account: " + Companies.Money(Companies.Balance(c)) + " " + c.Currency + "\n") +
                             "You are: " + string.Join(", ", new[] { board ? "board" : null, member ? "member" : null, employee ? "employee" : null }.Where(x => x != null));
                }
                bool decides = board || member;
                var rows = new List<(string Text, string Button, string Act)>();
                void Head(string text) { rows.Add(("<b>" + text + "</b>", null, null)); }
                void Add(string text, string button, string act) { rows.Add((text, button, act)); }
                Head("Company");
                Add("Overview: form, account, members, board and rules", "Open", "info");
                if (decides && !solo) Add("Members and board: " + nMembers + " member" + (nMembers == 1 ? "" : "s") + ", " + nBoard + " on the board" + (nInvites > 0 ? ", " + nInvites + " invitation" + (nInvites == 1 ? "" : "s") + " open" : ""), "Manage", "people");
                Add("Proposals: " + (nOpen == 0 ? "none open" : nOpen + " open"), "Vote", "vote");
                if (S.WagesEnabled)
                {
                    Head("Work and wages");
                    Add("Wages: " + nEmployees + " employee" + (nEmployees == 1 ? "" : "s") + ", " + nRules + " wage rule" + (nRules == 1 ? "" : "s") + "; progress per rule", "View", "wages");
                    if (decides) Add("Add a wage rule for someone (five steps)", "Add", "wage");
                    Add("Pay earned wages now (otherwise at login)", "Pay", "payroll");
                    if (decides) Add("Remove someone's wage rules, or end their employment", "Open", "endwage");
                    if (employee) Add("Quit my job here", "Quit", "quit");
                }
                if (S.WagesEnabled || S.ActivitiesEnabled)
                {
                    Head("Land and activities");
                    if (S.WagesEnabled && board) Add("Company land: " + nDeeds + " deed" + (nDeeds == 1 ? "" : "s") + ". Count the deed I stand on (wage rules, activities)", "Add", "deed");
                    if (S.WagesEnabled && board && nDeeds > 0) Add("Stop counting the deed I stand on as company land", "Remove", "undeed");
                    if (S.ActivitiesEnabled) Add("Activities (hotel, flats, shop, casino): " + nActivities, "Open", "activities");
                }
                if ((S.FeesEnabled && (decides || member)) || (pays && decides) || (S.UnitsEnabled && hasShares && member))
                {
                    Head("Money");
                    if (S.FeesEnabled && (decides || member)) Add("Membership fee: " + feeText + "; who paid, propose a change", "Open", "fees");
                    if (S.PayoutsEnabled && pays && decides) Add("Profit: pay out to the members, sharing rule, reserve", "Open", "profit");
                    else if (!S.PayoutsEnabled && pays && decides) Add("Profit sharing: not switched on yet on this server", "Why?", "profitoff");
                    if (S.UnitsEnabled && hasShares && member) Add("Units: sell, buy or hand over" + (nOffers > 0 ? "; " + nOffers + " offer" + (nOffers == 1 ? "" : "s") + " open" : ""), "Open", "units");
                }
                Head("Other");
                if (decides) Add("Change legal form or dissolve (a vote)", "Open", "form");
                if (member) Add("Leave this company", "Leave", "leave");
                Add("What do these options mean?", "Explain", "help");
                Add("Back to all companies", "Back", "back");

                string choice = await Menu(p, user, companyName, header, rows);
                if (choice == null) return;
                switch (choice)
                {
                    case "back": return;
                    case "info":
                    {
                        string text; lock (CompaniesPlugin.Lock) { var c = Companies.Find(companyName); text = c == null ? "This company no longer exists." : Companies.InfoText(c); }
                        await Read(p, user, companyName, text); break;
                    }
                    case "wages":
                    {
                        string text; lock (CompaniesPlugin.Lock) { var c = Companies.Find(companyName); text = c == null ? "This company no longer exists." : c.Employees.Count == 0 ? "No employees yet. Add one with \"Add a wage rule for someone\": the first wage rule makes that player an employee." : Companies.WageText(c); }
                        await Read(p, user, "Wages of " + companyName, text); break;
                    }
                    case "wage": await WageWizard(p, user, companyName); break;
                    case "vote": await VoteWizard(p, user); break;
                    case "payroll": Say(p, Companies.Payroll(user, companyName)); break;
                    case "deed": Say(p, Companies.DeedHere(user, companyName, true)); break;
                    case "undeed": Say(p, Companies.DeedHere(user, companyName, false)); break;
                    case "quit": if (await Confirm(p, "Stop working for " + companyName + "?")) Say(p, Companies.Quit(user, companyName)); break;
                    case "leave": if (await Confirm(p, "Leave " + companyName + "?")) Say(p, Companies.Leave(user, companyName)); break;
                    case "endwage": await EndWageWizard(p, user, companyName); break;
                    case "people": await PeopleWizard(p, user, companyName); break;
                    case "activities": await ActivitiesWizard(p, user, companyName, board); break;
                    case "fees": if (await FeeWizard(p, user, companyName, decides)) return; break;
                    case "profit": await ProfitWizard(p, user, companyName); break;
                    case "profitoff": Say(p, "Profit sharing (payouts to members) is not switched on yet on this server. The admins switch the parts of this test on one at a time: wages first, then profit sharing, then trading units."); break;
                    case "help": await Read(p, user, "Company menu explained", MenuHelp); break;
                    case "units": await UnitsWizard(p, user, companyName); break;
                    case "form":
                    {
                        var forms = S.Forms.ToList();
                        var o = forms.Select(f => "Change into: " + f.DisplayName).ToList(); o.Add("Dissolve the company"); o.Add("Back");
                        int k = await Pick(p, "This becomes a proposal the company votes on.", o);
                        if (k >= 0 && k < forms.Count) Say(p, Companies.Simple(user, companyName, Decision.ChangeForm, "form", forms[k].Key, 0, "change the legal form to " + forms[k].Key, false));
                        else if (k == forms.Count && await Confirm(p, "Propose to dissolve " + companyName + "?")) Say(p, Companies.Simple(user, companyName, Decision.Dissolve, "dissolve", "", 0, "dissolve the company", false));
                        break;
                    }
                }
            }
        }

        // ---------- 0.10.0: units for sale ----------
        static async Task UnitsWizard(Player p, User user, string company)
        {
            while (true)
            {
                string header; List<UnitOffer> offers; List<string> can; long mine; bool sellable, leaveBySelling; double buyIn; string currency;
                lock (CompaniesPlugin.Lock)
                {
                    var c = Companies.Find(company); var f = c == null ? null : Companies.Form(c.Form);
                    if (c == null || f == null) return;
                    header = Companies.OffersText(c, f, user); offers = Companies.OffersOf(c);
                    can = offers.Select(o => Companies.CannotAcceptBecause(o, c, f, user)).ToList();
                    mine = c.Units.TryGetValue(user.Name, out var h) ? h : 0; buyIn = c.BuyIn; currency = c.Currency;
                    sellable = f.HasShares && f.Transfer != ShareTransfer.None && mine > 0;
                    leaveBySelling = sellable && f.Exit == ExitRule.SellToMembers && Companies.Holdings(c, f).Count > 1;
                }
                // the text lines of the header become plain rows; the offer lines get their own buttons below
                var rows = new List<(string Text, string Button, string Act)>();
                foreach (var line in header.Split('\n')) if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("  #")) rows.Add((line.Trim(), null, null));
                if (offers.Count > 0) rows.Add(("<b>Offers</b>", null, null));
                for (int i = 0; i < offers.Count; i++)
                {
                    var o = offers[i];
                    bool own = string.Equals(o.Seller, user.Name, StringComparison.OrdinalIgnoreCase);
                    rows.Add((Companies.OfferLine(o) + (can[i] == null ? "" : own ? "" : "  (" + can[i] + ")"), can[i] == null ? "Buy" : own ? "Withdraw" : null, can[i] == null ? "buy" + i : own ? "withdraw" + i : null));
                }
                rows.Add(("<b>Actions</b>", null, null));
                if (sellable) rows.Add(("Offer some of my " + mine + " units for sale (to one player or to every member)", "Sell", "sell"));
                if (mine > 0) rows.Add(("Hand units to someone for free", "Give", "gift"));
                if (leaveBySelling) rows.Add(("Leave: offer all my " + mine + " units to the members; I am out the moment one buys", "Leave", "leaveoffer"));
                rows.Add(("Back", "Back", "back"));
                string act = await Menu(p, user, "Units of " + company, "", rows);
                if (act == null || act == "back") return;
                if (act.StartsWith("buy"))
                {
                    var o = offers[int.Parse(act.Substring(3))];
                    if (await Confirm(p, "Buy " + o.Units + " units of " + company + " from " + o.Seller + " for " + N(Companies.OfferTotal(o)) + " " + currency + "? The money goes from your account to the seller as an ordinary transfer."))
                        Say(p, Companies.Accept(user, o.Id));
                    continue;
                }
                if (act.StartsWith("withdraw")) { Say(p, Companies.Withdraw(user, offers[int.Parse(act.Substring(8))].Id)); continue; }
                switch (act)
                {
                    case "gift":
                    {
                        var to = await PickPlayer(p, "Hand units to whom, for free?"); if (to == null) break;
                        var n = await Number(p, "How many units?", "units", 1, 1, Math.Max(1, mine), true); if (n == null) break;
                        Say(p, Companies.Transfer(user, company, to, (long)n.Value));
                        break;
                    }
                    case "sell":
                    case "leaveoffer":
                    {
                        long units = mine;
                        if (act == "sell") { var n = await Number(p, "How many of your " + mine + " units do you offer?", "units", Math.Min(mine, 1), 1, Math.Max(1, mine), true); if (n == null) break; units = (long)n.Value; }
                        var price = await Number(p, "Price per unit in " + currency + " (0 = free)." + (buyIn > 0 ? " New members pay " + N(buyIn) + " per unit as buy-in." : ""), currency, buyIn > 0 ? buyIn : 1, 0, 1000000000, false);
                        if (price == null) break;
                        string to = "";
                        if (act == "sell")
                        {
                            int k = await Pick(p, "Offer to whom?", new List<string> { "Every member of " + company + " (first to accept buys)", "One player (member or not)", "Cancel" });
                            if (k == 1) { to = await PickPlayer(p, "Offer the units to whom?"); if (to == null) break; }
                            else if (k != 0) break;
                        }
                        if (await Confirm(p, "Offer " + units + " units of " + company + " for " + N(price.Value) + " " + currency + " each (" + N(units * price.Value) + " in all) to " + (to == "" ? "every member" : to) + "?" + (act == "leaveoffer" ? " You leave the company the moment a member buys them." : "")))
                            Say(p, Companies.Offer(user, company, units, price.Value, to, act == "leaveoffer"));
                        break;
                    }
                }
            }
        }

        /// <summary>Main menu: offers of units this player can accept, in any company (also as an outsider).</summary>
        static async Task OffersWizard(Player p, User user)
        {
            List<UnitOffer> list; List<string> lines; string currency(UnitOffer o) { lock (CompaniesPlugin.Lock) return CompaniesPlugin.Data.Companies.FirstOrDefault(x => x.Id == o.CompanyId)?.Currency ?? ""; }
            lock (CompaniesPlugin.Lock) { list = Companies.OffersFor(user); lines = list.Select(Companies.OfferLine).ToList(); }
            if (list.Count == 0) { Say(p, "No units are on offer to you right now."); return; }
            lines.Add("Back");
            int i = await Pick(p, "Units offered to you. Payment is an ordinary transfer from your account to the seller.", lines);
            if (i < 0 || i >= list.Count) return;
            var o = list[i];
            if (await Confirm(p, "Buy " + o.Units + " units from " + o.Seller + " for " + N(Companies.OfferTotal(o)) + " " + currency(o) + "?")) Say(p, Companies.Accept(user, o.Id));
        }

        // ---------- wage rule, step by step ----------
        static async Task WageWizard(Player p, User user, string company)
        {
            var who = await PickPlayer(p, "<b>New wage rule</b>\nStep 1 of 5: for whom?");
            if (who == null) return;

            int t = await Pick(p, "Step 2 of 5: which time counts?", new List<string> { "Time online", "Time offline", "All time, online or not", "Cancel" });
            if (t < 0 || t > 2) return;
            var time = t == 0 ? WageTime.Online : t == 1 ? WageTime.Offline : WageTime.Always;

            int per = await Pick(p, "Step 3 of 5: how long is one period?", new List<string> { "1 hour", "1 day (24 hours)", "1 week (168 hours)", "Another number of hours", "Cancel" });
            double hours;
            if (per == 0) hours = 1; else if (per == 1) hours = 24; else if (per == 2) hours = 168;
            else if (per == 3) { var h = await Number(p, "Hours in one period:", "hours", 1, 1, 744, false); if (h == null) return; hours = Math.Max(0.05, h.Value); }
            else return;

            int kind = await Pick(p, "Step 4 of 5: what does one period pay?", new List<string>
            {
                "A fixed amount",
                "A percentage of the money in the company account",
                "A fixed amount plus a bonus for every action on company property",
                "An amount by the share of the time spent on a company deed",
                "I write the formula myself",
                "Cancel",
            });
            string formula;
            if (kind == 0) { var a = await Number(p, "Amount per period:", "per period", 10, 0, 1000000, false); if (a == null) return; formula = N(a.Value); }
            else if (kind == 1)
            {
                var pc = await Number(p, "Percentage of the company's money per period:", "%", 1, 0, 100, false); if (pc == null) return;
                var cap = await Number(p, "At most how much per period? (0 = no maximum)", "maximum", 0, 0, 1000000, false); if (cap == null) return;
                formula = cap.Value > 0 ? "min(balance*" + N(pc.Value) + "%; " + N(cap.Value) + ")" : "balance*" + N(pc.Value) + "%";
            }
            else if (kind == 2)
            {
                var a = await Number(p, "Fixed amount per period:", "per period", 5, 0, 1000000, false); if (a == null) return;
                var b = await Number(p, "Bonus per action (in hundredths: 50 = 0.50):", "hundredths", 50, 0, 100000, true); if (b == null) return;
                formula = N(a.Value) + " + actions*" + N(b.Value / 100.0);
            }
            else if (kind == 3) { var a = await Number(p, "Amount for a period spent fully on the deed:", "per period", 10, 0, 1000000, false); if (a == null) return; formula = N(a.Value) + "*deedshare"; }
            else if (kind == 4)
            {
                formula = await Ask(p, "Formula for one period. Values: " + string.Join(", ", WageFormula.Values.Keys) + ". Also + - * / ( ) % min(a; b) max(a; b).", "10");
                if (formula == null) return;
                var bad = WageFormula.Check(formula);
                if (bad != null) { Say(p, "That formula does not work: " + bad); return; }
            }
            else return;

            var rule = new WageRule { Time = time, PerHours = Math.Round(hours, 2), Formula = formula };
            var conditions = new List<string>();
            if (time != WageTime.Offline)
            {
                int c = await Pick(p, "Step 5 of 5: any conditions?", new List<string>
                {
                    "No conditions",
                    "Only time on a company deed counts",
                    "Only pays with a minimum number of actions on company property",
                    "Both: on the deed, and a minimum number of actions",
                    "Cancel",
                });
                if (c < 0 || c > 3) return;
                if (c == 1 || c == 3) conditions.Add("deed");
                if (c == 2 || c == 3) { var n = await Number(p, "Minimum number of actions per period:", "actions", 3, 1, 100000, true); if (n == null) return; conditions.Add("actions=" + (int)n.Value); }
            }
            var capDay = await Number(p, "At most how much per day for this rule? (0 = no maximum)", "per day", 0, 0, 1000000, false);
            if (capDay == null) return;
            if (capDay.Value > 0) conditions.Add("cap=" + N(capDay.Value));
            string conditionText = string.Join(" ", conditions);
            var wrong = WageRules.ReadConditions(conditionText, rule);
            if (wrong != null) { Say(p, wrong); return; }

            string currency; lock (CompaniesPlugin.Lock) { currency = Companies.Find(company)?.Currency ?? ""; }
            if (!await Confirm(p, "<b>" + who + "</b> at " + company + ":\n" + rule.Describe(currency) + "\n\nPropose this wage rule?")) return;
            string payload = rule.Time + "|" + rule.PerHours.ToString(CultureInfo.InvariantCulture) + "|" + rule.Formula + "|" + conditionText;
            Say(p, Companies.Wage(user, company, who, payload, rule));
        }

        static async Task EndWageWizard(Player p, User user, string company)
        {
            List<string> names;
            lock (CompaniesPlugin.Lock) { names = Companies.Find(company)?.Employees.Select(e => e.Name).ToList() ?? new List<string>(); }
            if (names.Count == 0) { Say(p, "No employees."); return; }
            var options = new List<string>(names) { "Back" };
            int i = await Pick(p, "Which employee?", options);
            if (i < 0 || i >= names.Count) return;
            int k = await Pick(p, names[i], new List<string> { "Propose to remove all wage rules (stays employed)", "Propose to end the employment", "Back" });
            if (k == 0) Say(p, Companies.Simple(user, company, Decision.Board, "wageclear", names[i], 0, "remove the wage rules of " + names[i], false));
            if (k == 1) Say(p, Companies.Simple(user, company, Decision.Board, "fire", names[i], 0, "end the employment of " + names[i], false));
        }

        static async Task PeopleWizard(Player p, User user, string company)
        {
            int k = await Pick(p, "<b>Members and board of " + company + "</b>\n" +
                "Members own the company: they vote and share in the profit. The board runs it and manages the bank account; a board member does not have to be a member. Every choice here is a proposal the company votes on.",
                new List<string> { "Invite a new member: a vote and a share; they accept themselves", "Propose someone for the board: runs the company; they accept themselves", "Propose to remove someone from the board", "Propose the buy-in: one payment a new member makes to join", "Back" });
            if (k < 0 || k > 3) return;
            if (k == 3) { var a = await Number(p, "Buy-in: what a new member pays once to join (0 = free):", "to join", 0, 0, 1000000, false); if (a != null) Say(p, Companies.Simple(user, company, Decision.Ordinary, "buyin", "", a.Value, "set the buy-in to " + N(a.Value), false)); return; }
            var who = await PickPlayer(p, "Who?"); if (who == null) return;
            if (k == 0)
            {
                // 0.8.0: partnership / private company: the proposal says how many new units the member gets (suggestion: the average holding).
                bool issues; long suggest = 0, total = 0;
                lock (CompaniesPlugin.Lock) { var c = Companies.Find(company); var f = c == null ? null : Companies.Form(c.Form); issues = Companies.IssuesUnits(f); if (issues) { suggest = Companies.NewMemberUnits(c, f); total = Companies.Holdings(c, f).Values.Sum(); } }
                long units = 0;
                if (issues)
                {
                    var n = await Number(p, "How many new units does " + who + " get? The members now hold " + total + " units together. " + suggest + " (the average member) gives " + who + " " + System.Math.Round(100.0 * suggest / System.Math.Max(1, total + suggest), 1) + " %; everyone else's share shrinks by the same factor.", "units", suggest, 1, 1000000, true);
                    if (n == null) return; units = (long)n.Value;
                }
                Say(p, Companies.Admit(user, company, who, units));
            }
            else Say(p, Companies.Simple(user, company, Decision.Board, k == 1 ? "board-add" : "board-remove", who, 0, (k == 1 ? "add " : "remove ") + who + (k == 1 ? " to" : " from") + " the board", false));
        }

        static async Task BoardInviteWizard(Player p, User user, string company)
        {
            int k = await Pick(p, "<b>" + company + "</b> invites you onto its board.\nThe board runs the company and manages its bank account. You do not become a member by this.",
                new List<string> { "Accept: join the board", "Decline", "Decide later" });
            if (k == 0) Say(p, Companies.AnswerBoardInvite(user, company, true));
            else if (k == 1) Say(p, Companies.AnswerBoardInvite(user, company, false));
        }

        const string MenuHelp =
            "<b>Overview</b>: the company, its form, account, members, board and rules.\n" +
            "<b>Wages</b>: employees and the rules that pay them; \"Pay earned wages now\" pays what is owed at once (otherwise it happens at login).\n" +
            "<b>Add a wage rule</b>: a proposal: who, which time counts, how much per period, conditions.\n" +
            "<b>Count the deed as company land</b>: wage rules that count time or actions on company land, and activities, use these deeds. It does not change who may use the deed; do that in the deed's \"Who can access\" with the titles \"<company> Board\" and \"<company> Staff\".\n" +
            "<b>Activities</b>: what the company does: hotel, flats, shop, casino, with their deeds, residents and rent.\n" +
            "<b>Members and board</b>: members own the company (vote, share in the profit). The board runs it and manages the account. Inviting a member and proposing a board seat are votes; the player then accepts or declines themselves. The buy-in is one payment a new member makes to join.\n" +
            "<b>Membership fee</b>: a fee every member pays, once or every period, decided by vote.\n" +
            "<b>Profit</b>: pay out money to the members, by the sharing rule of the legal form; part can stay as a reserve.\n" +
            "<b>Units</b>: your share of the company. Offer units for sale to one player or to every member; the buyer accepts in this menu and pays the seller with an ordinary transfer, then the units move. A partnership votes on every sale; in a private limited company the members may take an outsider's deal first. Handing units over for free stays possible.\n" +
            "<b>Change legal form or dissolve</b>: a vote with a larger majority.\n" +
            "<b>Leave / Quit my job</b>: stop being a member, or stop being an employee. In a partnership or private limited company you leave by selling your units to the members (menu Units); a cooperative buys them back at the buy-in.";

        // ---------- joining and membership fees ----------
        static async Task InviteWizard(Player p, User user, string company)
        {
            string cost;
            lock (CompaniesPlugin.Lock) { var c = Companies.Find(company); var f = c == null ? null : Companies.Form(c.Form); if (c == null || f == null) return; cost = "<b>" + c.Name + "</b> (" + f.DisplayName + ") invites you to become a member.\n" + Companies.JoinCostText(c, f, Companies.InvitedUnits(c, f, user.Name)); }
            int k = await Pick(p, cost, new List<string> { "Accept: become a member", "Decline", "Decide later" });
            if (k == 0) Say(p, Companies.AnswerInvite(user, company, true));
            else if (k == 1) Say(p, Companies.AnswerInvite(user, company, false));
        }

        static async Task JoinWizard(Player p, User user)
        {
            List<string> names; var texts = new List<string>();
            lock (CompaniesPlugin.Lock)
            {
                var list = CompaniesPlugin.Data.Companies.Where(c => !c.Closed && !Involved(c, user)).OrderBy(c => c.Name).Take(20).ToList();
                names = list.Select(c => c.Name).ToList();
                foreach (var c in list) { var f = Companies.Form(c.Form); texts.Add(c.Name + " (" + (f?.DisplayName ?? c.Form) + ")"); }
            }
            if (names.Count == 0) { Say(p, "There is no company you could join yet."); return; }
            texts.Add("Back");
            int i = await Pick(p, "Ask to join which company?", texts);
            if (i < 0 || i >= names.Count) return;
            string cost;
            lock (CompaniesPlugin.Lock) { var c = Companies.Find(names[i]); var f = c == null ? null : Companies.Form(c.Form); if (c == null || f == null) return; cost = Companies.JoinCostText(c, f); }
            if (!await Confirm(p, "Ask to join " + names[i] + "?\n" + cost + "\nWhere joining is not open, the members vote first.")) return;
            Say(p, Companies.Admit(user, names[i], user.Name));
        }

        /// <summary>Returns true when a panel was opened (the menu then closes so the panel can be read).</summary>
        static async Task<bool> FeeWizard(Player p, User user, string company, bool decides)
        {
            var options = new List<string> { "See the fee and what every member paid" };
            if (decides) options.Add("Propose what membership costs");
            options.Add("Back");
            int k = await Pick(p, "Membership fee of " + company + ".\nMembership costs [amount] [once | every period]. The members decide it by vote; an increase is a new vote.", options);
            if (k == 0) { CompaniesCommands.Fees(user, company); return true; }
            if (!decides || k != 1) return false;
            var amount = await Number(p, "What does membership cost? (0 = no fee)", "amount", 10, 0, 100000000, false);
            if (amount == null) return false;
            bool periodic = false; double hours = 168;
            if (amount.Value > 0)
            {
                int kind = await Pick(p, "Paid how?", new List<string> { "Once, when someone joins", "Every period, by every member", "Back" });
                if (kind < 0 || kind > 1) return false;
                periodic = kind == 1;
                if (periodic)
                {
                    int per = await Pick(p, "How long is one period?", new List<string> { "A day", "A week", "30 days", "Another number of hours", "Back" });
                    if (per < 0 || per > 3) return false;
                    if (per == 0) hours = 24; else if (per == 1) hours = 168; else if (per == 2) hours = 720;
                    else { var h = await Number(p, "Hours per period:", "hours", 48, 1, 8760, false); if (h == null) return false; hours = h.Value; }
                }
            }
            var rule = new FeeRule { Amount = amount.Value, Periodic = periodic, PeriodHours = hours };
            if (!await Confirm(p, "Propose this to the members of " + company + "?\n<b>Membership: " + rule.Describe(Companies.CurrencyOf(company)) + "</b>")) return false;
            Say(p, Companies.Fee(user, company, amount.Value, periodic, hours));
            return false;
        }

        static async Task ProfitWizard(Player p, User user, string company)
        {
            int k = await Pick(p, "<b>Profit of " + company + "</b>\n" + Companies.PayoutPreview(user, company, 0) + "\nEach choice becomes a proposal the company votes on.", new List<string> { "Pay out an amount to the members", "Change how profit is shared", "Change the share that stays behind as reserve", "Back" });
            if (k == 0)
            {
                // 0.9.0: show who would get what before the proposal is made
                while (true)
                {
                    var a = await Number(p, "Amount to pay out:", "amount", 100, 1, 100000000, false); if (a == null) return;
                    int c = await Pick(p, "<b>Payout of " + company + "</b>\n" + Companies.PayoutPreview(user, company, a.Value), new List<string> { "Propose this payout", "Choose another amount", "Back" });
                    if (c == 0) { Say(p, Companies.Payout(user, company, a.Value, "")); return; }
                    if (c != 1) return;
                }
            }
            else if (k == 1)
            {
                int r = await Pick(p, "Share profit:", new List<string> { "By units held", "Equally per member", "By wages received since the last payout", "Back" });
                if (r >= 0 && r <= 2) CompaniesCommands.ProfitRule(user, company, r == 0 ? "pershare" : r == 1 ? "equal" : "wages");
            }
            else if (k == 2) { var a = await Number(p, "Percentage of every payout that stays in the company:", "%", 20, 0, 100, true); if (a != null) Say(p, Companies.Simple(user, company, Decision.Dividend, "reserve", "", a.Value, "keep " + N(a.Value) + " % of every payout as reserve", false)); }
        }
    }

    /// <summary>Eco's own list window (ViewEditor + ButtonList, as the game uses for registrar lists). Returns false when it cannot be shown.</summary>
    public static class NativeList
    {
        /// <summary>0.9.0: a window with one row per item; rows without a button are plain text. The callback gets the index of the clicked row, or -1 when the player closes the window.</summary>
        public static bool Pick(User user, string title, List<(string Text, string Button)> rows, Action<int> chosen)
        {
            if (user?.Player?.Client == null) return false;
            try
            {
                var list = new Eco.Gameplay.UI.ButtonList();
                list.Title = Localizer.NotLocalizedStr(title);
                var entries = new List<Eco.Gameplay.UI.ButtonListEntry>();
                for (int i = 0; i < rows.Count; i++)
                    entries.Add(new Eco.Gameplay.UI.ButtonListEntry { Title = Localizer.NotLocalizedStr(rows[i].Text), ButtonText = rows[i].Button ?? "", HasApplyButton = rows[i].Button != null, Handle = i });
                list.List.Set(entries);
                bool clicked = false;
                list.ApplyClickedEvent = (pl, o) =>
                {
                    try
                    {
                        int i = (o as Eco.Gameplay.UI.ButtonListEntry)?.Handle is int n ? n : -1;
                        if (clicked || i < 0 || i >= rows.Count || rows[i].Button == null) return;
                        clicked = true;
                        // close first, then answer: the next window or pop-up must open after this one is gone
                        try { Eco.Gameplay.Systems.ViewEditor.CloseForUser(user, Eco.Gameplay.Systems.ViewEditor.WindowType.Simple); } catch { }
                        chosen(i);
                    }
                    catch (Exception e) { CompaniesPlugin.Note("menu click failed: " + e.Message); }
                };
                list.DeletedClickedEvent = (pl, o) => { };
                list.SecondaryClickedEvent = (pl, o) => { };
                Eco.Gameplay.Systems.ViewEditor.Edit(user, list, null, null, string.Empty, null, title, Eco.Gameplay.Systems.ViewEditor.WindowType.Simple, false, null, _ => { try { if (!clicked) chosen(-1); } catch { } });
                return true;
            }
            catch (Exception e) { CompaniesPlugin.Note("menu window failed: " + e.Message); return false; }
        }

        public static bool Show(User user, string title, List<(string Text, string Button, Action<Player> Act)> items)
        {
            if (user?.Player?.Client == null) return false; // only for players who are online
            try
            {
                var list = new Eco.Gameplay.UI.ButtonList();
                list.Title = Localizer.NotLocalizedStr(title);
                list.List.Set(items.Select(i => new Eco.Gameplay.UI.ButtonListEntry { Title = Localizer.NotLocalizedStr(i.Text), ButtonText = i.Button, Handle = i.Act }).ToList());
                list.ApplyClickedEvent = (pl, o) => { try { Eco.Gameplay.Systems.ViewEditor.CloseForUser(user, Eco.Gameplay.Systems.ViewEditor.WindowType.Simple); ((o as Eco.Gameplay.UI.ButtonListEntry)?.Handle as Action<Player>)?.Invoke(pl); } catch (Exception e) { CompaniesPlugin.Note("list click failed: " + e.Message); } };
                list.DeletedClickedEvent = (pl, o) => { };
                list.SecondaryClickedEvent = (pl, o) => { };
                Eco.Gameplay.Systems.ViewEditor.Edit(user, list, null, null, string.Empty, null, title, Eco.Gameplay.Systems.ViewEditor.WindowType.Simple);
                return true;
            }
            catch (Exception e) { CompaniesPlugin.Note("list window failed, using the chat list: " + e.Message); return false; }
        }
    }
}
