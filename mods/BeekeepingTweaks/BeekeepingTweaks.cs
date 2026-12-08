// Beekeeping Tweaks 1.1.1 - an add-on for the Beekeeping mod by ondulas (https://mod.io/g/eco/m/beekeeping).
// Made for the Liberiania server (Eco 0.14.2.1). Free to use, change and share; please keep the credit to ondulas.
//
// What it does (every part can be switched off or tuned in Configs/BeekeepingTweaks.eco,
// or in the server GUI under Mods > Beekeeping Tweaks):
//   1. Queen Bee lasts longer. The Queen Bee in a Bee Hive / Small Bee Hive is a part that loses durability
//      while the hive works. QueenWearMultiplier 0.1 = a queen lasts 10x longer than in the base mod (1 = base mod).
//   2. Hive storage keeps food fresh longer (HiveShelfLifeMultiplier, 2 = twice as long).
//   3. Dead Queen Bees turn into Spoiled Food. A dead queen can't be repaired or recycled, so players ended up with
//      chests full of them. Every few minutes every broken Queen Bee in player inventories and storage becomes
//      1 Spoiled Food (compost, garbage, or Bee Eggs with recipe 4).
//   4. New recipe at both hives: 20 Spoiled Food -> 2 Bee Eggs.
//   5. Sunflower gets the tag "Petals", so it works in the Bee Pollen (Petals) recipe.
//   6. Wild hive spawn guard. When the mod spawns a new wild hive (Occupied Swarm) it is checked:
//        - not in a busy area: Eco's own Player Activity world layer (the one animals and spawns use) may not be
//          above MaxPlayerActivity on average within ActivityRadius
//        - not in the desert biome (Eco's Desert Biome layer above MaxDesertBiome)
//        - at least MinPlantsNearby plants within PlantCheckRadius (no bare rock or cleared land)
//      A hive that fails is moved to a random good spot within RelocateRadius, or removed if there is none.
//      Hives a player makes from a Vacant Swarm with Royal Jelly are never touched.
//      Admin commands: /beetweaks checkwild - how many existing wild hives would fail the checks (changes nothing);
//                      /beetweaks here      - activity, desert and plant values where you stand (to tune the settings).
//
// Everything that belongs to the Beekeeping mod is found by type name, so this file compiles without the mod's DLL.
// If the Beekeeping mod is missing, the add-on does nothing and writes one line to the server log.
namespace BeekeepingAddon
{
    using System;
    using System.Collections;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Mods.TechTree;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Math;
    using Eco.Simulation;
    using Eco.Simulation.WorldLayers;
    using Eco.Simulation.WorldLayers.Layers;
    using Eco.World;
    using Eco.World.Blocks;

    [Localized]
    public class BeekeepingTweaksConfig
    {
        [LocDescription("Queen Bee wear in player hives. 1 = Beekeeping mod default, 0.1 = queen lasts 10x longer, 0 = never wears out.")]
        public float QueenWearMultiplier { get; set; } = 0.1f;

        [LocDescription("Shelf life multiplier for items stored in Bee Hives (1 = normal storage, 2 = twice as long).")]
        public float HiveShelfLifeMultiplier { get; set; } = 2f;

        [LocDescription("Turn dead (broken) Queen Bees in inventories and storage into Spoiled Food.")]
        public bool ConvertDeadQueens { get; set; } = true;

        [LocDescription("Minutes between dead Queen Bee checks.")]
        public int DeadQueenCheckMinutes { get; set; } = 10;

        [LocDescription("Check new wild hives (Occupied Swarm) and move them away from busy areas and bare land.")]
        public bool SpawnGuardEnabled { get; set; } = true;

        [LocDescription("Radius in blocks over which Eco's Player Activity layer is averaged around a new wild hive.")]
        public int ActivityRadius { get; set; } = 20;

        [LocDescription("Highest allowed average Player Activity (0-1) around a new wild hive. Lower = hives stay further from busy areas. Use /beetweaks here to see values.")]
        public float MaxPlayerActivity { get; set; } = 0.1f;

        [LocDescription("Highest allowed Desert Biome value (0-1) at a new wild hive. 0.5 = no hives where the land is mostly desert.")]
        public float MaxDesertBiome { get; set; } = 0.5f;

        [LocDescription("Radius in blocks in which plants are counted around a new wild hive.")]
        public int PlantCheckRadius { get; set; } = 12;

        [LocDescription("Minimum number of plants within PlantCheckRadius. Fewer (desert, rock, cleared land) = hive is moved.")]
        public int MinPlantsNearby { get; set; } = 15;

        [LocDescription("How far (blocks) a rejected wild hive may be moved. If no good spot is found it is removed.")]
        public int RelocateRadius { get; set; } = 80;

        [LocDescription("Number of random spots tried when moving a rejected wild hive.")]
        public int RelocateAttempts { get; set; } = 60;
    }

    internal static class Bee
    {
        public const string Ns = "Beekeeping.Server.";
        public const string WildHive = Ns + "OccupiedSauvageBeehiveObject";
        public const string VacantHive = Ns + "VacantSauvageBeehiveObject";
        public static readonly HashSet<string> PlayerHives = new() { Ns + "BeeHiveObject", Ns + "SmallBeeHiveObject" };

        public static Type FindType(string fullName) =>
            AppDomain.CurrentDomain.GetAssemblies().Select(a => { try { return a.GetType(fullName, false); } catch { return null; } }).FirstOrDefault(t => t != null);

        public static void Log(string msg) => Eco.Shared.Logging.Log.WriteLine(Localizer.DoStr("[BeekeepingTweaks] " + msg));
    }

    public class BeekeepingTweaksPlugin : IModKitPlugin, IInitializablePlugin, IConfigurablePlugin
    {
        public static BeekeepingTweaksPlugin Instance { get; private set; }
        readonly PluginConfig<BeekeepingTweaksConfig> config = new("BeekeepingTweaks");
        public static BeekeepingTweaksConfig Config => Instance?.config?.Config ?? new BeekeepingTweaksConfig();
        public IPluginConfig PluginConfig => this.config;
        public ThreadSafeAction<object, string> ParamChanged { get; set; } = new();
        public object GetEditObject() => this.config.Config;
        public void OnEditObjectChanged(object o, string param) { this.SaveConfig(); this.ApplyAllHives(); }

        string status = "Starting";
        public string GetCategory() => Localizer.DoStr("Mods");
        public string GetStatus() => this.status;
        public override string ToString() => "Beekeeping Tweaks";

        // Broken Parts Fix Pack (same author) has the same dead-queen check. If it is installed, that one does the job
        // and this add-on skips its own, so the two never work on the same stack at the same time.
        static readonly string[] OtherConverters = { "BrokenPartsFixPack.DeadQueenBeeToSpoiledFood", "Liberiania.Beekeeping.DeadQueenBeeToSpoiledFood" };
        static string otherQueenConverter; static bool otherChecked;
        static string OtherQueenConverter
        {
            get
            {
                if (!otherChecked) { otherQueenConverter = OtherConverters.FirstOrDefault(n => Bee.FindType(n) != null); otherChecked = true; }
                return otherQueenConverter;
            }
        }

        Timer deadQueenTimer;
        int deadQueenRunning;
        volatile bool guardReady;
        readonly ConcurrentDictionary<Vector3i, DateTime> vacantPositions = new();
        int moved, removed, accepted, converted;

        public void Initialize(TimedTask timer)
        {
            Instance = this;
            try { this.config.SaveAsync().Wait(); } catch { }
            if (Bee.FindType(Bee.WildHive) == null && Bee.FindType(Bee.Ns + "BeeHiveObject") == null)
            {
                this.status = "Beekeeping mod not found - nothing to do";
                Bee.Log("Beekeeping mod not found, add-on inactive.");
                return;
            }
            WorldObjectManager.WorldObjectAddedEvent.Add((wo, user) => this.OnAdded(wo));
            Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromMinutes(2));
                try
                {
                    foreach (var wo in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
                        if (wo?.GetType().FullName == Bee.VacantHive) this.vacantPositions[wo.Position3i] = DateTime.UtcNow;
                }
                catch { }
                this.guardReady = true;
                while (true)
                {
                    this.ApplyAllHives();
                    await Task.Delay(TimeSpan.FromMinutes(30));
                }
            });
            if (OtherQueenConverter != null) Bee.Log("Dead Queen Bee check is done by " + OtherQueenConverter.Split('.')[0] + "; this add-on skips its own.");
            var minutes = TimeSpan.FromMinutes(Math.Max(1, Config.DeadQueenCheckMinutes));
            this.deadQueenTimer = new Timer(_ => this.ConvertDeadQueens(), null, TimeSpan.FromMinutes(7), minutes);
            this.status = "Running";
        }

        void OnAdded(WorldObject wo)
        {
            try
            {
                var name = wo?.GetType().FullName;
                if (name == null) return;
                if (Bee.PlayerHives.Contains(name)) { ApplyHive(wo); return; }
                if (name == Bee.VacantHive) { this.vacantPositions[wo.Position3i] = DateTime.UtcNow; return; }
                if (name != Bee.WildHive || !this.guardReady || !Config.SpawnGuardEnabled) return;
                var pos = wo.Position3i;
                // A Vacant Swarm with Royal Jelly turns into an Occupied Swarm on the same spot: that one is the player's.
                if (this.vacantPositions.TryRemove(pos, out _)) return;
                // Let the mod finish its own bookkeeping (it registers the position after ForceAdd returns).
                Task.Run(async () => { await Task.Delay(TimeSpan.FromSeconds(15)); this.Guard(wo, pos); });
            }
            catch (Exception e) { Bee.Log("OnAdded: " + e.Message); }
        }

        // ---------- 1 + 2: queen wear and shelf life ----------
        void ApplyAllHives()
        {
            try
            {
                int n = 0;
                foreach (var wo in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
                    if (wo != null && Bee.PlayerHives.Contains(wo.GetType().FullName) && ApplyHive(wo)) n++;
                this.status = $"Queen wear x{Config.QueenWearMultiplier} on {n} hives; spawn guard: {this.accepted} ok, {this.moved} moved, {this.removed} removed; dead queens converted: {this.converted}";
            }
            catch (Exception e) { Bee.Log("ApplyAllHives: " + e.Message); }
        }

        static bool ApplyHive(WorldObject wo)
        {
            try
            {
                var c = Config;
                var parts = wo.GetComponent<PartsComponent>();
                if (parts != null && parts.DecayMultiplier != c.QueenWearMultiplier) parts.DecayMultiplier = c.QueenWearMultiplier;
                foreach (var storage in wo.Components.OfType<PublicStorageComponent>())
                    if (storage.ShelfLifeMultiplier != c.HiveShelfLifeMultiplier) storage.ShelfLifeMultiplier = c.HiveShelfLifeMultiplier;
                return true;
            }
            catch { return false; }
        }

        // ---------- 3: dead queens -> spoiled food ----------
        static bool IsDeadQueen(ItemStack s) =>
            s?.Item is DurabilityItem d && d.GetType().Name == "QueenBeeItem" && (d.Broken || d.GetDurability() <= 0f);

        static int ConvertInventory(Inventory inv)
        {
            if (inv == null) return 0;
            int n = 0;
            foreach (var sub in inv.AllInventories.Append(inv).Distinct())
                foreach (var stack in sub.Stacks.Where(IsDeadQueen).ToList())
                {
                    try { stack.ReplaceStack(Item.Get<SpoiledFoodItem>(), Math.Max(1, stack.Quantity), true, null); n++; }
                    catch (Exception e) { Bee.Log("Dead queen replace failed: " + e.Message); }
                }
            return n;
        }

        void ConvertDeadQueens()
        {
            if (!Config.ConvertDeadQueens || OtherQueenConverter != null) return;
            if (Interlocked.Exchange(ref this.deadQueenRunning, 1) == 1) return;
            try
            {
                int total = 0;
                foreach (var user in UserManager.Users.ToList())
                    try { total += ConvertInventory(user.Inventory?.ToolbarBackpack); } catch { }
                foreach (var obj in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
                    try { var s = obj.GetComponent<StorageComponent>(); if (s != null) total += ConvertInventory(s.Inventory); } catch { }
                if (total > 0) { this.converted += total; Bee.Log($"{total} dead Queen Bee(s) turned into Spoiled Food."); }
            }
            catch (Exception e) { Bee.Log("Dead queen check: " + e.Message); }
            finally { Interlocked.Exchange(ref this.deadQueenRunning, 0); }
        }

        // ---------- 6: wild hive spawn guard ----------
        static WorldLayer Layer(string name) { try { return WorldLayerManager.Obj?.GetLayer(name); } catch { return null; } }

        public static float AverageLayer(string name, Vector3i pos, int radius)
        {
            var layer = Layer(name);
            if (layer == null) return 0f;
            float sum = 0f; int n = 0;
            for (int dx = -radius; dx <= radius; dx += 5)
                for (int dz = -radius; dz <= radius; dz += 5)
                {
                    if (dx * dx + dz * dz > radius * radius) continue;
                    try { sum += layer.EntryWorldPos(pos.X + dx, pos.Z + dz); n++; } catch { }
                }
            return n == 0 ? 0f : sum / n;
        }

        public static float LayerAt(string name, Vector3i pos)
        {
            try { return Layer(name)?.EntryWorldPos(pos.X, pos.Z) ?? 0f; } catch { return 0f; }
        }

        public static string CheckSpot(Vector3i hivePos)
        {
            var c = Config;
            var ground = World.GetBlock(new Vector3i(hivePos.X, hivePos.Y - 1, hivePos.Z));
            if (ground == null || !(ground is DirtBlock) || ground is DesertSandBlock) return "bad ground";
            var gname = ground.GetType().Name.ToLowerInvariant();
            if (gname.Contains("sand") || gname.Contains("snow") || gname.Contains("ice")) return "sand/snow";
            if (LayerAt(LayerNames.DesertBiome, hivePos) > c.MaxDesertBiome) return "desert";
            if (AverageLayer(LayerNames.PlayerActivity, hivePos, Math.Max(0, c.ActivityRadius)) > c.MaxPlayerActivity) return "busy area";
            if (CountPlants(hivePos, c.PlantCheckRadius) < c.MinPlantsNearby) return "too few plants";
            return null;
        }

        public static int CountPlantsAt(Vector3i center) => CountPlants(center, Config.PlantCheckRadius);

        static int CountPlants(Vector3i center, int radius)
        {
            int n = 0;
            for (int dx = -radius; dx <= radius; dx++)
                for (int dz = -radius; dz <= radius; dz++)
                {
                    if (dx * dx + dz * dz > radius * radius) continue;
                    try
                    {
                        int x = center.X + dx, z = center.Z + dz;
                        int y = World.GetTopSolidBlockY(new Vector2i(x, z));
                        if (EcoSim.PlantSim.GetPlant(new Vector3i(x, y + 1, z)) != null || EcoSim.PlantSim.GetPlant(new Vector3i(x, y, z)) != null) n++;
                    }
                    catch { }
                }
            return n;
        }

        static bool IsFreeSpot(Vector3i pos, List<Vector3i> wild)
        {
            var above = World.GetBlock(pos);
            if (above != null && !(above is EmptyBlock)) return false;
            foreach (var w in wild) if (Vector3i.Distance(pos, w) < 8f) return false;
            return true;
        }

        void Guard(WorldObject wo, Vector3i pos)
        {
            try
            {
                if (wo == null || wo.IsDestroyed) return;
                var reason = CheckSpot(pos);
                if (reason == null) { Interlocked.Increment(ref this.accepted); return; }

                var c = Config;
                var wildType = wo.GetType();
                var wild = ServiceHolder<IWorldObjectManager>.Obj.All.Where(w => w != null && w != wo && w.GetType() == wildType).Select(w => w.Position3i).ToList();
                var rnd = new Random();
                Vector3i? target = null;
                for (int i = 0; i < Math.Max(0, c.RelocateAttempts) && target == null; i++)
                {
                    double a = rnd.NextDouble() * 2 * Math.PI, d = 10 + rnd.NextDouble() * Math.Max(10, c.RelocateRadius - 10);
                    int x = (int)(pos.X + Math.Cos(a) * d), z = (int)(pos.Z + Math.Sin(a) * d);
                    int y = World.GetTopSolidBlockY(new Vector2i(x, z));
                    var p = new Vector3i(x, y + 1, z);
                    if (IsFreeSpot(p, wild) && CheckSpot(p) == null) target = p;
                }

                wo.Destroy();
                if (target.HasValue && WorldObjectManager.ForceAdd(wildType, null, target.Value, Quaternion.Identity) != null)
                {
                    ReplaceClusterPosition(pos, target.Value);
                    Interlocked.Increment(ref this.moved);
                    Bee.Log($"Wild hive moved ({reason}).");
                }
                else
                {
                    ReplaceClusterPosition(pos, null);
                    Interlocked.Increment(ref this.removed);
                    Bee.Log($"Wild hive removed ({reason}, no better spot nearby).");
                }
            }
            catch (Exception e) { Bee.Log("Spawn guard: " + e.Message); }
        }

        // Keep the Beekeeping mod's cluster list in step (BeeHiveGeneration.GetAllClusters -> HiveCluster.ExistingHivePositions).
        static void ReplaceClusterPosition(Vector3i oldPos, Vector3i? newPos)
        {
            try
            {
                var gen = Bee.FindType("BeeHiveGeneration");
                var clusters = gen?.GetMethod("GetAllClusters", BindingFlags.Public | BindingFlags.Static)?.Invoke(null, null) as IEnumerable;
                if (clusters == null) return;
                foreach (var cl in clusters)
                {
                    var list = cl.GetType().GetProperty("ExistingHivePositions")?.GetValue(cl) as List<Vector3i>;
                    if (list == null) continue;
                    lock (list)
                    {
                        if (!list.Remove(oldPos)) continue;
                        if (newPos.HasValue) list.Add(newPos.Value);
                    }
                    return;
                }
            }
            catch { }
        }
    }

    [ChatCommandHandler]
    public static class BeekeepingTweaksCommands
    {
        [ChatCommand("Beekeeping Tweaks add-on.", ChatAuthorizationLevel.Admin)]
        public static void BeeTweaks(User user) =>
            user.MsgLocStr(BeekeepingTweaksPlugin.Instance?.GetStatus() ?? "Beekeeping Tweaks is not running.");

        [ChatSubCommand("BeeTweaks", "Counts existing wild hives that would fail the spawn checks (changes nothing).", ChatAuthorizationLevel.Admin)]
        public static void CheckWild(User user)
        {
            var wild = ServiceHolder<IWorldObjectManager>.Obj.All.Where(w => w?.GetType().FullName == Bee.WildHive).ToList();
            var reasons = wild.Select(w => BeekeepingTweaksPlugin.CheckSpot(w.Position3i)).Where(r => r != null)
                              .GroupBy(r => r).Select(g => $"{g.Key}: {g.Count()}").ToList();
            user.MsgLocStr($"Wild hives: {wild.Count}. Would fail: {(reasons.Count == 0 ? "none" : string.Join(", ", reasons))}. " +
                           "Hives made by players from a Vacant Swarm also count here.");
        }

        [ChatSubCommand("BeeTweaks", "Shows Player Activity, Desert Biome and plant count where you stand, to tune the wild hive settings.", ChatAuthorizationLevel.Admin)]
        public static void Here(User user)
        {
            var c = BeekeepingTweaksPlugin.Config;
            var pos = user.Position.XYZi();
            var act = BeekeepingTweaksPlugin.AverageLayer(LayerNames.PlayerActivity, pos, c.ActivityRadius);
            var desert = BeekeepingTweaksPlugin.LayerAt(LayerNames.DesertBiome, pos);
            var plants = BeekeepingTweaksPlugin.CountPlantsAt(pos);
            user.MsgLocStr($"Player Activity (avg {c.ActivityRadius} blocks): {act:0.000} (max {c.MaxPlayerActivity}); Desert Biome: {desert:0.00} (max {c.MaxDesertBiome}); plants within {c.PlantCheckRadius}: {plants} (min {c.MinPlantsNearby}).");
        }
    }

    // 4. 20 Spoiled Food -> 2 Bee Eggs at the Small Bee Hive and the Bee Hive.
    public class BeeEggsFromSpoiledFoodAddonRecipe : RecipeFamily
    {
        public BeeEggsFromSpoiledFoodAddonRecipe()
        {
            try
            {
                var eggs = Bee.FindType(Bee.Ns + "BeeEggsItem");
                var smallHive = Bee.FindType(Bee.Ns + "SmallBeeHiveObject");
                var hive = Bee.FindType(Bee.Ns + "BeeHiveObject");
                if (eggs == null || (smallHive == null && hive == null)) { this.Recipes = new List<Recipe>(); return; }
                var recipe = new Recipe();
                recipe.Init(
                    name: "BeeEggsFromSpoiledFood",  //noloc
                    displayName: Localizer.DoStr("Bee Eggs (Spoiled Food)"),
                    ingredients: new List<IngredientElement> { new IngredientElement(typeof(SpoiledFoodItem), 20, true) },
                    items: new List<CraftingElement> { (CraftingElement)Activator.CreateInstance(typeof(CraftingElement<>).MakeGenericType(eggs), 2f) });
                this.Recipes = new List<Recipe> { recipe };
                this.ExperienceOnCraft = 0.2f;
                this.LaborInCalories = CreateLaborInCaloriesValue(50);
                this.CraftMinutes = CreateCraftTimeValue(5);
                this.Initialize(displayText: Localizer.DoStr("Bee Eggs (Spoiled Food)"), recipeType: typeof(BeeEggsFromSpoiledFoodAddonRecipe));
                if (smallHive != null) CraftingComponent.AddRecipe(tableType: smallHive, recipeFamily: this);
                if (hive != null) CraftingComponent.AddRecipe(tableType: hive, recipeFamily: this);
            }
            catch (Exception e)
            {
                if (this.Recipes == null) this.Recipes = new List<Recipe>();
                Bee.Log("Bee Eggs recipe failed: " + e.Message);
            }
        }
    }
}

namespace Eco.Mods.TechTree
{
    using Eco.Core.Items;

    // 5. Sunflower also counts as "Petals" (Beekeeping: Bee Pollen from Petals).
    [Tag("Petals")]
    public partial class SunflowerItem { }
}
