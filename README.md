# Liberiania mods for Eco

Server-side mods for [Eco](https://play.eco) (Strange Loop Games), made for and running on **Liberiania [Sv Liber]**: a living, never ending Eco world (NL/ENG). Never wiped, no meteor, your builds stay. Made for players who can't play every day.

- Play: search **Liberiania** in the Eco server browser
- Discord: https://discord.gg/sQHU6FVXKV
- All our mods on mod.io: https://mod.io/g/eco/u/jorantibor
- Server pack collection: https://mod.io/g/eco/c/liberiania-server-pack
- Support the server (voluntary, never any in-game advantage): https://ko-fi.com/jorantibor

**mod.io is the place to download and install.** This repository holds the source code so you can read it, report issues and suggest changes.

## Mods

Built for Eco **0.14.2.1** (beta release-1106). All mods are server side only: no client download.

| Mod | Version here | Download | Needs / note |
| --- | --- | --- | --- |
| [Artist Self Rating](mods/ArtistSelfRating/) | 1.0.1 | [mod.io](https://mod.io/g/eco/m/artist-self-rating) | – |
| [Beekeeping Tweaks (Beekeeping add-on)](mods/BeekeepingTweaks/) | 1.1.1 | [mod.io](https://mod.io/g/eco/m/beekeeping-tweaks) | needs Beekeeping by ondulas |
| [Broken Parts Fix Pack](mods/BrokenPartsFixPack/) | 1.0.1 | [mod.io](https://mod.io/g/eco/m/broken-parts-fix-pack) | 1.0.1 is not on mod.io yet (mod.io has 1.0.0) |
| [Bulk Recipe Sizes (Bulk Recipes add-on)](mods/BulkRecipeSizes/) | 1.0.2 | [mod.io](https://mod.io/g/eco/m/bulk-recipe-sizes) | needs Bulk Recipes by GadgetPapa |
| [Butchery Mastery Talents](mods/ButcheryMasteryTalents/) | 1.0.0 | [mod.io](https://mod.io/g/eco/m/butchery-mastery-talents) | – |
| [Day/Night Lights](mods/DayNightLights/) | 1.0.3 | [mod.io](https://mod.io/g/eco/m/daynight-lights) | – |
| [DingDong Visitors (DingDong add-on)](mods/DingDongVisitors/) | 1.0.1 | [mod.io](https://mod.io/g/eco/m/dingdong-visitors-dingdong-add-on) | needs DingDong by bushusuper (EcoPulse) |
| [Draft Title Cleanup](mods/DraftTitleCleanup/) | 1.0.0 | [mod.io](https://mod.io/g/eco/m/draft-title-cleanup) | – |
| [Liberiania Rankings (beta)](mods/LiberianiaRankings/) | 1.2.0-beta | [mod.io](https://mod.io/g/eco/m/liberiania-rankings) | – |
| [Repair Info](mods/RepairInfo/) | 1.1.0 | [mod.io](https://mod.io/g/eco/m/repair-info) | – |
| [Spoiled Food Is Garbage](mods/SpoiledFoodGarbage/) | 1.0.0 | [mod.io](https://mod.io/g/eco/m/spoiled-food-is-garbage) | – |
| [TasteBuds Cleanup](mods/TasteBudsCleanup/) | 1.0.0 | [mod.io](https://mod.io/g/eco/m/tastebuds-cleanup) | – |
| [Work Order Needs](mods/WorkOrderNeeds/) | 1.1.0 | [mod.io](https://mod.io/g/eco/m/work-order-needs) | optional: Shopping List by bushusuper |

**Tools**

| Tool | Version | Download | Note |
| --- | --- | --- | --- |
| [Eco Server Watchdog (Windows)](tools/EcoServerWatchdog/) | 1.1.0 | [mod.io](https://mod.io/g/eco/m/eco-server-watchdog-windows) | PowerShell scripts that restart a Windows Eco server after a crash or power cut |

**Still on mod.io only** (source added here in a later sync): Fair Room Value 1.0.1, Artist Bonus 1.0.1, StorageMore Waste Fix 1.0.0, Market Stall Storage & Rules 1.0.2, Market Stalls Full 1.0.1.

## Install

Download the zip from mod.io and unpack it in your Eco server folder, so the files land in `Mods/UserCode/<ModName>/`. Restart the server. Settings files appear in `Configs/` after the first start.
To use the source from this repository instead: copy the files of `mods/<ModName>/` to `Mods/UserCode/<ModName>/` on your server.

## Issues and ideas

Open an issue here, comment on the mod.io page, or ask in our Discord. Please add your Eco version and the `error CS` lines or log lines if the server does not start.

## Credits

- Eco and its game code: Strange Loop Games.
- Add-ons build on the work of other modders and never include their files: **Beekeeping** by ondulas, **Bulk Recipes** by GadgetPapa, **DingDong** and **Shopping List** by bushusuper (EcoPulse), **MarketMod** by bushusuper, **Aero Club** by Marlon2025c, **Electrician / Nuclear** by Orflash-EcoSim and others named in each mod's README.
- Liberiania Rankings is inspired by *Leaderboards* by risewulf (no code used).

## Licence

MIT, see [LICENSE](LICENSE), unless a mod folder has its own licence file. Add-ons only work together with the mod they extend; that mod keeps its own licence.
