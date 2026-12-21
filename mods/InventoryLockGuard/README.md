# Inventory Lock Guard 1.0.0 (Eco 0.14.3)

**Temporary workaround** until Strange Loop Games' fix for #16378 is in a build. Notices when crafting stops for everyone because a player's inventory stays locked, and tells the admins.

## Why
In Eco 0.14.3 a player inventory can stay locked forever. Strange Loop Games' release note for **#16378**: *crafting and all other world objects stopped working server-wide when a player's food spoiled or moved while the "eat to work" prompt was open.* Only a restart fixes it. Until the fix is in a build, players usually notice first ("nothing crafts any more").

This mod cannot release the lock (only the thread that took it can), but it notices it within a few minutes:

- Every 20 seconds it tries the lock of every player inventory for at most 50 ms and releases it at once. A normal lock lasts milliseconds.
- An inventory that stays locked for 3 minutes is reported: a line in the server log, a message to the admins online, and, if you want, a line in a restart request file for your watchdog or panel.
- It runs on its own background thread, changes nothing in the world and writes nothing to the save. Remove it once the game has the fix.

## Install
Copy the `InventoryLockGuard` folder to `Mods/UserCode/` and restart. Server side only.

## Settings (`Configs/InventoryLockGuard.eco`, created on first start)
| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | true | on or off |
| `CheckSeconds` | 20 | seconds between checks (minimum 5) |
| `StuckMinutes` | 3 | minutes before a lock counts as stuck (minimum 1) |
| `RestartRequestFile` | empty | optional file, relative to the server folder, that gets one line when a stuck lock is found (added, never overwritten). Example for the [Eco Server Watchdog](https://mod.io/g/eco/m/eco-server-watchdog-windows): `Watchdog/HERSTART-VERZOEK.txt` |
| `RestartRequestText` | URGENT … | the line written to that file |

## Command
`/inventorylockguard` (admins): state of the check.

## Load and stability
One short `TryEnter` per player inventory every 20 seconds on one background thread; no tick work, no Harmony, no overrides. Tested on a 0.14.3.2 test server with a deliberately stuck lock: reported after the set time, restart request written, no false reports.

## Changelog
- 1.0.0 (21 Dec 2026): first version.

## Credits
JoranTibor for Liberiania [Sv Liber] (Discord https://discord.gg/sQHU6FVXKV). Thanks to Strange Loop Games for the clear release note of #16378. Open source: https://github.com/JoranTibor/liberiania-mods

Support (voluntary, never any in-game advantage): https://ko-fi.com/jorantibor
