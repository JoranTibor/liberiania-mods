# Artist Bonus (Eco 0.14.2.1)

Collect art, don't get punished for it. Vanilla Eco halves the value of every further painting by the same artist on a property. This server mod removes that penalty and rewards variety instead.

## What it does

- **No same-artist penalty:** paintings by the same artist on one property keep their full value (vanilla: x0.5 for each further one).
- **Variety bonus:** every painting in a room is worth **+10% per extra different artist** in that room, up to **+50%** (from 6 artists).

| Different artists in the room | Bonus on each painting |
|---|---|
| 1 | - |
| 2 | +10% |
| 3 | +20% |
| 6 or more | +50% |

A painting added to a room can never make the room worth less. The bonus shows in the room's value list, e.g. "Artwork Value (+20% for 3 different artists in this room)".

## Install

1. Copy both folders into your server folder: `Mods/UserCode/ArtistBonus/` and `Mods/UserCode/Items/PictureFrame.override.cs` (or install the mod from mod.io with the server's mod browser).
2. Restart the server. Works on an existing world. Remove both files to undo it.

**Conflict:** `PictureFrame.override.cs` replaces the vanilla `__core__/Items/PictureFrame.cs`. Don't combine it with another mod that overrides that file.

## Settings

Created on first start at `Configs/ArtistBonus.eco`. Restart the server after changing them.

| Setting | Default | What it does |
|---|---|---|
| `BonusPerExtraArtist` | `0.10` | Bonus per extra different artist in a room (0.10 = +10%). |
| `MaxBonus` | `0.50` | Highest total bonus (0.50 = +50%). |
| `RemoveSameArtistPenalty` | `true` | `false` = keep vanilla's penalty for repeats of one artist on a property. |

## After an Eco update

The override is a copy of the vanilla 0.14.2.1 file with two lines changed (marked `ARTIST BONUS`). When Strange Loop Games changes `PictureFrame.cs`, this mod needs an update; until then the server keeps using the 0.14.2.1 copy. Watch this page for a new version.

## Good to know

- Server-side only; players don't need to download anything.
- **Built for:** Eco 0.14.2.1 beta release-1106. Compiles against `Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106`, 0 errors. The same code has run on the Liberiania server since 15 October 2026.

## Credits

- `PictureFrame.cs`, the art value and the room rules are from Eco by **Strange Loop Games**. The override keeps their file and copyright line and changes two lines.
- Bonus code by JoranTibor (Liberiania). No code or assets of other mods included.

## Support

Voluntary and never for an in-game advantage: https://ko-fi.com/jorantibor

## Made for Liberiania

Made on and for **Liberiania [Sv Liber]**: a long-term, never-wiped, modded Eco server (NL/ENG) for relaxed play, with a museum and a house of arts. Search "Liberiania" in the Eco server browser, or say hi on our Discord: https://discord.gg/sQHU6FVXKV . Questions and bug reports are welcome there or in the mod.io comments.

## Changelog

- **1.0.1** - **Fix:** the mod now compiles on every server. Older versions used `System.Text.Json`, which the Eco mod compiler does not reference, so the server stopped with `error CS0234: The type or namespace name 'Json' does not exist`. Settings now use Eco's own config system: `Configs/ArtistBonus.eco` (old `Configs/Mods/ArtistBonus/ArtistBonus.json` files are no longer read; copy your values over).
- **1.0.0** - First release. Registered for Strange Loop Games' Registered Mods programme.
