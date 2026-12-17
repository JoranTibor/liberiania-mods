# Day/Night Lights 1.0.4 (Eco 0.14.3.1)

Lights switch off at sunrise and back on at sunset. Players stay in control: a light switched on during the day stays on, and every light has its own day/night switch.

## What it does

- **Sunrise:** every light that is on is switched off and remembered.
- **Sunset:** every light that follows the schedule is switched back on. Lights a player switched off themselves at night stay off. This also works after the server restored a world backup (1.0.2).
- **Manual override:** switch a light on during the day (a cellar, a mine, a dark shop) and it stays on, day and night, until you switch it off yourself. After that it follows day and night again.
- **Per-light switch:** every vanilla light gets a **Day/night switch** tab with a button. Off = this light is never switched automatically. Needs full access to the light.
- **Fuel:** lights that burn fuel use none while they are switched off.
- **Performance:** fewer active lights during the day means less lighting work for clients with weaker GPUs. Since 1.0.4 the mod scans all world objects only at day/night changes, at start-up and every `FullScanMinutes`; in between it only checks the lights it already knows, so a check costs almost nothing on big worlds.

Which lights: every object with an on/off switch whose housing "Furniture Type" is **Lights**. That is all 34 vanilla lights (candles, torches, braziers, lanterns, street lights, ceiling, table, floor and kitchen lamps) and lights from other mods that use the same type. Lights from other mods are scheduled too, but only get the switch tab if you add one line for them (see the bottom of `DayNightLights.cs`).

## Install

Copy `Mods/UserCode/DayNightLights/` into your server folder (or install from mod.io with the server's mod browser) and restart the server. Works on a running world; no new world needed.

## Settings

Created on first start at `Configs/DayNightLights.eco` (Eco's own config format). Restart the server after changing them.

| Setting | Default | What it does |
|---|---|---|
| `Enabled` | `true` | Turn the schedule off without removing the mod. When `false`, the next start switches every auto-off light back on once. |
| `StartDelayMinutes` | `6` | Wait after start-up before the first check. |
| `CheckIntervalSeconds` | `60` | How often to check. Lights only switch when day/night changes. |
| `BatchSize` / `BatchPauseMilliseconds` | `25` / `200` | Switch lights in small groups with a short pause, to spread the load. |
| `RoomLimitTypes` | `["Lights"]` | Housing furniture types that count as a light. |
| `ExcludedObjects` | `[]` | Object class names to leave alone, e.g. `"StreetlampObject"`. |
| `SkipLightsInsideRooms` | `false` | Leave lights in enclosed rooms alone (see the note on room value). |
| `LogSwitches` | `true` | Log a line each time lights are switched. |
| `UseRealClock` | `false` | `false` = follow the Eco day/night. `true` = follow the real sunrise and sunset in the server's local time (see below). |
| `SunriseHours` / `SunsetHours` | Amsterdam | Real-clock mode: 12 values each (January..December), local hours as decimals (`8.5` = 08:30). |
| `RealClockMarginMinutes` | `30` | Real-clock mode: lights go on this long before sunset and off this long after sunrise. |
| `FullScanMinutes` | `10` | 1.0.4: minutes between full scans of all world objects. A light placed during the day is switched off at the next full scan. `0` = scan everything every check (1.0.3 behaviour). |

**Tip:** with the Eco clock, how long a day lasts is set by `TimeOfDayScale` in `Configs/EcoSim.eco` (vanilla 48 = an Eco day of 30 real minutes; 24 = one hour; 12 = two hours). A slower day means fewer switches. With `UseRealClock` the lights switch only twice a real day, whatever the Eco day does.

Admin command: `/daynightlights` shows the status.

## Good to know

- **Room value:** Eco gives no housing or culture value for a light that is switched off. While lights are auto-off during the day, they do not count. Turn off the day/night switch on lights in rooms where that matters, or set `SkipLightsInsideRooms` to `true`.
- **State** is kept in `Configs/Mods/DayNightLights/DayNightLights-state.txt` (auto-off, kept on, or switched off by a player at night, by position).
- **Removing the mod:** set `Enabled` to `false` and restart once; a few minutes after start-up every light the mod switched off goes back on. Then remove the mod. The switch tab is saved on each light, so make a backup of `Storage` before removing it from a running world.
- **Built for:** Eco 0.14.3.1 beta release-1130 (compiled against the 1130 reference assemblies and tested on a 1130 test server). The schedule, the switch tab and the restore fix run on the Liberiania server.

## Changelog

- **1.0.4:** FASTER: full scan of all world objects only at day/night changes, at start-up and every `FullScanMinutes` (new setting, default 10); in between only known lights are checked. Lights placed during the day go off at the next full scan. Built for Eco 0.14.3.1.
- **1.0.3:** NEW: optional real-clock mode (`UseRealClock`, default off) with sunrise/sunset per month (default Amsterdam) and a 30-minute margin. Nothing changes unless you turn it on.
- **1.0.2:** FIX: after a world backup restore (for example after a power cut) lights could stay off at night. At sunset every light that follows the schedule now switches on, except lights a player switched off at night.
- **1.0.1:** FIX: compiles on every server (1.0.0 used System.Text.Json, which the Eco mod compiler does not reference). Settings now in `Configs/DayNightLights.eco`.
- **1.0.0:** first release.

Made for Liberiania [Sv Liber] (NL/ENG, never ending world): https://discord.gg/sQHU6FVXKV
Support (voluntary, never in-game advantages): https://ko-fi.com/jorantibor
