# VELNIO NEŠTI · Game design

**APPROVED** identifies a choice requested or accepted by the creator. **PROPOSED** covers experiments, existing mechanics on trial and ideas from the original production brief. **UNDECIDED** marks unresolved choices. Each paragraph or table row inherits the status of its heading where no closer label appears. Quantities describe the stated version only.

[Decisions](DECISIONS.md) · [Unresolved choices](OPEN_QUESTIONS.md) · [Art](ART_DIRECTION.md) · [Complete documents and files](../archive/EXPORT.md)

## 1 · World and reason to fight

**APPROVED** · A medieval Lithuanian roguelite with dark comedy and Baltic paganism. People can be funny in the middle of disaster. The disaster stays frightening. Most gameplay text is in English. Names retain Lithuanian spelling.

**PROPOSED** · Žemaitija, 1259. The Livonian advance has left the roads to the afterlife crowded. The dead walk home. The ferryman still expects payment. At the ford Vaidilutė pauses over a drowned man. From under the water, a woman finishes her line. The first fight draws a patrol away from a funeral party while the boatman crosses. The characters’ work, bodies, tools and habits carry the humour. In the return-trip scene a dead knight has a minnow left in his purse. The ferryman puts it back into the water and steadies the boat.

**PROPOSED** · Skuodas and later Durbe provide historical grounding. The military split into two tactical factions, village, rites and divine personalities are fiction. The multipart singing tradition of northeastern Lithuania is an intentional borrowing into the Samogitian story. The script, historical references, event choices and original Lithuanian lines survive in the [complete brief](../reference/VELNIO-NESTI-Codex.md) and [full design pass](../archive/output/VELNIO-NESTI-Design.md).

## 2 · Playable structure and win conditions · PROPOSED

Pick a character, inspect their starter and optional mastery, choose a patron or walk unbound. Start in control of the character. Movement aims attacks by changing enemy spacing, lines of sight, the position of a delayed repeat and the angle of collisions. Dodge after the warning commits. Risk crossing a pack to claim a weapon or leave its drop for later. Gather acorns. The action stops during a draft or build adjustment. A run ends on death or when the last survival timer expires. The game records the seed, its outcome and build history locally.

| Status | Mode | Opening | Win or transition | Loss or cost |
|---|---|---|---|---|
| PROPOSED | Split Oak, 15 minutes | One hero, starter weapon, optional profile choices. The first choice in the menu | Alive after 900 s. One unbroken fight is APPROVED (41), its schedule is not. | Zero HP without a rescue ends the run. No rest, no healing between phases, no added weapon power. |
| PROPOSED | Split Oak, 4 minutes | One hero, starter weapon, optional profile choices | Alive after 240 s. Killing the standard bearer is optional. | Zero HP without a rescue ends the run. |
| PROPOSED | Four fights | Oak, ford, western road, platform | Four 240 s fights. Rest between fights restores 30% maximum HP. Each cleared fight adds 12% of base weapon power. | Dying before the fourth timer ends loses the attempt. Loose drops and active effects clear at transitions. |
| PROPOSED | Build trials | Eight prebuilt combinations. No menu leads to them since 31 December 2026 (140), only the checks use them | Use the selected survival duration. Prebuilt gear is retained. | No amber and no lasting experience. The marshal does not add weapons. |
| PROPOSED | Hidden page | Up to four joined weapons from a list, any hero. A click on the duck on the title page opens it (148) | Any of the three durations. The hero starts with the picked weapons and without his own. | No amber and no lasting experience. |
| PROPOSED | The Last Crossing | C at selection, separate legacy rules and four test loadouts | Hold the ford for 90 s. | See the full [legacy rules](../MonoGame/CLASSIC.md). |
| PROPOSED | Campaign | Branching world proposal | Final win condition and ending undecided. | Persistent and lost resources beyond the test are undecided. |

### Input · PROPOSED

The active game uses 60 simulation steps per second. The controls below apply to the Skuodas mode. The browser studies and the original crossing use different controls.

| Status | Where | Input | Effect |
|---|---|---|---|
| PROPOSED | Title | Left or right, A or D, digits 1–9 and 0, or click | Choose a character. Enter, Space or start button begins. |
| PROPOSED | Title | Tab | Switch between one fight and the four-fight road. |
| PROPOSED | Title | B | Choose a prepared build. Left or right changes the example. Escape leaves this view. |
| PROPOSED | Title | C | Open the original crossing. Tab from its loadout screen returns. |
| PROPOSED | Title or grove | G or patron button | Inspect all five options. Arrows browse. Enter, 1–5 or click chooses. Escape cancels. |
| PROPOSED | Title | T | Open the grove. |
| PROPOSED | Grove | Mouse, arrows, Enter, 1–3, X, H | Pointing at a step shows it and the road to it. Click or Enter learns the whole road, or gives a learned step back. In an empty tree it also chooses the gate. 1–3 or a click choose what a road step gives. X clears the tree. H cycles mastery after the first point. One click is enough everywhere (APPROVED, 145). |
| PROPOSED | Smithy | Mouse, arrows, Enter, 1–8, X, C | Pointing at a line shows it. One click (APPROVED, 145) or Enter trains it. X twice takes all the amber back. C or a click changes the ordered weapon. |
| PROPOSED | Title | J | Inspect the field guide. Vertical changes faction, horizontal changes rank. Tab opens the arsenal. Horizontal selects the skill, vertical selects its support. |
| PROPOSED | Combat | WASD, arrows, left stick | Move at normalised speed. Attacks acquire targets automatically. |
| PROPOSED | Combat | Space | Break Away in facing direction. Five tiles over 12 ticks, normally available every 7 s, with 17 ticks of protection. Terrain stops the dash. |
| PROPOSED | Combat | E | Eat Žemyna’s bread if still available. |
| PROPOSED | Combat | Hold Tab or V | Map or boundary inspection. Combat continues. |
| PROPOSED | Combat | P, Escape or focus loss | Pause. Inspect weapons and current traits. Arrow keys select a link, digits 1–4 move it when legal. |
| PROPOSED | Draft | 1–3, click, arrows and Enter | Choose one reward. R redraws. Tab does nothing here (APPROVED, 70). |
| PROPOSED | Pause | R or Tab | Restart the same seed or return to selection. |
| PROPOSED | Rest or results | Enter, R, Tab | Enter continues at rest or starts a fresh attempt at the result. R retries a result seed. At the result both are equal buttons (APPROVED, 70), and a click elsewhere does nothing. Tab returns to selection. |
| PROPOSED | General | F, F11, M, Q | Toggle lightning flashes, fullscreen or sound. Q exits at selection. |
| PROPOSED | Gamepad | Left stick, D-pad, A, B, X, Y, Start | Movement, browse, confirm or dash, back, patron screen, Tab function, pause. Complete gamepad parity undecided. |

## 3 · The playable cast · PROPOSED

Trial values come from [balance.json](../MonoGame/Core/Oak/balance.json), [Loot.cs](../MonoGame/Core/Oak/Loot.cs) and [rules.json](../MonoGame/Core/Oak/rules.json). HP and armour are points. Resistances and the three rate columns are percentages. Walk multiplies a six-tile-per-second baseline. Speed multiplies attack frequency. Area scales eligible radii and thrust widths. Reach is the ordinary pickup radius in tiles. The starting profile has no lifesteal. Recruitment prices are undecided.

| Status | Hero | ID | Starter | HP | Armour | Fire | Cold | Lightning | Spirit | Poison | Walk | Speed | Area | Reach | Cost |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| PROPOSED | Vaidilutė | singer | Sutartinė | 100 | 9 | 10 | 5 | 0 | 22 | 5 | 100 | 100 | 104 | 3.2 | undecided |
| PROPOSED | Herkus the Smith | smith | Hammer Blow | 111 | 20 | 22 | 0 | -5 | 0 | 5 | 96 | 103 | 113 | 2.7 | undecided |
| PROPOSED | Ferryman Skirgaila | boatman | Boat Pole Sweep | 108 | 15 | 0 | 20 | 5 | 12 | 0 | 105 | 97 | 108 | 3.2 | undecided |
| PROPOSED | Krivis | priest | Aukuras | 107 | 12 | 25 | 0 | 0 | 15 | 5 | 95 | 98 | 112 | 3.9 | undecided |
| PROPOSED | Beekeeper Birutė | keeper | Angry Swarm | 108 | 15 | 5 | 0 | 5 | 5 | 25 | 103 | 107 | 96 | 3.7 | undecided |
| PROPOSED | Vingaudas the Guardian | rider | Spear Thrust | 108 | 22 | 5 | 10 | -10 | 0 | 0 | 99 | 108 | 106 | 2.9 | undecided |
| PROPOSED | Seer Rimgaila | seer | Omens | 105 | 10 | 0 | 10 | 10 | 20 | 10 | 100 | 103 | 102 | 4.2 | undecided |
| PROPOSED | The Huntress Austėja | hunt | Hunting Bow | 102 | 12 | 0 | 12 | 5 | 5 | 15 | 110 | 110 | 92 | 3.1 | undecided |
| PROPOSED | Ragana | witch | Evil Eye | 103 | 9 | 0 | 10 | 0 | 20 | 22 | 106 | 105 | 98 | 3.6 | undecided |
| PROPOSED | Butautas of the Village | farmer | Pitchfork | 113 | 9 | 5 | 5 | 0 | 5 | 12 | 102 | 101 | 100 | 4.5 | undecided |

| Status | Hero | Passive as written in the planner |
|---|---|---|
| PROPOSED | Vaidilutė | Learn one part on each level. The third voice marks, the fourth interrupts, the fifth curses, the sixth sings on death and the seventh bursts curses. |
| PROPOSED | Herkus the Smith | Heavy work adds 15 stagger to melee. On first armour break per cast gain a 10 HP shield for 2 s. No stacking. |
| PROPOSED | Ferryman Skirgaila | Add 1 mass to pushed enemies for collision damage. Travel 10% slower on dry ground. |
| PROPOSED | Krivis | Real enemy deaths within 4 tiles of your altar give Auka once. The fire grants five escalating miracles. |
| PROPOSED | Beekeeper Birutė | One extra bee per distinct active damage-over-time type on the chosen target, up to three. Respect cap. Your own non-bee hits lose 15%. |
| PROPOSED | Vingaudas the Guardian | Every 6 tiles walked primes a double stagger thrust. Standing still for 1 s clears momentum. |
| PROPOSED | Seer Rimgaila | Every fifth primary cast repeats its mark or curse application on one neighbour. The next cast count is visible. |
| PROPOSED | The Huntress Austėja | Mark the nearest new foe every 3 s. Arrows against marked targets also bleed. |
| PROPOSED | Ragana | First cursed enemy death per cast transfers its longest damage-over-time effect to a fresh target. |
| PROPOSED | Butautas of the Village | Each empty active slot gives the pitchfork one extra side target, capped at three. |

### Masteries · PROPOSED

One choice per hero or none. The first point earned for the grove opens mastery selection. The following descriptions preserve the planner’s terms. Implementation details and any discrepancies can be traced through the hero ID in the combat code.

| Status | Hero | Mastery ID | Mastery | Effect and tradeoff |
|---|---|---|---|---|
| PROPOSED | Vaidilutė | singer_a | The Soloist | Calls deal 60% more. Answers cause crossings but no direct damage. |
| PROPOSED | Vaidilutė | singer_b | The Weaver | Crossings mark a second foe within 4 tiles. Marks last only 2 s. |
| PROPOSED | Vaidilutė | singer_c | The Mourner | Each first cursed kill per phrase calls a second short pulse. Bow marks lose their bonus. |
| PROPOSED | Herkus the Smith | smith_a | Hammermaster | Aftershocks deal 80% instead of 60%. Primary melee hits lose 10%. |
| PROPOSED | Herkus the Smith | smith_b | Ironclad | Shield doubles. Break Away cooldown rises 2 s. |
| PROPOSED | Herkus the Smith | smith_c | Forgemaster | Armour breaks grant one extra shard if shards exist. Fragments travel half as far. |
| PROPOSED | Ferryman Skirgaila | boatman_a | Tollkeeper | First collision each second heals 1 HP. Lose one tile of push. |
| PROPOSED | Ferryman Skirgaila | boatman_b | Pilot | Pushed enemies leave wet tracks for 2 s. Lose the mass bonus. |
| PROPOSED | Ferryman Skirgaila | boatman_c | Ballast | No dry penalty. Break Away goes only 3 tiles. |
| PROPOSED | Krivis | priest_a | The Keeper | Fires last 2 s longer. Only one can be lit. |
| PROPOSED | Krivis | priest_b | The Guest | Double Auka from elites. Ordinary enemies pay only every second death. |
| PROPOSED | Krivis | priest_c | The Wick | Carry a radius 2 altar. Take 1 HP per second while lit, stopping at 1. |
| PROPOSED | Beekeeper Birutė | keeper_a | The Queen | One bee with sixfold sting power replaces the colony. No extra bees. |
| PROPOSED | Beekeeper Birutė | keeper_b | The Tenant | Bees hatch at the nearest fire with +2 s life. Without a fire, lose 1 s. |
| PROPOSED | Beekeeper Birutė | keeper_c | The Smoker | Bee poison lasts twice as long. Stings lose half their direct damage. |
| PROPOSED | Vingaudas the Guardian | rider_a | Lancer | Prime after 4 tiles. Lose one target per thrust. |
| PROPOSED | Vingaudas the Guardian | rider_b | Banner Thief | Primed thrusts push 4 tiles instead of doubling stagger. |
| PROPOSED | Vingaudas the Guardian | rider_c | The Fence | Impales pin for 1 s. Each holds only half damage. |
| PROPOSED | Seer Rimgaila | seer_a | Bad News | Omens predicts two additional foes. Its own hit deals no damage. |
| PROPOSED | Seer Rimgaila | seer_b | Forethought | Delay the bonus hit by 2 s to double it. Dead targets waste it. |
| PROPOSED | Seer Rimgaila | seer_c | The Witness | Every fifth cast marks the highest-health enemy instead of the neighbour. |
| PROPOSED | The Huntress Austėja | hunt_a | Long Watch | Arrows pass through one unmarked foe without hitting it. Interval +20%. |
| PROPOSED | The Huntress Austėja | hunt_b | The Snare | Consuming a mark pins for 2 s. Lose its bonus damage. |
| PROPOSED | The Huntress Austėja | hunt_c | The Pack | Marked kills mark two more foes once per cast. Marks last only 2 s. |
| PROPOSED | Ragana | witch_a | The Aunt | Transferred afflictions affect two targets at half duration. |
| PROPOSED | Ragana | witch_b | The Guest | First curse on a foe also marks it. Curse duration halves. |
| PROPOSED | Ragana | witch_c | The Widow | Hexes hit 50% harder against isolated targets and 15% softer in crowds. |
| PROPOSED | Butautas of the Village | farmer_a | Field Hand | Empty slots instead add 1 tile of pitchfork reach each. |
| PROPOSED | Butautas of the Village | farmer_b | The Landlord | Triple pitchfork centre damage against pinned targets instead of double. No side hits. |
| PROPOSED | Butautas of the Village | farmer_c | Bad Harvest | Each empty active slot adds 10% bleed damage instead of another target. |

## 4 · Factions and hostile units · PROPOSED

The two Orders share nine ranks with different livery and statistics. The historical Livonian Order was a branch of the Teutonic Order. The two formations here are a tactical fiction. The [full bestiary](../archive/output/Bestiary/Enemy-design.md) and [roster](../archive/Enemies/roster.json) preserve the earlier behaviours.

| Status | Faction | Activity | Visual vocabulary | Intended behaviour | Field line |
|---|---|---|---|---|---|
| PROPOSED | Livonian Order | Day and night | Madder wool, a split pennant and a rust-red shoulder tab. | Loose patrols split around cover. A short pennant dip calls the wings back together. Cut across the formation before it closes. | One man blocks the track. Two others have already left it. |
| PROPOSED | Teutonic Crusaders | Day and night | Chalk linen, black crosses, square standards and iron-grey mantles. | A slower line advances by ranks. Shields brace, spears reach through, bolts follow. Turn the formation and the back rank is exposed. | The front rank stops. The men behind it keep counting. |
| PROPOSED | Night Spirits | 20:00 – 05:00 | A trailing hem, a pale winding sheet, a sack and the yellow collar of a grass snake. | Only darkness admits new spirits. At dawn they finish their current warning, release their snares and withdraw. A storm during daylight cannot summon them. | The dead remember the way home. Most nights they have the road to themselves. |
| PROPOSED | Deities of Plague | Very rare · Any hour | Smoked amber, soiled flax, tarnished bronze and a few slow flies. | One companion may enter instead of a patrol. Leave her path or interrupt the rite. Her sickness touches both armies as well as the player. | One keeps the linen. The other brings enough grain for a village that no longer exists. |

### Defence, pursuit and loot · PROPOSED

Base values precede stage scaling. Every resistance is a percentage. Pace is in tiles per second and reach is in tiles. The old enemy field called amber supplies acorn XP in this build. No purchasing or recruitment cost is defined for hostile units.

| Status | Unit ID | Name | HP | Armour | Fire | Cold | Lightning | Spirit | Poison | Mass | Pace | Reach | Acorn XP | Cost |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| PROPOSED | livonian.levy | Footman / Levy | 72 | 5 | 0 | 0 | 0 | 0 | 0 | 1 | 4.18 | 2.25 | 1 | undecided |
| PROPOSED | livonian.spear | Spearman | 103 | 15 | 0 | 5 | 0 | 0 | 0 | 1 | 3.85 | 4.2 | 1 | undecided |
| PROPOSED | livonian.bow | Crossbowman | 69 | 5 | 0 | 5 | 0 | 0 | 0 | 1 | 3.7 | 13 | 1 | undecided |
| PROPOSED | livonian.shield | Shield Bearer | 142 | 30 | 5 | 5 | -10 | 0 | 5 | 2 | 3.12 | 2.25 | 2 | undecided |
| PROPOSED | livonian.knight | Brother Knight | 210 | 40 | 10 | 5 | -10 | 5 | 10 | 2 | 4.5 | 4 | 3 | undecided |
| PROPOSED | livonian.banner | Standard Bearer | 275 | 25 | 5 | 10 | -5 | 10 | 0 | 2 | 3.4 | 2.5 | 4 | undecided |
| PROPOSED | livonian.priest | Priest | 96 | 5 | 10 | 0 | 5 | 20 | 0 | 1 | 3.7 | 9 | 2 | undecided |
| PROPOSED | livonian.marshal | Marshal | 385 | 35 | 10 | 10 | -10 | 10 | 10 | 3 | 3.7 | 5.5 | 6 | undecided |
| PROPOSED | livonian.master | Master of Livonia | 860 | 40 | 10 | 15 | -10 | 15 | 15 | 3 | 3.7 | 4 | 10 | undecided |
| PROPOSED | teutonic.levy | Footman / Levy | 84 | 10 | 5 | 5 | 0 | 0 | 0 | 1 | 4.05 | 2.25 | 1 | undecided |
| PROPOSED | teutonic.spear | Spearman | 118 | 22 | 5 | 5 | -5 | 0 | 5 | 1 | 3.85 | 4.2 | 2 | undecided |
| PROPOSED | teutonic.bow | Crossbowman | 80 | 10 | 0 | 5 | 0 | 5 | 0 | 1 | 3.7 | 13 | 1 | undecided |
| PROPOSED | teutonic.shield | Shield Bearer | 168 | 40 | 10 | 5 | -10 | 5 | 5 | 2 | 3.12 | 2.25 | 2 | undecided |
| PROPOSED | teutonic.knight | Brother Knight | 248 | 50 | 10 | 10 | -15 | 5 | 10 | 2 | 4.5 | 4 | 3 | undecided |
| PROPOSED | teutonic.banner | Standard Bearer | 315 | 30 | 5 | 10 | -5 | 10 | 5 | 2 | 3.4 | 2.5 | 4 | undecided |
| PROPOSED | teutonic.priest | Priest | 110 | 8 | 10 | 5 | 0 | 25 | 5 | 1 | 3.7 | 9 | 2 | undecided |
| PROPOSED | teutonic.marshal | Marshal | 445 | 45 | 10 | 15 | -10 | 10 | 10 | 3 | 3.7 | 5.5 | 6 | undecided |
| PROPOSED | teutonic.master | Grand Master | 990 | 50 | 15 | 15 | -15 | 15 | 15 | 3 | 3.7 | 4 | 10 | undecided |
| PROPOSED | night.wraith | Wraith | 110 | 8 | -15 | 25 | 0 | 20 | 25 | 1 | 3.3 | 8 | 4 | undecided |
| PROPOSED | night.vele | Vėlė | 81 | 0 | -10 | 25 | 5 | 15 | 20 | 1 | 4.1 | 3.1 | 3 | undecided |
| PROPOSED | night.kaukas | Kaukas | 76 | 10 | 0 | 10 | 0 | 5 | 15 | 1 | 4.95 | 5 | 3 | undecided |
| PROPOSED | night.zaltys | Žaltys | 94 | 12 | 5 | -15 | 0 | 10 | 25 | 1 | 5.2 | 5 | 4 | undecided |
| PROPOSED | plague.sheet | The Sheet Keeper | 320 | 10 | -15 | 10 | 5 | 20 | 45 | 2 | 2.9 | 10 | 5 | undecided |
| PROPOSED | plague.grain | The Grain Widow | 290 | 15 | -10 | 5 | 0 | 15 | 40 | 2 | 2.9 | 10 | 5 | undecided |

### Attack parameters · PROPOSED

Damage is raw before mitigation. Columns for cooldown, wind-up and additional time values use seconds. Lock is the number of simulation ticks remaining when tracking stops for attacks that track. A dash in the last column means no additional field exists in the source attack.

| Status | Unit ID | Attack | Type | Raw | Period | Tell | Lock | Additional data |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | livonian.levy | Hatchet | physical | 10 | 2.4 | 0.55 | 24 | — |
| PROPOSED | livonian.spear | Thrust | physical | 14 | 3.2 | 0.8 | 23 | — |
| PROPOSED | livonian.bow | Bolt | physical | 12 | 4.7 | 1.1 | 23 | — |
| PROPOSED | livonian.shield | Bash | physical | 11 | 3.6 | 0.7 | 24 | frontReductionPct 60 |
| PROPOSED | livonian.knight | Sword cut | physical | 21 | 4.2 | 0.9 | 23 | — |
| PROPOSED | livonian.banner | Staff strike | physical | 13 | 5.2 | 1.25 | 27 | — |
| PROPOSED | livonian.priest | Rebuke | spirit | 11 | 6.4 | 1.6 | 23 | heal 10% of full health every 0.5 s for every wounded soldier within 4.5 tiles |
| PROPOSED | livonian.marshal | Mace | physical | 23 | 5.5 | 1.35 | 27 | — |
| PROPOSED | livonian.master | Sword sweep | physical | 28 | 6.2 | 1.8 | 27 | — |
| PROPOSED | teutonic.levy | Shortsword | physical | 11 | 2.7 | 0.55 | 24 | — |
| PROPOSED | teutonic.spear | Thrust | physical | 15 | 3.5 | 0.8 | 23 | — |
| PROPOSED | teutonic.bow | Bolt | physical | 14 | 5.1 | 1.1 | 23 | — |
| PROPOSED | teutonic.shield | Bash | physical | 12 | 3.9 | 0.7 | 24 | frontReductionPct 70 |
| PROPOSED | teutonic.knight | Sword cut | physical | 15 | 4.9 | 0.9 | 23 | secondRaw 12, delay 0.9 |
| PROPOSED | teutonic.banner | Staff strike | physical | 15 | 5.6 | 1.25 | 27 | — |
| PROPOSED | teutonic.priest | Rebuke | spirit | 13 | 7.2 | 1.6 | 23 | heal 6% of full health every 0.5 s for every wounded soldier within 6 tiles |
| PROPOSED | teutonic.marshal | Mace | physical | 25 | 5.9 | 1.35 | 27 | — |
| PROPOSED | teutonic.master | Sword sweep | physical | 30 | 6.7 | 1.8 | 27 | — |
| PROPOSED | night.wraith | Reach | spirit | 12 | 6 | 1 | 27 | echoRaw 7, echoType spirit, echoAt [1.1, 3.1], markSeconds 4 |
| PROPOSED | night.vele | Drifting hem | cold | 9 | 4.2 | 1.2 | 27 | slowPct 20, slowSeconds 2 |
| PROPOSED | night.kaukas | Bound | physical | 11 | 3.4 | 0.75 | 27 | slowPct 15, slowSeconds 1.5 |
| PROPOSED | night.zaltys | Lunge | physical | 14 | 4.1 | 0.85 | 27 | slowPct 25, slowSeconds 1.5 |
| PROPOSED | plague.sheet | Linen strip | poison | 10 | 6.5 | 1.55 | 27 | sickness True, patches 1, life 4 |
| PROPOSED | plague.grain | Seed patch | poison | 9 | 7.1 | 1.4 | 27 | sickness True, patches 3, life 5 |

| Status | Role | Visual or audio cue from field guide | Intended response |
|---|---|---|---|
| PROPOSED | Footman / Levy | The Livonian draws a hatchet back behind his head. The Teuton raises a shortsword in front of his face. | Leave through the widest gap before the circle closes. |
| PROPOSED | Spearman | He stops at spear length and gives ground when you come closer. The spear drops to hip height before the thrust. | Step across the point, then stay close. The shaft cannot turn once level. |
| PROPOSED | Crossbowman | He walks to open ground behind the others and stands. A winding click, then a short pale line locks onto the ground. | Move after the aim settles. Behind a trunk he must walk again before he can shoot. Hunt him first. |
| PROPOSED | Shield Bearer | A rim strikes earth. The bright edge shows the side he covers. | Get to his side, he turns slowly. Or stagger him, and the shield drops. |
| PROPOSED | Brother Knight | From a distance he levels his sword along a long lane, then runs it without steering. Close by he cuts. | Step out of the lane, best with a tree behind you. After the run he stands open and takes more damage. |
| PROPOSED | Standard Bearer | Soldiers near the cloth carry a small pennon. | Kill the standard first. Without it the others slow down and stagger again. |
| PROPOSED | Priest | He kneels and a pale circle opens around him. Every wounded soldier of his Order inside it is healed. | Hit him. Any blow breaks the prayer, and he cannot begin again at once. He does not run while he prays. |
| PROPOSED | Marshal | An iron mace rises, holds and points down a single lane. | Slip through the lane the order empties. Stagger cancels the command. |
| PROPOSED | Grand Master | A planted sword and an audible call announce the next order. | Break a flank during the order. The recovery after the sweep opens a stagger window. No endless summons. |
| PROPOSED | Wraith | The hood turns. A thin hollow ring closes around your last footfall. | Keep moving or interrupt the reach. The echoes cannot apply Nightmare themselves. |
| PROPOSED | Vėlė | She unfolds her arms. A pale seam of linen lifts out of the mud. | Cross at the gap or walk around the far end. She leaves at dawn. |
| PROPOSED | Kaukas | The sack twitches twice. A short crescent marks the landing. | Bait the jump away from your escape route. It returns to its sack and leaves your amber alone. |
| PROPOSED | Žaltys | Two yellow marks rise, then the coil tightens into a narrow S. | Leave its patch of ground to end pursuit. Passing wide lets you spare the guardian. |
| PROPOSED | The Sheet Keeper | Two ends of a burial sheet draw taut. Flies settle along a straight seam. | Go around the loose end or stagger her as the sheet rises. Lure a pursuing rank across it. |
| PROPOSED | The Grain Widow | A basket tips. Black seeds strike the ground in three loose clusters. | Wait for the first patch to fade, or interrupt her before the basket turns. |

| Status | Trial variation | Numbers | Action |
|---|---|---|---|
| PROPOSED | Ordinary levy | 76% raw multiplier. Up to 4 levy wind-ups at a time, one more every 3 minutes | From 9 tiles each footman heads for his own place around the hero, 2 tiles away. Together they close the circle. |
| PROPOSED | Marshal with a weapon | A marshal's own values: HP × 0.6 and blows × 0.6 on the first visit. Every further visit multiplies his health by 1.2 and his blows by 1.08 (APPROVED, 123, the numbers are not). With the stage scaling and nobody missed: about 270 HP at 0:20, 670 at 4:00, 1,950 at 7:40, 4,070 at 10:25 and 8,400 at 13:10. Pace 4.6. The marshals of 4:00 and 7:00 are the same man, unless he is already there. | Sword on his back and gold marker. Elite drops, and a choice of weapons or levels until every weapon is at its highest. |
| PROPOSED | Spear | 1.24× approach speed at 4–7 tiles. Holds at 3–3.9 tiles, steps back below 3 | The spear turns into the thrust lane. He keeps you at the point of it. |
| PROPOSED | Crossbow | Livonian pair at ±0.095 radians and 18 tiles/s. Teutonic single at 21.6 tiles/s. | Two lanes or one quick shot. Ground blocks bolts. Every half second he looks for a place 8–10 tiles away with a clear line, room around him, other soldiers in between and no second bow within 2 tiles. He shoots from there. Kept from it for 1.5 s, he shoots from where he is. Closer than 6 tiles he leaves. |
| PROPOSED | Shield | Front arc of about 68° to each side. Turns 100° per second. Takes 60% less from the front, Teutonic 70%. 1.55 tiles of shove, 2.3 Teutonic | Arrows and thrusts stop at the shield. Bees, waves, fire and hexes pass. Stagger or ice opens it. He strikes only where he faces, and turns to screen a nearby crossbowman. |
| PROPOSED | Knight | Charges from 5–10 tiles: 1.1 s warning along a lane, then 10 tiles at 15 tiles/s. Afterwards open for 1.5 s, taking 25% more damage. A wall or tree stuns him for 2 s | He cannot steer. Below 5 tiles he uses the sword as before, and then steps up to 1.9 tiles forward at 9 tiles/s. Teutonic knights have a second cut. |
| PROPOSED | Marshal | After his warning of 1.35 s he runs 4.2 tiles down his lane at 9 tiles/s, about half a second, and strikes whom he meets, 1.3 tiles ahead of him (`habits.lungePace`) | That one sees him coming is APPROVED (87), the numbers are not. Step out of the lane, also while he runs. The žaltys lunges in the same way. |
| PROPOSED | Banner | Radius 7. Soldiers of his own order inside it move 25% faster and take half the stagger | Keeps 5.5–7 tiles away while he has followers. Driven soldiers carry a small pennon. |
| PROPOSED | Priest | Circle of 4.5 tiles, Teutonic 6. It opens in 1 s, then heals twice a second, 10% of full health each time, Teutonic 6%. A marshal or master gets a tenth of that (`habits.prayerLeader`). That the healing must be felt is APPROVED (125), the numbers are not. A broken prayer cannot begin again for 4 s | He kneels as soon as a wounded soldier of his Order is inside, and stays there. Any hit by a weapon breaks the prayer, also stagger and ice. Burning, poison and bleeding do not. Two circles on one soldier do not add up. Without wounded soldiers he uses rebuke. |
| PROPOSED | Command | 10-tile command radius, 135 ticks of orders, 1.32× ordered movement | Banner, marshal or master can order allies on release. The master has a broad sweep and boss stun rules. |
| PROPOSED | Night spirits | 20:00–05:00, none new after 04:00. One at a time. In the long fight two in the first night and three in the second (85), in the short fights in place of the first patrol in the dark and every tenth after it | Small bosses: see [their numbers](#night-spirits-in-numbers--proposed). Soldiers’ reinforcements hold back for 9 s. Wraith echoes, vėlė hem, kaukas bound and žaltys lunge. At dawn a spirit leaves, and its gift is lost |
| PROPOSED | Plague visitors | 3% roll per fight. At most one visit, first eligible patrol from 45 s. | The Sheet Keeper lays a strip. The Grain Widow plants sequential patches. Sickness applies on contact. |

## 5 · Combat, skills and supports · PROPOSED

**Hit order.** Select a target, snapshot the cast origin and modifiers, resolve conversion and delivery, apply the packet to the enemy’s current defences, then process follow-up damage, control, status, death rewards and queued death effects. Each front tracks its victims. Cast-local flags constrain repeats, secondary discharge and death pulses. The [action scheduler](../MonoGame/Core/Oak/Actions.cs), [damage resolver](../MonoGame/Core/Oak/Damage.cs) and [loadout resolver](../MonoGame/Core/Oak/Build.cs) are preserved in full.

**Damage.** Physical defence multiplies by 100 / (100 + nonnegative armour). Other types multiply by 1 minus their resistance as a fraction, clamped to −25% through 60%. Multiply raw damage by power, weather, defence, remaining frontal guard, shock and curse modifiers. Round once to the nearest point, with halves up and a minimum of one for positive raw damage. Nonpositive raw damage deals zero. Incoming damage applies stage scaling, defensive traits and shields. A damaging contact opens a 0.7 s grace interval. The [528 packet fixtures](../MonoGame/Core/Oak/fixtures.json) isolate neutral hits. The 24 of Sutartinė follow its new damage (120), the others are the original ones.

**Targeting.** Melee favours a nearby visible enemy. A spear can follow the direction of movement. Bow and swarm prefer a mark. Eye and Omens favour high HP. Jar, fire and sweep seek clusters. The shared navigation field and local separation guide pursuit. A bright warning is committed to its direction. Stepping across it is often safer than retreating along it.

| Status | Condition | Trial value | Interaction |
|---|---|---|---|
| PROPOSED | Wet | 3 s base | Allows conduction. Wet and burn cancel each other in steam. |
| PROPOSED | Burn | 12 fire per second for 3 s | Refresh duration on reapplication. |
| PROPOSED | Poison | 4 per stack per second, 4 s base, five stacks | Stacks expire separately. Five slow movement. |
| PROPOSED | Bleed | 10 physical per second for 3 s | Double when moving before other adjustments. |
| PROPOSED | Impale | 30 physical per stored point, three base maximum | Another primary cast releases the stored damage. |
| PROPOSED | Mark | 4 s base, +50% bow hit | The bow consumes the mark. Masteries alter the result. |
| PROPOSED | Omen | 30 spirit, four-second opportunity | The next qualifying hit consumes the prediction. |
| PROPOSED | Shock | +10% incoming, 3 s base | Lightning applies the condition. |
| PROPOSED | Curse | +10% per stack, three stacks, 6 s base | Cursed deaths and song can trigger additional effects. |
| PROPOSED | Stagger | 100 threshold, 1.2 s normal stun | Starts decaying after a second. Bosses receive 2 s stun then 4 s immunity. |
| PROPOSED | Collision | 40 physical per mass and 60 stagger at terrain | Shoving bodies together can damage both. |
| PROPOSED | Nightmare | 4 s mark, echoes at 1.1 and 3.1 s | Positions sampled at 0 and 2 s, warning before impact. |
| PROPOSED | Slow | 25% cap, 2 s protection on expiry | Stronger values can replace weaker ones. Dash distance stays fixed. |
| PROPOSED | Sickness | 6 s, healing ×0.7, 1% maximum HP at 2, 4, 6 s | Sickness ticks leave at least one HP. |

### The weapons in numbers · PROPOSED

Taken from [balance.json](../MonoGame/Core/Oak/balance.json), where the damage, speed, reach, size, targets, stagger, pushes, durations and limits can be changed. The types are in [rules.json](../MonoGame/Core/Oak/rules.json), and they decide [which supports fit](#which-weapon-takes-which-support).

| Weapon | Types | Damage | Kind of damage | Every (s) | Per second, one enemy | Reach (tiles) | Hits | Stagger | Also |
|---|---|---|---|---|---|---|---|---|---|
| **Hammer Blow** | melee, area, impact | 120 | physical | 2 | 60 | 3 | All in a 100° arc | 45 | — |
| **Boat Pole Sweep** | melee, area, impact | 85 | physical | 1.6 | 53 | 3 | All in a 160° arc | 0 | Pushes 3 tiles |
| **Spear Thrust** | melee, impact, line, sharp | 95 | physical | 1.3 | 73 | 5 | Up to 3 in a line 1.4 wide | 35 | 1 impale: 30 more damage on the next hit |
| **Pitchfork** | melee, line, impact, sharp | 65 | physical | 1.1 | 59 | 3 | Up to 3 in a line 3.1 wide | 0 | Pushes the outer enemies 2 tiles. Double damage to pinned enemies |
| **Hunting Bow** | projectile, line, sharp | 90 | physical | 1.9 | 47 | 15 | 1 | 0 | 50% more damage to marked enemies |
| **Rain Jar** | projectile, area, zone | 35 | physical | 3.2 | 11 | 10 | All within 3 | 0 | Wets. Puddle for 4 s |
| **Angry Swarm** | minion, sharp | 20 | physical | 3 | 80 | 12 | 1 per bee | 0 | Poison. 3 bees for 4 s, one sting a second each, at most 6 alive |
| **Sutartinė** | wave, area | 48 | spirit | 3 | 26 | 6.5 | All the ring reaches | 0 | Answer after 1 s with 60% damage, from the hero's level 2. Crossing rings stun |
| **Wake Drum** | wave, area, impact | 45 | spirit | 3 | 24 | 6.5 | All the rings reach | 36 | Answer after 1 s with 60% damage, from the hero's level 1. Crossing rings stun |
| **Omens** | hex, area, lot | 58 | spirit | 2.7 | 21 | 10 | 3, the others within 3.8 | 0 | Marks and curses. The next hit within 4 s deals 30 more |
| **Evil Eye** | hex, gaze | 76 | spirit | 1.8 | 42 | 9 | 2, the other within 4 | 0 | Curses and poisons |
| **Aukuras** | zone, area, flame | 32 | fire | 4 | 40 | 10 | All within 3 | 0 | Burns. Fire for 5 s, one hit a second, at most 2 fires |

- *Per second, one enemy* is calculated: no armour, no upgrades, every blow lands. It leaves out poison, burning, impales, marks and Omens' extra 30. Sutartinė, drum: call and answer together. Bees and fire: everything one use can deal in its whole life.
- *Stagger*: at 100 a normal enemy is stunned for 1.2 s. Smaller values add up, but fade after a second without a hit.
- Arrows and jars fly 19.5 tiles a second, rings spread at 4.
- Area bonuses make the reach of hammer, pole, Sutartinė and drum longer, thrusts wider, and jar, fire and Omens larger.

### The levels of a weapon · PROPOSED

That weapons gain levels in a run, and that marshals bring them, is APPROVED (88). The five levels and all numbers are Claude's choice. They are under `weapons` in [balance.json](../MonoGame/Core/Oak/balance.json), the last level as `peak` of each weapon. A weapon added later needs only its own `peak`.

| Level | Every weapon gains |
|---|---|
| 2 | 12% more damage |
| 3 | 10% faster |
| 4 | Another 12% of its first damage |
| 5 | Its own last step, below |

| Weapon | Damage at levels 1, 2, 4 | Every (s) at level 1, from 3 | Level 5 |
|---|---|---|---|
| **Hammer Blow** | 120, 134, 149 | 2, 1.82 | Reaches 3.8 tiles instead of 3 |
| **Boat Pole Sweep** | 85, 95, 105 | 1.6, 1.45 | Pushes 4.5 tiles instead of 3. Not a larger sweep (67) |
| **Spear Thrust** | 95, 106, 118 | 1.3, 1.18 | Reaches 6 tiles instead of 5, through 5 enemies instead of 3 |
| **Pitchfork** | 65, 73, 81 | 1.1, 1 | Reaches 4 tiles instead of 3, takes 5 enemies instead of 3 |
| **Hunting Bow** | 90, 101, 112 | 1.9, 1.73 | 25 more damage and 30 stagger |
| **Rain Jar** | 35, 39, 43 | 3.2, 2.91 | Puddle of 3.6 tiles instead of 3, for 6 s instead of 4 |
| **Angry Swarm** | 20, 22, 25 | 3, 2.73 | Bees live 5.5 s instead of 4 |
| **Sutartinė** | 48, 54, 60 | 3, 2.73 | The ring reaches 7.5 tiles instead of 6.5 |
| **Wake Drum** | 45, 50, 56 | 3, 2.73 | The rings reach 7.5 tiles instead of 6.5 |
| **Omens** | 58, 65, 72 | 2.7, 2.45 | Sees 12 tiles instead of 10, marks 5 instead of 3 |
| **Evil Eye** | 76, 85, 94 | 1.8, 1.64 | Sees 11 tiles instead of 9, strikes 3 instead of 2 |
| **Aukuras** | 32, 36, 40 | 4, 3.64 | Fires burn 7 s instead of 5 |

- **The choice of three:** the first find offers three new weapons. With two or three weapons in hand it offers two new ones and a level for one the hero carries. With four it offers levels for up to three different weapons.
- **By calculation:** levels 2 to 4 together make a weapon 36% stronger against one enemy. Filling everything takes 19 finds, and at most 17 marshals fit into 15 minutes, so no marshal comes for nothing and not every weapon reaches level 5.
- Levels last for the run. Supports, upgrades and masteries count on top of them.
- Some supports and masteries set a limit that a last step cannot lift: *Staring Match* still strikes one enemy, and one of the pitchfork's masteries too. The longer reach still counts.

### The joined weapons · PROPOSED

Two weapons at level 5 can become a new one (103, 130). It lies among the cards of the next weapon the hero finds. Whoever takes another card sees it again at the find after that. The game never says beforehand which weapons belong together (138). It has no levels of its own and carries five supports. **All numbers are Claude's** and stand in [`evolutions.json`](../MonoGame/Core/Oak/evolutions.json).

| New weapon | From | Hit | Every | Also | Damage a second in a crowd | The two old ones | More | Against one commander |
|---|---|---|---|---|---:|---:|---:|---:|
| The Mead Barrel | Angry Swarm + Rain Jar | 420 physical | 4 s | mead 3 tiles wide to each side for 4 s, drunk 2 s longer, a blow of a drunk soldier 50 | 3294 | 494 | 6.7 times | 0.6 times |
| Morė | Pitchfork + Aukuras | 120 fire | 10 s | 120 twice a second for 3 s, 700 when she falls, lures within 8 tiles | 4976 | 1380 | 3.6 times | 0.3 times |
| The Cuckoo | Omens + Evil Eye | 250 spirit | 6 s | three calls 2 s apart, each reaches 4.5 tiles around her; the blow falls with the third, 250 for each notch and a quarter more for every further one (146) | 2150 | 385 | 5.6 times | 0.9 times |
| The Iron Wolf | Hammer Blow + Spear Thrust | 380 physical | 0.8 s | up to 4 near him; every 8 s a pack of five, 450 each; all go round obstacles (151) | 1941 | 1164 | 1.7 times | 2.6 times |
| The Palisade | Spear Thrust + Hunting Bow | 300 physical | 3.4 s | 340 more against a tree, 60 to those beside him, impaled 2.5 s | 1953 | 384 | 5.1 times | 0.5 times |
| The Black Ferry | Boat Pole Sweep + Rain Jar | 480 physical | 5 s | glides 22 tiles at 10 tiles a second (150), throws 4 tiles aside, slow water for 4 s | 1968 | 1211 | 1.6 times | 1.6 times |
| The Midsummer Wheel | Hammer Blow + Aukuras | 720 fire | about 4 s, when the last one has burned down | rolls 12 tiles (135) at 7 tiles a second, track 225 a second for 2.5 s, lying wheel 360 a second for 2.5 s while it burns to ash (139) | 3980 | 2080 | 1.9 times | 2.9 times |
| The Procession | Sutartinė + Wake Drum | 75 spirit | 0.83 s | each beat, up to eight drummers, one more every 5 steps | 1951 | 582 | 3.4 times | 1.6 times |
| Aitvaras | Angry Swarm + Aukuras | 400 fire | 5 s | 80% on the way back, everyone he passes burns 100 a second for 3 s (134) | 3297 | 1296 | 2.5 times | 0.8 times |
| Laumė’s Sash | Sutartinė + Evil Eye | 620 spirit | 4.5 s | brushes 230, snap 220 and more for each brushed | 1335 | 446 | 3.0 times | 1.4 times |
| The Fisher’s Net | Boat Pole Sweep + Hunting Bow | 200 physical | 6 s | 90 four times a second while dragged, 380 when it tears | 2376 | 1036 | 2.3 times | 1.3 times |
| Žemyna’s Plough | Pitchfork + Omens | 120 poison | 1 s | once a second in the roots, half pace, a root stays 4 s | 1831 | 507 | 3.6 times | 1.0 times |

- *Measured on 31 December 2026* in the rules without graphics: thirty soldiers round the hero, or one commander, no supports and no upgrades. Compared with both old weapons at level 5 together. *Against one commander* below 1 means that the two old weapons together were better there.
- Whoever Morė or the wheel sets alight burns 40 a second instead of 12, and 100 after Aitvaras. The wheel was measured without a dash into it, which makes it stronger. A dash can set it rolling again only for the first two thirds of its burning, before it breaks apart.
- Because the next wheel comes sooner now, each one hits less hard: 720 instead of 900. The blow of the slower Cuckoo went up from 220 to 250.
- Aitvaras no longer takes the four supports for a standing fire: *Guest Right*, *Carried Embers*, *Warm Hands* and *Fed Fire*.
- The plough's poison does 12 a second for each stack instead of 4.
- **What happens to the supports:** those that suit the new weapon stay. The others move to another weapon that they fit. Whoever has no place is exchanged for one of three others of the same level.
- **The wrong fourth weapon:** once in a run, before anything is joined and while no two weapons belong together, a marshal offers to trade one of the four for a missing partner at level 1.
- **Claude's guesses:** only one joining in a run. The place that becomes free can be filled with a new weapon.

### What each weapon does · PROPOSED

A hero starts with their own weapon. Each further one takes a slot and needs a weapon drop in a normal run. The older design's percentages remain in the full systems manuscript.

| Status | Weapon | ID | Starting facts | Action |
|---|---|---|---|---|
| PROPOSED | Hammer Blow | hammer | physical | Slam a 100° arc 3 tiles toward the nearest foe. Add 45 stagger. A collision, heavy blow or second skill can complete the stun. |
| PROPOSED | Boat Pole Sweep | sweep | physical, push, stun | Face the densest pack within 3 tiles. Sweep 160°, shove 3 tiles. A wall or body collision inflicts 40 physical per mass and 60 stagger. |
| PROPOSED | Spear Thrust | spear | physical, impale | Thrust 5 tiles through three enemies in your last movement direction. Add 35 stagger and one impale each. Aim at nearest if stationary. |
| PROPOSED | Pitchfork | fork | physical, push, stun | Jab a 3-tile line at the nearest enemy. The outer tines push one neighbour each by 2 tiles. The centre hit doubles against pinned foes. |
| PROPOSED | Hunting Bow | bow | physical | Shoot the closest marked foe within 15 tiles, otherwise the nearest. Consume a mark for 50% more damage. Stops at the first body. |
| PROPOSED | Rain Jar | jar | physical, wet | Throw at a group within 10 tiles. Shatter on impact, leaving a radius 3 puddle for 4 s. The splash wets before damage. |
| PROPOSED | Angry Swarm | swarm | physical, poison | Send three bees after the nearest marked foe, otherwise the nearest. Each stings once per second for 4 s and poisons. Six living bees per skill. |
| PROPOSED | Sutartinė | song | spirit, crossing | Travel at 4 tiles/s to 6.5 tiles before area modifiers. From the hero's level 2 the answer starts at the new position after 1 s. Crossing two voices staggers. |
| PROPOSED | Wake Drum | drum | spirit, crossing, stun | Two fronts a second apart can cross at the hero's level 1. Each adds 36 stagger before other effects. |
| PROPOSED | Omens | omen | spirit, curse, mark | Mark and curse the strongest foe within 10 tiles and two neighbours. Their next direct hit taken within 4 s deals 30 extra spirit damage once. |
| PROPOSED | Evil Eye | eye | spirit, curse, poison | Curse and poison the highest-health enemy within 9 tiles and the one nearest to it. If it dies cursed, pass one curse to two nearby foes once. |
| PROPOSED | Aukuras | altar | fire, burn | Set a fire under the nearest pack for 5 s. Radius 3, hit once per second and burn. Two fires maximum. Overlap refreshes burn. |

### Vaidilutė · PROPOSED

A front can hit a given foe once. Two different primary voices arriving within 18 ticks score a crossing, or 21 ticks with Near Harmony. The crossing interrupts a normal enemy for half a second before talent and link changes. A boss takes stagger instead. The player’s motion determines the two centres. No rhythm input is required.

The call uses full wave power, the answer 60% and returning or supporting fronts 50% of their own specified multiplier. Each front loses twelve percentage points per target after its first three, down to 20% from the tenth target on. That share also applies to the stagger of the drum, to the 50 damage of the seventh voice and to the bonus damage of a crossing (Darnumas and the crossing step of the tree). The stun of a crossing stays whole, but whoever was just stopped by song or drum, by a crossing or by their stagger, cannot be stopped by them again until two seconds after he is free (`steady`). He still takes the damage. That is APPROVED (92), the two seconds are not. Bosses and spirits keep their own rule of 4 s. Weaker waves are APPROVED (47), these numbers are not. They are in `trial.waves` of [balance.json](../MonoGame/Core/Oak/balance.json).

Voices 3 to 7 belong to Vaidilutė alone. Any other hero who finds Sutartinė gets the call, the answer and the crossing. One use of the song curses the same soldier once, however many fronts reach him, so three uses are needed for the burst of the seventh voice. At its highest level the song is now what it was at its first until playtest 08 (120). The following song labels originate in the early scene design. The trial effects describe the current implementation.

| Status | Level | Voice | Trial behaviour |
|---|---|---|---|
| PROPOSED | 1 | Pradžia | Call. |
| PROPOSED | 2 | Atgarsis | Answer after a second at the new position. |
| PROPOSED | 3 | Rauda | Song fronts apply a mark. |
| PROPOSED | 4 | Šauksmas | The first target on the call can lose a wind-up. |
| PROPOSED | 5 | Užkalbėjimas | Apply a curse on contact. |
| PROPOSED | 6 | Vėlių balsai | A first eligible cursed death can pulse for 45 spirit or 90 with the alternate mastery. |
| PROPOSED | 7 | Sutartinė | At three stacks deal 50 additional spirit to that target and clear the curse. |

### Krivis · PROPOSED

A real enemy death within four tiles of a ritual fire can award Auka once. A mastery changes elite and ordinary awards. The counter persists across rooms.

| Status | Auka threshold | Effect | Additional cost |
|---|---|---|---|
| PROPOSED | 10 | Heal 10 HP | None |
| PROPOSED | 25 | 200 lightning on a nearby target | None |
| PROPOSED | 50 | Up to two spirit hits of 120 | None |
| PROPOSED | 100 | Each altar deals a 64 fire packet in its area | None |
| PROPOSED | 200 | 500 fire in a nine-tile radius | 20% current HP, minimum one HP remaining |

### All support links · PROPOSED

Four active slots, five support slots per active, one copy per support across the character. A support asks for a kind of weapon, and no support fits every weapon (APPROVED, 55). One of the listed kinds is enough. "Projectile and sharp" asks for both at once. *Sharp* means it pierces the body: the spear, the pitchfork, arrows and stings. *Gaze* is a look (today Evil Eye), *lot* a prophecy (Omens), *flame* a standing fire (Aukuras). Unprefixed requirements apply to the host skill. A plus prefix means any valid source in the build. Exclusive groups apply on a single skill, except the element group: a build converts damage only once (APPROVED, 42). A weapon never brings both water and fire. Homing and Orbit exclude each other. Brood Comb is not offered where the number of bees is fixed at one or two. Red Thread needs a bow, bees or Homing. Vaidilutė’s song counts as a curse from level 5. Conversion changes physical eligibility. The resolver adds granted facts until no more can be established. A proposed move must keep every existing link legal. A draft can offer at most two supports alongside run traits or treatment. The compatibility CSV records the older planner’s neutral test and cannot predict every live keystone or character case.

#### The levels of a support · PROPOSED

That supports gain levels in a run is APPROVED (89). How, how many and all numbers are Claude's choice. They are in [balance.json](../MonoGame/Core/Oak/balance.json), as `climb` of each support and `supportLevels`.

- **How:** the card of a support you carry comes again in the choice after a level-up. Taking it raises that support by one. There are three levels. The number of levels is the length of `climb`.
- **What a level means:** the gift grows and the price stays the same. Each support has one number that grows. Eleven supports only work or do not work, such as a conversion. Their weapon deals 10% more damage at level 2 and 20% at level 3. With Heavy Impact the price itself falls.
- **How often:** of the two cards for supports, the first is always a new one while one fits. In half of the choices the second is a level. A support that has begun to grow comes back sooner than the others. When no new support fits, both can be levels.
- A support that is moved to another weapon keeps its level. At the ferryman the new support takes over the level of the old one.
- The effects in the lists below are those of level 1.

| Family | Support | What grows | x at levels 1, 2, 3 |
|---|---|---|---|
| Flight | **Split Shot** | Each of the two shots deals x%. | 55, 70, 85 |
| Flight | **Pierce** | Passes through x more bodies. | 3, 4, 6 |
| Flight | **Chain** | Bounces x times. | 2, 3, 4 |
| Flight | **Orbit** | Circles for x s. | 2, 2.75, 3.5 |
| Flight | **Homing** | This weapon deals x% more damage. | 0, 10, 20 |
| Flight | **Volley** | Each shot deals x%. | 60, 68, 76 |
| Flight | **Barbed Return** | Hits for x% on the way back. | 50, 65, 80 |
| Impact | **Aftershock** | The repeated blow has x% of the power. | 60, 70, 80 |
| Impact | **Heavy Impact** | The interval is only x% longer. | 25, 17, 10 |
| Impact | **Fracture** | This weapon deals x% more damage. | 0, 10, 20 |
| Impact | **Shrapnel** | Fires x shards. | 3, 4, 5 |
| Impact | **Echo** | The repeated shot has x% of the power. | 60, 75, 90 |
| Impact | **Battering Ram** | Pushes x extra tiles. | 3, 4, 5 |
| Impact | **Iron Tines** | This weapon deals x% more damage. | 0, 10, 20 |
| Storm | **Raincaller** | This weapon deals x% more damage. | 0, 10, 20 |
| Storm | **Perkūnas’ Favour** | This weapon deals x% more damage. | 0, 10, 20 |
| Storm | **Conduction** | Jumps to x targets. | 3, 4, 5 |
| Storm | **Overcharge** | This weapon deals x% more damage. | 0, 10, 20 |
| Storm | **Discharge** | The burst deals x%. | 150, 190, 230 |
| Storm | **Winter Debt** | This weapon deals x% more damage. | 0, 10, 20 |
| Storm | **Perkūnija** | The strike deals x%. | 100, 130, 160 |
| Chorus | **Aidas** | The returning front has x% of its first strength. | 100, 125, 150 |
| Chorus | **Darnumas** | The bonus of a crossing is x% of its first size. | 100, 125, 150 |
| Chorus | **Ilgesys** | Slows for x s. | 1, 1.5, 2 |
| Chorus | **Disonansas** | This weapon deals x% more damage. | 0, 10, 20 |
| Chorus | **Vėlių choras** | The shade has x% of its first strength. | 100, 125, 150 |
| Chorus | **Tyla** | Adds x% of the banked cast. | 160, 200, 240 |
| Chorus | **Buried Bell** | Releases x% of the stored power. | 140, 175, 210 |
| Hearth | **Open Ground** | x% more radius or reach. | 45, 55, 65 |
| Hearth | **Narrow Gate** | This weapon deals x% more damage. | 0, 10, 20 |
| Hearth | **Brood Comb** | x additional bees, and as many more may live. | 2, 3, 4 |
| Hearth | **Burning Wax** | The fire burst deals x%. | 60, 80, 100 |
| Hearth | **Living Tithe** | The spirit burst deals x%. | 80, 110, 140 |
| Hearth | **Inheritance** | The heir stings x% harder. | 50, 75, 100 |
| Hearth | **Walking Coals** | The patch burns for x s. | 2, 3, 4 |
| Hearth | **Guest Right** | The guest stops for x s. | 1.2, 1.6, 2 |
| Hearth | **Carried Embers** | Up to x small fires. | 4, 6, 8 |
| Hearth | **Warm Hands** | Blows do x% less damage. | 25, 30, 35 |
| Hearth | **Fed Fire** | Deaths keep the fire burning up to x s longer. | 3, 4.5, 6 |
| Debt | **Blood Price** | Gains x% hit damage when paid. | 40, 55, 70 |
| Debt | **Serration** | Bleeding lasts x s. | 3, 4, 5 |
| Debt | **Black Honey** | Applies x poison stacks per hit. | 2, 3, 4 |
| Debt | **Last Word** | The spirit pulse deals x%. | 70, 90, 110 |
| Debt | **Red Thread** | Marks the first x targets. | 2, 3, 4 |
| Debt | **Staring Match** | This weapon deals x% more damage. | 0, 10, 20 |
| Debt | **Bad News Travels** | This weapon deals x% more damage. | 0, 10, 20 |
| Debt | **Flint** | A critical deals x%. | 150, 185, 220 |
| Debt | **Hasty Hands** | The interval is x% shorter. | 30, 35, 40 |

#### Which weapon takes which support

The list belongs to each weapon, and every offer names the weapon it is for (APPROVED, 55). Which support is on which list is Claude's PROPOSED choice. *Later* means that the build must first bring what the support needs: a stun, broken armour, lightning, a curse, or a weapon that uses marks. The tree can open more: Wrong Choir gives the wave supports to impact weapons, The Wrong Rod the projectile supports to a swarm, Last Rites the impact supports to a swarm.

| Weapon | In all | Can come at once | Can come later |
|---|---|---|---|
| **Hammer Blow** | 19 | Aftershock, Heavy Impact, Battering Ram, Raincaller, Perkūnas’ Favour, Winter Debt, Open Ground, Narrow Gate, Walking Coals, Blood Price, Flint, Hasty Hands | Fracture, Shrapnel, Echo, Conduction, Overcharge, Discharge, Buried Bell |
| **Boat Pole Sweep** | 19 | Aftershock, Heavy Impact, Fracture, Battering Ram, Raincaller, Perkūnas’ Favour, Winter Debt, Open Ground, Narrow Gate, Walking Coals, Blood Price, Flint, Hasty Hands | Shrapnel, Echo, Conduction, Overcharge, Discharge, Buried Bell |
| **Spear Thrust** | 19 | Aftershock, Heavy Impact, Battering Ram, Iron Tines, Raincaller, Perkūnas’ Favour, Winter Debt, Walking Coals, Blood Price, Serration, Flint, Hasty Hands | Fracture, Shrapnel, Echo, Conduction, Overcharge, Discharge, Buried Bell |
| **Pitchfork** | 19 | Aftershock, Heavy Impact, Fracture, Battering Ram, Iron Tines, Raincaller, Perkūnas’ Favour, Winter Debt, Walking Coals, Blood Price, Serration, Flint, Hasty Hands | Shrapnel, Echo, Conduction, Overcharge, Discharge, Buried Bell |
| **Hunting Bow** | 19 | Split Shot, Pierce, Chain, Orbit, Homing, Volley, Barbed Return, Iron Tines, Perkūnas’ Favour, Winter Debt, Blood Price, Serration, Red Thread, Flint, Hasty Hands | Echo, Conduction, Overcharge, Discharge |
| **Rain Jar** | 18 | Split Shot, Homing, Volley, Perkūnas’ Favour, Winter Debt, Ilgesys, Tyla, Open Ground, Narrow Gate, Blood Price, Flint, Hasty Hands | Echo, Conduction, Overcharge, Discharge, Last Word, Red Thread |
| **Angry Swarm** | 12 | Homing, Perkūnas’ Favour, Winter Debt, Brood Comb, Burning Wax, Living Tithe, Black Honey, Hasty Hands | Conduction, Overcharge, Discharge, Inheritance |
| **Sutartinė** | 12 | Raincaller, Perkūnija, Aidas, Darnumas, Ilgesys, Disonansas, Vėlių choras, Tyla, Open Ground, Narrow Gate | Last Word, Red Thread |
| **Wake Drum** | 18 | Aftershock, Heavy Impact, Fracture, Raincaller, Perkūnija, Aidas, Darnumas, Ilgesys, Disonansas, Vėlių choras, Tyla, Open Ground, Narrow Gate | Shrapnel, Echo, Buried Bell, Last Word, Red Thread |
| **Omens** | 10 | Ilgesys, Tyla, Open Ground, Narrow Gate, Blood Price, Black Honey, Last Word, Bad News Travels, Hasty Hands | Red Thread |
| **Evil Eye** | 8 | Ilgesys, Tyla, Blood Price, Black Honey, Last Word, Staring Match, Hasty Hands | Red Thread |
| **Aukuras** | 11 | Ilgesys, Tyla, Open Ground, Narrow Gate, Walking Coals, Guest Right, Carried Embers, Warm Hands, Fed Fire, Blood Price | Last Word |

#### Flight · PROPOSED

| Status | Support | ID | Fits | Requires | Grants | Exclusive group | Effect | Cost or tradeoff |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | Split Shot | split | projectile | — | — | path | Split on the first hit into two 55% shots at fresh targets. | 20% less damage. The original shot ends there. |
| PROPOSED | Pierce | pierce | projectile and sharp | — | — | path | Pass through three more bodies. | 15% less damage, and 15% less again per body crossed. |
| PROPOSED | Chain | chain | projectile and sharp | — | — | path | Bounce twice to new foes within 5 tiles. | 20% less damage. Each jump retains 70% of the previous hit. |
| PROPOSED | Orbit | orbit | projectile and sharp | — | — | path | Circle the caster at radius 3 for 2 s, hitting each target once. | Lose straight flight. |
| PROPOSED | Homing | homing | projectile, minion | — | — | — | Seek marked enemies first and bend toward them each tick. | 20% slower flight or pursuit. |
| PROPOSED | Volley | volley | projectile | — | — | — | Launch two extra shots at ±18°. One direct hit per target per volley. | Each shot deals 60%. |
| PROPOSED | Barbed Return | return | projectile and sharp | — | — | path | Retrace flight once after expiry. Return hits for 50% and pins for 1 s. | Outward shots deal 15% less. |

#### Impact · PROPOSED

| Status | Support | ID | Fits | Requires | Grants | Exclusive group | Effect | Cost or tradeoff |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | Aftershock | after | impact | — | aftershock | — | Repeat the footprint at its original location after 0.6 s for 60% damage and stagger. | 10% longer interval. |
| PROPOSED | Heavy Impact | heavy | impact | — | stun | — | Add 60 stagger to the initial blow. Reaching 100 stuns immediately. | 25% longer interval. |
| PROPOSED | Fracture | fracture | impact | +stun | break | — | Against a stunned target, remove its remaining armour after damage. A positive-to-zero change counts once. | 10% less hit damage. |
| PROPOSED | Shrapnel | shards | impact | break | fragment | — | On breaking armour fire three physical shards at nearby foes, each at 35% power. | Lose 15% direct damage. |
| PROPOSED | Echo | echo | impact, projectile | fragment | — | — | Repeat each secondary projectile once after 0.25 s at 60% of its power. | Original fragments deal 15% less. |
| PROPOSED | Battering Ram | ram | melee | — | push, stun | — | Push 3 extra tiles. Body and wall impacts add 60 stagger and 40 physical per mass once. | 20% less direct damage. |
| PROPOSED | Iron Tines | skewer | melee and sharp, projectile and sharp | physical | impale | — | Lodge an extra impale on hit. The next other direct hit rips it free. | 10% less direct damage. |

#### Storm · PROPOSED

| Status | Support | ID | Fits | Requires | Grants | Exclusive group | Effect | Cost or tradeoff |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | Raincaller | rain | wave, impact | — | wet | — | Rain falls on the target. Everyone in the footprint is wet before the hit. It leaves no puddle. | 15% less hit damage. |
| PROPOSED | Perkūnas’ Favour | bolt | melee, projectile, minion | physical | lightning, shock | element | Convert all base physical damage to lightning. Lightning hits shock. | Lose physical-only effects. |
| PROPOSED | Conduction | conduct | melee, projectile, minion | lightning, +wet | — | — | On first wet hit per cast, jump to up to three other wet targets within 5 tiles of the last. Each arc hits for 45% and shocks. | 15% less hit damage. |
| PROPOSED | Overcharge | charge | melee, projectile, minion | lightning | charge | — | On shocking grant one charge per target per cast, up to three. Includes arcs. | Shock expires 1 s sooner. |
| PROPOSED | Discharge | release | melee, projectile, minion | charge | — | — | At three charges consume them and burst for 150% lightning in radius 3. Cannot charge. | 10% longer interval. |
| PROPOSED | Winter Debt | frost | melee, projectile, minion | physical | cold | element | Convert base physical to cold. Freeze wet infantry for 1 s. | Lose physical-only effects. |
| PROPOSED | Perkūnija | thunder | wave | — | shock | — | Every third primary front calls one 100% lightning strike on the first enemy hit. It shocks. | Each front deals 15% less. |

#### Chorus · PROPOSED

| Status | Support | ID | Fits | Requires | Grants | Exclusive group | Effect | Cost or tradeoff |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | Aidas | aidas | wave | — | — | — | Return the first front at half power. May mark again. Return cannot cross. | Outgoing call deals 20% less. |
| PROPOSED | Darnumas | darna | wave | crossing | — | — | A crossing refunds both damage penalties as bonus damage and adds one full hit. | Unpaired hits deal 20% less. The bonus fades in a crowd, like the front. |
| PROPOSED | Ilgesys | slow | wave, hex, zone | — | — | — | Slow those hit by 30% for 1 s. | Lose 2 tiles of reach or 25% zone radius. |
| PROPOSED | Disonansas | confuse | wave | crossing | — | — | A crossing turns the next infantry attack against a neighbour within 2 s. | Replaces the normal crossing stagger. |
| PROPOSED | Vėlių choras | choir | wave | — | — | — | A stationary shade repeats the call from the previous origin at 45% power. One shade. No extra crossing. | First cast leaves only the anchor. |
| PROPOSED | Tyla | silence | wave, hex, zone | — | — | — | Bank every third primary cast. Add 160% of it to the next primary hit per target. | The banked cast deals no damage and is lost at scene end. |
| PROPOSED | Buried Bell | toll | impact | aftershock, +crossing | — | — | Hold one aftershock. The next crossing anywhere releases it under that enemy at 140% of stored power. | Expires after 4 s. A new deposit replaces the old one. |

#### Hearth · PROPOSED

| Status | Support | ID | Fits | Requires | Grants | Exclusive group | Effect | Cost or tradeoff |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | Open Ground | widen | area | — | — | width | Gain 45% radius or arc reach. | 25% less damage. |
| PROPOSED | Narrow Gate | focus | area | — | — | width | Gain 50% hit damage. | 35% smaller radius or reach. |
| PROPOSED | Brood Comb | hive | minion | — | — | — | Two additional bees per cast. Raise the skill cap by two. | Each sting deals 20% less. |
| PROPOSED | Burning Wax | wax | minion | — | burn | — | Stings burn. Each bee leaves one 60% fire burst on expiry or sacrifice. | Bees live 1 s less. |
| PROPOSED | Living Tithe | tithe | minion | — | sacrifice | — | Every 2 s consume the oldest bee for an 80% spirit burst at its position. | Costs one real bee. No amber or offering. |
| PROPOSED | Inheritance | heir | minion | +curse | — | — | On cursed enemy death, redirect the nearest bee to its killer’s next target with +2 s life and 50% extra sting damage. | Each bee can inherit once. Base life falls by 1 s. |
| PROPOSED | Walking Coals | coals | zone, melee | — | burn | — | Ignite an enemy on the first hit and leave a radius 2 fire patch for 2 s, once per cast. | Fire patches deal 25% per second. Direct hits lose 15%. |
| PROPOSED | Guest Right | guest | flame | — | — | — | The first footman, spearman or other ordinary soldier who steps into the fire from outside stops there for 1.2 s. Once per fire. | The fire burns 1 s less. |
| PROPOSED | Carried Embers | embers | flame | — | — | — | A burning enemy who dies outside the fire leaves a small one where he falls, for 3 s. Up to four per fire. | The large fire burns a third less long. |
| PROPOSED | Warm Hands | warm | flame | — | — | — | While you stand in your own fire, every blow against you does 25% less damage. | 15% less hit damage. |
| PROPOSED | Fed Fire | fed | flame | — | — | — | Every enemy who dies in the fire keeps it burning 0.5 s longer, up to 3 s. | 20% less hit damage. |

#### Debt · PROPOSED

| Status | Support | ID | Fits | Requires | Grants | Exclusive group | Effect | Cost or tradeoff |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | Blood Price | blood | melee, projectile, hex, zone | — | — | — | Gain 40% hit damage when paid. | Spend 3% maximum HP on cast. It never takes you below a third of your health, and gives no bonus there. |
| PROPOSED | Serration | bleed | melee and sharp, projectile and sharp | physical | bleed | — | Apply bleed. A moving victim takes twice its normal bleed damage. | 15% less hit damage. |
| PROPOSED | Black Honey | plague | hex, minion | — | poison | — | Apply two poison stacks per hit. At five stacks slow by 40%. | 20% less direct damage. |
| PROPOSED | Last Word | wake | wave, hex, zone | +curse | — | — | On killing a cursed foe, deal a 70% spirit pulse around the corpse once per cast. | 10% less direct damage. |
| PROPOSED | Red Thread | mark | wave, projectile, hex | +seeks | mark | — | Mark the first two targets per primary cast. The bow hits marked foes 50% harder, bees and Homing seek them. | 10% less hit damage. |
| PROPOSED | Staring Match | stare | gaze | — | — | — | The first attack a cursed enemy aims at you stops following you at once. Step aside. Felt with bows and spears, hardly with footmen. | The Eye curses only one enemy. |
| PROPOSED | Bad News Travels | news | lot | — | — | — | If the enemy dies before his omen comes true, it moves on to the nearest one. It moves only once. | The omen itself does a third less damage. |
| PROPOSED | Flint | crit | melee, projectile | — | fragment | — | Every fourth primary cast that connects is a critical for 150% and fires two 30% physical shards from its first target. | Other casts deal 10% less. |
| PROPOSED | Hasty Hands | haste | projectile, melee, hex, minion | — | — | — | Shorten the interval by 30%. | 25% less hit damage. Summon caps still apply. |

### Eight playable examples · PROPOSED

The example loadouts use the listed character, mastery, patron, node IDs and sockets. They demonstrate interactions. They do not promise any particular draft or drop order.

#### The bailiff’s hailstorm · PROPOSED

Herkus the Smith · Forgemaster · Perkūnas · 17 steps: 62, 63, 10, 11, 12, 13, 15, 16, 17, 14, 18 and 6 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Hammer Blow | Heavy Impact, Fracture, Shrapnel, Echo, Aftershock |
| PROPOSED | Hunting Bow | Pierce, Red Thread |

First stun an armoured man. Breaking mail fires four shards with Forgemaster. Penny Mint adds two more on first contact. Echo repeats each once. The hammer’s delayed footprint catches his friends. Unarmoured enemies pay no dividends. Let the bow handle runners.

#### A spoonful of thunder · PROPOSED

Herkus the Smith · Ironclad · No patron · 20 steps: 66, 67, 30, 31, 32, 33, 35, 36, 37, 39, 34, 38, 40, 41 and 6 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Hammer Blow | Raincaller, Perkūnas’ Favour, Conduction, Overcharge, Discharge |
| PROPOSED | Rain Jar | Open Ground |
| PROPOSED | Angry Swarm | Chain |

Make rain fall before the hammer lands. The same hit shocks, chains across the puddle and banks charge. Repeated casts burst on three. The first target can burst on cast two thanks to Tall Pine. Dry leaps cost health. No neighbours means no jumps.

#### A very heavy lullaby · PROPOSED

Vaidilutė · The Weaver · Žemyna · 22 steps: 60, 61, 00, 05, 06, 07, 09, 08, 63, 10, 11, 12, 13, 14 and 8 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Sutartinė | Darnumas, Aidas |
| PROPOSED | Hammer Blow | Aftershock, Buried Bell, Heavy Impact |
| PROPOSED | Hunting Bow | Red Thread |

Leave a hammer blow in the earth. Move six tiles between call and answer. A crossing releases the stored blow under the soldier and roots his neighbours. Miss the crossing and the next hammer overwrites the deposit.

#### Beekeeping in a thunderstorm · PROPOSED

Beekeeper Birutė · The Smoker · Perkūnas · 25 steps: 64, 65, 20, 25, 26, 27, 29, 28, 66, 67, 30, 31, 35, 36, 37, 38 and 9 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Angry Swarm | Perkūnas’ Favour, Conduction, Overcharge, Discharge, Chain |
| PROPOSED | Rain Jar | Open Ground |
| PROPOSED | Evil Eye | Last Word |

The Wrong Rod makes two bees into projectile carriers. A sting bounces twice. A separate set of arcs walks the wet pack. Each victim gains at most one charge per colony cast. Two living bees, no third. The hive is very well insured. You are not.

#### Mass for the very small · PROPOSED

Krivis · The Keeper · Giltinė · 29 steps: 63, 10, 11, 12, 13, 68, 69, 40, 45, 46, 47, 49, 48, 50, 51 and 14 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Aukuras | Narrow Gate |
| PROPOSED | Angry Swarm | Living Tithe, Burning Wax, Aftershock, Heavy Impact, Fracture |
| PROPOSED | Evil Eye | Black Honey |

Last Rites turns a lost bee into a hammer. It can stun, break armour and leave an aftershock. The altar counts real victims only. A shortage of bees interrupts the minute of silence.

#### The unpaid ferryman · PROPOSED

Ferryman Skirgaila · Pilot · Žemyna · 20 steps: 62, 10, 11, 12, 13, 15, 16, 19, 65, 20, 21, 22, 23, 24 and 6 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Boat Pole Sweep | Battering Ram, Heavy Impact, Fracture, Shrapnel, Echo |
| PROPOSED | Rain Jar | Open Ground |
| PROPOSED | Wake Drum | Ilgesys |

Drive two levies into a bank. Their borrowed mass makes the collision hurt. Fracture checks for stun as each sweep lands. Breaking mail throws splinters. Half push range makes open fields an expensive mistake.

#### A choir of farm tools · PROPOSED

Butautas of the Village · Field Hand · No patron · 27 steps: 60, 61, 00, 01, 02, 03, 05, 06, 09, 04, 62, 63, 10, 11, 15, 16, 17, 18 and 9 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Pitchfork | Darnumas, Aidas, Heavy Impact |
| PROPOSED | Evil Eye | Last Word |
| PROPOSED | Wake Drum | — |

The drum wakes the Wrong Choir, and the fork gives an answering pair every second jab. Each jab also sheds shards. Leaving one active slot empty lengthens the tines. Crowds are your orchestra. A lone archer is not.

#### The parish apiary · PROPOSED

Ragana · The Aunt · Velnias · 27 steps: 68, 69, 40, 41, 42, 43, 45, 46, 49, 44, 70, 71, 50, 51, 55, 56, 57, 58 and 9 small ones.

| Status | Host | Socket order |
|---|---|---|
| PROPOSED | Evil Eye | Black Honey, Last Word |
| PROPOSED | Angry Swarm | Burning Wax, Inheritance |
| PROPOSED | Hunting Bow | Serration, Blood Price |

Arrows spend bees. Hot wax bursts, poison spreads, and every third genuine poisoned death hatches two replacements. Enemies fund the next volley. A boss with no attendants makes you pay in blood.

## 6 · Economy, rewards and growth

**APPROVED** · Keep amber and XP separate and give large enemies weapon drops. Use upgrades and supports for power growth. Let exploration pay off through breakable objects.

**PROPOSED** · The current trial starts a fresh profile with one starter and no permanent upgrades. Pickups wait ten ticks before attraction. Acorns grant experience on collection. The next level checks after the fight update. A draft freezes the clock. Earlier simulations applied a different economy and are preserved for comparison.

| Status | Resource or action | Amount or cost | When it applies |
|---|---|---|---|
| PROPOSED | Acorn XP | Per-enemy amount in unit table | Collected by proximity or the rake. Spend the current threshold and retain excess. |
| PROPOSED | Next level | 7 × 1.35^(current level − 1) XP, rounded | Exponential growth is APPROVED (35), steeper than in playtest 04 too (57), the numbers are not. 7, 9, 13, 17, 23, 31, 42, 57, 77, 104, 141, 190 and so on. Level 20 to 21 costs 2096. In playtest 04 it was 8 and 1.25. Each level restores 2 HP. |
| PROPOSED | Amber | 2 from an elite, otherwise 1 from every 25th soldier on average (`trial.amberOneIn`) | Heavy Purse adds 4 for an eligible marked elite. Collect to spend. What is left after the run is kept (APPROVED, 49). |
| PROPOSED | Draft | One of three options, also a level for a support that is carried ([levels](#the-levels-of-a-support--proposed)) | Links are fitted automatically to the named weapon. A card says which other supports it rules out (APPROVED, 58). Upgrades for the hero last through the road. |
| PROPOSED | Redraw | First free per fight. Then 5 amber, and twice as much for each further one in the same choice: 5, 10, 20 | The draw is refused if the purse is too light. |
| PROPOSED | Weapon | No amber price. Walk within 1.6 tiles. | Opens a choice of three random weapons the hero does not hold (three is APPROVED, 37). With two or three weapons in hand one of the three cards is a level for a carried weapon, with four all are ([levels](#the-levels-of-a-weapon--proposed)). One must be taken, without redraw. Leave the drop on the ground to refuse. When nothing is left to improve, a leftover drop gives 5 amber. |
| PROPOSED | Marshal with a weapon | First at 20 s, then 55 s after he last came, but never while he is still alive (`trial.marshal`) | That he is a strong unit who returns stronger is APPROVED (59), the numbers are not. He drops one choice of weapons or levels until every weapon is at its highest (88). With four weapons he also leaves 5 amber and 1 more for each time he has come, as before. |
| PROPOSED | Rest | 30% maximum HP | End an intermediate road fight and continue. |
| PROPOSED | Linen dressing | One reward choice for 15 HP | Conditional after the first room, once per fight, at up to 65% HP, eligible even levels 14–28. |
| PROPOSED | Profile | All amber left at the end of a run | Also after a lost or abandoned run. Closing the game during a run loses it. Build trials bring none. |
| PROPOSED | Grove | Lasting experience, not amber: 65 × (number of the point)^1.68, rounded to 50. That is 50, 200, 400, 650 and so on. One tree for all heroes | Paying with lasting experience is APPROVED (105), the prices are not. Up to 40 steps and two keystones, with a third after a survived run. Amber left after a run pays for the skill smithy. |
| PROPOSED | Mastery | Requires one point earned for the grove | Choose one of three per hero or none. No separate spend in the test. |
| PROPOSED | Death | Run progression lost | A chosen rescue can intervene. Earned grove progress and profile choices persist locally. |

### Caches · PROPOSED

Ten candidate sites are sampled around each of seven landmarks. Nearby or overlapping placements are skipped. The game shuffles the following bag of 16 separately at each landmark and takes ten. The entries are in `trial.boxes.prizes`. Break a pot, crate or barrel by moving within 1.24 tiles with sight, or two tiles while dashing. Rewards are hidden until the object breaks.

**On trial (PROPOSED):** every 8 s a new object appears out of sight, if fewer than six stand within 35 tiles. Its content is drawn from the same bag. `trial.boxes` in [balance.json](../MonoGame/Core/Oak/balance.json) holds the numbers, and 0 seconds switches it off. Before, a broken object never came back. The text about what was inside stays 4.33 s instead of 2.17 s (APPROVED, 142).

| Status | Contents | Entries per bag | Effect |
|---|---|---|---|
| PROPOSED | Amber | 5 | 5 amber. |
| PROPOSED | Rye bread | 3 | 18 HP before sickness, waits on the ground while health is full. |
| PROPOSED | Acorns | 3 | 4 XP. |
| PROPOSED | Empty | 3 | A frustrated shout sends an expanding ripple. Interrupt and daze visible foes for 132 ticks, bosses for 36. |
| PROPOSED | Velnias’s rake | 2, which is 12.5%. A rare find of 10 to 15% is APPROVED (124) | The spinning rake calls all acorns for 6 s. On the screen they start at 2 tiles a second and gain speed up to 16, so one can watch them come (APPROVED, 56, the numbers are not). Those out of sight hurry to the edge first. |

### Upgrades for the hero · PROPOSED

That a run offers general upgrades beside the supports is APPROVED (64). Which ones, and their numbers, are Claude's choice. They are in `trial.training` of [balance.json](../MonoGame/Core/Oak/balance.json). They belong to the hero and not to a weapon, so the rule that supports ask for a kind of weapon (55) does not touch them. Each level offers one of them beside two supports, or more when fewer supports fit. They last for the whole run and add to the same values from the tree.

| Status | Upgrade | Gives | One rank | Ranks | New in playtest 05 |
|---|---|---|---|---|---|
| PROPOSED | Hone the edge | Damage | +6% base damage for all weapons. | None | No |
| PROPOSED | Quick hands | Attack speed | +8% attack speed for every weapon. | 3 | No |
| PROPOSED | Long reach | Area of effect | +8% area radius and thrust width. | 3 | No |
| PROPOSED | Keen eye | Critical hits | 5% of your direct hits strike for double damage. | 3 | Yes |
| PROPOSED | Oak marrow | Maximum health | Gain 10 maximum health and restore 10 HP. | None | No |
| PROPOSED | Linden honey | Healing over time | Restore 10 HP a minute, a little at a time. Not while you are sick. | 3 | Yes |
| PROPOSED | Blood tithe | Lifesteal. 1.5 HP per second, from the second rank 2 | +0.5% lifesteal on direct hits of any type. Overkill and lingering effects give nothing. | 2 | No |
| PROPOSED | Juniper smoke | Protection | Every blow against you does 4% less damage. | 3 | Yes |
| PROPOSED | Sure footing | Movement speed | +5% walking speed. Dashes travel the usual distance. | 3 | No |
| PROPOSED | Light heels | Dash | Your dash is ready 0.5 seconds sooner. | 3 | Yes |
| PROPOSED | Elders’ tales | Experience gain | +10% experience from every acorn. | 3 | Yes |
| PROPOSED | Amber fisher | Amber gain | +10% amber from everything you pick up. | 3 | Yes |
| PROPOSED | Gleaner | Pickup range | +1.2 tiles of pickup reach. Draw in acorns, food and amber. | 3 | No |

Extra experience and amber below one whole point are kept for the next find. A double hit is only possible on direct hits, not on burning, poison or fragments. Healing over time pauses during Sickness.

### Lifesteal · PROPOSED

Every rank grants 0.5% of actual primary damage taken by the victim, irrespective of type. Mitigation and remaining HP matter. With one rank, 200 qualifying damage returns one HP. Each level of the skill smithy adds 0.1%, so five are worth one rank. The lasting tree gives none, but some prepared builds bring ranks. Direct primary hits, including stings, share the same pool. An altar grants credit only on its first primary hit per target per cast. Damage-over-time ticks, secondary effects, repeated altar damage and overkill grant no credit. Sickness reduces credit by 30%.

Fractions accumulate until a whole HP is available. The limit across the entire character is one HP every 40 simulation ticks up to 0.5%, and two in any rolling 60 above it. In a crowd a single rank would otherwise come close to the whole limit. Hitting full HP, reaching the cap or starting the next room clears excess credit. Hits at full health or at the cap cannot bank a future heal. The pause screen displays the rate and total recovery. The type split remains **UNDECIDED**.

### Patron choice · PROPOSED

The current menu offers one bargain or no patron. The text below describes the trial mechanics, including differences from the planner.

| Status | Choice | Benefit | Cost or restriction |
|---|---|---|---|
| PROPOSED | No patron | No bargain | No patron effect. |
| PROPOSED | Perkūnas | Every 50 primary hits calls 200 lightning around the victim. | Secondary hits do not advance the count. |
| PROPOSED | Velnias | Two early draft choices in a regular run. | Moving a support out of the second or third position on the starter costs 5 maximum HP. Refuse when this would leave less than 25. |
| PROPOSED | Žemyna | The first three successful crossing pairs per fight can root nearby foes for 2 s. | Eating the bread before spending a morsel restores 30% maximum HP once and forfeits roots. |
| PROPOSED | Giltinė | Once per run, survive lethal damage at 1 HP and kill a nearby marked elite within 30 s to heal 40% of maximum. Immediate healing if none qualifies. | Missing the deadline ends the run. |

### The connected grove · APPROVED, numbers PROPOSED

One web of 150 steps on one screen, in the shape that ChatGPT drew (104). All heroes share one tree, and nothing in it depends on a hero (45) or on one weapon (46). **Every step and its number stands in [T-006](../design/ideas/T-006-all-150-steps.md)** (approved, 109), and there is [a map to try](../design/ideas/T-006/tree.html). The game reads `tree.json`, which `Tools/tree.py` writes from the same list. This section describes all three parts of the [order of work](../design/ideas/T-006/order.md). Both are programmed and checked. Nobody has played them.

- **Regions:** River, Forge, Song, Graves, Hive and Storm, each with a gate on the rim. The player begins at one gate. Another can be chosen while no step is learned.
- **Learning:** a step can be learned when it touches a learned step or the gate. Choosing a distant step learns the shortest road to it. A step can be given back when nothing else hangs on it, and its point is free again.
- **Road steps** give 2% damage, attack speed or area. The player chooses on each, and may change it at any time.
- **Keystones** stand in pairs, and only one of the two can be learned (97). One is open from the start. The other opens for good when its large enemy is felled for the first time, even if that run is lost (99, 102):

| Status | Region | Open from the start | Locked | Opens when this enemy falls |
|---|---|---|---|---|
| PROPOSED | River | Inland Sea | Everyone Aboard | A Žaltys, the snake of the night |
| PROPOSED | Forge | All Nails | Penny Mint | The Teutonic Grand Master |
| PROPOSED | Song | Wrong Choir | On One Beat | A Vėlė, the shade of the night |
| PROPOSED | Graves | Open Graves | The Last Candle | The Wraith |
| PROPOSED | Hive | Every Man a Hive | The Wrong Rod | A Kaukas, the spirit of the house |
| PROPOSED | Storm | Restless | Firm Footing | The Marshal of the Livonian Order |

- **At most 40 steps and two keystones.** A third needs 25 earned points and a survived run: the 15-minute fight or all four fights of the road.
- **All 150 steps have their effect in the code (160).** The last 52 came with playtest 11 and have not been played.
- **A call** works once in a run: before the marshal's cards open, the hero may ask for one kind of weapon, and one card is such a weapon. **One for Each** works once in a run too: after two levels gained with a fitting pair, the next weapon level for one of the two counts for both.
- **Steps with a condition**, such as *First Blood*, add up when several apply to the same blow, and then strengthen it once. They count for direct hits of weapons, not for burning, poison or fragments. Their numbers are the `boons` in `tree.json`.
- **The dash grows with six steps**, one in each region, and everything learned is always on (106).

**Lasting experience pays for the tree (105).** Every acorn picked up in any run counts, also in a lost or abandoned one, but not in build trials. Bonuses to experience in a run do not count here. The next point costs 65 × (its number)^1.68, rounded to 50: `price`, `pricePower` and `priceStep` in `tree.json`. Points are never lost.

| Status | Point | It costs | All points so far | Runs like the director's first full one, 6,870 XP |
|---|---|---|---|---|
| PROPOSED | 1 | 50 | 50 | Part of the first |
| PROPOSED | 5 | 950 | 2,250 | Part of the first |
| PROPOSED | 10 | 3,100 | 13,100 | 2 |
| PROPOSED | 20 | 9,950 | 79,400 | 12 |
| PROPOSED | 25 | 14,500 | 142,550 | 21 |
| PROPOSED | 30 | 19,700 | 230,400 | 34 |
| PROPOSED | 40 | 31,950 | 492,650 | 72 |

By calculation only. Weaker first runs bring less, and later ones with a stronger hero bring more.

**The change from the older tree:** each step paid for becomes a free point, up to 40. The amber paid for it comes back for the skill smithy (105). Mastery and patron stay. The older save files are never changed.

### Harder nights · idea APPROVED (113), numbers PROPOSED

Chosen on the hero page before a run, never bought. It holds for the whole run, by day too, and for every enemy.

| Status | Step | Enemy health | Amber found | Opens when |
|---|---|---|---|---|
| PROPOSED | 1 | +10% | +20% | The 15-minute fight or all four fights are survived |
| PROPOSED | 2 to 5 | +10% each | +20% each | The step before is survived in one of these runs |

The numbers are `harder` in [balance.json](../MonoGame/Core/Oak/balance.json). Enemies do not hit harder.

### The skill smithy · payment APPROVED, numbers PROPOSED

A second page beside the grove, opened with E. It trains the body of all heroes with the amber that is left after a run (105). It does not count in build trials. All the amber paid can be taken back at any time, for nothing (113). The numbers are in `smithy.json`. The first page trains the body:

| Status | Line | Each level | All five |
|---|---|---|---|
| PROPOSED | Health | +6 | +30 |
| PROPOSED | Armour | +2 | +10 |
| PROPOSED | Protection from every blow | 1% | 5% |
| PROPOSED | Walking speed | +1% | +5% |
| PROPOSED | Dash recovery | 0.1 s sooner | 0.5 s sooner |
| PROPOSED | Pickup reach | +0.3 tiles | +1.5 tiles |
| PROPOSED | Lifesteal | +0.1% | +0.5% |
| PROPOSED | Experience in a run | +2% | +10% |

The five levels of a line cost 100, 250, 600, 1,500 and 4,000 amber. That is 6,450 for one line and 51,600 for everything, or about 85 runs like the director's first full one, by calculation only. The extra experience counts in the run, not for the points of the tree.

**The second page, your choices** (113), gives more say in what is offered. It strengthens no blow. It is in playtest 08. Its rules and buttons are checked, nobody has played it yet.

| Status | Line | Level 1 | 2 | 3 | Prices |
|---|---|---|---|---|---|
| PROPOSED | Redraw: free redraws in a run, besides the first one of each fight | 1 | 2 | 3 | 300, 1,200, 4,000 |
| PROPOSED | Throw away: a card never comes back in this run, another takes its place | 1 | 2 | 3 | The same |
| PROPOSED | Set aside: a card is one of the three at the next choice | 1 | 2 | 3 | The same |
| PROPOSED | Marshal's word: redraw what he leaves | 1 | 2 | 3 | The same |
| PROPOSED | Ordered: the marshal offers the chosen weapon until the hero holds it, beginning at the latest with his | 3rd visit | 2nd | 1st | The same |
| PROPOSED | Purse: amber at the start. What is left of it does not come home | 10 | 20 | 30 | 100, 300, 1,000 |
| PROPOSED | First gift: a choice of three supports before the first enemy comes | Yes | | | 4,000 |

This page costs 32,900 amber in all, both pages 84,500.

**The first full run of the director** (playtest 04, Vaidilutė, seed 6473373): 15:00, level 25, 6,009 slain, 90 hits taken, 6,870 XP, 608 amber, 54 boxes, 771 HP by lifesteal. In playtest 05 the marshal and the new boxes bring more amber, so soldiers drop it less often: every 25th instead of every 15th. By calculation that keeps a run like this one near 600.

**Four recorded runs of the director** (playtest 04, no tree steps, no patron):

| Hero | Time | Level | Slain | Hits taken | Attacks by enemies for each enemy slain | Lifesteal | Level with the same XP in playtest 05 |
|---|---|---|---|---|---|---|---|
| Vingaudas | 1:37, lost | 9 | 180 | 17 | 0.51 | 0 | 8 |
| Krivis | 3:10, lost | 13 | 462 | 28 | 0.31 | 107 HP | 11 |
| Ragana | 5:54, lost | 16 | 1,058 | 40 | 0.52 | 227 HP | 14 |
| Vaidilutė | 15:00, won | 25 | 6,009 | 90 | 0.10 | 771 HP | 20 |

Vaidilutė let her enemies strike five times more rarely. Sutartinė, with confusion where rings cross, and the Wake Drum with its stagger hit whole crowds and stop them. Ragana struck one enemy at a time, and the crowd around her grew to 104. The first minutes of playtest 05 were therefore made milder, the later ones not.

Masteries belong to a hero and patrons to a run. Both are chosen outside the tree. The eight build trials keep the effects of the first tree, whatever the lasting tree becomes.

### Proposed village and buildings · PROPOSED

The production brief imagines a village rebuilt between runs. Its names and roles appear below. Only the grove menu, profile and patron selection have functional equivalents. Construction, placement, income, residents, durability, build timers, upkeep and resource recipes are undecided.

| Status | Building or site | Proposed use | Construction cost | Upgrade cost |
|---|---|---|---|---|
| PROPOSED | Blacksmith or forge | Equipment and tool variants | undecided | undecided |
| PROPOSED | Sacred grove | Blessings and patrons, current permanent talent screen | undecided | undecided |
| PROPOSED | Apiary | Swarm, summoning and poison options | undecided | undecided |
| PROPOSED | Tavern | Heroes and contracts | undecided | undecided |
| PROPOSED | Burial mound | Change the consequences of death | undecided | undecided |
| PROPOSED | Market | Supplies | undecided | undecided |
| PROPOSED | Seer’s hut | Mastery branches | undecided | undecided |
| PROPOSED | Ferry | New regions, roads, passengers and keepsakes | undecided | undecided |

## 7 · Maps, time and enemy pressure

**APPROVED** · Vary large open ground and tighter channels by location. Keep movement limits legible. Preserve multiple ways out. The first map is the forest.

**PROPOSED** · The current fixed forest spans 200 × 135 tiles. Of the 21,850 tiles inside its irregular boundary, 14,689 are walkable and connected. The camera covers 40 × 22.5 tiles at 16 logical pixels per tile. The player's collision circle has a 0.45-tile radius. Deep water, forest and blocking props stop travel. Shallows slow ordinary movement to 84% before other modifiers. Pale stones and planks distinguish ford and bridge. V reveals the boundary. Contact outlines only nearby segments.

The west loop runs oak → cottage → ford → idol → oak. The east loop runs oak → platform → cart → mound → oak. Northern and southern bypasses connect both loops. The original briefing proposed main paths 8–12 tiles wide and short constrictions 4–6 tiles wide with a bypass. The fixed layout precedes seeded route variation.

| Status | Landmark | Tile X | Tile Y | Circuit | Current site text |
|---|---|---|---|---|---|
| PROPOSED | Split Oak | 100 | 68 | The clearing | The two circuits meet here. Watch the red cords on the oak. |
| PROPOSED | Burnt Cottage | 46 | 37 | Western loop | A gap in the wattle leads east along the high road. |
| PROPOSED | Alder Ford | 27 | 73 | Western loop | Cross on the pale stones. The dark channels are too deep. |
| PROPOSED | Fallen Idol | 61 | 105 | Western loop | A narrow approach opens into a sheltered grove. |
| PROPOSED | Watch Platform | 145 | 31 | Eastern loop | Open ground under the tower. The ridge road runs west. |
| PROPOSED | Abandoned Cart | 177 | 69 | Eastern loop | The old cart road divides around a stand of spruce. |
| PROPOSED | Burial Mound | 148 | 104 | Eastern loop | A southern path runs along the edge of the marsh. |

| Status | Encounter | Size in tiles | Base crossing | Purpose and status |
|---|---|---|---|---|
| PROPOSED | Forest near Skuodas | 200 × 135 | 33 s across the bounding width | Playable. Two circuits with a 36 × 24 approximate opening intended in the original brief. |
| PROPOSED | Drowned bog | 160 × 112 | 27 s | Three connected islands with two independent exits each. Exposed planks and conductive shallows. Proposed 55–65% walkable. |
| PROPOSED | Timber hillfort | 120 × 90 | 20 s | Gate, courtyard, rampart loop, breach to flank the shield wall. |
| PROPOSED | Flooded meadow | 240 × 135 | 40 s | Long sightlines interrupted by carts, hay and ditches. Proposed 80–85% walkable. |
| PROPOSED | Boss enclosure | 72 × 45 | 12 s | Continuous dodge loop, side lanes and two cover pieces. |

### Measured routes in the forest study · PROPOSED

| Status | Route in earlier viewer | 6 tiles/s | 7.5 tiles/s | 9 tiles/s |
|---|---|---|---|---|
| PROPOSED | West to east via oak | 32.1 s | 25.7 s | 21.4 s |
| PROPOSED | West to east via farm | 37.0 s | 29.6 s | 24.7 s |
| PROPOSED | West to east via idol and tower | 40.0 s | 32.0 s | 26.6 s |
| PROPOSED | Western loop | 34.3 s | 27.5 s | 22.9 s |
| PROPOSED | Eastern loop | 35.8 s | 28.6 s | 23.9 s |
| PROPOSED | Both loops | 70.1 s | 56.1 s | 46.7 s |
| PROPOSED | North, farm to platform | 16.7 s | 13.4 s | 11.2 s |
| PROPOSED | South, idol to mound | 15.1 s | 12.1 s | 10.1 s |

### Combat schedule · PROPOSED

At 16:00 a new road begins. The hour advances through successive rooms. A day takes 480 real seconds. First nightfall occurs after 80 seconds. Daylight strengthens fire up to 8%. Spirit damage rises by up to 8% in darkness. Rain adds 10% to cold and lightning. Rain runs from second 35 up to second 65 of each 112-second room cycle. A thunder cue and optional flash occur in the rain. The ambient treeline watchers are separate from attacking spirits.

Room multipliers stack with unit base values. Bonus weapon power is measured against base weapon power. The field encounter can end while the commander is still alive.

| Status | Road fight | Duration | HP × | Enemy hit × | Teutonic draw | Player base bonus | Commander at 200 s |
|---|---|---|---|---|---|---|---|
| PROPOSED | Split Oak | 240 s | 1.15 | 1 | 23% | 0% | Standard Bearer |
| PROPOSED | Alder Ford | 240 s | 1.3 | 1.02 | 42% | 12% | Marshal |
| PROPOSED | Western road | 240 s | 1.5 | 1.05 | 58% | 24% | Master of Livonia |
| PROPOSED | Watch platform | 240 s | 1.7 | 1.08 | 72% | 36% | Grand Master |

**PROPOSED · Scheduled arrivals in seconds.** 0, 17, 28, 37, 48, 59, 69, 79, 89, 99, 108, 117, 126, 134, 142, 150, 158, 166, 174, 182, 190, 200, 208, 216, 224, 232. The first arrival resolves on the first update. The original patrol groups remain. Steady reinforcements approach from outside the viewport on connected floor, and distant mobile ranks can be repositioned offscreen. Each group uses a reachable point beyond the camera margin. The special command patrol and plague replacement rules are independent of the additional group cap.

### The long fight · PROPOSED

One unbroken fight of 900 s at the Split Oak (decision 41). The numbers are in `trial.long` of [balance.json](../MonoGame/Core/Oak/balance.json). Two nights fall, at 80–260 s and 560–740 s. The Linen dressing can be offered once, from 4:00.

**Waves (APPROVED, 83. The numbers are not).** A new wave comes every 30 s, 30 in all. It pours in for up to 14 s from one side and then ebbs. Between the waves a thin stream from all sides goes on, so the fight never stops. A wave and its stream begin with 45 soldiers and grow by 18% every minute. 30% of them are the stream. The first two waves have no knights and no priests.

**Harder stages (APPROVED, 84. The times and numbers are not).** That all enemies are tankier than in playtest 08 is APPROVED (122). There the health was × 1, 1.08, 1.16, 1.25 and 1.35. Each stage opens with its commander, with a wave half as large again, and with its name on the screen.

| Status | From | Stage | HP × | Enemy hit × | Teutonic draw | Trained squads of five in a wave | Sides | Its first wave, and the stream until the next |
|---|---|---|---|---|---|---|---|---|
| PROPOSED | 0:00 | The scouts | 1.15 | 1 | 23% | 2 | 1 | 31 and 14 |
| PROPOSED | 4:00 | The vanguard | 1.4 | 1.03 | 42% | 3 | 1 | 92 and 26 |
| PROPOSED | 7:00 | The host | 1.7 | 1.07 | 55% | 4 | 2 | 151 and 43 |
| PROPOSED | 10:00 | The great host | 2.05 | 1.11 | 68% | 5 | 2 | 247 and 71 |
| PROPOSED | 13:00 | The last assault | 2.45 | 1.15 | 80% | 6 | 3 | 406 and 116 |

Footmen wait while the crowd is at its limit (60, and 8 more every minute), and those who have not come by the next wave stay away. So late waves are only as large as the hero can make room for. By calculation about 6,000 soldiers are sent in all, about as many as in playtest 06: fewer until minute nine, more after minute eleven.

| Status | Time | Who comes |
|---|---|---|
| PROPOSED | 1:45 | A spirit |
| PROPOSED | 3:15 | A spirit |
| PROPOSED | 4:00 | Marshal of the Livonian Order, with three soldiers |
| PROPOSED | 5:30 | The Sheet Keeper, alone |
| PROPOSED | 7:00 | Teutonic Marshal, with three soldiers |
| PROPOSED | 7:45 | Four Teutonic shields in a row, with a crossbowman three tiles behind. They come from where the hero is heading (APPROVED, 73. The numbers are not). It was 7:59, a second before a wave that would have hidden them |
| PROPOSED | 9:00 | The Grain Widow, alone |
| PROPOSED | 9:45 | A spirit |
| PROPOSED | 10:00 | Master of Livonia, with three soldiers. It was 11:30 |
| PROPOSED | 10:45 | A spirit |
| PROPOSED | 11:45 | The wraith |
| PROPOSED | 13:00 | Grand Master, with three soldiers |

The marshal with a weapon keeps his own times.

### The ferryman · PROPOSED

That he calls once in the long fight and swaps a support for amber is APPROVED (72). The numbers are in `trial.ferry` of [balance.json](../MonoGame/Core/Oak/balance.json).

| Status | Part | Rule |
|---|---|---|
| PROPOSED | When | Between 8:15 and 11:00, as soon as the hero is within 90 tiles of Alder Ford, about 15 s on foot, holds the toll and has a support that can be swapped. Otherwise there is no bell |
| PROPOSED | How long | 60 s |
| PROPOSED | Toll | 40 amber |
| PROPOSED | Offer | Two exchanges, if possible for two different supports, and "Keep what you have". Each names what he takes, what he gives and what that rules out. No redraw |
| PROPOSED | Sign | A bell. The end of a pole with an ochre and teal rag at the edge of the screen, with the time left. The same pole stands at the landing and is lowered when he leaves |

### Supports for a standing fire and for curses, in numbers · PROPOSED

They are in `trial.hearth`, `trial.news` and, where a number grows with a level, in the support itself. Carried Embers: small fires of radius 1.5 that deal 25 a second. Bad News Travels: 20 instead of 30, and it jumps at most 8 tiles. Staring Match works once for each curse: when the curse has run out, a new one works again.

### Night spirits in numbers · PROPOSED

That they are rare and strong, like a small boss of the night, is APPROVED (85). The numbers are not. They are in `trial.night` of [balance.json](../MonoGame/Core/Oak/balance.json) and multiply the health and damage in the tables above, before the scaling of the fight. The times are in `trial.long.spirits`.

| Status | Part | Rule | At 1:45 | At 11:45 |
|---|---|---|---|---|
| PROPOSED | Health | × 4.5, and 1.7 more each minute, then the scaling of the stage. More health is APPROVED (94, 122) | × 7.5, with the stage about 650 to 800 | × 24.5, with the stage about 5,500 for the wraith |
| PROPOSED | Damage | × 1.6, and 0.06 more each minute | × 1.7 | × 2.3 |
| PROPOSED | Stagger | They feel 35% of it. A stun holds for 2 s, and then they cannot be staggered for 4 s | | |
| PROPOSED | Who comes | Vėlė, kaukas and žaltys in an order that changes from run to run, then the first of them again. The wraith comes last | | |
| PROPOSED | What it leaves | A choice of three gifts, as with a new level, and 8 amber. Nothing if it lives until dawn | | |

They cannot be frozen, pinned, pushed or confused, like the masters.

A spirit fixes its aim at once, so its warning is drawn during the whole wind-up. The blow then fills exactly the ground it strikes. The edges of the screen darken while a spirit is within 16 tiles. When it comes within 9 tiles it silences the acorns until it has struck, for 8 s at most (APPROVED, 76. The numbers are not).

### Footmen fear every spirit · PROPOSED

That they slow down and look for longer is APPROVED (86), and that all kinds of spirits frighten soldiers is APPROVED too (141). The numbers are in `trial.fear`.

| Status | Part | Value |
|---|---|---|
| PROPOSED | Who | Footmen within 8 tiles of the spirit who are not striking, one after the other, at most 8 for each spirit and each man once. Until playtest 09 it was one man, and only if he had the spirit behind him |
| PROPOSED | When | The spirit comes within 11 tiles of the hero |
| PROPOSED | How long | 4.5 s, and he does not strike meanwhile. Until playtest 09 a man near the hero could strike at once, which ended it |
| PROPOSED | Walking speed meanwhile | 10%. In playtest 06 it was 100% |

### Blows in eight directions · PROPOSED

That there are eight is APPROVED for the next playtest (90). The angles are `turn` in `figures.json`, measured from the horizontal. The blow itself has always followed the exact angle.

| Status | Drawing | Angle |
|---|---|---|
| PROPOSED | To the side | Below 25° |
| PROPOSED | On the diagonal | 25° to 68° |
| PROPOSED | Straight up or down | Above 68° |

### Night and weather on the things in the forest · PROPOSED

That they darken with the hour and the weather is APPROVED (81). The shares are in `air` in `figures.json`. The ground takes 100%.

| Status | Kind | Share |
|---|---|---|
| PROPOSED | Boxes, bread and their splinters | 90% |
| PROPOSED | Soldiers and the plague, dust | 60% |
| PROPOSED | Night spirits, acorns, amber | 35% |
| PROPOSED | The hero | 30% |
| PROPOSED | Warnings, weapons' effects, health bars, a dropped weapon | 0% |

### Sizes of acorns and amber · PROPOSED

That value can be seen is APPROVED (62). The steps are in `trial.heaps`. The rules do not change, only the picture.

| Status | Picture | Acorn, by experience | Who drops it | Amber, by amount |
|---|---|---|---|---|
| PROPOSED | 1 | 1 | Footmen, bowmen, Livonian spearmen | 1 |
| PROPOSED | 2 | 2–3 | Shields, priests, Teutonic spearmen, knights, vėlė, kaukas | 2–4 |
| PROPOSED | 3 | 4–7 | Standards, wraith, žaltys, plague, marshals, boxes | 5–9 |
| PROPOSED | 4 | 8 and more | Masters | 10 and more |

### The growing crowd · PROPOSED

More enemies with every minute is APPROVED (36). The numbers are not. They are in `trial.crowd` of [balance.json](../MonoGame/Core/Oak/balance.json). **Minute** counts from the start of the run, on the road through all its fights, and starts at 0. In the long fight only the limit applies, because [waves](#the-long-fight--proposed) have replaced the rest there.

| Status | Part | Rule | Minute 0 | Minute 3 | Minute 7 | Minute 15 |
|---|---|---|---|---|---|---|
| PROPOSED | Reinforcement group | 3 + 1 per minute, every 98–142 ticks (one fewer in the first 20 s of a fight) | 3 | 6 | 10 | 18 |
| PROPOSED | Extra soldiers in a patrol | 2 per minute | 0 | 6 | 14 | 30 |
| PROPOSED | Crowd on the map where both stop growing | 60 + 8 per minute | 60 | 84 | 116 | 180 |

The reinforcement stream begins at 90 ticks. The crowd limit does not apply to commanders, the five base soldiers of a patrol or the marshal with a weapon. Playtest 02 grew only until its fourth minute: groups of 2 to 5, up to 6 or 7 extra soldiers, and a limit of 52 to 85. Its first fight at seed 5001 spawned 601 enemies. In the first check of the new schedule, with a hero who could not be hurt, 672 enemies came in the first fight. In the 15-minute fight 6,103 came, with at most 163 on the map at once.

## 8 · Campaign, bosses and event branches · PROPOSED

The earlier route manuscript uses a regional choice between encounters. A sample path is Split Oak → ferry → ridge road or reed ford → Holy Relic → two bog fights → Bog Mother. The current playable road uses only the forest. The original short campaign proposes two regions, four skirmishes lasting three to five minutes, two short bosses and choices over 20–25 minutes. An extended campaign of 25–40 minutes, fifteen events and additional areas remains **UNDECIDED**.

Žemaitijos girios and Pelkės lead the proposal. Kuršas adds wind and formations, Piliakalniai adds sieges, Prūsijos pasienis brings heavy cavalry, and Vėlių pasaulis makes the landscape supernatural. None of those later map boundaries, routes or costs is decided.

| Status | Encounter or event | Decision and condition | Reward, loss or cost |
|---|---|---|---|
| PROPOSED | Three bites for Žemyna | Eat the bread or lay it on the earth | 30% maximum health or three two-second rooting opportunities per fight. The scripted shrine is a proposal. |
| PROPOSED | One seat left | The dead weaver can cross at once or stay for one fight. | Crossing secures her pattern but costs the bow bonus for one encounter. Keeping her risks losing the pattern on death. |
| PROPOSED | Woven keepsakes | A safe pattern could change the next attempt. | Belt widens the crossing window to 0.45 s or boots reduce dash recovery by two seconds. |
| PROPOSED | Ridge road | Kill a standard bearer before he reaches the farm, through crossbow lanes. | A barbed shot pins one target at the cost of a longer draw. Exact values undecided. |
| PROPOSED | Reed ford | Hold a shallow crossing for three minutes. The drowned rise once. | A second song socket and Ilgesys. Exact encounter balance undecided. |
| PROPOSED | Bleeding oak | Help the oak, help the crying soldier, wait or question the tree. | Favour, the axe, experience or information. Amounts undecided. |
| PROPOSED | Horse trader | A Lithuanian-speaking horse offers to sell another horse. | Price and effects undecided. |
| PROPOSED | Return crossing | A dead knight reaches the boat again. The ferryman steadies it. | Narrative scene. Gameplay consequence undecided. |

| Status | Major boss idea | Behaviour | HP, armour, resistances, damage, cost and rewards |
|---|---|---|---|
| PROPOSED | Brother Heinrich the Unreasonably Wide | Two tower shields become weapons. | undecided |
| PROPOSED | The Holy Relic | Losing bearers makes the relic mobile until it stands. | undecided |
| PROPOSED | Bog Mother | Soldiers, roots, horses and equipment return losses from prior runs. First-run fallback undecided. | undecided |
| PROPOSED | Tax Collector | Confiscates experience and burns accounts. | undecided |
| PROPOSED | Spectral Grand Master | Commands a force unaware its battle ended decades ago. Distinct from the current mini-boss. | undecided |

## 9 · Full source record · PROPOSED

The original documents are retained without rewriting their earlier assumptions. Their status is historical proposal wherever it differs from a later decision. Dates of approval, final production prices and unrecovered dialogue are **UNDECIDED**.

- [Complete supplied production brief, staging, acceptance and writing](../reference/VELNIO-NESTI-Codex.md)
- [Complete narrative scenes, choices, prototype timeline and research](../archive/output/VELNIO-NESTI-Design.md) · [Illustrated design](../archive/output/pdf/VELNIO-NESTI-Design.pdf)
- [Complete skills, operators, old trees, example builds, village and engine comparison](../archive/output/VELNIO-NESTI-Systems.md) · [Illustrated systems](../archive/output/pdf/VELNIO-NESTI-Systems.pdf)
- [Compatibility by skill and support](../archive/systems/Compatibility.csv) · [Every support cue and cost](../archive/output/Arsenal/Support-guide.csv)
- [Map and traversal study](../archive/output/Skuodas/Forest-near-Skuodas.md) · [All faction notes](../archive/output/Bestiary/Enemy-design.md)
- [Trial notes and historical outcomes](../archive/outputs/skuodas-balance/Trial-notes.md) · [Workbook](../archive/outputs/skuodas-balance/Skuodas-Balance.xlsx) · [Simulation records](../archive/Balance/runs.ndjson)
- [New checks](../archive/evidence/results.txt) · [Moving-route test](../archive/evidence/travel.txt) · [Engine captures](../art/screenshots/playtest-02/) · [Complete project inventory](../archive/EXPORT.md)
