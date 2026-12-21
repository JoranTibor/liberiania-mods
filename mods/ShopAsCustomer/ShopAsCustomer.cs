// Shop As Customer 1.0.0 - buy from (and sell to) a store you manage yourself, as a normal customer.
// Eco shows everyone with full access to a store (owners, board members, deed managers, mayors...) the management screen,
// so they can never buy there. This mod adds the chat command /customer: stand next to the store and buy or sell through
// Eco's own trade code (prices, stock, limits, taxes, laws, trade journal and notifications all work as normal).
// Server-side only, no client download, no overrides. Idea: Tibor (Liberiania [Sv Liber]), #suggestions 17-12-2026.
// Made by JoranTibor for Liberiania [Sv Liber]. Open source (MIT): https://github.com/JoranTibor/liberiania-mods
// Support the server on Ko-fi (voluntary, never any in-game advantage): https://ko-fi.com/jorantibor
namespace ShopAsCustomer
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Store;
    using Eco.Gameplay.Components.Store.Internal;
    using Eco.Gameplay.Economy;
    using Eco.Gameplay.GameActions;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class ShopAsCustomerConfig
    {
        /// <summary>How close (in metres) a player must stand to the store.</summary>
        public float MaxDistance { get; set; } = 10f;
        /// <summary>true = only players with full access to the store may use /customer there (owners, managers). Everyone else uses the normal store screen.</summary>
        public bool OnlyForStoreManagers { get; set; } = true;
        /// <summary>Write every trade made through /customer to the server log.</summary>
        public bool LogTrades { get; set; } = true;
    }

    public class ShopAsCustomerPlugin : IModKitPlugin, IInitializablePlugin, IConfigurablePlugin
    {
        public const string Version = "1.0.0";
        public static ShopAsCustomerPlugin Instance { get; private set; }
        readonly PluginConfig<ShopAsCustomerConfig> config = new("ShopAsCustomer");
        static readonly ShopAsCustomerConfig Defaults = new();
        public static ShopAsCustomerConfig Config => Instance?.config?.Config ?? Defaults;

        public IPluginConfig PluginConfig => this.config;
        public ThreadSafeAction<object, string> ParamChanged { get; set; } = new();
        public object GetEditObject() => this.config.Config;
        public void OnEditObjectChanged(object o, string param) { try { this.config.SaveAsync().Wait(); } catch { } }
        public string GetCategory() => Localizer.DoStr("Mods");
        public string GetStatus() => "Shop As Customer " + Version;
        public override string ToString() => "Shop As Customer";

        public ShopAsCustomerPlugin() { Instance = this; }

        public void Initialize(TimedTask timer)
        {
            try { this.config.SaveAsync().Wait(); } catch { }
            Log.WriteLine(Localizer.DoStr($"[ShopAsCustomer] {Version} loaded: /customer within {Config.MaxDistance:0} m, " + (Config.OnlyForStoreManagers ? "for store managers" : "for everyone")));
        }
    }

    /// <summary>The trading logic, public so it can be tested and reused.</summary>
    public static class CustomerTrade
    {
        static readonly ConcurrentDictionary<int, int> ChosenAccount = new();   // user id -> bank account id (until the server restarts)

        public static StoreComponent NearestStore(User user, out string error)
        {
            error = null;
            StoreComponent best = null;
            float bestDist = ShopAsCustomerPlugin.Config.MaxDistance;
            foreach (var wo in ServiceHolder<IWorldObjectManager>.Obj.All)
            {
                if (wo == null || wo.IsDestroyed) continue;
                var store = wo.GetComponent<StoreComponent>();
                if (store == null) continue;
                float d = System.Numerics.Vector3.Distance(wo.Position, user.Position);
                if (d <= bestDist) { bestDist = d; best = store; }
            }
            if (best == null) { error = $"Stand within {ShopAsCustomerPlugin.Config.MaxDistance:0} m of a store."; return null; }
            if (ShopAsCustomerPlugin.Config.OnlyForStoreManagers && !user.IsAdmin && !IsManager(best, user))
            { error = $"You don't manage {best.Parent.Name}: open it the normal way to buy or sell there."; return null; }
            return best;
        }

        public static bool IsManager(StoreComponent store, User user)
        {
            try { return ServiceHolder<Eco.Gameplay.Auth.IAuthManager>.Obj.IsAuthorized(store.Parent, user, Eco.Shared.Items.AccessType.FullAccess, null, out _); }
            catch { return store.Parent.Owners?.ContainsUser(user) ?? false; }
        }

        public static BankAccount Account(User user)
        {
            if (ChosenAccount.TryGetValue(user.Id, out var id))
            {
                var acc = BankAccountManager.Obj.Accounts.FirstOrDefault(a => a.Id == id);
                if (acc != null && acc.CanAccess(user)) return acc;
            }
            return BankAccountManager.Obj.GetPersonalBankAccount(user.Name);
        }

        public static string SetAccount(User user, string name)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0 || name.Equals("personal", StringComparison.OrdinalIgnoreCase))
            {
                ChosenAccount.TryRemove(user.Id, out _);
                return "You now pay with your personal account (" + Account(user)?.Name + ").";
            }
            var acc = BankAccountManager.Obj.Accounts.FirstOrDefault(a => string.Equals(a.Name, name, StringComparison.OrdinalIgnoreCase))
                   ?? BankAccountManager.Obj.Accounts.FirstOrDefault(a => a.Name != null && a.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0 && a.CanAccess(user));
            if (acc == null) return $"No bank account called \"{name}\".";
            if (!acc.CanAccess(user)) return $"You have no access to {acc.Name}.";
            ChosenAccount[user.Id] = acc.Id;
            return $"You now pay with {acc.Name} (until the server restarts; /customer account personal to switch back).";
        }

        static IEnumerable<TradeOffer> Offers(StoreComponent store, bool buying) =>
            (buying ? store.StoreData.SellOffers : store.StoreData.BuyOffers).Where(o => o != null && (o.Stack?.Item != null || o.IsTagOffer));

        static string OfferName(TradeOffer o) => o.IsTagOffer ? o.Tag.DisplayName.NotTranslated + " (any)" : o.Stack.Item.DisplayName.NotTranslated;

        static int InStock(StoreComponent store, TradeOffer o)
        {
            try
            {
                var stacks = ((IHasTradeOffers)store).StockInventories.SelectMany(i => i.Stacks).Where(s => s?.Item != null);
                return o.IsTagOffer ? stacks.Where(s => s.Item.Tags().Contains(o.Tag)).Sum(s => s.Quantity)
                                    : stacks.Where(s => s.Item.GetType() == o.Stack.Item.GetType()).Sum(s => s.Quantity);
            }
            catch { return -1; }
        }

        static string Money(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

        public static string List(User user, StoreComponent store)
        {
            var sb = new StringBuilder();
            var acc = Account(user);
            sb.AppendLine($"{store.Parent.Name}: " + (store.OnOff?.On == true ? "open" : "CLOSED") + $", currency {store.Currency?.Name ?? "none"}. You pay with {acc?.Name ?? "no account"}.");
            sb.AppendLine();
            sb.AppendLine("The store SELLS (you buy: /customer buy <nr or item>, <amount>)");
            int n = 0;
            foreach (var o in Offers(store, true)) { n++; sb.AppendLine($"  {n}. {OfferName(o)}: {Money(o.Price)} each, {InStock(store, o)} in stock" + (o.ShouldLimit ? $", sells down to {o.Limit}" : "")); }
            if (n == 0) sb.AppendLine("  nothing");
            sb.AppendLine();
            sb.AppendLine("The store BUYS (you sell: /customer sell <nr or item>, <amount>)");
            n = 0;
            foreach (var o in Offers(store, false)) { n++; sb.AppendLine($"  {n}. {OfferName(o)}: {Money(o.Price)} each" + (o.ShouldLimit ? $", wants up to {o.Limit}" : "")); }
            if (n == 0) sb.AppendLine("  nothing");
            return sb.ToString();
        }

        static TradeOffer Find(StoreComponent store, bool buying, string what, out string error)
        {
            error = null;
            what = (what ?? "").Trim();
            var list = Offers(store, buying).ToList();
            if (int.TryParse(what, NumberStyles.Integer, CultureInfo.InvariantCulture, out var nr))
            {
                if (nr >= 1 && nr <= list.Count) return list[nr - 1];
                error = $"There is no number {nr}: see /customer list."; return null;
            }
            var hits = list.Where(o => string.Equals(OfferName(o), what, StringComparison.OrdinalIgnoreCase)).ToList();
            if (hits.Count == 0) hits = list.Where(o => OfferName(o).IndexOf(what, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (hits.Count == 1) return hits[0];
            error = hits.Count == 0 ? $"The store does not {(buying ? "sell" : "buy")} \"{what}\": see /customer list."
                                    : $"\"{what}\" fits {hits.Count} offers ({string.Join(", ", hits.Take(5).Select(OfferName))}); use the number from /customer list.";
            return null;
        }

        /// <summary>Buys (buying = true) or sells through the store's own trade code. dryRun only checks.</summary>
        public static Result Trade(User user, StoreComponent store, bool buying, string what, int amount, bool dryRun = false)
        {
            if (amount <= 0) return Result.FailLocStr("Give an amount of 1 or more.");
            var offer = Find(store, buying, what, out var err);
            if (offer == null) return Result.FailLocStr(err);
            var acc = Account(user);
            if (acc == null) return Result.FailLocStr("You have no bank account to pay with: /customer account <name>.");
            if (store.BankAccount != null && acc.Id == store.BankAccount.Id)
                return Result.FailLocStr($"{acc.Name} is also the store's own account, so the trade would pay itself. Choose another account: /customer account <name>.");
            if (store.OnOff == null || !store.OnOff.On) return Result.FailLocStr("Cannot trade: the store is closed.");
            if (!store.Parent.Enabled) return Result.FailLocStr("Cannot trade: the store is not in a valid state (see its status tab).");

            var data = new PurchaseData
            {
                Customer = user,
                Currency = store.Currency,
                StoreAccount = store.BankAccount,
                CustomerAccount = acc,
                Buying = new Dictionary<TradeOffer, int>(),
                Selling = new Dictionary<TradeOffer, int>(),
            };
            (buying ? data.Buying : data.Selling)[offer] = amount;
            var shop = (IHasTradeOffers)store;
            var pack = shop.PerformTradeInPack(data, null);
            if (dryRun) pack.PackFlags |= PackFlags.DryRun;
            else shop.AnnounceTrade(data, pack, true);
            var result = pack.TryPerform(user);
            if (!dryRun && result.Success && ShopAsCustomerPlugin.Config.LogTrades)
                Log.WriteLine(Localizer.DoStr($"[ShopAsCustomer] {user.Name} {(buying ? "bought" : "sold")} {amount} x {OfferName(offer)} at {store.Parent.Name} ({Money(offer.Price)} each, account {acc.Name})"));
            if (!dryRun && result.Success)
                return Result.Succeed(Localizer.DoStr($"{(buying ? "Bought" : "Sold")} {amount} x {OfferName(offer)} {(buying ? "from" : "to")} {store.Parent.Name} for {Money(offer.GetTotalPriceFor(amount))} {store.Currency?.Name} (account {acc.Name})."));
            return result;
        }
    }

    [ChatCommandHandler]
    public static class ShopAsCustomerCommands
    {
        [ChatCommand("Buy from or sell to a store you manage yourself, as a normal customer. Stand next to the store.", ChatAuthorizationLevel.User)]
        public static void Customer(User user) { }

        [ChatSubCommand("Customer", "What the store next to you sells and buys, with numbers", ChatAuthorizationLevel.User)]
        public static void List(User user)
        {
            var store = CustomerTrade.NearestStore(user, out var err);
            if (store == null) { user.MsgLocStr(err); return; }
            user.Player?.OpenInfoPanel("Shop as customer", CustomerTrade.List(user, store).Replace("\n", "<br>"), "ShopAsCustomer");
        }

        [ChatSubCommand("Customer", "Buy from the store next to you: /customer buy <number or item>, <amount>", ChatAuthorizationLevel.User)]
        public static void Buy(User user, string item, int amount = 1) => Do(user, true, item, amount);

        [ChatSubCommand("Customer", "Sell to the store next to you: /customer sell <number or item>, <amount>", ChatAuthorizationLevel.User)]
        public static void Sell(User user, string item, int amount = 1) => Do(user, false, item, amount);

        [ChatSubCommand("Customer", "Choose the bank account you pay with: /customer account <name> (or: personal)", ChatAuthorizationLevel.User)]
        public static void Account(User user, string name = "") => user.MsgLocStr(string.IsNullOrWhiteSpace(name) ? "You pay with " + (CustomerTrade.Account(user)?.Name ?? "no account") + ". Change it: /customer account <name>." : CustomerTrade.SetAccount(user, name));

        static void Do(User user, bool buying, string item, int amount)
        {
            var store = CustomerTrade.NearestStore(user, out var err);
            if (store == null) { user.MsgLocStr(err); return; }
            var r = CustomerTrade.Trade(user, store, buying, item, amount);
            var msg = r.Message.NotTranslated;
            user.MsgLocStr(string.IsNullOrWhiteSpace(msg) ? (r.Success ? (buying ? "Bought." : "Sold.") : "The trade did not go through.") : msg);
        }
    }
}
