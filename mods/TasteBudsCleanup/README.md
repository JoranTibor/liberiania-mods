# TasteBuds Cleanup 1.0.0 (Eco 0.14.2.1)

Fixes a crash loop that can start after a mod update. When a mod turns an item that used to be food into something else
(for example a durable tool or a bee item), every player who once tasted it keeps that item in their taste profile.
From then on Eco fails on that player every tick (Cravings / Stomach.Tick / User.Tick) and the log fills with exceptions.

This mod removes taste entries that are no longer food: at startup, two minutes later (when all player data is loaded)
and whenever a player logs in. Real food entries are never touched, so tastes and cravings stay as they were.

Admin command: `/tasteBudsCleanup` runs the cleanup for every player right away.

## Install
Copy `Mods/UserCode/TasteBudsCleanup/` into your server folder (or install it with the server's mod browser, not both) and restart.
Works on a running world. To remove: delete the folder and restart.
Server-side only (source code in UserCode), no client download, no settings. Nothing runs in the background.

## Credits
- Idea and code: JoranTibor (Liberiania). Found while fixing a crash after a Beekeeping mod update (Queen Bee became a durable item).

## Made for Liberiania
Comes from Liberiania [Sv Liber], a never ending, never-wiped, modded Eco server (NL/ENG). Search "Liberiania" in the Eco
server browser or join our Discord: https://discord.gg/sQHU6FVXKV. Questions and bugs welcome there or in the mod.io comments.
Support (voluntary, no in-game advantages): https://ko-fi.com/jorantibor

## Changelog
- **1.0.0** (26-11-2026): first release (live on Liberiania since 18-09-2026 without errors; now with an admin command and Registered Mods support).
