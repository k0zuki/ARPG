# Decisions with an explicit basis in the game briefings

Each row records a direction the creator requested or explicitly accepted in conversation. The reason is limited to the reason given. Where none was supplied separately it remains undecided. Asset approvals, mechanics introduced in prototypes and suggestions from the attached production brief are tracked elsewhere.

## Game and production

| Status | Decision | Reason given |
|---|---|---|
| APPROVED | Make a roguelite set in medieval Lithuania with Baltic paganism at its heart. | This is the intended identity of the game. A separate reason for the setting is undecided. |
| APPROVED | Keep a dark, gritty atmosphere ahead of dark comedy. | The comedy should leave the darkness intact. |
| APPROVED | Develop an interconnected system of skills and supports inspired by Path of Exile, with lasting character upgrades available from a main menu tree. | Strength should come through upgrades and better combinations, including deliberately excessive late builds. |
| APPROVED | Use MonoGame for the playable test and bring the systems and visual work into it. | The priority is a properly working system and the best gameplay result. |
| APPROVED | Establish characters and their visual direction before returning to engine work. Establish the basic weapons’ signatures before skill variations. | Both the out-of-game and in-game appearance need a coherent identity. |
| APPROVED | Use English more widely and retain Lithuanian names and diacritics. | The requested language direction is English with a mixed naming style. Final names and lore were deferred. |
| APPROVED | Give each character and enemy type health, armour, resistances and attack values for a first-run trial. | Judge first-run balance in play. |
| APPROVED | Allow tough, numerous enemies and modest starting strength. Maintain pressure even on a fresh start. | Separated waves disappear in seconds against a stronger build. Upgrades and supports should matter. |
| APPROVED | Reduce the dominance of wave area builds including Sutartinė, the drum and wave-granting supports. | Those combinations were clearing too easily. The balance method remains open. |

## Art direction and feedback

| Status | Decision | Reason given |
|---|---|---|
| APPROVED | Pair pixel-style gameplay characters with realistic, comic-influenced illustrations for menus, dialogue and other close views. | Characters need both a battlefield read and an out-of-game identity. |
| APPROVED | Keep details Lithuanian or recognisably pagan and Baltic. Use restrained effects to separate the hero. | Preserve the gritty atmosphere while keeping the hero visible. |
| APPROVED | Give Vaidilutė blondish hair, move away from the first leftmost costume and keep her face legible at sprite scale. | The original silhouette suggested an unrelated culture and the jaw shading could read as a beard. |
| APPROVED | Put restrained exaggeration in individual features, as with Krivis’s almost eye-covering brows. Avoid broad gag designs. | The requested humour is personal and understated. |
| APPROVED | Correct the wide, compressed look of the portraits. | The proportions felt uncanny even with the comic treatment. |
| APPROVED | Simplify and roughen Herkus. Retain the Guardian’s body hauberk and remove the mail under his helm. | Herkus should look like an ordinary man. The extra mail was unwanted. |
| APPROVED | Rework the Huntress’s look and hand anatomy, avoid the familiar young red-haired archer, and correct the direction of the held bow. | The first design felt overused and the hands and bow were visibly wrong. |
| APPROVED | Reconsider Butautas and integrate Rimgaila’s hand into the original gesture. | Butautas read as a stereotype. Rimgaila’s replacement hand looked detached. |
| APPROVED | Preserve a mix of open ground and tighter passages across areas. | The maps should not feel too small. |
| APPROVED | Keep the landscape moving through subtle tree motion, fire, smoke and varied raven behaviour. Remove distant riders. | The background should feel alive without drawing attention away from play. |
| APPROVED | Give terrain slightly more contrast, restrain bright fires and make actual walking limits legible. Remove or explain inaccessible patches. | Bright fire, blocky seams and unclear collision boundaries distracted from navigation. |
| APPROVED | Fade foreground elements only when they obstruct the action. Leave more of the silhouette visible. Match figures in the treeline to the forest’s dark values. | The lower edge of the Split Oak triggered unnecessary fading. Some figures looked pasted onto the trees. |
| APPROVED | Resolve the mismatch between the farm label and the single hut. | There was no visible farmland. The choice of remedy was left open. |
| APPROVED | Make the crusader roles easier to distinguish through attacks, behaviour and visual cues. | Their differences were difficult to read in combat. |

## Progression and exploration

| Status | Decision | Reason given |
|---|---|---|
| APPROVED | Separate amber and XP drops. Have rare, bigger enemies provide additional weapons and remove regular weapon-choice rewards. | The creator requested a reward loop with weapon acquisition tied to drops. |
| APPROVED | Differentiate heroes by movement, attack speed, area and pickup range, and expand trait options. Include lifesteal in the trait design. | Builds and characters should have more ways to differ. The lifesteal categories remain undecided. |
| APPROVED | Reward exploration with breakable objects, supplies and lore-linked powerups. | Give the player reasons to move around the map and leave room for restrained dark humour. |
| APPROVED | Make patron selection more obvious. | The earlier selection was too easy to overlook. |

## Decisions since 25 December 2026

New decisions go here, with a number, a date and a reason. The 27 rows above count as 1 to 27. If two entries disagree, the newest one wins.

| No. | Date | Decision | Reason given |
|---|---|---|---|
| 28 | 2026-12-25 | Work on this game follows the same structure as the director's RTS game. | The director's request when the project was set up. Confirmed and made exact by decision 30. |
| 29 | 2026-12-25 | The game's checks run only when the director says so, also on GitHub. No automatic run on each change. | The director chose this over automatic checks. It is the same rule as in the RTS. No separate reason was given. |
| 30 | 2026-12-25 | The workflow and structure are the same as in the RTS: Claude and ChatGPT, the same roles, the same agents. | The director: "exactly the same structure and workflow as RTS project". It replaces the extra yes for each change to the game that the first draft had. |
| 31 | 2026-12-25 | The repository stays public. | The director's answer. No reason was given. |
| 32 | 2026-12-25 | Old material is gathered in one archive folder. Nothing is deleted. | The director agreed to Claude's proposal C-001, option B. |
| 33 | 2026-12-25 | No campaign for now, it comes later. The next goal is a fuller 15-minute playtest with all enemy types, with every skill balanced and the mechanics honed. | The director's order of work. No separate reason was given. |
| 34 | 2026-12-25 | The game must become harder. | The director's verdict on playtest 02: "way too easy". |
| 35 | 2026-12-25 | The experience needed for each level grows exponentially. | Part of making it harder. The exact growth is not decided. |
| 36 | 2026-12-25 | Enemies become more numerous with every minute. | Part of making it harder. The exact numbers are not decided. |
| 37 | 2026-12-25 | Bigger enemies offer a choice of one weapon from three random ones, instead of one random weapon. It refines the row above on weapon drops. | The director's request. No separate reason was given. |
| 38 | 2026-12-25 | The skill tree becomes more like the one in Path of Exile. | The director: it "still needs work". What it looks like is not decided, see [C-003](../design/ideas/C-003-one-connected-tree.md). |
| 39 | 2026-12-25 | Enemies must become more distinct from each other. | The director's request. It continues the earlier wish for crusader roles that are easier to tell apart. How is not decided, see [C-004](../design/ideas/C-004-every-enemy-asks-something-else.md). |
| 40 | 2026-12-25 | When a weapon has one conversion of its damage, such as physical to cold, another one, such as physical to lightning, is no longer offered for that weapon. | The director chose this from four ways in [C-002](../design/ideas/C-002-when-conversions-meet.md). It is how the game already works. No reason was given. |
| 41 | 2026-12-25 | The 15-minute playtest is one unbroken fight, without rests. | The director chose it over four fights with rests. No separate reason was given. |
| 42 | 2026-12-25 | One conversion of damage in a whole run. After the first, no other is offered for any weapon. It makes decision 40 stricter. | In a playtest the director took one conversion, and later the other was offered in the same run. The old rule only looked at one weapon at a time. |
| 43 | 2026-12-25 | Work on more distinct enemies begins. | The director: "work on the enemies too please", in answer to C-004. How each rank behaves is still to be judged in play. |
| 44 | 2026-12-25 | Build the new tree next: one connected web in which most steps always help ([C-003](../design/ideas/C-003-one-connected-tree.md)). Only after that is the next version built and checked. | The director chose "Not yet, do the new tree first" when asked about building the version. No separate reason was given. |
| 45 | 2026-12-25 | The lasting tree is not tied to heroes. Adding a hero later must need no change to it. | The director: "what if we introduce more unlockable heroes later?" It replaces the start and the separate tree that Claude had made for each hero. |
| 46 | 2026-12-25 | The lasting tree must also accept weapons added later without a change. Its steps ask for a kind of weapon, not for one weapon. | The director asked: "and if we add more weapons later?" It continues decision 45. |
| 47 | 2026-12-25 | Pierce, Chain and Split Shot cost damage: 15%, 20% and 20%. The builds around Sutartinė, the Wake Drum and other waves become weaker, mostly against large crowds. | The director: "yeah let's nerf those". The first three doubled or tripled damage almost for free. For the waves it carries out the earlier decision above. How much weaker the waves become is Claude's choice and still open. |
| 48 | 2026-12-25 | Crossbowmen look for open ground and shoot from behind the others. Night spirits come as a wave of their own. | The director's yes to the rest of [C-004](../design/ideas/C-004-every-enemy-asks-something-else.md). The exact numbers are still open. |
| 49 | 2026-12-25 | Amber pays for the lasting tree. What is left after a run is kept and buys steps, instead of points from levels. Points already earned stay. | The director: "lock in amber for skills", in answer to way A of [C-006](../design/ideas/C-006-heroes-to-earn-and-amber-to-keep.md). The prices are Claude's first guess. |
| 50 | 2026-12-25 | The lasting tree is a long-term goal. Filling it must take far more than ten runs. | The director: "that's way too cheap for the skills, why would we want to fill the skilltree in 10 runs? that defuses the objective of long term gaming". He gave no number. About 100 good runs is a guess. |
| 51 | 2026-12-26 | The enemies are redrawn as finely as the heroes. | The director's plan of 25 December ("enemies will be redrawn later"). ChatGPT delivered all 24 on 26 December. They are in playtest 03 as drafts. |
| 52 | 2026-12-26 | Skirgaila wears the yellow patterned cloth, "02 Weld". | The director found his red too close to the Livonians, asked for a folk pattern in other colours, and chose this one with ChatGPT. |
| 53 | 2026-12-26 | Knights get their own poses for the charge, and priests a dark book instead of a red one. | The director agreed to Claude's comments on the art. |
| 54 | 2026-12-26 | The sticks of Omens are changed in the art now. The weapon's effect is adapted to them later. | The director: "we can fix the sticks", and the effect later "according to the new art". |
| 55 | 2026-12-26 | A support fits one or more weapons, depending on their type, and none fits every weapon. Split Shot, for example, needs a weapon that shoots projectiles. The choices in a run come only from the supports that fit the weapons carried at that moment, and each offer is for one named weapon. | The director: "not all supports should fit all weapons, so the table from which we get the choice should only roll those that fit current weapon(s) in the run". And: "supports should fit one or more weapons. depending on the type". Which support fits which weapon is Claude's proposal, see the [table](GAME_DESIGN.md#which-weapon-takes-which-support). |
| 56 | 2026-12-27 | Velnias' rake pulls the acorns in slowly enough to watch them come. | The director, testing playtest 04: "the vacuum effect is too fast, needs to be more gradual so you can actually get to see that everything flies to you". |
| 57 | 2026-12-27 | Each level needs more experience than in playtest 04. | The director: "we can still increase xp needed to lvl up with each level". He gave no number. 35% more per level instead of 25% is Claude's choice. |
| 58 | 2026-12-27 | A choice that disables other choices says so on its card. | The director: "so you know your alternatives". |
| 59 | 2026-12-27 | Weapons are carried by one special strong unit, such as the marshal, who gets stronger each time he comes. It refines decision 37. | The director: "can just be marshal or some other bigger/stronger unit that gets stronger each time he comes". How strong and how often is Claude's choice. |
| 60 | 2026-12-27 | Night spirits hit harder and survive much longer than soldiers. | The director: "they melt like regular units and you can't really see their attacks most of the time so they carry no weight/no fear". The numbers are Claude's choice. |
| 61 | 2026-12-27 | Trees, huts and other things on the map also cover the enemies behind them in part, not only the hero. | The director: "enemy units behind map features should also be obscured somewhat, not only the player sprite". Such things now fade only for the hero, no longer for enemies. |
| 62 | 2026-12-27 | Acorns and amber look bigger or different when they are worth more. | The director: "variations of amber depending on amount, and bigger/different acorns if they are dropped by stronger/bigger units and have more xp value". The four steps are Claude's choice. |
| 63 | 2026-12-27 | Night spirits come spread out in time and place, not in one bunch. It replaces the wave in decision 48. | The director: "night spirits also seem to spawn in one bunch together instead of spread out both in time and placement". One by one over half a minute is Claude's choice. |
| 64 | 2026-12-27 | A run also offers general upgrades for the hero: experience, amber, area, attack speed, damage, healing over time, and what else is usual in such games. | The director's request. Seven of thirteen were already there. Which others are added, and all numbers, are Claude's choice. "Gold" is read as amber. |
| 65 | 2026-12-27 | The 42 new sound effects are used. | The director listened to them on a page and picked 13 of them from three versions each. When each one plays, and how loud, is Claude's choice. |
| 66 | 2026-12-27 | Orbit is not offered for the Rain Jar. | The director, after playtest 05: "orbit for rain jar doesn't make much sense". It now asks for a projectile that is sharp, so arrows keep it. |
| 67 | 2026-12-27 | Skirgaila's starting sweep covers less ground. | The director: "starting sweep aoe is too big I feel". Three tiles instead of four is Claude's choice. Damage and speed stay. |
| 68 | 2026-12-27 | Night spirits get slightly more health. | The director: "they feel ok now, but still could be just slightly tankier". 15% is Claude's choice. |
| 69 | 2026-12-27 | Warnings on the ground stay as faint as they are in playtest 05. | The director sees them "sort of", but "with the amount of enemies it's better this way than the visual clusterfuck if every attack warning would be fully visible". |
| 70 | 2026-12-28 | Four corrections: Tab no longer ends the run on the gift screen, damage numbers stay off the hero, "Retry seed" and "New seed" are equally large, and a missed deadline with Giltinė is not shown as an enemy's blow. | The director, on five choices from the round table of both AIs: "agreed with all 5". |
| 71 | 2026-12-28 | After a defeat, ChatGPT's picture "Same bank?" stands on the defeat screen: Skirgaila pours the river out of a boot. | "agreed with all 5". |
| 72 | 2026-12-28 | Once in a run, around minute eight, the ferryman calls from Alder Ford and swaps one support for amber. | "agreed with all 5". The toll of 40 amber, the minute he waits, two offers, and that he picks what he offers are Claude's choice ([C-007](../design/ideas/C-007-places-worth-walking-to.md)). |
| 73 | 2026-12-28 | One shield patrol with a crossbowman behind it comes around minute eight. | "agreed with all 5". Running in wide circles should not always work. Four Teutonic shields and one crossbow at 7:59 are Claude's choice. |
| 74 | 2026-12-28 | Two new supports: Staring Match for Evil Eye and Bad News Travels for Omens. | "agreed with all 5". The numbers are Claude's. |
| 75 | 2026-12-28 | The holy fire of Krivis gets stronger through supports of its own. Guest Right is the first: a soldier who steps into the fire stops for a moment, and the fire burns a second less. | The director: "agreed with 2, think of some fitting supports". Carried Embers, Warm Hands and Fed Fire are Claude's answer to that. He has not seen them yet. |
| 76 | 2026-12-28 | When a night spirit comes close, the acorns fall silent. | The director: "3 4 - both yes". Once for each haunting, within nine tiles, until the spirit has struck or eight seconds have passed. These numbers are Claude's. |
| 77 | 2026-12-28 | Seven free recordings are the music of the game: *Memories of Stone* and *Virtutes Instrumenti* on the title screen, *Drums in the Deepwood* and *Moorland* by day, *The Witch Trial* at night, *Heavy Heart* and *Night Vigil* after the fight. The marshal gets no music. | The director listened to 17 pieces on a page and marked these with yes, and wrote "no need for marshal music". *Pagan Cross*, *Peikon luola* and *What Broods Under Deepening Cloudmurk* were a "maybe" and are kept in reserve. Which of the last two is for victory, and how loud everything is, is Claude's choice. |
| 78 | 2026-12-28 | Every kind of damage shows on the body: blood, burning and the like, on the living and on the dying. | The director: "what about some blood effects, burn effects or other for all damage types?" How each kind looks is ChatGPT's proposal and a draft until he has seen it in the game. |
| 79 | 2026-12-28 | The music of the fight plays at 75% of its loudness in playtest 06. The music of the title screen stays as it was. | The director after hearing playtest 06: "music could be lower volume for sure", "menu music is fine". The two pieces after the fight were not mentioned and stay as they were, which is Claude's choice. |
| 80 | 2026-12-28 | Trees, huts and other things on the map also cover barrels, pots and crates. | The director: "breakables behind map features that obscure units should also be obscured". |
| 81 | 2026-12-28 | Almost everything in the forest takes on the colours of the hour and the weather, each kind to its own degree. | The director: "apply the same night/weather filter to acorns and amber too, basically almost to everything at a certain degree". The degrees are Claude's choice. Warnings and effects stay bright. |
| 82 | 2026-12-28 | The marshal shows no extra weapon. The gold mark tells that he carries a choice of weapons. | The director: "there should be no "weapon" for mashal that carries extra weapon choice, no need for that visual". |
| 83 | 2026-12-28 | In the long fight soldiers come in clear waves that grow exponentially with time. | The director after playtest 06: "enemy spawning should maybe be in more "structured" waves that increase exponentially with time". A wave every 30 seconds, 18% more every minute and a thin stream in between are Claude's choice. |
| 84 | 2026-12-28 | At certain times the long fight steps up to a harder stage. | The director: "we should introduce sort of soft higher difficulties at specific times". The times 4:00, 7:00, 10:00 and 13:00, the names and all numbers are Claude's choice. |
| 85 | 2026-12-28 | Night spirits are rarer and stronger, like a small boss of the night. It replaces the numbers in 63 and 68. | The director: "we should make night spirits more rare, but stronger as well, like a "night time mini boss"". Two in the first night, three in the second, and a gift for whoever fells one are Claude's choice. |
| 86 | 2026-12-28 | A footman who looks back at a night spirit almost stops for as long as he looks, and looks for longer. | The director, after playtest 06: "slowed or almost stationary for the duration and stay like that for longer to make for a stronger effect visually". 4.5 seconds and a tenth of the speed are Claude's choice. |
| 87 | 2026-12-28 | The marshal is seen running towards the hero when he attacks, and does not jump there. | The director after playtest 06: "marshal's attack also is way too fast, he pretty much teleports". 9 tiles a second is Claude's choice. Number 86 is kept for the footman who looks back. |
| 88 | 2026-12-28 | Weapons gain levels during a run, and a marshal can bring a level as well as a new weapon. | The director: "main weapons need some sort of level system for in-game runs", "for now just lvl'ing up weapons can be good, which also makes use of more marshals than there are weapons". Five levels, what each gives and how the choice is mixed are Claude's choice. Weapons that turn into others, and one more place for a weapon deep in the tree, are ideas for later ([C-009](../design/ideas/C-009-weapons-that-become-something.md)). |
| 89 | 2026-12-28 | Supports gain levels during a run too. | The director: "support skills should have levels too I think". Three levels, what grows on each support, that its price stays the same and how often a level is offered are Claude's choice. |
| 90 | 2026-12-28 | Melee blows are drawn in eight directions: to both sides, on the four diagonals, and straight up and down. For the next playtest. | The director asked for blows that match the direction of the attack, and first chose diagonals only. The straight ones he then approved with ChatGPT, as its delivery says. The angles at which the drawing changes are Claude's choice. |
| 91 | 2026-12-28 | Where a blow is about to land, soldiers' legs and flames fade more clearly. Health bars and signs stay. | The director, on five choices from the test by both AIs: "just fade". How much and how early is Claude's choice. |
| 92 | 2026-12-28 | Whoever was just stopped by Sutartinė or Wake Drum cannot be stopped by them again for a moment. | "change". Two seconds after he is free again is Claude's choice. |
| 93 | 2026-12-28 | *Blood Price* never takes the hero below a third of health, and gives no bonus there. | "change or think of a new support instead". Claude chose the change, because nine of the twelve weapons can carry it, and only the end was the problem. |
| 94 | 2026-12-28 | Night spirits get more health. Their blows stay as they are. | "more hp". Half as much again is Claude's choice. |
| 95 | 2026-12-28 | *Darnumas* and *Tyla* show an example in the numbers of the weapon, and the defeat screen shows the last blows. | "ok". Four blows are Claude's choice. |
| 96 | 2026-12-28 | The ferryman may swap a conversion of damage for the other one, or trade it away. It is an exception to decision 42: there is still only one conversion at a time, and gifts offer no second one while the hero has one. | The director, on finding 3 of the first code review: "ferryman swapping damage could be a good opportunity actually so keep it". That gifts may offer a conversion again after it was traded away is how the game already works. |

The [open questions](OPEN_QUESTIONS.md) distinguish choices still under discussion from the decisions above.
