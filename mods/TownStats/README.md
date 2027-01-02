# Town Stats 1.2.2-beta (Eco 0.14.3)

History of every settlement on your Eco server, with its own page in the server's web menu (like GoodPrice does).
Pick a town from the list and see how its culture, citizens, buildings, budget and claimed land change over time.
A map with a time slider replays how the land was claimed. Server-side only (UserCode), no client download.

What you get
- Web menu entry **Town stats** (needs the normal in-game web login, like every plugin page). Also at `<your web address>/TownStats/index.html`.
- Overview table of all settlements, plus a graph that compares all settlements on one measurement.
- Per town: tiles (culture, border, claimed land, citizens, treasury, deeds) with the change since your last visit, in 24 hours and in 7 days.
- Graphs per town: culture and its sources, border and claimed land, citizens, citizens joining and leaving, tax income, treasury,
  building inside the border, deeds, and "Make your own graph" (tick any measurements).
- Choose the period (2/7/30/90 days, everything, or your own from-to dates) and the graph type (auto, lines or bars).
  Bars group the values per hour, day or week, depending on the period. Every graph has a CSV download.
- Map with a time slider and Play:
  - claims come from Eco's own statistics back to the start of the world;
  - borders from the day you install the mod;
  - before that, an estimated circle from the influence radius.
- "▶ Join this server" link (eco://connect/<server id>). In Eco 0.14.3 the web front page lost its quick-join link; this gives players one back.
- In-game: `/townstats` (overview pop-up). Admin: `/townstatsrefresh`.

What history you get on a new server
- From the day you install it, Town Stats measures every hour: culture (and its sources), border, radius, claimed land, citizens, active citizens, treasury and deeds. Eco itself does not keep a history of these.
- Straight away from Eco's own statistics, back to the start of the world:
  - claimed land (the map);
  - per day: citizens joining and leaving (and so the number of citizens), tax income in the town's own currency, and blocks built and objects placed inside today's border.

Install: copy `Mods/UserCode/TownStats/` (with the `web` folder) into your server's `Mods/UserCode/` and restart.
Settings: `Configs/TownStats.eco` (Enabled, IntervalMinutes = 60, KeepDays = 365, ClaimHistory = true, ImportCsv).
Data: `Configs/Mods/TownStats/` (history.csv, borders.jsonl). Web files are copied to `WebClient/WebBin/TownStats/` at start.

Load and stability: one measurement per hour (default) and the stats database is read once per run. Nothing runs per tick.
Removing the mod leaves only its own data files; no world data is changed.

Beta: tested in a sandbox server on Eco 0.14.3.1 beta release-1130; first live test on Liberiania. Please report issues in the mod.io comments.

🙏 Wanted: feedback and 3D artists. A town noticeboard model that shows these stats in-game would make this much nicer.
If you want to make one, comment on mod.io or join our Discord. We only use art made for us with your permission, and we credit you.

Made for Liberiania [Sv Liber], a long-term never-wiped Eco server. Discord: https://discord.gg/sQHU6FVXKV
Open source: https://github.com/JoranTibor/liberiania-mods/tree/main/mods/TownStats

Changelog
- 1.2.2-beta (2 Jan 2027): EasyServer validation code added, so the panel shows Town Stats as Verified. No other changes.
- 1.2.1-beta (30 Dec 2026): optional EasyServer panel (`EasyServerBridge.cs`): the settings show up in EasyServer by Orflash-EcoSim (Mods & Plugins > Plugins). Without EasyServer the file does nothing.
- 1.2.0-beta (21 Dec 2026):
  - Culture balance: per settlement the three sources of culture (citizens, buildings and art, activity) as earned and as counted by Eco's balance rule, the level sources count in full up to, and the weakest source. In `/townstats` and on the town's web page (table with bars and the change in 24 hours).
  - History has three new columns (rawPlayers, rawBuildings, rawActivity); older rows stay valid.
- 1.1.0-beta:
  - New measurements: treasury and deeds (hourly).
  - New from Eco's statistics, per day since the start of the world: citizens (joining, leaving, total), tax income, blocks built and objects placed inside the border.
  - New graphs: citizens, joining/leaving, tax income, treasury, building, deeds, "Make your own graph" and "Compare settlements".
  - Choose the period (presets or your own dates) and lines or bars; CSV download per graph.
  - Older history files keep working; new columns are simply empty for old rows.
- 1.0.0-beta: first beta. Generic version of Liberiania's own town report: works for every server and every settlement (selection list).
  Old Liberiania culture history (Settlements-hourly.csv) is imported once when present.
