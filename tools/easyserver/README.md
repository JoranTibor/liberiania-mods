# EasyServer auto-bridge: put your mod's settings in EasyServer in 2 minutes

[EasyServer](https://mod.io/g/eco/u/orflash-ecosim) by Orflash-EcoSim is an admin panel for Eco servers. Mods can show their own card in it through a "bridge" file. EasyServer's plugin guide explains the full bridge, where you write every setting, button and value by hand.

This folder has a **generic bridge** for the most common case: your mod already has a normal Eco plugin config (a class that implements `IConfigurablePlugin`, usually with `PluginConfig<YourConfig>` and a `Configs/YourMod.eco` file). The bridge reads that config by itself and shows every setting in EasyServer. Saving a setting there writes your `.eco` file and tells your mod, exactly like Eco's own admin screen.

## Steps

1. Copy [`EasyServerBridge.cs`](EasyServerBridge.cs) next to your mod's other files, e.g. `Mods/UserCode/MyMod/EasyServerBridge.cs`.
2. Change the namespace to your mod's namespace.
3. Fill in the lines under `CHANGE: who you are`:
   - `Id`: your mod's name, never change it afterwards (EasyServer and the Verified code use it);
   - `Name`, `Version`, `Author`, `Description`, `Icon` (one emoji), `Page`;
   - `Plugin`: your plugin instance. Most plugins don't have one yet: add `public static MyModPlugin Instance { get; private set; }` and `public MyModPlugin() { Instance = this; }`.
4. Restart the server, open EasyServer → **Mods & Plugins → Plugins**, switch the integration on and pick a page.
5. Optional: ask Orflash-EcoSim for a validation code for your `Id` (Verified badge; without it the plugin starts switched off, the admin switches it on).

## What you get

| Your config property | In EasyServer |
| --- | --- |
| `bool` | checkbox |
| `int`, `long`, ... | whole number |
| `float`, `double`, `decimal` | number with decimals |
| `enum` | drop-down list |
| `string` | text field |

- Labels are made from the property names: `MaxDistance` → "Max distance".
- A `[Description("...")]` or `[LocDescription("...")]` on a property becomes the tooltip.
- A property with `[Browsable(false)]` is left out. So are lists and other types EasyServer can't edit.
- The card shows your plugin's `GetStatus()` (admins only). Add your own rows in `ExtraInfo()`.
- Wrong input (text in a number field, a whole number expected) gives a clear message and changes nothing.

## Good to know

- Without EasyServer the file does nothing; your mod does not need EasyServer.
- All `Mods/UserCode` files are compiled together, so keep the bridge in **your own namespace** (two mods can then both have an `EasyServerBridge` class).
- Need buttons or special checks (min/max per setting)? Start from this file and add them, or use the full example in EasyServer's guide.

## Tested

Eco 0.14.3.2 with EasyServer 3.5: found by EasyServer, settings shown, saved to the `.eco` file and live in the mod at once (Shop As Customer, 21 Dec 2026).

Made by JoranTibor for Liberiania [Sv Liber]. MIT licence: copy it freely. Support the server on Ko-fi (voluntary, no in-game advantage): https://ko-fi.com/jorantibor
