// Liberiania Module Power 1.0.0 (17-12-2026) - server-side UserCode, no client download.
// Made for Liberiania [Sv Liber] by cowork (Claude) for the owner. Open source (GitHub JoranTibor/liberiania-mods).
//
// What it does (owner's request 17-12-2026):
//   * Blast Furnace, Cement Kiln and Bakery Oven: with an Advanced Upgrade (or a Modern Upgrade) installed, the table runs on
//     electricity (500 W) and burns no fuel. When the electric grid cannot
//     supply the power, the table falls back to fuel by itself and checks the grid again every 30 seconds.
//     On electricity the chimney still emits smog, but half as much (nothing is burnt).
//   * Screening Machine: with an Advanced Upgrade installed it runs on electricity (1000 W) instead of mechanical power. When
//     the electric grid cannot supply it, it falls back to mechanical power and tries electricity again every 2 minutes
//     (the same retry rule Eco uses for module power).
//   Module bonuses keep working in both modes. Tables without such an upgrade behave exactly like vanilla.
//
// How: the three fuel tables get an (always present, 0 W when not upgraded) electric power connection plus this component.
// The Screening Machine already has a power connection; only its type is switched. Eco's own module power logic is kept out
// of these tables with [IgnorePowerModules], so the two never fight. Removing this file later is safe: Eco drops the extra
// components when the world loads (fuel and work orders stay).
namespace Liberiania.ModulePower
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Eco.Core.Controller;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Pipes.LiquidComponents;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;
    using Eco.Shared.Time;

    /// <summary>Switches a table between electricity and its normal power source (fuel or mechanical) based on its upgrades.</summary>
    [Serialized]
    [NoIcon]
    [RequireComponent(typeof(StatusComponent))]
    [RequireComponent(typeof(PluginModulesComponent))]
    public class ModulePowerSwitchComponent : WorldObjectComponent
    {
        public const float FuelTableWatts = 500f;       // electric draw of an upgraded Blast Furnace / Cement Kiln / Bakery Oven
        public const float ScreeningWatts = 1000f;      // electric draw of an upgraded Screening Machine (mechanical base: 1000 W)
        public const float ElectricSmogFactor = 0.5f;   // fuel tables on electricity: smog output x0.5 (nothing is burnt)
        const double CheckEverySeconds = 2;             // how often modules and grid state are checked
        const double GraceSeconds = 6;                  // wait after switching before judging the grid (grid updates are queued)
        const double FuelRetrySeconds = 30;             // fuel tables: re-check the grid's spare power (no blip, prediction only)
        const double MechRetrySeconds = 120;            // Screening Machine: try electricity again (same as Eco's module retry)

        public override WorldObjectComponentClientAvailability Availability => WorldObjectComponentClientAvailability.Always;

        /// <summary>True while the fuel tank holds a token amount of energy set by this component (no real fuel loaded).</summary>
        [Serialized] public bool TokenEnergy { get; set; }

        bool fuelTable;                 // Blast Furnace / Cement Kiln / Bakery Oven
        float baseFuelJoules = -1f;     // vanilla fuel burn rate, restored on fallback
        float baseSmogRate = -1f;       // the table's own smog output (liters/s), restored on fallback
        Type smogType;
        static FieldInfo smogRateField, smogTypeField; // LiquidProducerComponent.constantProductionRate / producesType (private)
        bool electric;                  // currently running on electricity
        bool upgraded;                  // an Advanced or Modern Upgrade is installed
        double nextCheck, switchedAt, nextRetry;
        StatusElement status;
        static FieldInfo energyField;           // FuelSupplyComponent.energy (private)
        static PropertyInfo energyProp;         // FuelSupplyComponent.Energy (private setter)
        static MethodInfo updateStatusMethod;   // FuelSupplyComponent.UpdateStatus (private)
        static MethodInfo confirmedModulesMethod; // PluginModulesComponent.ConfirmedModules (private)

        public static int Switches; // for /modulepower status
        public static readonly HashSet<ModulePowerSwitchComponent> All = new();

        public override void Initialize()
        {
            base.Initialize();
            status = Parent.GetComponent<StatusComponent>().CreateStatusElement();
            fuelTable = Parent.TryGetComponent<FuelSupplyComponent>(out _);
            if (fuelTable && Parent.TryGetComponent<FuelConsumptionComponent>(out var fc)) baseFuelJoules = fc.JoulesPerSecond;
            if (fuelTable && Parent.TryGetComponent<LiquidProducerComponent>(out var lp))
            {
                smogRateField ??= typeof(LiquidProducerComponent).GetField("constantProductionRate", BindingFlags.Instance | BindingFlags.NonPublic);
                smogTypeField ??= typeof(LiquidProducerComponent).GetField("producesType", BindingFlags.Instance | BindingFlags.NonPublic);
                if (smogRateField != null && smogTypeField != null)
                {
                    baseSmogRate = (float)smogRateField.GetValue(lp);
                    smogType = (Type)smogTypeField.GetValue(lp);
                }
            }
            lock (All) All.Add(this);
        }

        public override void PostInitialize()
        {
            base.PostInitialize();
            // Saved world: start from the base power source; the first check (within 2 s) switches back to electricity
            // when the table is upgraded. A token energy and a saved power override from before a restart are cleared here.
            ClearTokenEnergy();
            Parent.GetComponent<PowerConsumptionComponent>()?.ClearPowerOverride();
            SetSmog(1f);
            electric = false;
            nextCheck = 0;
        }

        public override void Destroy()
        {
            lock (All) All.Remove(this);
            base.Destroy();
        }

        public string Describe() => $"{Parent?.Name} @ {Parent?.Position3i}: upgraded={upgraded} electric={electric}";
        public bool Upgraded => upgraded;
        public bool Electric => electric;

        public override void Tick()
        {
            base.Tick();
            try
            {
                var now = TimeUtil.Seconds;
                if (now < nextCheck) return;
                nextCheck = now + CheckEverySeconds;

                upgraded = HasPowerUpgrade();
                var grid = Parent.GetComponent<PowerGridComponent>();
                if (grid == null) return;

                if (!upgraded)
                {
                    if (electric) SwitchToBase(grid, "upgrade removed");
                    SetStatus();
                    return;
                }

                if (electric)
                {
                    if (now - switchedAt >= GraceSeconds && !grid.Enabled)
                    {
                        SwitchToBase(grid, "grid cannot supply the power");
                        nextRetry = now + (fuelTable ? FuelRetrySeconds : MechRetrySeconds);
                    }
                    else if (fuelTable) KeepFuelIdle();
                }
                else if (now >= nextRetry)
                {
                    if (fuelTable)
                    {
                        // Our connection is always electric at 0 W, so the grid's spare power can be checked without a blip.
                        var pg = grid.PowerGrid;
                        float spare = pg == null ? 0f : pg.EnergySupply - pg.EnergyDemand;
                        if (spare >= FuelTableWatts) SwitchToElectric(grid);
                        else nextRetry = now + FuelRetrySeconds;
                    }
                    else SwitchToElectric(grid); // Screening Machine: try it; judged after the grace period
                }
                SetStatus();
            }
            catch (Exception e)
            {
                nextCheck = TimeUtil.Seconds + 60;
                Log.WriteWarningLine(Localizer.DoStr($"[ModulePower] {Parent?.Name}: {e.Message}"));
            }
        }

        bool HasPowerUpgrade()
        {
            var pm = Parent.GetComponent<PluginModulesComponent>();
            if (pm == null) return false;
            IEnumerable<PluginModule> modules;
            confirmedModulesMethod ??= typeof(PluginModulesComponent).GetMethod("ConfirmedModules", BindingFlags.Instance | BindingFlags.NonPublic);
            if (confirmedModulesMethod != null) modules = (IEnumerable<PluginModule>)confirmedModulesMethod.Invoke(pm, null);
            else modules = pm.Inventory?.Slots.Select(s => s.Stacks.FirstOrDefault()?.Item).OfType<PluginModule>() ?? Enumerable.Empty<PluginModule>();
            // Advanced or Modern Upgrade (generic modules; specialty modules don't count). Matched by type name so the file
            // does not depend on the item classes.
            return modules.Any(m => m != null && (m.GetType().Name == "AdvancedUpgradeItem" || m.GetType().Name == "ModernUpgradeItem"));
        }

        void SwitchToElectric(PowerGridComponent grid)
        {
            var pc = Parent.GetComponent<PowerConsumptionComponent>();
            if (fuelTable)
            {
                pc?.OverridePowerConsumption(FuelTableWatts);
                KeepFuelIdle();
                SetSmog(ElectricSmogFactor);
            }
            else
            {
                grid.ChangeEnergyType(new ElectricPower());
                pc?.OverridePowerConsumption(ScreeningWatts);
            }
            electric = true;
            switchedAt = TimeUtil.Seconds;
            Switches++;
            Log.WriteLine(Localizer.DoStr($"[ModulePower] {Parent.Name} at {Parent.Position3i}: running on electricity"));
        }

        void SwitchToBase(PowerGridComponent grid, string reason)
        {
            var pc = Parent.GetComponent<PowerConsumptionComponent>();
            if (fuelTable)
            {
                pc?.ClearPowerOverride();
                if (Parent.TryGetComponent<FuelConsumptionComponent>(out var fc) && baseFuelJoules >= 0) fc.JoulesPerSecond = baseFuelJoules;
                ClearTokenEnergy();
                SetSmog(1f);
            }
            else
            {
                grid.ChangeEnergyType(new MechanicalPower());
                pc?.ClearPowerOverride();
            }
            electric = false;
            switchedAt = TimeUtil.Seconds;
            Switches++;
            Log.WriteLine(Localizer.DoStr($"[ModulePower] {Parent.Name} at {Parent.Position3i}: back to {(fuelTable ? "fuel" : "mechanical power")} ({reason})"));
        }

        /// <summary>Electric mode on a fuel table: burn nothing, and keep the fuel tank "enabled" even when it is empty.</summary>
        void KeepFuelIdle()
        {
            if (Parent.TryGetComponent<FuelConsumptionComponent>(out var fc) && fc.JoulesPerSecond != 0f) fc.JoulesPerSecond = 0f;
            var fs = Parent.GetComponent<FuelSupplyComponent>();
            if (fs == null) return;
            if (fs.CurrentFuel != null) { TokenEnergy = false; return; } // real fuel loaded: it just isn't burnt
            if (!fs.Enabled) SetFuelEnergy(fs, 1f, token: true);
        }

        /// <summary>Smog from the chimney: the table's own rate times factor (1 = normal).</summary>
        void SetSmog(float factor)
        {
            if (baseSmogRate <= 0f || smogType == null || !Parent.TryGetComponent<LiquidProducerComponent>(out var lp)) return;
            lp.UpdateProducedItem(smogType, baseSmogRate * factor);
        }

        void ClearTokenEnergy()
        {
            if (!TokenEnergy) return;
            var fs = Parent.GetComponent<FuelSupplyComponent>();
            if (fs != null && fs.CurrentFuel == null) SetFuelEnergy(fs, 0f, token: false);
            TokenEnergy = false;
        }

        void SetFuelEnergy(FuelSupplyComponent fs, float value, bool token)
        {
            energyField ??= typeof(FuelSupplyComponent).GetField("energy", BindingFlags.Instance | BindingFlags.NonPublic);
            energyProp ??= typeof(FuelSupplyComponent).GetProperty("Energy", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            updateStatusMethod ??= typeof(FuelSupplyComponent).GetMethod("UpdateStatus", BindingFlags.Instance | BindingFlags.NonPublic);
            energyField?.SetValue(fs, value);
            energyProp?.SetValue(fs, value);
            updateStatusMethod?.Invoke(fs, null);
            TokenEnergy = token;
            Parent.SetDirty();
        }

        void SetStatus()
        {
            if (status == null) return;
            if (!upgraded)
                status.SetStatusMessage(true, Localizer.DoStr(fuelTable
                    ? "Install an Advanced or Modern Upgrade to run this table on electricity (no fuel needed)."
                    : "Install an Advanced Upgrade to run this machine on electricity."));
            else if (electric)
                status.SetStatusMessage(true, Localizer.DoStr(fuelTable
                    ? $"Upgraded: running on electricity ({FuelTableWatts:0} W), no fuel is burnt, half the smog."
                    : $"Upgraded: running on electricity ({ScreeningWatts:0} W)."));
            else
                status.SetStatusMessage(true, Localizer.DoStr(fuelTable
                    ? $"Upgraded, but the electric grid can't supply {FuelTableWatts:0} W: running on fuel for now."
                    : $"Upgraded, but the electric grid can't supply {ScreeningWatts:0} W: running on mechanical power for now."));
        }
    }

    /// <summary>Sets up the electric connection of the three fuel tables (0 W until upgraded).</summary>
    public static class ModulePowerSetup
    {
        public static void FuelTable(WorldObject obj)
        {
            var grid = obj.GetComponent<PowerGridComponent>();
            if (grid != null)
            {
                grid.Initialize(10, new ElectricPower());     // same radius as Eco's electric tables
                grid.DurabilityUsedPerHourOfUse = 0f;         // no extra wear on the parts
            }
            obj.GetComponent<PowerConsumptionComponent>()?.Initialize(0f);
        }
    }

    [ChatCommandHandler]
    public static class ModulePowerCommands
    {
        [ChatCommand("Liberiania Module Power: tables that run on electricity with an Advanced Upgrade.", ChatAuthorizationLevel.Admin)]
        public static void ModulePower(Eco.Gameplay.Players.User user)
        {
            List<ModulePowerSwitchComponent> list;
            lock (ModulePowerSwitchComponent.All) list = ModulePowerSwitchComponent.All.ToList();
            var up = list.Where(c => c.Upgraded).ToList();
            user.Player?.OpenInfoPanel("Module Power",
                $"Tables watched: {list.Count}\nUpgraded: {up.Count}, on electricity: {up.Count(c => c.Electric)}\nSwitches since start: {ModulePowerSwitchComponent.Switches}\n\n" +
                string.Join("\n", up.Take(40).Select(c => c.Describe())), "ModulePower");
        }
    }
}

namespace Eco.Mods.TechTree
{
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Objects;
    using Liberiania.ModulePower;

    [RequireComponent(typeof(PowerGridComponent))]
    [RequireComponent(typeof(PowerConsumptionComponent))]
    [RequireComponent(typeof(ModulePowerSwitchComponent))]
    [IgnorePowerModules]
    public partial class BlastFurnaceObject
    {
        partial void ModsPostInitialize() => ModulePowerSetup.FuelTable(this);
    }

    [RequireComponent(typeof(PowerGridComponent))]
    [RequireComponent(typeof(PowerConsumptionComponent))]
    [RequireComponent(typeof(ModulePowerSwitchComponent))]
    [IgnorePowerModules]
    public partial class CementKilnObject
    {
        partial void ModsPostInitialize() => ModulePowerSetup.FuelTable(this);
    }

    [RequireComponent(typeof(PowerGridComponent))]
    [RequireComponent(typeof(PowerConsumptionComponent))]
    [RequireComponent(typeof(ModulePowerSwitchComponent))]
    public partial class BakeryOvenObject
    {
        partial void ModsPostInitialize() => ModulePowerSetup.FuelTable(this);
    }

    [RequireComponent(typeof(ModulePowerSwitchComponent))]
    public partial class ScreeningMachineObject { }
}
