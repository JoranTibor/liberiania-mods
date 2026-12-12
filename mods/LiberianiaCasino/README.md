# Liberiania Casino 0.4.0-beta (Eco 0.14.3)

Casinos run by players, starting with lotteries. Everything goes through normal Eco bank accounts and Eco's own law
system, so towns decide themselves whether gambling is allowed and how it is taxed. Server-side only (UserCode), no client download.

Install: copy `Mods/UserCode/LiberianiaCasino/` into your server's `Mods/UserCode/` and restart.
Settings: `Configs/LiberianiaCasino.eco` (created on first start). Data: `Configs/LiberianiaCasinoData.eco`.

## For players
- `/casinos` opens a menu: all lotteries, jackpot, next draw, your tickets and your chance. Buy tickets there.
- A casino owner can turn a sign into a **booth**: it shows the jackpot and you can buy tickets standing next to it.
- More tickets = more chance; one prize per player per draw.

## For casino owners
- `/casinos` → My casinos → Open a new casino. Choose a bank account you already manage (for example your company's)
  or let the mod make a new one. Change it later (only when no money is waiting).
- Start a lottery: ticket price, the owner's share (your profit: 0-30% of each round's ticket money by default, 0% is fine), prizes (for example 70/20/10) and the draw time:
  every day at a set time, on certain days at a set time (`sat 20:00`, `mon,thu 19:30`) or every N hours. Server time.
- Ticket money goes into the casino's account and prizes are paid from it. If the account runs short, the winner is
  owed the prize, ticket sales stop and the owner pays later (`Pay owed prizes`). Closing a lottery refunds its tickets.
- Prizes that are not won roll over to the next round.
- **Profit:** the owner's share stays in the casino account, or is paid after each draw to an account you choose (your own,
  or a company). Only what the casino can spare is paid: money for running lotteries, debts and tax kept aside stay.

## With Liberiania Companies (optional)
If the Liberiania Companies mod is on the server, a casino can belong to a company: open it with the company's bank
account (any board member can). Then the whole board runs the casino, and the owner's share is company profit that the
company's own wages and profit payouts share out. Without that mod everything else works the same.

## Gambling tax and laws
Four law actions in category **Casino** (Civics → Laws), so every town sets its own rules:
- **Open Casino**: ban casinos, or require a title (a casino licence).
- **Buy Lottery Tickets** (Tickets, CurrencyAmount): ban or tax tickets.
- **Win Gambling Prize** (Prize): tax prizes, for example 20% of every prize above 100.
- **Casino Lottery Result** (Stakes, Prizes, CasinoKeeps): tax what the casino keeps after each draw (citizen = owner).
Tax from a law goes into the government account the law names, like every other tax in Eco.
Optional: a server-wide gambling tax in `TaxRules` (off by default), paid into the account set with `/casinoadmin taxaccount`.

## Commands
- `/casinos` (menu) · `/casino help`, `lotteries`, `lottery`, `buy`, `open`, `account`, `startlottery`, `booth`, `books`,
  `payowed`, `closelottery`, `close`, `tax`
- `/casino profit <casino>, <account>` (where your share goes; empty = stays in the casino)
- Admin: `/casinoadmin enable`, `open` (on = everyone, off = admins only), `taxaccount`, `drawnow`

## Safety
- No money is created or destroyed: only ordinary transfers between player, casino and government accounts.
- A round is closed before prizes are paid, so a prize is never paid twice; limits per player per round and per day.
- Removing the mod leaves normal bank accounts behind and nothing else.

## Wanted: feedback and 3D artists
This is a beta. Feedback is very welcome in the mod.io comments or on our Discord: what worked, what broke, what you miss.
The casino now uses existing Eco objects (signs as lottery booths). **Are you a 3D artist?** We are looking for people who
want to make assets for this mod: a lottery booth, a slot machine, a blackjack/poker table, casino chips. Credit on the mod
page and in the code, and you keep the rights to your models. Leave a comment or find us on Discord.

Ideas from CasinoMOD (vlourie), Casino and Lottery (risewulf) on mod.io. No code taken from them.
Made for Liberiania [Sv Liber], a long-term never-wiped Eco server. Discord: https://discord.gg/sQHU6FVXKV
Source: https://github.com/JoranTibor/liberiania-mods (folder mods/LiberianiaCasino). Feedback: the mod.io comments.

## Changelog
- 0.4.0-beta: "All lotteries" opens in Eco's own list window (one Open button per lottery), the same window the game uses for its registrar lists; falls back to the old pop-up
- 0.3.0-beta: owner's profit: the share per lottery is now clearly the owner's profit (0% allowed) and can be paid out
  after each draw to your own account or a company; link with Liberiania Companies: casinos owned by a company and run
  by its board.
- 0.2.0-beta: draw at a set time (every day, on chosen days, or every N hours); use your own bank account (also a company
  account) and change it later; gambling tax through Eco laws, with the new action Casino Lottery Result; server-wide tax
  off by default; open to all players by default; faster booth updates. Tested on Eco 0.14.3.1.
- 0.1.0-beta: first test: casinos, lotteries, booths, owed prizes, gambling tax.
