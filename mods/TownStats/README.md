# Town Stats 1.0.0-beta (Eco 0.14.3)

History of every settlement on your Eco server, with its own page in the server's web menu (like GoodPrice does).
Pick a town from the list and see how its culture, citizens, buildings, budget and claimed land change over time.
A map with a time slider replays how the land was claimed. Server-side only (UserCode), no client download.

What you get
- Web menu entry **Town stats** (needs the normal in-game web login, like every plugin page). Also at `<your web address>/TownStats/index.html`.
- Overview table of all settlements, per-town tiles (change since your last visit, last 24 hours, last 7 days), charts with period buttons.
- Map with a time slider and Play:
  - claims come from Eco's own statistics back to the start of the world;
  - borders from the day you install the mod;
  - before that, an estimated circle from the influence radius.
- "▶ Join this server" link (eco://connect/<server id>). In Eco 0.14.3 the web front page lost its quick-join link; this gives players one back.
- In-game: `/townstats` (overview pop-up). Admin: `/townstatsrefresh`.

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
- 1.0.0-beta: first beta. Generic version of Liberiania's own town report: works for every server and every settlement (selection list).
  Old Liberiania culture history (Settlements-hourly.csv) is imported once when present.
