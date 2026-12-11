// Commands. The normal way in is /casinos: a menu with pop-up screens. The rest is for people who prefer typing and for admins.
// /casinos has no sub commands on purpose: Eco shows its own list of sub commands for a command that has them.
namespace LiberianiaCasino
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.Localization;

    [ChatCommandHandler]
    public static class CasinoMenuCommand
    {
        [ChatCommand("Liberiania Casino: opens the casino menu (lotteries, your casino, gambling tax)", ChatAuthorizationLevel.User)]
        public static void Casinos(User user) { var b = LiberianiaCasino.Casinos.AccessBlocked(user); if (b != null) { user.Player?.MsgLocStr(b); return; } CasinoMenu.Open(user); }
    }

    [ChatCommandHandler]
    public static class CasinoCommands
    {
        static void Say(User u, string text) { try { u.Player?.MsgLocStr(text); } catch { } }
        static void Panel(User u, string title, string text) { try { u.Player?.OpenInfoPanel(title, text, "LiberianiaCasino"); } catch { Say(u, text); } }
        static double Num(string s) => double.TryParse((s ?? "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : double.NaN;

        [ChatCommand("Liberiania Casino commands. The menu: /casinos", ChatAuthorizationLevel.User)]
        public static void Casino(User user) => Help(user);

        [ChatSubCommand("Casino", "How the casino works", ChatAuthorizationLevel.User)]
        public static void Help(User user) => Panel(user, "Liberiania Casino", new StringBuilder()
            .AppendLine("<b>Type /casinos for the menu.</b> Commands for typing:")
            .AppendLine("/casino lotteries · /casino lottery <name> · /casino buy <lottery>, <tickets>")
            .AppendLine("/casino open <name>, <your bank account (empty = new)> · /casino account <casino>, <bank account> · /casino profit <casino>, <account for your share>")
            .AppendLine("/casino startlottery <casino>, <lottery name>, <ticket price>, <owner share %>, <when: 24 | 20:00 | sat 20:00>, <prizes e.g. 70/20/10>")
            .AppendLine("/casino booth <lottery> (stand next to your sign) · /casino books <casino> · /casino payowed <casino>")
            .AppendLine("/casino closelottery <lottery> (refunds the tickets) · /casino close <casino> · /casino tax")
            .ToString());

        [ChatSubCommand("Casino", "Lists the lotteries", ChatAuthorizationLevel.User)]
        public static void Lotteries(User user)
        {
            string text;
            lock (CasinoPlugin.Lock)
                text = CasinoPlugin.Data.Lotteries.Where(l => !l.Closed).Select(l => l.Name + ": pot " + LiberianiaCasino.Casinos.Money(l.Pot) + ", ticket " + LiberianiaCasino.Casinos.Money(l.TicketPrice) + ", draw " + LiberianiaCasino.Casinos.DrawTimeText(l)).DefaultIfEmpty("No lotteries yet.").Aggregate((a, b) => a + "\n" + b);
            Panel(user, "Lotteries", text);
        }

        [ChatSubCommand("Casino", "Shows one lottery", ChatAuthorizationLevel.User)]
        public static void Lottery(User user, string name)
        {
            var l = LiberianiaCasino.Casinos.FindLottery(name);
            if (l == null) { Say(user, "Lottery not found. /casino lotteries"); return; }
            Panel(user, l.Name, LiberianiaCasino.Casinos.LotteryInfo(l, user));
        }

        [ChatSubCommand("Casino", "Buys lottery tickets: /casino buy <lottery>, <tickets>", ChatAuthorizationLevel.User)]
        public static void Buy(User user, string lottery, int tickets = 1) => Say(user, LiberianiaCasino.Casinos.BuyTickets(user, LiberianiaCasino.Casinos.FindLottery(lottery), tickets));

        [ChatSubCommand("Casino", "Opens a casino: /casino open <name>, <bank account you manage (empty = a new one)>, <currency (optional)>", ChatAuthorizationLevel.User)]
        public static void Open(User user, string name, string account = "", string currency = "") => Say(user, LiberianiaCasino.Casinos.OpenCasino(user, name, currency, account));

        [ChatSubCommand("Casino", "Starts a lottery: /casino startlottery <casino>, <name>, <ticket price>, <owner share %>, <when: 24 or 20:00 or sat 20:00>, <prizes 70/20/10>", ChatAuthorizationLevel.User)]
        public static void StartLottery(User user, string casino, string name, string price, string share, string when, string prizes = "100")
        {
            var split = LiberianiaCasino.Casinos.ParseSplit(prizes);
            if (split == null) { Say(user, "Prizes: write percentages like 100 or 70/20/10."); return; }
            var w = LiberianiaCasino.Casinos.ParseWhen(when);
            if (w == null) { Say(user, "When: hours between draws (24), a time (20:00) or days and a time (sat 20:00, mon,thu 19:30)."); return; }
            Say(user, LiberianiaCasino.Casinos.StartLottery(user, LiberianiaCasino.Casinos.FindCasino(casino), name, Num(price), Num(share), w, split));
        }

        [ChatSubCommand("Casino", "Where your share (profit) goes after each draw: /casino profit <casino>, <account (empty = stays in the casino)>", ChatAuthorizationLevel.User)]
        public static void Profit(User user, string casino, string account = "") => Say(user, LiberianiaCasino.Casinos.SetProfitAccount(user, LiberianiaCasino.Casinos.FindCasino(casino), account));

        [ChatSubCommand("Casino", "Uses another bank account you manage for your casino: /casino account <casino>, <account name>", ChatAuthorizationLevel.User)]
        public static void Account(User user, string casino, string account) => Say(user, LiberianiaCasino.Casinos.ChangeAccount(user, LiberianiaCasino.Casinos.FindCasino(casino), account));

        [ChatSubCommand("Casino", "Makes the sign next to you a booth of your lottery", ChatAuthorizationLevel.User)]
        public static void Booth(User user, string lottery) => Say(user, LiberianiaCasino.Casinos.AddBooth(user, LiberianiaCasino.Casinos.FindLottery(lottery)));

        [ChatSubCommand("Casino", "The books of your casino", ChatAuthorizationLevel.User)]
        public static void Books(User user, string casino)
        {
            var c = LiberianiaCasino.Casinos.FindCasino(casino);
            if (c == null || !LiberianiaCasino.Casinos.IsOwner(c, user)) { Say(user, "Casino not found, or not yours."); return; }
            Panel(user, c.Name, LiberianiaCasino.Casinos.CasinoBooks(c));
        }

        [ChatSubCommand("Casino", "Pays prizes your casino still owes", ChatAuthorizationLevel.User)]
        public static void PayOwed(User user, string casino) => Say(user, LiberianiaCasino.Casinos.PayOwed(user, LiberianiaCasino.Casinos.FindCasino(casino)));

        [ChatSubCommand("Casino", "Closes a lottery and refunds its tickets", ChatAuthorizationLevel.User)]
        public static void CloseLottery(User user, string lottery) => Say(user, LiberianiaCasino.Casinos.CloseLottery(user, LiberianiaCasino.Casinos.FindLottery(lottery)));

        [ChatSubCommand("Casino", "Closes your casino", ChatAuthorizationLevel.User)]
        public static void Close(User user, string casino) => Say(user, LiberianiaCasino.Casinos.CloseCasino(user, LiberianiaCasino.Casinos.FindCasino(casino)));

        [ChatSubCommand("Casino", "The gambling tax on this server", ChatAuthorizationLevel.User)]
        public static void Tax(User user) => Panel(user, "Gambling tax", LiberianiaCasino.Casinos.TaxText());
    }

    [ChatCommandHandler]
    public static class CasinoAdminCommands
    {
        static void Say(User u, string text) { try { u.Player?.MsgLocStr(text); } catch { } }

        [ChatCommand("Liberiania Casino admin: status, enable, open, taxaccount, drawnow", ChatAuthorizationLevel.Admin)]
        public static void CasinoAdmin(User user)
        {
            var s = CasinoPlugin.Settings;
            Say(user, "Casino " + CasinoPlugin.Version + ": " + (s.Enabled ? "on" : "off") + (s.AdminsOnly ? ", admins only" : ", open to everyone") + ", laws " + (s.UseEcoLaws ? "on" : "off") +
                      ", tax account \"" + s.TaxAccountName + "\", " + s.TaxRules.Count(r => r.Enabled) + " tax rules. Settings: Configs/LiberianiaCasino.eco.");
        }

        [ChatSubCommand("CasinoAdmin", "Switches the casino on or off", ChatAuthorizationLevel.Admin)]
        public static void Enable(User user, bool on) { CasinoPlugin.Settings.Enabled = on; CasinoPlugin.SaveSettings(); Say(user, "Casino " + (on ? "on." : "off.")); }

        [ChatSubCommand("CasinoAdmin", "Open for everyone (on) or admins only (off)", ChatAuthorizationLevel.Admin)]
        public static void Open(User user, bool on) { CasinoPlugin.Settings.AdminsOnly = !on; CasinoPlugin.SaveSettings(); Say(user, on ? "The casino is open for everyone." : "The casino is for admins only."); }

        [ChatSubCommand("CasinoAdmin", "Sets the government account that receives the gambling tax", ChatAuthorizationLevel.Admin)]
        public static void TaxAccount(User user, string accountName)
        {
            CasinoPlugin.Settings.TaxAccountName = (accountName ?? "").Trim(); CasinoPlugin.SaveSettings();
            Say(user, "Tax account set to \"" + CasinoPlugin.Settings.TaxAccountName + "\". It must be a government account; tax kept aside is paid within a minute.");
        }

        [ChatSubCommand("CasinoAdmin", "Draws a lottery now (for tests)", ChatAuthorizationLevel.Admin)]
        public static void DrawNow(User user, string lottery) => Say(user, LiberianiaCasino.Casinos.Draw(LiberianiaCasino.Casinos.FindLottery(lottery)));
    }
}
