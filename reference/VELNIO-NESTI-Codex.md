# VELNIO NEŠTI | Codex production brief

Build an original single-player 2D action roguelite set in a supernatural medieval Lithuania. Treat VELNIO NEŠTI as a working title. This document stands alone. If the accompanying art folder is present, inspect the five reference images before building. Read repository instructions and inspect existing work first. Preserve existing project conventions and unrelated changes. If starting empty, default to Godot 4.x stable with typed GDScript and Windows desktop as the first target. Record the version used. These are proposed technical defaults.

Begin with milestone 1 below and deliver a playable, tested build. Continue through the first playable release in order as capacity allows. Keep the game runnable between milestones. Make the game, including original art and audio or clearly identified temporary assets. A plan or interface mockup alone is insufficient. Report honestly where you stopped.

## Creative direction

Žemaitija, 1259. The Livonian Order is pushing into Samogitia. Too many people have died. The roads to the afterlife are congested, the dead keep coming back and the gods are outsourcing the problem to whoever is available. The ferryman still expects payment.

Use the conflict around Skuodas and later Durbe as historical grounding. The main military enemies are the Livonian and Teutonic Orders. Mix timber hillforts, linen, bronze ornaments, woven belts, mail, hunting tools, alder woods and bogs with escalating folk horror. Avoid generic Viking motifs. The campaign, divine personalities, costumes and magical rites are fictional. Treat sutartinės as inspiration drawn from northeastern Lithuania, introduced deliberately into this Samogitian fantasy.

Reference points are the encounter pacing of Rogue: Genesia, atmosphere and exploration of Halls of Torment, personality of Battle Brothers, exaggerated cel-shaded caricature of Sea of Thieves and support-driven builds of Path of Exile 2. Create original layouts, UI, characters, mechanics combinations, assets and code.

Play it straight. The horror is real. Comedy comes from petty grievances, superstition, bureaucracy and practical people keeping their routines during disasters. No modern meme dialogue. Preserve Lithuanian names and diacritics. Externalize strings for Lithuanian and English. Start with English gameplay explanations and Lithuanian character lines with translations. Have regional dialogue reviewed before calling it authentic.

## First playable minute

Start the player already in control in a muddy clearing. A landmark and a choice of two paths are visible. A patrol arrives, then a clearly telegraphed crossbow shot forces movement. Within 30 seconds give the player a support that visibly changes the attack. Within a minute let them choose between risking a detour for a shrine and staying on a safer circuit. Avoid an opening tutorial wall.

Use WASD or left stick, normalized diagonal movement, automatic attacks with sensible targeting, optional directional aim override, one manual signature ability, interact and pause. Provide remapping and controller navigation. Stop combat during level-up and build editing. No mandatory beat matching. Award amber XP, pause for a choice of three relevant rewards, allow inspection and resocketing, then resume exactly where the player was. Show a short outcome summary and allow immediate retry.

## Encounter maps

Use finite, hand-designed, traversable spaces with seeded variations in paths, props, hazards and rewards. The branching regional route screen is separate from the battlefield. A single combat node is one place the player can learn, circle and cross several times. Avoid endless empty terrain, disconnected rooms and compulsory corridor crawls.

### Scale and tuning defaults

Use a reference camera showing 40 × 22.5 ground tiles at 16:9. For example, 16 logical pixels per tile gives a 640 × 360 view. Use smooth camera movement and crisp sprite sampling. Keep the same world units at other resolutions. Start at 6 tiles per second walking, without bonuses. One camera width takes 6.7 seconds. Dimensions are bounding rectangles including the irregular edge. Times below are straight horizontal baselines at base speed, before detours. Tune using actual routes.

| Encounter | Tiles | Camera widths × heights | Base crossing | Intended feel |
|---|---:|---:|---:|---|
| Boss enclosure | 72 × 45 | 1.8 × 2 | 12 s | Readable attacks, side lanes, two cover pieces |
| Timber hillfort | 120 × 90 | 3 × 4 | 20 s | Gate, courtyard, rampart loop, breached shortcut |
| Drowned bog | 160 × 112 | 4 × 5 | 27 s | Three connected islands, risky shallow crossings |
| Forest near Skuodas | 200 × 135 | 5 × 6 | 33 s | Default, two loops and multiple crosscuts |
| Flooded meadow | 240 × 135 | 6 × 6 | 40 s | Long sightlines, scattered cover and ditches |

Start with the forest. Aim for 35–45 seconds along a usable west-to-east route and roughly 20 seconds from center to either side. An ordinary skirmish lasts 3–5 minutes. Do not require visiting every corner. If players spend time walking through empty space, move encounters and decisions closer before increasing movement speed. If movement collapses into circling one clearing, improve the incentives and escape routes elsewhere.

### Forest greybox recipe

Origin is top left. Use the coordinates as anchors, carve broad curving routes and vary the edges naturally.

| Location | Tile x,y | Purpose |
|---|---|---|
| Split oak | 100,68 | Spawn, central junction, roughly 36 × 24 open ground |
| Burned farm | 46,37 | Broken fences, optional loot, two exits |
| Ford | 27,73 | Western turnaround, wet ground and knockback |
| Fallen idol | 61,105 | Shrine with a risky approach |
| Watch platform | 145,31 | Telegraph ranged pressure |
| Abandoned cart | 177,69 | Eastern turnaround, destructible cover |
| Burial mound | 148,104 | Elite or optional offering |

Connect oak → farm → ford → idol → oak and oak → platform → cart → mound → oak. Add northern farm–platform and southern idol–mound bypasses. Give both turnarounds a more direct route to the oak through staggered tree clumps. The player can change circuits without retracing a narrow trail. A fallen tree may block one optional shortcut after connectivity checks. Keep the oak visible from nearby approaches.

- Start with roughly 65–75% walkable forest terrain, 55–65% bog and 80–85% meadow. Measure inside the playable boundary. Do not scatter tiny colliders to hit a percentage.
- Main routes should be 8–12 tiles wide. Brief 4–6 tile chokes need a bypass and a clear view out. Use a roughly one-tile player collision diameter with foot-based contact. Large sprites can overlap foliage. Fade occluding canopies.
- Put a meaningful decision or landmark roughly every 8–12 seconds of travel. Use recognizable silhouettes, local sound cues and subtle offscreen markers for discovered objectives. No repetitive collection errands.
- On the bog, every island gets two independent exits. Boardwalks are fast and exposed, shallows slow and conductive. On the meadow, interrupt firing lanes with carts, hay and ditches. In the fort, let players flank a shield wall through a breach. Boss arenas keep at least one continuous dodge circuit.
- Make hard boundaries legible through deep water, dense trees, palisades or steep banks. Distinguish shallow water from impassable water. Explain blocking scenery visually. No invisible interior walls.
- Spawn ordinary waves on connected walkable ground outside the camera, with a safety margin. At boundaries use reachable flanks. Warn visibly before any on-screen reinforcement. Keep ranged attacks readable from their origin or show edge warnings. Don't silently spawn damage behind the player.
- Use shared navigation or flow fields with local separation for crowds. Recompute affected paths when cover breaks. Prevent enemies getting stuck on bridges or bunching into one body. Keep enemy pressure during movement without invalidating flanking.
- Provide a debug overlay showing walkability, spawn points, objective locations, seed, travel times, live enemies and frame time. Validate connectivity with collision clearance. Check all objectives and both exits of each major combat space for at least 50 seeds once variation is enabled.

## Art and readability

Use detailed, expressive, angular cel-shaded portraits with heavy irregular ink, hard shadows and woodcut texture in character selection, conversations, small dialogue bubbles, events, level-ups, divine encounters, boss introductions and death screens. Keep the live battlefield in simplified animated pixel sprites, high three-quarter overhead orthographic, no horizon. Never use a portrait cutout as a combat sprite.

| Optional image in art/ | Direction |
|---|---|
| 01-cast.png | Portrait proportions and small sprite translations. The right-hand deserter is an NPC only. |
| 02-ford.png | Combat spacing, wet terrain and physical impacts. Improve player contrast. |
| 03-ferry.png | Mood, scale of tragedy and deadpan humor. |
| 04-portraits.png | Vaidilutė singing and reacting, Krivis with burning beard. |
| 05-song.png | Preferred night lighting, woven wave motifs, red ribbons and ivory ground marker. Reduce hero scale and brighten enemy silhouettes. |

Use peat brown, blue-green, charcoal, dirty flax, amber, dried blood and cold turquoise. Keep warm ivory and saturated personal accents for the player. Aim for ordinary infantry around 20–24 logical pixels tall, hero 115–125% of their height, bosses larger. Never enlarge the hitbox with costume size. Add a thin contrasting rim, a small ivory foot ellipse, contact shadow and restrained personal light. Keep the feet and incoming threats readable through friendly effects. Differentiate hostile warnings by shape and motion as well as color.

Use eight-direction movement, 6–10 drawn walk frames where feasible, independent weapon motion, secondary cloth and hair movement, directional stagger and exaggerated deaths. Smooth movement and rendering at 60 FPS or higher independent of sprite cadence. Limit hit stop to heavy hits. Include reduced flash, shake, rain and friendly effect opacity settings.

HUD should leave the center clear. Health at upper left, thin amber XP strip, timer, bottom skill icons with socket indicators and character resource. Use carved wood, bronze, amber and woven borders sparingly. Provide a clear support preview including why a support is incompatible, its downside and which effects it changes.

## Roster

Keep these ten playable identities. Krivis replaces the drunkard. Vaidilutė replaces the deserter and singing replaces the bell. The drunkard and former bell thief can appear as recurring NPCs only. Begin with Vaidilutė, Keltininkas and Krivis for the first playable release. All heroes can use shared skills. Unique passives change how they work.

| Hero | Starting action and identity | Moving silhouette cue |
|---|---|---|
| Vaidilutė | Sutartinė, layered voices and intersecting sound waves | Cream mantle, braids and two red ribbons |
| Keltininkas | Boat Pole Sweep, knockback and mass-based collision damage, slower on dry land | Red hood and patched shield |
| Krivis | Aukuras, ritual fires and offerings | Smoke, outrageous brows and beard |
| Bitininkė | Angry Swarm, more bees per distinct damage-over-time effect, weak direct hits | Straw hive and golden bees |
| Karžygys | Spear Thrust, momentum and impalement | Horsehair crest |
| Žynys | Omens, predictions and curses, manipulates future outcomes | Floating carved charms |
| Medžiotoja | Hunting Bow, tracking, bleed and traps | Trailing green cloak |
| Kalvis | Hammer Blow, armour destruction and aftershocks | Glowing hammer and embers |
| Ragana | Evil Eye, spreading curses and contagion | Floating strands of hair |
| Kaimietis | Pitchfork, unusual scaling from ordinary items | Oversized farming tool |

### Vaidilutė is the signature hero

Start with one isolated female voice and one expanding pulse. Every level adds an audible vocal contribution on the next musical phrase. The player must hear progression even when taking an unrelated upgrade. Use interlocking short phrases, staggered entries, close intervals, alternating groups and answering refrains. Maintain a small number of independent melodies. Beyond the initial seven voices, add rotating singers, harmonies and responses across a longer arrangement. Control loudness and preserve space for enemy warnings. Never pile up unlimited full-volume loops.

Proposed first seven entries, starting at level one, each retaining prior effects.

1. Pradžia sends the primary wave.
2. Atgarsis repeats it after a delay.
3. Rauda adds vulnerability.
4. Šauksmas staggers targets caught between waves.
5. Užkalbėjimas adds a stacking curse.
6. Vėlių balsai lets slain enemies occasionally emit a wave.
7. Sutartinė detonates resonance when distinct waves overlap on a target.

Drive voice stems and wave scheduling from a shared musical clock. Emit waves from the singer's position at the moment each voice enters. Moving between entries changes where the rings intersect. Count each expanding front once per enemy. Define a short overlap window and cooldown per target. Represent voices with gaps and woven diamonds in thin amber arcs. Avoid seven opaque circles. Make the mechanic playable with audio muted. Pause, resume and restart without drift. Death cuts everything to one unfinished line.

Potential supports include Aidas for returning waves, Darnumas for overlap damage, Disonansas for confusion, Ilgesys for slow sustained fronts, Rauda for death cries, Perkūnija for lightning on every third wave, Tyla for stored bursts and Vėlių choras for stationary spectral singers. Give similarly named passives and supports distinct internal IDs and clear tooltips.

Use original or licensed vocal recordings. For an early prototype allow original synthesized vowel stems, clearly label them temporary and keep them replaceable. Do not claim placeholder sounds are traditional performances. Evolve from wind and solo voice to interlocking parts, ritual drums and low drones, with bosses answering the rhythm. Preserve separate mix controls for song, music and combat.

### Krivis and Keltininkas

Krivis places ritual fires. Nearby deaths yield Auka once per victim. Prototype thresholds at 10, 25, 50, 100 and 200 for a blessing, elemental strike, ancestors, major intervention and dangerous miracle. Show the next threshold. Allow conflicts between gods with readable consequences. Explore fire zones, sacrifice-powered lightning, ancestors and health costs. Distinguish him from Žynys, who predicts and manipulates outcomes.

Keltininkas pushes enemies into each other and into terrain. Heavy targets make larger impacts. Let a player push a formation into a ford, then conduct lightning through it. Keep the dry-ground penalty modest. Ensure a viable physical collision build even without water.

## Build system

Equip up to four active skills with up to five support sockets each. Start with one active and one available socket. Unlock additional sockets through encounter rewards. Character passives persist independently of socket choices. Supports change behavior and carry tradeoffs. Avoid fixed weapon evolution recipes. Initially allow only one equipped copy of any support across the entire character. Permit moving it freely while paused. Preview the actual consequences before confirmation. Offer a reroll or useful fallback when all choices conflict.

Build data-driven skills, supports, passives, blessings and enemies with stable IDs, compatibility tags and adjustable parameters. Separate skill definitions from per-run state. Use an explicit effect order for conversion, delivery, hit, ailments, environment, death and triggered effects. Track origin and parent effects. Disallow self-recursion, cap trigger depth and secondary effects per source, and clean up lingering effects between scenes. Ensure bonuses from multiple sources cannot award the same kill twice.

Support families include fork, chain, pierce, return, orbit, echo, aftershock, delay, rapid fire, elemental conversion, bleed, impale, crush, armour break, area size, concentrated damage, kill/crit/stun triggers, replication, sacrifice, inheritance, homing, pursuit, blood cost, self-ignition, flooding and conductivity.

### Two builds to prove using the same Hammer Blow

Base Hammer Blow is a physical melee area slam dealing 120% weapon damage in a frontal arc. Treat all numbers as tuning defaults.

| Slot | Physical build | Storm build |
|---|---|---|
| 1 | Aftershock repeats 60% damage after 0.6 s | Raincaller creates wet ground |
| 2 | Heavy Impact trades speed for stun buildup | Perkūnas' Favour converts physical to lightning |
| 3 | Fracture strips armour from stunned targets | Conduction chains through wet enemies |
| 4 | Shrapnel launches fragments on armour break | Overcharge stores charge on shocked enemies |
| 5 | Echo can repeat secondary projectiles once | Discharge bursts at full charge |

Both builds must work through generic rules. No hidden check for a complete combination. Permit unconventional combinations such as Vaidilutė using song pulses to trigger stored hammer aftershocks. Define whether summoned deaths qualify for offerings before enabling sacrificial bees. Prevent free infinite summons.

Prioritize wet + lightning, collision + stun, armour break + impact, and song + resonance. Later expand to wet + cold for ice, fire + poison for combustion, fire + water for steam, bleeding + wolves for frenzy, honey + fire for burning ground, fear + knockback for stampedes, corpses + fungi for spores and incendiary bees. Communicate outcomes through animation, status icons and short tooltips.

## Gods and lasting progression

First four proposed gods are Perkūnas, Velnias, Žemyna and Giltinė. Add Gabija, Laima and Medeina later. Treat divine favors as a separate build layer. Show any conflict or cost before acceptance.

| God | Personality and sample blessing |
|---|---|
| Perkūnas | Furious. Every 50th qualifying hit calls lightning. |
| Velnias | Helpful. Two extra sockets at the cost of maximum health when removing supports. Preview the cost and provide a safe minimum. |
| Žemyna | Disappointed. Standing still grants regeneration and armour, then roots you. |
| Giltinė | Overworked. On first death, kill an elite within 30 seconds to cancel it. Ensure a reachable target exists. |
| Gabija | Demands manners. Fire and protection. |
| Laima | Knows your fate. Seven failed crit rolls prime a guaranteed triple-damage crit. |
| Medeina | Unimpressed by civilization. Hunting, beasts and movement. |

Between runs rebuild a village. Blacksmith unlocks equipment variants, grove unlocks blessings, apiary adds summoning and poison, tavern reveals heroes and contracts, burial mound affects death, market offers supplies, seer's hut unlocks mastery branches and ferry opens regions. Favor new choices over compulsory permanent damage grinding. Example Kalvis branches are Hammermaster, Ironclad and Forgemaster. Save unlocks and settings separately from transient run state with versioned data.

## Campaign and opposition

Use branching choices between short encounters. Prototype a 20–25 minute run with two regions, four 3–5 minute combat nodes, two short bosses and brief choices between them. Tune actual times and keep route selection legible. The longer campaign target is 25–40 minutes. Show objective, risk and reward before committing. Mix skirmishes, hunts, siege defense, camp raids, sacred groves, villages, elites, folklore events and bosses.

Start with Žemaitijos girios and Pelkės. Later add Kuršas with wind and formations, Piliakalniai with sieges, Prūsijos pasienis with heavy cavalry, and Vėlių pasaulis where the landscape becomes supernatural. Increase the uncanny gradually.

Begin with levies, spearmen, crossbowmen, shield bearers, brother knights, standard bearers, priests and drowned crusaders. Later add cavalry and hounds. Shields protect nearby troops, standards maintain cohesion, priests heal and drowned troops rise once. Let collision and stun break formations. Telegraph attacks through poses, sounds and readable ground cues. Scale difficulty through composition and behavior as well as numbers.

First boss pool, with two fought per early run.

- Brother Heinrich the Unreasonably Wide defends with two tower shields, then uses them as weapons.
- The Holy Relic starts carried by exhausted soldiers. Every lost bearer makes it more mobile until it stands up.
- The Bog Mother combines soldiers, horses, roots and equipment. She returns things lost on earlier runs. Give her a fallback for new profiles.

Later add a Tax Collector who confiscates XP and burns his accounts, and a Grand Master commanding an army unaware the battle ended decades ago.

## Writing samples

- Keltininkas — „Gyvus keliu už pinigus. Mirusius irgi.“
- Vaidilutė — „Aš viena. Balsų daugiau.“
- Krivis — „Dievai neklysta. Aš kartais neišgirstu.“
- Bitininkė — „Bitės geros. Žmonės šūdini.“
- After repeated fire blessings, Krivis says „Gabija šiandien labai dosni.“ His beard catches fire. „Per daug.“

Event idea — A crusader is chopping down a sacred oak. The tree is bleeding. The crusader is crying. Neither appears to be winning. Aid the tree for favor, help the man for his axe, wait for XP or let Žynys question the oak. Another event features a Lithuanian-speaking horse offering to sell a different horse. Choices have concrete consequences. Use occasional portrait reactions without obscuring combat.

## Production order and acceptance

### 1. Playable forest slice

Deliver a repeatable four-minute forest encounter with Vaidilutė, movement, song layers through at least level seven, one manual ability, three enemy roles, one elite, amber XP, paused rewards, at least two active skills and six meaningful supports including one cross-skill interaction. Include a shrine detour, readable HUD, death, victory, restart and audible temporary or final stems. Make the two-loop forest playable before adding procedural variety. Test a dense wave. Capture a gameplay screenshot and report measured traversal times.

### 2. Prove the systems

Add Keltininkas, Krivis, wet terrain, collisions, ritual fires, Hammer Blow and both five-support examples. Add the bog and one boss. Verify navigation, audio synchronization, tradeoffs and performance on the second terrain type. Add seeded variation only after the fixed layouts play well.

### 3. First playable release target

Reach three heroes, twelve active skills, 35–45 supports, four gods, around thirty passives, eight enemy types, three bosses in the pool, two regions and fifteen events. Deliver the short branching run, a functional village unlock loop and settings. Expand the wider roster and later regions only after the core is proven.

### Verification and delivery

- Run available automated tests and a playable smoke test. Include repeatable debug seeds and quick ways to grant levels, fill sockets, spawn a crowd and inspect trigger counts. Verify pause, death, victory and repeated restart without duplicate audio or stale state.
- Measure forest routes at base speed with combat disabled, then play under pressure. Record the longest empty stretch, routes actually used and any trap corners. Check both clockwise and reverse circuits. Test a reduced-size view, muted audio and high effect density.
- Test incompatible sockets, duplicate supports, removal, damage order, secondary hit limits, overlapping song rings and save reload. Confirm each level adds an audible contribution, including after level seven.
- Target smooth 60 FPS at 1080p on the test PC with a representative late wave. Report hardware, enemy count and measured frame times when possible. Profile before optimizing. If only headless checks are available, state what remains unverified.
- Provide source, launch instructions, controls, test results, asset provenance, known issues and a Windows build if export tools are available. Keep a short milestone checklist for the next production session. Distinguish implemented features from planned content.

## Background reading

- [Skuodo mūšis, Visuotinė lietuvių enciklopedija](https://www.vle.lt/straipsnis/skuodo-musis/)
- [Durbės mūšis, Visuotinė lietuvių enciklopedija](https://www.vle.lt/straipsnis/durbes-musis/)
- [Sutartinės, Lithuanian multipart songs, UNESCO](https://ich.unesco.org/en/RL/sutartines-lithuanian-multipart-songs-00433)
