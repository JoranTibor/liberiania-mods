// 0.10.0 EasyServer auto-bridge (optional): shows the settings of Liberiania Companies in the EasyServer admin panel by Orflash-EcoSim.
// Generic: it reads the mod's normal Eco settings object (IConfigurablePlugin or PluginConfig<T>) by itself, so the settings appear without
// writing them out one by one. Without EasyServer this file does nothing.
// Template and guide: https://github.com/JoranTibor/liberiania-mods/tree/main/tools/easyserver
// Made by JoranTibor for Liberiania [Sv Liber], after EasyServer's plugin guide (3.5). MIT licence, free to copy.
namespace LiberianiaCompanies
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using Eco.Core.Plugins.Interfaces;

    public static class EasyServerBridge
    {
        // ── CHANGE: who you are ───────────────────────────────────────────────────────────────────────────────
        const string Id = "LiberianiaCompanies";                      // never change it afterwards
        const string Name = "Liberiania Companies";
        const string Version = CompaniesPlugin.Version;
        const string Author = "JoranTibor";
        const string Description = "Player companies: legal forms, members and units, votes, wages, profit sharing, activities. Switch the modules on here.";
        const string Icon = "🏛️";
        const string Page = "players";                                       // events, trades, craft, players, objects, property, laws, server, messages, mods, admin
        const string ValidationCode = ""; // code from the EasyServer author (optional; asked for 02-01-2027)
        // Where your settings live, and how to save them. Pick the form that fits your mod:
        // (a) your plugin implements IConfigurablePlugin (Eco's admin screen shows its settings):
        // (b) your mod keeps a PluginConfig<MySettings> itself: delete the three lines above and use these instead:
        static object Settings => CompaniesPlugin.Settings;                    // the CompaniesSettings object (lists such as Forms are not shown)
        static void Saved(object settings, string key) { CompaniesPlugin.Settings.Fill(); CompaniesPlugin.SaveSettings(); CompaniesPlugin.Note("setting " + key + " changed from the EasyServer panel"); }
        static string Status() => "Liberiania Companies " + CompaniesPlugin.Version + ": " + CompaniesPlugin.Obj?.GetStatus();
        // Optional: extra rows on the card, as (label, value, "user" or "admin").
        static IEnumerable<(string Label, object Value, string Access)> ExtraInfo()
        {
            var d = CompaniesPlugin.Data;
            yield return ("Companies", d?.Companies?.Count(c => !c.Closed) ?? 0, "user");
            yield return ("Open proposals", d?.Proposals?.Count(p => !p.Done) ?? 0, "admin");
            yield return ("Units on offer", d?.Offers?.Count(o => !o.Done) ?? 0, "admin");
        }
        // ── Nothing to change below ───────────────────────────────────────────────────────────────────────────

        public static IDictionary<string, object> EasyServerManifest() => new Dictionary<string, object>
        {
            ["id"] = Id, ["name"] = Name, ["version"] = Version, ["author"] = Author,
            ["description"] = Description, ["icon"] = Icon, ["defaultPage"] = Page, ["validationCode"] = ValidationCode,
        };

        public static IEnumerable<IDictionary<string, object>> EasyServerInfo()
        {
            var rows = new List<IDictionary<string, object>>();
            var status = Safe(Status);
            if (status.Length > 0) rows.Add(Row("Status", status, "admin"));
            foreach (var (label, value, access) in ExtraInfo()) rows.Add(Row(label, value, access));
            return rows;
        }

        public static IEnumerable<IDictionary<string, object>> EasyServerSettings()
        {
            var obj = Config();
            if (obj == null) return Array.Empty<IDictionary<string, object>>();
            var list = new List<IDictionary<string, object>>();
            foreach (var prop in Props(obj))
            {
                var t = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                var v = prop.GetValue(obj);
                var row = new Dictionary<string, object> { ["key"] = prop.Name, ["label"] = Label(prop.Name) };
                var hint = Hint(prop);
                if (hint != null) row["hint"] = hint;
                if (t == typeof(bool)) { row["type"] = "bool"; row["value"] = v is bool b && b; }
                else if (t.IsEnum) { row["type"] = "select"; row["options"] = Enum.GetNames(t); row["value"] = v?.ToString() ?? ""; }
                else if (IsInt(t)) { row["type"] = "number"; row["value"] = Convert.ToInt64(v ?? 0, CultureInfo.InvariantCulture); row["step"] = 1; }
                else if (IsReal(t)) { row["type"] = "number"; row["value"] = Convert.ToDouble(v ?? 0, CultureInfo.InvariantCulture); row["step"] = "any"; }
                else { row["type"] = "text"; row["value"] = v?.ToString() ?? ""; }
                list.Add(row);
            }
            return list;
        }

        public static string EasyServerSetSetting(string key, string value)
        {
            var obj = Config() ?? throw new InvalidOperationException("The mod is not loaded.");
            var prop = Props(obj).FirstOrDefault(x => x.Name == key) ?? throw new ArgumentException("Unknown setting.");
            var t = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            var text = (value ?? "").Trim();
            object parsed;
            if (t == typeof(bool))
            {
                if (!bool.TryParse(text, out var b)) throw new ArgumentException("Please choose true or false.");
                parsed = b;
            }
            else if (t.IsEnum)
            {
                if (!Enum.GetNames(t).Contains(text)) throw new ArgumentException("Please choose one of: " + string.Join(", ", Enum.GetNames(t)) + ".");
                parsed = Enum.Parse(t, text);
            }
            else if (IsInt(t) || IsReal(t))
            {
                if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) || double.IsNaN(d) || double.IsInfinity(d))
                    throw new ArgumentException("Please enter a number.");
                if (IsInt(t) && d != Math.Floor(d)) throw new ArgumentException("Please enter a whole number.");
                try { parsed = Convert.ChangeType(d, t, CultureInfo.InvariantCulture); }
                catch { throw new ArgumentException("That number is too big or too small."); }
            }
            else parsed = text;

            prop.SetValue(obj, parsed);
            try { Saved(obj, key); }                                // writes the mod's .eco config file and lets the mod apply it
            catch (Exception e) { return Label(key) + " changed, but saving failed: " + e.Message; }
            return Label(key) + " saved: " + Show(parsed) + ".";
        }

        // ─── Helpers ───
        static object Config() { try { return Settings; } catch { return null; } }

        static IEnumerable<PropertyInfo> Props(object obj) => obj.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0 && Supported(p.PropertyType)
                     && !p.GetCustomAttributes(true).Any(a => a.GetType().Name is "BrowsableAttribute" && Equals(a.GetType().GetProperty("Browsable")?.GetValue(a), false)));

        static bool Supported(Type t)
        {
            t = Nullable.GetUnderlyingType(t) ?? t;
            return t == typeof(bool) || t == typeof(string) || t.IsEnum || IsInt(t) || IsReal(t);
        }

        static bool IsInt(Type t) => t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(byte) || t == typeof(uint) || t == typeof(ushort) || t == typeof(ulong) || t == typeof(sbyte);
        static bool IsReal(Type t) => t == typeof(float) || t == typeof(double) || t == typeof(decimal);

        static string Label(string name)
        {
            var words = new List<string>(); var cur = new System.Text.StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                bool split = i > 0 && char.IsUpper(name[i]) && (char.IsLower(name[i - 1]) || char.IsDigit(name[i - 1]) || (i + 1 < name.Length && char.IsLower(name[i + 1])));
                if (split || name[i] == '_') { if (cur.Length > 0) words.Add(cur.ToString()); cur.Clear(); if (name[i] == '_') continue; }
                cur.Append(name[i]);
            }
            if (cur.Length > 0) words.Add(cur.ToString());
            return string.Join(" ", words.Select((w, i) => i == 0 || w.All(char.IsUpper) ? w : w.ToLowerInvariant()));
        }

        static string Hint(PropertyInfo p)
        {
            foreach (var a in p.GetCustomAttributes(true))
            {
                var n = a.GetType().Name;
                if (n is "LocDescriptionAttribute" or "DescriptionAttribute")
                {
                    var v = a.GetType().GetProperty("Description")?.GetValue(a) ?? a.GetType().GetField("Description")?.GetValue(a);
                    var s = v?.ToString();
                    if (!string.IsNullOrWhiteSpace(s)) return s;
                }
            }
            return null;
        }

        static string Show(object v) => v is IFormattable f ? f.ToString(null, CultureInfo.InvariantCulture) : v?.ToString() ?? "";
        static string Safe(Func<string> f) { try { return f() ?? ""; } catch { return ""; } }
        static IDictionary<string, object> Row(string label, object value, string access) =>
            new Dictionary<string, object> { ["label"] = label, ["value"] = value ?? "", ["access"] = access };
    }
}
