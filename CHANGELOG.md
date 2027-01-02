# Changelog

Newest first. The full history of each mod is in the README of its folder and on its mod.io page.

## 2027-01-02
- **Liberiania Companies 0.10.0-beta** – units for sale: offer units to one player or to every member, the buyer accepts in `/companies` and pays the seller with an ordinary Eco transfer, then the units move (never one without the other); a partnership votes on every sale, a private limited company gives the members 24 hours' first refusal on a sale to an outsider; leaving by selling to the members; optional EasyServer panel; `PayResult` inside; guide: laws and companies, test steps 23-27. `UnitsEnabled` stays off by default. Compiled against Eco 0.14.3.3 (1139).

## 2026-12-30
- **Town Stats 1.2.1-beta** – optional EasyServer panel (generic bridge from `tools/easyserver`, form b). Compiled against Eco 0.14.3.3 (1139).

## 2026-12-22
- **Shop As Customer 1.0.2** – EasyServer Verified badge (validation code from Orflash-EcoSim).

## 2026-12-21
- **Shop As Customer 1.0.1** – optional EasyServer panel through the new generic bridge.
- **tools/easyserver** – EasyServer auto-bridge: one generic `EasyServerBridge.cs` that reads a mod's `IConfigurablePlugin` config and shows every setting in EasyServer (bool, numbers, enum, text), with save and apply. Tested end to end with EasyServer 3.5.
- **Shop As Customer 1.0.0** – new: `/customer` lets owners, board members and other managers of a store buy from and sell to it as a normal customer, through Eco's own trade code (prices, stock, limits, taxes, journal). Idea from #suggestions on the Liberiania Discord.
- **Reactor Safety 1.1.0** – optional EasyServer panel (`EasyServerBridge.cs`, Verified): reactors, all settings and a Discord test button. Without EasyServer it does nothing.
- **Inventory Lock Guard 1.0.0** – new: notices a player inventory that stays locked (Eco bug #16378, crafting stops server-wide), reports it in the log and to admins, optional restart request file.
- **Reactor Safety 1.0.0** – source added to this repository (on mod.io since 18 Dec 2026): add-on for the Nuclear Mod by Orflash-EcoSim; configurable time until a reactor without cooling water explodes, explosion size, warnings in game and on Discord.
- README: built for Eco 0.14.3.2 (release-1136); Eco Server Watchdog 1.3.1 in the table.
- **Town Stats 1.2.0-beta** – culture balance per settlement: the three sources (citizens, buildings and art, activity) as earned and as counted by Eco's balance rule, the level sources count in full up to, and the weakest source; in `/townstats` and on the web page.
- **Artist Bonus 2.0.0** – back for Eco 0.14.3, without replacing game files: a picture on another player's property gives a little game reputation to the artist (+1 per property, max 5), to the picture (+1) and to the deed (+1 per other artist, max 5). Follows the world hourly; `/artistbonus`; nothing new in the world save. Tested on a 0.14.3.2 test server, not yet in the client.

## 2026-12-19
- **Liberiania Companies 0.9.1-beta** – hotels and flats: residents get and lose the "<activity> Guests"/"Tenants" title the moment they move in or out (Eco's residency event; 15-minute sync as safety net); "let the company account receive the rent" now also moves the rent of people who already live there (Eco's recurring transfers are refreshed); the activity overview shows who is paying rent per deed and when rent was last paid; ready for the coming Hotel/Flat residency types (`ResidencyKind`, mismatch warning); clearer message when a company's currency no longer exists. Compiled against 0.14.3.2 (1136).

## 2026-12-17
- **Liberiania Module Power 1.0.0 (new):** an Advanced or Modern Upgrade makes the Blast Furnace, Cement Kiln and Bakery Oven run on electricity (500 W, no fuel, half the smog) with automatic fallback to fuel; Screening Machine + Advanced Upgrade runs on electricity (1000 W) with fallback to mechanical power.
- **Liberiania Rankings 1.3.0-beta:** new setting `PlaytimeCorrections` for accounts with a broken Eco play time (the week/month base moves along); ranking signs marked for saving when their text changes. Compiled against 0.14.3.1 (1130) and 0.14.3.2 (1136).
- **Eco Server Watchdog 1.3.1:** a restart request that starts with `MANUAL` does not count for the daily limit.
- **Eco Server Watchdog 1.3.0:** mod queue (`mod-queue\`, `REMOVE.txt`) applied at the next start, and optional process priority / minimum working set for EcoServer (off by default).
- **Day/Night Lights 1.0.4:** full scan of all world objects only at day/night changes, at start-up and every `FullScanMinutes` (new setting, default 10); in between only known lights are checked. Built for Eco 0.14.3.1 (release-1130), tested on a 1130 test server.

## 2026-12-16
- **Liberiania Companies 0.9.0-beta** – interface: the menus open as one Eco window with a row and a button per part, grouped and with live numbers; pop-ups stay as fallback (`/companyadmin menu window|popup`).
- **Liberiania Companies 0.8.0-beta** – player feedback: partnerships and private companies can take new members (the vote names the new units and the share), a board seat needs the player's own yes, long messages stay in a window, and the menu explains its options.
- **Liberiania Companies 0.7.0-beta** – activities next to the legal form: a company can run a hotel, rented flats, a shop or a casino (from Liberiania Casino). Hotels and flats use normal Eco rent and residency; the mod shows residents and rent per deed, keeps an Eco title for the residents and can let the company account receive the rent. Ready for the coming Hotel/Flat residency types.

## 2026-12-12/13
- **Liberiania Casino 0.4.0-beta** – "All lotteries" opens in Eco's own list window (one Open button per lottery). Earlier the same week: 0.2.0 (draw schedule, taxes through Eco laws, own bank account) and 0.3.0 (owner's share of the profit, optional link with Liberiania Companies). First public release on mod.io.
- **Liberiania Companies 0.6.0-beta** – light companies mod: legal forms, wages, membership fees, voting; every company also gets Eco titles "<name> Board" and "<name> Staff", and the Board title manages the company account. First public release.
- **Town Stats 1.0.0-beta** (12-12) and **1.1.0-beta** (13-12) – history of every settlement on its own page in the server's web menu: culture, citizens, buildings and claimed land over time, map with a time slider and join link; 1.1.0 adds treasury and deeds per hour, daily series from Eco's statistics, period picker, lines/bars, own graph, compare and CSV.
- **Eco 0.14.3.1** (hotfix 14.3.1, release-1130): all mods compile against it without changes.

## 2026-12-09
- **Eco Server Watchdog 1.2.0** – crash detection for Eco 0.14.3: the `<world>-log.db` file that 1.1.0 relied on no longer exists (statistics moved to SQLite), so the watchdog now checks the newest server log for "Shutdown finished". Update the watchdog when you update to Eco 0.14.3.

## 2026-12-08
- **Eco 0.14.3:** all mods compiled against `Eco.ReferenceAssemblies` 0.14.3-beta-release-1129 without errors (add-ons together with their base mods).
- **Artist Bonus 1.1.0** – no longer needed on Eco 0.14.3 (vanilla culture now handles paintings). The PictureFrame override is removed because it would undo the 14.3 rules; the mod does nothing now. Please uninstall it and delete `Mods/UserCode/Items/PictureFrame.override.cs`.
- **Broken Parts Fix Pack 1.0.1** (on mod.io) – Aero Club 1.2.0 now has its own salvage for its propellers and rotor; our duplicate `[SalvageCost]` was removed, so both mods load together again. Aero Club older than 1.2.0: please update Aero Club.
- Repository created with the source of all our mods.

## 2026-11-26
- **TasteBuds Cleanup 1.0.0** and **Draft Title Cleanup 1.0.0** – first release.

## 2026-11-23/24
- **Bulk Recipe Sizes 1.0.2** – fixes "Only use cached RequiresSkillAttributes" and duplicate names.

## 2026-11-20
- **Beekeeping Tweaks 1.1.1** – fixes a crash at server start caused by a chat command shortcut.
- **Eco Server Watchdog 1.1.0** – a broken mod update no longer keeps your server down (last good code is restored).

## 2026-11-19
- **Work Order Needs 1.1.0** – `/workneeds sheet` writes the list onto a Shopping List sheet (optional Shopping List mod).
- **Broken Parts Fix Pack 1.0.0**, **Bulk Recipe Sizes 1.0.0/1.0.1**, **Beekeeping Tweaks 1.1.0**, **Butchery Mastery Talents 1.0.0** – first releases.

## 2026-11-18
- **Repair Info 1.0.0 → 1.1.0**, **Work Order Needs 1.0.0**, **Eco Server Watchdog 1.0.0** – first releases.
- **Liberiania Rankings 1.2.0-beta** – low-load mode.

## 2026-11-12
- **Spoiled Food Is Garbage 1.0.0** and **Liberiania Rankings 1.0.0-beta** – first release.

## 2026-11-07
- **Day/Night Lights 1.0.3** – optional real clock; sunrise and sunset per month.

## 2026-10-29
- **Day/Night Lights 1.0.2** – lamps switch on again at sunset after a backup restore.
- **DingDong Visitors 1.0.0/1.0.1** – first release.

## 2026-10-28
- **Day/Night Lights 1.0.1, Market Stall Storage & Rules 1.0.2, Market Stalls Full 1.0.1, Fair Room Value 1.0.1, Artist Bonus 1.0.1** – the mods now compile on every server: `System.Text.Json` is not loaded by the Eco mod compiler; settings moved to Eco's own config files (`Configs/<Name>.eco`).
- **StorageMore Waste Fix 1.0.0** and **Artist Self Rating 1.0.0** – first release.

## 2026-10-16 to 2026-10-22
- **Day/Night Lights 1.0.0**, **Market Stall Storage & Rules 1.0.0/1.0.1**, **Market Stalls Full 1.0.0**, **Fair Room Value 1.0.0**, **Artist Bonus 1.0.0** – first releases.
