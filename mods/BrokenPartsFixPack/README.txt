Broken Parts Fix Pack (add-on) 1.0.1 - Eco 0.14.2.1 - server side only (no client download)

WHAT IT DOES
Some machine parts from mods break but have no repair materials and no salvage value, so
they can't be repaired at a repair station and the Recycler refuses them. Players end up with
chests full of broken parts. This pack fixes that with partial classes; the original mods are
not changed.

 File                               For mod (maker)                     Change
 SiliconPlate_WolfPackUtilities.cs  WolfPack Utilities (WolfPack)       Silicon Plate (Solar Panel part): repair with Silicon
                                                                        (~1 for a full repair, Smelting), recycles into Glass Scrap
 CommandCluster_Electrician.cs      Electrician (Nuclear Reactor)       Command Cluster: repair with Steel Axles (~4 of the 12 in the
                                                                        recipe, Blacksmith), recycles into Iron Scrap
 WoodenGearbox_EarlyBoats.cs        Early Boats (GadgetPapa)            Wooden Gearbox (already repairable) can go into the Recycler
 DeadQueenBee_Beekeeping.cs         Beekeeping (ondulas)                every 10 min a dead Queen Bee in a player inventory or a
                                                                        storage container becomes 1 Spoiled Food (compost/garbage).
                                                                        The part slot of the hive itself is not touched.
 BrokenPartsFixPack.cs              -                                   registration only (always keep)

INSTALL
1. Stop the server.
2. Copy the folder Mods/UserCode/BrokenPartsFixPack into your server's Mods/UserCode/.
3. Delete SiliconPlate_WolfPackUtilities.cs and/or CommandCluster_Electrician.cs if you don't
   have that mod: they add "override" members to a class from that mod, and without the mod the
   server can't compile UserCode. The other files are safe without their mod.
4. Start the server. Check the log for "error CS" (there should be none) and for
   "[BrokenPartsFixPack] Dead Queen Bee check active".

NOTES
- Aero Club: since Aero Club 1.2.0 its worn-out propellers and rotor go into the Recycler by
  themselves (thanks Marlon2025c!). This pack no longer touches Aero Club (see CHANGELOG).
- If a mod maker adds repair data to the same item later, delete the matching file here
  (two "FullRepairAmount" overrides for one item stop the compile).
- Tested on Eco 0.14.2.1 (Liberiania [Sv Liber]).
- Nice extra: our mod Repair Info shows where and with what every item is repaired, and which
  items can't be repaired, right in the tooltip: https://mod.io/g/eco/m/repair-info

CREDITS
Thanks to the makers of WolfPack Utilities, Electrician, Early Boats
(GadgetPapa) and Beekeeping (ondulas) for their mods. This pack only adds to their items.
Made by JoranTibor for Liberiania [Sv Liber]. MIT licence (LICENSE.txt).
Support the server on Ko-fi (voluntary): https://ko-fi.com/jorantibor

CHANGELOG
1.0.1 (8 Dec 2026) - Removed the Aero Club file. Aero Club 1.2.0 has its own salvage for its parts;
        an item can only have one salvage value, so keeping ours would stop the server from
        compiling. Running an Aero Club older than 1.2.0? Update Aero Club.
        If you installed 1.0.0: also DELETE Mods/UserCode/BrokenPartsFixPack/Propellers_AeroClub.cs
        (copying the new folder over the old one does not remove it).
1.0.0 (Nov 2026) - First release: Silicon Plate, Command Cluster, Aero Club, Early Boats, dead Queen Bees.
