// Town Stats 1.1.0-beta (Eco 0.14.3) - culture, border (influence), claimed land, citizens, treasury and activity of every settlement over time.
// Made for Liberiania [Sv Liber]; works on any server. Server-side only (UserCode), players download nothing.
//  - In the game:  /townstats  shows every settlement with the change since YOU last looked, in 24 hours and in 7 days.
//  - Web page:     a "Town stats" item in the server's web menu (inside the game: press G), and the public page
//                  <web address>/TownStats/index.html : choose a settlement, tiles, graphs and a map you can play back in time.
//  - History:      measured every hour (Configs/Mods/TownStats/history.csv, borders.jsonl). Claimed land is rebuilt back to the
//                  start of the world from Eco's own statistics (ClaimOrUnclaimProperty), so the map has history from day one.
//                  Also from those statistics, per day since the start of the world: citizens joining and leaving, tax income,
//                  blocks built and objects placed inside the town. Culture, border and treasury are only known from the first
//                  measurement on (Eco does not keep them).
// Read-only: changes nothing in the world. No player names in the web data.
namespace TownStats
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using Eco.Core.Plugins;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;

    public class TownStatsSettings
    {
        public bool Enabled { get; set; } = true;
        /// <summary>Minutes between measurements.</summary>
        public int IntervalMinutes { get; set; } = 60;
        /// <summary>Days of history kept (hourly rows, border changes).</summary>
        public int KeepDays { get; set; } = 365;
        /// <summary>Rebuild claimed land from Eco's statistics (back to the start of the world).</summary>
        public bool ClaimHistory { get; set; } = true;
        /// <summary>Optional: an older hourly CSV to import once (Liberiania's own log). Empty = none.</summary>
        public string ImportCsv { get; set; } = "Configs/Mods/Liberiania/Settlements-hourly.csv";
    }

    public class TownStatsPlugin : IModKitPlugin, IInitializablePlugin, IWebPlugin
    {
        public const string Version = "1.2.2-beta";
        public static TownStatsSettings Settings = new TownStatsSettings();
        static PluginConfig<TownStatsSettings> config;
        public static PluginConfig<TownStatsSettings> Config => config;   // for the optional EasyServer panel
        static Timer timer;
        string status = "starting";
        public string GetStatus() => this.status;
        public string GetCategory() => "Mods";
        public override string ToString() => "Town Stats";

        // ---- web menu (Eco serves WebClient/<GetStaticFilesPath()> as /plugins/TownStatsPlugin/) ----
        public const string WebFolder = "TownStats";
        public LocString GetMenuTitle() => Localizer.DoStr("Town stats");
        public string GetPluginIndexUrl() => "TownStatsPlugin/index.html";
        public string GetFontAwesomeIcon() => "fa fa-fw fa-line-chart";
        public string GetStaticFilesPath() { Store.EnsureWeb(); return Path.Combine("WebBin", WebFolder); }
        public string GetEmbeddedResourceNamespace() => null;

        public void Initialize(TimedTask t)
        {
            try
            {
                config = new PluginConfig<TownStatsSettings>("TownStats");
                if (config.Config != null) Settings = config.Config;
                config.SaveAsync();
                Store.EnsureWeb();
                Store.ImportOnce();
                // first measurement 5 minutes after the start (world loaded), then every interval
                timer = new Timer(_ => Store.Tick(), null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(Math.Max(10, Settings.IntervalMinutes)));
                this.status = Settings.Enabled ? "on" : "off";
                Log.WriteLine(Localizer.DoStr("[TownStats] " + Version + " loaded: " + this.status + ". /townstats in the game, web page /TownStats/index.html and the web menu."));
            }
            catch (Exception e) { this.status = "error: " + e.Message; Log.WriteLine(Localizer.DoStr("[TownStats] start failed: " + e.Message)); }
        }
    }

    /// <summary>One hourly measurement of one settlement.</summary>
    public class Row
    {
        public DateTime Time; public int Id; public string Name = "", Type = "";
        public int Citizens, Active; public double Culture, Players, Buildings, Activity, Radius, Budget, Covered, Claimed, CenterX, CenterZ, Treasury = double.NaN, Deeds = double.NaN,
            RawPlayers = double.NaN, RawBuildings = double.NaN, RawActivity = double.NaN;   // sources before Eco's balance rule (from 1.2.0)
        /// <summary>The level every source counts in full up to: the average of the two weakest raw sources (Eco 0.14.3).</summary>
        public double BalanceLevel => (RawPlayers + RawBuildings + RawActivity - Math.Max(RawPlayers, Math.Max(RawBuildings, RawActivity))) / 2;
        public bool HasRaw => !double.IsNaN(RawPlayers) && !double.IsNaN(RawBuildings) && !double.IsNaN(RawActivity);
    }

    public static class Store
    {
        static readonly object Gate = new object();
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        public static readonly string DataDir = Path.Combine("Configs", "Mods", "TownStats");
        static readonly string HistoryFile = Path.Combine(DataDir, "history.csv");
        static readonly string BorderFile = Path.Combine(DataDir, "borders.jsonl");
        static readonly string SeenFile = Path.Combine(DataDir, "seen.csv");
        static readonly string WebDir = Path.Combine("WebClient", "WebBin", TownStatsPlugin.WebFolder);
        static readonly string WebSource = Path.Combine("Mods", "UserCode", "TownStats", "web");
        const string Header = "time;id;name;type;citizens;active;culture;players;buildings;activity;radius;budget;covered;claimed;cx;cz;treasury;deeds;rawPlayers;rawBuildings;rawActivity";
        static string N(double v, string f = "0.##") => double.IsNaN(v) || double.IsInfinity(v) ? "null" : v.ToString(f, Inv);
        static string Csv(double v, string f = "0.##") => double.IsNaN(v) || double.IsInfinity(v) ? "" : v.ToString(f, Inv);
        static double D(string v) => double.TryParse(v, NumberStyles.Float, Inv, out var d) ? d : 0;
        static string Esc(string v) => (v ?? "").Replace("\\", "/").Replace("\"", "'").Replace(";", ",").Replace("\n", " ");

        /// <summary>Copies the page into the public web folder (also used as the plugin's static folder).</summary>
        public static void EnsureWeb()
        {
            try
            {
                Directory.CreateDirectory(WebDir);
                if (!Directory.Exists(WebSource)) return;
                foreach (var f in Directory.GetFiles(WebSource))
                {
                    var target = Path.Combine(WebDir, Path.GetFileName(f));
                    if (!File.Exists(target) || File.GetLastWriteTimeUtc(target) < File.GetLastWriteTimeUtc(f)) File.Copy(f, target, true);
                }
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[TownStats] web folder: " + e.Message)); }
        }

        /// <summary>Imports an older hourly log once (columns by name), so the graphs start earlier.</summary>
        public static void ImportOnce()
        {
            try
            {
                Directory.CreateDirectory(DataDir);
                if (File.Exists(HistoryFile)) return;
                var sb = new StringBuilder(Header + "\n");
                var src = TownStatsPlugin.Settings.ImportCsv;
                if (!string.IsNullOrWhiteSpace(src) && File.Exists(src))
                {
                    var lines = File.ReadAllLines(src);
                    var head = lines[0].Split(';').Select((h, i) => (h.Trim(), i)).ToDictionary(x => x.Item1, x => x.i, StringComparer.OrdinalIgnoreCase);
                    string G(string[] p, string k) => head.TryGetValue(k, out var i) && i < p.Length ? p[i] : "0";
                    int n = 0;
                    foreach (var l in lines.Skip(1))
                    {
                        var p = l.Split(';'); if (p.Length < 5) continue;
                        sb.Append(string.Join(";", G(p, "time"), "0", Esc(G(p, "settlement")), G(p, "type"), G(p, "citizens"), G(p, "active"), G(p, "culture"),
                            G(p, "countedPlayers"), G(p, "countedBuildings"), G(p, "countedActivity"), G(p, "radius"), G(p, "budget"), G(p, "covered"), G(p, "claimedPlots"), "", "", "", "")).Append('\n');
                        n++;
                    }
                    Log.WriteLine(Localizer.DoStr("[TownStats] imported " + n + " older hourly rows from " + src + "."));
                }
                File.WriteAllText(HistoryFile, sb.ToString());
            }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[TownStats] import failed: " + e.Message)); }
        }

        public static void Tick()
        {
            if (!TownStatsPlugin.Settings.Enabled) return;
            try { lock (Gate) { Measure(); WriteWeb(); } }
            catch (Exception e) { Log.WriteLine(Localizer.DoStr("[TownStats] tick failed: " + e.Message)); }
        }

        // ---------- measuring ----------
        static Dictionary<int, HashSet<long>> lastBorders;

        static void Measure()
        {
            var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm", Inv);
            var rows = new StringBuilder(); var borders = new StringBuilder();
            if (lastBorders == null) lastBorders = LoadLastBorders();
            foreach (var s in SettlementsData.Obj.Settlements.All().ToList())
            {
                try
                {
                    if (s == null || !s.Founded) continue;
                    var cd = s.CachedData; var raw = cd.CultureTreeRawSources; var cnt = Eco.Gameplay.Settlements.Culture.CultureSourceBalance.CalcCounted(raw);
                    var st = s.Influence.Stats; var c = s.InfluenceCenter;
                    double treasury = double.NaN, deeds = double.NaN;
                    try { if (s.TreasuryBankAccount != null && s.DefaultCurrency != null) treasury = s.TreasuryBankAccount.GetCurrencyHoldingVal(s.DefaultCurrency); } catch { }
                    try { deeds = cd.Deeds?.Count ?? double.NaN; } catch { }
                    rows.Append(string.Join(";", now, s.Id, Esc(s.Name), s.SettlementType, s.Citizenship.CitizenCount, s.Citizenship.ActiveCitizenCount, Csv(cd.CultureTotal),
                        Csv(cnt.Players), Csv(cnt.Buildings), Csv(cnt.Activity), Csv(s.InfluenceRadius, "0.#"), st.Budget, st.Covered, cd.ClaimedPlots?.Count ?? 0, Csv(c.X, "0"), Csv(c.Z, "0"),
                        Csv(treasury, "0.##"), Csv(deeds, "0"), Csv(raw.Players), Csv(raw.Buildings), Csv(raw.Activity))).Append('\n');
                    // border: write only what changed since the last measurement (the first time: everything)
                    var set = new HashSet<long>((cd.InfluencedPlots ?? new HashSet<Eco.Shared.Voxel.PlotPos>()).Select(p => Key(p.X, p.Y)));
                    lastBorders.TryGetValue(s.Id, out var before);
                    var add = before == null ? set.ToList() : set.Where(k => !before.Contains(k)).ToList();
                    var rem = before == null ? new List<long>() : before.Where(k => !set.Contains(k)).ToList();
                    if (before == null || add.Count > 0 || rem.Count > 0)
                        borders.Append("{\"t\":\"").Append(now).Append("\",\"id\":").Append(s.Id).Append(",\"full\":").Append(before == null ? "true" : "false")
                               .Append(",\"add\":[").Append(string.Join(",", add)).Append("],\"rem\":[").Append(string.Join(",", rem)).Append("]}\n");
                    lastBorders[s.Id] = set;
                }
                catch (Exception e) { Log.WriteLine(Localizer.DoStr("[TownStats] settlement skipped: " + e.Message)); }
            }
            File.AppendAllText(HistoryFile, rows.ToString());
            if (borders.Length > 0) File.AppendAllText(BorderFile, borders.ToString());
        }

        // A plot as one number: x * 100000 + y (plot coordinates, world wraps, both positive).
        static long Key(int x, int y) => (long)x * 100000 + y;

        static Dictionary<int, HashSet<long>> LoadLastBorders()
        {
            var result = new Dictionary<int, HashSet<long>>();
            if (!File.Exists(BorderFile)) return result;
            foreach (var line in File.ReadLines(BorderFile))
            {
                var id = (int)D(Between(line, "\"id\":", ","));
                if (!result.TryGetValue(id, out var set) || line.Contains("\"full\":true")) result[id] = set = new HashSet<long>();
                foreach (var k in Nums(Between(line, "\"add\":[", "]"))) set.Add(k);
                foreach (var k in Nums(Between(line, "\"rem\":[", "]"))) set.Remove(k);
            }
            return result;
        }

        static string Between(string s, string a, string b) { int i = s.IndexOf(a); if (i < 0) return ""; i += a.Length; int j = s.IndexOf(b, i); return j < 0 ? s.Substring(i) : s.Substring(i, j - i); }
        static IEnumerable<long> Nums(string list) => list.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => long.TryParse(x, out var v) ? v : -1).Where(v => v >= 0);

        public static List<Row> LoadRows()
        {
            var list = new List<Row>();
            if (!File.Exists(HistoryFile)) return list;
            var cutoff = DateTime.Now.AddDays(-Math.Max(1, TownStatsPlugin.Settings.KeepDays));
            foreach (var l in File.ReadLines(HistoryFile).Skip(1))
            {
                var p = l.Split(';'); if (p.Length < 14) continue;
                if (!DateTime.TryParseExact(p[0], "yyyy-MM-dd HH:mm", Inv, DateTimeStyles.None, out var t) || t < cutoff) continue;
                list.Add(new Row { Time = t, Id = (int)D(p[1]), Name = p[2], Type = p[3], Citizens = (int)D(p[4]), Active = (int)D(p[5]), Culture = D(p[6]), Players = D(p[7]), Buildings = D(p[8]),
                                   Activity = D(p[9]), Radius = D(p[10]), Budget = D(p[11]), Covered = D(p[12]), Claimed = D(p[13]), CenterX = p.Length > 14 ? D(p[14]) : 0, CenterZ = p.Length > 15 ? D(p[15]) : 0,
                                   Treasury = p.Length > 16 && p[16] != "" ? D(p[16]) : double.NaN, Deeds = p.Length > 17 && p[17] != "" ? D(p[17]) : double.NaN,
                                   RawPlayers = p.Length > 18 && p[18] != "" ? D(p[18]) : double.NaN, RawBuildings = p.Length > 19 && p[19] != "" ? D(p[19]) : double.NaN,
                                   RawActivity = p.Length > 20 && p[20] != "" ? D(p[20]) : double.NaN });
            }
            return list;
        }

        // ---------- claim history from Eco's own statistics ----------
        /// <summary>[minutes since 1970 (UTC), plotX, plotY, +1 claim / -1 unclaim] for the whole world, oldest first.</summary>
        static List<long[]> ClaimEvents(out string note)
        {
            note = "";
            var result = new List<long[]>();
            if (!TownStatsPlugin.Settings.ClaimHistory) { note = "off"; return result; }
            try
            {
                var rows = Query("ClaimOrUnclaimProperty", new[] { "Time", "ActionLocation_X", "ActionLocation_Z", "ClaimedOrUnclaimed" }, out note);
                if (rows == null) return result;
                foreach (object[] r in rows)
                {
                    var when = StatTime(r[0]);
                    long minutes = (long)(when - DateTime.UnixEpoch).TotalMinutes;
                    int px = (int)Math.Floor(Convert.ToDouble(r[1], Inv) / 5), pz = (int)Math.Floor(Convert.ToDouble(r[2], Inv) / 5);
                    result.Add(new long[] { minutes, px, pz, Convert.ToString(r[3], Inv).StartsWith("Unclaim", StringComparison.OrdinalIgnoreCase) ? -1 : 1 });
                }
            }
            catch (Exception e) { note = e.Message; }
            return result;
        }

        // ---------- generic access to Eco's statistics ----------
        static double nowStat; static DateTime nowUtc;
        /// <summary>Statistics time (seconds) as a UTC moment. Valid after a Query in the same run.</summary>
        static DateTime StatTime(object t) => nowUtc.AddSeconds(Convert.ToDouble(t, Inv) - nowStat);

        /// <summary>Rows of one statistics table (only the given columns, oldest first), or null with a note.</summary>
        static List<object[]> Query(string table, string[] columns, out string note, string where = null)
        {
            note = "";
            try
            {
                var stats = Eco.Core.PluginManager.GetPlugin<Eco.Stats.Stats>();
                var db = stats?.Database;
                if (db == null) { note = "no statistics database"; return null; }
                var have = db.ColumnsOf(table);
                if (have == null || columns.Any(c => !have.Contains(c))) { note = "no " + table + " statistics yet"; return null; }
                nowStat = Eco.Stats.Stats.GetStatsTime(); nowUtc = DateTime.UtcNow;
                // Eco's Read<T>(sql, parameters, Func<DbDataReader, T>) is called by reflection: UserCode cannot reference System.Data.Common.
                var read = db.GetType().GetMethods().FirstOrDefault(m => m.Name == "Read" && m.IsGenericMethodDefinition && m.GetParameters().Length == 3);
                var readerType = read?.GetParameters()[2].ParameterType.GetGenericArguments()[0];
                if (read == null || readerType == null) { note = "statistics cannot be read on this Eco version"; return null; }
                var funcType = typeof(Func<,>).MakeGenericType(readerType, typeof(object[]));
                var rowReader = Delegate.CreateDelegate(funcType, typeof(Store).GetMethod(nameof(RowValues), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static));
                var rows = (System.Collections.IEnumerable)read.MakeGenericMethod(typeof(object[])).Invoke(db, new object[] {
                    "SELECT " + string.Join(", ", columns) + " FROM " + table + (where != null ? " WHERE " + where : "") + " ORDER BY Time", Array.Empty<(string, object)>(), rowReader });
                return rows.Cast<object[]>().ToList();
            }
            catch (Exception e) { note = e.InnerException?.Message ?? e.Message; return null; }
        }

        static double Num(object v) { try { return v == null || v is DBNull ? 0 : Convert.ToDouble(v, Inv); } catch { return 0; } }
        static long Id(object v) { try { return v == null || v is DBNull ? 0 : Convert.ToInt64(v, Inv); } catch { return 0; } }

        /// <summary>Per day since the start of the world, from Eco's statistics: citizens joining/leaving, tax income
        /// (in the town's own currency), blocks built and objects placed inside the town's border today.</summary>
        static string Daily(Settlement s, List<object[]> joins, List<object[]> leaves, List<object[]> taxes, List<object[]> built, List<object[]> placed)
        {
            var days = new SortedDictionary<DateTime, double[]>();   // joined, left, tax, built, placed
            double[] Day(object t) { var d = StatTime(t).ToLocalTime().Date; if (!days.TryGetValue(d, out var v)) days[d] = v = new double[5]; return v; }
            long id = s.Id; long cur = 0; try { cur = s.DefaultCurrency?.Id ?? 0; } catch { }
            if (joins != null) foreach (var r in joins) if (Id(r[1]) == id) Day(r[0])[0]++;
            if (leaves != null) foreach (var r in leaves) if (Id(r[1]) == id) Day(r[0])[1]++;
            if (taxes != null) foreach (var r in taxes) if (Id(r[1]) == id && (cur == 0 || Id(r[2]) == cur)) Day(r[0])[2] += Num(r[3]);
            var area = new HashSet<long>((s.CachedData.InfluencedPlots ?? new HashSet<Eco.Shared.Voxel.PlotPos>()).Select(p => Key(p.X, p.Y)));
            foreach (var p in s.CachedData.ClaimedPlots ?? new HashSet<Eco.Shared.Voxel.PlotPos>()) area.Add(Key(p.X, p.Y));
            bool Inside(object x, object z) => area.Contains(Key((int)Math.Floor(Num(x) / 5), (int)Math.Floor(Num(z) / 5)));
            if (built != null) foreach (var r in built) if (Convert.ToString(r[3], Inv) == "Constructed" && Inside(r[1], r[2])) Day(r[0])[3] += Math.Max(1, Num(r[4]));
            if (placed != null) foreach (var r in placed) if (Convert.ToString(r[3], Inv) == "PlacingObject" && Inside(r[1], r[2])) Day(r[0])[4] += Math.Max(1, Num(r[4]));
            if (days.Count == 0) return "null";
            // every day from the first event (or the founding) until today, so the graphs have no gaps
            var first = days.Keys.First();
            var sb = new StringBuilder(); var dl = new List<string>(); var cols = new List<string>[6]; for (int i = 0; i < 6; i++) cols[i] = new List<string>();
            double citizens = 0;
            for (var d = first; d <= DateTime.Now.Date; d = d.AddDays(1))
            {
                days.TryGetValue(d, out var v); v ??= new double[5];
                citizens += v[0] - v[1];
                dl.Add("\"" + d.ToString("yyyy-MM-dd", Inv) + "\"");
                cols[0].Add(N(v[0], "0")); cols[1].Add(N(v[1], "0")); cols[2].Add(N(Math.Max(0, citizens), "0")); cols[3].Add(N(v[2], "0.##")); cols[4].Add(N(v[3], "0")); cols[5].Add(N(v[4], "0"));
            }
            string currency = ""; try { currency = s.DefaultCurrency?.Name ?? ""; } catch { }
            sb.Append("{\"d\":[").Append(string.Join(",", dl)).Append("],\"joined\":[").Append(string.Join(",", cols[0])).Append("],\"left\":[").Append(string.Join(",", cols[1]))
              .Append("],\"citizens\":[").Append(string.Join(",", cols[2])).Append("],\"tax\":[").Append(string.Join(",", cols[3])).Append("],\"built\":[").Append(string.Join(",", cols[4]))
              .Append("],\"placed\":[").Append(string.Join(",", cols[5])).Append("],\"currency\":\"").Append(Esc(currency)).Append("\"}");
            return sb.ToString();
        }

        /// <summary>The game's own quick-join link for this server (eco://connect/&lt;server id&gt;). The web front page lost it in 0.14.3.</summary>
        static string JoinUrl()
        {
            try
            {
                // Looked up by name: mods are not compiled against the networking assembly.
                var t = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("Eco.Plugins.Networking.NetworkManager", false)).FirstOrDefault(x => x != null);
                var v = t?.GetProperty("ServerID", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null) ?? t?.GetField("ServerID", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
                return v is Guid id && id != Guid.Empty ? "eco://connect/" + id.ToString("D") : "";
            }
            catch { return ""; }
        }

        /// <summary>One row of a database reader as values (the reader is passed in as object).</summary>
        static object[] RowValues(object reader)
        {
            var t = reader.GetType();
            int n = (int)t.GetProperty("FieldCount").GetValue(reader);
            var get = t.GetMethod("GetValue", new[] { typeof(int) });
            var values = new object[n];
            for (int i = 0; i < n; i++) values[i] = get.Invoke(reader, new object[] { i });
            return values;
        }

        // ---------- web data ----------
        public static void WriteWeb()
        {
            EnsureWeb();
            var rows = LoadRows();
            var size = Eco.Shared.Voxel.World.WrappedVoxelSize;
            var sb = new StringBuilder();
            sb.Append("{\"generated\":\"").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm", Inv)).Append("\",\"version\":\"").Append(TownStatsPlugin.Version)
              .Append("\",\"join\":\"").Append(JoinUrl())
              .Append("\",\"world\":{\"x\":").Append(size.X).Append(",\"z\":").Append(size.Z).Append("},\"towns\":[");
            bool first = true;
            var live = SettlementsData.Obj.Settlements.All().Where(s => s != null && s.Founded).ToList();
            var joins = Query("BecomeCitizen", new[] { "Time", "Settlement" }, out _);
            var leaves = Query("LeaveCitizenship", new[] { "Time", "Settlement" }, out _);
            var taxes = Query("PayTax", new[] { "Time", "Settlement", "Currency", "CurrencyAmount" }, out _);
            var built = Query("ConstructOrDeconstruct", new[] { "Time", "ActionLocation_X", "ActionLocation_Z", "ConstructedOrDeconstructed", "Count" }, out _, "ConstructedOrDeconstructed = 'Constructed'");
            var placed = Query("PlaceOrPickUpObject", new[] { "Time", "ActionLocation_X", "ActionLocation_Z", "PlacedOrPickedUp", "Count" }, out _, "PlacedOrPickedUp = 'PlacingObject'");
            // towns: live settlements plus names that only exist in the history (for example disbanded ones)
            var names = live.Select(s => s.Name).Concat(rows.Select(r => r.Name)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var name in names)
            {
                var s = live.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                var h = rows.Where(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase)).OrderBy(r => r.Time).ToList();
                int id = s?.Id ?? h.Select(r => r.Id).LastOrDefault(x => x != 0);
                if (!first) sb.Append(','); first = false;
                sb.Append("{\"name\":\"").Append(Esc(name)).Append("\",\"id\":").Append(id).Append(",\"type\":\"").Append(s?.SettlementType.ToString() ?? h.LastOrDefault()?.Type ?? "")
                  .Append("\",\"active\":").Append(s != null ? "true" : "false");
                if (s != null)
                {
                    var c = s.InfluenceCenter; var col = s.Color;
                    sb.Append(",\"center\":[").Append(N(c.X, "0")).Append(',').Append(N(c.Z, "0")).Append("],\"color\":\"#")
                      .Append(((int)(col.R * 255)).ToString("x2")).Append(((int)(col.G * 255)).ToString("x2")).Append(((int)(col.B * 255)).ToString("x2")).Append('"');
                    sb.Append(",\"plots\":[").Append(string.Join(",", (s.CachedData.InfluencedPlots ?? new HashSet<Eco.Shared.Voxel.PlotPos>()).Select(p => "[" + p.X + "," + p.Y + "]"))).Append(']');
                    sb.Append(",\"claimed\":[").Append(string.Join(",", (s.CachedData.ClaimedPlots ?? new HashSet<Eco.Shared.Voxel.PlotPos>()).Select(p => "[" + p.X + "," + p.Y + "]"))).Append(']');
                }
                sb.Append(",\"history\":{");
                void Series(string key, Func<Row, string> get, bool last = false) { sb.Append('"').Append(key).Append("\":[").Append(string.Join(",", h.Select(get))).Append(']'); if (!last) sb.Append(','); }
                Series("t", r => "\"" + r.Time.ToString("yyyy-MM-dd HH:mm", Inv) + "\"");
                Series("culture", r => N(r.Culture)); Series("players", r => N(r.Players)); Series("buildings", r => N(r.Buildings)); Series("activity", r => N(r.Activity));
                Series("budget", r => N(r.Budget, "0")); Series("radius", r => N(r.Radius, "0.#")); Series("claimed", r => N(r.Claimed, "0"));
                Series("citizens", r => r.Citizens.ToString(Inv)); Series("active", r => r.Active.ToString(Inv));
                Series("treasury", r => N(r.Treasury, "0.##")); Series("deeds", r => N(r.Deeds, "0"));
                Series("rawPlayers", r => N(r.RawPlayers)); Series("rawBuildings", r => N(r.RawBuildings)); Series("rawActivity", r => N(r.RawActivity));
                Series("level", r => N(r.HasRaw ? r.BalanceLevel : double.NaN), true);
                sb.Append('}');
                string daily = "null";
                if (s != null) { try { daily = Daily(s, joins, leaves, taxes, built, placed); } catch (Exception e) { Log.WriteLine(Localizer.DoStr("[TownStats] daily statistics for " + s.Name + " skipped: " + e.Message)); } }
                sb.Append(",\"daily\":").Append(daily).Append('}');
            }
            sb.Append("],\"borders\":[");
            if (File.Exists(BorderFile))
            {
                var cutoff = DateTime.Now.AddDays(-Math.Max(1, TownStatsPlugin.Settings.KeepDays)).ToString("yyyy-MM-dd HH:mm", Inv);
                bool f2 = true;
                foreach (var line in File.ReadLines(BorderFile)) { if (string.CompareOrdinal(Between(line, "\"t\":\"", "\""), cutoff) < 0 && !line.Contains("\"full\":true")) continue; if (!f2) sb.Append(','); f2 = false; sb.Append(line.Trim()); }
            }
            var claims = ClaimEvents(out var note);
            sb.Append("],\"claimNote\":\"").Append(Esc(note)).Append("\",\"claims\":[").Append(string.Join(",", claims.Select(c => "[" + c[0] + "," + c[1] + "," + c[2] + "," + c[3] + "]"))).Append("]}");
            Directory.CreateDirectory(WebDir);
            var tmp = Path.Combine(WebDir, "towns.json.tmp");
            File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
            File.Copy(tmp, Path.Combine(WebDir, "towns.json"), true);
            File.Delete(tmp);
        }

        // ---------- in the game ----------
        static Dictionary<string, string> seen;
        static string Arrow(double d, string f = "0.#") => Math.Abs(d) < 0.05 ? "<color=#999999>no change</color>" : d > 0 ? "<color=green>+" + N(d, f) + "</color>" : "<color=red>" + N(d, f) + "</color>";
        static Row At(List<Row> rows, DateTime when) { Row best = null; foreach (var r in rows) { if (r.Time <= when) best = r; else break; } return best; }

        public static string Panel(User user)
        {
            var all = LoadRows();
            if (all.Count == 0) return "No measurements yet. The first one is made a few minutes after the server starts.";
            var sb = new StringBuilder();
            lock (Gate)
            {
                if (seen == null) { seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); try { if (File.Exists(SeenFile)) foreach (var l in File.ReadAllLines(SeenFile)) { var i = l.IndexOf('\t'); if (i > 0) seen[l.Substring(0, i)] = l.Substring(i + 1); } } catch { } }
                foreach (var g in all.GroupBy(r => r.Name, StringComparer.OrdinalIgnoreCase).OrderBy(g => g.Key))
                {
                    var rows = g.OrderBy(r => r.Time).ToList(); var now = rows[rows.Count - 1];
                    if (now.Time < DateTime.Now.AddDays(-2)) continue;   // no longer measured
                    sb.AppendLine("<b>" + g.Key + "</b> (" + now.Type + "): " + now.Citizens + " citizens, " + now.Active + " active.");
                    var key = user.Name + "|" + g.Key; Row before = null;
                    if (seen.TryGetValue(key, out var old)) { var p = old.Split(';'); if (p.Length >= 5 && DateTime.TryParseExact(p[0], "yyyy-MM-dd HH:mm", Inv, DateTimeStyles.None, out var t)) before = new Row { Time = t, Culture = D(p[1]), Budget = D(p[2]), Radius = D(p[3]), Claimed = D(p[4]) }; }
                    var day = At(rows, now.Time.AddHours(-24)); var week = At(rows, now.Time.AddDays(-7));
                    void Line(string label, Func<Row, double> get, string unit, string f)
                    {
                        var parts = new List<string>();
                        if (before != null) parts.Add(Arrow(get(now) - get(before), f) + " since you last looked");
                        if (day != null) parts.Add(Arrow(get(now) - get(day), f) + " in 24 h");
                        if (week != null) parts.Add(Arrow(get(now) - get(week), f) + " in 7 days");
                        sb.AppendLine("  " + label + ": <b>" + N(get(now), f) + "</b>" + unit + (parts.Count > 0 ? "   " + string.Join(" · ", parts) : ""));
                    }
                    Line("Culture", r => r.Culture, "", "0.#");
                    if (now.HasRaw)
                    {
                        // The three sources of town culture: what was earned (raw) and what Eco counts after its balance rule.
                        var src = new[] { ("Citizens", now.RawPlayers, now.Players), ("Buildings and art", now.RawBuildings, now.Buildings), ("Activity", now.RawActivity, now.Activity) };
                        var weakest = src.OrderBy(x => x.Item2).First().Item1;
                        sb.AppendLine("    Sources (earned → counted): " + string.Join(" · ", src.Select(x => (x.Item1 == weakest ? "<color=orange>" + x.Item1 + "</color>" : x.Item1) + " " + N(x.Item2, "0.#") + " → <b>" + N(x.Item3, "0.#") + "</b>")));
                        sb.AppendLine("    A source counts in full up to <b>" + N(now.BalanceLevel, "0.#") + "</b> (the average of the two weakest), above that only its square root. Weakest now: <color=orange>" + weakest + "</color>.");
                    }
                    Line("Border (influence)", r => r.Budget, " plots", "0");
                    Line("Claimed land", r => r.Claimed, " plots", "0");
                    sb.AppendLine();
                    seen[key] = string.Join(";", now.Time.ToString("yyyy-MM-dd HH:mm", Inv), N(now.Culture), N(now.Budget, "0"), N(now.Radius, "0.#"), N(now.Claimed, "0"));
                }
                try { File.WriteAllLines(SeenFile, seen.Select(k => k.Key + "\t" + k.Value)); } catch { }
            }
            sb.AppendLine("Graphs and a map you can play back in time: open the web page (press G, menu \"Town stats\").");
            return sb.ToString();
        }
    }

    [ChatCommandHandler]
    public static class TownStatsCommands
    {
        [ChatCommand("Culture, border and claimed land of every settlement, and what changed since you last looked.", ChatAuthorizationLevel.User)]
        public static void TownStats(User user)
        {
            string text; try { text = Store.Panel(user); } catch (Exception e) { text = "Town stats could not be read: " + e.Message; }
            user.Player?.OpenInfoPanel(Localizer.DoStr("Town stats"), Localizer.NotLocalizedStr(text), "TownStats");
        }

        [ChatCommand("Admin: measure now and write the web data.", ChatAuthorizationLevel.Admin)]
        public static void TownStatsRefresh(User user) { Store.Tick(); user.Player?.InfoBoxLocStr("Town stats: measured and web data written."); }
    }
}
