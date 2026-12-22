Shop As Customer 1.0.2 - Eco 0.14.3.2 - server side only, no client download, no overrides

Buy from (and sell to) a store you manage yourself, as a normal customer.
In Eco everyone with full access to a store (the owner, board members, deed managers, mayors...) only gets the management
screen, so they can never buy there. Stand next to the store and use /customer: the trade goes through Eco's own trade code,
so prices, stock, limits, taxes, laws, the trade journal and the owner notifications work exactly as normal.

COMMANDS (stand within 10 m of the store)
/customer list                              what the store sells and buys, with numbers and stock
/customer buy <number or item>, <amount>    buy, e.g. /customer buy 2, 10  or  /customer buy stone, 10
/customer sell <number or item>, <amount>   sell to the store's buy offers
/customer account <name>                    pay with another bank account you can use (e.g. a company account); "personal" = back
You cannot pay with the store's own account (that would pay itself). The chosen account resets after a server restart.

SETTINGS (Configs/ShopAsCustomer.eco)
MaxDistance            10     how close you must stand to the store (metres)
OnlyForStoreManagers   true   only people with full access to that store may use /customer there; others use the normal screen
LogTrades              true   every /customer trade is written to the server log

EASYSERVER (optional)
With EasyServer by Orflash-EcoSim the settings show up in Mods & Plugins > Plugins: switch the integration on and pick a page.

INSTALL
Copy Mods/UserCode/ShopAsCustomer into your server's Mods/UserCode/ and restart. The log shows "[ShopAsCustomer] 1.0.2 loaded".
Remove the folder to uninstall; nothing is saved in the world.

SERVER LOAD
Nothing runs in the background. A command looks for the nearest store once (one pass over the world objects).

CHANGELOG
1.0.2  EasyServer: Verified badge (validation code from Orflash-EcoSim). Nothing else changed.
1.0.1  Optional EasyServer panel (EasyServerBridge.cs): all settings in EasyServer by Orflash-EcoSim. Without EasyServer it does nothing.
1.0.0  First release.

CREDITS
Idea: Tibor on the Liberiania [Sv Liber] Discord (#suggestions, "Kopen in je eigen winkel").
Eco is made by Strange Loop Games. Made by JoranTibor for Liberiania [Sv Liber]. MIT licence.
Source: https://github.com/JoranTibor/liberiania-mods
Support the server on Ko-fi (voluntary, never any in-game advantage): https://ko-fi.com/jorantibor
