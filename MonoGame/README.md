# VELNIO NEŠTI  /  Forest near Skuodas · Playtest 09

**PROPOSED** · The numbers and rules below describe this playable experiment.

**Žemaitija, 1259.** The boatman will take whoever remains at the Split Oak. Survive fifteen minutes. Every kind of enemy comes for you, and the two masters come last. You can leave them alive.

## Get into the game

Extract the entire archive and keep the executable, libraries and Assets folder together. The unsigned desktop builds include .NET 8 and use MonoGame DesktopGL. A 64-bit Windows or Linux desktop with a working OpenGL driver is required.

- **Windows x64** · Open `VelnioNesti.exe`.
- **Linux x64** · Run `./VelnioNesti` in the extracted folder. If your extractor drops the executable bit, run `chmod +x VelnioNesti` first.

Choose **Vaidilutė** and press **Enter**. Keep the first wave between yourself and the patrol, then move across it. From your second level the answer leaves your new position one second after the call. Catch one soldier with both fronts within 0.30 seconds to stagger him. From level 3, a marked enemy takes extra damage from Hunting Bow. For a melee comparison, start **Herkus the Smith**. Wait for the spear to commit, dash past its point and bring the hammer down behind the shields.

## Controls

| Where | Input | Action |
|---|---|---|
| Title page | Up / down and Enter, mouse | Choose from the list. B, T, E and J open the build trials, the grove, the smithy and the field guide directly. Escape points at *Quit*, a second Escape leaves the game. |
| Title page and pause | Mouse | Drag the two sliders for music and effects in the lower right corner. On the title page the keys reach them too, below the list: left and right change them. |
| Heroes | Left / right, 1–9 or 0, mouse | Pick among ten heroes. Enter or Space starts. Escape returns to the title page. |
| Heroes | G, H | G opens the patrons: arrows, 1–5 or a click show one, Enter, the button or a second click on the card makes the bargain. H looks through the three masteries of this hero after the first earned point. |
| Heroes | Tab, mouse | Switch between the 15-minute fight at the Split Oak, the 16-minute road and the 4-minute fight. |
| Heroes | B | Try eight prebuilt combinations. Left / right selects one. Enter starts. These runs bring nothing home. |
| Heroes | V | Try a joined weapon: every press names the next of the twelve. The run begins with its two old weapons at level 5 and brings nothing home. |
| Heroes | E | Open the skill smithy. Pointing at a line shows it, one click or Enter trains it. Left / right or a click changes the page. X twice takes all the amber back. |
| Heroes | T | Open the sacred grove. Pointing at a step shows it, with the mouse or arrows. One click or Enter learns the whole road to it, or gives a learned step back. The step you rested on or clicked stays shown when the pointer goes over to the panel. In an empty tree, choose one of six gates to begin at. 1–3 choose what a road step gives. X twice clears the tree. H changes mastery after the first earned point. G opens the patron screen. Browse with arrows and press Enter to select. |
| Heroes | J | Study the four factions. Up / down changes faction. Left / right changes rank. Tab opens the arsenal. |
| Arsenal | Left / right, up / down | Compare skills and supports. The hint says whether a support fits the skill, fits with help from another support or weapon, or does not fit. Talents are not counted. |
| Combat | WASD or arrows | Move. Skills aim and fire automatically. Spear Thrust follows movement when a target is in that lane, then falls back to a nearby foe. |
| Combat | Space | Break Away moves five tiles on a seven-second cooldown. Trees and deep water stop a dash. |
| Combat | Hold Tab or V | Show the forest map or the movement boundaries. Neither pauses combat. |
| Combat | Walk to the ferryman | Around minute eight of the 15-minute fight a bell may ring. A pole with a rag at the edge of the screen shows the way to Alder Ford. He swaps one support for 40 amber and waits a minute. |
| Combat | E | Eat Žemyna’s bread before the first crossing to heal and give up her roots. |
| Combat | Esc or P | Pause and inspect your build. Losing focus also pauses live combat. |
| Reward | 1–3, click or arrows and Enter | Take a card. R redraws free once per fight, then for 5 amber, and twice as much for each further one in the same choice. Tab does nothing here. Once the smithy has taught you, X throws the lit card away and C sets it aside for the next choice. With the mouse, click the button and then the card. |
| Pause | Arrows, then 1–4 | Inspect a support and move it to a compatible skill. The panel warns about Velnias’s maximum HP cost. |
| Pause | J | Join two weapons that are ready, if you left it for later. The small icons below each weapon show its partners. |
| Pause | Tab twice, or Tab and Enter | End the run and return to the heroes. Escape after the first press takes it back. |
| Pause or result | R | Retry this seed from the start. |
| Result | Tab / Escape | Return to the heroes or to the title page. At the final result R and Enter are two equal buttons: the same seed or a new one. |
| Rest | Enter | Go on to the next fight. Entering a new clearing ends temporary effects. |
| General | M / F / F11 | Toggle sound, lightning flashes or fullscreen. Disabling flashes leaves weather and damage rules intact. |

Everything outside the fight can be done with the mouse, and the pointer turns amber over whatever can be clicked. Keys named in a line of help can be clicked too, also map, edges and pause in the fight. Basic gamepad controls are included. Keyboard is the tested path. The forest, heroes, enemies, effects, warnings and the interface are drawn at 1280 × 720. Only rain, fog and a few marks on the ground are still half as fine and doubled. Everything scales with the window.

## Building strength

Each hero starts with their own weapon. In normal runs, hunt the marshal under the large gold mark. He returns through the whole fight, and each time he is stronger. Walk close to the drop and choose one of three weapons you do not have. From your second weapon on, he also brings levels for the weapons you carry. Each has five, and the last one gives a weapon a step of its own. Leave it on the ground if you want none. New weapons only come from him. Four weapons fit. Each holds up to five links. After a level-up, a support you carry can come again and rise to level 3. A support may be fitted once across all weapons. Only supports that fit a weapon you carry are offered, each for one named weapon. The resolver applies conversion before checking requirements and rejects changes that would disable another link.

Gather acorns to earn experience. Seven XP earn the first choice, and every following level costs 35% more. There are more enemies with every minute, through all four fights of the road. Each level restores 2 HP. Pick a compatible support or an upgrade for the hero, such as damage, experience, amber or healing over time. General lifesteal grants 0.5% per rank from primary damage after defences, ignoring overkill, ailments and repeat fire ticks. It accumulates fractions and caps recovery at 1.5 HP per second up to 0.5%, two above it. P shows current rates and HP stolen.

Move or dash through a barrel, pot or crate. Bread heals, amber pays for redraws, an empty container can provoke a stunning shout and Velnias’s rake gathers acorns from the whole forest. Tab shows the map on birch bark: a crown for the marshal, a green blade for weapon choices, small sand-coloured squares for boxes and a boat for the ferryman.

The grove is one web of 150 steps. All heroes share one tree, which begins at one of six gates. Every acorn you pick up counts towards its points, also in a lost run or when you leave through Tab. The first point costs 50 experience, the tenth about 3,000 and the fortieth about 32,000. A step given back frees its point. The tree takes at most 40 steps and two keystones. Of each pair of keystones you can learn one. Six are locked until you fell a certain large enemy for the first time. A third keystone needs 25 points and a survived run. Many steps say *Not in the game yet* and do nothing for now. E opens the skill smithy beside the grove. There the amber left after your runs trains the body of all heroes in eight lines of five levels: health, armour, protection, walking speed, dash recovery, pickup reach, lifesteal and experience. A second page gives more say in what is offered: free redraws, throwing a card away, setting one aside, redrawing the marshal's weapons, ordering a weapon, amber at the start and a first gift. X takes back all the amber you have paid. Patrons are available immediately through G. The first point unlocks mastery. Each hero can use one of three masteries or keep the unmodified passive.

Experience, amber, steps, masteries and the patron live in the local application data folder under **VelnioNesti/oak-v3.json**. The loudness of music and effects, lightning flashes and fullscreen are kept apart in **settings.json** beside it. The save of an older build, **oak-v2.json** or **oak-v1.json**, is read once: every step that was paid for becomes a free point, and its amber comes back for the skill smithy. The old files are never changed, so the older builds keep working. Completed attempts also append a local summary to **oak-v3.runs.ndjson**. No network service is required. There is no mid-run save.

## What to watch for

- The entire 200 × 135 forest is open from the start. Trees, deep channels and props stop movement. The ford, bridge and outer loops provide escape routes. Hold V to see the rim or touch a boundary to reveal just the nearby edge.
- Starting at 16:00 gives 80 seconds before nightfall. A day lasts eight real minutes. Daylight strengthens fire by up to 8%. Darkness strengthens spirit damage by up to 8%. Rain adds 10% cold and lightning damage. A puddle, shallows or a skill can apply Wet. Watch for Nightmare echoes and slowing spirits at night. Giltinė’s companions roll a 3% visit chance once per fight after the opening grace period.
- Thorns on the ground show where a blow will land. They are faint while the enemy still aims and bright once the aim is fixed. Change course then. A soldier who stands on such a place lets the ground show through his legs just before the blow, and your own effects grow fainter there.
- Small signs beside a health bar show marks, curses, poison, fire, shock, bleeding, iron in the body and charges. The main attack grants 0.7 seconds of hit immunity. Even a low-health enemy can deliver a full hit. Physical damage uses the multiplier `100 / (100 + armour)`. Other damage uses one matching resistance. Negative resistance increases damage.
- The optional road uses four survival fights in one forest. It starts at the Split Oak, then moves to Alder Ford, the western road near the Burnt Cottage and the Watch Platform. A clear restores 30% of max HP and adds 12% of base weapon power. Later fights can offer one 15 HP dressing at 65% HP or lower on even levels 14–28 without a scheduled support. Two faction masters appear as mini-bosses. Major bosses and a village campaign are outside this build.

- Whoever dies falls, and shows what killed him: blood, char, ice, smoke, foam or something pale that leaves him. Bodies are gone in about a second, stains within seven. A heavy blow makes a soldier reel, but only a stun stops his attack.
- In the 15-minute fight a wave comes every 30 seconds, mostly from one side. At 4:00, 7:00, 10:00 and 13:00 the fight becomes harder.
- A night spirit comes alone and is a small boss. Fell it before dawn and choose a gift.
- At night, a footman who suddenly looks over his shoulder has a spirit behind him. He almost stops for as long as he looks. The acorns fall silent when it comes close.

## Test build scope

The menu art, pixel characters, effects, weather, ambient sound and enemy guide use the current project assets. Heroes and enemies have drawn poses for standing, walking and attacking. Weapons, hits, conditions and supports have their own effects. The road and recovery rules are experimental. The arena draws links directly into skill slots, with no separate inventory, keepsake economy or village quests. A timed trial can end while enemies remain alive.

The earlier balance study used probabilistic avoidance. This build resolves world positions, collision, warnings and player input at 60 steps per second. The neutral fixtures remain. Offscreen reinforcements join the scheduled patrols. Ordinary levy attacks now use a 0.76 multiplier. Song and drum fronts start at 6.5 tiles, answers carry 60% power, and individual fronts lose power beyond three targets. Drum adds 36 stagger per hit, less in a crowd. The old survival percentages do not predict this build. For comparisons, record the hero, seed, first support, time of death and whether a warning remained visible.

## Build from source

The source archive includes a .NET 8 solution, the checked-in JSON tables, the game assets and the checks. Install the .NET 8 SDK. The first restore needs the MonoGame DesktopGL packages from NuGet or a local cache.

```sh
dotnet build VelnioNesti.sln -c Release
dotnet run --project Checks -c Release
dotnet run --project Checks -c Release -- --travel 5001
dotnet run --project Checks -c Release -- --travel-long 5001
dotnet run --project Game -c Release
dotnet run --project Game -c Release -- --oak-check
dotnet run --project Game -c Release -- --oak-shots captures
dotnet run --project Game -c Release -- --oak-play pictures orders.txt
dotnet publish Game -c Release -r win-x64 --self-contained true -o publish/win
dotnet publish Game -c Release -r linux-x64 --self-contained true -o publish/linux
```

The checks project needs no display. For the graphics tests on Linux with Mesa, use `SDL_VIDEODRIVER=offscreen`, `LIBGL_ALWAYS_SOFTWARE=1` and `ALSOFT_DRIVERS=null`. The two diagnostic modes skip the real player profile. Scripted captures include protected runs to inspect later combat. The original modes still support `--classic`, `--check-input`, `--capture` and `--reel`.

**Core/Oak** contains the combat code, planner and embedded content. **Game/Oak** contains input, rendering, menus, profile storage and diagnostics. **Checks/OakChecks.cs** runs the imported balance fixtures and game checks. **Game/Assets/Oak** contains the art. The asset generators in Tools are optional. `Tools/figures.py` puts figures, warnings, effects and finds from `art/source` into the game, `Tools/symbols.py` the symbols of the grove and the smithy, `Tools/grove.py` the wheels and roads of the grove (run it after `tree.py` and `symbols.py`), `Tools/pictures.py` the title page, the frames, the Tab map and the pictures at the end of a fight, `Tools/map.py` the map of Skuodas, `Tools/type.py` the letters. `Tools/look.py` packs the firelight look from `Tools/look.glsl` and the linen of the menu paintings from `Tools/linen.glsl`; their strengths are plain numbers in `Game/Assets/Oak/Look/look.json`. Day, night and the rays of light are in `sky.json` beside it. See TESTS.txt, THIRD-PARTY.txt and Notices for checks and credits.

