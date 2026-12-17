# Liberiania Rankings 1.3.0-beta (Eco 0.14.3.1)

Live leaderboards for your Eco server: 25 ranking lists, weekly and monthly winners, ranking boards on vanilla signs
that update themselves, and an optional prize pot. Server-side only (UserCode), no client download.

Install: copy `Mods/UserCode/LiberianiaRankings/` into your server's `Mods/UserCode/` and restart.
Settings: `Configs/LiberianiaRankings.eco` (created on first start). Data: `Configs/LiberianiaRankingsData.eco`.
Export (for Discord bots or web pages): `Configs/LiberianiaRankings/latest.json`.

Commands (separate options with commas):
- /rank, /rank list, /rank top <list>, <week|month|alltime>, <total|rise|low>, <1-10>, /rank me, /rank winners, /rank optout|optin
- /rank top leastreputation (or leastculture): lowest first, same as /rank top reputation, alltime, low
- /rank board <list>, <period>, <total|rise|low>, <1-10>  (stand next to your own sign with a text field)
- /rank board me, <list>, <period>, <total|rise|low>, <1-10>  (same, with your own place) or /rank board me (all your places)
- /rank board property  (the property the sign stands on: value, power now / week / month)
- /rank boardgov on|off, /rank boardoff, /rank boards
- /rank pot <bank account>, <currency>, <1st 2nd 3rd ...>  (you must manage that account)
- Admin: /rankadmin prizes on|off, /rankadmin scan, /rankadmin endweek, /rankadmin endmonth, /rankadmin removeboard

Play time fix: if an account's Eco play time is broken (some old accounts show far too many hours), set
`PlaytimeCorrections` in `Configs/LiberianiaRankings.eco`, for example `"Alice=-68000; Bob=-10"` (hours added, negative = subtract).
The correction also moves that player's week and month starting point, so "hours played this week" stays right.

Prizes are OFF by default (PrizesEnabled). Money only moves from a prize pot account; nothing is minted.

Beta: compiled without errors against Eco 0.14.3.1 (release-1130) and 0.14.3.2 (release-1136); running live on Liberiania. Please report issues in the mod.io comments.

Idea inspired by "Leaderboards" by risewulf (mod.io). No code taken from it.
Made for Liberiania [Sv Liber], a long-term never-wiped Eco server. Discord: https://discord.gg/sQHU6FVXKV

Changelog
- 1.3.0-beta: NEW setting `PlaytimeCorrections` ("name=hours; name=hours") for accounts whose Eco play time is wrong;
  the week/month base moves along with the correction. Ranking signs are now marked for saving when their text changes
  (lighter save). No change to existing data: just replace the file and restart.
- 1.2.0-beta: NEW mode "low" = lowest first, for example the players with the least reputation:
  /rank top reputation, alltime, low  or the shortcut /rank top leastreputation (also leastculture). Works on boards too
  (/rank board reputation, alltime, low). Zero values are left out; low lists never get week/month winners or prizes.
  Aliases for low: lowest, bottom, least. No change to data or settings: just replace the file and restart.
- 1.1.0-beta: FIX server start crash "An item with the same key has already been added. Key: rank" (1.0.0-beta, chat command shortcuts).
  Top N and places fixed (all showed 0.), play time "this week" = hours played this week, house value = houses you own (not rented),
  personal boards (/rank board me), property boards (/rank board property), property lists (propertypower, propertyvalue),
  descriptions in /rank list, "counting since" on every board.
- 1.0.0-beta: first beta.
