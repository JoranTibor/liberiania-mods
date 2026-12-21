Reactor Safety (add-on for the Nuclear Mod by Orflash-EcoSim) 1.1.0 - Eco 0.14.3.2 - server side only

Original mod: Nuclear Mod & Electrician skill by Orflash-EcoSim, https://mod.io/g/eco/m/nuclear-mod
Needs: Nuclear Mod 14.31a or newer. Optional: DiscordLink, https://mod.io/g/eco/m/discordlink

WHAT IT DOES
Since 14.31a a running nuclear reactor explodes 10 seconds after it loses its cooling water.
With this add-on you decide:
1. How long a reactor may go without water. Default 24 hours. The countdown is saved with the world,
   so a restart does not reset it. Only time the server is running counts.
2. How big the explosion is: radius, crater, objects, pollution, damage. Or no explosion, only warnings.
3. Warnings in the game: pop-up for the owner and players nearby, chat for everyone online, and the
   time left in the reactor's status.
4. Warnings on Discord through DiscordLink, in the channel(s) you choose, with the place and time, plus a
   message when the reactor is safe again. DiscordLink is optional.

COMMANDS
  /reactorsafety      everyone: every reactor and whether it has cooling water
  /reactorsafetytest  admins: sends a test message to your Discord channels and tells you if it arrived

SETTINGS - Configs/ReactorSafety.eco (made at the first start), or the server GUI: Mods > Reactor Safety
  MinutesUntilExplosion     1440  (24 hours; the Nuclear Mod itself: 10 seconds = 0.1667)
  ExplosionEnabled          true  false = only warnings
  ExplosionRadius           10    CraterRadius 8    (Nuclear Mod: the same)
  DestroyObjects            true  objects inside the radius, whoever owns them
  PollutionTons             0.8   PlayerDamageCalories 600    (Nuclear Mod: the same)
  FirstWarningAfterSeconds  60    no message for a short hiccup
  WarnAtMinutesLeft         "720, 360, 60, 10"
  WarnEveryoneInChat        true  PopupRange 60
  DiscordChannels           ""    names or IDs, separated by commas. The DiscordLink bot must be allowed to post there.
  DiscordMention            ""    optional, for example <@&role ID>

INSTALL
1. Stop the server. Install the Nuclear Mod first.
2. Copy Mods/UserCode/ReactorSafety into your server's Mods/UserCode/.
3. Start the server. The log shows "[ReactorSafety] loaded: ...".
Remove the folder to go back to the Nuclear Mod's own behaviour; the world loads normally.

EASYSERVER (optional)
With EasyServer (https://mod.io/g/eco/m/easyserver-for-evo-v14) the settings show up in Mods & Plugins > Plugins: switch the integration on and pick a page.
Saving a setting there writes Configs/ReactorSafety.eco and applies it to every reactor at once.

GOOD TO KNOW (Nuclear Mod 14.31a)
The zip of 14.31a holds PowerConverterComponent.cs twice, so a server does not start ("error CS0229").
Delete UserCode/Electrician/PowerConverterComponent.cs and keep the one in Electrician/Recipe.

CHANGELOG
1.1.0  Optional EasyServer panel (EasyServerBridge.cs, Verified): reactors, the settings and a Discord test button in EasyServer by Orflash-EcoSim. Without EasyServer the file does nothing.
1.0.0  First release.

CREDITS
The reactor, its explosion idea and the blast effect are made by Orflash-EcoSim; none of those files are in this add-on.
DiscordLink is made by the Eco-DiscordLink team. Eco is made by Strange Loop Games.
Orflash-EcoSim may take over any of this code in the Nuclear Mod. Made by JoranTibor for Liberiania [Sv Liber]. MIT licence.
Support the server on Ko-fi (voluntary, no in-game advantage): https://ko-fi.com/jorantibor
