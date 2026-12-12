// The casino menu: pop-up screens with buttons instead of chat commands. /casinos opens it.
namespace LiberianiaCasino
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.UI;
    using Eco.Shared.Localization;

    public static class CasinoMenu
    {
        public static void Open(User user)
        {
            var p = user?.Player;
            if (p == null) return;
            Task.Run(async () =>
            {
                try { await Main(p, user); }
                catch (Exception e) { CasinoPlugin.Note("menu failed for " + user.Name + ": " + e.Message); }
            });
        }

        // ---------- helpers
        static async Task<int> Pick(Player p, string text, List<string> options)
        {
            try { int i = await p.OptionBox(Localizer.DoStr(text), options); return i >= 0 && i < options.Count ? i : -1; }
            catch (Exception e) { CasinoPlugin.Note("menu pop-up failed: " + e.Message); return -1; }
        }
        static async Task<string> Ask(Player p, string question, string preset = "")
        {
            try { var s = await p.InputString(Localizer.DoStr(question), Localizer.DoStr(preset)); return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }
            catch { return null; }
        }
        static async Task<double?> AskNumber(Player p, string question, double preset)
        {
            var s = await Ask(p, question, Casinos.Money(preset));
            return s != null && double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : (double?)null;
        }
        static Task Show(Player p, string text) => Pick(p, text, new List<string> { "OK" });

        // ---------- screens
        static async Task Main(Player p, User user)
        {
            while (true)
            {
                var here = Casinos.LotteryHere(user);
                var opts = new List<string>();
                var acts = new List<Func<Task<bool>>>();
                if (here != null) { opts.Add("🎟️ " + here.Name + " (booth here)"); acts.Add(async () => { await LotteryScreen(p, user, here); return true; }); }
                opts.Add("🎟️ All lotteries"); acts.Add(async () => { await AllLotteries(p, user); return true; });
                opts.Add("🏛️ My casino"); acts.Add(async () => { await MyCasinos(p, user); return true; });
                opts.Add("📜 Gambling tax and town laws"); acts.Add(async () => { await Show(p, Casinos.TaxText()); return true; });
                opts.Add("Close"); acts.Add(() => Task.FromResult(false));
                int i = await Pick(p, "<b>Liberiania Casino</b>\nLotteries run by players. Every bet is an ordinary bank transfer; gambling tax and town laws apply.", opts);
                if (i < 0 || !await acts[i]()) return;
            }
        }

        static async Task AllLotteries(Player p, User user)
        {
            List<Lottery> list;
            lock (CasinoPlugin.Lock) list = CasinoPlugin.Data.Lotteries.Where(l => !l.Closed).OrderBy(l => l.Name).ToList();
            if (list.Count == 0) { await Show(p, "No lotteries yet. A casino owner starts one under \"My casino\"."); return; }
            // Eco's own list window (like the registrar lists), with an Open button per lottery. Falls back to the pop-up.
            var items = list.Select(l => (l.Name + " · jackpot " + Casinos.Money(Casinos.Prizes(l)) + " · ticket " + Casinos.Money(l.TicketPrice) + " · draw " + Casinos.DrawTimeText(l),
                                          "Open", (Action<Player>)(pl => Task.Run(async () => { try { await LotteryScreen(pl, user, l); } catch (Exception e) { CasinoPlugin.Note("menu failed: " + e.Message); } })))).ToList();
            if (NativeList.Show(user, "Lotteries", items)) return;
            var opts = list.Select(l => l.Name + " · pot " + Casinos.Money(l.Pot) + " · draw " + Casinos.DrawTimeText(l)).ToList();
            opts.Add("Back");
            int i = await Pick(p, "Choose a lottery.", opts);
            if (i < 0 || i >= list.Count) return;
            await LotteryScreen(p, user, list[i]);
        }

        static async Task LotteryScreen(Player p, User user, Lottery l)
        {
            while (true)
            {
                var opts = new List<string> { "Buy 1 ticket", "Buy 5 tickets", "Buy 10 tickets", "Buy another number", "Back" };
                int i = await Pick(p, Casinos.LotteryInfo(l, user), opts);
                int n = i switch { 0 => 1, 1 => 5, 2 => 10, _ => 0 };
                if (i == 3) { var v = await AskNumber(p, "How many tickets?", 1); n = v.HasValue ? (int)Math.Floor(v.Value) : 0; if (n <= 0) continue; }
                if (n <= 0) return;
                double cost = n * l.TicketPrice;
                int ok = await Pick(p, "Buy " + n + " ticket(s) of " + l.Name + " for " + Casinos.Money(cost) + "?\nThe money goes to the casino's account and into the pot.", new List<string> { "Yes, buy", "No" });
                if (ok != 0) continue;
                await Show(p, Casinos.BuyTickets(user, l, n));
            }
        }

        static async Task MyCasinos(Player p, User user)
        {
            while (true)
            {
                List<Casino> mine;
                lock (CasinoPlugin.Lock) mine = (user.IsAdmin ? CasinoPlugin.Data.Casinos.Where(c => !c.Closed) : Casinos.OwnedBy(user)).ToList();
                var opts = mine.Select(c => c.Name + (string.IsNullOrEmpty(c.Suspended) ? "" : " ⚠ " + c.Suspended)).ToList();
                opts.Add("➕ Open a new casino"); opts.Add("Back");
                int i = await Pick(p, mine.Count == 0 ? "You do not run a casino yet." : "Your casinos.", opts);
                if (i < 0 || i == opts.Count - 1) return;
                if (i == mine.Count)
                {
                    var name = await Ask(p, "Name of your casino (3 to 40 characters)");
                    if (name == null) continue;
                    var accounts = Casinos.UsableAccounts(user);
                    var companies = CompanyLink.All();
                    var aopts = accounts.Select(a => companies.FirstOrDefault(x => x.AccountId == a.Id) is CompanyLink.CompanyInfo co ? "🏭 For company " + co.Name + " (its account; its board runs the casino)" : "Use my account \"" + a.Name + "\"").ToList();
                    aopts.Add("Make a new account \"" + name + " (casino)\""); aopts.Add("Cancel");
                    int ai = await Pick(p, "Which bank account does the casino use?\nTicket money goes in and prizes are paid from it. Choose a company you are on the board of: the casino then belongs to that company, its whole board runs it and your share is company profit (shared by the company's wages and payouts). Or use your own account, or make a new one.", aopts);
                    if (ai < 0 || ai == aopts.Count - 1) continue;
                    string accountName = ai < accounts.Count ? accounts[ai].Name : "";
                    int go = await Pick(p, "Open casino \"" + name + "\" with " + (accountName == "" ? "a new account" : "account \"" + accountName + "\"") + "?\nTown laws can forbid casinos or ask for a licence.", new List<string> { "Yes, open it", "No" });
                    if (go == 0) await Show(p, Casinos.OpenCasino(user, name, "", accountName));
                    continue;
                }
                await CasinoScreen(p, user, mine[i]);
            }
        }

        static async Task CasinoScreen(Player p, User user, Casino c)
        {
            while (true)
            {
                List<Lottery> lotteries;
                lock (CasinoPlugin.Lock) lotteries = CasinoPlugin.Data.Lotteries.Where(l => l.CasinoId == c.Id && !l.Closed).ToList();
                var opts = lotteries.Select(l => "🎟️ " + l.Name).ToList();
                opts.AddRange(new[] { "➕ Start a lottery", "📒 Books", "💰 Pay owed prizes", "💸 Where my profit goes", "🏦 Use another bank account", "Close this casino", "Back" });
                int i = await Pick(p, Casinos.CasinoBooks(c), opts);
                if (i < 0 || i == opts.Count - 1) return;
                if (i < lotteries.Count) { await OwnerLotteryScreen(p, user, lotteries[i]); continue; }
                switch (i - lotteries.Count)
                {
                    case 0: await StartLotteryWizard(p, user, c); break;
                    case 1: await Show(p, Casinos.CasinoBooks(c)); break;
                    case 2: await Show(p, Casinos.PayOwed(user, c)); break;
                    case 3:
                        {
                            var own = new List<string>();
                            try { own.Add(user.BankAccount.Name); } catch { }
                            foreach (var a in Casinos.UsableAccounts(user)) if (!own.Contains(a.Name)) own.Add(a.Name);
                            var popts = new List<string> { "Keep it in the casino account" };
                            var cos = CompanyLink.All();
                            popts.AddRange(own.Select(n => cos.FirstOrDefault(x => Casinos.AccountIdByName(n) == x.AccountId) is CompanyLink.CompanyInfo co ? "Pay it to company " + co.Name : "Pay it to \"" + n + "\""));
                            popts.Add("Cancel");
                            int pi = await Pick(p, "Your share of each draw is your profit (the % you set per lottery, 0% is fine too).\nWhere should it go after each draw? Money needed for running lotteries always stays in the casino.", popts);
                            if (pi == 0) await Show(p, Casinos.SetProfitAccount(user, c, ""));
                            else if (pi > 0 && pi <= own.Count) await Show(p, Casinos.SetProfitAccount(user, c, own[pi - 1]));
                            break;
                        }
                    case 4:
                        {
                            var accounts = Casinos.UsableAccounts(user);
                            if (accounts.Count == 0) { await Show(p, "You manage no other bank account that can be used. Make one in the bank (Economy → Bank accounts) first."); break; }
                            var aopts = accounts.Select(a => a.Name).ToList(); aopts.Add("Cancel");
                            int ai = await Pick(p, "Which account should the casino use from now on?", aopts);
                            if (ai >= 0 && ai < accounts.Count) await Show(p, Casinos.ChangeAccount(user, c, accounts[ai].Name));
                            break;
                        }
                    case 5:
                        if (await Pick(p, "Close " + c.Name + "? Its bank account stays as a normal account.", new List<string> { "Yes, close", "No" }) == 0) { await Show(p, Casinos.CloseCasino(user, c)); return; }
                        break;
                }
            }
        }

        static async Task OwnerLotteryScreen(Player p, User user, Lottery l)
        {
            var opts = new List<string> { "Make the sign next to me a booth", "Change ticket price, share, time or prizes", "Close this lottery (refunds tickets)", "Back" };
            int i = await Pick(p, Casinos.LotteryInfo(l, user), opts);
            if (i == 0) await Show(p, Casinos.AddBooth(user, l));
            else if (i == 1) { var v = await Values(p, l.TicketPrice, l.CasinoCutPercent, LotterySchedule.Of(l), l.Split); if (v != null) await Show(p, Casinos.ChangeLottery(user, l, v.Value.price, v.Value.cut, v.Value.when, v.Value.split)); }
            else if (i == 2 && await Pick(p, "Close " + l.Name + "? Everyone who bought a ticket this round gets the money back.", new List<string> { "Yes, close", "No" }) == 0) await Show(p, Casinos.CloseLottery(user, l));
        }

        static async Task StartLotteryWizard(Player p, User user, Casino c)
        {
            var name = await Ask(p, "Name of the lottery (3 to 40 characters)", c.Name + " Lotto");
            if (name == null) return;
            var v = await Values(p, 10, Math.Min(10, CasinoPlugin.Settings.MaxCasinoCutPercent), new LotterySchedule { AtTime = "20:00" }, new List<double> { 100 });
            if (v == null) return;
            var s = v.Value;
            int go = await Pick(p, "Start " + name + "?\nTicket " + Casinos.Money(s.price) + ", your share (profit) " + Casinos.Money(s.cut) + "%, draw " + s.when.Describe() + ", prizes " + string.Join("/", s.split.Select(Casinos.Money)) + "%.", new List<string> { "Yes, start", "No" });
            if (go == 0) await Show(p, Casinos.StartLottery(user, c, name, s.price, s.cut, s.when, s.split));
        }

        static async Task<(double price, double cut, LotterySchedule when, List<double> split)?> Values(Player p, double price0, double cut0, LotterySchedule when0, List<double> split0)
        {
            var S = CasinoPlugin.Settings;
            var price = await AskNumber(p, "Ticket price (" + Casinos.Money(S.MinTicketPrice) + " to " + Casinos.Money(S.MaxTicketPrice) + ")", price0); if (price == null) return null;
            var cut = await AskNumber(p, "Your share as owner (your profit), in % of each round's ticket money. 0 is fine too (0 to " + Casinos.Money(S.MaxCasinoCutPercent) + ")", cut0); if (cut == null) return null;
            int h = await Pick(p, "When is the draw? (server time, the same as the time in Discord for players in the Netherlands)", new List<string> { "Every day at a set time", "On certain days at a set time", "Every number of hours" });
            LotterySchedule when;
            if (h == 0 || h == 1)
            {
                var at = await Ask(p, "Draw time, for example 20:00", when0.Fixed ? when0.AtTime : "20:00"); if (at == null) return null;
                string days = "";
                if (h == 1) { days = await Ask(p, "Which days? For example sat, or mon,thu (also: ma, di, wo, do, vr, za, zo)", when0.Fixed ? when0.Days : "sat"); if (days == null) return null; }
                when = new LotterySchedule { AtTime = at, Days = days };
            }
            else if (h == 2)
            {
                var hours = await AskNumber(p, "Hours between draws (" + Casinos.Money(S.MinDrawHours) + " to " + Casinos.Money(S.MaxDrawHours) + ")", when0.Fixed ? 24 : when0.Hours); if (hours == null) return null;
                when = new LotterySchedule { Hours = hours.Value };
            }
            else return null;
            int sp = await Pick(p, "Prizes", new List<string> { "One winner takes all", "Three prizes: 70% / 20% / 10%", "My own split" });
            List<double> split = sp switch { 0 => new List<double> { 100 }, 1 => new List<double> { 70, 20, 10 }, 2 => Casinos.ParseSplit(await Ask(p, "Percentages that add up to 100, e.g. 50/30/20", string.Join("/", split0.Select(Casinos.Money)))), _ => null };
            if (split == null) return null;
            var err = Casinos.CheckLottery(price.Value, cut.Value, when, split);
            if (err != null) { await Show(p, err); return null; }
            return (price.Value, cut.Value, when, split);
        }
    }

    /// <summary>Eco's own list window (ViewEditor + ButtonList, as the game uses for registrar lists). Returns false when it cannot be shown.</summary>
    public static class NativeList
    {
        public static bool Show(User user, string title, List<(string Text, string Button, Action<Player> Act)> items)
        {
            if (user?.Player?.Client == null) return false; // only for players who are online
            try
            {
                var list = new Eco.Gameplay.UI.ButtonList();
                list.Title = Localizer.NotLocalizedStr(title);
                list.List.Set(items.Select(i => new Eco.Gameplay.UI.ButtonListEntry { Title = Localizer.NotLocalizedStr(i.Text), ButtonText = i.Button, Handle = i.Act }).ToList());
                list.ApplyClickedEvent = (pl, o) => { try { Eco.Gameplay.Systems.ViewEditor.CloseForUser(user, Eco.Gameplay.Systems.ViewEditor.WindowType.Simple); ((o as Eco.Gameplay.UI.ButtonListEntry)?.Handle as Action<Player>)?.Invoke(pl); } catch (Exception e) { CasinoPlugin.Note("list click failed: " + e.Message); } };
                list.DeletedClickedEvent = (pl, o) => { };
                list.SecondaryClickedEvent = (pl, o) => { };
                Eco.Gameplay.Systems.ViewEditor.Edit(user, list, null, null, string.Empty, null, title, Eco.Gameplay.Systems.ViewEditor.WindowType.Simple);
                return true;
            }
            catch (Exception e) { CasinoPlugin.Note("list window failed, using the pop-up: " + e.Message); return false; }
        }
    }
}
