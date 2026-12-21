// EasyServer bridge for Reactor Safety (optional). Shows the reactors and the Reactor Safety settings in the EasyServer
// admin panel by Orflash-EcoSim (https://mod.io/g/eco/m/easyserver-for-evo-v14). Without EasyServer this file does nothing.
// Made after EasyServer's plugin guide (3.5). Open source (MIT), part of https://github.com/JoranTibor/liberiania-mods
namespace ReactorSafety
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    public static class EasyServerBridge
    {
        static ReactorSafetyConfig C => ReactorSafetyPlugin.Config;

        // ① Identity
        public static IDictionary<string, object> EasyServerManifest() => new Dictionary<string, object>
        {
            ["id"] = "ReactorSafety",
            ["name"] = "Reactor Safety",
            ["version"] = "1.1.0",
            ["author"] = "JoranTibor",
            ["description"] = "Add-on for the Nuclear Mod: time until a reactor without cooling water explodes, explosion size and warnings.",
            ["icon"] = "☢️",
            ["defaultPage"] = "objects",
            ["validationCode"] = "ES-2E11Y-FIQX5-U6",
        };

        // ② Information (every 15 s, read only)
        public static IEnumerable<IDictionary<string, object>> EasyServerInfo()
        {
            var list = ReactorSafetyComponent.Snapshot();
            var rows = new List<IDictionary<string, object>>
            {
                Info("Reactors", list.Count, "user", "Reactors"),
                Info("Without cooling water", ReactorSafetyComponent.InDanger, "user", "Reactors"),
                Info("Explosion", C.ExplosionEnabled ? $"after {Minutes(C.MinutesUntilExplosion)} without water, radius {C.ExplosionRadius}" : "off (warnings only)", "user", "Settings"),
                Info("Discord channels", string.IsNullOrWhiteSpace(C.DiscordChannels) ? "none" : C.DiscordChannels, "admin", "Settings"),
            };
            foreach (var r in list.Take(10)) rows.Add(Info("Reactor", r.Describe(), "admin", "Reactors"));
            return rows;
        }

        // ③ Actions (admins only)
        public static IEnumerable<IDictionary<string, object>> EasyServerActions() => new[]
        {
            Button("testDiscord", "Send a test warning to Discord", confirm: "Send a test message to the Reactor Safety Discord channels?"),
        };

        public static string EasyServerRun(string action, IDictionary<string, string> input)
        {
            switch (action)
            {
                case "testDiscord":
                    var channels = DiscordBridge.Channels();
                    if (channels.Count == 0) return "No Discord channel set (DiscordChannels).";
                    var results = channels.Select(ch => (ch, Task.Run(() => DiscordBridge.Send(ch, "☢️ Test of the reactor warnings. Nothing is wrong.")))).ToList();
                    return string.Join("; ", results.Select(x =>
                    {
                        string problem;
                        try { problem = x.Item2.Wait(TimeSpan.FromSeconds(10)) ? x.Item2.Result : "no answer within 10 s"; } catch (Exception e) { problem = e.Message; }
                        return x.ch + ": " + (problem == null ? "sent" : "NOT sent, " + problem);
                    }));
                default:
                    throw new ArgumentException("Unknown action.");
            }
        }

        // ④ Settings (admins only); saved to Configs/ReactorSafety.eco and applied to every reactor at once
        public static IEnumerable<IDictionary<string, object>> EasyServerSettings() => new[]
        {
            Number("MinutesUntilExplosion", "Minutes without cooling water before the explosion", (int)Math.Round(C.MinutesUntilExplosion), 1, 100000),
            Bool("ExplosionEnabled", "Explosion on (off = warnings only)", C.ExplosionEnabled),
            Number("ExplosionRadius", "Explosion radius (blocks)", C.ExplosionRadius, 0, 60),
            Number("CraterRadius", "Crater radius (blocks)", C.CraterRadius, 0, 60),
            Bool("DestroyObjects", "Explosion destroys objects", C.DestroyObjects),
            Number("PollutionTons", "Pollution after the explosion (tons)", (int)Math.Round(C.PollutionTons), 0, 1000),
            Number("PlayerDamageCalories", "Calories lost by players in range", (int)Math.Round(C.PlayerDamageCalories), 0, 100000),
            Number("FirstWarningAfterSeconds", "First warning after (seconds without water)", C.FirstWarningAfterSeconds, 0, 3600),
            Text("WarnAtMinutesLeft", "Warn when this many minutes are left (comma list)", C.WarnAtMinutesLeft ?? ""),
            Bool("WarnEveryoneInChat", "Warn everyone online in chat", C.WarnEveryoneInChat),
            Number("PopupRange", "Pop-up range for nearby players (blocks)", C.PopupRange, 0, 1000),
            Text("DiscordChannels", "Discord channels (names or IDs, comma list; needs DiscordLink)", C.DiscordChannels ?? ""),
            Text("DiscordMention", "Discord mention (optional, e.g. a role)", C.DiscordMention ?? ""),
        };

        public static string EasyServerSetSetting(string key, string value)
        {
            var c = C;
            value = (value ?? "").Trim();
            switch (key)
            {
                case "MinutesUntilExplosion": c.MinutesUntilExplosion = ReadInt(value, 1, 100000); break;
                case "ExplosionEnabled": c.ExplosionEnabled = ReadBool(value); break;
                case "ExplosionRadius": c.ExplosionRadius = ReadInt(value, 0, 60); break;
                case "CraterRadius": c.CraterRadius = ReadInt(value, 0, 60); break;
                case "DestroyObjects": c.DestroyObjects = ReadBool(value); break;
                case "PollutionTons": c.PollutionTons = ReadInt(value, 0, 1000); break;
                case "PlayerDamageCalories": c.PlayerDamageCalories = ReadInt(value, 0, 100000); break;
                case "FirstWarningAfterSeconds": c.FirstWarningAfterSeconds = ReadInt(value, 0, 3600); break;
                case "WarnAtMinutesLeft":
                    foreach (var part in value.Split(',').Select(p => p.Trim()).Where(p => p.Length > 0))
                        if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var m) || m < 0)
                            throw new ArgumentException("Please enter whole minutes separated by commas, for example 720, 60, 10.");
                    c.WarnAtMinutesLeft = value; break;
                case "WarnEveryoneInChat": c.WarnEveryoneInChat = ReadBool(value); break;
                case "PopupRange": c.PopupRange = ReadInt(value, 0, 1000); break;
                case "DiscordChannels": c.DiscordChannels = value; break;
                case "DiscordMention": c.DiscordMention = value; break;
                default: throw new ArgumentException("Unknown setting.");
            }
            ReactorSafetyPlugin.Instance?.OnEditObjectChanged(c, key); // saves the config file and applies it to every reactor
            return key + " saved.";
        }

        // ─── Helpers ───
        static string Minutes(float m) => m >= 120 ? (m / 60f).ToString("0.#", CultureInfo.InvariantCulture) + " h" : m.ToString("0", CultureInfo.InvariantCulture) + " min";

        static IDictionary<string, object> Info(string label, object value, string access, string group) =>
            new Dictionary<string, object> { ["label"] = label, ["value"] = value, ["access"] = access, ["group"] = group };

        static IDictionary<string, object> Button(string id, string label, IDictionary<string, object> input = null, string confirm = null)
        {
            var b = new Dictionary<string, object> { ["id"] = id, ["label"] = label };
            if (input != null) b["params"] = new[] { input };
            if (confirm != null) b["confirm"] = confirm;
            return b;
        }

        static IDictionary<string, object> Number(string key, string label, int value, int min, int max) =>
            new Dictionary<string, object> { ["key"] = key, ["label"] = label, ["type"] = "number", ["value"] = value, ["min"] = min, ["max"] = max, ["step"] = 1 };

        static IDictionary<string, object> Bool(string key, string label, bool value) =>
            new Dictionary<string, object> { ["key"] = key, ["label"] = label, ["type"] = "bool", ["value"] = value };

        static IDictionary<string, object> Text(string key, string label, string value) =>
            new Dictionary<string, object> { ["key"] = key, ["label"] = label, ["type"] = "text", ["value"] = value };

        static int ReadInt(string text, int min, int max)
        {
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
                throw new ArgumentException("Please enter a whole number.");
            if (n < min || n > max) throw new ArgumentException($"Please enter a number between {min} and {max}.");
            return n;
        }

        static bool ReadBool(string text)
        {
            if (bool.TryParse(text, out var b)) return b;
            throw new ArgumentException("Please choose true or false.");
        }
    }
}
