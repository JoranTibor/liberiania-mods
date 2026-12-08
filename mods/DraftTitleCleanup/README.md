# Draft Title Cleanup 1.0.0 (Eco 0.14.2.1)

Removes leftover **draft** elected titles in bulk. On some worlds dozens of drafts such as "Town Mayor 7 ... Town Mayor 79 (draft)"
pile up, for example after repeated drafting in the Government Office. Deleting them one by one is slow; this mod does it in one command.

Admin commands:
- `/draftTitleList <name part>` lists the draft elected titles whose name contains the name part. Changes nothing.
- `/draftTitleCleanup <name part>` removes only those titles that are still in the state **Draft**.

Active titles, titles in an election, removed titles and other civic objects are never touched. The name part must be at least
3 characters, so a typo cannot remove every draft at once. Every removal is written to the server log. Tip: run the list command first.

## Install
Copy `Mods/UserCode/DraftTitleCleanup/` into your server folder (or install it with the server's mod browser, not both) and restart.
Works on a running world. To remove: delete the folder and restart.
Server-side only (source code in UserCode), no client download, no settings.

## Credits
- Idea: Liberiania server owner (old draft titles from a bug). Code: JoranTibor (Liberiania).

## Made for Liberiania
Comes from Liberiania [Sv Liber], a never ending, never-wiped, modded Eco server (NL/ENG). Search "Liberiania" in the Eco
server browser or join our Discord: https://discord.gg/sQHU6FVXKV. Questions and bugs welcome there or in the mod.io comments.
Support (voluntary, no in-game advantages): https://ko-fi.com/jorantibor

## Changelog
- **1.0.0** (26-11-2026): first release (the same cleanup ran on Liberiania since 04-11-2026; commands renamed for the public version).
