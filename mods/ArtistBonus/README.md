# Artist Bonus 2.0.0 (Eco 0.14.3)

A small culture reward for showing each other's art. Made for small servers, where few people vote on pictures.

For every picture that hangs in a picture frame **on a property (deed) of someone else than its maker**:

| Who | Bonus (default) | Effect in Eco |
|---|---|---|
| The **artist** | +1 reputation per property of another player that shows their work, max 5 properties | personal culture |
| The **picture** | +1 reputation | the picture is worth a little more in that room |
| The **deed** | +1 reputation per other artist it shows, max 5 artists | architecture of the property |

The bonus follows the world. Take the picture down and the bonus is gone at the next check (every hour and shortly after a server start). Several frames with the same picture count once.

## How it works
Eco 0.14.3 calculates culture in compiled game code, so this mod replaces and patches **nothing**. It only gives "game" reputation through Eco's own bonus giver (the one behind *Speaking Well of Others Bonus*). Eco turns that kind of reputation into culture with `Settlements.eco` → `CultureReputationBonusShare` (default 1/3). So +1 reputation is about +0.33 culture: small on purpose.

In the reputation tooltip the points are listed under **Speaking Well of Others Bonus**; on pictures and deeds the note says "Artist Bonus (mod)".

## Install
Copy the `ArtistBonus` folder to `Mods/UserCode/` and restart the server. Server-side only, players need nothing.

## Settings (`Configs/ArtistBonus.eco`, created on first start)
| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | true | off = all bonuses are taken back at the next check |
| `ArtistPointsPerDeed` | 1 | reputation for the artist per property of another player; 0 = off |
| `ArtistMaxDeeds` | 5 | most properties counted for one artist |
| `PicturePoints` | 1 | reputation for a picture on another player's property; 0 = off |
| `DeedPointsPerArtist` | 1 | reputation for a deed per other artist; 0 = off |
| `DeedMaxArtists` | 5 | most artists counted for one deed |
| `CheckIntervalMinutes` | 60 | minutes between checks (minimum 5) |

If you still have a `Configs/ArtistBonus.eco` from 1.0.x, delete it once so the new settings are written.

## Commands
- `/artistbonus`: shows your own bonus and the rules.
- `/artistbonus refresh` (admin): check all frames now.
- `/artistbonus remove` (admin): take all bonuses back; the mod then stays off until the next start or a refresh.

## Removing the mod
The mod writes nothing new to the world save. Run `/artistbonus remove`, stop the server and delete the folder. Keep `Configs/ArtistBonus.state.txt` while the mod is installed: it records what the mod gave to players.

## Load and stability
One pass over the world objects per check (default once an hour), no game files replaced, no Harmony. Tested on a dedicated test server (0.14.3.2): give, repeat, take down, remove, save and reload. Not yet checked in the client's tooltips.

## Works with
[Artist Self Rating](https://mod.io/g/eco/m/artist-self-rating) (an artist can rate their own work a little).

## Changelog
- 2.0.0 (21 Dec 2026): new for Eco 0.14.3. Three small bonuses through game reputation (artist, picture, deed), settings, `/artistbonus`.
- 1.1.0 (8 Dec 2026): Eco 0.14.3. Removed the PictureFrame override; the mod was empty.
- 1.0.1: Registered Mod.
- 1.0.0: first release (no same-artist penalty, bonus for different artists in a room).

## Credits
Idea and code: JoranTibor for Liberiania [Sv Liber] (Discord https://discord.gg/sQHU6FVXKV). Uses the reputation, culture and picture frame systems of Eco by Strange Loop Games. Open source: https://github.com/JoranTibor/liberiania-mods. Wanted: feedback, and a 3D artist who would like to make a special "gallery" frame for this mod.

Support (voluntary, never in-game advantages): https://ko-fi.com/jorantibor
