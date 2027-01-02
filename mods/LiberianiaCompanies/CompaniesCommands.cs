namespace LiberianiaCompanies
{
    using System;
    using System.Linq;
    using System.Text;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;

    // 0.5.1: Eco shows the list of sub commands when a player types a command that has sub commands without one,
    // so the bare /company never reached the menu. /companies is a separate command without sub commands and opens it.
    [ChatCommandHandler]
    public static class CompaniesMenuCommand
    {
        [ChatCommand("Liberiania Companies: opens the companies menu", ChatAuthorizationLevel.User)]
        public static void Companies(User user) => CompaniesCommands.OpenMenu(user);
    }

    // No shortcut arguments on purpose: Eco registers a shortcut as a global key, and a clash stops the server from starting.
    [ChatCommandHandler]
    public static class CompaniesCommands
    {
        // 0.8.0: long answers in a window that stays until closed (feedback 17-12: the pop-up disappeared too fast).
        static void Say(User user, string text)
        {
            try
            {
                if (string.IsNullOrEmpty(text)) return;
                if (text.Length > 120 || text.Contains("\n")) user.Player?.OpenInfoPanel("Companies", text, "LiberianiaCompanies");
                else user.Player?.InfoBoxLocStr(text);
            }
            catch { }
        }
        static void Panel(User user, string title, string text) { try { user.Player?.OpenInfoPanel(title, text, "LiberianiaCompanies"); } catch { } }
        static bool Blocked(User user)
        {
            var no = Companies.AccessBlocked(user);
            if (no != null) { Say(user, no); return true; }
            try { Companies.Sweep(); } catch { }
            return false;
        }

        [ChatCommand("Liberiania Companies. The menu: /companies. All commands: /company help", ChatAuthorizationLevel.User)]
        public static void Company(User user) => OpenMenu(user);

        public static void OpenMenu(User user) { if (Blocked(user)) return; CompaniesMenu.Open(user); }

        [ChatSubCommand("Company", "Opens the companies menu", ChatAuthorizationLevel.User)]
        public static void Menu(User user) => OpenMenu(user);

        [ChatSubCommand("Company", "Explains companies and all commands", ChatAuthorizationLevel.User)]
        public static void Help(User user)
        {
            if (Blocked(user)) return;
            var sb = new StringBuilder();
            sb.AppendLine("<b>Liberiania Companies " + CompaniesPlugin.Version + " (test version)</b>");
            sb.AppendLine("A company is a name, a bank account and a list of members. Its legal form sets the rules: who can join, who decides, how profit is shared and who is liable.");
            sb.AppendLine();
            sb.AppendLine("<b>Type /companies for the menu.</b> Everything below can also be done there, step by step.");
            sb.AppendLine();
            sb.AppendLine("/company forms: the legal forms and their rules");
            sb.AppendLine("/company found <form>, <name>, <currency (optional)>");
            sb.AppendLine("/company list   and   /company info <name>");
            sb.AppendLine("/company admit <company>, <player>: propose to invite someone;  /company join <company>: ask to join yourself;  /company accept|decline <company>: answer an invitation");
            sb.AppendLine("/company fee <company>, <amount>, <once|periodic>, <hours>: propose what membership costs;  /company fees <company>: who paid");
            sb.AppendLine("/company transfer <company>, <player>, <units>: hand units to someone for free, within the rules of the form");
            sb.AppendLine("/company offer <company>, <units>, <price per unit>[, <player>]: offer units for sale;  /company offers [company]: what is on offer;  /company buy <number>: accept;  /company withdraw <number>");
            sb.AppendLine("/company payout <company>, <amount>, <currency (optional)>: propose a payout to the members");
            sb.AppendLine("/company buyin <company>, <amount>: propose what a new member pays in per unit");
            sb.AppendLine("/company profitrule <company>, pershare|equal|wages  and  /company reserve <company>, <percent>: propose how profit is shared and how much stays behind");
            sb.AppendLine("/company wagehelp: how wage rules work;  /company wage ...: propose a wage rule;  /company hire <company>, <player>, <amount per day>: the simple version");
            sb.AppendLine("/company wages <company>: employees, rules and progress;  /company deed <company>: register the deed you stand on");
            sb.AppendLine("/company wageclear, /company fire: propose to end rules or employment;  /company payroll <company>: pay now;  /company quit <company>: stop working there");
            sb.AppendLine("/company activities <company>: what the company does (hotel, flats, shop, casino);  board: /company activity <company>, <hotel|flats|shop|other>, <name>;  /company activitydeed|activityundeed <company>, <activity>: the deed you stand on;  /company rentto <company>, <activity>: rent to the company account;  /company activityremove <company>, <activity>");
            sb.AppendLine("/company board <company>, <player>, add|remove: propose a change of the board");
            sb.AppendLine("/company form <company>, <new form>: propose to change the legal form");
            sb.AppendLine("/company dissolve <company>: propose to dissolve");
            sb.AppendLine("/company proposals: open proposals you can vote on");
            sb.AppendLine("/company vote <number>, yes|no");
            sb.AppendLine("/company leave <company>");
            sb.AppendLine();
            sb.AppendLine("Employees do not have to be members; members do not have to be employees.");
            sb.AppendLine("Money goes into a company by paying into its bank account in the normal Eco way. The board manages that account. Trust them, or write laws.");
            if (!string.IsNullOrWhiteSpace(CompaniesPlugin.Settings.FeedbackText)) { sb.AppendLine(); sb.AppendLine(CompaniesPlugin.Settings.FeedbackText); }
            Panel(user, "Companies", sb.ToString());
        }

        [ChatSubCommand("Company", "The legal forms and their rules", ChatAuthorizationLevel.User)]
        public static void Forms(User user) { if (Blocked(user)) return; Panel(user, "Legal forms", Companies.FormsText()); }

        [ChatSubCommand("Company", "Found a company: /company found <form>, <name>, <currency (optional)>", ChatAuthorizationLevel.User)]
        public static void Found(User user, string form, string name, string currency = "") { if (Blocked(user)) return; Say(user, Companies.Found(user, form, name, currency)); }

        [ChatSubCommand("Company", "All companies", ChatAuthorizationLevel.User)]
        public static void List(User user)
        {
            if (Blocked(user)) return;
            var sb = new StringBuilder();
            lock (CompaniesPlugin.Lock)
                foreach (var c in CompaniesPlugin.Data.Companies.Where(c => !c.Closed).OrderBy(c => c.Name))
                {
                    var f = Companies.Form(c.Form);
                    sb.AppendLine("<b>" + c.Name + "</b>, " + (f?.DisplayName ?? c.Form) + ", " + Companies.Holdings(c, f).Count + " member(s), board: " + string.Join(", ", c.Board));
                }
            Panel(user, "Companies", sb.Length == 0 ? "No companies yet. Found one with /company found <form>, <name>" : sb.ToString());
        }

        [ChatSubCommand("Company", "Details of a company: /company info <name>", ChatAuthorizationLevel.User)]
        public static void Info(User user, string company)
        {
            if (Blocked(user)) return;
            string text;
            lock (CompaniesPlugin.Lock) { var c = Companies.Find(company); text = c == null ? null : Companies.InfoText(c); }
            if (text == null) Say(user, "No company with that name. See /company list."); else Panel(user, "Company", text);
        }

        [ChatSubCommand("Company", "Propose a new member, or join where joining is open: /company admit <company>, <player>[, <new units>] (units: partnership and private company; default = the average member)", ChatAuthorizationLevel.User)]
        public static void Admit(User user, string company, string player, int units = 0) { if (Blocked(user)) return; Say(user, Companies.Admit(user, company, player, units)); }

        [ChatSubCommand("Company", "Ask to join a company: /company join <company>", ChatAuthorizationLevel.User)]
        public static void Join(User user, string company) { if (Blocked(user)) return; Say(user, Companies.Admit(user, company, user.Name)); }

        [ChatSubCommand("Company", "Accept an invitation to become a member: /company accept <company>", ChatAuthorizationLevel.User)]
        public static void Accept(User user, string company) { if (Blocked(user)) return; Say(user, Companies.AnswerInvite(user, company, true)); }

        [ChatSubCommand("Company", "Decline an invitation: /company decline <company>", ChatAuthorizationLevel.User)]
        public static void Decline(User user, string company) { if (Blocked(user)) return; Say(user, Companies.AnswerInvite(user, company, false)); }

        [ChatSubCommand("Company", "Propose what membership costs: /company fee <company>, <amount>, <once|periodic>, <hours per period>", ChatAuthorizationLevel.User)]
        public static void Fee(User user, string company, float amount, string onceOrPeriodic = "once", float hours = 168)
        {
            if (Blocked(user) || Off(user, CompaniesPlugin.Settings.FeesEnabled, "Membership fees")) return;
            var k = (onceOrPeriodic ?? "").Trim().ToLowerInvariant();
            if (!k.StartsWith("o") && !k.StartsWith("p")) { Say(user, "Choose once or periodic."); return; }
            Say(user, Companies.Fee(user, company, amount, k.StartsWith("p"), hours));
        }

        [ChatSubCommand("Company", "The membership fee and what every member paid: /company fees <company>", ChatAuthorizationLevel.User)]
        public static void Fees(User user, string company)
        {
            if (Blocked(user)) return;
            string text;
            lock (CompaniesPlugin.Lock) { var c = Companies.Find(company); var f = c == null ? null : Companies.Form(c.Form); text = c == null || f == null ? null : Companies.FeesText(c, f); }
            if (text == null) Say(user, "No company with that name."); else Panel(user, "Membership fee", text);
        }

        [ChatSubCommand("Company", "Hand units to someone for free: /company transfer <company>, <player>, <units>", ChatAuthorizationLevel.User)]
        public static void Transfer(User user, string company, string player, int units) { if (Blocked(user) || Off(user, CompaniesPlugin.Settings.UnitsEnabled, "Units")) return; Say(user, Companies.Transfer(user, company, player, units)); }

        // 0.10.0: units for sale
        [ChatSubCommand("Company", "Offer units for sale: /company offer <company>, <units>, <price per unit>[, <player>] (no player = to every member)", ChatAuthorizationLevel.User)]
        public static void Offer(User user, string company, int units, float pricePerUnit, string player = "") { if (Blocked(user) || Off(user, CompaniesPlugin.Settings.UnitsEnabled, "Units")) return; Say(user, Companies.Offer(user, company, units, pricePerUnit, player)); }

        [ChatSubCommand("Company", "Units on offer: /company offers [company] (without a company: the offers you can accept)", ChatAuthorizationLevel.User)]
        public static void Offers(User user, string company = "")
        {
            if (Blocked(user) || Off(user, CompaniesPlugin.Settings.UnitsEnabled, "Units")) return;
            string text;
            lock (CompaniesPlugin.Lock)
            {
                if (string.IsNullOrWhiteSpace(company))
                {
                    var list = Companies.OffersFor(user);
                    text = list.Count == 0 ? "No units are on offer to you right now." : "Units offered to you (accept with /company buy <number>):\n" + string.Join("\n", list.Select(Companies.OfferLine));
                }
                else { var c = Companies.Find(company); var f = c == null ? null : Companies.Form(c.Form); text = c == null || f == null ? "No company with that name." : Companies.OffersText(c, f, user); }
            }
            Panel(user, "Units on offer", text);
        }

        [ChatSubCommand("Company", "Accept an offer of units: /company buy <offer number>", ChatAuthorizationLevel.User)]
        public static void Buy(User user, int offer) { if (Blocked(user) || Off(user, CompaniesPlugin.Settings.UnitsEnabled, "Units")) return; Say(user, Companies.Accept(user, offer)); }

        [ChatSubCommand("Company", "Withdraw your offer of units: /company withdraw <offer number>", ChatAuthorizationLevel.User)]
        public static void Withdraw(User user, int offer) { if (Blocked(user)) return; Say(user, Companies.Withdraw(user, offer)); }

        [ChatSubCommand("Company", "Propose a payout to the members: /company payout <company>, <amount>, <currency (optional)>", ChatAuthorizationLevel.User)]
        public static void Payout(User user, string company, float amount, string currency = "") { if (Blocked(user) || Off(user, CompaniesPlugin.Settings.PayoutsEnabled, "Payouts")) return; Say(user, Companies.Payout(user, company, amount, currency)); }

        [ChatSubCommand("Company", "Propose the buy-in per unit for new members: /company buyin <company>, <amount>", ChatAuthorizationLevel.User)]
        public static void BuyIn(User user, string company, float amount) { if (Blocked(user)) return; Say(user, Companies.Simple(user, company, Decision.Ordinary, "buyin", "", amount, "set the buy-in to " + Companies.Money(amount), false)); }

        [ChatSubCommand("Company", "Propose how profit is shared: /company profitrule <company>, pershare|equal|wages", ChatAuthorizationLevel.User)]
        public static void ProfitRule(User user, string company, string rule)
        {
            if (Blocked(user) || Off(user, CompaniesPlugin.Settings.PayoutsEnabled, "Payouts")) return;
            var r = (rule ?? "").Trim().ToLowerInvariant();
            string name = r.StartsWith("p") ? "PerShare" : r.StartsWith("e") ? "EqualPerMember" : r.StartsWith("w") ? "ByWagesPaid" : null;
            if (name == null) { Say(user, "Choose pershare, equal or wages."); return; }
            string no = null;
            lock (CompaniesPlugin.Lock)
            {
                var c = Companies.Find(company); var f = c == null ? null : Companies.Form(c.Form);
                if (c == null || f == null) no = "No company with that name.";
                else if (f.Profit == LiberianiaCompanies.ProfitRule.None) no = f.DisplayName + " does not pay out profit.";
                else if (name == "PerShare" && !f.HasShares) no = f.DisplayName + " has no units to share by.";
            }
            if (no != null) { Say(user, no); return; }
            Say(user, Companies.Simple(user, company, Decision.Dividend, "profitrule", name, 0, "share profit " + name, false));
        }

        [ChatSubCommand("Company", "Propose the share of every payout that stays in the company: /company reserve <company>, <percent>", ChatAuthorizationLevel.User)]
        public static void Reserve(User user, string company, float percent)
        {
            if (Blocked(user) || Off(user, CompaniesPlugin.Settings.PayoutsEnabled, "Payouts")) return;
            if (percent < 0 || percent > 100) { Say(user, "Give a percentage from 0 to 100."); return; }
            Say(user, Companies.Simple(user, company, Decision.Dividend, "reserve", "", percent, "keep " + Companies.Money(percent) + " % of every payout as reserve", false));
        }

        static bool Off(User user, bool moduleOn, string what) { if (!moduleOn) Say(user, what + " are not switched on yet on this server."); return !moduleOn; }

        [ChatSubCommand("Company", "Propose a wage rule: /company wage <company>, <player>, <online|offline|always>, <hours>, <formula>, <conditions (optional)>", ChatAuthorizationLevel.User)]
        public static void Wage(User user, string company, string player, string time, float hours, string formula, string conditions = "")
        {
            if (Blocked(user) || Off(user, CompaniesPlugin.Settings.WagesEnabled, "Wages")) return;
            var target = Companies.UserByName(player);
            if (target == null) { Say(user, "Player not found."); return; }
            if (!Enum.TryParse<WageTime>((time ?? "").Trim(), true, out var t)) { Say(user, "Choose online, offline or always."); return; }
            if (hours < 0.05f || hours > 24 * 31) { Say(user, "The period must be between 0.05 and 744 hours."); return; }
            var rule = new WageRule { Time = t, PerHours = Math.Round(hours, 2), Formula = (formula ?? "").Trim() };
            var bad = WageFormula.Check(rule.Formula) ?? WageRules.ReadConditions(conditions, rule);
            if (bad != null) { Say(user, bad + " See /company wagehelp."); return; }
            string payload = t + "|" + rule.PerHours.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + rule.Formula + "|" + (conditions ?? "").Trim();
            Say(user, Companies.Wage(user, company, target.Name, payload, rule));
        }

        [ChatSubCommand("Company", "Shortcut: employ someone at a fixed amount per day: /company hire <company>, <player>, <amount per day>", ChatAuthorizationLevel.User)]
        public static void Hire(User user, string company, string player, float amountPerDay) { Wage(user, company, player, "always", 24, amountPerDay.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)); }

        [ChatSubCommand("Company", "Propose to remove all wage rules of an employee: /company wageclear <company>, <player>", ChatAuthorizationLevel.User)]
        public static void WageClear(User user, string company, string player) { if (Blocked(user)) return; Say(user, Companies.Simple(user, company, Decision.Board, "wageclear", (player ?? "").Trim(), 0, "remove the wage rules of " + player, false)); }

        [ChatSubCommand("Company", "Employees, their wage rules and progress: /company wages <company>", ChatAuthorizationLevel.User)]
        public static void Wages(User user, string company)
        {
            if (Blocked(user)) return;
            string text;
            lock (CompaniesPlugin.Lock) { var c = Companies.Find(company); text = c == null ? null : (c.Employees.Count == 0 ? "No employees yet." : Companies.WageText(c)); }
            if (text == null) Say(user, "No company with that name."); else Panel(user, "Wages", text);
        }

        [ChatSubCommand("Company", "How wage rules work, with examples", ChatAuthorizationLevel.User)]
        public static void WageHelp(User user)
        {
            if (Blocked(user)) return;
            var sb = new StringBuilder();
            sb.AppendLine("A wage is a list of rules. Each rule reads:");
            sb.AppendLine("<b>per [online | offline | always] [hours] the employee gets [formula], when [conditions]</b>");
            sb.AppendLine();
            sb.AppendLine("/company wage <company>, <player>, <online|offline|always>, <hours>, <formula>, <conditions>");
            sb.AppendLine();
            sb.AppendLine("<b>Formula</b>: numbers, + - * / ( ), % and min(a; b), max(a; b), with these values:");
            foreach (var v in WageFormula.Values) sb.AppendLine("  " + v.Key + ": " + v.Value);
            sb.AppendLine();
            sb.AppendLine("<b>Conditions</b> (optional, separated by spaces):");
            sb.AppendLine("  deed: only time on a deed of the company counts");
            sb.AppendLine("  actions=5: the period only pays with at least 5 actions on company property");
            sb.AppendLine("  cap=100: this rule pays at most 100 per day");
            sb.AppendLine();
            sb.AppendLine("<b>Examples</b>");
            sb.AppendLine("  online, 1, 10                      10 per hour online");
            sb.AppendLine("  always, 24, 50                     50 per day, online or not");
            sb.AppendLine("  online, 1, 12, deed                12 per hour spent on a company deed");
            sb.AppendLine("  online, 1, 4 + actions*0.5, deed actions=3     base pay plus a bonus per action");
            sb.AppendLine("  always, 24, min(balance*1%; 80)    1 % of the company's money per day, at most 80");
            sb.AppendLine("  online, 1, 10*deedshare            pay by the share of the hour spent on the deed");
            sb.AppendLine();
            sb.AppendLine("Several rules add up. The board registers company deeds with /company deed <company> while standing on them. Earned wages are paid when the employee logs in, when someone uses a company command, or with /company payroll.");
            Panel(user, "Wage rules", sb.ToString());
        }

        [ChatSubCommand("Company", "Make the deed you stand on company property for the wage rules: /company deed <company>", ChatAuthorizationLevel.User)]
        public static void Deed(User user, string company) { if (Blocked(user)) return; Say(user, Companies.DeedHere(user, company, true)); }

        [ChatSubCommand("Company", "Remove the deed you stand on from the company: /company undeed <company>", ChatAuthorizationLevel.User)]
        public static void Undeed(User user, string company) { if (Blocked(user)) return; Say(user, Companies.DeedHere(user, company, false)); }

        // ---------- activities (0.7.0) ----------
        [ChatSubCommand("Company", "What a company does (hotel, flats, shop, casino), with deeds, residents and rent: /company activities <company>", ChatAuthorizationLevel.User)]
        public static void Activities(User user, string company)
        {
            if (Blocked(user)) return;
            string text;
            lock (CompaniesPlugin.Lock) { var c = Companies.Find(company); text = c == null ? null : Companies.ActivitiesText(c); }
            if (text == null) Say(user, "No company with that name. See /company list."); else Panel(user, "Activities", text);
        }

        [ChatSubCommand("Company", "Board: add an activity: /company activity <company>, <hotel|flats|shop|other>, <name>", ChatAuthorizationLevel.User)]
        public static void Activity(User user, string company, string kind, string name) { if (Blocked(user)) return; Say(user, Companies.AddActivity(user, company, kind, name)); }

        [ChatSubCommand("Company", "Board: add the deed you stand on to an activity: /company activitydeed <company>, <activity>", ChatAuthorizationLevel.User)]
        public static void ActivityDeed(User user, string company, string activity) { if (Blocked(user)) return; Say(user, Companies.ActivityDeedHere(user, company, activity, true)); }

        [ChatSubCommand("Company", "Board: take the deed you stand on out of an activity: /company activityundeed <company>, <activity>", ChatAuthorizationLevel.User)]
        public static void ActivityUndeed(User user, string company, string activity) { if (Blocked(user)) return; Say(user, Companies.ActivityDeedHere(user, company, activity, false)); }

        [ChatSubCommand("Company", "Board: let the company account receive the rent of an activity's deeds: /company rentto <company>, <activity>", ChatAuthorizationLevel.User)]
        public static void RentTo(User user, string company, string activity) { if (Blocked(user)) return; Say(user, Companies.RentToCompany(user, company, activity)); }

        [ChatSubCommand("Company", "Board: remove an activity: /company activityremove <company>, <activity>", ChatAuthorizationLevel.User)]
        public static void ActivityRemove(User user, string company, string activity) { if (Blocked(user)) return; Say(user, Companies.RemoveActivity(user, company, activity)); }

        [ChatSubCommand("Company", "Propose to end someone's employment: /company fire <company>, <player>", ChatAuthorizationLevel.User)]
        public static void Fire(User user, string company, string player) { if (Blocked(user)) return; Say(user, Companies.Simple(user, company, Decision.Board, "fire", (player ?? "").Trim(), 0, "end the employment of " + player, false)); }

        [ChatSubCommand("Company", "Stop working for a company: /company quit <company>", ChatAuthorizationLevel.User)]
        public static void Quit(User user, string company) { if (Blocked(user)) return; Say(user, Companies.Quit(user, company)); }

        [ChatSubCommand("Company", "Pay the wages that are due now: /company payroll <company>", ChatAuthorizationLevel.User)]
        public static void Payroll(User user, string company) { if (Blocked(user)) return; Say(user, Companies.Payroll(user, company)); }

        [ChatSubCommand("Company", "Propose a change of the board: /company board <company>, <player>, add|remove", ChatAuthorizationLevel.User)]
        public static void Board(User user, string company, string player, string addOrRemove = "add")
        {
            if (Blocked(user)) return;
            bool remove = (addOrRemove ?? "").Trim().StartsWith("r", StringComparison.OrdinalIgnoreCase);
            var target = Companies.UserByName(player);
            if (target == null) { Say(user, "Player not found."); return; }
            Say(user, Companies.Simple(user, company, Decision.Board, remove ? "board-remove" : "board-add", target.Name, 0, (remove ? "remove " : "add ") + target.Name + (remove ? " from" : " to") + " the board", false));
        }

        [ChatSubCommand("Company", "Propose to change the legal form: /company form <company>, <new form>", ChatAuthorizationLevel.User)]
        public static void Form(User user, string company, string newForm) { if (Blocked(user)) return; Say(user, Companies.Simple(user, company, Decision.ChangeForm, "form", newForm, 0, "change the legal form to " + newForm, false)); }

        [ChatSubCommand("Company", "Propose to dissolve the company: /company dissolve <company>", ChatAuthorizationLevel.User)]
        public static void Dissolve(User user, string company) { if (Blocked(user)) return; Say(user, Companies.Simple(user, company, Decision.Dissolve, "dissolve", "", 0, "dissolve the company", false)); }

        [ChatSubCommand("Company", "Open proposals you can vote on", ChatAuthorizationLevel.User)]
        public static void Proposals(User user)
        {
            if (Blocked(user)) return;
            var sb = new StringBuilder();
            lock (CompaniesPlugin.Lock)
                foreach (var p in CompaniesPlugin.Data.Proposals.Where(p => !p.Done))
                {
                    var c = CompaniesPlugin.Data.Companies.FirstOrDefault(x => x.Id == p.CompanyId && !x.Closed);
                    var f = c == null ? null : Companies.Form(c.Form);
                    if (c == null || f == null) continue;
                    if (!LegalFormRules.Votes(f, Companies.Holdings(c, f), c.Board).ContainsKey(user.Name) && !user.IsAdmin) continue;
                    sb.AppendLine("#" + p.Id + "  " + c.Name + ": " + p.What + " " + p.A + (p.Amount > 0 ? " " + Companies.Money(p.Amount) : "") + (p.Units > 0 ? " " + p.Units + (p.What == "sale" ? " (offer)" : " units") : "") + (string.IsNullOrEmpty(p.B) ? "" : " -> " + p.B) +
                                  "  (by " + p.By + ", " + p.Ballots.Count(b => b.Value) + " yes, " + p.Ballots.Count(b => !b.Value) + " no)");
                }
            Panel(user, "Open proposals", sb.Length == 0 ? "Nothing to vote on." : sb.ToString() + "\nVote with /company vote <number>, yes|no");
        }

        [ChatSubCommand("Company", "Vote on a proposal: /company vote <number>, yes|no", ChatAuthorizationLevel.User)]
        public static void Vote(User user, int number, string yesOrNo = "yes")
        {
            if (Blocked(user)) return;
            var v = (yesOrNo ?? "").Trim().ToLowerInvariant();
            if (v != "yes" && v != "no" && v != "y" && v != "n") { Say(user, "Vote yes or no."); return; }
            Say(user, Companies.Vote(user, number, v.StartsWith("y")));
        }

        [ChatSubCommand("Company", "Leave a company: /company leave <company>", ChatAuthorizationLevel.User)]
        public static void Leave(User user, string company) { if (Blocked(user)) return; Say(user, Companies.Leave(user, company)); }

        // ---- admin ----
        [ChatCommand("Liberiania Companies admin", ChatAuthorizationLevel.Admin)]
        public static void CompanyAdmin(User user) { Say(user, "Companies " + CompaniesPlugin.Version + ": " + (CompaniesPlugin.Settings.Enabled ? "on" : "off") + (CompaniesPlugin.Settings.AdminsOnly ? ", admins only" : ", open to all") + ". Modules: wages " + (CompaniesPlugin.Settings.WagesEnabled ? "on" : "off") + ", payouts " + (CompaniesPlugin.Settings.PayoutsEnabled ? "on" : "off") + ", units " + (CompaniesPlugin.Settings.UnitsEnabled ? "on" : "off") + ", fees " + (CompaniesPlugin.Settings.FeesEnabled ? "on" : "off") + ". /companyadmin enable on|off, open on|off, module <wages|payouts|units|fees>, on|off, close <company>"); }

        [ChatSubCommand("CompanyAdmin", "Switch a module on or off: /companyadmin module <wages|payouts|units|fees>, on|off", ChatAuthorizationLevel.Admin)]
        public static void Module(User user, string module, string onOrOff = "on")
        {
            bool on = (onOrOff ?? "").Trim().ToLowerInvariant() == "on"; var m = (module ?? "").Trim().ToLowerInvariant();
            if (m.StartsWith("w")) CompaniesPlugin.Settings.WagesEnabled = on; else if (m.StartsWith("p")) CompaniesPlugin.Settings.PayoutsEnabled = on; else if (m.StartsWith("u")) CompaniesPlugin.Settings.UnitsEnabled = on; else if (m.StartsWith("f")) CompaniesPlugin.Settings.FeesEnabled = on; else { Say(user, "Choose wages, payouts, units or fees."); return; }
            CompaniesPlugin.SaveSettings(); CompaniesPlugin.Note("module " + m + " = " + on + " by " + user.Name);
            Say(user, "Module " + m + " is now " + (on ? "on" : "off") + ".");
        }

        [ChatSubCommand("CompanyAdmin", "Show the menus as one window with buttons, or as pop-ups: /companyadmin menu window|popup", ChatAuthorizationLevel.Admin)]
        public static void Menu(User user, string style)
        {
            bool window = !string.Equals((style ?? "").Trim(), "popup", StringComparison.OrdinalIgnoreCase);
            lock (CompaniesPlugin.Lock) { CompaniesPlugin.Settings.WindowMenu = window; CompaniesPlugin.SaveSettings(); }
            Say(user, "Company menus now open as " + (window ? "one window with buttons." : "pop-ups with a list."));
        }

        [ChatSubCommand("CompanyAdmin", "Switch companies on or off: /companyadmin enable on|off", ChatAuthorizationLevel.Admin)]
        public static void Enable(User user, string onOrOff = "on")
        {
            CompaniesPlugin.Settings.Enabled = (onOrOff ?? "").Trim().ToLowerInvariant() == "on";
            CompaniesPlugin.SaveSettings(); CompaniesPlugin.Note("enabled = " + CompaniesPlugin.Settings.Enabled + " by " + user.Name);
            Say(user, "Companies are now " + (CompaniesPlugin.Settings.Enabled ? "on" : "off") + ".");
        }

        [ChatSubCommand("CompanyAdmin", "Open companies to all players, or keep them to admins: /companyadmin open on|off", ChatAuthorizationLevel.Admin)]
        public static void Open(User user, string onOrOff = "on")
        {
            CompaniesPlugin.Settings.AdminsOnly = (onOrOff ?? "").Trim().ToLowerInvariant() != "on";
            CompaniesPlugin.SaveSettings(); CompaniesPlugin.Note("admins only = " + CompaniesPlugin.Settings.AdminsOnly + " by " + user.Name);
            Say(user, CompaniesPlugin.Settings.AdminsOnly ? "Only admins can use companies now." : "Companies are open to all players.");
        }

        [ChatSubCommand("CompanyAdmin", "Remove a company from the register (its bank account is left alone): /companyadmin close <company>", ChatAuthorizationLevel.Admin)]
        public static void Close(User user, string company)
        {
            lock (CompaniesPlugin.Lock)
            {
                var c = Companies.Find(company);
                if (c == null) { Say(user, "No company with that name."); return; }
                c.Closed = true; Companies.RefreshEmployeeNames(); CompaniesPlugin.SaveData(); CompaniesPlugin.Note(c.Name + " closed by admin " + user.Name);
                Say(user, c.Name + " is removed from the register. Its bank account still exists.");
            }
        }
    }
}
