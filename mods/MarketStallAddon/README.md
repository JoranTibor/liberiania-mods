# Market Stall Storage & Rules (add-on for MarketMod, Eco 0.14.2.1)

An add-on for **MarketMod [14.0]** by bushusuper (mod.io). It gives the eight profession markets their own storage, keeps each market's storage to goods that fit its profession, and lets food last longer in the food markets.

**Requires MarketMod.** This add-on does not copy or replace any MarketMod file. It extends MarketMod's market base classes through their `partial` classes and the `ModsPostInitialize()` hook MarketMod provides.

## What it does

- **Own storage on every market:** 16 slots, max 3000 kg by default, like the Wood Shop Cart. The market keeps its normal link to storage nearby, so it can still sell from chests around it as well.
- **Profession rules:** each market's own storage only accepts goods that fit its profession. An item fits when:
  - it has one of the market's tags (for example `Lumber` for the Carpenter, `Ore` for the Smith);
  - its type is listed, or it derives from a listed base type (`FoodItem` for the Chef);
  - or it is the main product of a recipe that needs a specialty of that profession. Items from other mods count too, so an Electrician item counts for the Engineer.
  Anything else gets the message "This market only stores ...".
- **Food markets** (Chef, Farmer, Hunter): goods in the market's own storage spoil 50% slower.
- The **Food Tuktuk** is not changed; it already has its own storage.
- **Who can do what** (since 1.0.1): everyone can look at a market, open it and trade. Changing prices, the bank account and the on/off switch, and taking goods out of the market's storage, stay with the people who have access through the deed the market stands on.

## Install

1. Install **MarketMod** first.
2. Copy `Mods/UserCode/MarketStallAddon/` into your server folder (or install it from mod.io with the server's mod browser).
3. Restart the server. Markets that are already placed get the storage after the restart; no new world needed.

## Settings

Created on first start at `Configs/MarketStallAddon.eco`. Restart the server after changing them.

| Setting | Default | What it does |
|---|---|---|
| `SlotCount` | `16` | Slots in each market's own storage. |
| `MaxWeightKg` | `3000` | Max weight of that storage. |
| `FoodShelfLifeMultiplier` | `1.5` | Shelf life in the Chef, Farmer and Hunter markets (1.5 = spoils 50% slower). |
| `ProfessionRules` | `true` | `false` = every market accepts every item in its own storage. |

The tags and item lists per market are in `MarketStallAddon.cs` (`Rules`), easy to change.

## Good to know

- **Removing the add-on:** empty the markets' own storage first. Items left in a storage whose component is removed can be lost. Make a backup of `Storage` before adding or removing any mod on a running world.
- The market follows the deed it stands on, as in MarketMod. Want markets that belong to the player who placed them, on a public square, selling only from their own storage? See **Market Stalls Full** (same author), and don't install both.
- **Built for:** Eco 0.14.2.1 beta release-1106 and MarketMod 1.4.1. Compiles against `Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106` together with the MarketMod 1.4.1 sources, 0 errors.

## Credits

- **MarketMod [14.0]** and its eight markets are made by **bushusuper**: https://mod.io/g/eco/m/marketmod . This add-on only extends MarketMod through the hooks it provides; please support the original.
- The own storage follows the vanilla **Wood Shop Cart**, and the rule for who may look, open and trade follows the vanilla `StoreObject.cs` of Eco 0.14.2.1 (Strange Loop Games).
- The profession rules and the add-on code are by JoranTibor (Liberiania).

## Made for Liberiania

Made on and for the **Liberiania** Eco server. The same storage and profession rules run there on the markets. Come say hi on our Discord: https://discord.gg/sQHU6FVXKV

## Changelog

- **1.0.2** - **Fix:** the mod now compiles on every server. Older versions used `System.Text.Json`, which the Eco mod compiler does not reference, so the server stopped with `error CS0234: The type or namespace name 'Json' does not exist`. Settings now use Eco's own config system: `Configs/MarketStallAddon.eco` (old `Configs/Mods/MarketStallAddon/MarketStallAddon.json` files are no longer read; copy your values over). Also registered for Strange Loop Games' Registered Mods programme.
- **1.0.1** - Fix: MarketMod gives everyone consumer access to a market, and with the add-on's own storage that let anyone take goods out of it. That access is now taken back; looking (up to consumer level), opening and trading stay open to everyone, so prices, bank account and storage stay with the owner. Built and checked for Eco 0.14.2.1. Credits section added.
- **1.0.0** - First release: own storage, profession rules and food shelf life for the eight MarketMod markets.
