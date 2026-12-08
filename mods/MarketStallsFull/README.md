# Market Stalls Full (add-on for MarketMod, Eco 0.14.2.1)

An add-on for **MarketMod [14.0]** by bushusuper (https://mod.io/g/eco/m/marketmod). It turns the eight profession markets into stalls that work like the vanilla **Wood Shop Cart**: they belong to the player who placed them, can stand on a public square, and sell from their own storage. This is the complete market setup that runs on the Liberiania server.

**Requires MarketMod.** This add-on does not copy or replace any MarketMod file. It extends MarketMod's market base classes through their `partial` classes and the `ModsPostInitialize()` hook MarketMod provides.

## What it does

- **The stall belongs to whoever placed it.** It gets its own deed, like a cart, instead of following the land it stands on. The owner can give others access through that deed.
- **Public market squares:** stalls can be placed on unclaimed land.
- **Everyone can shop:** anyone can look at a stall, open it and trade. Only the owner (and people the owner gives access) can change prices, the bank account and the on/off switch, take goods out of the storage, or pick the stall up.
- **Sells from its own storage:** 16 slots, max 3000 kg by default. Chests nearby are not used unless the owner switches their link on in the Storage tab (links start off, like a cart).
- **Profession rules:** each stall's storage only accepts goods that fit its profession. An item fits when it has one of the stall's tags (for example `Lumber` for the Carpenter, `Ore` for the Smith), its type is listed or derives from a listed base type (`FoodItem` for the Chef), or it is the main product of a recipe that needs a specialty of that profession. Items from other mods count too.
- **Food stalls** (Chef, Farmer, Hunter): goods spoil 50% slower.
- The **Food Tuktuk** is not changed.

## Install

1. Install **MarketMod** first.
2. Copy `Mods/UserCode/MarketStallsFull/` into your server folder.
3. **Do not install it together with "Market Stall Storage & Rules"** (the smaller add-on). Both use MarketMod's `ModsPostInitialize()` hook, so the server would not compile. Remove that one first.
4. Restart the server.

## Stalls that were already placed

- They get the own storage and the new rules after the restart.
- They keep following the land they stand on until they are **picked up and placed again**; then they get their own deed. Ask stall owners to do that once.
- Goods sold from chests nearby: those links now start switched off. Owners can switch them back on in the Storage tab, or move the goods into the stall.

## Settings

Created on first start at `Configs/MarketStallsFull.eco`. Restart the server after changing them.

| Setting | Default | What it does |
|---|---|---|
| `SlotCount` | `16` | Slots in each stall's own storage. |
| `MaxWeightKg` | `3000` | Max weight of that storage. |
| `FoodShelfLifeMultiplier` | `1.5` | Shelf life in the Chef, Farmer and Hunter stalls (1.5 = spoils 50% slower). |
| `ProfessionRules` | `true` | `false` = every stall accepts every item. |

The tags and item lists per stall are in `MarketStallsFull.cs` (`Rules`).

## Removing the add-on

Do this with care, and make a backup of `Storage` first:

1. Ask owners to **empty their stalls and pick them up**. Placed stalls keep a component from this add-on in the save, and a stall on unclaimed land would have no owner without it (anyone could pick it up).
2. Then remove the folder and restart, and place the stalls again.

## How it works (for server owners and modders)

Eco replaces a required component when a subclass of it is also required. The add-on requires `MarketStallAuthComponent` (a `PropertyAuthComponent` with its own deed, modelled on vanilla `StandaloneAuthComponent`) and `SharedMovableLinkComponent` (the link the Wood Shop Cart uses) on MarketMod's base classes, so they take the place of MarketMod's `PropertyAuthComponent` and `LinkComponent`. Who may look, open and trade follows vanilla `StoreObject.cs` of Eco 0.14.2.1 (looking only up to consumer level).

- **Built for:** Eco 0.14.2.1 beta release-1106 and MarketMod 1.4.1. Compiles against `Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106` together with the MarketMod 1.4.1 sources, 0 errors. The same behaviour runs on Liberiania (there as edited MarketMod files); this add-on form is new.

## Credits

- **MarketMod [14.0]** and its eight markets are made by **bushusuper**: https://mod.io/g/eco/m/marketmod . This add-on only builds on the hooks MarketMod provides; please support the original.
- The stall ownership, own storage and shop access follow the vanilla **Wood Shop Cart**, `StandaloneAuthComponent` and `StoreObject.cs` (Strange Loop Games, Eco).
- The profession rules and the add-on code are by JoranTibor (Liberiania). The smaller add-on with only storage and rules: https://mod.io/g/eco/m/market-stall-storage-rules-marketmod-add-on

## Made for Liberiania

Made on and for the **Liberiania** Eco server (`Liberiania [Sv Liber]` in the server browser): a long-term, never-wiped, modded NL/ENG server for RP and social play, new players welcome. Questions and bug reports are welcome in the comments or on our Discord: https://discord.gg/sQHU6FVXKV

## Changelog

- **1.0.1** - **Fix:** the mod now compiles on every server. Older versions used `System.Text.Json`, which the Eco mod compiler does not reference, so the server stopped with `error CS0234: The type or namespace name 'Json' does not exist`. Settings now use Eco's own config system: `Configs/MarketStallsFull.eco` (old `Configs/Mods/MarketStallsFull/MarketStallsFull.json` files are no longer read; copy your values over). Also registered for Strange Loop Games' Registered Mods programme.
- **1.0.0** - First release.
