# Repair Info 1.1.0 (Eco 0.14.2.1)

Adds a "Repair" section to the tooltip of every repairable tool and machine part (gears, wheels, circuits, engines ...): where you repair it (every object with a repair tab,
for example the Tool Bench, modded benches included), which materials you can use, and which skill makes the repair cheaper.
Items that cannot be repaired say so in red. Repair materials that lower the maximum durability (such as Coarse Stone) show by how much. Server-side only (UserCode), no client download, no settings.

Install: copy `Mods/UserCode/RepairInfo/` into your server's `Mods/UserCode/` and restart. Remove the folder to uninstall.
Performance: the text is built once per item type and cached by Eco; nothing runs in the background.

Idea: a player on Liberiania. Built on the tooltip-library pattern of Strange Loop Games (no game code copied).
Made for Liberiania [Sv Liber], a long-term never-wiped Eco server. Discord: https://discord.gg/sQHU6FVXKV
Support (voluntary, no in-game advantages): https://ko-fi.com/jorantibor

Changelog
- 1.1.0: machine parts (gears, wheels, circuits, engines ...) get a clear 'Machine part' line (repair station or repair bounty on the machine); 'Cannot be repaired' in red; tag materials marked as 'any item with this tag'; max-durability loss per repair material; skill line clarified (higher level = cheaper repair).
- 1.0.0: first version.
