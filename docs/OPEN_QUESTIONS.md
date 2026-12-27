# Open questions, conflicting versions and deferred work

An item in the executable is a working answer. Its presence does not establish approval. “undecided” means the creator has not chosen a final answer. The production brief, older guides and planning experiments remain intact so their differences can be inspected.

## The next playtest

| Status | Question | Evidence and proposal |
|---|---|---|
| UNDECIDED | General or separate physical, elemental and spirit lifesteal? | The current experiment uses general recovery. If separate types are tested, treatment of poison, converted hits, summons, repeated areas and mixed hits is undecided. |
| PROPOSED | Keep a single stat for now. | A physical-to-lightning conversion retains the same recovery. Compare the HP stolen by a focused bow, a single hammer and a wave hitting a crowd. The rolling cap and exact ranks are experiments. |
| UNDECIDED | What should count as a direct hit? | Current code includes primary stings and the first altar hit per victim. Repeated fire, ailments, secondary chains and overkill are excluded. Whether minion hits should qualify is undecided. |
| UNDECIDED | How hard should the first unupgraded run be? | Playtest 02 was way too easy (decision 34). The same seed gives very different outcomes for circling and active dodging. No target win percentage, hardware target measurement or representative human test has been established. |
| PROPOSED | Hold the new pressure constant while testing wave strength. | Compare cooldown, kills per cast, lifetime of the nearest pack, first choice, empty seconds, warning visibility and damage taken, both with and without lifesteal. Separate the power of crossing two voices from hitting a group repeatedly. |
| UNDECIDED | How should the player acquire a fourth weapon or deal with an unwanted drop? | The marshal now offers one of three weapons the hero does not hold (decision 37). Leaving the drop on the ground is the only way to refuse. Overflow becomes amber. Replacing a weapon, a proper refusal and rarity are undecided. |
| UNDECIDED | Who comes when in the 15-minute fight? | One unbroken fight is decided (41). The order of commanders, the two plague visits, twice as many night spirits and no healing between phases are guesses, see [the schedule](GAME_DESIGN.md#the-long-fight--proposed). |
| UNDECIDED | How steep is the climb? | Exponential levels and a growing crowd are decided (35, 36). The first numbers are guesses: 8 XP, 35% more per level, and one more soldier per group each minute. |
| UNDECIDED | Amber spending and persistence | The old brief treats amber as XP. The newer request separates them. Redraws consume amber, and what is left after a run pays for the lasting tree (49). How long the tree should take exactly (about 100 good runs is a guess), a use for amber once all 40 steps are paid for, shops and the village are undecided. |
| UNDECIDED | Acorns, an empty container and a magical rake | These were examples from the creator. They are playable experiments. Final frequency, animation, exact rewards, shout sound and whether attacks can break containers are undecided. New containers appear out of sight as a trial. |
| UNDECIDED | Details of the connected grove | One web is decided (44), not tied to heroes (45), and programmed. Its roads, the strength of small steps, 40 steps, three keystones, the price of a step, one tree shared by all heroes and the six gates are guesses, to be judged in play. |
| UNDECIDED | When should patrons become available? | The old profile required one point. The current screen is available immediately. The brief envisages a village unlock. Effects, costs and the number of conflicting bargains are undecided. |
| UNDECIDED | Velnias and Žemyna | Velnias’s original wording promises two sockets. The executable grants two early drafts and charges for moving particular links. Žemyna originally granted stationary regeneration and armour with rooting. The current bargain spends bread or roots enemies on crossings. |
| UNDECIDED | Balance sheets versus the executable | The spreadsheet and JavaScript simulation model older wave budgets and scheduled weapon choices. The raw fixture tables do not include every runtime multiplier. The first hero study describes nine-tile rings, and the current base is 7.5. Wake Drum’s stored stagger is 55 and play applies 36. |
| UNDECIDED | Which controls ship? | An aim override, signature action, interact binding, complete controller navigation, key remapping and individual accessibility controls appear in earlier targets. Their full implementations and final inputs are undecided. |

## World, characters and staging

| Status | Question | Existing material |
|---|---|---|
| UNDECIDED | Title, year, exact history and language | VELNIO NEŠTI, Žemaitija in 1259 and the ferry crisis are working fiction. The battle at Skuodas and later Durbe are reference points. Regional voice work, translations and historical review are undecided. |
| PROPOSED | Keep the ten working labels | Vaidilutė, Herkus the Smith, Ferryman Skirgaila, Krivis, Beekeeper Birutė, Vingaudas the Guardian, Seer Rimgaila, The Huntress Austėja, Ragana and Butautas of the Village. The creator explicitly left names and lore for later. |
| UNDECIDED | Campaign roster | The brief starts with three playable characters. Ten are selectable in the trial. The director leans towards earning them later, by completing levels or through achievements, see [C-006](../design/ideas/C-006-heroes-to-earn-and-amber-to-keep.md). Unlock order, personal arcs, NPCs and the roles of the drunkard, deserter and former bell thief remain undecided. |
| UNDECIDED | Portrait and sprite approval | The two portrait generations and intermediate hand poses are preserved. No individual file has explicit final approval. Review the Huntress’s grip in both directions, casting poses and Rimgaila’s full gesture. |
| UNDECIDED | Farm or cottage? | Both old maps and the first game use Burned Farm. The updated playtest calls the hut Burnt Cottage. Adding farmland is the other requested option. |
| UNDECIDED | Day, night and weather | Slightly changing light, rain, intermittent lightning, dark watchers and bright eyes are working ideas. The first forest viewer offers manual weather. The test uses a schedule. Final weights, durations, background frame rate and bonus groups remain undecided. |
| UNDECIDED | Factions and personality | Four suggested factions and the ranks below are in the test. The tactical split between the two Orders is fiction. Drowned crusaders, cavalry and hounds remain ideas. Final rank behaviours, loot, mini-boss appointments and attack art are undecided. |
| UNDECIDED | Night and sickness inconsistencies | The field guide describes finishing a warning at dawn, sickness affecting armies and a cleansing hearth. The trial removes night spirits at dawn and applies plague damage to the player. Final behaviour is undecided. |
| UNDECIDED | Final art, animation and sound | Combatants still use limited poses. The synthetic voice, shout and ambient cues are temporary. The other sound effects were chosen by the director on 27 December 2026, and the music on 28 December. Directional runs, stagger, death and gesture frames, actual sung material, mixing, local language and specialist review are undecided. |

## Campaign backlog

| Status | Subject | What survives from earlier proposals |
|---|---|---|
| PROPOSED | A passenger at the ferry | Vaidilutė’s weaver may cross with her pattern or stay as an extra voice at risk. Neither choice should take away the basic call and answer. Full scene, timing and alternative routes are in [Design pass 01](../archive/output/VELNIO-NESTI-Design.md). |
| PROPOSED | Shrine, village and roads | The bread choice, patterns, keepsakes, forge, apiary, tavern, market, grove, seer’s hut, burial mound and ferry provide choices between runs. Build order, costs and village victory conditions are undecided. |
| PROPOSED | More regions | Drowned bog, timber hillfort, flooded meadow and boss enclosure have proposed bounds only. Kuršas, Piliakalniai, Prūsijos pasienis and Vėlių pasaulis have no approved map layouts. |
| UNDECIDED | Route length and campaign ending | The older design gives four skirmishes and two bosses over 20–25 minutes, with a possible 25–40 minute campaign. Current modes last 90 seconds, four minutes and sixteen minutes. The next playtest is about 15 minutes, and the campaign comes later (decision 33). Final run length, regional branching and ending are undecided. |
| UNDECIDED | Major bosses | The creator deferred these. The brief suggests Brother Heinrich with tower shields, the self-moving Holy Relic, Bog Mother, a Tax Collector and a late spectral Grand Master. None is approved. The two Order masters have mini-boss roles in the trial. |
| PROPOSED | More events | The bleeding oak and crying crusader, the talking horse selling a different horse, the revenant knight and ferry toll, hunts, siege defence, camp raids, sacred groves, villages and folklore encounters. Event counts, scripts and rewards are undecided. |
| PROPOSED | More gods and reactions | Gabija, Laima and Medeina. Candidate combinations include fire with poison, bleeding with wolves, honey with fire, fear with knockback, corpse fungi and burning bees. The original interaction list is in the [production reference](../reference/VELNIO-NESTI-Codex.md). |
| UNDECIDED | Release engineering | MonoGame is the selected trial engine. The earlier recommendation of Godot and separate Unity comparison are retained as research. Hardware performance, input coverage, signed packages, release platforms, asset licensing for public release and shipping schedule are undecided. |
