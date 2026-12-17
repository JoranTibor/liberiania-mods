# Liberiania Module Power 1.0.0 (Eco 0.14.3.1)

Upgrade modules can switch a table's power type since Eco Update 14 (a Modern Upgrade makes a mechanical table electric).
This mod extends that idea to tables that Eco leaves alone. Server-side only (UserCode), no client download.

**Blast Furnace, Cement Kiln and Bakery Oven**
- With an **Advanced or Modern Upgrade** installed, the table runs on **electricity (500 W)** and **burns no fuel**
  (an empty fuel tank is fine). The chimney still emits smog, but **half as much**.
- When the electric grid can't supply the power, the table **falls back to fuel** by itself and checks the grid again every
  30 seconds (a prediction of the grid's spare power, so no flicker).
- Without such an upgrade (or with only a Basic or specialty upgrade) the table is exactly vanilla.

**Screening Machine**
- With an **Advanced Upgrade** installed it runs on **electricity (1000 W)** instead of mechanical power.
- When the electric grid can't supply it, it falls back to mechanical power and tries electricity again every 2 minutes
  (the same retry rule Eco uses for module power).

Module bonuses keep working in both modes. Status lines on the table tell players what it is running on.
Admin command: `/modulepower` (overview of upgraded tables and switches).

Install: copy `Mods/UserCode/LiberianiaModulePower/` into your server's `Mods/UserCode/` and restart.
Remove: delete the folder and restart; Eco drops the extra components when the world loads (fuel, modules and work orders stay).
Numbers (500 W, 1000 W, smog x0.5, retry times) are constants at the top of the file.

Compatibility: overrides nothing; it adds parts to `BlastFurnaceObject`, `CementKilnObject`, `BakeryOvenObject` and
`ScreeningMachineObject` (it implements their `ModsPostInitialize` hook, so it can't be combined with another mod that
implements the same hook on those tables). Tested on an Eco 0.14.3.1 (release-1130) test server; compiles against 0.14.3.2.

Idea: the electric furnace/kiln of SVElectronics (StormVeil). No code or assets taken from it.
Related vanilla bug we reported: an Advanced Upgrade changes a mechanical table's power draw (Assembly Line 1250 W -> 80 W),
EcoIssues #26026.

Made for Liberiania [Sv Liber], a long-term never-wiped Eco server. Discord: https://discord.gg/sQHU6FVXKV

Changelog
- 1.0.0: first version.
