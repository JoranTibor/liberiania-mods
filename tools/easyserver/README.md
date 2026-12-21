# EasyServer auto-bridge: put your mod's settings in EasyServer in 2 minutes

[EasyServer](https://mod.io/g/eco/u/orflash-ecosim) by Orflash-EcoSim is an admin panel for Eco servers. Mods can show their own card in it through a "bridge" file. EasyServer's plugin guide explains the full bridge, where you write every setting, button and value by hand.

This folder has a **generic bridge** for the most common case: your mod already keeps its settings in a normal Eco config (`PluginConfig<YourSettings>` with a `Configs/YourMod.eco` file), either through a plugin that implements `IConfigurablePlugin` or directly. The bridge reads that settings object by itself and shows every setting in EasyServer. Saving a setting there writes your `.eco` file and, for `IConfigurablePlugin`, tells your mod, exactly like Eco's own admin screen.

## Steps

1. Copy [`EasyServerBridge.cs`](EasyServerBridge.cs) next to your mod's other files, e.g. `Mods/UserCode/MyMod/EasyServerBridge.cs`.
2. Change the namespace to your mod's namespace.
3. Fill in the lines under `CHANGE: who you are`:
   - `Id`: your mod's name, never change it afterwards (EasyServer and the Verified code use it);
   - `Name`, `Version`, `Author`, `Description`, `Icon` (one emoji), `Page`;
   - where your settings live, in one of two forms:
     - **(a)** your plugin implements `IConfigurablePlugin`: point `Plugin` to its instance. No instance yet? Add `public static MyModPlugin Instance { get; private set; }` and `public MyModPlugin() { Instance = this; }`.
     - **(b)** your mod keeps a `PluginConfig<MySettings>` itself: delete the four (a) lines and use the three (b) lines; make the config reachable, e.g. `public static PluginConfig<MySettings> Config => config;`.
   - Settings your mod only reads at start-up still save fine; they work after the next restart. Say so in a `[Description]`.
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

Eco 0.14.3.2 with EasyServer 3.5, through EasyServer's own plugin host: found, card and settings shown, wrong input refused with a clear message, saved to the `.eco` file and live in the mod at once. Form (a): Shop As Customer; form (b): a test build of Town Stats (21 Dec 2026).

Made by JoranTibor for Liberiania [Sv Liber]. MIT licence: copy it freely. Support the server on Ko-fi (voluntary, no in-game advantage): https://ko-fi.com/jorantibor
