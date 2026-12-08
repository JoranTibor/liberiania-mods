Butchery Mastery Talents 1.0.0 - Eco 0.14.2.1 - server side only (no client download, no other mods needed)

WHAT IT DOES
Butchery has vanilla talents at level 3 and 6, but nothing at level 7. This adds a level 7 choice
(pick one, like the vanilla talent groups):
  Tanner          Butchery recipes give 50% more Leather Hides and Fur Pelts
  Master Butcher  Butchery recipes give 40% more Raw Meat
It works on every recipe that uses the Butchery skill, also recipes from other mods (bulk recipes,
extra animals). Eco rounds the result, so an output of 1 stays 1 (no gain on tiny animals).
Examples: 5 Raw Meat -> 7, 10 -> 14. 2 Leather Hide -> 3.

INSTALL
1. Stop the server.
2. Copy Mods/UserCode/ButcheryMasteryTalents into your server's Mods/UserCode/.
3. Start the server. The log shows "[ButcheryMastery] ... outputs linked to the level 7 talents".
Players who are already Butchery level 7 can pick the talent right away.

TUNING
Open ButcheryMasteryTalents.cs: "this.Value = 1.5f" (Tanner) and "this.Value = 1.4f" (Master Butcher).
Change the LocDescription text along with it.

REMOVING
Players who picked one of these talents lose it when the file is removed; nothing else changes.

CREDITS
Made by JoranTibor for Liberiania [Sv Liber]. MIT licence (LICENSE.txt).
More talents for other skills may follow. Support the server on Ko-fi (voluntary): https://ko-fi.com/jorantibor
