# Artist Bonus 1.1.0 (Eco 0.14.3)

**Not needed any more from Eco 0.14.3 on. You can uninstall it.**

Update 14.3 reworked culture. Paintings on cultural properties now give culture directly, and Eco has its own setting for repeated works by one artist (`Settlements.eco` → `CulturalRoomDiminishingReturnRate`). In homes a painting only counts for a share of its value (`ResidentialPictureFurnishingShare`).

Version 1.0.x replaced Eco's `PictureFrame.cs` with a 0.14.2 copy. On 14.3 that would undo the new rules, so 1.1.0 removes it and does nothing.

## Updating from 1.0.x
1. Install 1.1.0 (or remove the mod).
2. Delete `Mods/UserCode/Items/PictureFrame.override.cs` if it is still there (the server log reminds you).
3. Optional: delete `Configs/ArtistBonus.eco`.

## Changelog
- 1.1.0 (8 Dec 2026): Eco 0.14.3. Removed the PictureFrame override and all changes; the mod is now empty. Vanilla 14.3 handles paintings.
- 1.0.1: Registered Mod.
- 1.0.0: first release (no same-artist penalty, bonus for different artists in a room).

Made by JoranTibor for Liberiania (Discord https://discord.gg/sQHU6FVXKV). Support (voluntary, never in-game advantages): https://ko-fi.com/jorantibor
