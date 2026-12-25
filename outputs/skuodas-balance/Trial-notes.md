# Velnio Nešti  /  The Split Oak

## First-run tuning for Skuodas

**Play the full four minutes.** The 90-second prototype ends just ten seconds after nightfall. At that point 1,984 of 2,000 linked builds were alive in the standard simulation. Only 1,042 made the ferry. Keeping the last two minutes preserves the part where choosing good supports matters most.

Try **Ragana · Standard · seed 5001** in *First-Crossing.html*. Her starter alone lasts 72.8 seconds. With the extra skills she lasts 211 seconds. With supports she finishes on 67 HP. Last Word turns the first cursed death into a spirit pulse that can hit several neighbours. Targeting, XP gain and later hit rolls also diverge, so the example shows the combined effect of the build.

## What to try in MonoGame

1. Keep the current 90-second mode as a quick check. Add a separate four-minute survival test with no village bonuses, no patron and no starting supports. A living hero at 240 seconds wins even if the banner is still up.
2. Start with **Vaidilutė** to check how often the two song fronts meet and **Herkus** to check facing, stagger and armour. Then compare **Rimgaila** and **Vingaudas** on the same waves. Their linked survival rates differ by 37.5 percentage points. Check whether melee really catches as many enemies as the model assumes before changing base HP.
3. At each death record elapsed time, last damage source, level, links, recent hits, nearby enemies and available escape space. Log HP at 90, 180 and 240 seconds. Check whether the player can read the attack that killed them and whether there was a way out. If a swarm masks the warning, fix that before cutting damage.
4. Record the first support time and compare the same character with links disabled. If almost everyone dies before a first choice, inspect amber collection and crossbow sightlines. If the end feels safe, check how many enemies can get into range and release an attack before increasing their HP.

## How the opening played out

Each row has 2,000 starts across ten heroes. All use no permanent upgrades. Starter-only runs retain class effects, XP and the level heal. The other two builds earn three extra skills at levels 3, 5 and 7. Linked builds take a support at levels 2, 4, 6 and 8, then a scripted set of later links. All ten paths passed compatibility checks in the existing planner at every level through 19.

| Standard dodging | Alive at 90 s | Alive at 240 s | Median HP among survivors at 240 s |
|---|---:|---:|---:|
| Starter only | 1,209 (60.45%) | 0 | — |
| Extra skills without links | 1,937 (96.85%) | 683 (34.15%) | 22 |
| Skills with earned links | 1,984 (99.20%) | 1,042 (52.10%) | 24 |

All 2,000 standard linked starts reached level 2. The median time was **19.7 seconds**, followed by the second active skill at **34.6 seconds**. The first six amber buy level 2. Each level costs three more than the last and restores 2 HP. Kills award amber immediately in this model.

| Hero | First support | No links at 240 s | Linked at 240 s | Median HP on clear |
|---|---|---:|---:|---:|
| Vaidilutė | Aidas | 33.0% | 51.5% | 19 |
| Herkus the Smith | Aftershock | 52.5% | 69.5% | 28 |
| Ferryman Skirgaila | Aftershock | 60.5% | 72.5% | 27 |
| Krivis | Walking Coals | 38.0% | 40.0% | 26.5 |
| Beekeeper Birutė | Brood Comb | 17.0% | 42.5% | 23 |
| Vingaudas the Guardian | Iron Tines | 62.0% | 73.0% | 31.5 |
| Seer Rimgaila | Narrow Gate | 16.5% | 35.5% | 18 |
| The Huntress Austėja | Fork | 27.5% | 47.0% | 21.5 |
| Ragana | Last Word | 7.0% | 45.0% | 20 |
| Butautas of the Village | Serration | 27.5% | 44.5% | 19 |

**Ragana** gains 38 percentage points from the linked path. **Krivis** gains only two. Test whether his fire patch still catches a moving pack in the engine before making his support stronger. These differences cover the whole build. The simulation also changes which enemies live long enough to act.

## Encounter script

- The opening sends 26 waves and up to 205 enemies over four minutes. The first patrol has three Livonian levies, a spearman and a crossbowman. Normal patrols grow from five to seven at 60 seconds, nine at 120 and eleven at 175. A Teutonic standard bearer and three escorts arrive at 200 seconds. The final wave arrives at 232. The average peak number of living enemies in the standard linked test was 10.58.
- The eight-minute day starts at 16:00. Night begins at 20:00, 80 seconds into the fight, and ends at 05:00. Full daylight adds 8% hero fire damage. Full darkness adds 8% spirit damage. The transition runs from 05:00 to 08:00 and 17:00 to 20:00. Rain adds 10% cold and lightning damage between 35 and 65 seconds of each 112-second interval. Rain alone does not apply Wet.
- At night, one soldier in 25% of eligible patrols becomes a spirit. Only one Wraith can be active. A Wraith hit can echo for 7 spirit at 1.1 and 3.1 seconds. Each echo can miss. The other three spirits slow by 15–25%. A 2-second grace period follows a slow.
- Giltinė’s companions roll once per fight at 3%. After 45 seconds a successful roll replaces one eligible patrol with a single visitor. Sickness reduces heals by 30% and takes 1% of max HP at 2, 4 and 6 seconds. The ticks leave at least 1 HP. The visitor’s direct attack can kill.

## Damage rules

A base weapon has 100 power. The skill values below give one hit, tick or sting at that power. Resolve conversion before defence. Multiply the factors below, then round the final damage once to the nearest integer, rounding halves up. Positive attacks deal at least one point.

```text
physical defence = 100 / (100 + max(0, armour))
other defence    = 1 − clamp(resistance, −25, 60) / 100
damage           = raw × power multiplier × sky multiplier × defence
                   × (1 − frontal guard) × shock multiplier × curse multiplier
```

Use exactly one defence per damage type. Negative resistance increases damage. Shock multiplies subsequent hits by 1.10 for 3 seconds. Curses add 10% each up to three stacks for 6 seconds. A combined shock and three curses multiply damage by 1.43. A landed hostile hit blocks further direct hits for 0.7 seconds.

| Check at base power | Damage | What to verify |
|---|---:|---|
| Hammer against a Livonian Shield Bearer | 92 | 120 raw against 30 armour on the open flank |
| Same target facing the hammer | 69 | 25% frontal reduction applies before rounding |
| Same target after armour break | 120 | The following unguarded hit uses zero armour |
| Hammer against a Teutonic Brother Knight | 80 | 248 HP and 50 armour require four identical hits |
| Same raw hit converted to lightning in rain | 152 | −15% lightning resistance, before Shock or link costs |
| Teutonic Brother Knight against Herkus | 13 | 15 raw against 20 armour. The second cut rolls separately 0.9 seconds later |

The damage calculator allows isolated conversions to inspect defences. An actual build must meet the support’s requirements and pay its penalties. Burn deals 12 fire per second for 3 seconds. Poison deals 4 per stack per second for 4 seconds, up to five. Bleed deals 10 physical per second for 3 seconds, doubled while moving. Impale stores up to three tines worth 30 physical each for the next direct hit from a different cast.

## Recovery over four fights

This 16-minute stress test carries HP, XP, skills and supports forward. Clearing a fight restores 30% of max HP and adds 12 points of base weapon power to direct skill attacks. Enemy HP scales to 100%, 106%, 112% and 118%, and primary hit power to 100%, 102%, 105% and 108%. The scheduled commanders progress from a standard bearer to a marshal and then the two faction masters. Major bosses are outside this test.

Each row starts with **2,000 runs**. Counts are cumulative survivors.

| Dodging | Extra healing | Split Oak | Alder Ford | Western road | Watch platform | All four |
|---|---|---:|---:|---:|---:|---:|
| Standard | None | 1,042 | 226 | 24 | 2 | 0.10% |
| Standard | One per later fight | 1,042 | 384 | 79 | 9 | 0.45% |
| Standard | Every eligible level | 1,042 | 648 | 322 | 95 | 4.75% |
| Practised | None | 1,894 | 1,632 | 1,131 | 589 | 29.45% |
| Practised | One per later fight | 1,894 | 1,772 | 1,529 | 1,202 | 60.10% |
| Practised | Every eligible level | 1,894 | 1,852 | 1,793 | 1,625 | 81.25% |

A dressing restores 15 HP. It can appear from the second fight on even levels 14–28 if the hero has at most 65% HP after the level heal and no scripted link at that level. In these tests the hero always takes an available dressing. The capped version allows at most one per fight. Neither rule changes the opening.

**Keep recovery experimental.** The practised profile gains much more from both rules because more runs reach later choices. Measure how often people take hits, how often they reach the recovery choices, and whether healing competes with an attractive upgrade before setting a permanent rate.

## Rosters

All resistances are percentages. The roster and skill values represent the first fight. In the workbook, change the target number in **Matchups A6** and edit the amber cells to see the effect on clean hits. Enter resistance as a percentage in the workbook and as whole percentage points in JSON. The Trials sheet keeps the original measured counts. Editing the sheet does not rerun the model.

### Heroes

| Hero | Starter | HP | Armour | Fire | Cold | Lightning | Spirit | Poison |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| Vaidilutė | Sutartinė | 100 | 9 | 10 | 5 | 0 | 22 | 5 |
| Herkus the Smith | Hammer Blow | 111 | 20 | 22 | 0 | -5 | 0 | 5 |
| Ferryman Skirgaila | Boat Pole Sweep | 108 | 15 | 0 | 20 | 5 | 12 | 0 |
| Krivis | Aukuras | 107 | 12 | 25 | 0 | 0 | 15 | 5 |
| Beekeeper Birutė | Angry Swarm | 108 | 15 | 5 | 0 | 5 | 5 | 25 |
| Vingaudas the Guardian | Spear Thrust | 108 | 22 | 5 | 10 | -10 | 0 | 0 |
| Seer Rimgaila | Omens | 105 | 10 | 0 | 10 | 10 | 20 | 10 |
| The Huntress Austėja | Hunting Bow | 102 | 12 | 0 | 12 | 5 | 5 | 15 |
| Ragana | Evil Eye | 103 | 9 | 0 | 10 | 0 | 20 | 22 |
| Butautas of the Village | Pitchfork | 113 | 9 | 5 | 5 | 0 | 5 | 12 |

### Enemies

#### Livonian Order

| Role | Primary damage | HP | Armour | Fire | Cold | Lightning | Spirit | Poison | Warning (s) | Cycle (s) |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Footman / Levy | 10 physical | 72 | 5 | 0 | 0 | 0 | 0 | 0 | 0.55 | 2.4 |
| Spearman | 14 physical | 103 | 15 | 0 | 5 | 0 | 0 | 0 | 0.8 | 3.2 |
| Crossbowman | 12 physical | 69 | 5 | 0 | 5 | 0 | 0 | 0 | 1.1 | 4.7 |
| Shield Bearer | 11 physical | 142 | 30 | 5 | 5 | -10 | 0 | 5 | 0.7 | 3.6 |
| Brother Knight | 21 physical | 210 | 40 | 10 | 5 | -10 | 5 | 10 | 0.9 | 4.2 |
| Standard Bearer | 13 physical | 275 | 25 | 5 | 10 | -5 | 10 | 0 | 1.25 | 5.2 |
| Priest | 11 spirit | 96 | 5 | 10 | 0 | 5 | 20 | 0 | 1.6 | 6.4 |
| Marshal | 23 physical | 385 | 35 | 10 | 10 | -10 | 10 | 10 | 1.35 | 5.5 |
| Master of Livonia | 28 physical | 860 | 40 | 10 | 15 | -10 | 15 | 15 | 1.8 | 6.2 |

#### Teutonic Crusaders

| Role | Primary damage | HP | Armour | Fire | Cold | Lightning | Spirit | Poison | Warning (s) | Cycle (s) |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Footman / Levy | 11 physical | 84 | 10 | 5 | 5 | 0 | 0 | 0 | 0.55 | 2.7 |
| Spearman | 15 physical | 118 | 22 | 5 | 5 | -5 | 0 | 5 | 0.8 | 3.5 |
| Crossbowman | 14 physical | 80 | 10 | 0 | 5 | 0 | 5 | 0 | 1.1 | 5.1 |
| Shield Bearer | 12 physical | 168 | 40 | 10 | 5 | -10 | 5 | 5 | 0.7 | 3.9 |
| Brother Knight | 15 physical | 248 | 50 | 10 | 10 | -15 | 5 | 10 | 0.9 | 4.9 |
| Standard Bearer | 15 physical | 315 | 30 | 5 | 10 | -5 | 10 | 5 | 1.25 | 5.6 |
| Priest | 13 spirit | 110 | 8 | 10 | 5 | 0 | 25 | 5 | 1.6 | 7.2 |
| Marshal | 25 physical | 445 | 45 | 10 | 15 | -10 | 10 | 10 | 1.35 | 5.9 |
| Grand Master | 30 physical | 990 | 50 | 15 | 15 | -15 | 15 | 15 | 1.8 | 6.7 |

#### Night Spirits

| Role | Primary damage | HP | Armour | Fire | Cold | Lightning | Spirit | Poison | Warning (s) | Cycle (s) |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Wraith | 12 spirit | 110 | 8 | -15 | 25 | 0 | 20 | 25 | 1 | 6 |
| Vėlė | 9 cold | 81 | 0 | -10 | 25 | 5 | 15 | 20 | 1.2 | 4.2 |
| Kaukas | 11 physical | 76 | 10 | 0 | 10 | 0 | 5 | 15 | 0.75 | 3.4 |
| Žaltys | 14 physical | 94 | 12 | 5 | -15 | 0 | 10 | 25 | 0.85 | 4.1 |

#### Companions of Giltinė

| Role | Primary damage | HP | Armour | Fire | Cold | Lightning | Spirit | Poison | Warning (s) | Cycle (s) |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| The Sheet Keeper | 10 poison | 320 | 10 | -15 | 10 | 5 | 20 | 45 | 1.55 | 6.5 |
| The Grain Widow | 9 poison | 290 | 15 | -10 | 5 | 0 | 15 | 40 | 1.4 | 7.1 |

### Weapons and rites

| Skill | Type | Raw per hit or tick | Interval (s) | Stagger |
|---|---|---:|---:|---:|
| Sutartinė | spirit | 60 | 3 | 0 |
| Hammer Blow | physical | 120 | 2 | 45 |
| Boat Pole Sweep | physical | 85 | 1.6 | 0 |
| Aukuras | fire | 32 | 4 | 0 |
| Angry Swarm | physical | 20 | 3 | 0 |
| Spear Thrust | physical | 95 | 1.3 | 35 |
| Omens | spirit | 58 | 2.7 | 0 |
| Hunting Bow | physical | 90 | 1.9 | 0 |
| Evil Eye | spirit | 76 | 1.8 | 0 |
| Pitchfork | physical | 65 | 1.1 | 0 |
| Rain Jar | physical | 35 | 3.2 | 0 |
| Wake Drum | spirit | 45 | 3 | 55 |

Four changes from the Arsenal are proposed for this trial. Omens rises from 40 every 3.6 seconds to 58 every 2.7. Evil Eye rises from 55 every 2.4 seconds to 76 every 1.8. Each Swarm sting rises from 18 to 20. The bow interval shortens from 2 seconds to 1.9. The original catalogue stays intact.

## Reading and reproducing the test

The kit contains 20,000 recorded simulations. Ten conditions reuse the same 200 seeds (5000–5199) for each of ten heroes. Each run starts with a separate random stream for patrols and for combat. Targeting and combat rolls diverge when a different build changes the number of attacks. The runs are paired comparisons with repeated openings. The results describe these assumptions and cannot predict player win rates.

Every tenth of a second the model checks arrivals, damage over time, delayed effects, ready skills and enemy releases. Learning, standard and practised profiles start at 22.5%, 15% and 8.5% chances of being hit per eligible attack. A shorter warning, a larger crowd and slows raise that chance. The linked opening produced 189, 1,042 and 1,894 survivors respectively. None of those probabilities comes from live input.

The model approximates positioning, collisions, targeting and hero traits. It does not simulate navigation, hand aiming, dash input, the full talent tree or an economy. The attack descriptions include intended behaviours such as marshal orders and regrouping that require the game engine. Rain Jar is available for individual damage checks. It is absent from the ten scripted paths. The 42 supports come from the planner and only the subset on those paths enters this simulation.

### Source kit

Open the HTML directly in a modern browser. It contains its own artwork, fonts and simulation code. Select a hero row for a replay or select a roster row to load a matchup. The workbook is independent. The MonoGame project remains unchanged.

To reproduce the results, extract the full archive and run these commands from its root with Node.js 24. No package installation is needed.

```sh
node Balance/trials.cjs
node Balance/checks.cjs
node Balance/fixtures.cjs
node Balance/build.cjs
```

- **Balance/balance.json** holds all numeric inputs, hero paths, skill and support IDs and encounter phases. Keep the roster order stable because the director uses role indices. For a tuning pass edit the numbers, then run the commands above. Some checks assert specific reference values and should change with an intentional revision.
- **Balance/generate.cjs** rebuilds the original trial inputs from the included Arsenal and enemy files and checks support legality. Running it overwrites local edits to the JSON.
- **Balance/fixtures.json** gives 288 outgoing and 240 incoming reference cases for testing the MonoGame resolver. Each case lists the source and target IDs, raw damage, type, expected damage and number of identical hits needed to kill. Use a neutral sky, open flank, full HP and no status effects.
- **Balance/runs.ndjson** records one row per start. HP, level, kills and time describe the opening. The completed and remedies fields cover the full route. **Balance/summary.json** contains the per-hero and total counts.
- **Balance/build.cjs** writes a new offline viewer and JSON copy under **outputs/skuodas-balance**. The workbook and these notes remain snapshots of this first pass. Narrative descriptions in the viewer refer to the original scenario.

