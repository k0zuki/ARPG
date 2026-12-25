# VELNIO NEŠTI · Skills, supports and the sacred grove

Design pass 02. Pick a rule to bend before departure. Discover the tools to exploit it on the road.

## Choose the trick. Earn the pieces.

A beekeeper can leave home knowing that bees count as projectiles. She should still have to decide what to do when the first reward is a hammer.

### Before a run

Select a hero, one personal mastery, a route through the grove and a village keepsake. The grove changes rules. Your first choice can already turn a lost bee into a hammer blow. No need to farm ten evenings for permission to experiment.

### During a run

Steer, break away, collect amber and pause to rewire a build. Skills determine how attacks reach enemies. Supports change their behaviour. Conditions on the battlefield connect different skills. A bargain with a god adds one more rule.

### The test for a new support

A player should change where they stand, what they aim at or which reward they take next. Aidas asks them to double back through a crowd. Buried Bell asks them to make a crossing where a hammer never swung.

### What persists

Each hero keeps build plans and access to a shared point budget. The village keeps rescued patterns. A run loses its skills, links, temporary levels, active bargain and combat counters. Preserve the weaver’s ferry decision from the first pass.

> Reading order  ·  3–6 cover combat and progression. 7–8 list the skills. 9–14 list supports. 15–20 cover the grove and heroes. 21–24 give example builds. 25–27 cover bargains, implementation and the engine decision.

## How a build comes together

Aim for a wild combination by the first boss of a 20 to 25 minute run. These figures are proposals for testing.

| Moment | What the player receives |
|---|---|
| At the oak | One starter, one open socket, Break Away on Space and one keepsake. No forced menu in combat. Automatic targeting unless the player aims. |
| First patrol | At about 20 s choose one of three usable supports. Vaidilutė sees Aidas, Darnumas and Ilgesys. Use 6 amber for level 2, then add 3 to the cost each level. |
| Levels 3, 5, 7 | Offer a new active with one open socket or open a socket on an existing active. At level 3 Vaidilutė is always offered Hunting Bow. Each hero can replace the starter once two actives exist. |
| Other levels | Deal three options including a working support and a way to build toward a new interaction. Give the first post-unlock support immediately if the player has an empty new socket. |
| Four fights | Survival, hunt or hold. Each clear gives one socket and a choice of two supports. Before leaving, preview the next hazards and reward family. Optional shrines or elites grant another link or a bargain. |
| Boss gates | First boss grants two sockets and one support. At the final boss aim for 9–13 linked supports. Four skills with five each is a ceiling reached only with extra rewards. |
| After death | Keep newly earned milestones. Show the largest chain, its cause and one missed condition. Retry immediately with the same menu plan and a new draw. |

### Keep the draft honest

Offer two working links and at most one speculative link when available. Put its missing condition on the card. Exclude duplicates and hard conflicts. If choices run dry, offer a socket, a 25% heal or a reroll. One free reroll per fight. Store six spare supports. Swaps are free while paused except for clearly marked divine debt.

> Default Break Away travels 5 tiles on a 7 s cooldown through bodies, never through trees. Start with plain boots. The rescued weaver unlocks a belt with a 0.45 s crossing window and trail boots with a 5 s cooldown as alternatives.

## What can link to what?

Give each skill a way to deliver its hit, a damage type and a short list of things it can cause. Let those facts decide what works.

### 1   Form

A projectile can fork. A wave can return. An area can grow. A minion can inherit. The grove may add a form before compatibility is checked. Last Rites adds impact to the bee’s death slam. It never makes every ordinary sting a slam.

### 2   Local requirements

“Here” applies only to the skill with that support. Shrapnel needs an armour break here. Echo needs secondary projectiles here. A bow shedding fragments in another slot does nothing for a hammer’s Echo.

### 3   Shared conditions

“Anywhere” accepts sources from different slots or talents. A Rain Jar can wet a knight for a lightning hammer. The victim must still be wet when struck. Removing the jar leaves Conduction dormant unless an alternate source remains.

### 4   Hard conflicts

One copy of each active and each support per loadout. One path modifier from Fork, Pierce, Chain, Orbit or Barbed Return. One conversion from frost or lightning. One reach modifier from Open Ground or Narrow Gate. No socket order puzzles.

### 5   Rebuild on every edit

Resolve forms, then damage conversion, then sources. Repeatedly enable rules whose requirements are present until nothing changes. Never seed two rules from each other. Dormant links occupy space and pay no cost. Preview every lost link before confirming.

> Planner scope  ·  Max-level planning assumes a skill can reach its stated conditions. The library separates live, conditional and incompatible links. It models forms, sources, socket limits, talent access and attack intervals. It does not roll enemies, simulate positions, spend HP or calculate final damage.

## One hit, one owner

Every attack carries a cast ID, a skill ID, an owner, a parent, a target, a depth and a record of the rules already used on this path. Resolve ties by stable entity ID.

| Order | Resolution |
|---|---|
| 01   Commit | Lock the skill version and origins, check costs and reserve the cast ID. An unpaid Blood Price skips the premium. A banked Tyla cast spends its cost once. |
| 02   Deliver | Convert base physical damage, determine shape and pre-hit terrain, then collide. Raincaller wets before a lightning hit. Apply the same hit only once per target and front. |
| 03   Damage | Use a base weapon of 100 for comparisons. Multiply the listed skill percentage by the product of active damage modifiers. Round once at the end. Apply armour to physical damage before rounding. Then add stagger, stun and armour break, in that order. |
| 04   Conditions | Apply marks, ailments, charge and environmental reactions, then reserve the first lethal hit. Bow reads an existing mark before applying a fresh one. Shock is present for Overcharge on the same hit. |
| 05   Death | Pay one kill, one amber drop and at most one offering per real enemy life, even inside several fires. Natural minion expiry or sacrifice can cause a blast. Neither counts as a kill. |
| 06   Children | Queue eligible effects in stable order. Resolve breadth first. A dead target keeps its last position for bursts. It cannot be hit twice for rewards. Release the queue when the encounter ends. |

### Let it get silly within a budget

Depth zero is a primary cast. Allow four child generations and 48 child actions per cast, including delayed actions. One burst is one action even when it hits twelve enemies. Keep primary hits. Drop excess children in stable order and log the cause. Give each side effect a once-per-target or once-per-cast key.

> Children inherit the original owner, element unless explicitly changed, and relevant hit modifiers once. They do not inherit generic cast triggers. Shards may Echo once. Echo copies cannot Echo. Arcs may shock and charge. Discharge cannot charge. A triggered death still pays for a real enemy once.

## The battlefield remembers

Conditions belong to enemies or the ground. Different skills can use them. Use seconds for time and ground tiles for distance.

| Condition | Starting rule |
|---|---|
| Armour | Standard armoured targets start at 30. Physical damage is multiplied by 100 / (100 + armour). Breaking armour matters on the following hit. A target with zero armour cannot break again until repaired. |
| Stun & collision | At 100 stagger, reset to 0 and stun infantry for 1.2 s. After 1 s of quiet decay by 20/s. A push hits the first body or wall for 40 × mass and 60 stagger once. A collision counts as a possible stun source. Mass is 1, 2 or 3. Merge duplicate push sources. |
| Wet & shock | Wet ground refreshes Wet for 3 s. Lightning applies Shock for 3 s, increasing subsequent damage taken by 10%. Charges persist 8 s, refreshing together. One charge per originating cast per target, with an explicit Tall Pine exception. |
| Cold & burning | Cold on Wet consumes Wet to freeze once per 3 s. Burn deals 12 fire/s for 3 s, refresh only. If burning and wet coincide, end both with a harmless puff of steam after lightning and cold checks. A puddle can reapply Wet next tick. |
| Wounds | Poison deals 4 damage/s per stack for 4 s, up to five. Bleed deals 10/s for 3 s, doubled while moving. Impale stores 30 physical per tine, maximum three, released by the next direct hit from a different cast. |
| Mark & curse | A mark lasts 4 s. The next arrow consumes it for a single 50% bonus. A curse lasts 6 s and adds 10% damage taken per stack, up to three. Apply each distinct vulnerability multiplier once. |
| Crossings | A call and its own answer on one target within 0.30 s stagger for 0.5 s, once per pair and target. Steady movement at 6 tiles/s can outrun fronts at 4. Displace over 4 tiles to cross the fronts exactly. No beat input. |
| Control | Pin or root prevents walking. Slow caps at 60%. On bosses replace hard control with 25 stagger per attempt. A full boss bar exposes it for 2 s, counting as stunned for Fracture. Give 4 s of control immunity after exposure. |

> Only a primary cast can emit an original call and answer. A repeated front can mark or damage. It cannot form another crossing. A pulse from a corpse cannot create a new singer.

## The first six tools

Any hero may wield any skill. Power is a percentage of one weapon hit, per direct strike, tick or sting. Intervals run on the simulation clock.

### Sutartinė · 60%  /  3.0 s  /  wave · area · spirit

A ring expands at 4 tiles/s to radius 9. From level 2, answer from your new position after 1 s. Each front hits each foe once. A crossing staggers.

### Boat Pole Sweep · 85%  /  1.6 s  /  melee · area · impact · physical

Face the densest pack within 4 tiles. Sweep 160°, shove 3 tiles. A wall or body collision inflicts 40 physical per mass and 60 stagger.

### Aukuras · 32%  /  4.0 s  /  zone · area · fire

Set a fire under the nearest pack for 5 s. Radius 3, hit once per second and burn. Two fires maximum. Overlap refreshes burn.

### Angry Swarm · 18%  /  3.0 s  /  minion · physical

Send three bees after the nearest marked foe, otherwise the nearest. Each stings once per second for 4 s and poisons. Six living bees per skill.

### Spear Thrust · 95%  /  1.3 s  /  melee · impact · line · physical

Thrust 5 tiles through three enemies in your last movement direction. Add 35 stagger and one impale each. Aim at nearest if stationary.

### Omens · 40%  /  3.6 s  /  hex · area · spirit

Mark and curse the strongest foe within 10 tiles and two neighbours. Their next direct hit taken within 4 s deals 30 extra spirit damage once.

> Vaidilutė gains the answer at level 2. Heroes who find Sutartinė later receive both fronts immediately at level 2 or above. Only Vaidilutė gets the seven-part passive.

## From bows to rain jars

New proposals include Rain Jar for dependable Wet and Wake Drum so a character without the singer’s starter can build around crossings.

### Hunting Bow · 90%  /  2.0 s  /  projectile · line · physical

Shoot the closest marked foe within 15 tiles, otherwise the nearest. Consume a mark for 50% more damage. Stops at the first body.

### Hammer Blow · 120%  /  2.0 s  /  melee · area · impact · physical

Slam a 100° arc 3 tiles toward the nearest foe. Add 45 stagger. A collision, heavy blow or second skill can complete the stun.

### Evil Eye · 55%  /  2.4 s  /  hex · spirit

Curse and poison the highest-health enemy within 9 tiles. If it dies cursed, pass one curse to two nearby foes once.

### Pitchfork · 65%  /  1.1 s  /  melee · line · impact · physical

Jab a 3-tile line at the nearest enemy. The outer tines push one neighbour each by 2 tiles. The centre hit doubles against pinned foes.

### Rain Jar · 35%  /  3.2 s  /  projectile · area · zone · physical

Throw at a group within 10 tiles. Shatter on impact, leaving a radius 3 puddle for 4 s. The splash wets before damage.

### Wake Drum · 45%  /  3.0 s  /  wave · area · impact · spirit

Two beats 1 s apart send the same fronts as the song from your feet. Each adds 55 stagger. The pair can cross even at level 1.

> The first ten skills correspond to the ten starting identities. The two extra skills belong to the common reward pool. Default forms above can change through the grove.

## Flight

Pick one flight path. Volley and Homing can modify it. Every extra shot retains the same cast ID.

### Fork · projectile · path

Split on the first hit into two 55% shots at fresh targets. The original shot ends there.

### Pierce · projectile · path

Pass through three more bodies. Lose 15% damage per body crossed.

### Chain · projectile · path

Bounce twice to new foes within 5 tiles. Each jump retains 70% of the previous hit.

### Orbit · projectile · path

Circle the caster at radius 3 for 2 s, hitting each target once. Lose straight flight.

### Homing · projectile or minion

Seek marked enemies first and bend toward them each tick. 20% slower flight or pursuit.

### Volley · projectile

Launch two extra shots at ±18°. One direct hit per target per volley. Each shot deals 60%.

### Barbed Return · projectile · path

Retrace flight once after expiry. Return hits for 50% and pins for 1 s. Outward shots deal 15% less.

> Rain Jar + Fork. Only the original jar leaves terrain. The two fragments splash once without spawning new puddles. A bee given projectile form fires its sting as a shot. Extra shots never hatch extra bees.

## Impact

A stun from one skill can set up another. Armour break, shards and Echo must all be on the same delivery chain.

### Aftershock · impact

Repeat the footprint at its original location after 0.6 s for 60% damage and stagger. 10% longer interval.

### Heavy Impact · impact

Add 60 stagger to the initial blow. Reaching 100 stuns immediately. 25% longer interval.

### Fracture · impact · stun source anywhere

Against a stunned target, remove its remaining armour after damage. A positive-to-zero change counts once. 10% less hit damage.

### Shrapnel · any skill · armour break here

On breaking armour fire three physical shards at nearby foes, each at 35% power. Lose 15% direct damage.

### Echo · any skill · secondary projectile here

Repeat each secondary projectile once after 0.25 s at 60% of its power. Original fragments deal 15% less.

### Battering Ram · impact

Push 3 extra tiles. Body and wall impacts add 60 stagger and 40 physical per mass once. 20% less direct damage.

### Iron Tines · melee or projectile · physical here

Lodge an extra impale on hit. The next other direct hit rips it free. 10% less direct damage.

> Heavy Impact + Fracture. Reaching 100 stagger on this hit is enough to strip armour immediately after damage. A later impact may use the lowered defence. The follow-up cannot break the same empty plate.

## Storm

Water can come from any slot. Conduction needs lightning on its own skill. A separate thunderbolt does not convert an entire song.

### Raincaller · area

Before the primary hit, wet its footprint for 3 s. The original delivery still hits. 15% less hit damage.

### Perkūnas’ Favour · any skill · physical here · element

Convert all base physical damage to lightning. Lightning hits shock. Lose physical-only effects.

### Conduction · any skill · lightning here · wet source anywhere

On first wet hit per cast, jump to up to three other wet targets within 5 tiles of the last. Each arc hits for 45% and shocks. 15% less hit damage.

### Overcharge · any skill · lightning here

On shocking grant one charge per target per cast, up to three. Includes arcs. Shock expires 1 s sooner.

### Discharge · any skill · stored charge here

At three charges consume them and burst for 150% lightning in radius 3. Cannot charge. 10% longer interval.

### Winter Debt · any skill · physical here · element

Convert base physical to cold. Freeze wet infantry for 1 s. Lose physical-only effects.

### Perkūnija · wave

Every third primary front calls one 100% lightning strike on the first enemy hit. It shocks. Each front deals 15% less.

> After conversion, the original type stops qualifying. Serration will sleep on a lightning arrow. A naturally physical shard produced later does not turn its parent skill back into physical damage.

## Chorus

Give a player reasons to retrace a path, hit the same place twice or bank damage. Keep the two original fronts clear.

### Aidas · wave

Return the first front at half power. May mark again. Return cannot cross. Outgoing call deals 20% less.

### Darnumas · wave · wave crossing here

A crossing refunds both damage penalties as bonus damage and adds one full hit. Unpaired hits deal 20% less.

### Ilgesys · wave or area

Slow those hit by 30% for 1 s. Lose 2 tiles of reach or 25% zone radius.

### Disonansas · wave · wave crossing here

A crossing turns the next infantry attack against a neighbour within 2 s. Replaces the normal crossing stagger.

### Vėlių choras · wave

A stationary shade repeats the call from the previous origin at 45% power. One shade. No extra crossing. First cast leaves only the anchor.

### Tyla · wave or area

Bank every third primary cast. Add 160% of it to the next primary hit per target. The banked cast deals no damage and is lost at scene end.

### Buried Bell · impact · aftershock here · wave crossing anywhere

Hold one aftershock. The next crossing anywhere releases it under that enemy at 140% of stored power. Expires after 4 s. A new deposit replaces the old one.

> Buried Bell is a listener on the hammer. It hears crossings from any equipped pair. Store the repeat instead of firing it locally. A delayed hit retains its original owner. One crossing spends one deposit.

## Hearth

A bee can die exactly once. Sacrificing it spends a real creature. It never pays amber, advances an altar or finances another sacrifice.

### Open Ground · area · width

Gain 45% radius or arc reach. 25% less damage.

### Narrow Gate · area · width

Gain 50% hit damage. 35% smaller radius or reach.

### Brood Comb · minion

Two additional bees per cast. Raise the skill cap by two. Each sting deals 20% less.

### Burning Wax · minion

Stings burn. Each bee leaves one 60% fire burst on expiry or sacrifice. Bees live 1 s less.

### Living Tithe · minion

Every 2 s consume the oldest bee for an 80% spirit burst at its position. Costs one real bee. No amber or offering.

### Inheritance · minion · curse source anywhere

On cursed enemy death, redirect the nearest bee to its killer’s next target with +2 s life and 50% extra sting damage. Each bee can inherit once. Base life falls by 1 s.

### Walking Coals · zone or area

Ignite an enemy on the first hit and leave a radius 2 fire patch for 2 s, once per cast. Fire patches deal 25% per second. Direct hits lose 15%.

> If a bee expires on the tick of a sacrifice, process expiry first. Mark it gone before selecting a payment. Skip a summoning action at the cap. Never recycle a live bee just to farm loss effects.

## Debt

Blood, time and conditions can all pay for stronger effects. The selection preview must show who pays and when.

### Blood Price · any skill

Gain 40% hit damage when paid. Spend 3% maximum HP on cast. At or below cost skip both cost and bonus.

### Serration · melee or projectile · physical here

Apply bleed. A moving victim takes twice its normal bleed damage. 15% less hit damage.

### Black Honey · hex or minion

Apply two poison stacks per hit. At five stacks slow by 40%. 20% less direct damage.

### Last Word · any skill · curse source anywhere

On killing a cursed foe, deal a 70% spirit pulse around the corpse once per cast. 10% less direct damage.

### Red Thread · any skill

Mark the first two targets per primary cast for the bow or seeking attacks. 10% less hit damage.

### Flint · any skill

Every fourth primary cast that connects is a critical for 150% and fires two 30% physical shards from its first target. Other casts deal 10% less.

### Hasty Hands · projectile or melee or hex or minion

Shorten the interval by 30%. 25% less hit damage. Summon caps still apply.

> Blood Price is paid once per primary cast, never per arrow, zone tick or bee. An empty purse cannot kill you. A boon, repeated fragment or lethal damage-over-time tick never consumes the next critical counter.

## The sacred grove

Which rule do I want to break tonight?

### Five points at the start

Pick a root, then four nodes along either arm. A new player can take a keystone on the first run. A second keystone costs four more on the same branch or five on a different one.

### Twelve at the limit

Each node costs one point. Two keystones maximum. A bridge needs both neighbouring roots. Refund leaves first. Respec at the village for free.

### Seven points to earn

Earn one permanent point for each first achievement. Reach level 3, visit the idol, defeat a standard bearer, cross the ferry, defeat a regional boss, enter the bog and complete a run. Award on the event, even if the run ends in death. Share the budget across all heroes.

### A plan for every hero

Each hero keeps an independent allocation with the same allowance and a separate choice of one personal mastery. Offer three saved plans per hero in the game. Show how a new keystone changes support access. The companion planner uses one draft and portable exports.

> A five-point example  ·  Tin Ring → Cold Iron → White Sky → Copper Wire → The Wrong Rod. Now a bee can take Chain. Two bees is a hard limit. Saving a plan never guarantees the Chain drop.

The diagram shows a two-keystone loadout. Each branch has one root and two arms of four nodes each. The last row is a bridge to the next root.

## Song & Forge

Each path starts at its root. Follow A or B to a diamond. The bridge needs both roots.

### Song

| Talent | Path | Effect |
|---|---|---|
| First Breath | Root | Your first wave in each fight reaches two tiles farther. |
| Near Harmony | A · 1 | Crossing tolerance increases by 0.05 s. |
| Second Row | A · 2 | Crossings mark one foe per pair. |
| Hold Still | A · 3 | Stagger from crossings lasts 0.2 s longer. |
| Wrong Choir | A · 4 ◇ | Natural impact skills also accept wave supports. Send a half-power answering pair every second impact cast. Impact hits lose 30%. |
| Long Note | B · 1 | Returning fronts travel 20% faster. |
| Flax Thread | B · 2 | Marks last 1 s longer. |
| Hard Refrain | B · 3 | First crossing per phrase adds 50 stagger. |
| The Empty Chair | B · 4 ◇ | The call starts at your previous answer. The answer stays with you. Crossings deal one extra hit, but the first pair starts at your feet. |
| Hammer Song | Bridge · Forge | A crossing adds 40 stagger to the nearest other foe. |

### Forge

| Talent | Path | Effect |
|---|---|---|
| Tempered | Root | Melee adds 10 stagger. |
| Deep Dent | A · 1 | Stuns last 0.2 s longer on infantry. |
| Crooked Nail | A · 2 | Impales store 10 more physical power. |
| One Good Blow | A · 3 | Impact hits add 30 more stagger. |
| All Nails | A · 4 ◇ | Every impact has a built-in 60% aftershock. Lose 25% primary impact damage. Equipping Aftershock adds 20 percentage points instead of another repeat. |
| Burr | B · 1 | Shards fly 2 tiles farther. |
| Split Rivet | B · 2 | Breaking armour inflicts bleed. |
| Anvil | B · 3 | Gain 10% damage reduction while within 2 tiles of a stunned foe. |
| Penny Mint | B · 4 ◇ | Every melee cast’s first hit fires two 30% physical shards. Your melee wind-up increases by 0.35 s. |
| Cold Quench | Bridge · River | Hitting a wet enemy with a melee attack adds 50 stagger. |

## River & Storm

Each path starts at its root. Follow A or B to a diamond. The bridge needs both roots.

### River

| Talent | Path | Effect |
|---|---|---|
| Reed Shoes | Root | Ignore movement penalties from shallow water. |
| Canal | A · 1 | Puddles last 1 s longer. |
| Keel | A · 2 | Push 1 tile farther. |
| Low Bridge | A · 3 | Collisions add 25 stagger. |
| Everyone Aboard | A · 4 ◇ | One pushed body can carry a second body for the rest of its push. Both count as mass 3. Push distance halves. |
| Silt | B · 1 | Wet lasts 1 s longer after leaving water. |
| Ford | B · 2 | Wet enemies move 15% slower. |
| Oarlock | B · 3 | Break Away leaves a 2 s puddle at its origin. |
| Inland Sea | B · 4 ◇ | Every primary hit wets its target before damage. Move 12% slower outside wet ground. |
| Ferry Wire | Bridge · Storm | A wet collision shocks its victim for 3 s. |

### Storm

| Talent | Path | Effect |
|---|---|---|
| Tin Ring | Root | Shock lasts 1 s longer. |
| Two Prongs | A · 1 | Arcs may travel 2 tiles farther. |
| Tall Pine | A · 2 | First lightning hit each encounter gives one bonus charge with Overcharge. |
| Storm Cell | A · 3 | Charge lifetime increases by 2 s. |
| Bad Weather | A · 4 ◇ | Lightning hits on dry targets count as wet for Conduction. Dry arcs jump back once for 2 HP per cast, stopping at 1. |
| Cold Iron | B · 1 | Frozen enemies take 15% extra impact damage. |
| White Sky | B · 2 | Shock also slows infantry by 10%. |
| Copper Wire | B · 3 | Wet targets take 10% extra lightning damage. |
| The Wrong Rod | B · 4 ◇ | Your minion stings also count as projectile hits and accept projectile supports. Only two bees may live per skill, overriding all cap bonuses. |
| Amber Wings | Bridge · Hive | One sting per cast adds one charge to a shocked target if Overcharge is in the build. |

## Hive & Graves

Each path starts at its root. Follow A or B to a diamond. The bridge needs both roots.

### Hive

| Talent | Path | Effect |
|---|---|---|
| A Little Smoke | Root | Bee pursuit speed increases 15%. |
| Pollen | A · 1 | Bee poison lasts 1 s longer. |
| Full Comb | A · 2 | Raise each colony cap by one. |
| Wax Seal | A · 3 | Bee sacrifice bursts pin for 1 s. |
| Every Man a Hive | A · 4 ◇ | Every third poisoned enemy death hatches two bees for 3 s with your swarm supports. Natural hatching loses one bee. Requires a swarm. |
| Smoker | B · 1 | Burn duration increases by 1 s. |
| Warm Wax | B · 2 | Your nearest fire attracts idle bees from 6 tiles away. |
| Drone | B · 3 | Sacrificing a bee refreshes the nearest fire by 0.5 s, capped at +2 s per fire. |
| Last Rites | B · 4 ◇ | Minions accept impact supports. Each lost bee slams for 60 physical and 45 stagger in radius 2. Stings lose half damage. |
| Wax Effigy | Bridge · Graves | Every second sacrificed bee curses one nearby foe. |

### Graves

| Talent | Path | Effect |
|---|---|---|
| Clean Linen | Root | Curses last 1 s longer. |
| Shroud | A · 1 | First curse on a fresh enemy inflicts a mark. |
| Old Names | A · 2 | The first cursed kill in a fight heals 5 HP. |
| Pallbearer | A · 3 | Cursed deaths wet the ground for 2 s. |
| Open Graves | A · 4 ◇ | Cursed deaths send a 50% spirit pulse once per cast. Curses can stack only twice. The pulse cannot spawn another pulse. |
| Undertow | B · 1 | Corpse pulses gain 1 tile of reach. |
| Short Wake | B · 2 | A kill within 2 tiles reduces Break Away cooldown by 0.2 s, once per cast. |
| Heavy Purse | B · 3 | Killing a marked elite grants 10 extra amber once per enemy. |
| The Parish Collects | B · 4 ◇ | Pay for Blood Price with your oldest living bee if available. If no bee is alive, pay double HP. Both cases grant the usual bonus. |
| The Late Verse | Bridge · Song | The first cursed death each phrase marks the nearest enemy. |

## The village roster

Each hero keeps the first passive below and chooses one of three masteries. The first three heroes are the proposed initial production group.

### Vaidilutė · Sutartinė

Learn one part on each level. The third voice marks, the fourth interrupts, the fifth curses, the sixth sings on death and the seventh bursts curses.

The Soloist Calls deal 60% more. Answers cause crossings but no direct damage. The Weaver Crossings mark a second foe within 4 tiles. Marks last only 2 s. The Mourner Each first cursed kill per phrase calls a second short pulse. Bow marks lose their bonus.

### Keltininkas · Boat Pole Sweep

Add 1 mass to pushed enemies for collision damage. Travel 10% slower on dry ground.

Tollkeeper First collision each second heals 1 HP. Lose one tile of push. Pilot Pushed enemies leave wet tracks for 2 s. Lose the mass bonus. Ballast No dry penalty. Break Away goes only 3 tiles.

### Krivis · Aukuras

Real enemy deaths within 4 tiles of your altar give Auka once. The fire grants five escalating miracles.

The Keeper Fires last 2 s longer. Only one can be lit. The Guest Double Auka from elites. Ordinary enemies pay only every second death. The Wick Carry a radius 2 altar. Take 1 HP per second while lit, stopping at 1.

### Bitininkė · Angry Swarm

One extra bee per distinct active damage-over-time type on the chosen target, up to three. Respect cap. Your own non-bee hits lose 15%.

The Queen One bee with sixfold sting power replaces the colony. No extra bees. The Tenant Bees hatch at the nearest fire with +2 s life. Without a fire, lose 1 s. The Smoker Bee poison lasts twice as long. Stings lose half their direct damage.

### Karžygys · Spear Thrust

Every 6 tiles walked primes a double stagger thrust. Standing still for 1 s clears momentum.

Lancer Prime after 4 tiles. Lose one target per thrust. Banner Thief Primed thrusts push 4 tiles instead of doubling stagger. The Fence Impales pin for 1 s. Each holds only half damage.

## Five more ways to start

Choose a different mastery in the village whenever a plan needs it. A mastery changes an identity without restricting the shared rewards.

### Žynys · Omens

Every fifth primary cast repeats its mark or curse application on one neighbour. The next cast count is visible.

Bad News Omens predicts two additional foes. Its own hit deals no damage. Forethought Delay the bonus hit by 2 s to double it. Dead targets waste it. The Witness Every fifth cast marks the highest-health enemy instead of the neighbour.

### Medžiotoja · Hunting Bow

Mark the nearest new foe every 3 s. Arrows against marked targets also bleed.

Long Watch Arrows pass through one unmarked foe without hitting it. Interval +20%. The Snare Consuming a mark pins for 2 s. Lose its bonus damage. The Pack Marked kills mark two more foes once per cast. Marks last only 2 s.

### Kalvis · Hammer Blow

Heavy work adds 15 stagger to melee. On first armour break per cast gain a 10 HP shield for 2 s. No stacking.

Hammermaster Aftershocks deal 80% instead of 60%. Primary melee hits lose 10%. Ironclad Shield doubles. Break Away cooldown rises 2 s. Forgemaster Armour breaks grant one extra shard if shards exist. Fragments travel half as far.

### Ragana · Evil Eye

First cursed enemy death per cast transfers its longest damage-over-time effect to a fresh target.

The Aunt Transferred afflictions affect two targets at half duration. The Guest First curse on a foe also marks it. Curse duration halves. The Widow Hexes hit 50% harder against isolated targets and 15% softer in crowds.

### Kaimietis · Pitchfork

Each empty active slot gives the pitchfork one extra side target, capped at three.

Field Hand Empty slots instead add 1 tile of pitchfork reach each. The Landlord Triple pitchfork centre damage against pinned targets instead of double. No side hits. Bad Harvest Each empty active slot adds 10% bleed damage instead of another target.

## Two hammers, one rulebook

Start with the exact same 120% frontal slam. Every consequence below follows a general rule a different skill could use.

### The bailiff’s hailstorm

Kalvis · Forgemaster · Perkūnas

All Nails + Penny Mint

- **Hammer Blow**  /  Heavy Impact · Fracture · Shrapnel · Echo · Aftershock
- **Hunting Bow**  /  Pierce · Red Thread

First stun an armoured man. Breaking mail fires four shards with Forgemaster. Penny Mint adds two more on first contact. Echo repeats each once. The hammer’s delayed footprint catches his friends. Unarmoured enemies pay no dividends. Let the bow handle runners.

### A spoonful of thunder

Kalvis · Ironclad · No patron

Bad Weather + The Wrong Rod + Amber Wings

- **Hammer Blow**  /  Raincaller · Perkūnas’ Favour · Conduction · Overcharge · Discharge
- **Rain Jar**  /  Open Ground
- **Angry Swarm**  /  Chain

Make rain fall before the hammer lands. The same hit shocks, chains across the puddle and banks charge. Repeated casts burst on three. The first target can burst on cast two thanks to Tall Pine. Dry leaps cost health. No neighbours means no jumps.

> With no talents or hero bonuses, Heavy Impact makes 45 + 60 stagger. On a 30-armour target, the first hit deals 120 × 0.90 × 0.85 × 100 / 130 ≈ 71. Break follows damage. Storm hits for 120 × 0.85 × 0.85 ≈ 87 lightning before shock.

## One skill finishes another

In a strong build, one skill creates an opening for another. Each example depends on the order of events in the world.

### A very heavy lullaby

Vaidilutė · The Weaver · Žemyna

The Empty Chair + All Nails + Hammer Song

- **Sutartinė**  /  Darnumas · Aidas
- **Hammer Blow**  /  Aftershock · Buried Bell · Heavy Impact
- **Hunting Bow**  /  Red Thread

Leave a hammer blow in the earth. Move six tiles between call and answer. A crossing releases the stored blow under the soldier and roots his neighbours. Miss the crossing and the next hammer overwrites the deposit.

### Beekeeping in a thunderstorm

Bitininkė · The Smoker · Perkūnas

The Wrong Rod + Inland Sea + Ferry Wire

- **Angry Swarm**  /  Perkūnas’ Favour · Conduction · Overcharge · Discharge · Chain
- **Rain Jar**  /  Open Ground
- **Evil Eye**  /  Last Word

The Wrong Rod makes two bees into projectile carriers. A sting bounces twice. A separate set of arcs walks the wet pack. Each victim gains at most one charge per colony cast. Two living bees, no third. The hive is very well insured. You are not.

> Move the hammer between call and answer. Its banked footprint belongs to the hammer even when released by the song. In the hive, Chain changes where a sting goes. Conduction is a separate response to a wet target. Neither can restart the other.

## A funeral and a fare

What counts as a death? What counts as a wall? Clear answers make the absurd combinations feel fair.

### Mass for the very small

Krivis · The Keeper · Giltinė

Last Rites + Wax Effigy

- **Aukuras**  /  Narrow Gate
- **Angry Swarm**  /  Living Tithe · Burning Wax · Aftershock · Heavy Impact · Fracture
- **Evil Eye**  /  Black Honey

Last Rites turns a lost bee into a hammer. It can stun, break armour and leave an aftershock. The altar counts real victims only. A shortage of bees interrupts the minute of silence.

### The unpaid ferryman

Keltininkas · Pilot · Žemyna

Everyone Aboard + Cold Quench

- **Boat Pole Sweep**  /  Battering Ram · Heavy Impact · Fracture · Shrapnel · Echo
- **Rain Jar**  /  Open Ground
- **Wake Drum**  /  Ilgesys

Drive two levies into a bank. Their borrowed mass makes the collision hurt. Fracture checks for stun as each sweep lands. Breaking mail throws splinters. Half push range makes open fields an expensive mistake.

> When the oldest bee dies, record one minion loss. Wax and Last Rites may both respond once. The slam can land an aftershock. Even if both kill the same levy near a fire, he pays one offering. The bee pays none.

## Bad ideas worth keeping

An empty slot can be a choice. A resource can be a creature. Every joke needs a moment when the player regrets it.

### A choir of farm tools

Kaimietis · Field Hand · No patron

Wrong Choir + Penny Mint + Hammer Song

- **Pitchfork**  /  Darnumas · Aidas · Heavy Impact
- **Evil Eye**  /  Last Word

Wrong Choir gives the fork an answering pair every second jab. Each jab also sheds shards. Leaving two active slots empty lengthens the tines. Crowds are your orchestra. A lone archer is not.

### The parish apiary

Ragana · The Aunt · Velnias

The Parish Collects + Every Man a Hive + Wax Effigy

- **Evil Eye**  /  Black Honey · Last Word
- **Angry Swarm**  /  Burning Wax · Inheritance
- **Hunting Bow**  /  Serration · Blood Price

Arrows spend bees. Hot wax bursts, poison spreads, and every third genuine poisoned death hatches two replacements. Enemies fund the next volley. A boss with no attendants makes you pay in blood.

> Under The Parish Collects, a paid arrow consumes one actual bee. A bee can be sold or sacrificed once, never both. Without bees, the shot asks for 6% maximum HP. If the cost would be lethal, fire an ordinary arrow for free.

## The gods get one vote

Take one bargain per run. It changes what you risk, and never occupies a support socket. Preview the full exchange at the shrine.

| Patron | Terms |
|---|---|
| Perkūnas | Every 50 direct primary hits call a 200% lightning bolt on the last victim’s location. Secondary hits never advance the count. |
| Velnias | Open two locked sockets within the normal caps. Removing a support from either costs 5 maximum HP until death or victory. Preview and refuse below 25 maximum HP. |
| Žemyna | Offering three morsels roots infantry near the first three successful crossing pairs each fight for 2 s. Eating the bread instead heals 30% once and forfeits the favour. |
| Giltinė | Once per run, lethal damage gives 30 s at 1 HP to kill a marked elite and recover 40%. Supply a reachable substitute or give the heal immediately. |

### A voice with a destination

At level 3 the dead weaver joins Vaidilutė. Preview both roads at the ferry. Send her on and lose the bow mark bonus for one encounter, securing her pattern. Keep her for the next fight and the reward is at risk until you win. Never remove the original call and answer.

### The priest’s count

At 10 Auka heal 10 HP. At 25 strike the nearest enemy for 200% lightning. At 50 summon two ancestors to each deliver one 120% blow. At 100 light every altar for a double tick. At 200 offer a 500% fire wave at the cost of 20% current HP, minimum 1 HP left. Each threshold pays once per run.

### What the village remembers

The apiary opens swarm rewards. The forge opens tool variants. The grove opens patrons. The ferry adds roads and keepsakes. Give new profiles a complete starting pool for the first heroes. Show the unlock condition for missing tools.

> Working fiction  ·  The divine gifts and rites are inventions. Invite Lithuanian practitioners to review names, lyrics and delivery before production.

## Build one resolver first

Separate a skill definition from one hero’s equipped version, then from a particular cast. These are three different lifetimes.

### Load once

Read stable IDs from versioned data. Compile tags into masks and route listeners by event kind. Keep Godot Resources immutable. A saved build stores IDs, never node paths. A missing ID goes back to inventory and produces a readable warning.

### On a loadout edit

Check caps and graph prerequisites, compute granted forms, convert the damage type, then find the live supports. Produce a list of concrete operators and a before-and-after preview. Old casts keep their snapshot. Removing a stored trigger cancels its pending deposit without a refund.

### At 60 simulation steps per second

Use integer ticks, a seeded random stream, pooled queues, packed arrays for crowds and a spatial grid. Traverse stable IDs. Reserve effect budgets at scheduling time. Log cast, parent, target, applied operators, output, rejected cause and remaining budget. Feed visuals and audio from events.

### What to build first

Use a fixed forest clearing, the singer and smith, plus a swarm test fixture. Implement song, hammer, jar, altar and bees. Reproduce the two hammer builds, Buried Bell and Last Rites. Add a dummy with 30 armour and one immune to crowd control. Only then author the rest.

### What would falsify the design

Automatically permute socket order. Compare output to a fixed trace. Verify that wet-before-hit enables the first arc, a replay cannot recurse, a dead enemy pays once, a lost bee never pays and a dry target ends the chain. Change the build while paused. Resume twice and restart ten times.

> Included evidence  ·  The companion planner checks static compatibility. The kit contains a catalogue, dependency resolver, planner tests and a separate Godot timing probe. Damage, audio, encounters and the event queue described here remain proposed gameplay.

## Keep Godot for the first build

Assume a small team, desktop first, a 2D pixel battlefield and no existing engine-specific code. Under those conditions, start with Godot 4 and typed GDScript.

### Godot 4   /   Recommended

Author skills as data, menus as Control scenes and effects as pooled visuals. Start with a simple resolver. Use MultiMesh only for repeated draws that share a layer. Keep characters that need individual sorting separate. Profile costly loops before moving a narrow part to GDExtension.

### Unity   /   Strong alternative

Choose Unity if the team already ships C# games with Jobs and Burst, or if a representative test shows a material simulation bottleneck that the team can solve faster there. Burst targets suitable numeric code. A web of callbacks and allocations still needs redesign.

### MonoGame   /   Engine programmers

A good fit for a team wanting full ownership of the update and drawing loops. Building the content inspector, controller menus and scene authoring workflow would take time away from testing the song and grove.

| Headless probe | p50 tick | p95 tick | p99 tick |
|---|---|---|---|
| 300 × 4 | 0.127 ms | 0.185 ms | 0.281 ms |
| 600 × 12 | 0.645 ms | 0.822 ms | 1.252 ms |
| 1,200 × 24 | 2.507 ms | 3.053 ms | 4.485 ms |

### Decision gate

These are medians of three trials of 1,800 measured ticks after 240 warm-up ticks. Only movement, ring checks and simple hit accounting ran. No GPU, AI, audio or full trigger queue. Test a Windows release at 1080p with 600 foes and heavy triggers. Aim for p95 simulation below 5 ms and p95 frames below 16.7 ms. Reconsider the engine only after profiling a missed budget.

Godot 4.7.2 · Linux cloud VM · AMD EPYC 9V74 · 2 CPU quota · targets × fronts

[Resources](https://docs.godotengine.org/en/4.7/tutorials/scripting/resources.html)  ·  [GDExtension](https://docs.godotengine.org/en/4.7/tutorials/scripting/cpp/gdextension_cpp_example.html)  ·  [MultiMesh](https://docs.godotengine.org/en/4.7/tutorials/performance/using_multimesh.html)  ·  [Audio timing](https://docs.godotengine.org/en/4.7/tutorials/audio/sync_with_audio.html)  ·  [Unity Burst](https://docs.unity3d.com/Packages/com.unity.burst@1.8/manual/index.html)  ·  [Unity jobs](https://docs.unity3d.com/6000.0/Documentation/Manual/job-system-overview.html)  ·  [MonoGame](https://docs.monogame.net/articles/getting_to_know/whatis/index.html)  ·  [Godot license](https://godotengine.org/license/)

Working design, version 02. Concept art and project premise supplied in the production brief. All numeric values are initial design proposals except for the reported microbenchmark.
