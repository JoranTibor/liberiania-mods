# Liberiania Companies 0.10.0 - guide for players and testers

Companies are a choice, like everything in Eco. A company is a name, an ordinary Eco bank account and a list of people. Its **legal form** sets the rules: who can join, who decides, how profit is shared and who is liable.

This is a **test version**. Wages came first, then profit sharing (section 3d); **0.10.0 adds trading units** (section 3e). The server switches each part on separately, so a menu row may say a part is not on yet.

**New in 0.10.0:** units (your share of a company) can be **sold**: offer them to one player or to every member, the buyer accepts in `/companies` and pays the seller with an ordinary transfer, then the units move. The legal form keeps its say: a partnership votes on every sale, in a private limited company the members may take an outsider's deal first. Leaving a partnership or private company now means selling your units to the members. Admins with EasyServer see the settings in its panel.

**New in 0.9.1:** residents of a hotel or flats get their title the moment they move in, the rent of people already living there follows the company account, and the activity overview shows who is paying rent.

**New in 0.9.0:** `/companies` opens **one window**: your companies, founding, joining, voting and help each have a row with a button. A company opens in the same kind of window, grouped as Company, Work and wages, Land and activities, Money and Other, with the numbers that matter next to each row. Close the window with the X; nothing is lost.

## 1. Start in two minutes
1. Type **`/companies`**. A menu opens. You never have to remember a command.
2. Choose **Found a company**, pick a legal form and type a name.
   A Registrar must exist somewhere in the world.
3. The company gets its own bank account with you as manager. Pay money into it the normal Eco way (a bank transfer to the account with the company's name).
4. Open `/companies` again and click your company. Everything you can do with it is in that menu.

## 2. The legal forms
| Form | Who decides | Profit | Good for |
| --- | --- | --- | --- |
| Sole proprietorship | the owner | no payouts: the owner manages the account | one player with employees |
| Partnership | one partner, one vote | by units | a few players who trust each other |
| Cooperative | one member, one vote | equally per member | a workshop or farm run by its workers |
| Private limited company | by units | by units | owners and investors |
| Foundation | the board | no profit, the money stays for the goal | public projects |
| Association | one member, one vote | no profit | clubs and guilds |

`/company forms` (or **The legal forms** in the menu) shows every rule.

## 3. Wages
A wage is a list of rules. Every rule reads like an Eco law:

> **per [online | offline | always] [hours] the employee gets [formula], when [conditions]**

**With the menu:** your company > **Add a wage rule for someone** > five steps:
1. For whom (pick from the players online, or type a name).
2. Which time counts: online, offline, or all time.
3. How long one period is: an hour, a day, a week, or your own number of hours.
4. What a period pays: a fixed amount, a percentage of the company's money, an amount plus a bonus per action, pay by the time spent on the company's land, or your own formula.
5. Conditions: only time on a company deed counts, a minimum number of actions, a maximum per day.

You see the finished rule in plain words before you confirm. It then becomes a **proposal**. In a sole proprietorship it is decided at once; in other forms the board or the members vote.

**Good to know**
- Several rules add up. Example: 5 per hour online, plus 0.50 per action on company land.
- The board counts land as company land by standing on a deed and choosing **Count the deed I stand on as company land**. This only tells the mod which deeds belong to the company (for wage rules and activities). It does not change who may use the deed: do that in the deed's **Who can access**, where you can add the titles "<company> Board" and "<company> Staff".
- Wages are ordinary Eco bank transfers from the company account: taxes and laws apply.
- Earned wages are paid when the employee logs in, when someone uses the company menu, or with **Pay earned wages now**.
- No money in the company? The wage stays owed and is paid when money comes in.
- Employees do not have to be members, and members do not have to be employees.
- A wage pauses when the employee has been away for 14 days.

**Formula values** for people who write their own: `hours`, `deedshare` (share of the period spent on company land, 0 to 1), `actions`, `balance` (money in the company account), `employees`, `members`. You can use `+ - * / ( )`, `%`, `min(a; b)` and `max(a; b)`.

| Rule (as typed in the command) | Meaning |
| --- | --- |
| `online, 1, 10` | 10 per hour online |
| `always, 24, 50` | 50 per day, online or not |
| `online, 1, 12, deed` | 12 per hour spent on company land |
| `online, 1, 4 + actions*0.5, deed actions=3` | base pay plus a bonus per action, at least 3 actions |
| `always, 24, min(balance*1%; 80)` | 1 % of the company's money per day, at most 80 |

## 3b. Joining and membership fees (new in 0.5.0)
**Joining always needs your own yes.**
- You ask yourself: main menu > **Ask to join a company**. Where joining is not open, the members vote first.
- Or the members invite you (**Members and board** > **Invite a new member**). You then get a pop-up in `/companies`: accept, decline or decide later. You see what joining costs, and in a partnership or private company how many units you get, before you accept.

**A membership fee** is one rule, decided by the members:

> **membership costs [amount] [once, on joining | every [period], from every member]**

Your company > **Membership fee** > **Propose what membership costs**: amount, once or every period, and the period (day, week, 30 days or your own number of hours). It becomes a proposal; every change, also an increase, is a new vote.

- **Once:** new members pay it when they join, together with the buy-in if there is one.
- **Every period:** every member pays at the start of each period; the first period starts when the rule is accepted (or when you join).
- The fee goes from the member's own bank account to the company account as a normal Eco transfer, **while that member is online** (at login, or when someone uses the company menu). You get a message when you pay.
- Not enough money? The rest stays owed (at most 12 periods). Away for more than 14 days? Those periods are not charged.
- **Membership fee** > **See the fee and what every member paid** shows who paid and who owes.

Forms where you join by vote or freely: cooperative, association, foundation.

**Partnership and private company (new in 0.8.0).** New members get **new units**. The member who invites says how many; the menu suggests the average of what the current members hold and shows the share that gives. Everyone's own units stay the same, but they become a smaller part of the whole. Example: A has 60 units and B has 40. C joins with 50 new units. C then owns 50 of 150 = 33 %, A 40 % and B 27 %. The company votes on it (partnership: one vote per member; private company: votes by units), and then the new member accepts or declines.

**Buy-in** is one payment a new member makes to the company account when joining (0 = free). It is decided by vote under **Members and board**.

**Members and the board are two things.** Members own the company: they vote and share in the profit. The board runs it and manages the bank account; a board member does not have to be a member. **A board seat needs the player's own yes (new in 0.8.0):** after the vote the player gets an invitation in `/companies` and joins the board, and becomes manager of the account, only after accepting.

Not sure what a menu option does? Your company > **What do these options mean?**

## 3c. Activities: hotel, flats, shop (new in 0.7.0)
- The legal form says **how** the company is run. An activity says **what** it does. One company can have several.
- The board adds one in the menu: **Activities → Add an activity**. Give it a name, for example the name of your hotel.
- Stand on the deed of the hotel and choose **Add the deed I stand on**.
- Rent and move-in fees are normal Eco settings on the deed (Residency). The mod does not change them.
- **Let the company account receive the rent**: the rent of the deeds you own then goes to the company. It counts for wages and payouts like any other income.
- Residents get the Eco title **"<activity> Guests"** (hotel) or **"<activity> Tenants"** (flats) as soon as they move in (since 0.9.1). Give that title access to the doors and beds of the hotel, and nothing else.
- A casino of Liberiania Casino that you open with the company account shows up here by itself.
- Strange Loop Games is working on Hotel and Flat residency types. When they arrive, the overview shows the type per deed.

## 3d. Profit sharing (test step since 0.8.0)
Your company > **Profit: payout, sharing rule, reserve**. The board or the members propose a payout from the company account; after the vote the money goes to the members by the sharing rule of the legal form (by units, equally, or by wages paid), and a part can stay behind as a reserve. A partnership needs at least two members before it can pay out. If the server has profit sharing switched off, the menu says so.

## 3e. Units: buying and selling (new in 0.10.0)
Units are your share of a company with shares (partnership, private limited company; cooperative and association have one unit per member and do not trade). Your company > **Units** shows how many units exist, how many you hold and what is on offer.

- **Offer**: choose how many of your units, the price per unit (0 = free) and to whom: **every member** (the first to accept buys) or **one player**, member or not. An offer closes by itself after 7 days (server setting `OfferHours`) or when you withdraw it.
- **Accept**: the buyer sees the offer in `/companies` (an outsider under **Units offered to you** in the main menu) and confirms. The money goes from the buyer's account to the seller's as an **ordinary Eco transfer** (taxes and laws apply), and right after that the units move. Never units without payment, never payment without units: if the units cannot move after all, the money goes straight back.
- **The legal form decides what happens on accepting**: partnership: the **members vote** on the sale (one member, one vote); the buyer pays when the vote passes. Private limited company: a sale between members goes through at once; units offered to an outsider can be taken over by any member **at the same terms for 24 hours** first (`MembersFirstHours`). Cooperative and association: no trade.
- **Leaving**: in a partnership or private company you leave by choosing **Leave: offer all my units to the members**; you name the price and you are out the moment a member buys. A cooperative buys your units back at the buy-in, as before.
- **Handing units over for free** is still there (menu Units > Give, or `/company transfer`), within the same rules.
- The rules that always hold: nobody can hold more than the form's maximum stake, the form's maximum number of members stands, and a seller cannot offer more units than they hold (open offers count).

## 4. Voting
**Vote on proposals** in the main menu shows what you can vote on. A proposal is decided at once when the outcome can no longer change; otherwise after 48 hours, by the votes that were cast.

## 5. Trust
The board manages the company's bank account and can move its money. That is intended: a company runs on trust, just like in real life. If your town wants rules for that, write laws. The same goes for units: whoever buys a majority can vote the money out; that is why a partnership votes on every sale and a private company lets the members step in first. Sell to people you trust, or keep the stake caps of the legal form.

**Laws and companies.** Every company account is an ordinary Eco bank account and every company has the titles "<name> Board" and "<name> Staff", so Eco's own laws can tax or regulate companies without anything extra: a law on *Currency Transfer* can take a percentage of every transfer into or out of a company account, and a title can be a condition in any law. Since Eco 0.14.3.3 a law on *Currency Trade* can check the **Store Bank Account**. Point it at a company account and the law applies only to the shops that sell from that company's account: a tax or a discount for one company, without touching other shops.

## 6. Test plan, step 1: wages
Two players, about 30 minutes. Tick each line and note anything that differs.

| # | Do this | You should see |
| --- | --- | --- |
| 1 | `/companies` | The menu opens |
| 2 | Found a company > Sole proprietorship > name "Test Works" | "Founded Test Works"; a bank account with that name exists and you manage it |
| 3 | Transfer some money to the Test Works account | The balance shows in the company menu |
| 4 | Add a wage rule: second player, time online, own number of hours, fixed amount 2. For a quick test type `/company wage Test Works, <player>, online, 0.1, 2` (2 per 6 minutes) | The rule shows under **Wages**, progress climbs every minute |
| 5 | After 6 minutes: **Pay earned wages now** | The employee receives 2; both bank ledgers show the transfer (is tax taken?) |
| 6 | Stand on a deed you own > **Count the deed I stand on as company land**; add a rule with "Only time on a company deed counts" | That rule only fills while the employee stands on that deed |
| 7 | Add a rule "fixed amount plus a bonus for every action", minimum 2 actions; let the employee chop, dig or craft on the deed | The bonus is paid; with fewer than 2 actions the period pays nothing |
| 8 | Add a rule with time "All time", a percentage of the company's money | It also fills while the employee is offline |
| 9 | Empty the company account, wait a period, pay | "owed, the company has no money"; paid after money returns |
| 10 | Employee logs out and in again | Earned wages are paid at login |
| 11 | Write your own formula with a mistake, for example `5 +` | Refused with a reason |
| 12 | Remove someone's wage rules; end the employment; the employee quits | Each works and shows in the overview |
| 14 | Found a cooperative or association; second player: **Ask to join a company** | A proposal for the members (association: joins at once) |
| 15 | Members: **Invite a new member**; the invited player opens `/companies` | Pop-up with the cost; accept makes them a member, decline removes the invitation |
| 16 | **Membership fee** > propose 5 once | After the vote: the next new member pays 5 on joining |
| 17 | Propose 1 every period, own number of hours: 1 | After the vote every online member pays 1 at once, and again after an hour (open the menu); a message tells you |
| 18 | A member without money | Stays owed, shows under "what every member paid", paid when money comes in |
| 19 | Propose a higher fee | A new vote; the old fee stays until it passes |
| 20 | Partnership: **Invite a new member**, choose the units | Proposal shows the units and the share; after the vote the player sees the same in the invitation and gets the units on accepting |
| 21 | **Propose someone for the board** | After the vote the player gets an invitation; only after accepting they are on the board and manage the account |
| 22 | **Profit** > propose a payout | After the vote every member gets their share; the reserve stays on the account |
| 23 | (units on) Partnership: **Units** > Sell, 10 units at 2 each, to every member | The offer shows under Units with a Buy button for the other member |
| 24 | The other member: Buy | A proposal "sale of units" appears; after the vote 20 is transferred (see the bank account) and the units move; both see the new holdings in Overview |
| 25 | **Units** > Sell to an outsider (private company) | The outsider sees "Units offered to you" in the main menu, but can only buy after 24 hours; a member can take the deal at once |
| 26 | **Units** > Leave: offer all my units | When a member buys, the seller is out (no longer member or board); the payment is on their account |
| 27 | A buyer without money | "could not be paid"; the offer stays open; nothing moved |
| 13 | After the next server restart | Companies, rules and progress are still there |

## 7. Feedback
Post in the **Liberiania Companies** thread in #suggestions on our Discord:
- what you did (menu path or command),
- what you expected and what happened,
- a screenshot if a pop-up looked wrong,
- ideas: which wage rule, legal form or menu choice do you miss?

## 8. Not in this version
No stock exchange, no public company, no bank and no law game values yet (law values such as "is board member of <company>" are the next planned step). Trading units (0.10.0) is a server switch; the server tells you in the menu when it is off.

## 9. Commands, for people who prefer typing
`/companies` opens the menu; `/company help` lists all commands. The most used:
`/company found <form>, <name>` · `/company info <name>` · `/company wage <company>, <player>, <online|offline|always>, <hours>, <formula>, <conditions>` · `/company hire <company>, <player>, <amount per day>` · `/company wages <company>` · `/company deed <company>` · `/company payroll <company>` · `/company join <company>` · `/company accept <company>` · `/company fee <company>, <amount>, <once|periodic>, <hours>` · `/company fees <company>` · `/company proposals` · `/company vote <number>, yes|no`

Units: `/company offer <company>, <units>, <price per unit>[, <player>]` · `/company offers [company]` · `/company buy <number>` · `/company withdraw <number>` · `/company transfer <company>, <player>, <units>` (free)

Admins: `/companyadmin enable on|off` · `/companyadmin open on|off` (all players, or admins only) · `/companyadmin module <wages|payouts|units|fees>, on|off`
