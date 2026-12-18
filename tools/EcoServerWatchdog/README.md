# Eco Server Watchdog 1.3.1 (Windows)

Keeps your dedicated Eco server online without you watching it:
- starts the server after a **Windows reboot** (power cut, Windows Update),
- starts it again after a **crash**,
- starts it after the **daily restart** of Eco (`AutoShutdownHour` in `Configs/Maintenance.eco`),
- optional: notices when your **public IP changes** (home servers), updates your config and restarts cleanly,
- optional: posts a short **Discord message** before and after an automatic restart,
- **new in 1.1.0: a broken mod update no longer keeps your server down.** After every complete start the watchdog
  keeps a copy of your `Mods/UserCode` `.cs` files. If a start fails, it puts the changed files back to that copy,
  sets new files aside and starts again (switch off with `$RollbackModCode = $false`).
- **new in 1.3.0: mod queue.** DLL mods can only be replaced while the server is stopped. Put the new files in
  `mod-queue\` (same folders as under `Mods\`) and they go into place at the next start, for example the daily restart.
  No extra restart needed. Optional: a slightly higher priority and a minimum working set for the server.

It is a set of PowerShell scripts plus a Windows scheduled task. **It is not a game mod**: Eco does not load it,
players download nothing, and it changes nothing in your world. It never kills the server: every restart is a clean
Ctrl+C stop (the world is saved). If you stop the server yourself, it stays off until you start it again.

Tested on Windows 11 with Eco 0.14.2.1 and 0.14.3.1 (dedicated server from Steam). PowerShell 5.1 (built into Windows) is enough.

## Install (10 minutes)
1. **Put the folder** `EcoServerWatchdog` inside your Eco Server folder, next to `EcoServer.exe`
   (for example `C:\Program Files (x86)\Steam\steamapps\common\Eco Server\EcoServerWatchdog\`).
   Somewhere else? Then set `$ServerDir` at the top of `watchdog.ps1`.
2. **Check the settings** at the top of `watchdog.ps1` (all optional):
   - `$WebPort` = your `WebServerPort` from `Configs/Network.eco` (default 3001). Used to count online players before a restart.
   - `$CheckPublicIp = $true` only if your internet provider sometimes gives you a new IP and players connect with an IP.
     Add other files that contain your IP to `$IpFilesToUpdate` (for example `'Configs\DiscordLink.eco'`).
     With a domain name or a fixed IP: leave it `$false`.
   - `$MaxRestartsPerDay`, warning times and the Discord texts.
3. **Make a server token.** The task runs without a logged-in user, so the server cannot use your Steam login.
   Go to https://play.eco -> Login -> *Server Authentication* -> *Generate Token* and copy it.
4. Open **PowerShell as administrator** and run (change the path to yours):
   ```
   Set-ExecutionPolicy -Scope Process Bypass -Force
   cd "C:\Program Files (x86)\Steam\steamapps\common\Eco Server\EcoServerWatchdog"
   .\install-watchdog.ps1
   .\set-token.ps1
   ```
5. **Test**: stop the server cleanly (Ctrl+C in its window), then run `.\test-watchdog.ps1`. After about 2.5 minutes
   it says SUCCESS and the server runs in the background (no window).
6. Optional, **daily restart**: set `AutoShutdownHour` in `Configs/Maintenance.eco` (for example `3` = 03:00).
   Eco stops itself at that hour; the watchdog starts it again within 5 minutes.
7. Optional, **Discord**: create a webhook in your Discord channel (Channel settings -> Integrations -> Webhooks),
   put the URL on one line in `discord-webhook.txt` in this folder. Keep that file private.

## Daily use
| You want to | Do this |
| --- | --- |
| Stop for maintenance (stays off) | `/manage maintenance` in game, or `.\stop-server.ps1` |
| Start again | `.\test-watchdog.ps1`, or create an empty `TEST-START.txt` here (starts within 5 minutes) |
| Planned restart with warning | create `RESTART-REQUEST.txt` here with a short reason as text (players are warned on Discord, clean stop after 5-10 minutes, start). Start the text with `MANUAL` if it should not count for the daily limit |
| Update a DLL mod without an extra restart | put the new files in `mod-queue\` with the same folders as under `Mods\` (e.g. `mod-queue\GoodPrice\GoodPrice.dll`). Files to take away: one path per line in `mod-queue\REMOVE.txt`, relative to `Mods\` (e.g. `GoodPrice\GoodPrice.Images.Old.dll`). Everything is done at the next start; old versions go to `backup-mods-<date>\`. Only `.dll .cs .json .unity3d .pdb .txt .md`, never `Mods\__core__`. |
| Give the server more priority / keep it in memory | set `$EcoPriority = 'AboveNormal'` and/or `$EcoMinWorkingSetMB = 4096` in the settings (once per server process; logged as `RESOURCES`). Helps when the server PC is also used for gaming and Windows trims the server's memory. |
| Pause the watchdog | create `PAUSE.txt` here (delete it to resume) |
| See what happened | `watchdog.log` (one line per event) |
| Remove | `.\uninstall-watchdog.ps1` (as administrator), then delete the folder |

## Files the watchdog may create
- `TOKEN-ERROR.txt`: the server could not log in with your token. First check the Strange Cloud status on
  https://github.com/StrangeLoopGames/EcoServicesMonitor . Not an outage? Make a new token and run `set-token.ps1`.
  (Network errors right after a reboot are not treated as token errors; the watchdog waits for the network.)
- `CRASHLOOP.txt`: 3 starts within 30 minutes. Read the newest file in `Logs\`, fix the cause, delete the file.
  Or create `CRASHLOOP-FIXED.txt` (a short note as text): the watchdog deletes both files itself and starts the server.
- `last-good\`: copy of your `Mods\UserCode` `.cs` files from the last complete start (made by the watchdog).
- `ROLLED-BACK.txt` and `rollback-<date>\`: a start failed and the watchdog put mod code back (what and why), with a copy
  of the files it replaced or set aside. Fix the mod, put your version back, and the next complete start becomes the new last-good.
  It rolls back at most once per `$RollbackHours` (6) hours. Deleted files are not brought back.
- `backup-mods-<date>\` and `REMOVE-done-<date>.txt`: the mod queue was applied (old versions and the list of what was removed).
- `last-resources.txt`: process id the priority/working-set settings were applied to.
- `RESTART-FAILED.txt`: a clean stop did not work within 10 minutes. Stop the server yourself, delete the file.
- `server-token.txt`, `discord-webhook.txt`: your secrets. **Never share or upload them.**

## Privacy and safety
- The scripts contain no data of us or anyone else. They only talk to: your own server (`localhost`), `play.eco`
  (DNS check), `api.ipify.org` + `icanhazip.com` (only with `$CheckPublicIp = $true`) and your own Discord webhook.
- The token file is readable only by your Windows account, Administrators and SYSTEM.
- Everything is plain text: read the scripts before you run them.

## Changelog
- 1.3.1 (18-12-2026): a `RESTART-REQUEST.txt` whose text starts with `MANUAL` (for example `MANUAL mod update`) is a restart you asked for by hand: it is not held back by `$MaxRestartsPerDay` and is not counted in `restarts.txt`. The warning and the clean stop stay the same.
- 1.3.0 (17-12-2026): **mod queue** (`mod-queue\` + `REMOVE.txt`, applied at the next start, old versions in
  `backup-mods-<date>\`) and optional **process priority / minimum working set** (`$EcoPriority`, `$EcoMinWorkingSetMB`,
  off by default). Both run on Liberiania since 17-12 (GoodPrice 7.71 went in through the queue). Tested on Eco 0.14.3.1.
- 1.2.0 (09-12-2026): **crash detection for Eco 0.14.3.** Eco 0.14.3 stores its statistics in SQLite, so the file
  `Storage/<world>-log.db` that 1.1.0 looked for no longer exists and a crash was not noticed. The watchdog now also
  checks the newest `Logs/log_*.log`: a clean stop always ends with "Shutdown finished"; if that line is missing the
  server is started again. Works on 0.14.2 and earlier as before. **Update to 1.2.0 when you update to Eco 0.14.3.**
- 1.1.0 (20-11-2026): automatic rollback of `Mods/UserCode` `.cs` files after a failed start (keeps a last-good copy
  after every complete start; at most once per 6 hours; copy of what it replaced in `rollback-<date>\`).
  `CRASHLOOP-FIXED.txt` clears a crash loop without deleting files by hand. Reason: a mod with a duplicate chat
  command stopped our server at the nightly restart and the watchdog could only wait for a human.
- 1.0.0 (18-11-2026): first public version of the watchdog we run on Liberiania since September 2026:
  starts after reboot/crash/daily restart, network check before a start (no false token errors after a reboot),
  crash-loop brake, optional public-IP check with automatic config update and clean restart, optional Discord
  messages, online players via the server's own web API, `stop-server.ps1`.

## Credits and support
Made by JoranTibor for **Liberiania [Sv Liber]**, a long-term, never-wiped NL/ENG Eco server
(search "Liberiania" in the server browser). Discord: https://discord.gg/sQHU6FVXKV . Questions and bugs: mod.io comments or Discord.
Support (voluntary): https://ko-fi.com/jorantibor . License: MIT.
