Beekeeping Tweaks (add-on for Beekeeping by ondulas) 1.1.1 - Eco 0.14.2.1 - server side only

Needs: Beekeeping (ondulas) https://mod.io/g/eco/m/beekeeping
Without Beekeeping it compiles and does nothing (one line in the log).

WHAT IT DOES
1. Queen Bees last longer. In the base mod the Queen Bee (the part in a Bee Hive / Small Bee Hive)
   wears out fast while the hive works. Default here: 10x slower.
2. Things stored in a hive stay fresh 2x longer.
3. Dead Queen Bees turn into Spoiled Food (they can't be repaired or recycled, so players ended up
   with chests full of them). Checked every 10 minutes in player inventories and storage.
   The part slot of the hive itself is not touched.
4. New recipe at both hives: 20 Spoiled Food -> 2 Bee Eggs.
5. Sunflower also counts as "Petals" (Bee Pollen from Petals).
6. Wild hive spawn guard. New wild hives (Occupied Swarm) are no longer placed:
   - in busy areas: Eco's own Player Activity layer (also used for spawns) averaged over 20 blocks
     may not be above 0.1
   - in the desert biome (Eco's Desert Biome layer above 0.5)
   - where there are fewer than 15 plants within 12 blocks (bare rock, cleared land)
   Such a hive is moved to a good spot up to 80 blocks away, or removed if there is none.
   A hive a player makes from a Vacant Swarm with Royal Jelly is never touched.
   Existing wild hives are not changed. Admin: /beetweaks shows status,
   /beetweaks checkwild counts existing wild hives that would fail the checks (changes nothing),
   /beetweaks here shows the activity, desert and plant values where you stand (to tune the settings).

SETTINGS - Configs/BeekeepingTweaks.eco
The file is made at the first start. Edit it (server stopped) or use the server GUI
(Mods > Beekeeping Tweaks; changes there apply right away).
  QueenWearMultiplier      0.1   how fast a Queen Bee wears out. 1 = base mod, 0.5 = 2x longer,
                                 0.1 = 10x longer, 0 = never wears out
  HiveShelfLifeMultiplier  2     1 = normal storage
  ConvertDeadQueens        true  DeadQueenCheckMinutes 10
  SpawnGuardEnabled        true
  ActivityRadius           20    blocks over which Player Activity is averaged
  MaxPlayerActivity        0.1   0-1; lower = hives stay further from busy areas
  MaxDesertBiome           0.5   0-1
  PlantCheckRadius         12    MinPlantsNearby 15
  RelocateRadius           80    RelocateAttempts 60
Wild hive numbers, cluster size and regrow time stay in the Beekeeping mod's own Configs/Beekeeping.eco.

WITH BROKEN PARTS FIX PACK
Both packs can be installed together. Broken Parts Fix Pack also turns dead Queen Bees into
Spoiled Food; when it is installed, this add-on leaves that job to it (log line
"Dead Queen Bee check is done by BrokenPartsFixPack"), so nothing runs twice.
Broken Parts Fix Pack does not touch Queen Bee wear, so settings 1 and 2 work the same.

INSTALL
1. Stop the server.
2. Copy Mods/UserCode/BeekeepingTweaks into your server's Mods/UserCode/.
3. Start the server. Check the log for "error CS" (there should be none).

CHANGELOG
1.1.1  Fix: the server did not start ("An item with the same key has already been added. Key: beetweaks").
       The /beetweaks command had a shortcut equal to its own name. Nothing else changed.
1.1.0  Busy areas now use Eco's own Player Activity layer instead of distance to claims/objects;
       desert check with the Desert Biome layer; new /beetweaks here.
1.0.0  First release.

CREDITS
Beekeeping is made by ondulas; all bees, hives and recipes are theirs. This add-on only changes
numbers and adds a few things on top. Made by JoranTibor for Liberiania [Sv Liber]. MIT licence.
Support the server on Ko-fi (voluntary): https://ko-fi.com/jorantibor
