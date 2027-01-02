# Liberiania Companies (light) 0.10.0 - test version

Companies as a choice players make: a name, an ordinary Eco bank account and a list of members. The **legal form** sets the rules: who can join, who decides, how profit is shared and who is liable. Built for Eco 0.14.3.

This is our own light test version of the ideas we worked out for EcoKapitalismus. It does not need that mod.

## What it does
- **A menu instead of commands.** `/companies` opens pop-up menus: your companies, founding, voting, and a five-step wizard that builds a wage rule by clicking. Every command still works for people who prefer typing. Players and testers: see `GUIDE.md`.
- **Six legal forms** as rule sets on one register of units: sole proprietorship, partnership, cooperative, private limited company, foundation, association. Every rule is a setting.
- **Founding** needs a Registrar somewhere in the world (setting). The company gets an ordinary Eco bank account with the founder as manager.
- **Decisions by vote**, counted the way the form says (board only, one member one vote, or by units). A proposal is decided at once when the outcome can no longer change, otherwise after 48 hours by the votes cast. Members who have been away longer than the form allows do not count for the quorum.
- **Payouts** split by the form's rule (by units or equally), with an optional reserve, as ordinary Eco transfers: taxes and laws apply.
- **Members decide their own profit rule and reserve** by vote: by units, equally, or by wages received; and what share of every payout stays in the company.
- **Wages as building blocks**, the way Eco builds laws. A wage is a list of rules; each rule reads *per [online | offline | always] [hours] the employee gets [formula], when [conditions]*.
  - **Formula:** plain arithmetic, so a fixed amount, a percentage and a bonus are the same thing. Values: `hours`, `deedshare`, `actions`, `balance`, `employees`, `members`; also `%`, `min(a; b)`, `max(a; b)`.
  - **Conditions:** `deed` (only time on a company deed counts), `actions=N` (at least N actions on company property in the period), `cap=N` (at most N per day).
  - Several rules add up. Examples: `online, 1, 10` · `always, 24, 50` · `online, 1, 12, deed` · `online, 1, 4 + actions*0.5, deed actions=3` · `always, 24, min(balance*1%; 80)`.
  - Eco's own title wages offer two of these blocks (online hours or all hours, an amount per hour); this adds the rest.
  - The board registers company deeds by standing on them (`/company deed`). Earned wages are paid as ordinary Eco transfers when the employee logs in, when someone uses a company command, or with `/company payroll`. If the company is short of money the rest stays owed.
- **Joining by consent.** Nobody becomes a member (and pays, or becomes liable) without their own yes: a player asks to join, or accepts an invitation the members voted for.
- **Membership fees as a building block:** *membership costs [amount] [once | every [hours]]*. The members decide the fee by vote, and every change is a new vote. Collected as ordinary Eco transfers while the member is online; arrears are capped at 12 periods and long absences are not charged (`FeesPauseAfterAbsentDays`).
- **Modules** switch on one at a time: wages (on), payouts (off), units (off).
- **Joining and leaving** by the form's rule: member vote, board approval or open; a buy-in per unit; buy-in back on leaving where the form says so.
- **Units** can be handed over within the rules: not at all (cooperative), after a vote (partnership), or to outsiders only after the members agreed (private company).
- **Changing form and dissolving** by vote, with the majorities of the form.
- **Eco titles (0.6.0).** Every company is also two ordinary Eco titles: "<name> Board" (the board) and "<name> Staff" (employees, unit holders and board), kept in step automatically. Use them like any title: access on deeds, stores and doors, in laws and elections. The Board title also manages the company bank account. A dissolved company leaves its titles empty. Setting `UseEcoTitles` (on).
- **Activities (0.7.0).** The legal form says *how* a company is run; an activity says *what* it does: a hotel, rented flats, a shop or something else. One company can run several. The board adds an activity and the deeds that belong to it. Hotels and flats use normal Eco rent (deed > residency: rent, move-in fee, residents); the mod adds no rent system. It shows residents and rent per deed, keeps an Eco title "<activity> Guests" (hotel) or "<activity> Tenants" (flats) in step with the residents (give it access to doors and beds), and on request of the board lets the company account receive the rent. A casino from **Liberiania Casino** that uses the company account shows up as an activity by itself. Ready for the Hotel/Flat residency types Strange Loop Games is working on: when they arrive, the type is shown. Setting `ActivitiesEnabled` (on).

## What it does not do (yet)
No exchange, no public company, no bank, no law game values. Those exist as tested rule code or as a plan and come after this version has run on a server. Trading units (0.10.0) is off by default (`UnitsEnabled`).

## Safe by design
- **Off by default.** Nothing happens until an admin sets `"Enabled": true` or types `/companyadmin enable on`. While `"AdminsOnly"` is true, only admins can use it.
- **One light sampler.** Once a minute it counts online time, deed presence and actions for employees only. It never moves money or changes the world; payments happen on logins and commands.
- **Nothing custom in the world save.** Only ordinary bank accounts, ordinary Eco titles and two config files. Remove the folder and the accounts and titles simply stay as normal accounts and titles.
- **Never pays twice.** If Eco reports an error during a transfer, the company balance decides whether the payment happened.
- **Trust, not protection.** The board manages the company's bank account and can move the money. That is intended.

## Install
Copy the folder to `Mods/UserCode/LiberianiaCompanies/` and restart the server. Start log: `[LiberianiaCompanies] 0.10.0 loaded: off, admins only, 0 companies, 6 legal forms.`

## Commands
| Command | What |
| --- | --- |
| `/companies` (or `/company menu`) | the menu: everything below, step by step. Typing `/company` alone shows Eco's list of sub commands |
| `/company help` | explanation |
| `/company forms` | the legal forms and their rules |
| `/company found <form>, <name>, <currency (optional)>` | found a company |
| `/company list`, `/company info <name>` | overview |
| `/company admit <company>, <player>` | propose a member, or join where joining is open |
| `/company transfer <company>, <player>, <units>` | hand over units |
| `/company payout <company>, <amount>, <currency (optional)>` | propose a payout |
| `/company buyin <company>, <amount>` | propose the buy-in per unit |
| `/company profitrule <company>, pershare\|equal\|wages` | propose how profit is shared |
| `/company reserve <company>, <percent>` | propose the share of every payout that stays behind |
| `/company wagehelp` | how wage rules work, with examples |
| `/company wage <company>, <player>, <online\|offline\|always>, <hours>, <formula>, <conditions>` | propose a wage rule |
| `/company hire <company>, <player>, <amount per day>` | shortcut for a fixed amount per day |
| `/company wages <company>` | employees, rules and progress |
| `/company deed <company>`, `/company undeed <company>` | register the deed you stand on as company property |
| `/company wageclear`, `/company fire`, `/company quit` | end rules or employment |
| `/company payroll <company>` | pay earned wages now |
| `/company activities <company>` | what the company does: deeds, residents, rent, casinos |
| `/company activity <company>, <hotel\|flats\|shop\|other>, <name>` | board: add an activity |
| `/company activitydeed <company>, <activity>`, `/company activityundeed ...` | board: the deed you stand on joins or leaves the activity |
| `/company rentto <company>, <activity>` | board: the company account receives the rent of the activity's deeds (deeds you own) |
| `/company activityremove <company>, <activity>` | board: remove an activity (its deeds stay company property) |
| `/company offer <company>, <units>, <price per unit>[, <player>]` | 0.10.0: offer units for sale to one player or to every member |
| `/company offers [company]`, `/company buy <number>`, `/company withdraw <number>` | 0.10.0: what is on offer, accept (pay and receive the units), withdraw |
| `/company transfer <company>, <player>, <units>` | hand units over for free, within the rules of the form |
| `/company board <company>, <player>, add\|remove` | propose a board change |
| `/company form <company>, <new form>` | propose a change of legal form |
| `/company dissolve <company>` | propose to dissolve |
| `/company proposals`, `/company vote <number>, yes\|no` | vote |
| `/company leave <company>` | leave |
| `/companyadmin enable on\|off`, `open on\|off`, `module <wages\|payouts\|units\|fees>, on\|off`, `close <company>` | admin |

## Settings (`Configs/LiberianiaCompanies.eco`)
`Enabled`, `AdminsOnly`, `RegistrarObjectTypes` (empty list = no building needed), `InitialUnits` (100), `MaxCompaniesPerFounder` (0 = no limit), `VoteHours` (48), `UnitsEnabled` (false), `OfferHours` (168: an offer of units closes by itself), `MembersFirstHours` (24: private limited company, members' first refusal on a sale to an outsider), `FeedbackText` (shown in the menu and in the help: where players leave feedback), `WagesEnabled`, `PayoutsEnabled`, `UnitsEnabled`, `FeesEnabled`, `FeesPauseAfterAbsentDays` (14), `PayrollHours` (1), `WagePausesAfterAbsentDays` (14), `SampleSeconds` (60), `UseEcoTitles` (true), `ActivitiesEnabled` (true) and `Forms`: the full rule set of every legal form. Change a rule, add a form or remove one, and restart. A config file that only sets a few values is fine (for example `{"Enabled": true, "AdminsOnly": false}`): the rest gets its default. Data: `Configs/LiberianiaCompaniesData.eco`.

## Test script, step 1: wages (two players, about 30 minutes)
The same script with the menu route and the expected results is in `GUIDE.md`.
1. Start: the log line above, no errors. Admin: `/companyadmin enable on`.
2. `/company found sole, Test Works` and pay some money into its bank account.
3. `/company wagehelp`, then `/company wage Test Works, <second player>, online, 0.1, 2` (2 per 6 minutes online). `/company wages Test Works` shows the rule and the progress climbing.
4. After 6 minutes: `/company payroll Test Works` pays 2. Check the bank ledger of both accounts (tax?).
5. Stand on a deed you own: `/company deed Test Works`. Add `/company wage Test Works, <player>, online, 0.1, 3, deed`: it only fills while the employee stands on that deed.
6. Add `/company wage Test Works, <player>, online, 0.1, 1 + actions*0.5, deed actions=2`: let the employee chop, dig or craft on the deed and see the bonus; with fewer than 2 actions the period pays nothing.
7. `/company wage Test Works, <player>, always, 0.1, min(balance*1%; 5)`: pays while offline too.
8. Empty the account: wages stay owed and are paid when money returns. Log the employee out and in: payment on login.
9. A wrong formula (`/company wage ..., 5 +`) is refused with a reason.
10. `/company wageclear`, `/company fire`, `/company quit`. Restart the server: rules and progress survive.
Things to watch: `[LiberianiaCompanies]` lines in the server log, especially "wage sample failed", and which actions count on the deed.
Step 2 (payouts) and step 3 (units) follow with `/companyadmin module payouts, on` and `module units, on`.

## Status
Beta. Compiles against Eco 0.14.3.3 (release-1139). Running as an open test on Liberiania since 9 December 2026; the Eco titles of 0.6.0
were tested in a sandbox server (titles made, holders kept in step, bank account managed by the Board title, empty after dissolving).
The rule code has passing tests (`LegalForms.cs`; `WageRules.cs`: 29 checks; membership fees, see `tests/`).
Feedback and bugs: the mod.io comments or our Discord.

## Credits
The ideas for the legal forms, voting and banking were worked out together with Nick (CivicDirector), the maker of
**EcoKapitalismus** on mod.io, for his mod. This is our own small light version so we can test the basics on a server;
it is our own code and does not use or need EcoKapitalismus. If you want the full economy (exchange, shares, banks),
look at EcoKapitalismus.

🙏 Wanted: feedback and 3D artists. A company office object (registrar desk or share board) would make founding and voting
feel part of the world. If you want to make one, comment on mod.io or join our Discord. We only use art made for us with your
permission, and we credit you.

Made for Liberiania [Sv Liber], a long-term never-wiped Eco server. Discord: https://discord.gg/sQHU6FVXKV
Open source: https://github.com/JoranTibor/liberiania-mods/tree/main/mods/LiberianiaCompanies

## Changelog
- 0.10.0-beta (units for sale, EasyServer): **units can be sold.** A member offers units for a price per unit to one player or to every member (`/company offer`, menu Units); the buyer accepts in `/companies` and pays the seller with an **ordinary Eco transfer** (taxes and laws apply), then the units move. Never units without payment, never payment without units (a failed move refunds at once). The legal form keeps its say: a **partnership votes** on every sale (the buyer pays when it passes), in a **private limited company the members may take an outsider's deal at the same terms for 24 hours** first (`MembersFirstHours`), cooperative and association do not trade. An offer closes after 7 days (`OfferHours`) or when withdrawn; outsiders see "Units offered to you" in the main menu and get a message at login. **Leaving** a partnership or private company now works: offer all your units to the members and you are out the moment one buys (a cooperative still buys back at the buy-in). Handing units over for free stays (`/company transfer`). **EasyServer panel (optional):** with EasyServer by Orflash-EcoSim installed, every setting of the mod and a few counts show in its admin panel (`EasyServerBridge.cs`; does nothing without EasyServer). Inside: one `PayResult` for every payment (paid, skipped, refused, error), used by the new code; the guide has a section on laws and companies (Store Bank Account since Eco 0.14.3.3) and test steps 23-27. `UnitsEnabled` stays off by default. Compiled against Eco 0.14.3.3 (1139).
- 0.9.1-beta (hotels and flats, robustness): **residents get and lose the "<activity> Guests"/"Tenants" title the moment they move in or out** (the mod listens to Eco's residency event; the 15-minute sync stays as a safety net). **"Let the company account receive the rent" now also moves the rent of people who already live there** (Eco keeps one recurring transfer per resident; the mod asks Eco to refresh them). The activity overview shows **who is paying rent on each deed and when rent was last paid**, read from Eco's own transfers. Ready for the Hotel/Flat residency types Strange Loop Games is working on: one place in the code (`ResidencyKind`) reads the type, and the overview warns when a deed's type does not match the activity. Clearer message when a company's currency no longer exists (no transfer is attempted, like Eco's own laws).
- 0.9.0-beta (player feedback, interface): `/companies` and the company menu open as **one Eco window** with a row and a button per part, grouped under headings (Company, Work and wages, Land and activities, Money, Other) and with live numbers (members, board, open proposals, employees, wage rules, deeds, activities, the membership fee). Proposals of a company can be voted on from its own window. Every choice list (members and board, activities, fees, wage steps) uses the same window. The answer to an action appears at the top of the next menu window (no second window that hides the menu), and Overview, Wages and the explanation open inside the window with a Back button. A sole proprietorship no longer shows "Members and board". **Profit:** the profit menu shows the money on the account and the sharing rule, and before you propose a payout it shows who would get what and what stays as reserve. The old pop-ups stay as fallback; admins switch with `/companyadmin menu window|popup` (setting `WindowMenu`).
- 0.8.0-beta (player feedback): a partnership and a private company can take new members: the proposal names how many new units the member gets (suggestion: the average member) and shows the share that gives, the company votes, then the player accepts. A board seat now needs the player's own yes in the /companies menu. Long messages open in a window that stays. The menu explains its options ("What do these options mean?", members versus board, buy-in = one payment to join). The deed option says what it does (company land for wage rules and activities) and how to give board or staff access. Profit sharing shows as "not switched on yet" when the server has it off.
- 0.7.0-beta: activities next to the legal form: hotel, flats, shop, other; casinos of Liberiania Casino are shown by themselves.
  Per deed: residents, rent, move-in fee and who receives the rent; "<activity> Guests"/"Tenants" Eco title for the residents;
  the board can let the company account receive the rent. Ready for the coming Hotel/Flat residency types.
- 0.6.0-beta: every company is also two Eco titles ("<name> Board", "<name> Staff"), kept in step; the Board title manages the company
  account. "All companies" opens in Eco's own list window. Works with Liberiania Casino: a company can own a casino.
- 0.5.1-beta: `/companies` opens the menu (plain `/company` shows Eco's sub command list).
- 0.5.0-beta: membership fees as a building block (once or every N hours), decided by vote.
- 0.4.x-beta: pop-up menus instead of commands, wage rule wizard, GUIDE.md.
- 0.3.0-beta: wages as building blocks (online/offline/always, formulas, deed and action conditions).
- 0.2.0-beta: no company limit, profit rule and reserve by vote, wages next to payouts.
- 0.1.0-beta: legal forms, founding, voting, payouts.

MIT licence.
