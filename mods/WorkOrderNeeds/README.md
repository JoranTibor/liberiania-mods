# Work Order Needs 1.1.0 (Eco 0.14.2.1)

One chat command that adds up the ingredients your running work orders still need, so you know what to gather or buy.
- `/workneeds`  the work orders you started, on any table
- `/workneeds sheet`  also writes the list onto a Shopping list sheet in your inventory (optional, needs the Shopping List mod by bushusuper / EcoPulse)
- `/workneeds all`  also every work order on tables you own (shops, factories)
Shows a total per ingredient (tags such as Wood stay tags) and a line per work order (table, recipe, how many left, what is missing).
Server-side only (UserCode), no client download, no settings. Nothing runs in the background: it only reads when you type the command.

Install: copy `Mods/UserCode/WorkOrderNeeds/` into your server's `Mods/UserCode/` and restart. Remove the folder to uninstall.

Idea: JoranTibor (Liberiania). Uses Eco's own work order data (Strange Loop Games); no code copied.
Made for Liberiania [Sv Liber], a long-term never-wiped Eco server. Discord: https://discord.gg/sQHU6FVXKV
Support (voluntary, no in-game advantages): https://ko-fi.com/jorantibor

Changelog
- 1.0.0: first version.
