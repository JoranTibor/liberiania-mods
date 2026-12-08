// Broken Parts Fix Pack - for Beekeeping (dead Queen Bees). Safe to keep without the Beekeeping mod.
// Beekeeping mod (ondulas): a dead Queen Bee is a broken PartItem with stack size 1, no repair and
// no salvage value. Players ended up with chests full of dead queens they could not get rid of.
// Every 10 minutes this turns every dead (broken) Queen Bee in player inventories and in storage
// containers into 1 Spoiled Food (compostable, has a salvage value, accepted by garbage bins).
// The hive's own part slot is not touched (PartsComponent is not a StorageComponent): the player
// takes the dead queen out as before, and it becomes Spoiled Food at the next check.
// The Beekeeping mod is matched by type name, so this file compiles and runs without it.
namespace BrokenPartsFixPack
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Mods.TechTree;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class DeadQueenBeeToSpoiledFood : IModInit
    {
        public const bool Enabled = true;
        const string QueenTypeName = "QueenBeeItem";
        static readonly TimeSpan FirstRun = TimeSpan.FromMinutes(7);
        static readonly TimeSpan Period = TimeSpan.FromMinutes(10);
        static Timer timer;
        static int running;

        public static void PostInitialize()
        {
            if (!Enabled) return;
            try
            {
                timer = new Timer(_ => Run(), null, FirstRun, Period);
                Log.WriteLine(Localizer.DoStr("[BrokenPartsFixPack] Dead Queen Bee check active (every 10 min)."));
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[BrokenPartsFixPack] Dead Queen Bee check failed to start: " + e.Message)); }
        }

        static bool IsDeadQueen(ItemStack s) =>
            s?.Item is DurabilityItem d && d.GetType().Name == QueenTypeName && (d.Broken || d.GetDurability() <= 0f);

        static int Convert(Inventory inv)
        {
            if (inv == null) return 0;
            int n = 0;
            foreach (var sub in inv.AllInventories.Append(inv).Distinct())
                foreach (var stack in sub.Stacks.Where(IsDeadQueen).ToList())
                {
                    try { stack.ReplaceStack(Item.Get<SpoiledFoodItem>(), Math.Max(1, stack.Quantity), true, null); n++; }
                    catch (Exception e) { Log.WriteLine(Localizer.DoStr("[BrokenPartsFixPack] Dead Queen Bee: replace failed: " + e.Message)); }
                }
            return n;
        }

        static void Run()
        {
            if (Interlocked.Exchange(ref running, 1) == 1) return;
            try
            {
                int total = 0;
                foreach (var user in UserManager.Users.ToList())
                    try { total += Convert(user.Inventory?.ToolbarBackpack); } catch { }
                foreach (var obj in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
                    try
                    {
                        var storage = obj.GetComponent<StorageComponent>();
                        if (storage != null) total += Convert(storage.Inventory);
                    }
                    catch { }
                if (total > 0) Log.WriteLine(Localizer.DoStr($"[BrokenPartsFixPack] {total} dead Queen Bee(s) turned into Spoiled Food."));
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[BrokenPartsFixPack] Dead Queen Bee error: " + e.Message)); }
            finally { Interlocked.Exchange(ref running, 0); }
        }
    }
}
