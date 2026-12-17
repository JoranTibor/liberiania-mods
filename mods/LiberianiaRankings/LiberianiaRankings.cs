// Liberiania Rankings 1.3.0 — live ranking boards, /rank commands, period winners and an optional prize pot.
// Server-side only (UserCode). Made for Liberiania by cowork (Claude) for JT, 12-11-2026.
// Idea inspired by "Leaderboards" by risewulf (mod.io); no code taken from it.
//
// How it works
// - A counter listener (game actions) keeps per-period totals; a scan every few minutes reads standings
//   (house value, culture, skills, money, land, power, paintings ...).
// - A "ranking board" is any vanilla sign with a text field (e.g. a Huge Steel Sign). Stand next to your sign and type
//   /rank board <category>, <week|month|alltime>, <total|rise>, <1-10>. The sign then updates itself every minute.
// - Prize pot: /rank pot <account name>, <currency>, <1st 2nd 3rd ...>. Payout only when the admin switch
//   PrizesEnabled is on (Configs/LiberianiaRankings.eco). Money only moves from that pot; nothing is ever minted.
// 1.1.0 (12-11-2026, feedback #bugs-and-balance): top N/places fixed, play time per week = hours played that week,
//   house value = owned houses only (not rented), personal boards (/rank board me), property boards (/rank board property),
//   property lists (propertypower, propertyvalue), category descriptions, "counting since" on every board.
// 1.2.0 (18-11-2026, wish owner #bugs-and-balance 12-11): new mode "low" = lowest first (e.g. least reputation):
//   /rank top reputation, alltime, low  or the shortcut category leastreputation. Low lists skip zero values and never get
//   week/month winners or prizes.
// 1.3.0 (08-12-2026, owner): PlaytimeCorrections setting ("name=hours; name=hours") for accounts whose Eco play time
//   (User.TotalPlayTime) is broken; the correction also shifts that player's week/month base, so the rise lists stay right.
// Settings: Configs/LiberianiaRankings.eco. Data: Configs/LiberianiaRankingsData.eco. Export: Configs/LiberianiaRankings/latest.json
namespace Liberiania.Rankings
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Culture.CultureItems;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Property;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Gameplay.Systems.Messaging.Notifications;
    using Eco.Shared.Localization;
    using Eco.Shared.Services;
    using Eco.Shared.Items;

    // ---------------------------------------------------------------- settings (admin)
    public class RankingsSettings
    {
        public bool PrizesEnabled { get; set; } = false;          // master switch: no payouts until the test period is over
        public bool AnnounceWinners { get; set; } = true;         // chat message at the end of each period
        public int ScanMinutes { get; set; } = 5;                 // standings scan (house value, money, land, power ...)
        public int BoardRefreshSeconds { get; set; } = 60;
        public int MaxBoardsPerPlayer { get; set; } = 5;          // admins: unlimited
        public double MinPlayHoursForPrize { get; set; } = 2;     // play time in that period to be eligible for a prize
        public bool OnePrizePerPlayerPerPeriod { get; set; } = true;
        public string MainCurrency { get; set; } = "";            // empty = first currency that is not a personal credit
        public string AllroundCategories { get; set; } = "house,culture,skills,playtime,revenue,helper,reputation,land";
        public string DisabledCategories { get; set; } = "";      // comma separated keys
        public bool FinesAreFlatTaxes { get; set; } = true;       // PayTax without a tax rate counts as a fine (test!)
        public bool ExportJson { get; set; } = true;
        public bool BoardRichText { get; set; } = true;            // false = plain text on the signs (if tags show up literally)
        public string PlaytimeCorrections { get; set; } = "";      // "Name=-68000; Other=-10": hours added to Eco's play time (negative = subtract)
    }

    // ---------------------------------------------------------------- data
    public class RankBoard
    {
        public string ObjectId { get; set; } = "";
        public string Category { get; set; } = "total";
        public string Period { get; set; } = "week";   // week | month | alltime
        public string Mode { get; set; } = "total";    // total | rise
        public int Top { get; set; } = 5;
        public bool IncludeGov { get; set; } = false;
        public int OwnerId { get; set; }
        public string OwnerName { get; set; } = "";
        public int PotAccountId { get; set; }
        public string PotAccountName { get; set; } = "";
        public string PotCurrency { get; set; } = "";
        public string Prizes { get; set; } = "";       // "100 50 25"
        public string Location { get; set; } = "";
        public int PersonalUserId { get; set; }          // >0: personal board of this player (/rank board me)
        public string PersonalName { get; set; } = "";
        public bool PropertyBoard { get; set; }          // board shows the property (deed) it stands on
    }

    public class RankEntity
    {
        public string Name { get; set; } = "";
        public bool Gov { get; set; }
        public bool OptOut { get; set; }
        public bool IsDeed { get; set; }
        public Dictionary<string, double> Now { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> All { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> Week { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> PrevWeek { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> Month { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> PrevMonth { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> WeekBase { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> MonthBase { get; set; } = new Dictionary<string, double>();
    }

    public class RankingsData
    {
        public int WeekKey { get; set; }
        public string StartedAt { get; set; } = "";   // yyyy-MM-dd: first day this mod counted
        public int Schema { get; set; }
        public int MonthKey { get; set; }
        public List<RankBoard> Boards { get; set; } = new List<RankBoard>();
        public Dictionary<string, RankEntity> Entities { get; set; } = new Dictionary<string, RankEntity>();
        public List<string> History { get; set; } = new List<string>();
        public Dictionary<string, double> PlaytimeCorrectionApplied { get; set; } = new Dictionary<string, double>();
    }

    public enum CatKind { Counter, Standing, Allround }

    public class RankCategory
    {
        public string Key; public string Title; public string Unit; public CatKind Kind; public bool GovCapable; public string[] Aliases;
        public string Description = "";
        public bool PeriodIsGrowth;   // standing that only grows (play time): "this week" means growth this week
        public bool Deeds;            // ranks properties instead of players
        public string LowTitle = "";  // 1.2.0: title of the lowest-first list
        public RankCategory(string key, string title, CatKind kind, string unit, bool gov, params string[] aliases)
        { Key = key; Title = title; Kind = kind; Unit = unit; GovCapable = gov; Aliases = aliases; }
        public RankCategory Desc(string d) { Description = d; return this; }
        public RankCategory Growth() { PeriodIsGrowth = true; return this; }
        public RankCategory ForDeeds() { Deeds = true; return this; }
        public RankCategory Low(string t) { LowTitle = t; return this; }
        public string TitleFor(string mode) => mode == "low" ? (LowTitle != "" ? LowTitle : Title + " (lowest first)") : Title;
    }

    public class RankRow { public int Place; public string Key; public string Name; public double Value; public bool Gov; }

    // ---------------------------------------------------------------- mod registration
    public class LiberianiaRankingsMod : IModInit
    {
        public static ModRegistration Register() => new ModRegistration
        {
            ModName = "LiberianiaRankings",
            ModDisplayName = "Liberiania Rankings",
            ModDescription = "Live ranking boards on vanilla signs, /rank commands, weekly and monthly winners and an optional prize pot.",
        };
    }

    // ---------------------------------------------------------------- plugin
    public class RankingsPlugin : IModKitPlugin, IInitializablePlugin, IGameActionAware
    {
        public const string SettingsName = "LiberianiaRankings";
        public const string DataName = "LiberianiaRankingsData";
        public static RankingsPlugin Obj { get; private set; }
        public static readonly object Lock = new object();

        public static readonly List<RankCategory> Categories = new List<RankCategory>
        {
            new RankCategory("total",      "All-round score",        CatKind.Allround, "pts",   false, "totaal", "allround", "score").Desc("points for the top 10 in each of: house value, culture, skills, play time, revenue, helper, reputation, land (10 for #1 ... 1 for #10)"),
            new RankCategory("house",      "Highest house value",    CatKind.Standing, "",      false, "huiswaarde", "housing", "home").Desc("property value of the most valuable house you own (rented houses count for the owner, not the tenant)"),
            new RankCategory("power",      "Most power used",        CatKind.Counter,  "kWh",   false, "stroom", "stroomgebruik", "energy").Desc("kWh used by the switched-on machines you own, counted every scan"),
            new RankCategory("revenue",    "Highest shop revenue",   CatKind.Counter,  "",      false, "omzet", "sales").Desc("money you received from sales in shops (all currencies added up)"),
            new RankCategory("helper",     "Best helper",            CatKind.Counter,  "jobs",  false, "hulp", "help").Desc("completed work parties and contracts and claimed repair bounties (1 point each)"),
            new RankCategory("painting",   "Finest painting",        CatKind.Standing, "art",   false, "schilderij", "art").Desc("art value of the best painting hanging in a frame you own"),
            new RankCategory("culture",    "Most culture",           CatKind.Standing, "",      false, "cultuur").Desc("your total culture (Eco's own culture score)").Low("Least culture"),
            new RankCategory("reputation", "Most reputation",        CatKind.Standing, "",      false, "reputatie", "rep").Desc("your reputation (mode low = least reputation first)").Low("Least reputation"),
            new RankCategory("pollution",  "Biggest polluter",       CatKind.Counter,  "",      false, "vervuiling", "polluter").Desc("air pollution and garbage produced by you and your machines"),
            new RankCategory("skills",     "Highest skills",         CatKind.Standing, "lvl",   false, "skill", "levels").Desc("sum of all your skill levels"),
            new RankCategory("money",      "Most money",             CatKind.Standing, "",      true,  "geld", "cash").Desc("balance of your personal account in the main currency (government accounts optional per board)"),
            new RankCategory("wealth",     "Greatest wealth",        CatKind.Standing, "",      true,  "vermogen", "rich").Desc("money on all accounts you own (main currency) plus your house value"),
            new RankCategory("land",       "Largest land",           CatKind.Standing, "plots", true,  "grond", "deeds").Desc("number of plots on the deeds you own"),
            new RankCategory("taxes",      "Paid the most tax",      CatKind.Counter,  "",      false, "belasting", "tax").Desc("taxes you paid (percentage taxes such as sales tax)"),
            new RankCategory("fines",      "Top criminal (fines)",   CatKind.Counter,  "",      false, "boetes", "boete", "criminal").Desc("fines you paid (flat amounts charged by laws, no percentage)"),
            new RankCategory("sold",       "Most products sold",     CatKind.Counter,  "items", false, "verkocht", "verkochte").Desc("number of items you sold in shops"),
            new RankCategory("bought",     "Most products bought",   CatKind.Counter,  "items", false, "gekocht", "gekochte").Desc("number of items you bought in shops"),
            new RankCategory("playtime",   "Most play time",         CatKind.Standing, "h",     false, "speeltijd", "online").Desc("hours played (all time), or hours played this week/month").Growth(),
            new RankCategory("lumberjack", "Lumberjack",             CatKind.Counter,  "trees", false, "houthakker", "trees").Desc("trees chopped"),
            new RankCategory("miner",      "Miner",                  CatKind.Counter,  "blocks",false, "mijnwerker", "mining").Desc("blocks mined or dug"),
            new RankCategory("farmer",     "Farmer",                 CatKind.Counter,  "crops", false, "boer", "farming").Desc("crops harvested, animals hunted and seeds planted"),
            new RankCategory("crafter",    "Master crafter",         CatKind.Counter,  "items", false, "vakman", "crafting").Desc("items crafted"),
            new RankCategory("cleaner",    "Cleaner of the world",   CatKind.Counter,  "",      false, "opruimer", "milieu", "green").Desc("pollution cleaned and garbage picked up"),
            new RankCategory("roads",      "Road builder",           CatKind.Counter,  "blocks",false, "wegenbouwer", "wegen").Desc("road blocks tamped"),
            new RankCategory("propertypower", "Property using most power", CatKind.Counter, "kWh", true, "stroomperceel", "powerproperty", "deedpower").Desc("kWh used by switched-on machines standing on each property (deed)").ForDeeds(),
            new RankCategory("propertyvalue", "Most valuable property", CatKind.Standing, "", true, "perceelwaarde", "propertyvalues", "deedvalue").Desc("property value of each deed (house value for homes, culture value for cultural properties)").ForDeeds(),
            new RankCategory("elections",  "Elections won",          CatKind.Counter,  "",      false, "verkiezingen", "politician").Desc("elections won"),
        };

        public RankingsSettings Settings = new RankingsSettings();
        public RankingsData Data = new RankingsData();
        PluginConfig<RankingsSettings> settingsConfig;
        PluginConfig<RankingsData> dataConfig;
        bool dirty;
        string status = "starting";

        public string GetStatus() => status;
        public string GetCategory() => "Mods";
        public override string ToString() => "Liberiania Rankings";

        public void Initialize(TimedTask timer)
        {
            Obj = this;
            try
            {
                settingsConfig = new PluginConfig<RankingsSettings>(SettingsName);
                if (settingsConfig.Config != null) Settings = settingsConfig.Config;
                settingsConfig.SaveAsync(); // writes the file with all defaults the first time
                dataConfig = new PluginConfig<RankingsData>(DataName);
                if (dataConfig.Config != null) Data = dataConfig.Config;
                if (Data.Boards == null) Data.Boards = new List<RankBoard>();
                if (Data.Entities == null) Data.Entities = new Dictionary<string, RankEntity>();
                if (Data.History == null) Data.History = new List<string>();
                if (Data.PlaytimeCorrectionApplied == null) Data.PlaytimeCorrectionApplied = new Dictionary<string, double>();
                if (string.IsNullOrEmpty(Data.StartedAt)) { Data.StartedAt = DateTime.Now.ToString("yyyy-MM-dd"); dirty = true; }
                if (Data.Schema < 110)
                {   // 1.1.0: house value changed (owned houses only), so start the house/wealth baselines again
                    foreach (var e in Data.Entities.Values)
                        foreach (var k in new[] { "house", "wealth" }) { e.WeekBase?.Remove(k); e.MonthBase?.Remove(k); e.Now?.Remove(k); }
                    Data.Schema = 110; dirty = true;
                }
            }
            catch (Exception e) { status = "config error: " + e.Message; }

            ActionUtil.AddListener(this);
            Task.Run(Loop);
            status = "running";
        }

        async Task Loop()
        {
            await Task.Delay(TimeSpan.FromSeconds(60)); // let the world finish loading
            DateTime nextScan = DateTime.MinValue, nextSave = DateTime.Now.AddMinutes(10);
            while (true)
            {
                try
                {
                    CheckPeriods();
                    if (DateTime.Now >= nextScan)
                    {
                        Scan();
                        nextScan = DateTime.Now.AddMinutes(Math.Max(1, Settings.ScanMinutes));
                        if (Settings.ExportJson) Export();
                    }
                    RefreshBoards();
                    if (DateTime.Now >= nextSave || dirty) { Save(); nextSave = DateTime.Now.AddMinutes(10); }
                    status = $"running: {Data.Boards.Count} boards, {Data.Entities.Count} entries";
                }
                catch (Exception e) { status = "error: " + e.Message; }
                await Task.Delay(TimeSpan.FromSeconds(Math.Max(15, Settings.BoardRefreshSeconds)));
            }
        }

        public void Save()
        {
            try { lock (Lock) { dirty = false; dataConfig?.SaveAsync().Wait(); } } catch { }
        }
        public void MarkDirty() { dirty = true; }
        public void SaveSettings() { try { settingsConfig?.SaveAsync(); } catch { } }
        public void ForceEnd(string period) { Scan(); EndPeriod(period); MarkDirty(); RefreshBoards(); }

        // ------------------------------------------------------------ game actions (counters)
        public Result CanPerformAction(GameAction action) => Result.Succeeded;
        public LazyResult ShouldOverrideAuth(Eco.Gameplay.Aliases.IAlias alias, Eco.Gameplay.Property.IOwned property, GameAction action) => LazyResult.FailedNoMessage;

        public void ActionPerformed(GameAction action)
        {
            try
            {
                switch (action)
                {
                    case ChopTree a: Add(a.Citizen, "lumberjack", 1); break;
                    case DigOrMine a: Add(a.Citizen, "miner", Math.Max(1, a.Count)); break;
                    case HarvestOrHunt a: Add(a.Citizen, "farmer", Math.Max(1, a.Count)); break;
                    case PlantSeeds a: Add(a.Citizen, "farmer", Math.Max(1, a.Count)); break;
                    case ItemCraftedAction a: Add(a.Citizen, "crafter", Math.Max(1, a.Count)); break;
                    case TampRoad a: Add(a.Citizen, "roads", 1); break;
                    case CurrencyTrade a:
                        if (a.Seller != null) { Add(a.Seller, "revenue", a.CurrencyAmount); Add(a.Seller, "sold", a.NumberOfItems); }
                        if (a.Buyer != null) Add(a.Buyer, "bought", a.NumberOfItems);
                        break;
                    case CompletedWorkParty a: Add(a.Citizen, "helper", 1); break;
                    case CompletedContract a: Add(a.Citizen, "helper", 1); break;
                    case RepairBountyClaimed a: Add(a.Citizen, "helper", 1); break;
                    case PayTax a:
                        if (Settings.FinesAreFlatTaxes && a.TaxRate <= 0f) Add(a.Citizen, "fines", a.CurrencyAmount);
                        else Add(a.Citizen, "taxes", a.CurrencyAmount);
                        break;
                    case PolluteAir a: Add(a.Citizen, "pollution", Math.Max(0f, a.Count)); break;
                    case ProduceGarbage a: Add(a.Citizen, "pollution", Math.Max(1f, a.Amount)); break;
                    case Decontaminate a: Add(a.Citizen, "cleaner", 1); break;
                    case DropOrPickupGarbage a: if (a.DroppedOrPickedUp == DroppedOrPickedUp.PickedUp) Add(a.Citizen, "cleaner", 1); break;
                    case WonElection a: Add(a.Citizen, "elections", 1); break;
                }
            }
            catch { }
        }

        public static string UserKey(User u) => "u:" + u.Id;

        // hours to add to a player's Eco play time (setting PlaytimeCorrections, "name=hours; name=hours"; 0 if none)
        public double PlaytimeCorrection(string name)
        {
            if (string.IsNullOrWhiteSpace(Settings.PlaytimeCorrections) || string.IsNullOrEmpty(name)) return 0;
            foreach (var part in Settings.PlaytimeCorrections.Split(';'))
            {
                int i = part.LastIndexOf('=');
                if (i <= 0) continue;
                if (!string.Equals(part.Substring(0, i).Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                if (double.TryParse(part.Substring(i + 1).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var h)) return h;
            }
            return 0;
        }

        RankEntity GetEntity(string key, string name, bool gov)
        {
            if (!Data.Entities.TryGetValue(key, out var e)) { e = new RankEntity { Name = name, Gov = gov }; Data.Entities[key] = e; }
            if (!string.IsNullOrEmpty(name)) e.Name = name;
            return e;
        }

        static void Inc(Dictionary<string, double> d, string cat, double n) { d.TryGetValue(cat, out var v); d[cat] = v + n; }

        void Add(User u, string cat, double n)
        {
            if (u == null || n == 0 || double.IsNaN(n)) return;
            lock (Lock)
            {
                var e = GetEntity(UserKey(u), u.Name, false);
                Inc(e.All, cat, n); Inc(e.Week, cat, n); Inc(e.Month, cat, n);
            }
        }

        // ------------------------------------------------------------ standings scan
        public Currency MainCurrency()
        {
            var all = CurrencyManager.Currencies.ToList();
            if (!string.IsNullOrWhiteSpace(Settings.MainCurrency))
            {
                var c = all.FirstOrDefault(x => string.Equals(x.Name, Settings.MainCurrency.Trim(), StringComparison.OrdinalIgnoreCase));
                if (c != null) return c;
            }
            return all.FirstOrDefault(x => !x.Name.EndsWith("Credit", StringComparison.OrdinalIgnoreCase)) ?? all.FirstOrDefault();
        }

        public void Scan()
        {
            var cur = MainCurrency();
            var now = new Dictionary<string, Dictionary<string, double>>();
            var names = new Dictionary<string, (string name, bool gov)>();
            Dictionary<string, double> Row(string key, string name, bool gov)
            {
                if (!now.TryGetValue(key, out var r)) { r = new Dictionary<string, double>(); now[key] = r; names[key] = (name, gov); }
                else if (name != null && names[key].name == null) names[key] = (name, gov);
                return r;
            }
            void AddNow(string key, string name, bool gov, string cat, double v) { var r = Row(key, name, gov); r.TryGetValue(cat, out var o); r[cat] = o + v; }

            var users = UserManager.Users.ToList();
            var byId = new Dictionary<int, User>();
            var playCorr = new Dictionary<string, double>();
            foreach (var u in users)
            {
                byId[u.Id] = u;
                string k = UserKey(u);
                var r = Row(k, u.Name, false);
                double pc = PlaytimeCorrection(u.Name);
                playCorr[k] = pc;
                try { r["playtime"] = Math.Max(0, u.TotalPlayTime / 3600.0 + pc); } catch { }
                r["house"] = 0;
                try { r["culture"] = u.CachedCulture.TotalCulture; } catch { }
                try { r["reputation"] = u.Reputation; } catch { }
                try { r["skills"] = u.Skillset?.Skills?.Sum(s => s.Level) ?? 0; } catch { }
                try { r["money"] = cur == null || u.BankAccount == null ? 0 : u.BankAccount.GetCurrencyHoldingVal(cur); } catch { }
                r["land"] = 0; r["painting"] = 0; r["wealth"] = 0;
            }

            // bank accounts: wealth = all accounts a player owns (+ house value); government accounts as own entries
            if (cur != null)
                foreach (var acc in BankAccountManager.Obj.Accounts.ToList())
                {
                    try
                    {
                        float val = acc.GetCurrencyHoldingVal(cur);
                        if (val == 0) continue;
                        if (acc is GovernmentBankAccount) { string k = "g:acc:" + acc.Id; AddNow(k, acc.Name, true, "money", val); AddNow(k, acc.Name, true, "wealth", val); }
                        else if (acc.AccountOwner != null) AddNow(UserKey(acc.AccountOwner), acc.AccountOwner.Name, false, "wealth", val);
                    }
                    catch { }
                }
            // house value (1.1.0): the most valuable residence deed a player OWNS; a tenant gets nothing for a rented house
            var houseOf = new Dictionary<string, double>();
            try
            {
                foreach (var deed in PropertyManager.GetAllDeeds().ToList())
                {
                    float pv = 0f; try { pv = deed.PropertyValue?.Value ?? 0f; } catch { }
                    string dk = "d:" + deed.Id;
                    var owner = deed.Owner;
                    bool gov = !(owner is User);
                    string ownerName = owner is User du ? du.Name : owner?.ToString() ?? "?";
                    Row(dk, deed.Name + " (" + ownerName + ")", gov)["propertyvalue"] = pv;
                    if (owner is User ou2 && deed.DeedPropertyType == PropertyType.Residence)
                    {
                        string k = UserKey(ou2);
                        houseOf.TryGetValue(k, out var best);
                        if (pv > best) houseOf[k] = pv;
                    }
                }
            }
            catch { }
            foreach (var kv in houseOf) { Row(kv.Key, null, false)["house"] = kv.Value; AddNow(kv.Key, null, false, "wealth", kv.Value); }

            // land: plots per deed owner; non-player owners (titles, settlements, demographics) count as government
            try
            {
                foreach (var deed in PropertyManager.GetAllDeeds().ToList())
                {
                    var owner = deed.Owner;
                    if (owner == null) continue;
                    if (owner is User ou) AddNow(UserKey(ou), ou.Name, false, "land", deed.PlotCount);
                    else { string n = owner.ToString(); AddNow("g:land:" + n, n, true, "land", deed.PlotCount); }
                }
            }
            catch { }

            // world objects: power use (kWh in the period) and finest painting
            var powerWatts = new Dictionary<string, double>();
            var deedWatts = new Dictionary<string, double>();
            try
            {
                foreach (var wo in Eco.Shared.IoC.ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
                {
                    if (wo == null || wo.IsDestroyed) continue;
                    if (wo.TryGetComponent<PowerConsumptionComponent>(out var dpc) && wo.TryGetComponent<PowerGridComponent>(out var dgrid) && dgrid.Enabled)
                    {
                        try
                        {
                            var p3 = wo.Position3i;
                            var deed = PropertyManager.GetDeedWorldPos(new Eco.Shared.Math.Vector2i(p3.X, p3.Z));
                            if (deed != null) { string dk = "d:" + deed.Id; deedWatts.TryGetValue(dk, out var dw); deedWatts[dk] = dw + dpc.JoulesPerSecond; }
                        }
                        catch { }
                    }
                    User owner = wo.Owners as User; // objects owned by titles, settlements or groups do not count
                    if (owner == null) continue;
                    string k = UserKey(owner);
                    if (wo.TryGetComponent<PowerConsumptionComponent>(out var pc) && wo.TryGetComponent<PowerGridComponent>(out var grid) && grid.Enabled)
                    {
                        powerWatts.TryGetValue(k, out var w); powerWatts[k] = w + pc.JoulesPerSecond;
                    }
                    if (wo.TryGetComponent<PictureFrameComponent>(out var frame) && frame.HasPicture)
                    {
                        var r = Row(k, owner.Name, false);
                        r.TryGetValue("painting", out var best);
                        if (frame.ArtValue > best) r["painting"] = frame.ArtValue;
                    }
                }
            }
            catch { }

            double hours = Math.Max(1, Settings.ScanMinutes) / 60.0;
            lock (Lock)
            {
                foreach (var kv in now)
                {
                    var e = GetEntity(kv.Key, names[kv.Key].name, names[kv.Key].gov);
                    if (kv.Key.StartsWith("d:")) { e.IsDeed = true; if (!kv.Value.ContainsKey("watts")) e.Now["watts"] = 0; }
                    if (playCorr.TryGetValue(kv.Key, out var pcNow))
                    {   // correction new or changed: move the week/month base along, so "hours played this week" stays right
                        Data.PlaytimeCorrectionApplied.TryGetValue(kv.Key, out var pcOld);
                        double delta = pcNow - pcOld;
                        if (delta != 0)
                        {
                            if (e.WeekBase.ContainsKey("playtime")) e.WeekBase["playtime"] += delta;
                            if (e.MonthBase.ContainsKey("playtime")) e.MonthBase["playtime"] += delta;
                            if (pcNow == 0) Data.PlaytimeCorrectionApplied.Remove(kv.Key); else Data.PlaytimeCorrectionApplied[kv.Key] = pcNow;
                            dirty = true;
                        }
                    }
                    foreach (var c in kv.Value)
                    {
                        e.Now[c.Key] = c.Value;
                        if (!e.WeekBase.ContainsKey(c.Key)) e.WeekBase[c.Key] = c.Value;
                        if (!e.MonthBase.ContainsKey(c.Key)) e.MonthBase[c.Key] = c.Value;
                    }
                }
                foreach (var kv in deedWatts)
                {
                    if (!Data.Entities.TryGetValue(kv.Key, out var de)) continue;
                    double kwh = kv.Value * hours / 1000.0;
                    Inc(de.All, "propertypower", kwh); Inc(de.Week, "propertypower", kwh); Inc(de.Month, "propertypower", kwh);
                    de.Now["watts"] = kv.Value;
                }
                foreach (var kv in powerWatts)
                {
                    var e = GetEntity(kv.Key, null, false);
                    double kwh = kv.Value * hours / 1000.0;
                    Inc(e.All, "power", kwh); Inc(e.Week, "power", kwh); Inc(e.Month, "power", kwh);
                }
            }
        }

        // ------------------------------------------------------------ rankings
        public static RankCategory FindCategory(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            s = s.Trim().ToLowerInvariant();
            return Categories.FirstOrDefault(c => c.Key == s || c.Aliases.Contains(s) || c.Title.ToLowerInvariant() == s);
        }
        public bool Enabled(RankCategory c) => !Settings.DisabledCategories.Split(',').Select(x => x.Trim().ToLowerInvariant()).Contains(c.Key);

        static double Get(Dictionary<string, double> d, string k) => d != null && d.TryGetValue(k, out var v) ? v : 0;

        public double Value(RankEntity e, RankCategory c, string period, string mode)
        {
            bool rise = mode == "rise";
            if (c.Kind == CatKind.Counter)
            {
                if (rise) return period == "month" ? Get(e.Month, c.Key) - Get(e.PrevMonth, c.Key) : Get(e.Week, c.Key) - Get(e.PrevWeek, c.Key);
                return period == "week" ? Get(e.Week, c.Key) : period == "month" ? Get(e.Month, c.Key) : Get(e.All, c.Key);
            }
            double nowV = Get(e.Now, c.Key);
            if (c.PeriodIsGrowth && !rise && period != "alltime") rise = true;   // play time "this week" = hours played this week
            if (!rise) return nowV;
            return nowV - (period == "month" ? Get(e.MonthBase, c.Key) : Get(e.WeekBase, c.Key));
        }

        public List<RankRow> Rank(RankCategory c, string period, string mode, int top, bool includeGov)
        {
            List<(string key, RankEntity e, double v)> list;
            lock (Lock)
            {
                if (c.Kind == CatKind.Allround)
                {
                    var points = new Dictionary<string, double>();
                    foreach (var key in Settings.AllroundCategories.Split(',').Select(x => x.Trim()))
                    {
                        var sub = FindCategory(key);
                        if (sub == null || sub.Kind == CatKind.Allround) continue;
                        var rows = Data.Entities.Where(x => !x.Value.Gov && !x.Value.OptOut && !x.Value.IsDeed)
                            .Select(x => (x.Key, v: Value(x.Value, sub, period, mode))).Where(x => x.v > 0)
                            .OrderByDescending(x => x.v).Take(10).ToList();
                        for (int i = 0; i < rows.Count; i++) { points.TryGetValue(rows[i].Key, out var p); points[rows[i].Key] = p + (10 - i); }
                    }
                    list = points.Select(p => (p.Key, Data.Entities[p.Key], p.Value)).ToList();
                }
                else
                {
                    list = Data.Entities.Where(x => !x.Value.OptOut && x.Value.IsDeed == c.Deeds && (!x.Value.Gov || (includeGov && c.GovCapable)))
                        .Select(x => (x.Key, x.Value, Value(x.Value, c, period, mode))).ToList();
                }
            }
            var sorted = mode == "low"   // 1.2.0: lowest first; zero means "no value yet" and is left out
                ? list.Where(x => Math.Abs(x.v) > 0.0049).OrderBy(x => x.v).ThenBy(x => x.e.Name).ToList()
                : list.Where(x => x.v > 0.0049).OrderByDescending(x => x.v).ThenBy(x => x.e.Name).ToList();
            var result = new List<RankRow>();
            int place = 0; double last = 0;
            for (int i = 0; i < sorted.Count; i++)
            {
                if (i == 0 || Math.Abs(sorted[i].v - last) > 0.0049) { place = i + 1; last = sorted[i].v; }   // 1.1.0: NaN compare left every place at 0
                if (place > Math.Max(1, top)) break;   // ties on the last place are all shown
                result.Add(new RankRow { Place = place, Key = sorted[i].key, Name = sorted[i].e.Name, Value = sorted[i].v, Gov = sorted[i].e.Gov });
            }
            return result;
        }

        public static string Fmt(double v)
        {
            double a = Math.Abs(v);
            if (a >= 1000000) return (v / 1000000).ToString("0.##", CultureInfo.InvariantCulture) + "M";
            if (a >= 10000) return (v / 1000).ToString("0.#", CultureInfo.InvariantCulture) + "k";
            if (a >= 100) return v.ToString("0", CultureInfo.InvariantCulture);
            return v.ToString("0.##", CultureInfo.InvariantCulture);
        }

        public static string PeriodLabel(string p) => p == "month" ? "this month" : p == "alltime" ? "all time" : "this week";

        public string SinceLabel(RankCategory c, string period, string mode)
        {
            bool periodBased = c.Kind == CatKind.Counter || mode == "rise" || (c.PeriodIsGrowth && period != "alltime") || c.Kind == CatKind.Allround;
            if (!periodBased) return "";
            var now = DateTime.Now;
            DateTime start = period == "month" ? new DateTime(now.Year, now.Month, 1)
                           : period == "alltime" && mode != "rise" ? DateTime.MinValue
                           : now.Date.AddDays(-(((int)now.DayOfWeek + 6) % 7));
            if (DateTime.TryParse(Data.StartedAt, out var started) && started > start) start = started;
            return start == DateTime.MinValue ? "" : "counting since " + start.ToString("d MMM", CultureInfo.InvariantCulture);
        }

        public string BoardText(RankBoard b) => BoardText(b, null);

        public string BoardText(RankBoard b, WorldObject wo)
        {
            if (b.PropertyBoard) return Finish(PropertyText(wo));
            if (b.PersonalUserId != 0 && (string.IsNullOrEmpty(b.Category) || b.Category == "all")) return Finish(PersonalSummary(b.PersonalUserId, b.PersonalName));
            var c = FindCategory(b.Category) ?? Categories[0];
            var rows = Rank(c, b.Period, b.Mode, b.Top, b.IncludeGov);
            string since = SinceLabel(c, b.Period, b.Mode);
            var sb = new StringBuilder();
            if (b.PersonalUserId != 0) sb.Append("<size=80%>").Append(b.PersonalName).Append("'s ranking</size>\n");
            sb.Append("<b>").Append(c.TitleFor(b.Mode)).Append("</b>\n");
            sb.Append("<size=80%>").Append(c.Kind == CatKind.Standing && b.Mode != "rise" ? "current standing" : PeriodLabel(b.Period))
              .Append(b.Mode == "rise" ? " · biggest rise" : b.Mode == "low" ? " · lowest first" : "").Append(b.Mode == "low" ? " · bottom " : " · top ").Append(b.Top).Append("</size>\n");
            if (rows.Count == 0) sb.Append("<i>no entries yet</i>\n");
            string meKey = b.PersonalUserId != 0 ? "u:" + b.PersonalUserId : null;
            foreach (var r in rows)
                sb.Append(r.Key == meKey ? "<b>" : "").Append(r.Place).Append(". ").Append(r.Name).Append(r.Gov ? " (gov)" : "").Append("  ")
                  .Append(b.Mode == "rise" ? "+" : "").Append(Fmt(r.Value)).Append(string.IsNullOrEmpty(c.Unit) ? "" : " " + c.Unit).Append(r.Key == meKey ? "</b>" : "").Append('\n');
            if (meKey != null && !rows.Any(r => r.Key == meKey))
            {
                var all = Rank(c, b.Period, b.Mode, 100000, b.IncludeGov);
                var mine = all.FirstOrDefault(r => r.Key == meKey);
                sb.Append("...\n<b>").Append(mine == null ? "-" : mine.Place.ToString()).Append(". ").Append(b.PersonalName).Append("  ")
                  .Append(mine == null ? "no entry yet" : (b.Mode == "rise" ? "+" : "") + Fmt(mine.Value) + (string.IsNullOrEmpty(c.Unit) ? "" : " " + c.Unit)).Append("</b>\n");
            }
            if (since != "") sb.Append("<size=70%>").Append(since).Append("</size>\n");
            if (b.PotAccountId != 0 && !string.IsNullOrWhiteSpace(b.Prizes))
            {
                sb.Append("<size=80%>Prizes: ").Append(b.Prizes.Trim().Replace(" ", " / ")).Append(' ').Append(b.PotCurrency);
                sb.Append(Settings.PrizesEnabled ? "" : " (test period, prizes off)").Append("</size>\n");
            }
            sb.Append("<size=70%>Updated ").Append(DateTime.Now.ToString("HH:mm")).Append(" · /rank</size>");
            return Settings.BoardRichText ? sb.ToString() : StripTags(sb.ToString());
        }

        string Finish(string body)
        {
            body += "<size=70%>Updated " + DateTime.Now.ToString("HH:mm") + " · /rank</size>";
            return Settings.BoardRichText ? body : StripTags(body);
        }

        public string PersonalSummary(int userId, string name)
        {
            string key = "u:" + userId;
            var sb = new StringBuilder();
            sb.Append("<b>").Append(name).Append("'s rankings</b>\n<size=80%>");
            foreach (var c in Categories.Where(x => Enabled(x) && !x.Deeds))
            {
                string period = c.Kind == CatKind.Standing && !c.PeriodIsGrowth ? "alltime" : "week";
                var rows = Rank(c, period, "total", 100000, false);
                var mine = rows.FirstOrDefault(r => r.Key == key);
                if (mine == null) continue;
                sb.Append(c.Title).Append(": #").Append(mine.Place).Append(" (").Append(Fmt(mine.Value)).Append(string.IsNullOrEmpty(c.Unit) ? "" : " " + c.Unit).Append(")")
                  .Append(period == "week" ? " this week" : "").Append('\n');
            }
            sb.Append("</size>");
            return sb.ToString();
        }

        public string PropertyText(WorldObject wo)
        {
            var sb = new StringBuilder();
            Deed deed = null;
            try { if (wo != null) { var p3 = wo.Position3i; deed = PropertyManager.GetDeedWorldPos(new Eco.Shared.Math.Vector2i(p3.X, p3.Z)); } } catch { }
            if (deed == null) return "<b>Property board</b>\n<i>This sign does not stand on a claimed property.</i>\n";
            RankEntity e; lock (Lock) Data.Entities.TryGetValue("d:" + deed.Id, out e);
            string owner = deed.Owner is User u ? u.Name : deed.Owner?.ToString() ?? "-";
            float pv = 0; try { pv = deed.PropertyValue?.Value ?? 0f; } catch { }
            sb.Append("<b>").Append(deed.Name).Append("</b>\n");
            sb.Append("<size=80%>Owner: ").Append(owner).Append(" · ").Append(deed.PlotCount).Append(" plots</size>\n");
            sb.Append("Property value: ").Append(Fmt(pv)).Append(" (").Append(deed.DeedPropertyType.ToString().ToLowerInvariant()).Append(")\n");
            if (e != null)
            {
                sb.Append("Power now: ").Append(Fmt(Get(e.Now, "watts"))).Append(" W\n");
                sb.Append("Power this week: ").Append(Fmt(Get(e.Week, "propertypower"))).Append(" kWh\n");
                sb.Append("Power this month: ").Append(Fmt(Get(e.Month, "propertypower"))).Append(" kWh\n");
                foreach (var key in new[] { "propertyvalue", "propertypower" })
                {
                    var c = FindCategory(key);
                    var rows = Rank(c, "week", "total", 100000, true);
                    var mine = rows.FirstOrDefault(r => r.Key == "d:" + deed.Id);
                    if (mine != null) sb.Append("<size=80%>#").Append(mine.Place).Append(" of ").Append(rows.Count).Append(" in ").Append(c.Title.ToLowerInvariant()).Append("</size>\n");
                }
                string since = SinceLabel(FindCategory("propertypower"), "week", "total");
                if (since != "") sb.Append("<size=70%>power ").Append(since).Append("</size>\n");
            }
            else sb.Append("<i>first numbers after the next scan</i>\n");
            return sb.ToString();
        }

        public static string StripTags(string s)
        {
            var sb = new StringBuilder(); bool inTag = false;
            foreach (var ch in s) { if (ch == '<') inTag = true; else if (ch == '>') inTag = false; else if (!inTag) sb.Append(ch); }
            return sb.ToString();
        }

        public static WorldObject FindObject(string id)
        {
            if (!Guid.TryParse(id, out var g)) return null;
            return Eco.Shared.IoC.ServiceHolder<IWorldObjectManager>.Obj.GetFromID(g);
        }

        readonly Dictionary<string, int> misses = new Dictionary<string, int>();
        public void RefreshBoards()
        {
            List<RankBoard> boards;
            lock (Lock) boards = Data.Boards.ToList();
            foreach (var b in boards)
            {
                try
                {
                    var wo = FindObject(b.ObjectId);
                    if (wo == null || wo.IsDestroyed)
                    {   // only forget a board after it has been missing for ~30 checks (never during world loading)
                        int n; lock (misses) { misses.TryGetValue(b.ObjectId, out n); misses[b.ObjectId] = ++n; }
                        if (n >= 30) { lock (Lock) Data.Boards.Remove(b); MarkDirty(); }
                        continue;
                    }
                    lock (misses) misses.Remove(b.ObjectId);
                    var text = wo.GetComponent<CustomTextComponent>();
                    if (text?.TextData == null) continue;
                    string s = BoardText(b, wo);
                    if (text.TextData.Text != s) { text.TextData.Text = s; wo.SetDirty(); } // 26-11: mark dirty so the storage sweep does not have to find it
                }
                catch { }
            }
        }

        // ------------------------------------------------------------ periods, winners and prizes
        public static int WeekKeyOf(DateTime d) { int diff = ((int)d.DayOfWeek + 6) % 7; var m = d.Date.AddDays(-diff); return m.Year * 10000 + m.Month * 100 + m.Day; }
        public static int MonthKeyOf(DateTime d) => d.Year * 100 + d.Month;

        void CheckPeriods()
        {
            var now = DateTime.Now;
            int wk = WeekKeyOf(now), mk = MonthKeyOf(now);
            if (Data.WeekKey == 0) Data.WeekKey = wk;
            if (Data.MonthKey == 0) Data.MonthKey = mk;
            if (wk != Data.WeekKey) { Scan(); EndPeriod("week"); Data.WeekKey = wk; MarkDirty(); }
            if (mk != Data.MonthKey) { Scan(); EndPeriod("month"); Data.MonthKey = mk; MarkDirty(); }
        }

        void EndPeriod(string period)
        {
            var paid = new HashSet<string>();
            var lines = new List<string>();
            List<RankBoard> boards;
            lock (Lock) boards = Data.Boards.ToList();
            foreach (var b in boards.Where(x => x.Period == period && x.Mode != "low"))   // 1.2.0: no winners or prizes for lowest-first lists
            {
                try
                {
                    var c = FindCategory(b.Category); if (c == null) continue;
                    var rows = Rank(c, b.Period, b.Mode, b.Top, b.IncludeGov);
                    if (rows.Count == 0) continue;
                    string label = (period == "month" ? "Month " : "Week ") + "winner " + c.Title + (b.Mode == "rise" ? " (rise)" : "");
                    var first = rows.Where(r => r.Place == 1).Select(r => r.Name).ToList();
                    string line = label + ": " + string.Join(" & ", first);
                    if (lines.Contains(line) && !(Settings.PrizesEnabled && b.PotAccountId != 0)) continue;
                    lines.Add(line);
                    if (Settings.PrizesEnabled && b.PotAccountId != 0) PayPrizes(b, rows, period, paid, lines);
                }
                catch (Exception e) { lines.Add("prize error: " + e.Message); }
            }
            lock (Lock)
            {
                foreach (var e in Data.Entities.Values)
                {
                    if (period == "week") { e.PrevWeek = e.Week; e.Week = new Dictionary<string, double>(); e.WeekBase = new Dictionary<string, double>(e.Now); }
                    else { e.PrevMonth = e.Month; e.Month = new Dictionary<string, double>(); e.MonthBase = new Dictionary<string, double>(e.Now); }
                }
                foreach (var l in lines) Data.History.Add(DateTime.Now.ToString("yyyy-MM-dd") + " " + l);
                if (Data.History.Count > 500) Data.History.RemoveRange(0, Data.History.Count - 500);
            }
            if (Settings.AnnounceWinners && lines.Count > 0)
                NotificationManager.ServerMessageToAll(Localizer.DoStr("<b>Liberiania Rankings</b>\n" + string.Join("\n", lines.Take(12))), NotificationCategory.Notifications, NotificationStyle.Chat);
            if (Settings.ExportJson) Export("winners-" + period + "-" + DateTime.Now.ToString("yyyyMMdd"), lines);
        }

        void PayPrizes(RankBoard b, List<RankRow> rows, string period, HashSet<string> paid, List<string> lines)
        {
            var pot = BankAccountManager.Obj.GetBankAccount(b.PotAccountId);
            var cur = CurrencyManager.Currencies.FirstOrDefault(x => string.Equals(x.Name, b.PotCurrency, StringComparison.OrdinalIgnoreCase));
            if (pot == null || cur == null) { lines.Add("  prize pot or currency not found"); return; }
            var amounts = b.Prizes.Split(new[] { ' ', ';', '/' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => float.TryParse(x, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : 0f).ToList();
            foreach (var r in rows)
            {
                if (r.Gov || r.Place > amounts.Count || !r.Key.StartsWith("u:")) continue;
                if (Settings.OnePrizePerPlayerPerPeriod && paid.Contains(r.Key)) continue;
                var user = UserManager.Users.FirstOrDefault(u => UserKey(u) == r.Key);
                if (user == null || user.BankAccount == null) continue;
                RankEntity e; lock (Lock) Data.Entities.TryGetValue(r.Key, out e);
                var play = FindCategory("playtime");
                if (e != null && Value(e, play, period == "month" ? "month" : "week", "rise") < Settings.MinPlayHoursForPrize) continue;
                int tied = rows.Count(x => x.Place == r.Place);
                float amount = amounts[r.Place - 1] / Math.Max(1, tied);
                if (amount <= 0) continue;
                if (pot.GetCurrencyHoldingVal(cur) < amount) { lines.Add("  prize pot " + b.PotAccountName + " is empty"); return; }
                BankAccountManager.Obj.DirectTransfer(null, pot, user.BankAccount, cur, amount);
                paid.Add(r.Key);
                lines.Add($"  {user.Name} receives {Fmt(amount)} {cur.Name} (place {r.Place})");
            }
        }

        // ------------------------------------------------------------ export for Discord (Configs/LiberianiaRankings/*.json)
        static string J(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "") + "\"";

        public void Export(string name = "latest", List<string> extra = null)
        {
            try
            {
                var dir = Path.Combine("Configs", "LiberianiaRankings");
                Directory.CreateDirectory(dir);
                var sb = new StringBuilder();
                sb.Append("{\"generated\":").Append(J(DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"))).Append(",\"prizesEnabled\":").Append(Settings.PrizesEnabled ? "true" : "false").Append(",\"lists\":[");
                bool firstList = true;
                foreach (var c in Categories.Where(Enabled))
                    foreach (var p in new[] { "week", "month", "alltime" })
                        foreach (var m in c.Kind == CatKind.Standing ? new[] { "total", "rise" } : new[] { "total" })
                        {
                            if (c.Kind == CatKind.Standing && m == "total" && p != "alltime") continue; // standings do not depend on the period
                            if (m == "rise" && p == "alltime") continue;
                            var rows = Rank(c, p, m, 10, false);
                            if (!firstList) sb.Append(','); firstList = false;
                            sb.Append("{\"key\":").Append(J(c.Key)).Append(",\"title\":").Append(J(c.Title)).Append(",\"period\":").Append(J(p)).Append(",\"mode\":").Append(J(m)).Append(",\"rows\":[");
                            sb.Append(string.Join(",", rows.Select(r => "{\"place\":" + r.Place + ",\"name\":" + J(r.Name) + ",\"value\":" + Math.Round(r.Value, 2).ToString(CultureInfo.InvariantCulture) + "}")));
                            sb.Append("]}");
                        }
                sb.Append("]");
                if (extra != null) sb.Append(",\"lines\":[").Append(string.Join(",", extra.Select(J))).Append("]");
                sb.Append("}");
                File.WriteAllText(Path.Combine(dir, name + ".json"), sb.ToString());
            }
            catch { }
        }
    }

    // ---------------------------------------------------------------- chat commands
    [ChatCommandHandler]
    public static class RankingsCommands
    {
        // 12-11-2026 fix (server-side, 1.0.0): no shortCut arguments. Eco registers the method name AND the shortcut as global keys, so
        // [ChatCommand(..., "rank")] on method Rank crashed the server start ("same key has already been added. Key: rank"),
        // and the shortcut "help" would clash with vanilla /help. Command and sub command names now come from the method names.
        static RankingsPlugin P => RankingsPlugin.Obj;

        [ChatCommand("Liberiania Rankings: live leaderboards. Try /rank top, /rank board, /rank list", ChatAuthorizationLevel.User)]
        public static void Rank(User user) => Help(user);

        [ChatSubCommand("Rank", "Explains the rankings and all commands", ChatAuthorizationLevel.User)]
        public static void Help(User user)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Commands</b> (separate options with commas)");
            sb.AppendLine("/rank top <category>, <week|month|alltime>, <total|rise|low>, <1-10>  shows a list");
            sb.AppendLine("/rank top leastreputation  lowest reputation first (same as /rank top reputation, alltime, low; also leastculture)");
            sb.AppendLine("/rank list  all categories");
            sb.AppendLine("/rank me  your own places");
            sb.AppendLine("/rank board <category>, <period>, <total|rise|low>, <1-10>  turns the sign you stand next to into a live ranking board (your sign, or admin)");
            sb.AppendLine("/rank board me, <category>, <period>, <total|rise>, <1-10>  same, with your own place highlighted (or /rank board me for all your places)");
            sb.AppendLine("/rank board property  shows the property the sign stands on: value, power now / this week / this month");
            sb.AppendLine("/rank boardgov <on|off>  count government accounts and land on that board (money, wealth, land)");
            sb.AppendLine("/rank boardoff  stop the board next to you;  /rank boards  all boards");
            sb.AppendLine("/rank pot <account name>, <currency>, <1st 2nd 3rd ...>  links a prize pot to the board next to you (you must manage that account)");
            sb.AppendLine("/rank potoff  removes the prize pot;  /rank winners  hall of fame");
            sb.AppendLine("/rank optout | optin  hide or show yourself in all lists");
            sb.AppendLine();
            sb.AppendLine("Counting started on " + P.Data.StartedAt + ". Periods end on Monday 00:00 (week) and on the 1st (month). <i>total</i> = amount in the period or current standing, <i>rise</i> = growth in the period, <i>low</i> = lowest first (zero values left out; no winners or prizes).");
            sb.AppendLine("Prizes: " + (P.Settings.PrizesEnabled ? "on" : "off (test period)") + ". Money only comes from a prize pot that someone filled, never from nowhere.");
            user.Player?.OpenInfoPanel("Liberiania Rankings", sb.ToString(), "LiberianiaRankings");
        }

        [ChatSubCommand("Rank", "All ranking categories", ChatAuthorizationLevel.User)]
        public static void List(User user)
        {
            var sb = new StringBuilder();
            foreach (var c in RankingsPlugin.Categories.Where(P.Enabled))
                sb.AppendLine($"<b>{c.Key}</b> ({string.Join(", ", c.Aliases)}): {c.Title}. <size=85%>{c.Description}" + (c.Kind == CatKind.Standing && !c.PeriodIsGrowth ? " · current standing (rise = growth this week/month)" : " · counted per week/month") + (c.GovCapable ? " · government optional" : "") + "</size>");
            user.Player?.OpenInfoPanel("Ranking categories", sb.ToString(), "LiberianiaRankings");
        }

        static string Norm(string s, string[] allowed, string def)
        {
            s = (s ?? "").Trim().ToLowerInvariant();
            if (s == "maand") s = "month"; if (s == "altijd" || s == "all") s = "alltime"; if (s == "totaal") s = "total"; if (s == "stijging" || s == "groei" || s == "growth") s = "rise";
            if (s is "lowest" or "bottom" or "least" or "laagst" or "laag" or "minst" or "minste" or "onderaan") s = "low";
            return allowed.Contains(s) ? s : def;
        }
        // 1.2.0: shortcut categories for lowest-first lists, e.g. /rank top leastreputation
        static void LowShortcut(ref string category, ref string mode)
        {
            string k = (category ?? "").Trim().ToLowerInvariant();
            if (k is "leastreputation" or "lowreputation" or "lowrep" or "minstereputatie") { category = "reputation"; mode = "low"; }
            else if (k is "leastculture" or "lowculture" or "minstecultuur") { category = "culture"; mode = "low"; }
        }
        static int TopN(string s, int def) => int.TryParse((s ?? "").Trim(), out var n) ? Math.Max(1, Math.Min(10, n)) : def;

        [ChatSubCommand("Rank", "Shows a ranking: /rank top <category>, <week|month|alltime>, <total|rise|low>, <1-10>", ChatAuthorizationLevel.User)]
        public static void Top(User user, string category = "total", string period = "week", string mode = "total", string top = "10")
        {
            LowShortcut(ref category, ref mode);
            var c = RankingsPlugin.FindCategory(category);
            if (c == null || !P.Enabled(c)) { user.Player?.InfoBoxLocStr("Unknown category. Type /rank list"); return; }
            period = Norm(period, new[] { "week", "month", "alltime" }, "week");
            mode = Norm(mode, new[] { "total", "rise", "low" }, "total");
            if (mode == "low" && c.Kind == CatKind.Allround) { user.Player?.InfoBoxLocStr("The all-round score has no lowest-first list."); return; }
            var b = new RankBoard { Category = c.Key, Period = period, Mode = mode, Top = TopN(top, 10) };
            var text = P.BoardText(b);
            RankEntity me; lock (RankingsPlugin.Lock) P.Data.Entities.TryGetValue(RankingsPlugin.UserKey(user), out me);
            if (me != null && c.Kind != CatKind.Allround) text += "\n\nYou: " + RankingsPlugin.Fmt(P.Value(me, c, period, mode));
            user.Player?.OpenInfoPanel("Ranking", text, "LiberianiaRankings");
        }

        [ChatSubCommand("Rank", "Your own places in all lists", ChatAuthorizationLevel.User)]
        public static void Me(User user)
        {
            var sb = new StringBuilder();
            string key = RankingsPlugin.UserKey(user);
            foreach (var c in RankingsPlugin.Categories.Where(x => P.Enabled(x) && !x.Deeds))
            {
                string period = c.Kind == CatKind.Standing ? "alltime" : "week";
                var rows = P.Rank(c, period, "total", 1000, false);
                var mine = rows.FirstOrDefault(r => r.Key == key);
                sb.AppendLine($"{c.Title}: " + (mine == null ? "-" : $"#{mine.Place} ({RankingsPlugin.Fmt(mine.Value)})") + (c.Kind == CatKind.Standing ? "" : " this week"));
            }
            user.Player?.OpenInfoPanel("Your rankings", sb.ToString(), "LiberianiaRankings");
        }

        static WorldObject NearestSign(User user, out string error)
        {
            error = null;
            WorldObject best = null; float bestDist = 8f;
            foreach (var wo in Eco.Shared.IoC.ServiceHolder<IWorldObjectManager>.Obj.All)
            {
                if (wo == null || wo.IsDestroyed || wo.GetComponent<CustomTextComponent>() == null) continue;
                float d = System.Numerics.Vector3.Distance(wo.Position, user.Position);
                if (d < bestDist) { bestDist = d; best = wo; }
            }
            if (best == null) { error = "Stand within 8 m of a sign with a text field (for example a Huge Steel Sign)."; return null; }
            if (!user.IsAdmin && !(best.Owners?.ContainsUser(user) ?? false)) { error = "That sign is not yours."; return null; }
            return best;
        }

        static RankBoard BoardAt(User user, out WorldObject wo)
        {
            wo = NearestSign(user, out var err);
            if (wo == null) { user.Player?.InfoBoxLocStr(err); return null; }
            string id = wo.ObjectID.ToString();
            lock (RankingsPlugin.Lock) return P.Data.Boards.FirstOrDefault(b => b.ObjectId == id);
        }

        [ChatSubCommand("Rank", "Makes the sign next to you a live ranking board: /rank board <category>, <period>, <total|rise|low>, <1-10>", ChatAuthorizationLevel.User)]
        public static void Board(User user, string category = "total", string period = "week", string mode = "total", string top = "5", string extra = "")
        {
            string first = (category ?? "").Trim().ToLowerInvariant();
            bool personal = first is "me" or "mij" or "ik" or "my";
            bool property = first is "property" or "perceel" or "deed" or "plot";
            if (personal) { category = period; period = mode; mode = top; top = string.IsNullOrWhiteSpace(extra) ? "5" : extra; }
            LowShortcut(ref category, ref mode);
            RankCategory c = null;
            bool summary = personal && (string.IsNullOrWhiteSpace(category) || category.Trim().ToLowerInvariant() is "all" or "alles" or "week");
            if (!property && !summary)
            {
                c = RankingsPlugin.FindCategory(category);
                if (c == null || !P.Enabled(c)) { user.Player?.InfoBoxLocStr("Unknown category. Type /rank list"); return; }
                if (c.Kind == CatKind.Allround && Norm(mode, new[] { "total", "rise", "low" }, "total") == "low") { user.Player?.InfoBoxLocStr("The all-round score has no lowest-first list."); return; }
            }
            var wo = NearestSign(user, out var err);
            if (wo == null) { user.Player?.InfoBoxLocStr(err); return; }
            string id = wo.ObjectID.ToString();
            RankBoard b;
            lock (RankingsPlugin.Lock)
            {
                b = P.Data.Boards.FirstOrDefault(x => x.ObjectId == id);
                if (b == null)
                {
                    if (!user.IsAdmin && P.Data.Boards.Count(x => x.OwnerId == user.Id) >= P.Settings.MaxBoardsPerPlayer) { user.Player?.InfoBoxLocStr($"You already have {P.Settings.MaxBoardsPerPlayer} ranking boards."); return; }
                    b = new RankBoard { ObjectId = id, OwnerId = user.Id, OwnerName = user.Name };
                    P.Data.Boards.Add(b);
                }
                b.PropertyBoard = property;
                b.PersonalUserId = personal ? user.Id : 0;
                b.PersonalName = personal ? user.Name : "";
                b.Category = property ? "property" : summary ? "all" : c.Key;
                b.Period = Norm(period, new[] { "week", "month", "alltime" }, "week");
                b.Mode = Norm(mode, new[] { "total", "rise", "low" }, "total");
                b.Top = TopN(top, 5);
                b.Location = wo.Position3i.ToString();
            }
            P.MarkDirty();
            P.RefreshBoards();
            string what = property ? "property board (this deed: value and power)" : summary ? "your personal rankings" : $"{c.TitleFor(b.Mode)}, {b.Period}, {b.Mode}, top {b.Top}" + (personal ? ", with your own place" : "");
            user.Player?.InfoBoxLocStr($"Ranking board set: {what}. It updates itself every minute.");
        }

        [ChatSubCommand("Rank", "Government accounts and land on the board next to you: /rank boardgov on|off", ChatAuthorizationLevel.User)]
        public static void BoardGov(User user, string onOff = "on")
        {
            var b = BoardAt(user, out _); if (b == null) { user.Player?.InfoBoxLocStr("No ranking board here. Use /rank board first."); return; }
            b.IncludeGov = onOff.Trim().ToLowerInvariant() is "on" or "aan" or "yes" or "ja" or "true";
            P.MarkDirty(); P.RefreshBoards();
            user.Player?.InfoBoxLocStr("Government " + (b.IncludeGov ? "counts" : "does not count") + " on this board (only for money, wealth and land).");
        }

        [ChatSubCommand("Rank", "Stops the ranking board next to you", ChatAuthorizationLevel.User)]
        public static void BoardOff(User user)
        {
            var b = BoardAt(user, out var wo); if (b == null) { user.Player?.InfoBoxLocStr("No ranking board here."); return; }
            lock (RankingsPlugin.Lock) P.Data.Boards.Remove(b);
            P.MarkDirty();
            user.Player?.InfoBoxLocStr("This sign is a normal sign again (the last text stays until you edit it).");
        }

        [ChatSubCommand("Rank", "All ranking boards", ChatAuthorizationLevel.User)]
        public static void Boards(User user)
        {
            var sb = new StringBuilder();
            lock (RankingsPlugin.Lock)
                foreach (var b in P.Data.Boards)
                    sb.AppendLine($"{b.Category}, {b.Period}, {b.Mode}, top {b.Top}{(b.IncludeGov ? ", gov" : "")} · {b.OwnerName} · {b.Location}" + (b.PotAccountId != 0 ? $" · pot {b.PotAccountName}: {b.Prizes} {b.PotCurrency}" : ""));
            user.Player?.OpenInfoPanel("Ranking boards", sb.Length == 0 ? "No boards yet. Stand next to a sign and type /rank board" : sb.ToString(), "LiberianiaRankings");
        }

        [ChatSubCommand("Rank", "Prize pot for the board next to you: /rank pot <account name>, <currency>, <1st 2nd 3rd ...>", ChatAuthorizationLevel.User)]
        public static void Pot(User user, string account, string currency, string prizes)
        {
            var b = BoardAt(user, out _); if (b == null) { user.Player?.InfoBoxLocStr("No ranking board here. Use /rank board first."); return; }
            var acc = BankAccountManager.Obj.Accounts.FirstOrDefault(a => string.Equals(a.Name, (account ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
            if (acc == null) { user.Player?.InfoBoxLocStr("Bank account not found (use its exact name)."); return; }
            if (!user.IsAdmin && !acc.CanAccess(user, AccountAccess.Manage, false)) { user.Player?.InfoBoxLocStr("You must be a manager of that account."); return; }
            var cur = CurrencyManager.Currencies.FirstOrDefault(x => string.Equals(x.Name, (currency ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
            if (cur == null) { user.Player?.InfoBoxLocStr("Currency not found (use its exact name)."); return; }
            var amounts = (prizes ?? "").Split(new[] { ' ', ';', '/' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => float.TryParse(x, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : -1f).ToList();
            if (amounts.Count == 0 || amounts.Count > 10 || amounts.Any(a => a < 0)) { user.Player?.InfoBoxLocStr("Prizes: up to 10 amounts separated by spaces, e.g. 100 50 25"); return; }
            lock (RankingsPlugin.Lock)
            {
                b.PotAccountId = acc.Id; b.PotAccountName = acc.Name; b.PotCurrency = cur.Name;
                b.Prizes = string.Join(" ", amounts.Select(a => a.ToString("0.##", CultureInfo.InvariantCulture)));
            }
            P.MarkDirty(); P.RefreshBoards();
            user.Player?.InfoBoxLocStr($"Prize pot linked: {acc.Name}, {b.Prizes} {cur.Name} per period. Balance now {RankingsPlugin.Fmt(acc.GetCurrencyHoldingVal(cur))}. " +
                (P.Settings.PrizesEnabled ? "Prizes are on." : "Prizes are still off (test period); an admin turns them on."));
        }

        [ChatSubCommand("Rank", "Removes the prize pot from the board next to you", ChatAuthorizationLevel.User)]
        public static void PotOff(User user)
        {
            var b = BoardAt(user, out _); if (b == null) { user.Player?.InfoBoxLocStr("No ranking board here."); return; }
            lock (RankingsPlugin.Lock) { b.PotAccountId = 0; b.PotAccountName = ""; b.Prizes = ""; b.PotCurrency = ""; }
            P.MarkDirty(); P.RefreshBoards();
            user.Player?.InfoBoxLocStr("Prize pot removed.");
        }

        [ChatSubCommand("Rank", "Hall of fame: earlier winners", ChatAuthorizationLevel.User)]
        public static void Winners(User user)
        {
            List<string> h; lock (RankingsPlugin.Lock) h = P.Data.History.ToList();
            user.Player?.OpenInfoPanel("Hall of fame", h.Count == 0 ? "No winners yet." : string.Join("\n", h.AsEnumerable().Reverse().Take(60)), "LiberianiaRankings");
        }

        [ChatSubCommand("Rank", "Hide yourself in all lists", ChatAuthorizationLevel.User)]
        public static void OptOut(User user) => SetOpt(user, true);
        [ChatSubCommand("Rank", "Show yourself in all lists again", ChatAuthorizationLevel.User)]
        public static void OptIn(User user) => SetOpt(user, false);
        static void SetOpt(User user, bool v)
        {
            lock (RankingsPlugin.Lock)
            {
                if (!P.Data.Entities.TryGetValue(RankingsPlugin.UserKey(user), out var e)) { e = new RankEntity { Name = user.Name }; P.Data.Entities[RankingsPlugin.UserKey(user)] = e; }
                e.OptOut = v;
            }
            P.MarkDirty();
            user.Player?.InfoBoxLocStr(v ? "You are hidden in all ranking lists (your numbers are still counted)." : "You are visible in the ranking lists again.");
        }

        // ---- admin
        [ChatCommand("Liberiania Rankings admin", ChatAuthorizationLevel.Admin)]
        public static void RankAdmin(User user) => user.Player?.InfoBoxLocStr("/rankadmin prizes on|off, /rankadmin scan, /rankadmin endweek, /rankadmin endmonth, /rankadmin removeboard (next to you)");

        [ChatSubCommand("RankAdmin", "Turns prize payouts on or off", ChatAuthorizationLevel.Admin)]
        public static void Prizes(User user, string onOff)
        {
            P.Settings.PrizesEnabled = onOff.Trim().ToLowerInvariant() is "on" or "aan" or "true" or "yes" or "ja";
            P.SaveSettings();
            user.Player?.InfoBoxLocStr("Prizes " + (P.Settings.PrizesEnabled ? "ON" : "OFF"));
        }

        [ChatSubCommand("RankAdmin", "Scans all standings now", ChatAuthorizationLevel.Admin)]
        public static void Scan(User user) { P.Scan(); P.RefreshBoards(); P.Export(); user.Player?.InfoBoxLocStr("Scanned."); }

        [ChatSubCommand("RankAdmin", "Ends the week now (winners, prizes if on, counters reset)", ChatAuthorizationLevel.Admin)]
        public static void EndWeek(User user) { P.ForceEnd("week"); user.Player?.InfoBoxLocStr("Week closed."); }

        [ChatSubCommand("RankAdmin", "Ends the month now", ChatAuthorizationLevel.Admin)]
        public static void EndMonth(User user) { P.ForceEnd("month"); user.Player?.InfoBoxLocStr("Month closed."); }

        [ChatSubCommand("RankAdmin", "Removes the ranking board next to you, whoever made it", ChatAuthorizationLevel.Admin)]
        public static void RemoveBoard(User user) => BoardOff(user);
    }

}
