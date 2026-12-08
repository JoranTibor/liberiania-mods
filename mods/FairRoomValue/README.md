# Fair Room Value (Eco 0.14.2.1)

Adding furniture to a room should never make that room worth less. In vanilla Eco it sometimes does. This server mod fixes that, for vanilla and modded furniture alike.

## The problem

Inside a room, the 2nd, 3rd ... item of the same **room category + room limit** (for example two chairs, or two lamps) only counts for part of its value: `BaseValue x factor^n`. Eco uses **each item's own factor** (`DiminishingReturnMultiplier`). When items in one group have different factors, which happens a lot with modded furniture, placing one more item can **lower** the room's value.

## What the mod does

At server start every group (category + room limit) gets **one shared factor**: by default the **highest** factor in that group. So:

- adding an item can never lower a room's value;
- no existing room loses value;
- it works automatically for every item with a home value: vanilla, source mods and compiled (DLL) mods.

BaseValue, category and room limit stay as they are. The server log shows each changed group (`[FairRoomValue] Seating|Chair: 3 items -> 0.5`) and a total line.

## Install

1. Copy `Mods/UserCode/FairRoomValue/` into your server folder (or install it from mod.io with the server's mod browser).
2. Restart the server. Works on an existing world; no new world needed. Remove the folder to undo it.

## Settings

Created on first start at `Configs/FairRoomValue.eco`. Restart the server after changing them.

| Setting | Default | What it does |
|---|---|---|
| `Enabled` | `true` | `false` = the mod does nothing. |
| `AlignTo` | `"Highest"` | `"Highest"`: no room ever loses value. `"Lowest"`: stricter, but existing rooms can lose value. |
| `ExcludedItems` | `[]` | Item class names that keep their own factor, e.g. `["TownBellItem"]`. |
| `BaseValueOverrides` | `{}` | Optional new BaseValues, e.g. `{ "TownFoundationItem": 15, "CountryFoundationItem": 20, "FederationFoundationItem": 25 }` (in vanilla the foundations have value 0). |
| `LogEachGroup` | `true` | One log line per changed group. |

## Good to know

- Server-side only; players don't need to download anything.
- Other mods that change home values at start-up can run before or after this one. If a mod sets its own factor later, that item may differ again.
- **Built for:** Eco 0.14.2.1 beta release-1106. Compiles against `Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106`, 0 errors. The same code has run on the Liberiania server since 16 October 2026.

## Credits

- The room-value rules (`HomeFurnishingValue`) are from Eco by Strange Loop Games. This mod only changes the factors at start-up.
- Code by JoranTibor (Liberiania). No code or assets of other mods included.

## Support

Voluntary and never for an in-game advantage: https://ko-fi.com/jorantibor

## Made for Liberiania

Made on and for **Liberiania [Sv Liber]**: a long-term, never-wiped, modded Eco server (NL/ENG) for relaxed play. Search "Liberiania" in the Eco server browser, or say hi on our Discord: https://discord.gg/sQHU6FVXKV . Questions and bug reports are welcome there or in the mod.io comments.

## Changelog

- **1.0.1** - **Fix:** the mod now compiles on every server. Older versions used `System.Text.Json`, which the Eco mod compiler does not reference, so the server stopped with `error CS0234: The type or namespace name 'Json' does not exist`. Settings now use Eco's own config system: `Configs/FairRoomValue.eco` (old `Configs/Mods/FairRoomValue/FairRoomValue.json` files are no longer read; copy your values over).
- **1.0.0** - First release. Registered for Strange Loop Games' Registered Mods programme.
