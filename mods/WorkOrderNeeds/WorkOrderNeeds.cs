// Work Order Needs 1.1.0 — one chat command that adds up the ingredients your running work orders still need.
//   /workneeds        work orders you started (on any table)
//   /workneeds all    also every work order on tables you own (for shop and factory owners)
//   /workneeds sheet  (or "sheet all") also writes the list onto a Shopping list sheet in your inventory
//                     (optional add-on for the Shopping List mod by bushusuper / EcoPulse; without that mod
//                     the command just says so). The sheet is overwritten with the current needs.
// 1.1.0 (19-11-2026): Shopping List sheet support (via reflection: no hard dependency).
// Server-side only (UserCode), no client download, no settings, no background work (only runs when the command is typed).
// Made for Liberiania [Sv Liber] by cowork (Claude) for JoranTibor, 18-11-2026. Idea: JoranTibor (#mod-suggestions, 13-11-2026).
// Credits: uses Eco's own work order data (WorkOrder.IngredientsRemaningInAllIterations, Strange Loop Games); no code copied.
// Command name: /workneeds (no shortcut; a shortcut equal to another command name stops the server start).
namespace Liberiania.WorkOrderNeeds
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Localization;

    [ChatCommandHandler]
    public static class WorkOrderNeedsCommands
    {
        const int MaxOrdersListed = 40;

        [ChatCommand("Adds up the ingredients your running work orders still need. /workneeds, /workneeds all (also orders on your own tables), /workneeds sheet (write it on your Shopping list sheet)", ChatAuthorizationLevel.User)]
        public static void WorkNeeds(User user, string scope = "")
        {
            var words = (scope ?? "").ToLowerInvariant().Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            bool all = words.Any(w => w is "all" or "alles" or "tables" or "tafels");
            bool sheet = words.Any(w => w is "sheet" or "list" or "lijst" or "shopping" or "blad");
            var totals = new Dictionary<string, (ItemRepresentation rep, int qty)>();
            var perOrder = new List<string>();
            int orders = 0;

            foreach (var wo in Eco.Shared.IoC.ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
            {
                if (wo == null || wo.IsDestroyed) continue;
                CraftingComponent crafting;
                try { crafting = wo.GetComponent<CraftingComponent>(); } catch { continue; }
                if (crafting?.WorkOrders == null) continue;
                bool myTable = all && (wo.Owners?.ContainsUser(user) ?? false);
                foreach (var order in crafting.WorkOrders.ToList())
                {
                    try
                    {
                        if (order == null || order.State == WorkOrderState.Finished || order.State == WorkOrderState.Cancelled) continue;
                        if (order.Owner != user && !myTable) continue;
                        var remaining = order.IngredientsRemaningInAllIterations()?.Where(s => s?.StackObject != null && s.Quantity > 0).ToList();
                        if (remaining == null || remaining.Count == 0) continue;
                        orders++;
                        foreach (var s in remaining)
                        {
                            string key = s.StackObject.Name ?? s.StackObject.DisplayName.ToString();
                            totals[key] = totals.TryGetValue(key, out var t) ? (t.rep, t.qty + s.Quantity) : (s.StackObject, s.Quantity);
                        }
                        if (perOrder.Count < MaxOrdersListed)
                            perOrder.Add($"{wo.UILink()}: {order.RecipeFriendlyName} ({order.UncraftedQuantity} left) — " +
                                         string.Join(", ", remaining.Select(s => s.StackObject.UILinkAndNumber(s.Quantity).ToString())));
                    }
                    catch { }
                }
            }

            var sb = new StringBuilder();
            if (orders == 0)
            {
                sb.AppendLine(all ? "No running work orders that still need ingredients (yours or on your tables)." : "None of your running work orders still needs ingredients.");
                if (!all) sb.AppendLine("Tip: /workneeds all also counts the work orders on tables you own.");
            }
            else
            {
                sb.AppendLine($"<b>Still needed for {orders} work order{(orders == 1 ? "" : "s")}</b>" + (all ? " (yours and on your tables)" : ""));
                foreach (var t in totals.Values.OrderByDescending(x => x.qty))
                    sb.AppendLine("  " + t.rep.UILinkAndNumber(t.qty));
                sb.AppendLine();
                sb.AppendLine("<b>Per work order</b>");
                foreach (var line in perOrder) sb.AppendLine("  " + line);
                if (orders > perOrder.Count) sb.AppendLine($"  ... and {orders - perOrder.Count} more");
                sb.AppendLine();
                sb.AppendLine("<size=80%>Tags (for example Wood) can be filled with any item of that tag. Counts include all remaining iterations.</size>");
            }
            if (sheet) sb.Insert(0, WriteToSheet(user, totals.Values.OrderByDescending(x => x.qty).ToList()) + "\n\n");
            user.Player?.OpenInfoPanel("Work order needs", sb.ToString(), "WorkOrderNeeds");
        }

        // Optional Shopping List (EcoPulse, by bushusuper) support. The sheet stores its list in the serialized
        // string field "_shoppingList", one line per entry: "ItemName::Display name::IsValid::Quantity"
        // (same format as the mod's own SLSerializer). Tags (e.g. Wood) are written as an invalid/free-text line.
        const string SheetTypeName = "ShoppingListSheetItem";
        static string WriteToSheet(User user, List<(ItemRepresentation rep, int qty)> needs)
        {
            try
            {
                var inv = user.Inventory?.ToolbarBackpack;
                var stack = inv == null ? null : inv.AllInventories.Append(inv).SelectMany(i => i.Stacks)
                    .FirstOrDefault(st => st?.Item != null && st.Item.GetType().Name == SheetTypeName);
                if (stack == null)
                    return "<color=#FFB000>No Shopping list sheet found in your toolbar or backpack.</color> Craft one at a Shopping List Table (Shopping List mod by bushusuper) to use /workneeds sheet.";
                var field = stack.Item.GetType().GetField("_shoppingList", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null || field.FieldType != typeof(string))
                    return "<color=#FF6060>This version of the Shopping List mod is not supported.</color>";
                var sb = new StringBuilder();
                foreach (var (rep, qty) in needs)
                {
                    string display = (rep.DisplayName.ToString() ?? "").Replace("::", ":");
                    if (rep is Item item) sb.AppendLine($"{item.Name}::{display}::True::{qty}");
                    else sb.AppendLine($"{rep.Name}::Any {display}::False::{qty}");
                }
                field.SetValue(stack.Item, sb.ToString());
                stack.ReplaceStack(stack.Item, stack.Quantity, true, user); // let the inventory save/sync the change
                return needs.Count == 0
                    ? "Your Shopping list sheet was cleared (nothing needed)."
                    : $"<b>Written to your Shopping list sheet</b> ({needs.Count} line{(needs.Count == 1 ? "" : "s")}, old list replaced).";
            }
            catch (Exception e) { return "<color=#FF6060>Could not write the Shopping list sheet:</color> " + e.Message; }
        }
    }
}
