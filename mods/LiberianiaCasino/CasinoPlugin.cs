// Liberiania Casino 0.4.0 - casinos run by players or companies (Liberiania Companies), owner's share as profit, lotteries with set draw times, own bank accounts, and gambling tax through Eco laws.
// Money only moves as ordinary Eco transfers between the player's account, the casino's account and a government account.
// Every step also passes Eco's law system (actions OpenCasino, BuyLotteryTickets, WinGamblingPrize, CasinoLotteryResult), so towns can ban or tax gambling with laws.
// Removing the mod leaves normal bank accounts behind and nothing else.
// Open to all players by default; set "AdminsOnly": true in Configs/LiberianiaCasino.eco (or /casinoadmin open off) to keep it for admins.
namespace LiberianiaCasino
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.Economy.Transfer;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    // ------------------------------------------------------------------ settings (server, admins)
    public class CasinoSettings
    {
        public bool Enabled { get; set; } = true;
        /// <summary>While true only admins can use the casino. /casinoadmin open on opens it for everyone.</summary>
        public bool AdminsOnly { get; set; } = false;
        /// <summary>Run every casino step through Eco's law system (laws on OpenCasino, BuyLotteryTickets, WinGamblingPrize).</summary>
        public bool UseEcoLaws { get; set; } = true;
        public int MaxCasinosPerPlayer { get; set; } = 2;

        // Gambling tax (kansspelbelasting). Rules are added up. Tax goes to the government account below.
        public List<TaxRule> TaxRules { get; set; }      // filled by Fill()
        /// <summary>Name of the government bank account that receives the gambling tax. Empty or not found: the tax is kept aside and paid when it is set.</summary>
        public string TaxAccountName { get; set; } = "";

        // Limits for lotteries. Casino owners choose their own values within these.
        public double MinTicketPrice { get; set; } = 1;
        public double MaxTicketPrice { get; set; } = 1000;
        public double MaxCasinoCutPercent { get; set; } = 30;
        public double MinDrawHours { get; set; } = 1;
        public double MaxDrawHours { get; set; } = 168;
        public int MaxTicketsPerPlayerPerRound { get; set; } = 100;
        /// <summary>Most a player may spend on gambling per day (0 = no limit).</summary>
        public double MaxSpendPerPlayerPerDay { get; set; } = 0;
        /// <summary>Tickets can only be bought within this distance of one of the lottery's booths (0 = anywhere). A lottery without booths can be played anywhere.</summary>
        public double BoothDistance { get; set; } = 8;

        public CasinoSettings Fill()
        {
            if (this.TaxRules == null) this.TaxRules = DefaultTax();
            this.TaxRules = this.TaxRules.Where(r => r != null).ToList();
            return this;
        }

        /// <summary>Server-wide tax on top of town laws. Off by default.</summary>
        public static List<TaxRule> DefaultTax() => new List<TaxRule>
        {
            // Off: towns set gambling tax themselves with Eco laws (actions in category Casino). These are examples for a server-wide tax.
            new TaxRule { Name = "Kansspelbelasting op prijzen", Enabled = false, Base = TaxBase.PrizeAboveThreshold, Percent = 20, Threshold = 100, PaidBy = TaxPayer.Winner, Games = new List<string> { "*" } },
            new TaxRule { Name = "Kansspelbelasting casino", Enabled = false, Base = TaxBase.CasinoResult, Percent = 10, PaidBy = TaxPayer.Casino, Games = new List<string> { "*" } },
        };
    }

    // ------------------------------------------------------------------ data
    public class Casino
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Owner { get; set; } = "";
        public int AccountId { get; set; }
        public string Currency { get; set; } = "";
        public string Created { get; set; } = "";
        public bool Closed { get; set; }
        /// <summary>Set when the casino could not pay a prize: no new tickets until the debt is paid.</summary>
        public string Suspended { get; set; } = "";
        public List<OwedPrize> Owed { get; set; } = new List<OwedPrize>();
        /// <summary>Where the owner's share goes after each draw: 0 = it stays in the casino account; otherwise this account (for example the owner's own).</summary>
        public int ProfitAccountId { get; set; }
        public double TotalProfit { get; set; }
        public List<string> Log { get; set; } = new List<string>();
        public double TotalStakes { get; set; }
        public double TotalPrizes { get; set; }
        public double TotalTax { get; set; }
    }

    public class OwedPrize { public string Player { get; set; } = ""; public double Amount { get; set; } public string Why { get; set; } = ""; }

    public class Lottery
    {
        public int Id { get; set; }
        public int CasinoId { get; set; }
        public string Name { get; set; } = "";
        public double TicketPrice { get; set; } = 10;
        public double CasinoCutPercent { get; set; } = 10;
        public double DrawHours { get; set; } = 24;
        /// <summary>Draw at a set time ("20:00", server time) instead of every DrawHours. Empty = every DrawHours.</summary>
        public string DrawAt { get; set; } = "";
        /// <summary>Days for DrawAt: empty = every day, or e.g. "sat" or "mon,thu".</summary>
        public string DrawDays { get; set; } = "";
        /// <summary>Prize split in percent of the prize pool: 100 = one winner; 70,20,10 = three prizes.</summary>
        public List<double> Split { get; set; } = new List<double> { 100 };
        public int Round { get; set; } = 1;
        public double Pot { get; set; }
        /// <summary>Ticket money of this round only (the pot can also hold a rollover).</summary>
        public double RoundSales { get; set; }
        public Dictionary<string, int> Tickets { get; set; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Next draw, UTC "o" format. Stored as a time, so a restart never resets the countdown.</summary>
        public string NextDrawUtc { get; set; } = "";
        public List<string> Booths { get; set; } = new List<string>();   // object ids of signs that show the lottery
        public List<string> History { get; set; } = new List<string>();
        public bool Closed { get; set; }
    }

    public class CasinoData
    {
        public int NextId { get; set; } = 1;
        public List<Casino> Casinos { get; set; } = new List<Casino>();
        public List<Lottery> Lotteries { get; set; } = new List<Lottery>();
        /// <summary>Tax not yet paid because no tax account was set, per currency.</summary>
        public Dictionary<string, double> TaxPending { get; set; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Casino that holds the pending tax, per currency (the money stays in that casino's account until paid).</summary>
        public List<PendingTax> PendingByCasino { get; set; } = new List<PendingTax>();
        public double TaxPaidTotal { get; set; }
        /// <summary>"player|yyyy-MM-dd" -> money spent on gambling that day.</summary>
        public Dictionary<string, double> Spent { get; set; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        public List<string> Ledger { get; set; } = new List<string>();
    }

    public class PendingTax { public int CasinoId { get; set; } public string Currency { get; set; } = ""; public double Amount { get; set; } }

    // ------------------------------------------------------------------ plugin
    public class CasinoPlugin : IModKitPlugin, IInitializablePlugin
    {
        public const string Version = "0.4.0";
        public static CasinoPlugin Obj;
        public static CasinoSettings Settings = new CasinoSettings().Fill();
        public static CasinoData Data = new CasinoData();
        public static readonly object Lock = new object();
        PluginConfig<CasinoSettings> settingsConfig;
        PluginConfig<CasinoData> dataConfig;
        System.Threading.Timer timer;
        string status = "not started";
        static bool dirty;

        public string GetStatus() => this.status;
        public string GetCategory() => "Mods";
        public override string ToString() => "Liberiania Casino";

        public void Initialize(TimedTask t)
        {
            Obj = this;
            try
            {
                this.settingsConfig = new PluginConfig<CasinoSettings>("LiberianiaCasino");
                if (this.settingsConfig.Config != null) Settings = this.settingsConfig.Config;
                Settings.Fill();
                this.settingsConfig.SaveAsync();
                this.dataConfig = new PluginConfig<CasinoData>("LiberianiaCasinoData");
                if (this.dataConfig.Config != null) Data = this.dataConfig.Config;
                Data.Casinos ??= new List<Casino>(); Data.Lotteries ??= new List<Lottery>(); Data.TaxPending ??= new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                Data.PendingByCasino ??= new List<PendingTax>(); Data.Spent ??= new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase); Data.Ledger ??= new List<string>();
                foreach (var c in Data.Casinos) { c.Owed ??= new List<OwedPrize>(); c.Log ??= new List<string>(); }
                foreach (var l in Data.Lotteries)
                {
                    l.Tickets = new Dictionary<string, int>(l.Tickets ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase);
                    l.Booths ??= new List<string>(); l.History ??= new List<string>(); if (l.Split == null || l.Split.Count == 0) l.Split = new List<double> { 100 };
                }
                // first check 2 minutes after the start (world loaded), then every minute
                this.timer = new System.Threading.Timer(_ => this.Tick(), null, TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(1));
                this.status = (Settings.Enabled ? "on" : "off") + (Settings.AdminsOnly ? ", admins only" : "") + ", " + Data.Casinos.Count(c => !c.Closed) + " casinos, " + Data.Lotteries.Count(l => !l.Closed) + " lotteries";
                Log.WriteLine(Localizer.DoStr("[LiberianiaCasino] " + Version + " loaded: " + this.status + ", " + Settings.TaxRules.Count(r => r.Enabled) + " tax rules."));
            }
            catch (Exception e)
            {
                this.status = "config error: " + e.Message;
                Log.WriteLine(Localizer.DoStr("[LiberianiaCasino] config error: " + e.Message));
            }
        }

        void Tick()
        {
            try
            {
                if (!Settings.Enabled) return;
                List<Lottery> due;
                lock (Lock) due = Data.Lotteries.Where(l => !l.Closed && Casinos.IsDue(l)).ToList();
                foreach (var l in due) Casinos.Draw(l);
                Casinos.PayPendingTax();
                Casinos.RefreshBooths();
                if (dirty) { dirty = false; SaveData(); }
            }
            catch (Exception e) { Note("tick failed: " + e.Message); }
        }

        public static void MarkDirty() => dirty = true;
        public static void SaveData() { try { Obj?.dataConfig?.SaveAsync(); } catch (Exception e) { Note("save failed: " + e.Message); } }
        public static void SaveSettings() { try { Obj?.settingsConfig?.SaveAsync(); } catch (Exception e) { Note("save failed: " + e.Message); } }
        public static void Note(string text) { try { Log.WriteLine(Localizer.DoStr("[LiberianiaCasino] " + text)); } catch { } }
    }

    /// <summary>When a lottery is drawn: every Hours, or at AtTime ("20:00") on Days ("" = every day, "sat", "mon,thu").</summary>
    public class LotterySchedule
    {
        public double Hours = 24;
        public string AtTime = "";
        public string Days = "";
        public bool Fixed => !string.IsNullOrWhiteSpace(AtTime);
        public string Describe() => Fixed ? DrawSchedule.DaysText(DrawSchedule.ParseDays(Days)) + " at " + AtTime.Trim() : "every " + Casinos.Money(Hours) + " hours";
        public static LotterySchedule Of(Lottery l) => new LotterySchedule { Hours = l.DrawHours, AtTime = l.DrawAt ?? "", Days = l.DrawDays ?? "" };
    }

    // ------------------------------------------------------------------ everything the commands and menus do
    /// <summary>Methods return the text to show. Eco calls are guarded: a failure is reported, never thrown.</summary>
    public static class Casinos
    {
        static CasinoSettings S => CasinoPlugin.Settings;
        static CasinoData D => CasinoPlugin.Data;
        static readonly Random Rng = new Random();
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        public static string Money(double v) => v.ToString("0.##", Inv);
        static string Now => DateTime.Now.ToString("yyyy-MM-dd HH:mm", Inv);

        // ---------- access and lookups
        public static string AccessBlocked(User user)
        {
            if (user == null) return "No user.";
            if (!S.Enabled && !user.IsAdmin) return "The casino is switched off on this server.";
            if (S.AdminsOnly && !user.IsAdmin) return "The casino is being tested by the admins; not open yet.";
            return null;
        }

        public static Casino CasinoById(int id) => D.Casinos.FirstOrDefault(c => c.Id == id && !c.Closed);
        public static Casino FindCasino(string name) => D.Casinos.FirstOrDefault(c => !c.Closed && string.Equals(c.Name, (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        public static Lottery FindLottery(string name) => D.Lotteries.FirstOrDefault(l => !l.Closed && string.Equals(l.Name, (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        /// <summary>Casinos the player runs: their own, and those of companies where they sit on the board (Liberiania Companies).</summary>
        public static IEnumerable<Casino> OwnedBy(User u)
        {
            var companies = CompanyLink.All();
            return D.Casinos.Where(c => !c.Closed && (string.Equals(c.Owner, u.Name, StringComparison.OrdinalIgnoreCase) ||
                                                      CompanyLink.OnBoard(companies.FirstOrDefault(x => x.AccountId == c.AccountId), u.Name))).ToList();
        }
        public static bool IsOwner(Casino c, User u) => u != null && (u.IsAdmin || string.Equals(c.Owner, u.Name, StringComparison.OrdinalIgnoreCase) || CompanyLink.OnBoard(CompanyLink.ByAccount(c.AccountId), u.Name));
        /// <summary>The company that runs the casino (its account is the company's account), or null.</summary>
        public static CompanyLink.CompanyInfo CompanyOf(Casino c) => c == null ? null : CompanyLink.ByAccount(c.AccountId);
        public static string RunBy(Casino c) { var co = CompanyOf(c); return co != null ? "company " + co.Name : c?.Owner ?? "?"; }
        public static BankAccount Account(Casino c) { try { return BankAccountManager.Obj.GetBankAccount(c.AccountId); } catch { return null; } }
        public static Currency Cur(string name) => CurrencyManager.Currencies.FirstOrDefault(x => string.Equals(x.Name, (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        public static User UserByName(string name) { try { return UserManager.FindUserByName((name ?? "").Trim()); } catch { return null; } }
        public static double Balance(Casino c) { var a = Account(c); var cur = Cur(c.Currency); try { return a == null || cur == null ? 0 : a.GetCurrencyHoldingVal(cur); } catch { return 0; } }

        static void LogLine(Casino c, string text)
        {
            c.Log.Add(Now + " " + text); if (c.Log.Count > 80) c.Log.RemoveRange(0, c.Log.Count - 80);
            D.Ledger.Add(Now + " " + c.Name + ": " + text); if (D.Ledger.Count > 300) D.Ledger.RemoveRange(0, D.Ledger.Count - 300);
            CasinoPlugin.Note(c.Name + ": " + text);
            CasinoPlugin.MarkDirty();
        }

        // ---------- Eco laws
        /// <summary>Runs a casino action through Eco's laws. Returns null when allowed, otherwise the reason. An error in the law system never blocks play.</summary>
        static string Laws(User user, GameAction action)
        {
            if (!S.UseEcoLaws || action == null) return null;
            try
            {
                var r = action.TryPerform(user);
                return r == null || r.Success ? null : (r.Message.ToString() is string m && m.Length > 0 ? m : "A law does not allow this.");
            }
            catch (Exception e) { CasinoPlugin.Note("law check failed (" + action.GetType().Name + "): " + e.Message); return null; }
        }

        // ---------- money
        static User Manager(BankAccount account)
        {
            try { return UserManager.Users.FirstOrDefault(u => account.DualPermissions.ManagerSet.HasUser(u)); } catch { return null; }
        }

        /// <summary>An ordinary Eco transfer (laws on transfers apply). Returns null when paid, otherwise the reason.</summary>
        static string Pay(BankAccount from, BankAccount to, Currency cur, double amount, string why, User sender)
        {
            if (from == null || to == null || cur == null) return "account or currency not found";
            if (amount <= 0) return null;
            double before; try { before = from.GetCurrencyHoldingVal(cur); } catch { before = double.NaN; }
            if (!double.IsNaN(before) && before + 0.0001 < amount) return "not enough money in the account";
            string error = null;
            foreach (var who in new[] { sender, sender ?? Manager(from) })
            {
                try
                {
                    TransferData data = default;
                    data.Currency = cur; data.Amount = (float)amount; data.SourceAccount = from; data.TargetAccount = to;
                    data.Sender = who; data.SuperAccess = true; data.TransferDescription = Localizer.NotLocalizedStr(why);
                    var r = Transfers.TransferNow(who, data);
                    if (r.Success) return null;
                    return r.Message.ToString() is string m && m.Length > 0 ? m : "transfer refused";
                }
                catch (Exception e)
                {
                    error = e.Message;
                    // Did the money move before the error? Then it counts as paid; never pay twice.
                    try { if (!double.IsNaN(before) && before - from.GetCurrencyHoldingVal(cur) >= amount * 0.5) { CasinoPlugin.Note("transfer reported an error after paying (" + e.Message + ")"); return null; } } catch { }
                    if (who != null) break;
                }
            }
            return error ?? "transfer failed";
        }

        static BankAccount TaxAccount()
        {
            if (string.IsNullOrWhiteSpace(S.TaxAccountName)) return null;
            try
            {
                var a = BankAccountManager.Obj.Registrar.GetByName(S.TaxAccountName.Trim());
                return a is GovernmentBankAccount ? a : null;   // only a government account may receive tax
            }
            catch { return null; }
        }

        /// <summary>Pays gambling tax from the casino account to the government. Without a tax account the money stays in the casino, marked as tax.</summary>
        static void PayTax(Casino c, Currency cur, double amount, string why)
        {
            if (amount <= 0) return;
            c.TotalTax += amount;
            var to = TaxAccount();
            string err = to == null ? "no tax account set" : Pay(Account(c), to, cur, amount, "Gambling tax: " + why, null);
            if (err == null) { D.TaxPaidTotal += amount; LogLine(c, "paid " + Money(amount) + " gambling tax (" + why + ")"); return; }
            var p = D.PendingByCasino.FirstOrDefault(x => x.CasinoId == c.Id && string.Equals(x.Currency, cur.Name, StringComparison.OrdinalIgnoreCase));
            if (p == null) D.PendingByCasino.Add(p = new PendingTax { CasinoId = c.Id, Currency = cur.Name });
            p.Amount += amount;
            LogLine(c, "kept " + Money(amount) + " gambling tax aside (" + err + ")");
        }

        /// <summary>Pays tax that was kept aside, once a tax account exists.</summary>
        public static void PayPendingTax()
        {
            var to = TaxAccount();
            if (to == null) return;
            List<PendingTax> list;
            lock (CasinoPlugin.Lock) list = D.PendingByCasino.Where(p => p.Amount > 0).ToList();
            foreach (var p in list)
            {
                Casino c; Currency cur;
                lock (CasinoPlugin.Lock) { c = D.Casinos.FirstOrDefault(x => x.Id == p.CasinoId); cur = Cur(p.Currency); }
                if (c == null || cur == null) continue;
                double amount = Math.Min(p.Amount, Balance(c));
                if (amount <= 0) continue;
                var err = Pay(Account(c), to, cur, amount, "Gambling tax (kept aside)", null);
                lock (CasinoPlugin.Lock)
                {
                    if (err == null) { p.Amount -= amount; D.TaxPaidTotal += amount; LogLine(c, "paid " + Money(amount) + " gambling tax that was kept aside"); }
                    if (p.Amount <= 0.001) D.PendingByCasino.Remove(p);
                }
            }
        }

        static double SpentToday(string player) { D.Spent.TryGetValue(player + "|" + DateTime.Now.ToString("yyyy-MM-dd", Inv), out var v); return v; }
        static void AddSpent(string player, double amount)
        {
            var key = player + "|" + DateTime.Now.ToString("yyyy-MM-dd", Inv);
            D.Spent[key] = SpentToday(player) + amount;
            var today = DateTime.Now.ToString("yyyy-MM-dd", Inv);
            foreach (var k in D.Spent.Keys.Where(k => !k.EndsWith("|" + today)).ToList()) D.Spent.Remove(k);   // keep only today
        }

        // ---------- casinos
        /// <summary>Bank accounts the player manages and may use for a casino (no government accounts, none already used by another casino).</summary>
        public static List<BankAccount> UsableAccounts(User user)
        {
            var used = new HashSet<int>(D.Casinos.Where(c => !c.Closed).Select(c => c.AccountId));
            try
            {
                return BankAccountManager.Obj.Accounts.Where(a => a != null && !(a is GovernmentBankAccount) && !used.Contains(a.Id) &&
                        a.DualPermissions.ManagerSet.HasUser(user) && a != user.BankAccount).OrderBy(a => a.Name).ToList();
            }
            catch { return new List<BankAccount>(); }
        }

        public static int AccountIdByName(string name) => AccountByName(name)?.Id ?? 0;
        static BankAccount AccountByName(string name) { try { return BankAccountManager.Obj.Registrar.GetByName((name ?? "").Trim()); } catch { return null; } }

        /// <summary>Uses an existing account the player manages (for example a company account), or makes a new one when accountName is empty.</summary>
        public static string OpenCasino(User user, string name, string currencyName, string accountName = "")
        {
            var block = AccessBlocked(user); if (block != null) return block;
            name = (name ?? "").Trim();
            Currency cur;
            lock (CasinoPlugin.Lock)
            {
                if (name.Length < 3 || name.Length > 40) return "The name must be 3 to 40 characters long.";
                if (FindCasino(name) != null) return "That name is taken.";
                if (!user.IsAdmin && S.MaxCasinosPerPlayer > 0 && D.Casinos.Count(x => !x.Closed && string.Equals(x.Owner, user.Name, StringComparison.OrdinalIgnoreCase)) >= S.MaxCasinosPerPlayer) return "You already run the maximum number of casinos (" + S.MaxCasinosPerPlayer + ").";
                cur = string.IsNullOrWhiteSpace(currencyName) ? CurrencyManager.Currencies.FirstOrDefault(x => !x.IsPlayerCredit) : Cur(currencyName);
                if (cur == null) return "Unknown currency.";
            }
            var lawErr = Laws(user, new OpenCasino { Citizen = user, Currency = cur });
            if (lawErr != null) return "Not allowed: " + lawErr;
            BankAccount account = null;
            if (!string.IsNullOrWhiteSpace(accountName))
            {
                account = AccountByName(accountName);
                if (account == null) return "Bank account \"" + accountName + "\" not found.";
                lock (CasinoPlugin.Lock) if (!UsableAccounts(user).Contains(account) && !(user.IsAdmin && !(account is GovernmentBankAccount))) return "You can only use an account you manage, that is not your personal account, not a government account and not used by another casino.";
            }
            else try
            {
                var registrar = BankAccountManager.Obj.Registrar;
                var unique = registrar.GetUniqueName(name + " (casino)");
                BankAccountManager.CreateAccount(user, unique);
                account = registrar.GetByName(unique);
                if (account != null && !account.DualPermissions.ManagerSet.HasUser(user)) account.DualPermissions.ManagerSet.Add(user);
            }
            catch (Exception e) { return "Could not create the casino account: " + e.Message; }
            if (account == null) return "Could not create the casino account (do you already have the maximum number of bank accounts?).";
            lock (CasinoPlugin.Lock)
            {
                var c = new Casino { Id = D.NextId++, Name = name, Owner = user.Name, AccountId = account.Id, Currency = cur.Name, Created = Now };
                D.Casinos.Add(c);
                LogLine(c, "opened by " + user.Name);
            }
            CasinoPlugin.SaveData();
            return "Casino " + name + " is open with bank account \"" + account.Name + "\". Ticket money goes in and prizes are paid from it, so keep money in it. Next: start a lottery.";
        }

        /// <summary>Moves the casino to another account the owner manages. Only when nothing is waiting: no pot, no debts, no tax kept aside.</summary>
        /// <summary>Where the owner's share (profit) goes after each draw. Empty = keep it in the casino account.</summary>
        public static string SetProfitAccount(User user, Casino c, string accountName)
        {
            lock (CasinoPlugin.Lock)
            {
                if (c == null) return "Casino not found.";
                if (!IsOwner(c, user)) return "Only the owner can do this.";
                if (string.IsNullOrWhiteSpace(accountName)) { c.ProfitAccountId = 0; LogLine(c, "profit stays in the casino account"); }
                else
                {
                    var a = AccountByName(accountName);
                    if (a == null) return "Bank account not found.";
                    bool mine = a == user.BankAccount; try { mine = mine || a.DualPermissions.ManagerSet.HasUser(user); } catch { }
                    if (!mine || a is GovernmentBankAccount) return "Choose your own account or an account you manage (not a government account).";
                    c.ProfitAccountId = a.Id;
                    LogLine(c, "profit now goes to " + a.Name);
                }
            }
            CasinoPlugin.SaveData();
            return c.ProfitAccountId == 0 ? "Your share stays in the casino account." : "After each draw your share is paid to \"" + accountName.Trim() + "\".";
        }

        public static string ProfitAccountName(Casino c) { if (c.ProfitAccountId == 0) return ""; try { return BankAccountManager.Obj.GetBankAccount(c.ProfitAccountId)?.Name ?? ""; } catch { return ""; } }

        /// <summary>Pays the owner's share of a draw to the profit account, but only what the casino can spare: running pots, debts and tax kept aside stay.</summary>
        static void PayProfit(Casino c, Currency cur, double share, string why)
        {
            if (c.ProfitAccountId == 0 || share <= 0) return;
            BankAccount to; try { to = BankAccountManager.Obj.GetBankAccount(c.ProfitAccountId); } catch { to = null; }
            double spare;
            lock (CasinoPlugin.Lock)
            {
                if (c.Owed.Count > 0) return;
                double reserve = D.Lotteries.Where(x => x.CasinoId == c.Id && !x.Closed).Sum(x => x.Pot) + D.PendingByCasino.Where(p => p.CasinoId == c.Id).Sum(p => p.Amount);
                spare = Math.Round(Math.Min(share, Balance(c) - reserve), 2);
            }
            if (to == null || spare <= 0) return;
            var err = Pay(Account(c), to, cur, spare, "Owner's share: " + why, null);
            lock (CasinoPlugin.Lock)
            {
                if (err == null) { c.TotalProfit += spare; LogLine(c, "paid " + Money(spare) + " owner's share to " + to.Name); }
                else LogLine(c, "owner's share stays in the casino account (" + err + ")");
            }
        }

        public static string ChangeAccount(User user, Casino c, string accountName)
        {
            lock (CasinoPlugin.Lock)
            {
                if (c == null) return "Casino not found.";
                if (!IsOwner(c, user)) return "Only the owner can change the account.";
                if (D.Lotteries.Any(l => l.CasinoId == c.Id && !l.Closed && l.Pot > 0)) return "A lottery of this casino still holds money. Change the account after the draw, or close the lottery.";
                if (c.Owed.Count > 0 || D.PendingByCasino.Any(p => p.CasinoId == c.Id && p.Amount > 0)) return "The casino still owes prizes or tax. Pay those first.";
                var a = AccountByName(accountName);
                if (a == null) return "Bank account not found.";
                if (!UsableAccounts(user).Contains(a)) return "You can only use an account you manage, that is not your personal account, not a government account and not used by another casino.";
                c.AccountId = a.Id;
                LogLine(c, "now uses bank account " + a.Name);
            }
            CasinoPlugin.SaveData();
            return "The casino now uses \"" + accountName + "\". Move money for prizes into it yourself.";
        }

        public static string CloseCasino(User user, Casino c)
        {
            lock (CasinoPlugin.Lock)
            {
                if (c == null) return "Casino not found.";
                if (!IsOwner(c, user)) return "Only the owner can close the casino.";
                if (D.Lotteries.Any(l => l.CasinoId == c.Id && !l.Closed && l.Tickets.Values.Sum() > 0)) return "A lottery of this casino has tickets sold. Draw it or close it first (closing refunds the tickets).";
                if (c.Owed.Count > 0) return "The casino still owes prizes. Pay them first.";
                foreach (var l in D.Lotteries.Where(l => l.CasinoId == c.Id)) l.Closed = true;
                c.Closed = true;
                LogLine(c, "closed by " + user.Name);
            }
            CasinoPlugin.SaveData();
            return "Casino closed. Its bank account stays as a normal account.";
        }

        // ---------- lotteries
        public static string CheckLottery(double price, double cut, LotterySchedule when, List<double> split)
        {
            if (price < S.MinTicketPrice || price > S.MaxTicketPrice) return "Ticket price must be " + Money(S.MinTicketPrice) + " to " + Money(S.MaxTicketPrice) + ".";
            if (cut < 0 || cut > S.MaxCasinoCutPercent) return "The owner's share must be 0 to " + Money(S.MaxCasinoCutPercent) + "%.";
            if (when == null) return "When is the draw?";
            if (when.Fixed)
            {
                if (DrawSchedule.ParseTime(when.AtTime) == null) return "Draw time: write it like 20:00.";
                if (DrawSchedule.ParseDays(when.Days) == null) return "Draw days: write for example daily, sat, or mon,thu.";
            }
            else if (when.Hours < S.MinDrawHours || when.Hours > S.MaxDrawHours) return "Time between draws must be " + Money(S.MinDrawHours) + " to " + Money(S.MaxDrawHours) + " hours.";
            var e = LotteryRules.CheckSplit(split); if (e != null) return "Prizes: " + e + ".";
            return null;
        }

        /// <summary>Next draw after now, as UTC "o" text.</summary>
        public static string NextDraw(LotterySchedule when)
        {
            if (when.Fixed)
            {
                var t = DrawSchedule.NextAt(DateTime.Now, DrawSchedule.ParseTime(when.AtTime) ?? 20 * 60, DrawSchedule.ParseDays(when.Days));
                return t.ToUniversalTime().ToString("o", Inv);
            }
            return DateTime.UtcNow.AddHours(when.Hours).ToString("o", Inv);
        }

        static void Apply(Lottery l, LotterySchedule when) { l.DrawHours = when.Hours; l.DrawAt = when.Fixed ? when.AtTime.Trim() : ""; l.DrawDays = when.Fixed ? (when.Days ?? "").Trim() : ""; l.NextDrawUtc = NextDraw(when); }

        public static string StartLottery(User user, Casino c, string name, double price, double cut, LotterySchedule when, List<double> split)
        {
            var block = AccessBlocked(user); if (block != null) return block;
            lock (CasinoPlugin.Lock)
            {
                if (c == null) return "Casino not found.";
                if (!IsOwner(c, user)) return "Only the casino owner can start a lottery.";
                name = (name ?? "").Trim();
                if (name.Length < 3 || name.Length > 40) return "The name must be 3 to 40 characters long.";
                if (FindLottery(name) != null) return "That name is taken.";
                var err = CheckLottery(price, cut, when, split); if (err != null) return err;
                var l = new Lottery { Id = D.NextId++, CasinoId = c.Id, Name = name, TicketPrice = price, CasinoCutPercent = cut, Split = split.ToList() };
                Apply(l, when);
                D.Lotteries.Add(l);
                LogLine(c, "started lottery " + name + ": ticket " + Money(price) + ", owner's share " + Money(cut) + "%, draw " + when.Describe() + ", prizes " + string.Join("/", split.Select(Money)) + "%");
            }
            CasinoPlugin.SaveData();
            return "Lottery " + name + " started. First draw " + DrawTimeText(FindLottery(name)) + ". Tip: stand next to a sign of yours and add it as a booth; it shows the jackpot and players buy tickets there.";
        }

        /// <summary>Changes take effect from the next round, so nobody buys a ticket under one rule and is drawn under another.</summary>
        public static string ChangeLottery(User user, Lottery l, double price, double cut, LotterySchedule when, List<double> split)
        {
            lock (CasinoPlugin.Lock)
            {
                var c = l == null ? null : CasinoById(l.CasinoId);
                if (c == null) return "Lottery not found.";
                if (!IsOwner(c, user)) return "Only the casino owner can change the lottery.";
                if (l.Tickets.Values.Sum() > 0) return "Tickets have been sold for this round. Change it after the draw.";
                var err = CheckLottery(price, cut, when, split); if (err != null) return err;
                l.TicketPrice = price; l.CasinoCutPercent = cut; l.Split = split.ToList(); Apply(l, when);
                LogLine(c, "changed lottery " + l.Name + ": draw " + when.Describe());
            }
            return "Lottery changed.";
        }

        public static string CloseLottery(User user, Lottery l)
        {
            Casino c;
            Dictionary<string, int> refund;
            lock (CasinoPlugin.Lock)
            {
                c = l == null ? null : CasinoById(l.CasinoId);
                if (c == null) return "Lottery not found.";
                if (!IsOwner(c, user)) return "Only the casino owner can close the lottery.";
                refund = new Dictionary<string, int>(l.Tickets);
                l.Closed = true;
            }
            var cur = Cur(c.Currency); var from = Account(c); var lines = new List<string>();
            foreach (var t in refund.Where(t => t.Value > 0))
            {
                var u = UserByName(t.Key);
                var err = u == null ? "player not found" : Pay(from, u.BankAccount, cur, t.Value * l.TicketPrice, "Refund lottery " + l.Name, null);
                lock (CasinoPlugin.Lock)
                {
                    if (err != null) { c.Owed.Add(new OwedPrize { Player = t.Key, Amount = t.Value * l.TicketPrice, Why = "refund " + l.Name }); lines.Add(t.Key + ": owed (" + err + ")"); }
                    else lines.Add(t.Key + ": refunded " + Money(t.Value * l.TicketPrice));
                }
            }
            lock (CasinoPlugin.Lock) { if (c.Owed.Count > 0) c.Suspended = "owes refunds"; LogLine(c, "closed lottery " + l.Name + (lines.Count > 0 ? "; " + string.Join("; ", lines) : "")); }
            CasinoPlugin.SaveData();
            return "Lottery closed." + (lines.Count > 0 ? " " + string.Join(" ", lines) : "");
        }

        public static string BuyTickets(User user, Lottery l, int count)
        {
            var block = AccessBlocked(user); if (block != null) return block;
            Casino c; double cost; Currency cur;
            lock (CasinoPlugin.Lock)
            {
                c = l == null || l.Closed ? null : CasinoById(l.CasinoId);
                if (c == null) return "Lottery not found.";
                if (!string.IsNullOrEmpty(c.Suspended)) return "This casino may not sell tickets now: " + c.Suspended + ".";
                if (count < 1) return "Buy at least one ticket.";
                l.Tickets.TryGetValue(user.Name, out var mine);
                if (S.MaxTicketsPerPlayerPerRound > 0 && mine + count > S.MaxTicketsPerPlayerPerRound) return "At most " + S.MaxTicketsPerPlayerPerRound + " tickets per player per round (you have " + mine + ").";
                if (!AtBooth(user, l)) return "Buy tickets at one of the lottery's booths (within " + Money(S.BoothDistance) + " m of its sign).";
                cost = Math.Round(count * l.TicketPrice, 2);
                if (S.MaxSpendPerPlayerPerDay > 0 && SpentToday(user.Name) + cost > S.MaxSpendPerPlayerPerDay) return "That is more than the daily limit for gambling (" + Money(S.MaxSpendPerPlayerPerDay) + "; spent today " + Money(SpentToday(user.Name)) + ").";
                cur = Cur(c.Currency);
                if (cur == null) return "The casino's currency no longer exists.";
            }
            double have; try { have = user.BankAccount.GetCurrencyHoldingVal(cur); } catch { have = 0; }
            if (have + 0.0001 < cost) return "You need " + Money(cost) + " " + cur.Name + " in your own account.";
            var lawErr = Laws(user, new BuyLotteryTickets { Citizen = user, CasinoAccount = Account(c), Currency = cur, Tickets = count, CurrencyAmount = (float)cost });
            if (lawErr != null) return "Not allowed: " + lawErr;
            var payErr = Pay(user.BankAccount, Account(c), cur, cost, "Lottery " + l.Name + ": " + count + " ticket(s)", user);
            if (payErr != null) return "Payment failed: " + payErr;
            lock (CasinoPlugin.Lock)
            {
                l.Tickets.TryGetValue(user.Name, out var mine);
                l.Tickets[user.Name] = mine + count;
                l.Pot += cost; l.RoundSales += cost; c.TotalStakes += cost;
                AddSpent(user.Name, cost);
                LogLine(c, user.Name + " bought " + count + " ticket(s) for " + l.Name + " (" + Money(cost) + ")");
            }
            CasinoPlugin.SaveData();
            int total; lock (CasinoPlugin.Lock) total = l.Tickets.Values.Sum();
            return "You bought " + count + " ticket(s) for " + Money(cost) + " " + cur.Name + ". You have " + l.Tickets[user.Name] + " of " + total + " tickets. Draw " + DrawTimeText(l) + ".";
        }

        public static bool IsDue(Lottery l) => DateTime.TryParse(l.NextDrawUtc, Inv, DateTimeStyles.RoundtripKind, out var t) && DateTime.UtcNow >= t;

        public static string DrawTimeText(Lottery l)
        {
            if (l == null || !DateTime.TryParse(l.NextDrawUtc, Inv, DateTimeStyles.RoundtripKind, out var t)) return "(unknown)";
            var left = t - DateTime.UtcNow;
            string rel = left.TotalMinutes < 1 ? "any moment" : left.TotalHours < 1 ? "in " + (int)left.TotalMinutes + " min" : left.TotalHours < 48 ? "in " + (int)left.TotalHours + " h " + left.Minutes + " min" : "in " + (int)left.TotalDays + " days";
            return t.ToLocalTime().ToString("dd-MM HH:mm", Inv) + " (" + rel + ")";
        }

        /// <summary>The draw. Pays the winners minus gambling tax, then the casino's tax. A prize the casino cannot pay is recorded as a debt and the casino stops selling tickets.</summary>
        public static string Draw(Lottery l)
        {
            Casino c; LotteryDraw d; double sales; int round; Currency cur;
            lock (CasinoPlugin.Lock)
            {
                c = l == null || l.Closed ? null : CasinoById(l.CasinoId);
                if (c == null) return "Lottery not found.";
                cur = Cur(c.Currency);
                round = l.Round;
                if (l.Tickets.Values.Sum() <= 0)
                {
                    // nobody played: same pot, next draw later
                    l.NextDrawUtc = NextDraw(LotterySchedule.Of(l));
                    CasinoPlugin.MarkDirty();
                    return "No tickets this round; the draw moves to " + DrawTimeText(l) + ".";
                }
                d = LotteryRules.Draw(l.Tickets, l.Pot, l.CasinoCutPercent, l.Split, Rng, l.RoundSales);
                sales = l.RoundSales;
                // the round is closed before any money moves, so a second draw can never pay the same round twice
                l.Round++; l.Pot = d.RollOver; l.RoundSales = 0; l.Tickets.Clear();
                l.NextDrawUtc = NextDraw(LotterySchedule.Of(l));
                CasinoPlugin.MarkDirty();
            }
            CasinoPlugin.SaveData();

            var lines = new List<string>();
            double prizesPaid = 0;
            foreach (var w in d.Winners)
            {
                var tax = GamblingTax.For(S.TaxRules, "lottery", 0, w.Prize, 0);
                double net = Math.Round(w.Prize - tax.FromWinner, 2);
                var u = UserByName(w.Player);
                string err = u == null ? "player not found" : Pay(Account(c), u.BankAccount, cur, net, "Lottery " + l.Name + " round " + round + ": prize " + w.Place, null);
                lock (CasinoPlugin.Lock)
                {
                    if (err == null) { c.TotalPrizes += w.Prize; prizesPaid += w.Prize; lines.Add("#" + w.Place + " " + w.Player + " wins " + Money(net) + (tax.FromWinner > 0 ? " (" + Money(w.Prize) + " minus " + Money(tax.FromWinner) + " gambling tax)" : "")); }
                    else { c.Owed.Add(new OwedPrize { Player = w.Player, Amount = net, Why = l.Name + " round " + round }); c.Suspended = "owes prizes"; lines.Add("#" + w.Place + " " + w.Player + " wins " + Money(net) + ", NOT PAID YET (" + err + ")"); }
                }
                if (err == null)
                {
                    lock (CasinoPlugin.Lock) PayTax(c, cur, tax.FromWinner, "prize " + w.Player + ", " + l.Name);
                    if (u != null) Laws(u, new WinGamblingPrize { Citizen = u, CasinoAccount = Account(c), Currency = cur, Prize = (float)w.Prize });
                }
            }
            // towns tax the casino with a law on the action "Casino Lottery Result"
            var ownerUser = UserByName(c.Owner);
            if (ownerUser != null) Laws(ownerUser, new CasinoLotteryResult { Citizen = ownerUser, CasinoAccount = Account(c), Currency = cur, Stakes = (float)sales, Prizes = (float)prizesPaid, CasinoKeeps = (float)d.CasinoCut });
            // the server's own tax (off by default): on the stakes of this round and on what the casino keeps
            var casinoTax = GamblingTax.For(S.TaxRules, "lottery", sales, 0, d.CasinoCut);
            lock (CasinoPlugin.Lock)
            {
                PayTax(c, cur, casinoTax.FromCasino, l.Name + " round " + round);
            }
            PayProfit(c, cur, d.CasinoCut - casinoTax.FromCasino, l.Name + " round " + round);
            lock (CasinoPlugin.Lock)
            {
                string text = Now + " round " + round + ": " + d.Winners.Count + " winner(s), pot " + Money(d.Pot) + ", owner's share " + Money(d.CasinoCut) + (d.RollOver > 0 ? ", rollover " + Money(d.RollOver) : "") + ". " + string.Join("; ", lines);
                l.History.Add(text); if (l.History.Count > 10) l.History.RemoveRange(0, l.History.Count - 10);
                LogLine(c, "draw " + l.Name + ": " + text);
            }
            CasinoPlugin.SaveData();
            Announce("🎟️ Lottery " + l.Name + " (" + c.Name + "), round " + round + ": " + string.Join("; ", lines) + ".");
            return "Drawn. " + string.Join(" ", lines);
        }

        /// <summary>Pays prizes the casino still owes, as far as its money reaches. Lifts the suspension when everything is paid.</summary>
        public static string PayOwed(User user, Casino c)
        {
            List<OwedPrize> owed;
            lock (CasinoPlugin.Lock)
            {
                if (c == null) return "Casino not found.";
                if (!IsOwner(c, user)) return "Only the owner can do this.";
                owed = c.Owed.ToList();
            }
            var cur = Cur(c.Currency); var lines = new List<string>();
            foreach (var o in owed)
            {
                var u = UserByName(o.Player);
                var err = u == null ? "player not found" : Pay(Account(c), u.BankAccount, cur, o.Amount, "Owed: " + o.Why, null);
                lock (CasinoPlugin.Lock) { if (err == null) { c.Owed.Remove(o); lines.Add(o.Player + " paid " + Money(o.Amount)); } else lines.Add(o.Player + ": " + err); }
            }
            lock (CasinoPlugin.Lock) { if (c.Owed.Count == 0) c.Suspended = ""; LogLine(c, "paid owed prizes: " + string.Join("; ", lines)); }
            CasinoPlugin.SaveData();
            return lines.Count == 0 ? "Nothing owed." : string.Join(" ", lines) + (c.Owed.Count == 0 ? " The casino may sell tickets again." : "");
        }

        static void Announce(string text)
        {
            try { foreach (var u in UserManager.Users.Where(x => x != null && x.IsOnline)) u.Player?.MsgLocStr(text); } catch { }
        }

        // ---------- booths: a sign of the owner, near which tickets are sold and which shows the jackpot
        static WorldObject NearestSign(User user, double max)
        {
            WorldObject best = null; double bestDist = max;
            try
            {
                foreach (var wo in ServiceHolder<IWorldObjectManager>.Obj.All)
                {
                    if (wo == null || wo.IsDestroyed || wo.GetComponent<CustomTextComponent>() == null) continue;
                    double dd = System.Numerics.Vector3.Distance(wo.Position, user.Position);
                    if (dd < bestDist) { bestDist = dd; best = wo; }
                }
            }
            catch { }
            return best;
        }

        static WorldObject FindObject(string id)
        {
            try { return ServiceHolder<IWorldObjectManager>.Obj.All.FirstOrDefault(o => o != null && o.ObjectID.ToString() == id); } catch { return null; }
        }

        public static string AddBooth(User user, Lottery l)
        {
            var wo = NearestSign(user, 8);
            lock (CasinoPlugin.Lock)
            {
                var c = l == null ? null : CasinoById(l.CasinoId);
                if (c == null) return "Lottery not found.";
                if (!IsOwner(c, user)) return "Only the casino owner can add booths.";
                if (wo == null) return "Stand within 8 m of a sign with a text field (any sign you can write on).";
                if (!user.IsAdmin && !(wo.Owners?.ContainsUser(user) ?? false)) return "That sign is not yours.";
                var id = wo.ObjectID.ToString();
                if (D.Lotteries.Any(x => !x.Closed && x.Booths.Contains(id))) return "That sign is already a booth.";
                l.Booths.Add(id);
                LogLine(c, "booth added for " + l.Name);
            }
            RefreshBooths();
            CasinoPlugin.SaveData();
            return "This sign is now a booth of " + l.Name + ". It shows the jackpot and the next draw, and players buy tickets here.";
        }

        public static bool AtBooth(User user, Lottery l)
        {
            if (S.BoothDistance <= 0 || l.Booths.Count == 0) return true;
            foreach (var id in l.Booths)
            {
                var wo = FindObject(id);
                if (wo != null && !wo.IsDestroyed && System.Numerics.Vector3.Distance(wo.Position, user.Position) <= S.BoothDistance) return true;
            }
            return false;
        }

        /// <summary>The lottery whose booth is nearest to the player (within the booth distance), if any.</summary>
        public static Lottery LotteryHere(User user)
        {
            lock (CasinoPlugin.Lock)
                foreach (var l in D.Lotteries.Where(x => !x.Closed && x.Booths.Count > 0))
                    if (AtBooth(user, l)) return l;
            return null;
        }

        public static void RefreshBooths()
        {
            List<Lottery> list;
            lock (CasinoPlugin.Lock) list = D.Lotteries.Where(l => !l.Closed && l.Booths.Count > 0).ToList();
            if (list.Count == 0) return;
            var ids = new HashSet<string>(list.SelectMany(l => l.Booths));
            var found = new Dictionary<string, WorldObject>();
            try { foreach (var o in ServiceHolder<IWorldObjectManager>.Obj.All) if (o != null && ids.Contains(o.ObjectID.ToString())) found[o.ObjectID.ToString()] = o; } catch { }
            foreach (var l in list)
                foreach (var id in l.Booths.ToList())
                {
                    try
                    {
                        found.TryGetValue(id, out var wo);
                        var text = wo?.GetComponent<CustomTextComponent>();
                        if (text?.TextData == null) continue;
                        string s = BoothText(l);
                        if (text.TextData.Text != s) { text.TextData.Text = s; wo.SetDirty(); }
                    }
                    catch { }
                }
        }

        static string BoothText(Lottery l)
        {
            var c = CasinoById(l.CasinoId);
            int tickets = l.Tickets.Values.Sum();
            return l.Name + "\nJackpot: " + Money(Prizes(l)) + " " + (c?.Currency ?? "") +
                   "\nTicket: " + Money(l.TicketPrice) + " · sold: " + tickets + "\nDraw: " + DrawTimeText(l) + "\nType /casinos here";
        }

        // ---------- texts
        public static double Prizes(Lottery l) => Math.Max(0, l.Pot - Math.Min(l.Pot, l.RoundSales) * l.CasinoCutPercent / 100.0);

        public static string LotteryInfo(Lottery l, User viewer)
        {
            lock (CasinoPlugin.Lock)
            {
                var c = CasinoById(l.CasinoId);
                int total = l.Tickets.Values.Sum(); l.Tickets.TryGetValue(viewer?.Name ?? "", out var mine);
                var sb = new StringBuilder();
                sb.AppendLine("<b>" + l.Name + "</b> (casino " + (c?.Name ?? "?") + ", run by " + RunBy(c) + ")");
                sb.AppendLine("Round " + l.Round + ". Pot " + Money(l.Pot) + " " + c?.Currency + "; the owner keeps " + Money(l.CasinoCutPercent) + "% of this round's tickets, so the prizes are " + Money(Prizes(l)) + ".");
                sb.AppendLine("Prizes: " + string.Join(", ", l.Split.Select((s, i) => "#" + (i + 1) + " " + Money(s) + "%")) + ". One prize per player.");
                sb.AppendLine("Ticket " + Money(l.TicketPrice) + ". Sold this round: " + total + ". Yours: " + mine + (total > 0 && mine > 0 ? " (" + Money(100.0 * mine / total) + "% chance for the first prize)" : "") + ".");
                sb.AppendLine("Draw " + LotterySchedule.Of(l).Describe() + ". Next draw: " + DrawTimeText(l) + ".");
                if (!string.IsNullOrEmpty(c?.Suspended)) sb.AppendLine("<color=red>This casino may not sell tickets now: " + c.Suspended + ".</color>");
                var taxes = S.TaxRules.Where(r => r.Covers("lottery")).ToList();
                sb.AppendLine(); sb.AppendLine("Gambling tax is set by your town's laws (Eco laws on the actions in category Casino).");
                foreach (var r in taxes) sb.AppendLine("• Server: " + r.Describe(c?.Currency ?? ""));
                if (l.History.Count > 0) { sb.AppendLine(); sb.AppendLine("Last draw: " + l.History.Last()); }
                return sb.ToString();
            }
        }

        public static string CasinoBooks(Casino c)
        {
            lock (CasinoPlugin.Lock)
            {
                var sb = new StringBuilder();
                sb.AppendLine("<b>" + c.Name + "</b>, run by " + RunBy(c) + (CompanyOf(c) != null ? " (its board runs the casino; opened by " + c.Owner + ")" : "") + ", opened " + c.Created + ". Account balance " + Money(Balance(c)) + " " + c.Currency + ".");
                sb.AppendLine("Stakes in " + Money(c.TotalStakes) + ", prizes out " + Money(c.TotalPrizes) + ", gambling tax " + Money(c.TotalTax) + ".");
                var pa = ProfitAccountName(c);
                sb.AppendLine("Owner's profit: " + Money(c.TotalProfit) + " paid out. " + (pa == "" ? "Your share stays in the casino account (choose 💸 to have it paid to you)." : "Your share goes to \"" + pa + "\" after each draw."));
                var pending = D.PendingByCasino.Where(p => p.CasinoId == c.Id).Sum(p => p.Amount);
                if (pending > 0) sb.AppendLine("Tax kept aside (no tax account set yet): " + Money(pending) + ". Keep it in the account.");
                double reserve = D.Lotteries.Where(l => l.CasinoId == c.Id && !l.Closed).Sum(l => l.Pot);
                sb.AppendLine("Money that belongs to running lotteries: " + Money(reserve) + (Balance(c) + 0.001 < reserve + pending ? " <color=red>(the account holds less: prizes may not be paid)</color>" : "") + ".");
                if (c.Owed.Count > 0) sb.AppendLine("<color=red>Owed: " + string.Join(", ", c.Owed.Select(o => o.Player + " " + Money(o.Amount))) + "</color>");
                sb.AppendLine(); sb.AppendLine("Latest:");
                foreach (var line in c.Log.AsEnumerable().Reverse().Take(15)) sb.AppendLine(line);
                return sb.ToString();
            }
        }

        public static string TaxText()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Gambling tax and casino laws</b>");
            sb.AppendLine("Your town decides, with ordinary Eco laws (Civics → Laws), on these actions in category Casino:");
            sb.AppendLine("• Open Casino: forbid casinos, or allow them only with a title (a casino licence).");
            sb.AppendLine("• Buy Lottery Tickets (Tickets, CurrencyAmount): forbid gambling, or tax every ticket.");
            sb.AppendLine("• Win Gambling Prize (Prize): tax prizes, for example 20% of every prize above 100.");
            sb.AppendLine("• Casino Lottery Result (Stakes, Prizes, CasinoKeeps): tax the owner's share after each draw.");
            sb.AppendLine("Tax from a law goes into the government account the law names, like every other tax in Eco.");
            var rules = S.TaxRules.Where(r => r.Enabled).ToList();
            if (rules.Count > 0)
            {
                sb.AppendLine(); sb.AppendLine("On top of that, a server-wide gambling tax:");
                foreach (var r in rules) sb.AppendLine("• " + r.Describe(""));
                var to = TaxAccount();
                sb.AppendLine(to != null ? "Paid into: " + to.Name + "." : "No account set for it yet: it is kept aside in each casino and paid later.");
            }
            return sb.ToString();
        }

        /// <summary>"24" = every 24 hours; "20:00" = every day at 20:00; "sat 20:00" or "mon,thu 19:30" = on those days.</summary>
        public static LotterySchedule ParseWhen(string text)
        {
            var t = (text ?? "").Trim();
            if (t.Contains(":"))
            {
                int sp = t.LastIndexOf(' ');
                string time = sp < 0 ? t : t.Substring(sp + 1), days = sp < 0 ? "" : t.Substring(0, sp);
                return new LotterySchedule { AtTime = time, Days = days };
            }
            return double.TryParse(t, NumberStyles.Float, Inv, out var h) ? new LotterySchedule { Hours = h } : null;
        }

        public static List<double> ParseSplit(string text)
        {
            var list = new List<double>();
            foreach (var part in (text ?? "").Split(new[] { ',', '/', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries))
                if (double.TryParse(part.Trim().TrimEnd('%'), NumberStyles.Float, Inv, out var v)) list.Add(v); else return null;
            return list;
        }
    }
}
