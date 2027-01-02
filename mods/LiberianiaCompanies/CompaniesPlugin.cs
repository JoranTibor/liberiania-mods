// Liberiania Companies (light) 0.10.0 - test version. 0.10.0: units for sale (offer, accept, Eco transfer, units move; the legal form
// decides on a vote or the members' first refusal), leaving by selling to the members, EasyServer panel (optional), PayResult inside.
// 0.9.1: resident titles follow move-ins at once, "rent to company" also moves running rent. 0.9.0 (feedback 17-12, interface): the main menu and the company menu are one Eco
// window with a row and a button per part (ViewEditor + ButtonList), grouped, with live numbers; pop-ups stay as fallback (setting WindowMenu).
// 0.8.0 (feedback 17-12): partnership and private company take members
// (equal share), a board seat needs the player's own yes, long messages in a window, explanations in the menu, profit sharing.
// Liberiania Companies (light) 0.7.0 - test version. 0.6.0: every company is also a pair of Eco titles (Board, Staff).
// 0.7.0: activities (hotel, flats, shop, other; casinos from Liberiania Casino) next to the legal form, see Activities.cs.
// Companies as a choice: one register of units, legal forms as rule sets, decisions by vote, payouts by the form's rule.
// Uses ordinary Eco bank accounts and Eco transfers only; nothing custom in the world save.
// One light sampler (once a minute, only while companies have employees) counts online time, time on company deeds and actions for the wage rules.
// Removing the mod leaves normal bank accounts behind and nothing else.
// OFF by default: set "Enabled": true in Configs/LiberianiaCompanies.eco (or /companyadmin enable). While "AdminsOnly" is true only admins can use it.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Aliases;
    using Eco.Gameplay.Economy.Transfer;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Math;
    using Eco.Shared.Networking;
    using Eco.Simulation.Time;

    public class CompaniesSettings
    {
        public bool Enabled { get; set; } = false;
        public bool AdminsOnly { get; set; } = true;
        /// <summary>Companies can only be founded while one of these objects exists in the world (empty list = no requirement).</summary>
        public List<string> RegistrarObjectTypes { get; set; }   // filled by Fill(); no initialiser, so a saved list is never merged with the default
        /// <summary>Units the founder starts with in forms with free or restricted shares. Forms with a stake cap below 100 % give one unit per member.</summary>
        public long InitialUnits { get; set; } = 100;
        /// <summary>How many companies one player may found (0 = no limit).</summary>
        public int MaxCompaniesPerFounder { get; set; } = 0;
        // Modules: switch on one at a time. Wages first, then payouts, then units.
        /// <summary>0.9.0: show the main menu and the company menu as one Eco window with buttons (true) or as pop-ups with a drop-down list (false).</summary>
        public bool WindowMenu { get; set; } = true;
        public bool WagesEnabled { get; set; } = true;
        public bool PayoutsEnabled { get; set; } = false;
        public bool UnitsEnabled { get; set; } = false;
        /// <summary>0.10.0: an offer of units for sale closes by itself after this many hours (0 = never).</summary>
        public double OfferHours { get; set; } = 168;
        /// <summary>0.10.0: private limited company: when units are offered to an outsider, the members may take them at the same terms for this many hours first (0 = no waiting time).</summary>
        public double MembersFirstHours { get; set; } = 24;
        /// <summary>Membership fees: a fee the members voted for, once on joining or every period.</summary>
        public bool FeesEnabled { get; set; } = true;
        /// <summary>Periods that fall due after a member has been offline longer than this many days are not charged (0 = always charged).</summary>
        public int FeesPauseAfterAbsentDays { get; set; } = 14;
        /// <summary>Earned wages are paid at most once per this many hours: when the employee logs in, when someone uses a company command, or with /company payroll.</summary>
        public double PayrollHours { get; set; } = 1;
        /// <summary>Offline time stops counting for wages when an employee has been offline longer than this many days (0 = it always counts).</summary>
        public int WagePausesAfterAbsentDays { get; set; } = 14;
        /// <summary>How often online time, deed presence and actions are counted, in seconds.</summary>
        public int SampleSeconds { get; set; } = 60;
        /// <summary>A proposal is decided at once when the outcome can no longer change; otherwise after this many hours, by the votes cast (if the form's quorum is reached).</summary>
        public double VoteHours { get; set; } = 48;
        /// <summary>Shown in the menu and in /company help: where players leave feedback. Empty = not shown.</summary>
        public string FeedbackText { get; set; } = "";
        /// <summary>Every company gets the Eco titles "&lt;name&gt; Board" and "&lt;name&gt; Staff", kept in step with the company (access to deeds and stores, laws, account permissions).</summary>
        public bool UseEcoTitles { get; set; } = true;
        /// <summary>Activities (0.7.0): what a company does, such as a hotel, rented flats or a shop, with its deeds, residents and rent.</summary>
        public bool ActivitiesEnabled { get; set; } = true;
        public List<LegalForm> Forms { get; set; }                // filled by Fill()

        /// <summary>Lists start empty and get their defaults here, after loading: a config that only sets a few values works, and saved lists are never doubled.</summary>
        public CompaniesSettings Fill()
        {
            if (this.Forms == null || this.Forms.Count == 0) this.Forms = DefaultForms();
            else this.Forms = this.Forms.Where(f => f != null && !string.IsNullOrWhiteSpace(f.Key)).GroupBy(f => f.Key, StringComparer.OrdinalIgnoreCase).Select(g => g.Last()).ToList();
            if (this.RegistrarObjectTypes == null) this.RegistrarObjectTypes = new List<string> { "RegistrarObject" };
            return this;
        }

        public static List<LegalForm> DefaultForms()
        {
            var forms = LegalForm.Presets().Where(f => f.Key != "public").ToList();   // no exchange in the light version, so no public company yet
            foreach (var f in forms)
            {
                f.MayConvertTo.Remove("public");
                if (f.Profit == ProfitRule.ByWagesPaid) f.Profit = ProfitRule.EqualPerMember;        // wages are not tracked in the light version
                if (f.Admission == Admission.EmploymentContract) f.Admission = Admission.MemberVote; // no work contracts in the light version
            }
            return forms;
        }
    }

    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Form { get; set; } = "";
        public int AccountId { get; set; }
        public string Currency { get; set; } = "";
        public string Founder { get; set; } = "";
        public List<string> Board { get; set; } = new List<string>();
        public Dictionary<string, long> Units { get; set; } = new Dictionary<string, long>();
        /// <summary>What a new member pays in per unit, and gets back on leaving when the form says so.</summary>
        public double BuyIn { get; set; }
        public string Created { get; set; } = "";
        public bool Closed { get; set; }
        public List<string> Log { get; set; } = new List<string>();
        /// <summary>Decided by the members: how profit is shared ("" = the rule of the legal form). PerShare, EqualPerMember or ByWagesPaid.</summary>
        public string ProfitRule { get; set; } = "";
        /// <summary>Decided by the members: share of every payout that stays in the company (-1 = the reserve of the legal form).</summary>
        public double RetainShare { get; set; } = -1;
        public List<Employee> Employees { get; set; } = new List<Employee>();
        /// <summary>Deeds that count as company property for the wage rules (ids of Eco deeds).</summary>
        public List<int> Deeds { get; set; } = new List<int>();
        /// <summary>Decided by the members: what membership costs.</summary>
        public FeeRule Fee { get; set; } = new FeeRule();
        /// <summary>Per member: what was paid and what is owed.</summary>
        public Dictionary<string, MemberDues> Dues { get; set; } = new Dictionary<string, MemberDues>();
        /// <summary>Players the members voted to admit; they become a member when they accept themselves.</summary>
        public List<string> Invites { get; set; } = new List<string>();
        /// <summary>0.8.0: players the company voted onto the board; they join the board only after accepting in /companies.</summary>
        public List<string> BoardInvites { get; set; } = new List<string>();
        /// <summary>0.8.0: units the company agreed to issue to an invited member (name -> units).</summary>
        public Dictionary<string, long> InviteUnits { get; set; } = new Dictionary<string, long>();
        /// <summary>Ids of the company's Eco titles ("Board" and "Staff"), 0 = not made yet.</summary>
        public int BoardTitleId { get; set; }
        public int StaffTitleId { get; set; }
        /// <summary>What the company does (0.7.0): hotel, flats, shop, other. Casinos are shown from Liberiania Casino.</summary>
        public List<Activity> Activities { get; set; } = new List<Activity>();
    }

    public class Employee
    {
        public string Name { get; set; } = "";
        public string Since { get; set; } = "";
        /// <summary>The wage: every rule pays on its own.</summary>
        public List<WageRule> Rules { get; set; } = new List<WageRule>();
        /// <summary>Progress per rule, same order as Rules.</summary>
        public List<WageProgress> Progress { get; set; } = new List<WageProgress>();
        public DateTime LastPaid { get; set; } = DateTime.MinValue;
        /// <summary>Earned but not yet paid.</summary>
        public double Owed { get; set; }
        /// <summary>Wages received since the last profit payout; used when profit is shared by wages.</summary>
        public double PaidSincePayout { get; set; }
        public double PaidTotal { get; set; }
    }

    public class Proposal
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public Decision Kind { get; set; }
        /// <summary>payout, admit, transfer, form, dissolve, board-add, board-remove, buyin, profitrule, reserve, hire, fire</summary>
        public string What { get; set; } = "";
        public string A { get; set; } = "";
        public string B { get; set; } = "";
        public double Amount { get; set; }
        public long Units { get; set; }
        public string By { get; set; } = "";
        public string Created { get; set; } = "";
        public Dictionary<string, bool> Ballots { get; set; } = new Dictionary<string, bool>();
        public bool Done { get; set; }
        public string Outcome { get; set; } = "";
    }

    public class CompaniesData
    {
        public int NextId { get; set; } = 1;
        public List<Company> Companies { get; set; } = new List<Company>();
        public List<Proposal> Proposals { get; set; } = new List<Proposal>();
        /// <summary>0.10.0: units on offer.</summary>
        public List<UnitOffer> Offers { get; set; } = new List<UnitOffer>();
    }

    public class CompaniesPlugin : IModKitPlugin, IInitializablePlugin, IGameActionAware
    {
        System.Threading.Timer sampler;
        DateTime lastSample = DateTime.UtcNow;
        int samplesSinceSave;
        /// <summary>Actions on company property since the last sample, per "companyId|employee".</summary>
        public static readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> PendingActions = new System.Collections.Concurrent.ConcurrentDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Names of everyone employed somewhere; lets the action listener skip everyone else at once.</summary>
        public static volatile HashSet<string> EmployeeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Deed id -> the companies that registered it, each with its employees. A fresh copy is swapped in whenever employees or deeds change, so the listener never reads a list that is being edited.</summary>
        public static volatile Dictionary<int, List<KeyValuePair<int, HashSet<string>>>> DeedWorkers = new Dictionary<int, List<KeyValuePair<int, HashSet<string>>>>();

        public LazyResult ShouldOverrideAuth(IAlias alias, IOwned property, GameAction action) => LazyResult.FailedNoMessage;

        /// <summary>Counts what employees do on company deeds. Must stay cheap: it sees every game action on the server.</summary>
        public void ActionPerformed(GameAction action)
        {
            try
            {
                if (!Settings.Enabled || !Settings.WagesEnabled) return;
                var names = EmployeeNames;
                if (names.Count == 0 || !(action is IUserGameAction ua) || ua.Citizen == null || !names.Contains(ua.Citizen.Name)) return;
                Deed deed = null;
                if (action is IPositionGameAction pa) deed = PropertyManager.GetDeedWorldPos(new Vector2i(pa.ActionLocation.X, pa.ActionLocation.Z));
                else if (action is IWorldObjectGameAction wa && wa.WorldObject != null) deed = wa.WorldObject.GetDeed();
                if (deed == null) return;
                if (!DeedWorkers.TryGetValue(deed.Id, out var companies)) return;
                foreach (var c in companies)
                    if (c.Value.Contains(ua.Citizen.Name))
                        PendingActions.AddOrUpdate(c.Key + "|" + ua.Citizen.Name, 1, (k, v) => v + 1);
            }
            catch { }
        }

        void Sample()
        {
            try
            {
                var now = DateTime.UtcNow;
                double seconds = Math.Min((now - this.lastSample).TotalSeconds, Math.Max(10, Settings.SampleSeconds) * 2.0);
                this.lastSample = now;
                if (!Settings.Enabled || seconds <= 0) return;
                CompanyTitles.SyncSometimes();
                if (Settings.FeesEnabled) lock (Lock) Companies.TouchMembers();
                if (!Settings.WagesEnabled) return;
                bool changed;
                lock (Lock) changed = Companies.CountWages(seconds);
                if (changed && ++this.samplesSinceSave >= 10) { this.samplesSinceSave = 0; SaveData(); }
            }
            catch (Exception e) { Note("wage sample failed: " + e.Message); }
        }

        public const string Version = "0.10.0";
        public static CompaniesPlugin Obj;
        public static CompaniesSettings Settings = new CompaniesSettings().Fill();
        public static CompaniesData Data = new CompaniesData();
        public static readonly object Lock = new object();
        PluginConfig<CompaniesSettings> settingsConfig;
        PluginConfig<CompaniesData> dataConfig;
        string status = "not started";

        public string GetStatus() => this.status;
        public string GetCategory() => "Mods";
        public override string ToString() => "Liberiania Companies";

        public void Initialize(TimedTask timer)
        {
            Obj = this;
            try
            {
                this.settingsConfig = new PluginConfig<CompaniesSettings>("LiberianiaCompanies");
                if (this.settingsConfig.Config != null) Settings = this.settingsConfig.Config;
                Settings.Fill();
                this.settingsConfig.SaveAsync();
                this.dataConfig = new PluginConfig<CompaniesData>("LiberianiaCompaniesData");
                if (this.dataConfig.Config != null) Data = this.dataConfig.Config;
                if (Data.Companies == null) Data.Companies = new List<Company>();
                if (Data.Proposals == null) Data.Proposals = new List<Proposal>();
                if (Data.Offers == null) Data.Offers = new List<UnitOffer>();
                foreach (var c in Data.Companies) { if (c.Employees == null) c.Employees = new List<Employee>(); if (c.Deeds == null) c.Deeds = new List<int>(); if (c.Fee == null) c.Fee = new FeeRule(); if (c.Dues == null) c.Dues = new Dictionary<string, MemberDues>(); if (c.Invites == null) c.Invites = new List<string>(); if (c.Activities == null) c.Activities = new List<Activity>(); foreach (var a in c.Activities) if (a.Deeds == null) a.Deeds = new List<int>(); }
                Companies.RefreshEmployeeNames();
                ActionUtil.AddListener(this);
                UserManager.OnUserLoggedIn.Add(u => { try { Companies.PayOnLogin(u); } catch { } });
                Companies.HookResidencyEvents();   // 0.9.1: resident titles follow move-ins and move-outs at once
                var every = TimeSpan.FromSeconds(Math.Max(10, Settings.SampleSeconds));
                this.sampler = new System.Threading.Timer(_ => this.Sample(), null, every, every);
                this.status = (Settings.Enabled ? "on" : "off") + (Settings.AdminsOnly ? ", admins only" : "") + ", " + Data.Companies.Count + " companies";
                Log.WriteLine(Localizer.DoStr("[LiberianiaCompanies] " + Version + " loaded: " + this.status + ", " + Settings.Forms.Count + " legal forms."));
            }
            catch (Exception e)
            {
                this.status = "config error: " + e.Message;
                Log.WriteLine(Localizer.DoStr("[LiberianiaCompanies] config error: " + e.Message));
            }
        }

        public static void SaveData() { try { Obj?.dataConfig?.SaveAsync(); } catch (Exception e) { Note("save failed: " + e.Message); } }
        public static void SaveSettings() { try { Obj?.settingsConfig?.SaveAsync(); } catch (Exception e) { Note("save failed: " + e.Message); } }
        public static void Note(string text) { try { Log.WriteLine(Localizer.DoStr("[LiberianiaCompanies] " + text)); } catch { } }
    }

    /// <summary>Everything the commands do. Methods return the text to show; all Eco calls are guarded so a failure is reported, never thrown.</summary>
    public static partial class Companies
    {
        static CompaniesSettings S => CompaniesPlugin.Settings;
        static CompaniesData D => CompaniesPlugin.Data;

        // ---------- lookups ----------
        public static string AccessBlocked(User user)
        {
            if (user == null) return "No user.";
            if (!S.Enabled && !user.IsAdmin) return "Companies are switched off on this server for now.";
            if (S.AdminsOnly && !user.IsAdmin) return "Companies are being tested by the admins; not open yet.";
            return null;
        }

        public static LegalForm Form(string key) => S.Forms.FirstOrDefault(f => string.Equals(f.Key, (key ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        public static Company Find(string name) => D.Companies.FirstOrDefault(c => !c.Closed && string.Equals(c.Name, (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        public static BankAccount Account(Company c) { try { return BankAccountManager.Obj.GetBankAccount(c.AccountId); } catch { return null; } }
        public static Currency Cur(string name) => CurrencyManager.Currencies.FirstOrDefault(x => string.Equals(x.Name, (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        public static User UserByName(string name) { try { return UserManager.FindUserByName((name ?? "").Trim()); } catch { return null; } }
        public static double Balance(Company c) { var a = Account(c); var cur = Cur(c.Currency); try { return a == null || cur == null ? 0 : a.GetCurrencyHoldingVal(cur); } catch { return 0; } }
        public static string Money(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        static string Now => DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        /// <summary>Members: unit holders for forms with shares, the board for forms without.</summary>
        public static Dictionary<string, long> Holdings(Company c, LegalForm f) =>
            f != null && f.HasShares ? c.Units.Where(u => u.Value > 0).ToDictionary(u => u.Key, u => u.Value, StringComparer.OrdinalIgnoreCase)
                                     : c.Board.Distinct(StringComparer.OrdinalIgnoreCase).ToDictionary(b => b, b => 1L, StringComparer.OrdinalIgnoreCase);

        public static bool IsEmployee(Company c, User u) => c.Employees.Any(e => string.Equals(e.Name, u.Name, StringComparison.OrdinalIgnoreCase));
        public static bool IsBoard(Company c, User u) => c.Board.Any(b => string.Equals(b, u.Name, StringComparison.OrdinalIgnoreCase));
        public static bool IsMember(Company c, LegalForm f, User u) => Holdings(c, f).ContainsKey(u.Name);

        static void LogLine(Company c, string text) { c.Log.Add(Now + " " + text); if (c.Log.Count > 60) c.Log.RemoveRange(0, c.Log.Count - 60); CompaniesPlugin.Note(c.Name + ": " + text); }

        public static bool RegistrarPresent()
        {
            if (S.RegistrarObjectTypes == null || S.RegistrarObjectTypes.Count == 0) return true;
            try
            {
                var types = new HashSet<string>(S.RegistrarObjectTypes, StringComparer.OrdinalIgnoreCase);
                return ServiceHolder<IWorldObjectManager>.Obj.All.Any(o => o != null && !o.IsDestroyed && types.Contains(o.GetType().Name));
            }
            catch { return true; }   // never block on a lookup error
        }

        /// <summary>Members who have been offline longer than the form allows do not count for the quorum.</summary>
        static HashSet<string> Absent(LegalForm f, IEnumerable<string> members)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (f.AbsentAfterDays <= 0) return result;
            foreach (var m in members)
            {
                var u = UserByName(m);
                try { if (u != null && !u.IsOnline && WorldTime.Seconds - u.LogoutTime > f.AbsentAfterDays * 86400.0) result.Add(m); } catch { }
            }
            return result;
        }

        /// <summary>Old form of TryPay for the existing callers: null when the money moved (or there was nothing to pay), otherwise the reason.</summary>
        static string Pay(BankAccount from, BankAccount to, Currency cur, double amount, string why, User notify)
        {
            var r = TryPay(from, to, cur, amount, why, notify);
            return r.Ok ? null : r.Message;
        }

        /// <summary>0.10.0: one payment as an ordinary Eco transfer. Paid: the money moved. Skipped: nothing to pay (0 or less). Refused: Eco or a law said no
        /// (no second try). Error: an exception; if the money had moved before it, that still counts as Paid, so nothing is ever paid twice.</summary>
        static PayResult TryPay(BankAccount from, BankAccount to, Currency cur, double amount, string why, User notify)
        {
            if (cur == null) return PayResult.Refused("the currency of this company no longer exists; set a new one before paying");   // like Eco's own laws: no transfer without a currency
            if (from == null || to == null) return PayResult.Refused("account not found");
            if (amount <= 0 || double.IsNaN(amount)) return PayResult.Skipped("nothing to pay");
            double before; try { before = from.GetCurrencyHoldingVal(cur); } catch { before = double.NaN; }
            string error = null;
            // First as a transfer without a sender; if Eco insists on a sender, once more in the name of the account's own manager.
            foreach (var sender in new[] { notify, notify ?? Manager(from) })
            {
                try
                {
                    TransferData data = default;
                    data.Currency = cur; data.Amount = (float)amount; data.SourceAccount = from; data.TargetAccount = to;
                    data.Sender = sender; data.SuperAccess = true; data.TransferDescription = Localizer.NotLocalizedStr(why);
                    var r = Transfers.TransferNow(sender, data);     // an ordinary Eco transfer: taxes and laws apply
                    if (r.Success) return PayResult.Paid();
                    return PayResult.Refused(r.Message.ToString() ?? "transfer refused");  // refused by Eco or by a law: no second try
                }
                catch (Exception e)
                {
                    error = e.Message;
                    // Did the money move before the error? Then it counts as paid; never pay twice.
                    try { if (!double.IsNaN(before) && before - from.GetCurrencyHoldingVal(cur) >= amount * 0.5) { CompaniesPlugin.Note("transfer reported an error after paying (" + e.Message + ")"); return PayResult.Paid(); } } catch { }
                    if (sender != null || notify != null) break;
                }
            }
            return PayResult.Failed(error ?? "transfer failed");
        }

        static User Manager(BankAccount account)
        {
            try { return UserManager.Users.FirstOrDefault(u => account.DualPermissions.ManagerSet.HasUser(u)); } catch { return null; }
        }

        // ---------- rules a company set for itself ----------
        public static ProfitRule ProfitOf(Company c, LegalForm f) =>
            f.Profit != ProfitRule.None && Enum.TryParse<ProfitRule>(c.ProfitRule ?? "", true, out var own) && own != ProfitRule.None ? own : f.Profit;
        public static double RetainOf(Company c, LegalForm f) => c.RetainShare >= 0 ? Math.Min(1, c.RetainShare) : f.RetainShare;
        /// <summary>The legal form with the company's own profit rule and reserve filled in, for the payout calculation.</summary>
        static LegalForm ForPayout(Company c, LegalForm f) => new LegalForm { Key = f.Key, HasShares = f.HasShares, Profit = ProfitOf(c, f), RetainShare = RetainOf(c, f) };

        // ---------- wages ----------
        /// <summary>Rebuild the lookups the action listener uses. Call after every change of employees or company deeds.</summary>
        public static void RefreshEmployeeNames()
        {
            var open = D.Companies.Where(c => !c.Closed).ToList();
            CompaniesPlugin.EmployeeNames = new HashSet<string>(open.SelectMany(c => c.Employees.Select(e => e.Name)), StringComparer.OrdinalIgnoreCase);
            var index = new Dictionary<int, List<KeyValuePair<int, HashSet<string>>>>();
            foreach (var c in open.Where(c => c.Employees.Count > 0))
                foreach (var deedId in c.Deeds)
                {
                    if (!index.TryGetValue(deedId, out var list)) index[deedId] = list = new List<KeyValuePair<int, HashSet<string>>>();
                    list.Add(new KeyValuePair<int, HashSet<string>>(c.Id, new HashSet<string>(c.Employees.Select(e => e.Name), StringComparer.OrdinalIgnoreCase)));
                }
            CompaniesPlugin.DeedWorkers = index;
        }

        static bool OnCompanyDeed(Company c, User u)
        {
            if (c.Deeds.Count == 0 || u == null) return false;
            try { var pos = u.Position; var d = PropertyManager.GetDeedWorldPos(new Vector2i((int)Math.Floor(pos.X), (int)Math.Floor(pos.Z))); return d != null && c.Deeds.Contains(d.Id); }
            catch { return false; }
        }

        /// <summary>Called by the sampler: count this slice of time for every wage rule. Only counts; money moves in RunPayroll.</summary>
        public static bool CountWages(double seconds)
        {
            bool changed = false;
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            foreach (var c in D.Companies.Where(x => !x.Closed && x.Employees.Count > 0))
            {
                var f = Form(c.Form);
                var vars = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
                    { { "balance", Balance(c) }, { "employees", c.Employees.Count }, { "members", f == null ? 0 : Holdings(c, f).Count } };
                foreach (var e in c.Employees)
                {
                    if (e.Rules.Count == 0) continue;
                    while (e.Progress.Count < e.Rules.Count) e.Progress.Add(new WageProgress());
                    var u = UserByName(e.Name);
                    bool online = false, longAway = false;
                    try { online = u != null && u.IsOnline; longAway = !online && S.WagePausesAfterAbsentDays > 0 && u != null && WorldTime.Seconds - u.LogoutTime > S.WagePausesAfterAbsentDays * 86400.0; } catch { }
                    bool onDeed = online && OnCompanyDeed(c, u);
                    CompaniesPlugin.PendingActions.TryRemove(c.Id + "|" + e.Name, out var actions);
                    for (int i = 0; i < e.Rules.Count; i++)
                    {
                        double earned = WageRules.Advance(e.Rules[i], e.Progress[i], longAway ? 0 : seconds, online, onDeed, actions, vars, today);
                        if (earned > 0) { e.Owed += earned; changed = true; }
                    }
                    changed = true;
                }
            }
            return changed;
        }

        /// <summary>Pay the wages that were earned. Returns a line per payment. Runs on commands and logins, never from the sampler.</summary>
        public static List<string> RunPayroll(Company c, bool force, string onlyFor = null)
        {
            var lines = new List<string>();
            if (c.Closed || c.Employees == null || c.Employees.Count == 0) return lines;
            var now = DateTime.UtcNow;
            var account = Account(c); var cur = Cur(c.Currency);
            foreach (var e in c.Employees)
            {
                if (onlyFor != null && !string.Equals(e.Name, onlyFor, StringComparison.OrdinalIgnoreCase)) continue;
                var u = UserByName(e.Name);
                if (e.Owed < 0.01 || account == null || cur == null || u == null) continue;
                if (!force && (now - e.LastPaid).TotalHours < Math.Max(0, S.PayrollHours)) continue;
                double have; try { have = account.GetCurrencyHoldingVal(cur); } catch { have = 0; }
                double pay = Math.Floor(Math.Min(e.Owed, have) * 100.0) / 100.0;
                if (pay < 0.01) { lines.Add(e.Name + ": " + Money(e.Owed) + " owed, the company has no money"); continue; }
                var err = Pay(account, u.BankAccount, cur, pay, "Wages " + c.Name, null);
                if (err != null) { lines.Add(e.Name + ": not paid (" + err + ")"); continue; }
                e.Owed -= pay; e.PaidSincePayout += pay; e.PaidTotal += pay; e.LastPaid = now;
                lines.Add(e.Name + " " + Money(pay) + (e.Owed >= 0.01 ? " (still owed " + Money(e.Owed) + ")" : ""));
            }
            if (lines.Count > 0) LogLine(c, "wages: " + string.Join(", ", lines));
            return lines;
        }

        public static void PayOnLogin(User u)
        {
            if (u == null || !S.Enabled) return;
            lock (CompaniesPlugin.Lock)
            {
                bool changed = false; var invited = new List<string>();
                foreach (var c in D.Companies.Where(x => !x.Closed))
                {
                    if (S.WagesEnabled && IsEmployee(c, u) && RunPayroll(c, false, u.Name).Count > 0) changed = true;
                    var f = Form(c.Form);
                    if (f != null && c.Fee != null && c.Fee.Active && IsMember(c, f, u) && CollectDues(c, f, u.Name)) changed = true;
                    if (c.Invites.Contains(u.Name, StringComparer.OrdinalIgnoreCase)) invited.Add(c.Name);
                    if (c.BoardInvites != null && c.BoardInvites.Contains(u.Name, StringComparer.OrdinalIgnoreCase)) invited.Add(c.Name + " (board seat)");
                }
                if (S.UnitsEnabled) { int offers = OffersFor(u).Count; if (offers > 0) invited.Add(offers + " offer" + (offers == 1 ? "" : "s") + " of units for sale"); }
                if (changed) CompaniesPlugin.SaveData();
                if (invited.Count > 0) try { u.Player?.InfoBoxLocStr("You are invited to join " + string.Join(", ", invited) + ". Type /companies to accept or decline."); } catch { }
            }
        }

        // ---------- membership: joining, fees ----------
        static MemberDues DuesOf(Company c, string name)
        {
            if (!c.Dues.TryGetValue(name, out var d)) { d = new MemberDues { Since = Now, LastSeen = DateTime.UtcNow }; c.Dues[name] = d; }
            return d;
        }

        /// <summary>Called by the sampler: note which members are online, so a long absence can pause their fee.</summary>
        public static void TouchMembers()
        {
            var now = DateTime.UtcNow;
            foreach (var c in D.Companies.Where(x => !x.Closed && x.Fee != null && x.Fee.Active && x.Fee.Periodic))
            {
                var f = Form(c.Form); if (f == null) continue;
                foreach (var m in Holdings(c, f).Keys)
                {
                    var u = UserByName(m);
                    try { if (u != null && u.IsOnline) DuesOf(c, m).LastSeen = now; } catch { }
                }
            }
        }

        /// <summary>Add the periods that became due and collect what members owe. Money is only taken while the member is online, so they see it happen.
        /// Returns true when something changed.</summary>
        public static bool CollectDues(Company c, LegalForm f, string onlyFor = null)
        {
            if (!S.FeesEnabled || c.Closed || f == null || c.Fee == null || !c.Fee.Active) return false;
            bool changed = false; var paid = new List<string>();
            var account = Account(c); var cur = Cur(c.Currency); var now = DateTime.UtcNow;
            foreach (var m in Holdings(c, f).Keys.ToList())
            {
                if (onlyFor != null && !string.Equals(m, onlyFor, StringComparison.OrdinalIgnoreCase)) continue;
                var d = DuesOf(c, m); var u = UserByName(m);
                bool online = false; try { online = u != null && u.IsOnline; } catch { }
                if (c.Fee.Periodic && MembershipFees.Accrue(c.Fee, d, now, S.FeesPauseAfterAbsentDays) > 0) changed = true;
                if (online) d.LastSeen = now;
                if (d.Owed < 0.01 || !online || account == null || cur == null) continue;
                double have; try { have = u.BankAccount.GetCurrencyHoldingVal(cur); } catch { have = 0; }
                double pay = Math.Floor(Math.Min(d.Owed, have) * 100.0) / 100.0;
                if (pay < 0.01) continue;
                var err = Pay(u.BankAccount, account, cur, pay, "Membership fee " + c.Name, u);
                if (err != null) { CompaniesPlugin.Note(c.Name + ": membership fee of " + m + " not paid (" + err + ")"); continue; }
                d.Owed = Math.Max(0, d.Owed - pay); d.PaidTotal += pay; changed = true;
                paid.Add(m + " " + Money(pay));
                try { u.Player?.InfoBoxLocStr("Membership fee of " + c.Name + ": you paid " + Money(pay) + " " + c.Currency + "." + (d.Owed >= 0.01 ? " Still owed: " + Money(d.Owed) + "." : "")); } catch { }
            }
            if (paid.Count > 0) LogLine(c, "membership fees: " + string.Join(", ", paid));
            return changed;
        }

        public static string CurrencyOf(string company) { lock (CompaniesPlugin.Lock) return Find(company)?.Currency ?? ""; }

        public static string JoinCostText(Company c, LegalForm f)
        {
            var parts = new List<string>();
            if (f.HasShares && c.BuyIn > 0) parts.Add("buy-in " + Money(c.BuyIn) + " " + c.Currency + " (one payment)");
            if (S.FeesEnabled && c.Fee != null && c.Fee.Active) parts.Add("membership fee " + c.Fee.Describe(c.Currency) + (c.Fee.Periodic ? " (the first period is due on joining)" : ""));
            return (parts.Count == 0 ? "Joining is free." : "Joining costs: " + string.Join("; ", parts) + ".");
        }

        public static string JoinCostText(Company c, LegalForm f, long give) => JoinCostText(c, f) + (IssuesUnits(f) ? " " + ShareText(c, f, give) : "");

        /// <summary>0.8.0: in a partnership or private company a new member gets newly issued units; the vote decides how many.</summary>
        public static bool IssuesUnits(LegalForm f) => f != null && f.HasShares && f.MaxStakePerMember >= 1.0;

        public static string ShareText(Company c, LegalForm f, long give)
        {
            long now = Holdings(c, f).Values.Sum(), all = now + give;
            return "The new member gets " + give + " new units: " + Math.Round(100.0 * give / Math.Max(1, all), 1) + " % of the company. The members' units stay the same but are then " + now + " of " + all + " units, so every current share shrinks by the same factor.";
        }

        public static long InvitedUnits(Company c, LegalForm f, string name) => IssuesUnits(f) ? AgreedUnits(c, f, name) : 0;

        static long AgreedUnits(Company c, LegalForm f, string name)
        {
            if (c.InviteUnits != null) foreach (var kv in c.InviteUnits) if (string.Equals(kv.Key, name, StringComparison.OrdinalIgnoreCase) && kv.Value > 0) return kv.Value;
            return NewMemberUnits(c, f);
        }

        static void ForgetInviteUnits(Company c, string name) { if (c.InviteUnits == null) return; foreach (var k in c.InviteUnits.Keys.Where(k => string.Equals(k, name, StringComparison.OrdinalIgnoreCase)).ToList()) c.InviteUnits.Remove(k); }

        /// <summary>0.8.0: units for a new member. Forms with one unit per member: 1. Partnership and private company: the average
        /// holding of the current members, so a new partner gets an equal share (decided by the vote that admitted them).</summary>
        public static long NewMemberUnits(Company c, LegalForm f)
        {
            if (!f.HasShares || f.MaxStakePerMember < 1.0) return 1;
            var h = Holdings(c, f);
            return h.Count == 0 ? Math.Max(1, S.InitialUnits) : Math.Max(1, (long)Math.Round(h.Values.Average()));
        }

        /// <summary>Make a player a member. Only called with the player's own yes: they applied themselves, or they accepted an invitation.</summary>
        static string JoinNow(Company c, LegalForm f, User u, long give = 0)
        {
            if (IsMember(c, f, u)) return u.Name + " is already a member.";
            if (f.MaxMembers > 0 && Holdings(c, f).Count >= f.MaxMembers) return "Not joined: this legal form allows no more members.";
            double cost = MembershipFees.JoinCost(S.FeesEnabled ? c.Fee : null, c.BuyIn, f.HasShares);
            if (cost >= 0.01)
            {
                var err = Pay(u.BankAccount, Account(c), Cur(c.Currency), cost, "Joining " + c.Name, u);
                if (err != null) return "Not joined: the " + Money(cost) + " " + c.Currency + " to join could not be paid (" + err + ").";
            }
            long units = !f.HasShares ? 0 : !IssuesUnits(f) ? 1 : give > 0 ? give : AgreedUnits(c, f, u.Name);
            if (f.HasShares) c.Units[u.Name] = (c.Units.TryGetValue(u.Name, out var has) ? has : 0) + units;
            else if (!c.Board.Contains(u.Name, StringComparer.OrdinalIgnoreCase)) c.Board.Add(u.Name);
            ForgetInviteUnits(c, u.Name);
            c.Invites.RemoveAll(n => string.Equals(n, u.Name, StringComparison.OrdinalIgnoreCase));
            var d = DuesOf(c, u.Name); d.Since = Now; d.NextDue = DateTime.UtcNow; d.LastSeen = DateTime.UtcNow;
            if (S.FeesEnabled && c.Fee != null && c.Fee.Active && !c.Fee.Periodic) d.PaidTotal += c.Fee.Amount;
            LogLine(c, u.Name + " joined" + (cost >= 0.01 ? " and paid " + Money(cost) : ""));
            CollectDues(c, f, u.Name);
            return u.Name + " is now a member of " + c.Name + (cost >= 0.01 ? " and paid " + Money(cost) + " " + c.Currency : "") + (IssuesUnits(f) ? " and got " + units + " units" : "") + ".";
        }

        /// <summary>Answer an invitation.</summary>
        public static string AnswerInvite(User user, string company, bool accept)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!c.Invites.Contains(user.Name, StringComparer.OrdinalIgnoreCase)) return "You have no invitation from " + c.Name + ".";
                string result;
                if (accept) result = JoinNow(c, f, user);
                else { c.Invites.RemoveAll(n => string.Equals(n, user.Name, StringComparison.OrdinalIgnoreCase)); ForgetInviteUnits(c, user.Name); LogLine(c, user.Name + " declined the invitation"); result = "You declined the invitation of " + c.Name + "."; }
                CompaniesPlugin.SaveData();
                return result;
            }
        }

        /// <summary>0.8.0: put a player on the board and make them manager of the company account.</summary>
        static string SeatOnBoard(Company c, User u)
        {
            if (!c.Board.Contains(u.Name, StringComparer.OrdinalIgnoreCase)) c.Board.Add(u.Name);
            c.BoardInvites?.RemoveAll(n => string.Equals(n, u.Name, StringComparison.OrdinalIgnoreCase));
            var account = Account(c);
            try { if (account != null && !account.DualPermissions.ManagerSet.HasUser(u)) account.DualPermissions.ManagerSet.Add(u); } catch (Exception e) { return u.Name + " is on the board, but could not be made manager of the account: " + e.Message; }
            LogLine(c, u.Name + " joined the board");
            return u.Name + " is now on the board of " + c.Name + " and manages its account.";
        }

        /// <summary>0.8.0: answer an invitation onto the board.</summary>
        public static string AnswerBoardInvite(User user, string company, bool accept)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (c.BoardInvites == null || !c.BoardInvites.Contains(user.Name, StringComparer.OrdinalIgnoreCase)) return "You have no board invitation from " + c.Name + ".";
                string result;
                if (accept) result = SeatOnBoard(c, user);
                else { c.BoardInvites.RemoveAll(n => string.Equals(n, user.Name, StringComparison.OrdinalIgnoreCase)); LogLine(c, user.Name + " declined the board seat"); result = "You declined the board seat at " + c.Name + "."; }
                CompaniesPlugin.SaveData();
                return result;
            }
        }

        public static List<string> BoardInvitesFor(User user) => D.Companies.Where(c => !c.Closed && c.BoardInvites != null && c.BoardInvites.Contains(user.Name, StringComparer.OrdinalIgnoreCase)).Select(c => c.Name).ToList();

        public static List<string> InvitesFor(User user) => D.Companies.Where(c => !c.Closed && c.Invites.Contains(user.Name, StringComparer.OrdinalIgnoreCase)).Select(c => c.Name).ToList();

        /// <summary>Propose what membership costs. Every change, also an increase, is a vote of the members.</summary>
        public static string Fee(User user, string company, double amount, bool periodic, double hours)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!S.FeesEnabled) return "Membership fees are not switched on yet on this server.";
                if (!IsMember(c, f, user) && !IsBoard(c, user)) return "Only members of " + c.Name + " can propose its membership fee.";
                var bad = MembershipFees.Check(amount, periodic, hours); if (bad != null) return bad;
                if (amount > 0 && (string.IsNullOrEmpty(c.Currency) || Cur(c.Currency) == null)) return c.Name + " has no currency, so it cannot ask a fee.";
                var rule = new FeeRule { Amount = Math.Round(amount, 2), Periodic = periodic, PeriodHours = periodic ? Math.Round(hours, 2) : 168 };
                string was = c.Fee != null && c.Fee.Active ? " (now: " + c.Fee.Describe(c.Currency) + ")" : "";
                return Propose(user, c, f, Decision.Ordinary, "fee", periodic ? "periodic" : "once", rule.PeriodHours.ToString(System.Globalization.CultureInfo.InvariantCulture), rule.Amount, 0, "membership fee: " + rule.Describe(c.Currency) + was);
            }
        }

        public static string FeesText(Company c, LegalForm f)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Membership fee of " + c.Name + "</b>: " + (c.Fee != null && c.Fee.Active ? c.Fee.Describe(c.Currency) : "none"));
            sb.AppendLine(JoinCostText(c, f));
            sb.AppendLine("The members decide the fee by vote; every change, also an increase, is a new vote.");
            sb.AppendLine();
            foreach (var m in Holdings(c, f).Keys.OrderBy(x => x))
            {
                c.Dues.TryGetValue(m, out var d);
                sb.AppendLine(m + ": paid " + Money(d?.PaidTotal ?? 0) + " " + c.Currency + (d != null && d.Owed >= 0.01 ? ", owes " + Money(d.Owed) : "") +
                              (c.Fee != null && c.Fee.Active && c.Fee.Periodic && d != null && d.NextDue > DateTime.MinValue ? ", next period " + d.NextDue.ToLocalTime().ToString("yyyy-MM-dd HH:mm") : ""));
            }
            if (c.Invites.Count > 0) { sb.AppendLine(); sb.AppendLine("Invited, not yet accepted: " + string.Join(", ", c.Invites)); }
            sb.AppendLine();
            sb.AppendLine("A fee is collected while the member is online: at login and when someone uses the company menu. Not enough money? The rest stays owed.");
            if (S.FeesPauseAfterAbsentDays > 0) sb.AppendLine("Periods that fall due after a member has been away for more than " + S.FeesPauseAfterAbsentDays + " days are not charged.");
            return sb.ToString();
        }

        /// <summary>Register or remove the deed the user stands on as company property.</summary>
        public static string DeedHere(User user, string company, bool add)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsBoard(c, user) && !user.IsAdmin) return "Only the board can change the deeds of " + c.Name + ".";
                Deed d = null;
                try { var pos = user.Position; d = PropertyManager.GetDeedWorldPos(new Vector2i((int)Math.Floor(pos.X), (int)Math.Floor(pos.Z))); } catch { }
                if (d == null) return "You are not standing on a deed.";
                if (!add) { bool had = c.Deeds.Remove(d.Id); RefreshEmployeeNames(); CompaniesPlugin.SaveData(); return had ? "\"" + d.Name + "\" no longer counts as property of " + c.Name + "." : "That deed was not registered."; }
                bool owner = false; try { owner = d.ContainsOwner(user); } catch { }
                if (!owner && !user.IsAdmin) return "You must be an owner of this deed.";
                if (!c.Deeds.Contains(d.Id)) c.Deeds.Add(d.Id);
                RefreshEmployeeNames();
                LogLine(c, "deed \"" + d.Name + "\" registered by " + user.Name);
                CompaniesPlugin.SaveData();
                return "\"" + d.Name + "\" now counts as company land of " + c.Name + " (for wage rules and activities). This does not change who may use the deed: in the deed's \"Who can access\" you can add the title \"" + c.Name + " Board\" or \"" + c.Name + " Staff\".";
            }
        }

        public static string WageText(Company c)
        {
            var sb = new StringBuilder();
            foreach (var e in c.Employees)
            {
                sb.AppendLine("<b>" + e.Name + "</b>, since " + e.Since + ", paid so far " + Money(e.PaidTotal) + " " + c.Currency + (e.Owed >= 0.01 ? ", owed " + Money(e.Owed) : ""));
                for (int i = 0; i < e.Rules.Count; i++)
                {
                    var p = i < e.Progress.Count ? e.Progress[i] : new WageProgress();
                    sb.AppendLine("  " + (i + 1) + ". " + e.Rules[i].Describe(c.Currency) + "   [" + Math.Round(100.0 * p.Seconds / Math.Max(60, e.Rules[i].PerHours * 3600.0)) + " % of the period, " + p.Actions + " actions]");
                }
                if (e.Rules.Count == 0) sb.AppendLine("  no wage rules yet");
            }
            sb.AppendLine();
            sb.AppendLine("Company deeds: " + (c.Deeds.Count == 0 ? "none registered (stand on a deed and type /company deed " + c.Name + ")" : c.Deeds.Count.ToString()));
            return sb.ToString();
        }

        public static string Payroll(User user, string company)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                bool employee = c.Employees.Any(e => string.Equals(e.Name, user.Name, StringComparison.OrdinalIgnoreCase));
                if (!employee && !IsBoard(c, user) && !IsMember(c, f, user)) return "Only the board, members and employees of " + c.Name + " can run its payroll.";
                if (c.Employees.Count == 0) return c.Name + " has no employees.";
                var lines = RunPayroll(c, true);
                CompaniesPlugin.SaveData();
                return lines.Count == 0 ? "No wages are due right now." : "Wages paid in " + c.Currency + ": " + string.Join(", ", lines) + ".";
            }
        }

        public static string Quit(User user, string company)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                var e = c.Employees.FirstOrDefault(x => string.Equals(x.Name, user.Name, StringComparison.OrdinalIgnoreCase));
                if (e == null) return "You do not work for " + c.Name + ".";
                RunPayroll(c, true, e.Name);
                c.Employees.Remove(e); RefreshEmployeeNames();
                LogLine(c, user.Name + " quit" + (e.Owed >= 0.01 ? ", still owed " + Money(e.Owed) : ""));
                CompaniesPlugin.SaveData();
                return "You no longer work for " + c.Name + "." + (e.Owed >= 0.01 ? " The company still owes you " + Money(e.Owed) + " " + c.Currency + "; that is now between you and its board." : "");
            }
        }

        // ---------- founding ----------
        public static string Found(User user, string formKey, string name, string currencyName)
        {
            lock (CompaniesPlugin.Lock)
            {
                var f = Form(formKey);
                if (f == null) return "Unknown legal form. See /company forms.";
                name = (name ?? "").Trim();
                if (name.Length < 3 || name.Length > 40) return "The name must be 3 to 40 characters long.";
                if (D.Companies.Any(c => !c.Closed && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))) return "That name is taken.";
                if (!RegistrarPresent()) return "Companies are registered at a Registrar. Nobody has built one yet.";
                if (S.MaxCompaniesPerFounder > 0 && !user.IsAdmin && D.Companies.Count(c => !c.Closed && string.Equals(c.Founder, user.Name, StringComparison.OrdinalIgnoreCase)) >= S.MaxCompaniesPerFounder) return "You have founded the maximum number of companies.";
                var cur = string.IsNullOrWhiteSpace(currencyName) ? CurrencyManager.Currencies.FirstOrDefault(x => !x.IsPlayerCredit) : Cur(currencyName);
                if (!string.IsNullOrWhiteSpace(currencyName) && cur == null) return "Unknown currency.";

                BankAccount account = null;
                try
                {
                    // Same route as a player creating a bank account by hand: an ordinary account with the founder as manager.
                    var registrar = BankAccountManager.Obj.Registrar;
                    var unique = registrar.GetUniqueName(name);
                    BankAccountManager.CreateAccount(user, unique);
                    account = registrar.GetByName(unique);
                    if (account != null && !account.DualPermissions.ManagerSet.HasUser(user)) account.DualPermissions.ManagerSet.Add(user);
                }
                catch (Exception e) { return "Could not create the company account: " + e.Message; }
                if (account == null) return "Could not create the company account (do you already have the maximum number of bank accounts?).";

                var c = new Company { Id = D.NextId++, Name = name, Form = f.Key, AccountId = account.Id, Currency = cur?.Name ?? "", Founder = user.Name, Created = Now };
                c.Board.Add(user.Name);
                if (f.HasShares) c.Units[user.Name] = f.MaxStakePerMember < 1.0 ? 1 : Math.Max(1, S.InitialUnits);
                D.Companies.Add(c);
                LogLine(c, "founded by " + user.Name + " as " + f.DisplayName);
                CompaniesPlugin.SaveData();
                return "Founded " + name + " (" + f.DisplayName + "). Its bank account is \"" + account.Name + "\"; you manage it. " +
                       (f.MinMembers > 1 ? "This form needs " + f.MinMembers + " members before it can pay out. " : "") + "See /company info " + name + ".";
            }
        }

        // ---------- proposals and votes ----------
        static string Propose(User user, Company c, LegalForm f, Decision kind, string what, string a, string b, double amount, long units, string text)
        {
            var p = new Proposal { Id = D.NextId++, CompanyId = c.Id, Kind = kind, What = what, A = a ?? "", B = b ?? "", Amount = amount, Units = units, By = user.Name, Created = Now };
            D.Proposals.Add(p);
            var votes = LegalFormRules.Votes(f, Holdings(c, f), c.Board);
            if (votes.ContainsKey(user.Name)) p.Ballots[user.Name] = true;     // the proposer votes yes
            LogLine(c, "proposal #" + p.Id + " by " + user.Name + ": " + text);
            var done = Evaluate(p, c, f, user);
            CompaniesPlugin.SaveData();
            return done ?? ("Proposal #" + p.Id + " (" + text + ") is open for " + Money(S.VoteHours) + " hours. Members vote with /company vote " + p.Id + ", yes  or  no.");
        }

        static bool Enough(LegalForm f, Decision kind, double yes, double no, double of)
        {
            var need = f.MajorityFor(kind);
            if (need >= 1.0) return no <= 0 && yes + 1e-9 >= of;
            return need > 0.5 ? yes + 1e-9 >= need * of : yes > 0.5 * of + 1e-9;
        }

        /// <summary>Decide a proposal when its outcome is certain, or when its voting time is over. Returns the result text, or null while it is still open.
        /// There is no timer: open proposals are looked at whenever someone uses a company command.</summary>
        static string Evaluate(Proposal p, Company c, LegalForm f, User actor)
        {
            var votes = LegalFormRules.Votes(f, Holdings(c, f), c.Board);
            var absent = Absent(f, votes.Keys);
            double eligible = votes.Where(v => !absent.Contains(v.Key) || p.Ballots.ContainsKey(v.Key)).Sum(v => v.Value);
            double yes = p.Ballots.Where(x => x.Value && votes.ContainsKey(x.Key)).Sum(x => votes[x.Key]);
            double no = p.Ballots.Where(x => !x.Value && votes.ContainsKey(x.Key)).Sum(x => votes[x.Key]);
            bool timeUp = DateTime.TryParseExact(p.Created, "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var created)
                          && (DateTime.Now - created).TotalHours >= Math.Max(0, S.VoteHours);

            bool passed, decided;
            if (eligible > 0 && Enough(f, p.Kind, yes, no, eligible)) { passed = true; decided = true; }                       // certain: enough of ALL votes said yes
            else if (eligible <= 0 || !Enough(f, p.Kind, eligible - no, no, eligible)) { passed = false; decided = true; }        // certain: cannot pass any more
            else if (timeUp) { passed = LegalFormRules.Tally(f, p.Kind, votes, p.Ballots, absent).Passed; decided = true; }      // time is up: count the votes cast
            else { passed = false; decided = false; }
            if (!decided) return null;

            p.Done = true;
            if (!passed) { p.Outcome = "rejected"; LogLine(c, "proposal #" + p.Id + " rejected"); return "Proposal #" + p.Id + " was rejected."; }
            var result = Execute(p, c, f, actor);
            p.Outcome = result;
            LogLine(c, "proposal #" + p.Id + " passed: " + result);
            return "Proposal #" + p.Id + " passed. " + result;
        }

        /// <summary>Close proposals whose voting time is over. Called at the start of every command; cheap when nothing is open.</summary>
        public static void Sweep()
        {
            lock (CompaniesPlugin.Lock)
            {
                bool changed = false;
                foreach (var p in D.Proposals.Where(x => !x.Done).ToList())
                {
                    var c = D.Companies.FirstOrDefault(x => x.Id == p.CompanyId && !x.Closed);
                    var f = c == null ? null : Form(c.Form);
                    if (c == null || f == null) { p.Done = true; p.Outcome = "company gone"; changed = true; continue; }
                    try { if (Evaluate(p, c, f, null) != null) changed = true; } catch (Exception e) { CompaniesPlugin.Note("sweep failed for #" + p.Id + ": " + e.Message); }
                }
                foreach (var c in D.Companies.Where(x => !x.Closed && x.Employees != null && x.Employees.Count > 0))
                    try { if (RunPayroll(c, false).Count > 0) changed = true; } catch (Exception e) { CompaniesPlugin.Note("payroll failed for " + c.Name + ": " + e.Message); }
                foreach (var c in D.Companies.Where(x => !x.Closed && x.Fee != null && x.Fee.Active))
                    try { if (CollectDues(c, Form(c.Form))) changed = true; } catch (Exception e) { CompaniesPlugin.Note("membership fees failed for " + c.Name + ": " + e.Message); }
                try { if (SweepOffers()) changed = true; } catch (Exception e) { CompaniesPlugin.Note("offer sweep failed: " + e.Message); }
                if (D.Proposals.Count > 300)
                {
                    var old = new HashSet<Proposal>(D.Proposals.Where(x => x.Done).Take(D.Proposals.Count - 200));
                    D.Proposals.RemoveAll(old.Contains); changed = true;
                }
                if (changed) CompaniesPlugin.SaveData();
            }
        }

        static string Execute(Proposal p, Company c, LegalForm f, User actor)
        {
            var account = Account(c);
            switch (p.What)
            {
                case "payout":
                {
                    var cur = Cur(p.A);
                    if (cur == null || account == null) return "Not paid: account or currency not found.";
                    double have; try { have = account.GetCurrencyHoldingVal(cur); } catch { have = 0; }
                    if (have + 0.005 < p.Amount) return "Not paid: the account holds only " + Money(have) + " " + cur.Name + ".";
                    var wages = c.Employees.Where(e => e.PaidSincePayout > 0).ToDictionary(e => e.Name, e => e.PaidSincePayout, StringComparer.OrdinalIgnoreCase);
                    var split = LegalFormRules.SplitProfit(ForPayout(c, f), p.Amount, Holdings(c, f), wages);
                    if (split.Payouts.Count == 0) return "Not paid: nobody qualifies under the rule \"" + ProfitOf(c, f) + "\"" + (ProfitOf(c, f) == ProfitRule.ByWagesPaid ? " (no member has received wages since the last payout)." : ".");
                    var paid = new List<string>(); double total = 0;
                    foreach (var s in split.Payouts.Where(s => s.Value > 0))
                    {
                        var u = UserByName(s.Key);
                        var err = u == null ? "player not found" : Pay(account, u.BankAccount, cur, s.Value, "Payout " + c.Name, null);
                        if (err == null) { total += s.Value; paid.Add(s.Key + " " + Money(s.Value)); } else paid.Add(s.Key + " failed (" + err + ")");
                    }
                    if (total > 0) foreach (var e in c.Employees) e.PaidSincePayout = 0;
                    return "Paid " + Money(total) + " " + cur.Name + " (" + ProfitOf(c, f) + "): " + string.Join(", ", paid) + ". Kept as reserve: " + Money(p.Amount - total) + ".";
                }
                case "admit":
                {
                    var u = UserByName(p.A);
                    if (u == null) return "Not admitted: player not found.";
                    if (IsMember(c, f, u)) return u.Name + " is already a member.";
                    if (f.MaxMembers > 0 && Holdings(c, f).Count >= f.MaxMembers) return "Not admitted: this form allows no more members.";
                    // Nobody becomes a member (and pays, or becomes liable) without their own yes.
                    if (string.Equals(p.By, p.A, StringComparison.OrdinalIgnoreCase)) return JoinNow(c, f, u, p.Units);
                    if (!c.Invites.Contains(u.Name, StringComparer.OrdinalIgnoreCase)) c.Invites.Add(u.Name);
                    if (IssuesUnits(f) && p.Units > 0) { if (c.InviteUnits == null) c.InviteUnits = new Dictionary<string, long>(); ForgetInviteUnits(c, u.Name); c.InviteUnits[u.Name] = p.Units; }
                    long give = IssuesUnits(f) ? AgreedUnits(c, f, u.Name) : 0;
                    try { u.Player?.InfoBoxLocStr(c.Name + " invites you to become a member. Type /companies to see the terms and accept or decline."); } catch { }
                    return u.Name + " is invited and becomes a member after accepting in the /companies menu. " + JoinCostText(c, f, give);
                }
                case "fee":
                {
                    bool periodic = string.Equals(p.A, "periodic", StringComparison.OrdinalIgnoreCase);
                    double.TryParse(p.B, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var hours);
                    var bad = MembershipFees.Check(p.Amount, periodic, hours);
                    if (bad != null) return "Not set: " + bad;
                    bool starts = periodic && p.Amount > 0 && !(c.Fee != null && c.Fee.Active && c.Fee.Periodic);
                    c.Fee = new FeeRule { Amount = p.Amount, Periodic = periodic, PeriodHours = periodic ? hours : 168 };
                    if (starts) foreach (var m in Holdings(c, f).Keys.ToList()) { var d = DuesOf(c, m); d.NextDue = DateTime.UtcNow; }
                    string text = "Membership of " + c.Name + " now costs: " + c.Fee.Describe(c.Currency) + "." + (starts ? " The first period is due now." : "");
                    CollectDues(c, f);
                    return text;
                }
                case "transfer":
                {
                    var why = LegalFormRules.TransferBlockedBecause(f, c.Units, p.A, p.B, p.Units, false, true, true, true);
                    if (why != null) return "Not transferred: " + why;
                    MoveUnits(c, p.A, p.B, p.Units);
                    return p.Units + " units from " + p.A + " to " + p.B + ".";
                }
                case "sale":
                {
                    // 0.10.0: the vote on a sale passed (p.Units holds the offer id, p.B the buyer). Pay and move the units now.
                    var o = Offers.FirstOrDefault(x => x.Id == (int)p.Units);
                    var buyer = UserByName(p.B);
                    if (o == null) return "Not sold: the offer no longer exists.";
                    if (buyer == null) return "Not sold: the buyer was not found.";
                    return Settle(o, c, f, buyer, true);
                }
                case "form":
                {
                    var to = Form(p.A);
                    if (to == null) return "Not changed: unknown form.";
                    var why = LegalFormRules.ConversionBlockedBecause(f, to, Holdings(c, f).Count, Balance(c), false);
                    if (why != null) return "Not changed: " + why;
                    if (to.HasShares && c.Units.Count(u => u.Value > 0) == 0) foreach (var b in c.Board) c.Units[b] = to.MaxStakePerMember < 1.0 ? 1 : Math.Max(1, S.InitialUnits / Math.Max(1, c.Board.Count));
                    if (!to.HasShares) { foreach (var m in c.Units.Where(u => u.Value > 0).Select(u => u.Key)) if (!c.Board.Contains(m, StringComparer.OrdinalIgnoreCase)) c.Board.Add(m); c.Units.Clear(); }
                    c.Form = to.Key;
                    return c.Name + " is now a " + to.DisplayName + ".";
                }
                case "board-add":
                {
                    var u = UserByName(p.A);
                    if (u == null) return "Not added: player not found.";
                    if (c.Board.Contains(u.Name, StringComparer.OrdinalIgnoreCase)) return u.Name + " is already on the board.";
                    // 0.8.0: nobody gets a board seat (and manages the account, and becomes liable) without their own yes.
                    if (!string.Equals(p.By, p.A, StringComparison.OrdinalIgnoreCase))
                    {
                        if (c.BoardInvites == null) c.BoardInvites = new List<string>();
                        if (!c.BoardInvites.Contains(u.Name, StringComparer.OrdinalIgnoreCase)) c.BoardInvites.Add(u.Name);
                        try { u.Player?.InfoBoxLocStr(c.Name + " invites you onto its board. Type /companies to accept or decline."); } catch { }
                        return u.Name + " is invited onto the board and joins it after accepting in the /companies menu.";
                    }
                    return SeatOnBoard(c, u);
                }
                case "board-remove":
                {
                    if (c.Board.Count <= 1) return "Not removed: a company needs at least one board member.";
                    c.Board.RemoveAll(b => string.Equals(b, p.A, StringComparison.OrdinalIgnoreCase));
                    var u = UserByName(p.A);
                    try { if (account != null && u != null) account.DualPermissions.ManagerSet.Remove(u); } catch (Exception e) { return p.A + " left the board, but is still manager of the account: " + e.Message; }
                    return p.A + " left the board.";
                }
                case "profitrule":
                    c.ProfitRule = p.A;
                    return "Profit is now shared " + ProfitOf(c, f) + ".";
                case "reserve":
                    c.RetainShare = Math.Min(1, Math.Max(0, p.Amount / 100.0));
                    return Money(p.Amount) + " % of every payout now stays in the company.";
                case "wage":
                {
                    var u = UserByName(p.A);
                    if (u == null) return "Not set: player not found.";
                    var parts = (p.B ?? "").Split('|');
                    if (parts.Length < 4 || !Enum.TryParse<WageTime>(parts[0], true, out var time) || !double.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var hours)) return "Not set: the rule could not be read.";
                    var rule = new WageRule { Time = time, PerHours = hours, Formula = parts[2] };
                    var bad = WageFormula.Check(rule.Formula) ?? WageRules.ReadConditions(parts[3], rule);
                    if (bad != null) return "Not set: " + bad;
                    var e = c.Employees.FirstOrDefault(x => string.Equals(x.Name, u.Name, StringComparison.OrdinalIgnoreCase));
                    if (e == null) { e = new Employee { Name = u.Name, Since = Now }; c.Employees.Add(e); }
                    e.Rules.Add(rule); e.Progress.Add(new WageProgress());
                    RefreshEmployeeNames();
                    return u.Name + " at " + c.Name + ": " + rule.Describe(c.Currency) + ".";
                }
                case "wageclear":
                {
                    var e = c.Employees.FirstOrDefault(x => string.Equals(x.Name, p.A, StringComparison.OrdinalIgnoreCase));
                    if (e == null) return p.A + " does not work here.";
                    e.Rules.Clear(); e.Progress.Clear();
                    return "All wage rules of " + e.Name + " are removed. What was already earned stays owed.";
                }
                case "fire":
                {
                    var e = c.Employees.FirstOrDefault(x => string.Equals(x.Name, p.A, StringComparison.OrdinalIgnoreCase));
                    if (e == null) return p.A + " does not work here.";
                    RunPayroll(c, true, e.Name);
                    c.Employees.Remove(e); RefreshEmployeeNames();
                    return e.Name + " no longer works for " + c.Name + "." + (e.Owed >= 0.01 ? " Still owed: " + Money(e.Owed) + " " + c.Currency + "." : "");
                }
                case "buyin":
                    c.BuyIn = Math.Max(0, p.Amount);
                    return "The buy-in is now " + Money(c.BuyIn) + " " + c.Currency + " per unit.";
                case "dissolve":
                {
                    var cur = Cur(c.Currency);
                    double have = Balance(c);
                    var holdings = Holdings(c, f);
                    var paid = new List<string>();
                    if (cur != null && have > 0.005 && holdings.Count > 0 && f.OnDissolution != Surplus.ToTreasuryOrFoundation)
                    {
                        double weightSum = f.OnDissolution == Surplus.ToMembersEqually ? holdings.Count : holdings.Values.Sum();
                        foreach (var h in holdings)
                        {
                            double share = Math.Floor(have * (f.OnDissolution == Surplus.ToMembersEqually ? 1.0 : h.Value) / weightSum * 100.0) / 100.0;
                            var u = UserByName(h.Key);
                            var err = u == null ? "player not found" : Pay(account, u.BankAccount, cur, share, "Dissolution " + c.Name, null);
                            paid.Add(h.Key + " " + (err == null ? Money(share) : "failed (" + err + ")"));
                        }
                    }
                    c.Closed = true; RefreshEmployeeNames();
                    return c.Name + " is dissolved. " + (paid.Count > 0 ? "Paid out: " + string.Join(", ", paid) + ". " : "") + "Its bank account stays with the board; anything left in it is theirs to settle (or the treasury's, for a foundation or association).";
                }
            }
            return "Nothing to do.";
        }

        static void MoveUnits(Company c, string from, string to, long units)
        {
            c.Units[from] = c.Units[from] - units;
            if (c.Units[from] <= 0) c.Units.Remove(from);
            c.Units[to] = (c.Units.TryGetValue(to, out var has) ? has : 0) + units;
        }

        public static string Vote(User user, int id, bool yes)
        {
            lock (CompaniesPlugin.Lock)
            {
                var p = D.Proposals.FirstOrDefault(x => x.Id == id && !x.Done);
                if (p == null) return "No open proposal with that number. See /company proposals.";
                var c = D.Companies.FirstOrDefault(x => x.Id == p.CompanyId && !x.Closed);
                var f = c == null ? null : Form(c.Form);
                if (c == null || f == null) return "That company no longer exists.";
                var votes = LegalFormRules.Votes(f, Holdings(c, f), c.Board);
                if (!votes.ContainsKey(user.Name)) return "You have no vote in " + c.Name + ".";
                p.Ballots[user.Name] = yes;
                var done = Evaluate(p, c, f, user);
                CompaniesPlugin.SaveData();
                return done ?? ("Your vote on #" + p.Id + " is recorded.");
            }
        }

        // ---------- actions ----------
        static string Start(User user, string company, out Company c, out LegalForm f)
        {
            c = Find(company); f = c == null ? null : Form(c.Form);
            if (c == null) return "No company with that name. See /company list.";
            if (f == null) return "The legal form of " + c.Name + " is not in the settings any more.";
            return null;
        }

        /// <summary>0.9.0: what the profit menu shows: money on the account, the sharing rule, and (for an amount) who would get what.</summary>
        public static string PayoutPreview(User user, string company, double amount)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                double have = Balance(c); var h = Holdings(c, f);
                string head = "On the account: " + Money(have) + " " + c.Currency + ". Sharing rule: " + ProfitOf(c, f) + ". Members: " + h.Count + ".";
                if (f.Profit == ProfitRule.None) return head + "\n" + f.DisplayName + " does not pay out profit.";
                if (h.Count < f.MinMembers) return head + "\n" + f.DisplayName + " needs at least " + f.MinMembers + " members before it can pay out.";
                if (amount <= 0) return head;
                var wages = c.Employees.Where(e => e.PaidSincePayout > 0).ToDictionary(e => e.Name, e => e.PaidSincePayout, StringComparer.OrdinalIgnoreCase);
                var split = LegalFormRules.SplitProfit(ForPayout(c, f), amount, h, wages);
                if (split.Payouts.Count == 0) return head + "\nNobody qualifies under this rule" + (ProfitOf(c, f) == ProfitRule.ByWagesPaid ? " (no member has received wages since the last payout)." : ".");
                double total = split.Payouts.Where(s => s.Value > 0).Sum(s => s.Value);
                return head + "\nA payout of " + Money(amount) + " " + c.Currency + " would give: " + string.Join(", ", split.Payouts.Where(s => s.Value > 0).OrderByDescending(s => s.Value).Select(s => s.Key + " " + Money(s.Value)))
                    + ". Stays in the company as reserve: " + Money(amount - total) + "."
                    + (amount > have + 0.005 ? "\n<b>The account holds less than this amount</b>: the payout would fail when the vote passes." : "");
            }
        }

        public static string Payout(User user, string company, double amount, string currencyName)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsMember(c, f, user) && !IsBoard(c, user)) return "Only members can propose a payout.";
                if (f.Profit == ProfitRule.None) return f.DisplayName + " does not pay out profit. " + (f.HasShares ? "" : "The board manages the account directly.");
                if (Holdings(c, f).Count < f.MinMembers) return f.DisplayName + " needs at least " + f.MinMembers + " members before it can pay out.";
                var cur = Cur(string.IsNullOrWhiteSpace(currencyName) ? c.Currency : currencyName);
                if (cur == null) return "Unknown currency.";
                if (amount <= 0) return "Give an amount.";
                return Propose(user, c, f, Decision.Dividend, "payout", cur.Name, "", amount, 0, "pay out " + Money(amount) + " " + cur.Name);
            }
        }

        public static string Admit(User user, string company, string player, long units = 0)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                var target = UserByName(player);
                if (target == null) return "Player not found.";
                if (IsMember(c, f, target)) return target.Name + " is already a member.";
                if (f.Admission == Admission.FoundersOnly) return f.DisplayName + " takes no new members.";
                bool self = string.Equals(target.Name, user.Name, StringComparison.OrdinalIgnoreCase);
                // 0.8.0: the proposal names the units the new member gets; the vote (per share or per member, by the legal form) decides.
                long give = IssuesUnits(f) ? (units > 0 ? units : NewMemberUnits(c, f)) : 0;
                if (f.Admission == Admission.Open && self)
                {
                    var p = new Proposal { Id = D.NextId++, CompanyId = c.Id, Kind = Decision.Ordinary, What = "admit", A = target.Name, Units = give, By = user.Name, Created = Now, Done = true };
                    p.Outcome = Execute(p, c, f, user); D.Proposals.Add(p); LogLine(c, p.Outcome); CompaniesPlugin.SaveData();
                    return p.Outcome;
                }
                string terms = IssuesUnits(f) ? " with " + give + " new units (" + Math.Round(100.0 * give / Math.Max(1, Holdings(c, f).Values.Sum() + give), 1) + " % of the company)" : "";
                if (self) return Propose(user, c, f, f.Admission == Admission.BoardApproval ? Decision.Board : Decision.Ordinary, "admit", target.Name, "", 0, give, target.Name + " asks to join" + terms + ". " + JoinCostText(c, f));
                if (!IsMember(c, f, user) && !IsBoard(c, user)) return "Only members of " + c.Name + " can invite someone. You can ask to join yourself.";
                return Propose(user, c, f, f.Admission == Admission.BoardApproval ? Decision.Board : Decision.Ordinary, "admit", target.Name, "", 0, give, "admit " + target.Name + terms);
            }
        }

        public static string Transfer(User user, string company, string player, long units)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                var target = UserByName(player);
                if (target == null) return "Player not found.";
                var hard = LegalFormRules.TransferBlockedBecause(f, c.Units, user.Name, target.Name, units, false, true, true, true);
                if (hard != null) return hard;
                var soft = LegalFormRules.TransferBlockedBecause(f, c.Units, user.Name, target.Name, units, false, IsBoard(c, user), false, false);
                if (soft == null)
                {
                    MoveUnits(c, user.Name, target.Name, units);
                    LogLine(c, units + " units from " + user.Name + " to " + target.Name);
                    CompaniesPlugin.SaveData();
                    return "Transferred " + units + " units of " + c.Name + " to " + target.Name + ".";
                }
                return "This transfer needs agreement first. " + Propose(user, c, f, Decision.Ordinary, "transfer", user.Name, target.Name, 0, units, "transfer " + units + " units from " + user.Name + " to " + target.Name);
            }
        }

        public static string Leave(User user, string company)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsMember(c, f, user)) return "You are not a member of " + c.Name + ".";
                if (Holdings(c, f).Count <= 1) return "You are the last member. Dissolve the company instead: /company dissolve.";
                string paidText = "";
                if (f.HasShares)
                {
                    long units = c.Units[user.Name];
                    var price = LegalFormRules.ExitPricePerUnit(f, c.BuyIn, Balance(c), c.Units.Values.Sum());
                    if (price == null)
                    {
                        // 0.10.0: SellToMembers: leaving means offering all your units to the members; you are out the moment one of them buys.
                        if (f.Exit == ExitRule.SellToMembers && S.UnitsEnabled && f.Transfer != ShareTransfer.None)
                            return "In a " + f.DisplayName.ToLowerInvariant() + " you leave by selling your units to the members: choose \"Leave: offer all my units to the members\" in the menu (or /company offer " + c.Name + ", " + units + ", <price per unit>) and you are out the moment a member buys them.";
                        return "In a " + f.DisplayName.ToLowerInvariant() + " you leave by handing your units to someone else: /company transfer.";
                    }
                    double due = Math.Floor(price.Value * units * 100.0) / 100.0;
                    if (due > 0)
                    {
                        var err = Pay(Account(c), user.BankAccount, Cur(c.Currency), Math.Min(due, Balance(c)), "Leaving " + c.Name, null);
                        paidText = err == null ? " You received " + Money(Math.Min(due, Balance(c))) + " " + c.Currency + "." : " The company could not pay you out (" + err + "); that is now between you and its board.";
                    }
                    c.Units.Remove(user.Name);
                }
                c.Board.RemoveAll(b => string.Equals(b, user.Name, StringComparison.OrdinalIgnoreCase));   // 0.10.0: whoever leaves is off the board, also when they were the only board member
                if (c.Board.Count == 0) c.Board.Add(Holdings(c, f).Keys.First());
                try { var acc = Account(c); if (acc != null && !c.Board.Contains(user.Name, StringComparer.OrdinalIgnoreCase)) acc.DualPermissions.ManagerSet.Remove(user); } catch { }
                string owedText = c.Dues.TryGetValue(user.Name, out var dues) && dues.Owed >= 0.01 ? " (membership fee still owed: " + Money(dues.Owed) + ")" : "";
                c.Dues.Remove(user.Name);
                LogLine(c, user.Name + " left" + owedText);
                CompaniesPlugin.SaveData();
                return "You left " + c.Name + "." + paidText;
            }
        }

        public static string Wage(User user, string company, string player, string payload, WageRule rule)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (!IsMember(c, f, user) && !IsBoard(c, user)) return "Only the board and members of " + c.Name + " can propose wages.";
                if (string.IsNullOrEmpty(c.Currency) || Cur(c.Currency) == null) return c.Name + " has no currency, so it cannot pay wages.";
                return Propose(user, c, f, Decision.Board, "wage", player, payload, 0, 0, "wage for " + player + ": " + rule.Describe(c.Currency));
            }
        }

        public static string Simple(User user, string company, Decision kind, string what, string a, double amount, string text, bool boardOnly)
        {
            lock (CompaniesPlugin.Lock)
            {
                var no = Start(user, company, out var c, out var f); if (no != null) return no;
                if (boardOnly ? !IsBoard(c, user) : (!IsMember(c, f, user) && !IsBoard(c, user))) return boardOnly ? "Only the board can propose this." : "Only members can propose this.";
                return Propose(user, c, f, kind, what, a, "", amount, 0, text);
            }
        }

        // ---------- texts ----------
        public static string FormsText()
        {
            var sb = new StringBuilder();
            foreach (var f in S.Forms)
            {
                sb.AppendLine("<b>" + f.DisplayName + "</b>  (" + f.Key + ")");
                sb.AppendLine("  members: " + (f.MinMembers > 1 ? "at least " + f.MinMembers : "from 1") + (f.MaxMembers > 0 ? ", at most " + f.MaxMembers : "") + "; joining: " + f.Admission + "; leaving: " + f.Exit);
                sb.AppendLine("  units: " + (f.HasShares ? "yes, transfer: " + f.Transfer + (f.MaxStakePerMember < 1 ? ", one per member" : "") : "none"));
                sb.AppendLine("  votes: " + f.Voting + (f.Quorum > 0 ? ", quorum " + Math.Round(f.Quorum * 100) + " %" : "") + (f.AbsentAfterDays > 0 ? ", away " + f.AbsentAfterDays + "+ days not counted" : ""));
                sb.AppendLine("  profit: " + f.Profit + (f.RetainShare > 0 ? " (" + Math.Round(f.RetainShare * 100) + " % stays as reserve)" : "") + "; debts: " + (f.Liability == Liability.OwnersToo ? "owners too" : "company only"));
                sb.AppendLine();
            }
            return sb.ToString();
        }

        public static string InfoText(Company c)
        {
            var f = Form(c.Form);
            var sb = new StringBuilder();
            sb.AppendLine("<b>" + c.Name + "</b>, " + (f?.DisplayName ?? c.Form) + ", founded " + c.Created + " by " + c.Founder);
            var a = Account(c);
            sb.AppendLine("Account: " + (a?.Name ?? "missing") + (string.IsNullOrEmpty(c.Currency) ? "" : ", " + Money(Balance(c)) + " " + c.Currency));
            sb.AppendLine("Board: " + string.Join(", ", c.Board));
            var titles = CompanyTitles.Describe(c); if (titles != "") sb.AppendLine(titles);
            if (c.Activities.Count > 0 || CasinoLink.For(c).Count > 0)
                sb.AppendLine("Activities: " + string.Join(", ", c.Activities.Select(x => x.Name + " (" + KindLabel(x.Kind) + ")").Concat(CasinoLink.For(c).Select(x => x.Name + " (Casino)"))) + ". Details: /company activities " + c.Name);
            if (f != null && f.HasShares)
            {
                long all = c.Units.Values.Sum();
                sb.AppendLine("Units (" + all + "): " + string.Join(", ", c.Units.Where(u => u.Value > 0).OrderByDescending(u => u.Value).Select(u => u.Key + " " + u.Value + (all > 0 ? " (" + Math.Round(100.0 * u.Value / all) + " %)" : ""))));
                if (c.BuyIn > 0) sb.AppendLine("Buy-in: " + Money(c.BuyIn) + " " + c.Currency + " per unit");
                var offers = OffersOf(c);
                if (offers.Count > 0) sb.AppendLine("Units on offer: " + string.Join("; ", offers.Select(o => "#" + o.Id + " " + o.Units + " of " + o.Seller + " at " + Money(o.PricePerUnit) + (o.Buyer == "" ? " to any member" : " to " + o.Buyer))));
            }
            if (f != null && S.FeesEnabled && c.Fee != null && c.Fee.Active) sb.AppendLine("Membership fee: " + c.Fee.Describe(c.Currency));
            if (c.Invites.Count > 0) sb.AppendLine("Invited: " + string.Join(", ", c.Invites));
            if (f != null && f.Profit != ProfitRule.None) sb.AppendLine("Profit: " + ProfitOf(c, f) + ", " + Math.Round(RetainOf(c, f) * 100) + " % stays as reserve");
            if (c.Employees.Count > 0)
                sb.AppendLine("Employees: " + string.Join(", ", c.Employees.Select(e => e.Name + " (" + e.Rules.Count + " wage rule(s)" + (e.Owed >= 0.01 ? ", owed " + Money(e.Owed) : "") + ")")) + "  -> /company wages " + c.Name);
            var open = D.Proposals.Where(p => p.CompanyId == c.Id && !p.Done).ToList();
            if (open.Count > 0) sb.AppendLine("Open proposals: " + string.Join("; ", open.Select(p => "#" + p.Id + " " + p.What + " " + p.A + (p.Amount > 0 ? " " + Money(p.Amount) : "") + (p.Units > 0 ? " " + p.Units + (p.What == "sale" ? " (offer)" : "") : "") + " (" + p.Ballots.Count(b => b.Value) + " yes, " + p.Ballots.Count(b => !b.Value) + " no)")));
            sb.AppendLine();
            sb.AppendLine("Last entries:");
            foreach (var l in c.Log.AsEnumerable().Reverse().Take(12)) sb.AppendLine("  " + l);
            return sb.ToString();
        }
    }
}
