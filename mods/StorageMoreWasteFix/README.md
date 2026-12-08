# StorageMore Waste Fix (add-on for StorageMore, Eco 0.14.2.1)

Original mod: **[StorageMore | 14.0](https://mod.io/g/eco/m/stockagemore-9)** by **[Plex_](https://mod.io/g/eco/u/plex1633253728)**. This is a small add-on for it; please support the original.

Since Update 14, Eco decides per container how much pollution from the waste inside still leaks (`[WasteRetention]`). StorageMore's waste containers don't have that setting, so they hold back nothing: a Polluting Waste Container full of tailings pollutes as if the waste lay on the ground. This add-on gives them sensible values.

## What it changes

| Container (StorageMore) | Holds back | Leaks | Compare (vanilla) |
|---|---|---|---|
| Polluting Waste Container | 95% | 5% | Dumpster 90% |
| Green Trash Bin | 60% | 40% | Modern Garbage Bin 60% |

The **Polluting Waste Container** also accepts all kinds of waste: besides tag `Waste Product` (Tailings, Wet Tailings, Slag) now also tag `Garbage` (Garbage, mixed garbage, scrap, chemical waste, pollutants and more).

## Install

1. Install **StorageMore** first (mod.io ID 4358905; tested with version 2.3.2, English files).
2. Copy `Mods/UserCode/StorageMoreWasteFix/` into your server folder (or install it from mod.io with the server's mod browser).
3. Restart the server. Works on an existing world and on containers that are already placed. Remove the folder to undo it.

Not configurable: the leak values are attributes. Want other numbers? Change them in `StorageMoreWasteFix.cs`.

## Good to know

- Does **not** copy or replace any StorageMore file. It only adds to StorageMore's `partial` classes and fills the `ModsPostInitialize()` hook StorageMore provides, so a StorageMore update doesn't undo it (as long as the class names stay the same).
- Server-side only.
- **Built for:** Eco 0.14.2.1 beta release-1106 with StorageMore 2.3.2, English files (classes `Shipping_dechetObject` and `PoubelleObject`). Compiles against `Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106` together with the StorageMore sources, 0 errors. The same fix has run on the Liberiania server since 28 September 2026.

## Credits

- **StorageMore | 14.0** (https://mod.io/g/eco/m/stockagemore-9), its containers, models and code are made by **Plex_** (https://mod.io/g/eco/u/plex1633253728). This add-on only extends it through the hooks it provides.
- The waste rules (`WasteRetention`) follow vanilla Eco 0.14 by Strange Loop Games.
- Add-on code by JoranTibor (Liberiania).

## Support

Please support Plex_, the maker of StorageMore, first: like and subscribe to StorageMore on mod.io. Our server: voluntary and never for an in-game advantage, https://ko-fi.com/jorantibor

## Made for Liberiania

Made on and for **Liberiania [Sv Liber]**: a long-term, never-wiped, modded Eco server (NL/ENG) for relaxed play. Search "Liberiania" in the Eco server browser, or say hi on our Discord: https://discord.gg/sQHU6FVXKV . Questions and bug reports are welcome there or in the mod.io comments.

## Changelog

- **1.0.0** - First release. Registered for Strange Loop Games' Registered Mods programme.
