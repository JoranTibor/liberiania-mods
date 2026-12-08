// Repair Info 1.1.0 — shows in the item tooltip whether a tool can be repaired, where, with which materials,
// and which skill makes repairs cheaper. Server-side only (UserCode), no client download, no settings.
// Made for Liberiania [Sv Liber] by cowork (Claude) for JoranTibor, 18-11-2026.
// Idea: player wish in #bugs-and-balance on Liberiania (13-11-2026).
// Credits: built on the tooltip-library pattern of Strange Loop Games (Eco __core__ TooltipLibraries/ToolItemTooltipLibrary.cs);
// no game code copied.
// How it works: a [TooltipLibrary] adds one "Repair" section to every RepairableItem. The repair stations are found once at
// startup (every world object that requires a RepairComponent, so modded repair benches are listed too). Repair materials and
// skills come from the item itself (RepairableItem.AllRepairOptions / SkillReqs), so modded tools show the right data.
// 1.1.0 (18-11-2026, wish owner): also clear for machine parts (gears, wheels, circuits, engines ...: they are RepairableItems too),
//   'Cannot be repaired' made explicit, tag repairers explained, max-durability loss per repair material shown, skill line clarified.
// Cost: the text is built once per item type and cached by Eco (CacheAs.SubType); no background work.
namespace Liberiania.RepairInfo
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Gameplay.Systems.NewTooltip.TooltipLibraryFiles;
    using Eco.Gameplay.Systems.TextLinks;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Utils;

    [TooltipLibrary]
    public static class RepairInfoTooltipLibrary
    {
        static List<Type> stations;
        static readonly object StationsLock = new object();

        // every non-abstract WorldObject type that requires a RepairComponent (vanilla: Tool Bench)
        static List<Type> Stations()
        {
            lock (StationsLock)
            {
                if (stations != null) return stations;
                var found = new List<Type>();
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type[] types;
                    try { types = asm.GetTypes(); }
                    catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
                    catch { continue; }
                    foreach (var t in types)
                    {
                        try
                        {
                            if (t.IsAbstract || !typeof(WorldObject).IsAssignableFrom(t)) continue;
                            if (t.GetCustomAttributes<RequireComponentAttribute>(true).Any(a => a.ComponentType != null && typeof(RepairComponent).IsAssignableFrom(a.ComponentType)))
                                found.Add(t);
                        }
                        catch { }
                    }
                }
                stations = found;
                return stations;
            }
        }

        [NewTooltip(CacheAs.SubType, 175, overrideType: typeof(RepairableItem))]
        public static LocString RepairInfoTooltip(Type itemType, TooltipOrigin origin)
        {
            try
            {
                if (Item.Get(itemType) is not RepairableItem item) return LocString.Empty;
                var options = (item.AllRepairOptions ?? Enumerable.Empty<RepairingItem>()).ToList();
                bool part = item is PartItem;
                if (options.Count == 0)
                    return new TooltipSection(Localizer.DoStr("Repair"), Localizer.NotLocalized($"{Localizer.DoStr("<color=#FF6060>Cannot be repaired.</color> Craft a new one when it breaks.")}"));

                var lines = new List<string>();
                if (part) lines.Add(Localizer.DoStr("Machine part: it wears while the machine works. Repair it at a repair station, or put up a repair bounty on the machine.").ToString());
                var where = Stations().Select(t => WorldObject.UILink(t, false).ToString()).Distinct().ToList();
                lines.Add(Localizer.DoStr("Repair at").ToString() + ": " + (where.Count == 0 ? Localizer.DoStr("a table with a repair tab").ToString() : string.Join(", ", where)));

                var mats = new List<string>();
                foreach (var o in options)
                {
                    string name = null;
                    try { name = o.Repairer?.UILink().ToString(); } catch { }
                    if (string.IsNullOrEmpty(name)) name = o.Item != null ? o.Item.UILink().ToString() : o.Tag?.DisplayName.ToString();
                    if (string.IsNullOrEmpty(name)) continue;
                    if (o.Item == null && o.Tag != null) name += " " + Localizer.DoStr("(any item with this tag)").ToString();
                    if (Math.Abs(o.MaterialMult - 1f) > 0.01f) name += " (x" + o.MaterialMult.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + ")";
                    try
                    {
                        if (o.Item is IRepairMaterial rm && rm.ReducesMaxDurabilityByPercent > 0.0001f)
                        {
                            float pct = rm.ReducesMaxDurabilityByPercent <= 1f ? rm.ReducesMaxDurabilityByPercent * 100f : rm.ReducesMaxDurabilityByPercent;
                            name += " <color=#FFB060>(-" + pct.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "% max durability)</color>";
                        }
                    }
                    catch { }
                    if (!mats.Contains(name)) mats.Add(name);
                }
                if (mats.Count > 0) lines.Add(Localizer.DoStr("Repair with").ToString() + ": " + string.Join(", ", mats));

                var skills = (item.SkillReqs ?? Array.Empty<Eco.Gameplay.Skills.RepairRequiresSkillAttribute>())
                    .Where(r => r != null && r.SkillItem != null)
                    .Select(r => r.SkillItem.UILink().ToString() + (r.Level > 0 ? " " + Localizer.DoStr("level").ToString() + " " + r.Level : "")).Distinct().ToList();
                if (skills.Count > 0) lines.Add(Localizer.DoStr("Repair skill").ToString() + ": " + string.Join(", ", skills) + " " + Localizer.DoStr("(higher level = cheaper repair)").ToString());

                return new TooltipSection(Localizer.DoStr("Repair"), Localizer.NotLocalized($"{string.Join("\n", lines)}"));
            }
            catch { return LocString.Empty; }
        }
    }
}
