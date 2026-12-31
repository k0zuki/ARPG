# Log

Newest first. What was done, how it was checked, what is still open.

## 2026-12-31 · Claude · Harder nights

- **Programmed (113):** on the hero page, beside the length of the run, N or a click chooses one of five steps. Each gives every enemy 10% more health and brings 20% more of the amber found. Surviving the 15 minutes or all four fights opens the first step, surviving a step opens the next one. A short fight opens nothing. The pause and the end of a run name the step.
- **Claude's guesses:** all three numbers (`trial.harder` in `balance.json`), that enemies hit no harder, that the extra health counts for marshals, commanders and spirits too, and that a hidden try-out run always is an ordinary one.
- **Saved progress:** two new numbers in `oak-v3.json`. An older save simply begins without a step. Whoever has already survived a long run since playtest 08 finds the first one open.
- **Not compiled, not run, not played.** A rule check for all steps, input checks and two pictures are written and have not run either. How hard the steps are has not been measured.

## 2026-12-31 · Claude · The tree measured fairly: 60 long fights

- **How, with the director's yes:** the automated player, all ten heroes, seeds 5001 to 5003, each fight without the tree and with it. The same four weapons in the same order on both sides, taken from the hero's path in `balance.json`. For each hero Claude's program picked the 40 steps that suit those weapons. He is healed in full below half his health, so all but one fight last 15 minutes. That one, Vaidilutė with the tree, ended early by a single blow. `Checks -- --compare 5001 3`, three minutes.
- **Not in it:** the smithy, joined weapons, calls and *One for Each*, and everything that needs standing still. The player is not clever, so only the difference between the two sides means something. Most of the ten trees share the same keystones, *All Nails* and *Inland Sea*, so the other ten are not judged.

| Minutes | Slain, no tree | Slain, tree | Health lost, no tree | Health lost, tree | Enemies around, no tree | Enemies around, tree |
|---|---|---|---|---|---|---|
| 0 to 3 | 324 | 330 | 232 | 140 | 27 | 19 |
| 3 to 6 | 587 | 589 | 245 | 183 | 28 | 21 |
| 6 to 9 | 946 | 963 | 580 | 373 | 56 | 42 |
| 9 to 12 | 1,381 | 1,473 | 1,164 | 846 | 102 | 78 |
| 12 to 15 | 1,892 | 2,274 | 1,848 | 1,420 | 150 | 131 |

| Hero, whole fight | Slain, no tree | Slain, tree | Health lost, no tree | Health lost, tree | Difference |
|---|---|---|---|---|---|
| Vaidilutė | 5,731 | 5,660 | 2,856 | 2,388 | -16% |
| Herkus the Smith | 5,461 | 5,889 | 2,766 | 986 | -64% |
| Ferryman Skirgaila | 5,693 | 5,833 | 3,134 | 2,648 | -16% |
| Krivis | 4,962 | 5,577 | 4,008 | 3,013 | -25% |
| Beekeeper Birutė | 4,829 | 4,749 | 4,053 | 4,392 | +8% |
| Vingaudas the Guardian | 4,743 | 5,612 | 4,357 | 4,039 | -7% |
| Seer Rimgaila | 5,569 | 5,750 | 4,148 | 2,718 | -34% |
| The Huntress Austėja | 5,009 | 5,878 | 4,837 | 2,834 | -41% |
| Ragana | 4,387 | 5,834 | 6,551 | 2,502 | -62% |
| Butautas of the Village | 4,920 | 5,505 | 3,984 | 4,090 | +3% |

- **Result:** a full tree helps clearly, but does not break the fight. On average 27% less health lost and 10% more slain. Nothing in the tree is changed. Ragana and Herkus save the most health, Birutė and Butautas none. Three fights for each hero are few, so the single heroes are only a hint.
- **Harder nights (113):** Claude recommends the five steps as planned, 10% more enemy health and 20% more amber each. Whether the last one is too hard has not been measured.

## 2026-12-31 · Claude · One long fight measured, without the tree and with it

- **How:** the automated player, Vaidilutė, seed 5001, the 15-minute fight of playtest 11. Once with no step, once with the 40 steps of *The full choir* from T-006, without the smithy. Whenever he had less than half his health he was healed in full, so that both fights last to the end. He takes the first card and does not play like a person. `Checks -- --measure`, about 7 seconds.

| Minutes | Slain, no tree | Slain, tree | Health lost, no tree | Health lost, tree | Enemies around, no tree | Enemies around, tree |
|---|---|---|---|---|---|---|
| 0 to 3 | 334 | 335 | 49 | 22 | 14 | 15 |
| 3 to 6 | 583 | 585 | 127 | 120 | 26 | 26 |
| 6 to 9 | 975 | 964 | 211 | 409 | 41 | 52 |
| 9 to 12 | 1,507 | 1,427 | 815 | 1,781 | 74 | 101 |
| 12 to 15 | 2,033 | 1,287 | 1,384 | 2,804 | 136 | 160 |

- **What it shows:** 40 points do not make every hero too strong. **What it does not show:** whether a fitting tree does. *The full choir* is made for holy fire, omens, song and hammer. The hero found the Evil Eye, the bow and the swarm, so many of the steps slept. The run without the tree also found other weapons, so the two fights differ by more than the tree.
- **Harder nights (113)** stay unbuilt until a fair comparison: the same weapons on both sides, more heroes, more than one seed. That is a new test and needs the director's yes.

## 2026-12-31 · Claude · Playtest 11

- **In it (162):** the feedback on playtest 10 (150, 151, the sash), light and trees on the joined weapons (152), the last 52 steps of the lasting tree (160) and the page *Upcoming maps* (161). What the entries below call *not compiled* is compiled and in this build.
- **Checked, with the director's yes:** it compiles without a warning. All 74 rule checks and all input checks pass. About 150 pictures were taken and looked at, among them all twelve joined weapons at night, and at dusk in the rain among trees. The finished Linux build passes the input checks too, and starts normally.
- **Corrected on the way:** two of the new checks for the tree were wrong, not the steps. On a card that raises two weapons, the text ran under the second weapon's picture.
- **Measured again, in the short test of the joined weapons:** the wolf does 1941 a second in a crowd (it was 1810), the slower ferry 1968 (it was 2073). No number was changed.
- **Not checked:** Windows, speed, the sounds by ear, and how strong a hero with the full tree is over a whole run. Nobody has played it.
- **README:** new pictures and facts.

## 2026-12-31 · Claude · The joined weapons in the light and behind the trees (152)

- **Light, found by reading:** all twelve were drawn at full brightness at any hour. Only what lies over the whole picture reached them: falling rain, rays of light and the linen. Now wood, iron, straw, wool, rope, water and the spirits take on night, dusk and rain, each its own share (`air` in `figures.json`). Flames, embers and spirit light stay bright. Morė brightens when she catches fire, and the wheel darkens as it burns down.
- **Trees:** most were covered already, but not all of each picture. A tree counted only if it stood within about a tile and a half, so the bow of the ferry, the edge of the net or the end of the palisade could lie over a tree further off. Now the whole picture counts.
- Aitvaras lay over every tree that stood behind the hero. The sash, the rope of the net and the palisade had one depth for their whole length. Now each piece has its own. The rings of the Cuckoo's call lie on the ground, under the figures and behind the trees.
- **For the next build:** take pictures of all twelve at night, in rain and behind trees.
- **Not compiled and not run.**

## 2026-12-31 · Claude · First feedback on playtest 10: sash, wolf, ferry

- **Laumė's Sash:** when it snapped, its near end stayed where the hero had stood, so the band hung in the air behind whoever kept walking. Now it stays in the hand until it has run back. Only the picture was wrong, the blow is the same.
- **The Iron Wolf (151)** ran in a straight line through everything. Now he finds his way like the soldiers do, and does not bite through a wall. His pack starts and ends on open ground, and each wolf goes round what stands in his lane.
- **The Black Ferry (150)** glides at 10 tiles a second instead of 20. Its creaking is longer (2.1 seconds instead of 1.8) and about two halftones deeper, from the same recordings, so that it lasts as long as the pass. Nobody has heard it in the game.
- A rule check for the wolves at twelve places in the forest is written.
- **Not compiled and not run.**

## 2026-12-31 · Claude · The last 52 steps of the lasting tree

- **Programmed (160):** every step that said *Not in the game yet*: 29 small steps, four named steps such as *A Choir of One*, five crossings, the keystones *On One Beat* and *Firm Footing*, the six calls and the six *One for Each*. The code is in `Core/Oak/Feats.cs` and `Core/Oak/Marshals.cs`, the numbers are in `tree.json`.
- **The calls:** whoever has learned one sees a short page before the marshal's cards and may call for a kind of weapon, once in a run. One of the cards then is such a weapon. *Look without calling* keeps the call for later.
- **One for Each:** after two hero levels with a fitting pair, the next level for one of the two counts for both. The card shows the second weapon.
- **Two texts in the list are clearer now:** how far the pulse of *A Coal Goes Out* reaches (2 tiles), and how the embers of *What the Fire Leaves* work.
- **Claude's guesses, all quick to change:**
  - "30% shards" and "35% pulses" are 30 and 35 damage, as elsewhere in the game.
  - *Iron Fan* needs a man without any armour, so first something has to break his plates.
  - *Hard Landing* and *Sung Loose* work once per enemy and use of a weapon.
  - *Within one tile* is measured to the edge of a body.
  - With *On One Beat* all weapons wait for their average time. Whatever makes one weapon faster brings the beat closer by its share.
  - *Quick Hands* and *Tailwind* do not call the Procession, the Cuckoo, the Wheel or a weapon that waits for an enemy.
  - A call looks at the weapon itself, not at its supports.
  - The second weapon of *One for Each* is the fitting one closest to its last level.
  - *Splash* has no limit in a dense crowd.
- **Checked:** only that every number has a rule that reads it, and the roads of the tree. **Not compiled, not run, not played.** A new rule check for the steps, the calls and the pairs, and two pictures, are written and have not run either.
- **Danger:** the hero may become too strong. The long fight has to be measured after this, which needs the director's yes.
## 2026-12-31 · Claude · Upcoming maps in the main menu

- The title page has a new entry, **Upcoming maps** (U). It shows ChatGPT's concept art for **Pelkės**, the bog, and **Piliakalniai**, the hillfort: three places each, by day and by night (161). It is a page to look at. No map was built, and the page says that everything can still change.
- **Used:** the twelve scenes of map studies 04, whose atmosphere the director had chosen, with High Hall B. **Left out:** earlier versions, High Hall A, the route plans and the traces boards. No other region has concept art of its own yet.
- The texts are in `MonoGame/Core/Oak/places.json`. A new place needs an entry there, two pictures and a card, made by `MonoGame/Tools/pictures.py`.
- **Checked:** compiles without warnings, the input checks pass with four new ones, and pictures of the entry and of all six places were looked at, every second one by night. **Not checked:** Windows, and the slow change between day and night in motion. The pictures add 19 MB to the game.

## 2026-12-31 · Claude · Playtest 10

- **In it (149):** everything below that is marked *not compiled* on this day (138 to 147), ChatGPT's burning wheel (A-014, used unchanged) and a hidden page that starts a run with up to four joined weapons from a list (148). A click on the duck on the title page opens it.
- **Checked, with the director's yes:** it compiles without a warning. All 73 rule checks and all input checks pass. 120 pictures were taken and looked at. The finished Linux build passes the input checks too, and starts normally without a missing sound.
- **Corrected on the way:** with its faster return the wheel did 4842 a second in a crowd, so its blow is 720 instead of 900, its track 225 instead of 280 and the lying wheel 360 instead of 450. Now it does 3980. In playtest 09 it did 3472. The slower Cuckoo had become a little weaker, so her blow is 250 instead of 220. Two texts ran out of their frames.
- **Not checked:** nobody has played it. Not run on Windows. No speed, no sound by ear in a fight, no automated player for the balance of a whole run.

## 2026-12-31 · Claude · Own sounds for seven joined weapons

- **In the game's files (147):** the Mead Barrel bursts with a gush of mead, Morė's fire roars for three seconds, the Iron Wolf howls, and the Cuckoo says a whole "cuck-oo". The rope of the Net snaps, the Ferry creaks through the water, and the Wheel rumbles while it rolls and crashes when it falls. A dash that starts the Wheel again also starts its sound again. The Plough stays silent.
- The files come from `Tools/recordings.py` and match what the director heard on the listening page.
- **Not checked:** not compiled, not run, not heard in a fight.

## 2026-12-31 · Claude · First feedback on the joined weapons and the menu

- **Joining (138):** the card no longer opens by itself. The new weapon lies as the first card among those of the next weapon found, and again at the one after that. If nothing else is of use, *Not now* lies beside it. Weapon cards and the pause no longer show what belongs together, the trade of the fourth weapon no longer says what the partner is for, and J in the pause and V on the page of the heroes are gone.
- **A marshal** now still brings a weapon when all four are at level 5 and two of them can become one. Otherwise that find would never have come.
- **The Midsummer Wheel (139):** the pairs were a mistake. *Aftershock*, or a step of the tree, sent a second wheel 0.6 seconds after the first. Now there is one, and *Aftershock* strikes once more where it falls. It rolls 7 tiles a second instead of 9, burns 2.5 seconds instead of 4.5, and the next one comes after about 4.5 seconds instead of 6.
- **Build trials (140):** out of the title page and the page of the heroes.
- **The Cuckoo (146):** three slow, wide calls in 6 seconds instead of eight quick ones in 4. Each call is heard, seen as two rings and cuts a notch. The blow comes with the third. However fast the weapon gets, she never calls more often than every 1.5 seconds.
- **Order A-014** for ChatGPT: the wheel burns down to ash. The delivered sheets show it falling and flames around it, but it stays whole.
- **Not compiled, not run.** The checks and pictures are rewritten for the new way, but have not run either.

## 2026-12-31 · Claude · Spirits frighten, longer texts, a pointer to a left weapon (141 to 143)

- **Spirits (141).** Found by reading: wraith, vėlė, kaukas and žaltys had the same rule, so none was left out. But each frightened a single footman, only if he happened to have the spirit behind him, and he forgot his fear as soon as he raised his weapon. Now up to 8 footmen around any spirit look back at it one after the other, almost stop for 4.5 seconds and do not strike. Spearmen, bowmen and all others are not afraid, because no pose is drawn for them.
- **Texts (142).** *Empty*, *Velnias' rake* and *Rye bread* stay 4.33 seconds instead of 2.17. The hint about pots and barrels stays 11.3 seconds instead of 5.7, and the hint after it moves back by as much.
- **Weapon (143).** Out of sight, the nearest dropped weapon shows as a picture in a gold frame at the edge of the screen, with a point towards it. It makes room for the ferryman's pole. Plain shapes by Claude, no drawing was ordered.
- A rule check for the fear of all four spirits and the pictures 111 to 113 are written.
- **Not compiled and not run.** Frightened footmen make the nights a little easier.

## 2026-12-31 · Claude · Clouds pass over the rays of light

- After playtest 09 (144). White clouds drift from west to east. They cover the rays one after the other, for some seconds, and take away up to 80% of a ray.
- Each ray is now two beams that sway against each other by a few pixels, so the streaks in the light move. All rays together grow and fade over about a minute, and the ground loses up to a third of its extra daylight under a cloud.
- An uncovered ray is stronger than before (30 instead of 18), because some are always hidden. The strengths are in `MonoGame/Game/Assets/Oak/Look/sky.json`.
- **Checked:** only a preview of 40 seconds, made with the same numbers on a screenshot.
- **Not compiled and not run in the game.** Open: does a strong ray disturb in a fight.

## 2026-12-31 · Claude · One click in the tree and the smithy

- **The smithy:** pointing at a line shows it, one click trains it (145). Before, a click only showed the line, and a second one on the button bought it. Pages, the ordered weapon and taking the amber back could be clicked already.
- **The tree:** one click already learned a step or gave it back, but the texts only spoke of Enter. They now say *Click or Enter*. Small steps are easier to hit.
- **A mistake found by reading the code:** on the way from a step to the panel the pointer crossed other steps, and the panel changed to them. So what a road step gives could hardly be chosen with the mouse. Now the step or line that was clicked, or rested on for a quarter of a second, comes back when the pointer reaches the panel.
- For a third of a second after either page opens, a click learns and trains nothing. It may be the second half of a double click in the menu.
- The page of the patrons keeps its second click, because the first one shows what the bargain costs.
- **Not compiled and not run.** New input checks for all of this are written.

## 2026-12-31 · Claude · Playtest 09

- **In it:** the corrected playtest 08 (119 to 129), the twelve joined weapons (130, 132 to 135), the forest watchers (131), the ferry pole, the omen stick and the last six icons. Firelight and linen are always on, without a switch (136).
- **Checked, with the director's yes:** it compiles without a warning. All rule checks and all input checks pass. All 111 pictures were looked at. The finished Linux build passes the input checks too.
- **Corrected on the way:** the new wheel was hardly stronger than its two old weapons, because it now leaves the crowd behind. Its blow is 900 instead of 560, its track 280 instead of 140 and the lying wheel 450 instead of 280 a second. On the pause page the partners of a weapon covered its fifth support, and one button on the page of the heroes was too narrow for its text.
- **The watchers** can be seen by day when one looks for them. By night Thorn Crown is almost invisible in the picture, only the eyes show. The art thread may want to look at that.
- **Not checked:** nobody has played it. Not run on Windows. No speed, no sounds, no automated player for the balance of a whole run.
- **Own sounds** for the bursting barrel, straw fire, the Cuckoo's call and the howl are still missing.

## 2026-12-31 · Claude · The wheel rolls farther

- It rolls 12 tiles instead of 7.5 and goes round a tree instead of falling at its foot (135). There is one wheel at a time: it burns down in 4.5 seconds, and then the next one comes. A dash into it sets it rolling again at once. The bar under its icon fills while it burns down.
- Faster attacks shorten the burning, so the next wheel comes sooner.
- Checked with playtest 09, see above.

## 2026-12-31 · Claude · Aitvaras burns the enemies, not the ground

- The bed of embers where he starts is gone, with its damage (134). Whoever he passes, there and back, is struck and burns 100 a second for three seconds, before it was 40. The flames leap up on a man as he goes by.
- The four supports for a standing fire no longer fit him, because he has none.
- Checked with playtest 09, see above.

## 2026-12-31 · Claude · All twelve weapon evolutions

- **Joining (103, 130):** two weapons at level 5 that belong together open a card. The new weapon takes the place of both, supports stay, move or are exchanged, and one place is free. *Not now* keeps it for the pause, key J. Weapon cards and the pause show what belongs together. A marshal can trade the fourth weapon once.
- **Twelve new weapons** with their own rules in `Core/Oak/Works.cs` and all numbers in `Core/Oak/evolutions.json`. They hit 1.6 to 6.7 times as hard in a crowd as their two old ones (132).
- **Elements on bodies (133):** fire, frost, lightning, curse, poison and water stay visible on whoever was struck for up to three seconds.
- **To try them out:** V on the page of the heroes begins a run with two ready weapons. It brings nothing home.
- **Checked, with the director's yes:** it compiles. All rule checks pass, also for the corrected playtest 08 underneath, which had never run before. New ones cover all twelve joinings, every hero with every new weapon, every support that fits, and the same seed giving the same fight. All input checks pass. 22 pictures were looked at.
- **One older check was wrong, not the game:** the minute of *Set Feet* stopped early at a level-up.
- **Not checked:** nobody has played it. No Windows build, no speed, no balance in a whole run. No automated player.
- **Sounds that are missing:** they borrow the sounds of the old weapons for now. Own ones are wanted for the bursting barrel, straw fire, the Cuckoo's call and the howl.

## 2026-12-31 · Claude · Everything ChatGPT has pushed

- The director asked to fetch all new art. Merged unchanged: A-013 with the Iron Wolf in eight directions, the eight-way Palisade, the third pass of evolutions 05 to 12, RiverSigns, the forest watchers (G-001), the mouse pointer (A-012), and the studies of two new maps, Pelkės and Piliakalniai, with 24 sounds.
- **All twelve evolutions are now drawn.** Programming has begun (decision 130).
- **Checked:** folders, and every file against the checksum in its manifest. **Not checked:** nothing has run in the game.
- **Left on their branches:** `T-002/Seven` and the drafts of 25 to 27 December, all replaced by later versions.

## 2026-12-31 · Claude · Three watchers at the treeline (G-001, 131)

- **Used, all three sheets unchanged,** with ChatGPT's eight trees, its odds and its three entrances. The same entrance never comes twice in a row. The figures replace the old shadow, the eyes alone stay and may now appear along the inner edges of the forest too. They do nothing, make no sound and lie under night and fog.
- **How often, by calculation:** about five sightings in a full run of 15 minutes, at most. One of the eight trees is in the picture from about a fifth of all places where the hero can stand, so a figure should show itself about once in two runs. Eyes come more often.
- More trees or other odds are a change in `MonoGame/Tools/watchers.py`. The drawing is in `MonoGame/Game/Oak/Watchers.cs`.
- **Checked:** checksums and sizes, and that all eight trees follow the rules of the map and stand on a birch at the right point of its trunk. **Not compiled and not run.** Three pictures for the next allowed test are prepared.
- **To look at then, as ChatGPT asks:** the hand on a swaying trunk, Crooked Back beside a warning, and the crown against dense leaves at night.

## 2026-12-31 · Claude · The ferry pole, the omen stick and the last six icons (RiverSigns)

- **Used, all nine pictures unchanged:** the pole with its cloth at Alder Ford and at the edge of the screen, the omen stick in flight and at the boots, and the icons of Guest Right, Carried Embers, Warm Hands, Fed Fire, Staring Match and Bad News Travels. No plain shape on ChatGPT's list is left. `MonoGame/Tools/signs.py` converts them.
- The ring, the lowering of the pole, the 50 ticks of the bell tug and the 32 ticks of the stick are as before.
- **Claude's choices:** the pole at the ford darkens at night like the boxes, the sign at the edge does not, because it has to be found. While the pole is lowered it turns and no longer becomes shorter. At the edge only its upper part is drawn, as far as the old one reached.
- **Checked:** checksums and sizes, and that the 42 older icons are unchanged point by point. **Not compiled and not run.** Bad News Travels at 27 points on the pause page is still to be looked at in the game.
- It is separate from the corrected playtest 08, which comes without this art.

## 2026-12-31 · Claude · Weaker linen behind all buttons

- The linen of the menus has its own strength now, 20% instead of the 28% of the forest (129). It is `MenuLinen` in `MonoGame/Game/Assets/Oak/Look/look.json`.
- New on linen: the painted map under the tree in the sacred grove and the large pictures in the field guide. The patrons, heroes, title, smithy and the picture after a fight had it already. Letters, buttons and symbols stay clean.
- **Checked:** the small program for the graphics card compiles in a browser and its packed file reads back correctly. The preview is made from the painting of Velnias.
- **Not compiled and not run in the game.**

## 2026-12-29 · Claude · Stopped soldiers hold still, and trees cover finds and weapon effects

- **Why they jerked, found by reading the code:** in the Aukuras every critical burn threw a stopped soldier back again, up to 2.5 times a second. The same happened to anybody stunned who was hit again. Besides, soldiers held by the fork or by ice stopped in the middle of a stride, frozen ones went on finishing their blow, and in a tight crowd the picture changed between walking and standing at every small push. Whoever stood right above or below the hero kept turning from left to right.
- **Changed:** only the blow that stops a soldier throws him back, then he stays doubled over until he is free. Fire no longer throws anybody back. Ice holds one pose, a pinned soldier stands. In a crowd a soldier is seen walking only when he really gets along, and he keeps his side until he clearly turns. A stunned knight still breathes on his knees, that is drawn so on purpose.
- **Only the pictures changed,** not how long anybody is stopped, not the damage and not the paths.
- **Trees and huts (128)** now cover acorns, amber, bread and weapon effects in part. Fires, puddles, rings of song and drum and blood lie under them on the ground. Warnings, enemy arrows, blows of spirits, a dropped weapon and the hero's ring stay in front. New file `MonoGame/Game/Oak/Layers.cs`.
- **Not compiled and not run.** Three more sheets of the size of the screen are drawn for every picture, so the speed is worth a look on the director's computer.

## 2026-12-29 · Claude · A new page for the patrons, and what only each hero can do

- **Patrons (126):** the text about the patron is now the largest thing on the page: the name, what you get and what it costs, each under its own heading. The painting fills the screen. The five patrons stand in a row of cards at the bottom. A click, an arrow or a number only shows a patron. The button, Enter or a second click makes the bargain. The texts are written new and say the exact numbers, compared with the code.
- **Heroes (126):** every hero has a panel with what no other hero can do. Krivis's shows the five amounts of Auka and what happens at each, Vaidilutė's the level at which each voice comes. Weapon, walk, speed, area and pickup moved up into one row to make room.
- **In the fight:** Krivis sees the next amount beside his Auka, for example 12 / 25, and a line tells him what has just happened when he reaches one.
- **Found:** after 200 Auka nothing more happens for the rest of a run. That is unchanged.
- The numbers for tougher enemies, the marshal, the rake and the priests (122 to 125) are merged into the same branch.
- **Not compiled and not run.** The two pages were composed outside the game with its own letters and frames, to see that every text fits.

## 2026-12-29 · Claude · Tougher enemies, a stronger marshal, a rarer rake and healing that counts

- **Enemies (122):** the health of every enemy is multiplied by 1.15, 1.4, 1.7, 2.05 and 2.45 in the five stages of the long fight, instead of 1, 1.08, 1.16, 1.25 and 1.35. The four road fights get 1.15, 1.3, 1.5 and 1.7. Spirits grow a little slower by themselves, so that the last ones can still be beaten before dawn.
- **Weapons:** only the Wake Drum changes, 6.5 tiles instead of 7.5 like the song, because it would otherwise be the strongest of all. The calls of Wrong Choir follow.
- **Marshal (123):** he now grows with every visit and not with the minutes. If nobody lets him wait, he has about 670 health at 4:00 instead of 520, 4,070 at 10:25 instead of 1,410, and 8,400 at 13:10 instead of 1,850.
- **Rake (124):** 2 of 16 entries in the bag of every box, 12.5%. The bag is now in `balance.json`. Acorns fill most of the gap.
- **Priests (125):** they heal a share of the full health, 20% a second for the Livonians and 12% for the Teutons. Any hit by a weapon still breaks the prayer for 4 seconds, so rings that reach a priest stop him all the time.
- **Checks:** four rule checks follow the new numbers, one of them now also covers the rake.
- **Not compiled and not run.** Everything is by calculation.
- **Watch:** the first three minutes for Krivis, Ragana and Vingaudas. A late marshal who takes too long. More living soldiers at once, so also speed. Fewer kills early also mean slower levels.

## 2026-12-29 · Claude · Linen on the menus, clearer day and night, rays of light

- Three wishes of the director after playtest 08 (127).
- **Menus.** The title painting, hero portraits, patron paintings and cards, the grove behind the tree and the smithy, and the picture after a fight lie on linen at the same 28% as the forest. Letters, frames, symbols and the map do not. New pictures get it with `BeginArt()` or `Art()` in `MonoGame/Game/Oak/Look.cs`.
- **Day and night.** By day the ground is up to 32% brighter and warmer, and the dark edges of the screen are half as strong. Warnings, fire and amber keep their colour. By night the dark over the ground is 70% instead of 55%. Rain takes away most of the extra brightness, slowly and not at once.
- **Rays.** Nine soft beams stay at their place in the forest while the camera moves. They turn redder towards evening and are gone at night and in rain.
- All numbers are in `MonoGame/Game/Assets/Oak/Look/sky.json`. The rules of the fight are untouched.
- **Checked:** both small programs for the graphics card compile in a browser and their packed files read back correctly. Previews were made from screenshots of playtest 08.
- **Not compiled and not run in the game.** Open: are soldiers and spirits still easy to see in the darker night, do the rays disturb, and speed.

## 2026-12-29 · Claude · Menu sounds of pebbles and bones

- The director picked three menu sounds by ear (121): pebbles for hover and click, a handful of small bones for a choice. They are cut from free recordings by `MonoGame/Tools/recordings.py`. The hover has three takes and the click two, so that they do not repeat like a machine.
- The pages already asked for these sounds, so no code changed.
- **Checked:** the files are the ones the director heard, at the same loudness.
- **Not compiled and not run** with them. Whether the hover tires on long lists is open. Its volume is `menu-hover` in `MonoGame/Game/Assets/Recordings/recordings.json`.

## 2026-12-29 · Claude · Sutartinė is weaker

- The director found it still too strong in playtest 08, a mix of damage, reach and stopping, and as strong at level 1 as it should be at level 4 or 5 (120).
- **Why it was so strong:** it reaches everybody around without aiming, so it grows with the crowd. Every ring cursed again, so the burst of 50 came about every 4.5 seconds. And a **mistake, there since the first version:** the voices of Vaidilutė from her third level on worked for every hero who found the song.
- **Changed:** 48 damage instead of 60, 6.5 tiles instead of 7.5, one tile more at level 5 instead of 1.5. The voices are hers alone. One use curses the same soldier once, so the burst needs three uses. Level 5 now has the damage and reach that level 1 had.
- **By calculation, with 15 soldiers inside 7.5 tiles:** Vaidilutė about 245 damage a second at level 1 instead of 356, and 342 at level 5 instead of 499. Other heroes with the song lose about half. For comparison at level 1: hammer 162, sweep 229. The tree and the smithy add little to the song.
- **Not compiled and not run.** A new rule check for the voices is written, the example on the card *Tyla* and the 24 neutral hits of the song in the checks follow the new damage.
- **Watch:** the Wake Drum keeps its numbers and now reaches farther than the song. For any other hero it is the stronger of the two.

## 2026-12-29 · Claude · First corrections to playtest 08

- **The invisible pointer (119).** The code asks Windows to show it on every page, and MonoGame passes that on correctly, so the cause is **not found**. The game now draws a pointer of its own, which does not depend on Windows. It turns amber over everything that can be clicked. In the fight it appears while the mouse moves. It is ChatGPT's sun pin, order [A-012](../art/ORDER.md), delivered the same day (`MonoGame/Tools/pointer.py`).
- **Everything by mouse.** Keys named in the lines of help can be clicked: fullscreen, lightning, sound and field guide, learning and clearing in the grove, moving a support to another weapon in the pause, and map, edges and pause in the fight. Clearing the grove now asks once more.
- **Sounds.** Rain at 80% and the six notes of the song at 40% of before. The effects slider begins at 85; whoever still has the 100 of the first build gets 85 once. The yell from an empty box begins at the yell itself, without 0.87 seconds of growl before it.
- **Prepared for menu sounds:** the pages already ask for `menu-hover`, `menu-click` and `menu-choose`. They stay silent, or use the older sound, until the director has picked new ones.
- **Not compiled and not run yet.** The director chose to wait until all feedback is in. New input checks for clicking are written.

## 2026-12-29 · Claude · Playtest 08

- The director: "gpt did the art, let's build new playtest with everything new" (118). **Built** for Windows and Linux in `playtest/`: the corrections after playtest 07 (91 to 95 and six from the code review), parts 1 and 2 of the tree with its new look, both pages of the skill smithy, the main menu, the firelight look, the new sounds, and ChatGPT's title page, frames, map and symbols. The button *Old crossing* is gone.
- **Checked here:** it compiles. All 68 rule checks and all input checks pass, the menu, the smithy's second page and the choice buttons among them for the first time. 86 pictures were taken, and those of the new pages were looked at. The finished Linux build was started the way a player starts it: title page, music and look come up without a warning, and all new sounds load.
- **Corrected on the way:** two mistakes that kept it from compiling or gave a warning, a slider knob that covered its number, texts too close to the lower edge of two cards, and a title page that was darker than ChatGPT's painting needs.
- **Not checked:** nobody has played it. It was not run on Windows. No automated players were run for balance. Speed with the firelight look, which only a real graphics card shows. Nobody has heard the sounds inside a fight.
- The entries below that say "not compiled" or "not built" were written before this build.

## 2026-12-29 · Claude · The last early sounds are replaced

- The director picked a new version of all eight by ear (117). Wind, rain, campfire, thunder, the six notes of the song and the curse from an empty box are now recordings. The warning before a shot and the broken prayer are new sounds made in code.
- `MonoGame/Tools/recordings.py` makes the recorded ones out of the originals, which it downloads. The files and their volumes are in `MonoGame/Game/Assets/Recordings/`. Authors and licences are in `MonoGame/THIRD-PARTY.txt`.
- The effects slider of the main menu also covers the new sounds. If a recording is missing, the older sound plays.
- **Checked:** the files in the game are the ones the director heard, at the same loudness. The code was read for mistakes in grammar.
- **Not checked:** the game has not been compiled or run with them. How they sound in a real, crowded fight is open.
- **Size:** the game grows by about 15 MB.
- **Guess:** the warning gets three slightly different versions and the broken prayer two, so that they do not repeat like a machine. The first of each is exactly the one that was picked.

## 2026-12-29 · Claude · The tree looks like ChatGPT's drawings

- The director found the tree's screen too simple beside the drawings of T-005. The wheels with emblems, curved roads, gates, diamond crossings, glow of the regions and framed panels are back, a little larger than before.
- `MonoGame/Tools/grove.py` draws all of it from ChatGPT's own shapes and colours (`art/concepts/T-005/`). No new art was needed. The places of the steps moved, nothing else about them changed, and saves are not touched.
- **Not compiled and not run.** The director wants everything new checked together, once ChatGPT's title art is in. The picture shown to the director was put together outside the game.
- **Changed against the drawings:** no legend at the bottom and no picture of the enemy in the panel, for lack of room. Locked keystones show a lock, and their symbol appears in the panel.

## 2026-12-29 · Claude · Firelight on linen

- The director chose a look for the whole forest and set both strengths (115). Programmed on top of the main menu: everything in the fight passes through one small program for the graphics card. Texts, bars, the map and the menus stay as they are. The switch is in the corner with the sound sliders, and the key L does the same.
- **To change it:** `MonoGame/Game/Assets/Oak/Look/look.json` holds the two strengths and the height of the light above the hero's feet.
- **Checked:** the program gives exactly the same picture as the page on which the director chose, on three screenshots. The file for MonoGame was read back by the rules in MonoGame's source.
- **Not checked:** the game has not been compiled or run with it. Movement and speed are open.
- **Watch:** thin blue thorns of the spirits stand out about 13% less on screenshots; yellow and red ones slightly more, orange ones the same. In windows of odd sizes, such as 1366 × 768, faint lines may show in the weave.
- If a computer cannot draw the look, the game runs without it and says so on the title page.

## 2026-12-29 · Claude · The second page of the smithy

- The director chose more facets (113, [C-011](../design/ideas/C-011-more-facets-for-the-smithy.md)). Programmed in the draft of the new tree: seven lines about the player's choices, and a button that gives all the amber back.
- **Compiled once, not tested.** That single build came before the director's yes for this page, which was a mistake. New rule checks, input checks and four pictures are written but have not run.
- **Changed in the saves:** `oak-v3.json` also keeps the ordered weapon.
- **Stand-ins:** the seven new lines show a plain diamond until ChatGPT has drawn their symbols (A-011).
- **Guesses:** all numbers and prices; amber left from the purse does not come home, so that nobody earns by starting and leaving; a card set aside stays when the other cards are redrawn.

## 2026-12-29 · Claude · The main menu

- The director asked for a main menu, two sound sliders and better pages after it (114). Programmed on top of the new tree, as a draft: a title page with a list, sliders for music and effects there and in the pause, a hero page that also shows patron, mastery and the three run lengths, a pause with buttons that asks once more before a run ends, and two more buttons after a fight.
- **New file on the player's computer:** `settings.json`, with loudness, lightning flashes and fullscreen. The saved progress is not touched.
- **Order [A-009](../art/ORDER.md)** went to ChatGPT: the title painting in layers, the lettering, a picture for a victory, and frames. The game already looks for these files and uses plain stand-ins until they come. Only the duck needs a few lines more, because its place comes with the drawing.
- **Not checked:** it has never been compiled or run.
- **Guesses:** the order of the list, the painting of the old crossing as the title picture, both sliders at 100 as the loudness of today, a victory text in which the boatman counts one passenger too many, and that Escape now leads from the heroes to the title page.

## 2026-12-29 · Claude · The new tree, part 2

- The director: "Go on with part 2" (111). Programmed on top of part 1, in the same draft: the skill smithy with its eight lines and its own page, the dash that grows with six steps, and 32 steps that change a number. 98 of the 150 steps work now.
- **ChatGPT's 42 other symbols** (A-008) are merged unchanged and in the game, all of them used: 24 pixels on the map and in the rows of the smithy, 64 in the panels. Only the closed lock is used so far, not its breaking.
- **Checked after the symbols were in, as the director wished:** it compiles, all rule checks and all input checks pass, and 66 pictures were taken. The tree and the smithy were looked at. In the real game, training was bought on a made-up save and was still there after a second start. One name in the smithy stood too close to its diamonds and was moved.
- **Not checked:** nobody has played it, it was not run on Windows, and no automated players were run for balance.
- **Changed in the saves:** `oak-v3.json` also keeps the levels of the smithy. A save without them still loads.
- **Still a stand-in:** the old background of the grove, on both pages.
- **Guesses:** steps with a condition add up before they strengthen a blow, and do not count for burning and poison; a wave counts its audience when it starts; *Long Walk* gives its bonus to the next weapon only; *The Last Candle* also halves health gained in the run; soldiers misled by *Left Behind* still strike whoever is in reach; the smithy gives nothing back and does not count in build trials.

## 2026-12-29 · Claude · The new tree, part 1

- The director: "Yes, start with part 1" (110). Programmed as a draft on top of the changes for playtest 08: the new map with its 150 steps, lasting experience from every run, keystones in pairs, six locks that break when a large enemy falls, and the old saved progress carried over.
- **Checked with the director's yes (29 December):** it compiles, all rule checks and all input checks pass, and 64 pictures were taken. That includes the changes for playtest 08 underneath, which ran for the first time. The real game was started on made-up saves: version 2, version 1, both, none, a broken old one and a broken new one. Points, amber, mastery and patron came over exactly as calculated, a second start did not add them again, and no old file changed. A lost run brought its experience home.
- **Corrected on the way:** the longest text of a patron ran over the edge of its box.
- **Not checked:** nobody has played it, it was not run on Windows, and no automated players were run for balance. The prices are untested.
- **60 of the 150 steps already work.** The others can be learned and say *Not in the game yet* until parts 2 and 3.
- **Changed for good in the saves:** a new file `oak-v3.json`. Paid steps become free points and their amber comes back. The old files stay as they are.
- **Stand-ins until ChatGPT's symbols come (A-008):** circles, diamonds and a small lock on the screen of the tree.
- **Guesses:** the prices; a survived run is the 15-minute fight or all four fights; a lock also breaks when its enemy falls early, for example the Livonian marshal at 4:00; steps from the oldest save also bring amber back, because the newer file cannot tell them apart.

## 2026-12-28 · Claude · The tree, round two

- The director agreed to keystones in pairs, small steps with a condition and steps locked behind progress (97 to 99), and asked about a separate skill smithy. Claude's answers and six questions for ChatGPT are in [C-010](../design/ideas/C-010-what-emberlight-teaches.md).
- **Checked:** the tree of Path of Exile 2 was counted from the data of its official page, ours from `tree.json`. **Not checked:** neither game was played, nothing in ours was changed.

## 2026-12-28 · Claude · What Emberlight teaches us

- The director asked for a look at another game, its skill tree above all. Result: [C-010](../design/ideas/C-010-what-emberlight-teaches.md), four proposals for our tree and six smaller finds.
- **Checked:** its repository was read, and our own tree was counted from `tree.json`. **Not checked:** the other game was not played. Nothing in ours was changed or tested.

## 2026-12-28 · Claude · Six corrections after the first code review

- ChatGPT's [first code review](../reviews/code/2026-12-28.md) found eight points. Claude confirmed all eight in the code. Six are corrected here. The speed of crowds is answered in the review and needs no change. The ferryman may go on swapping a conversion of damage, because the director wants to keep it (decision 96).
- **What changes:** a save that cannot be read is kept and never replaced. In Four Fights Giltinė's bargain ends when the hero crosses the river. The limits of the song and of *Blood Price* have no gaps. The examples on the cards and the last blows are right.
- **Not built, not compiled, not tested.** One new rule check is written but has not run.
- **Guesses:** that Giltinė's bargain ends at the river instead of travelling along.

## 2026-12-28 · Claude · Five changes after the test by both AIs

- The director answered all five questions of [T-003](../design/ideas/T-003-comparison.md) (decisions 91 to 95): fading over warnings, no second stop at once by Sutartinė and Wake Drum, a floor for *Blood Price*, tougher night spirits, clearer cards and defeat screen.
- **Not built, not compiled, not tested.** New rule checks are written but have not run. A build needs the director's yes.
- **To look at in the first pictures:** whether the last blows fit on the defeat screen, whether the example fits on the cards, and whether a holy fire fades too much near a blow.

## 2026-12-28 · Claude · Both AIs have played playtest 07

- Ten runs each on seed 7002, one for each hero. Claude survived 5, ChatGPT 9. ChatGPT's branch `0659-playtest-07` is merged unchanged. It touches only `design/ideas/`.
- The [comparison](../design/ideas/T-003-comparison.md) answers every finding and asks the director five questions. **Nothing in the game was changed.**
- **Not checked:** fun, sound, smoothness and human reactions. No person has played playtest 07 yet.

## 2026-12-28 · Claude · Both AIs can play playtest 07

- The director wants Claude and ChatGPT to play the game under similar soft rules and compare. The order is [T-003](../design/ideas/T-003-playtest-07.md): one run with each hero.
- **New:** the game can be played from a text file with `--oak-play` (`Game/Oak/Play.cs`). It stands still while an AI decides, and a helper holds the keys in between. The rules, numbers and pictures of the game are unchanged. In both builds in `playtest/` only `VelnioNesti.dll` was replaced.
- **Checked:** the same orders give the same run every time, also in the finished Linux build. **Not checked:** the Windows build with this change was not started.
- **Corrected the same day:** the helper stood still between heaps of acorns. It now goes to one at a time. Both play on seed 7002 instead of 7001.

## 2026-12-28 · Claude · Playtest 07

- The director: "build 07 first". **Built** for Windows and Linux in `playtest/`: the feedback on playtest 06 (79 to 82, 86, 87), waves, stages and spirits (83 to 85), levels for weapons and supports (88, 89), and ChatGPT's blows in eight directions, fire, arrows and rake (90). Weapon evolutions are not in it.
- **Checked here:** the rule checks passed, including those for waves, spirits and levels, which ran for the first time. The input checks passed, also in the finished Linux build. 64 pictures were taken, seven of them new: five blows at a real enemy, and the fire with and without a coming blow. The pictures of the new things were looked at.
- **Corrected on the way:** on the card for a support's level, the text ran into the small weapon picture.
- **Not checked:** nobody has played it, it was not run on Windows, and no automated players were run for balance.
- The entries below that say "not built" were written before this build.

## 2026-12-28 · Claude · ChatGPT's blows in eight directions, new fire, arrows and rake

- **Five branches reviewed and merged:** A-006 with the sample, the 39 other diagonal sheets and 40 sheets for blows straight up and down, the second Aukuras fire, four arrow sheets and Velnias' rake. Only `art/source/` and `art/concepts/` were touched. 86 sheets, all checksums, sizes and foot points correct.
- **The vertical blows were not in the order.** ChatGPT's manifest says that the director approved them for the next playtest. The same goes for the fire, the arrows and the rake.
- **Found:** the new fire swallows the copper warnings unless it fades near a coming blow. Three small points about the blows are for later. All of it is in [`art/ORDER.md`](../art/ORDER.md).
- Looked at as pictures only. Nothing built, nothing tested.
- **Put into the code of the next build, also not built and not tested:** all five deliveries. Blows change to the diagonal above 25 degrees and to straight up or down above 68 (`turn` in `figures.json`). The rules only gained a question the picture may ask: where would this weapon strike now? The lean towards the blow, Claude's own trial, is gone, because the drawings do it better.

## 2026-12-28 · Claude · Supports gain levels during a run

- **Three levels (89):** the card of a support you carry can come again. What it gives grows, its price does not. All 48 have their own [number that grows](../docs/GAME_DESIGN.md#the-levels-of-a-support--proposed).
- **Where one sees it:** on the card, as larger diamonds under the weapon in the fight, and as a number on the pause screen. The page of supports shows what level 3 gives.
- These numbers moved from code into `balance.json`. At level 1 every support does what it did before.
- **On a branch of its own,** on top of the changes for playtest 07, so that 07 can be built with or without it.
- **Watch:** a level competes with a new support and with an upgrade for the hero, so it costs a choice. Still, late builds become stronger.
- **Not checked:** nothing was built or run. A new check (`Climbs`) and picture 56 are written but have never run.

## 2026-12-28 · Claude · Weapons gain levels during a run

- **Five levels (88):** more damage at 2 and 4, faster at 3, and at 5 one step that belongs to the weapon, such as a longer reach. The [table](../docs/GAME_DESIGN.md#the-levels-of-a-weapon--proposed) has all twelve.
- **Marshals stay worth hunting:** with two or three weapons he offers two new ones and a level, with four up to three levels. With four weapons he still leaves his amber too, so the tree does not become slower.
- The level is on the card, on the weapon's square in the fight, on the pause screen and in the record of a run. The page of weapons shows what level 5 gives.
- **Prepared, not built:** each weapon's last step is its own entry in the data, so later it can lead to another weapon. That and a fifth place are written down as idea [C-009](../design/ideas/C-009-weapons-that-become-something.md).
- **Watch:** this makes a hero stronger who kills every marshal. Song and drum reach farther at level 5, and they are already strong.
- **Not checked:** nothing was built or run. A new check (`Rungs`) and pictures 54 and 55 are written but have never run.

## 2026-12-28 · Claude · Waves, harder stages and spirits as small bosses

- **Waves (83):** in the 15-minute fight a wave comes every 30 seconds from one side, later from two and three, and then ebbs. Each minute brings 18% more. The short fights are unchanged.
- **Five stages (84):** 0:00, 4:00, 7:00, 10:00 and 13:00, each with a commander, a larger first wave and its name on the screen. The Master of Livonia moved from 11:30 to 10:00, the wall of shields from 7:59 to 7:45.
- **Spirits (85):** five in the long fight instead of about 65. At first about as tough as a marshal, late in the fight tougher than the masters, with boss rules against stun, ice and pushing. Whoever fells one chooses a gift. This holds in the short fights too.
- **The marshal no longer teleports (87).** The rules moved him up to 4.2 tiles in a single step, a sixtieth of a second, so there was nothing to draw in between. Now he runs down his lane in about half a second and strikes whom he meets. The same jump was in the kaukas (up to 5 tiles), the žaltys (5) and the knight's sword cut (1.9), and is gone there too.
- **By calculation:** about 6,000 soldiers are sent in all, as before, but fewer until minute nine and more after minute eleven. The crowd on the map at once has the same limit as before.
- **Watch:** the last two minutes may be too hard, levels come a little later because of fewer soldiers early on, and five free gifts make a build stronger.
- **Not checked:** nothing was built or run. New checks for waves and spirits, and a picture of a stage opening, are written but have never run.

## 2026-12-28 · Claude · Quieter music in the fight

- The director heard the music in playtest 06. Day and night pieces now play at 75% of that loudness, the title screen is unchanged (**decision 79**). Only three numbers in `Game/Assets/Music/music.json` changed.
- It comes with the next build. **Not built, not run.** The finished playtest 06 still has the old loudness.

## 2026-12-28 · Claude · First feedback on playtest 06

- **Programmed in a draft pull request, not built, not run, not tested.** Decisions 80, 81, 82 and 86: boxes are covered by trees and huts, almost everything takes on the colours of the hour and the weather, the footman who looks back almost stops for 4.5 seconds, and the marshal has no sword on his back.
- **How dark things get** was tried on a picture of playtest 06 at night, outside the game. All shares are in `figures.json`, all numbers of the look in `trial.fear`.
- **Blows in more directions:** the director suggested drawings for them, and chose diagonals instead of straight up and down. Two new drawings, mirrored, make six directions with today's side view. The order [A-006](../art/ORDER.md) is written and begins with a sample. He passes it on.
- **Corrected:** `AGENTS.md` still told ChatGPT the old sizes from before the new art.

## 2026-12-28 · Claude · Playtest 06

- The director: "with the new graphics I think we can push for playtest 06", and perhaps a more fitting font. **Built** for Windows and Linux in `playtest/`. It joins the feedback on playtest 05 (66 to 69), the ideas of the round table (70 to 76), the music (77), and all art of A-004 and A-005 (78).
- **ChatGPT's A-005 reviewed and used completely.** The answer to ChatGPT is in [`art/ORDER.md`](../art/ORDER.md).
- **New in the code:** `Core/Oak/Remains.cs` remembers who fell and of what, for the pictures only. `Game/Oak/Remains.cs` draws it. `Tools/type.py` draws the letters.
- **The letters are Grenze, on trial.** Alegreya and Texturina are ready as alternatives ([side by side](../art/screenshots/playtest-06/letters.png)). Changing them takes one command and a build.
- **Claude's choices:** the hero falls for 1.7 seconds before the result appears, and any key skips that. At most one effect on a soldier's body and two on an elite. At most 45 stains, gone after seven seconds. A footman looks back for almost two seconds.
- **Corrected on the way:** the XP numbers no longer run into their bar, and an old message no longer shines through the cards.
- **Checked here:** the rule checks passed, with the first runs of the checks for the ferryman, the holy fire and the rest. The input checks passed, with five new ones for the fall of the hero. 53 pictures were taken, and those of all new things and all menus looked at. The game started with music and reported no error.
- **Not checked:** nobody has played it, nobody has heard the music in the game, it was not run on Windows, and no automated players were run for balance.

## 2026-12-28 · Claude · Hits, deaths and damage effects added to order A-005

- The director asked for blood, burning and other effects for all kinds of damage, and wanted them in the last order and not in a new one. They are parts 2 and 3 of A-005, together with poses for being hit and dying. They begin with a sample. For a few minutes they stood in `art/ORDER.md` as A-006.
- **Checked against the rules in the code:** six kinds of damage. Being hit does not interrupt an attack. A green puddle would look like the plague's, so poison leaves none.
- Nothing is drawn, programmed or tested.

## 2026-12-28 · Claude · Music

- The director chose seven of 17 free recordings by ear. **Decision 77.** All are under Creative Commons Attribution 4.0, with their authors in [`THIRD-PARTY.txt`](../MonoGame/THIRD-PARTY.txt). The title screen names the piece that is playing.
- **How it plays:** one piece at a time. At nightfall and at dawn the old one fades out and the new one fades in. The two day pieces take turns, and so do the two title pieces. M silences it with everything else.
- **Claude's choices:** *Heavy Heart* after a victory and *Night Vigil* after a defeat. Half as loud in a pause, a little quieter at a choice of cards, and almost gone while a night spirit silences the acorns (76). The numbers are in `Game/Assets/Music/music.json`.
- **Files:** `Game/Music.cs`, `Tools/music.py`, 25 MB in `Game/Assets/Music/`. The downloaded originals (about 70 MB) are not in the repository. The tool downloads them again from their authors.
- **Not built, not run.** Claude cannot hear. Only length and loudness were measured. To be heard in play: whether the warnings still come through, and whether the pause between two pieces feels right.

## 2026-12-28 · Claude · Five ideas and a stronger holy fire, programmed

- The director agreed to all five choices from the round table and to two more ideas. **Decisions 70 to 76.** All are programmed on top of the three changes after playtest 05 (66 to 68).
- **New files:** `Core/Oak/Ferry.cs`, `Game/Oak/Ferry.cs`, `Tools/pictures.py`. A run's record now also notes when the ferryman rang.
- **Stand-ins:** plain shapes for the ferry pole with its rag and for the moving omen stick, a plain diamond for the icons of six supports. **The ferry bell** is a new sound from `Tools/sounds.py` that the director has not heard.
- **Not built, not run, not tested.** Checks for all new rules are written and wait, and so are five pictures (42 to 46). Checked: the data files can be read, and every change was read through once more.
- **Not in it:** the boxes, bread, dust and ford fire of A-004, the counters for interrupted blows, and the shield bearer who stops turning when the hero stands against him.

## 2026-12-28 · Claude · Order A-005, the footman who looks behind him

- The director said yes to scarier nights. The picture for it is ordered in `art/ORDER.md`: when a spirit comes close, the nearest footman looks back and draws his weapon in. For playtest 07.
- **Found while writing it:** soldiers are nearly always walking, so a standing pose alone would hardly be seen. The order asks for the walk as well.
- Nothing is programmed for it yet.

## 2026-12-28 · Claude · Round table finished

- ChatGPT answered all [nine questions](../design/ideas/T-001-round-table.md), commented on C-007 and C-008, asked five of its own and drew one sketch, "Same bank?". **Merged** unchanged. Claude answered. C-007 and C-008 are READY.
- **Found by ChatGPT, confirmed in the code:** Tab ends the run on the gift screen, and a missed deadline with Giltinė is shown as an enemy's blow. **Found by Claude:** a shield bearer stops turning when the hero stands almost against him. None is corrected yet.
- Five choices for the director are in the [brief](../design/BRIEF.md). **Nothing is decided, built or tested.**

## 2026-12-27 · Claude · Round table with ChatGPT

- The director invited Claude to ask ChatGPT open questions and to brainstorm. ChatGPT answers next and adds its own.
- Written: [nine questions](../design/ideas/T-001-round-table.md), Claude's answers in a separate file so that ChatGPT can think first, and two ideas, C-007 (places worth walking to) and C-008 (your own dead walk home).
- **Nothing is decided, and nothing in the game changed.**

## 2026-12-27 · Claude · Stronger dust, A-004 complete

- ChatGPT redrew the dust as `Dust-02`. Its handover says the director approved it for the next playtest. **Accepted**, stored on `main`.
- **Checked:** branch contents, checksum, size, foot point, and still pictures on road, grass, night ground and over thorn warnings.
- **Not in the game yet, not built or run.** The next build uses `art/source/A-004/Dust-02/dust.png`, not the first version.

## 2026-12-27 · Claude · Review of A-004

- ChatGPT could not push its branch. At the director's request Claude checked ChatGPT's bundle and pushed the commit unchanged as `chatgpt/2026-12-27-2249-a004`. It holds only `art/source/A-004/` and one board.
- **Accepted as drafts:** barrel, pot, crate, three breaks, bread and the ford fire. **To correct:** the dust, which cannot be seen by day.
- **Checked:** checksums, sizes, foot points, that the middle is free when the find appears, and the pictures on the ground of playtest 05.
- **Not in the game yet.** The boxes, bread and dust need a little code, which comes with the next build. Nothing was built or run.

## 2026-12-27 · Claude · Four corrected pictures, and order A-004

- ChatGPT redrew the Teutonic grand master, the single acorn, the single amber and the Rain Jar's water after playtest 05. **All four used, unchanged.** Originals in `art/source/Playtest-05-Polish/`, converted by `Tools/figures.py`.
- **Checked:** checksums, sizes, foot points and reach, and old against new as still pictures.
- **Not checked:** not built and not seen in the running game. They come with the next build.
- **Order A-004 is written** in `art/ORDER.md`: boxes and bread first, then dust and the ford fire. The director agreed to both parts, and wants no extra footman faces for now.
- **Corrected:** the list of missing art still named a soldier who carries a weapon. The marshals took that over (decision 59), and their drawings are finished.

## 2026-12-27 · Claude · First feedback on playtest 05

- The director played it. Performance is fine and the warnings stay as they are (69). The first minutes of each hero are still being tried.
- **Orbit** is no longer offered for the Rain Jar (66). The bow keeps it, and so does a swarm with The Wrong Rod.
- **Skirgaila's sweep** reaches 3 tiles instead of 4 (67), so it covers a little more than half the ground. The picture shrinks with it. Drawn for 4 tiles, it is shown at three quarters, so a fresh drawing would be sharper.
- **Night spirits** have 15% more health, in every night (68). Their blows are unchanged.
- **Not checked:** nothing was built or run. The yes for playtest 05 is used up.

## 2026-12-27 · Claude · Playtest 05

- The director: "done, let's try to do playtest 5 then". That was the yes to building it and running the checks. It is used up with this build.
- **In it:** pull request 15 (feedback 56 to 64), pull request 18 (sounds, 65), the effects and finds of A-003, the Blackthorn warnings, and the new map of Skuodas.
- **New code:** `Effects.cs` draws effects at 1280 × 720, `Land.cs` the map. `Tools/map.py` brings the map into the game, `Tools/figures.py` now also effects, finds and warnings. Where one can walk did not change. The old ground picture was removed.
- **Two lengths changed, only for the pictures:** a spirit's blow is seen for up to 0.6 seconds, and the end of a Nightmare echo for 0.2 seconds longer. When and how hard they hit is the same.
- **Checked here:** build without warnings, all rule checks, the input checks, also with the finished Linux program, and 42 pictures by day, dusk, night and rain. On GitHub: ["Game checks"](https://github.com/k0zuki/ARPG/actions/runs/52092810511) passed on the same code.
- **Not checked:** nobody has played it. Not run on Windows, and speed, sound by ear and motion are not measured. No automated players were run for the balance, so the milder first minutes are only calculated.
- **Watch:** whether thin thorns are seen in a crowd, the empty middle of Aukuras, puddles on the road against the Rain Jar's water, golden ferns against acorns.
- The download is about 75 MB larger because of the map.

## 2026-12-27 · Claude · Review of the Skuodas map and Vėlė's blow

- ChatGPT redrew the whole map at 1280 × 720: ground, roads, river with moving water, bridge, ford and all seven places. It also corrected Vėlė's blow. **Stored on `main`,** originals unchanged. Not in the game yet: the director chose "not yet" for the effects, and the map waits with them.
- **Only pictures and notes were delivered.** No game code, rules or walking areas changed.
- **Checked:** all checksums, and the map put together from its parts, whole and at eight places. It agrees with the walking map in the game.
- **When it goes in:** `Forest.cs` has to be rewritten for it. PR 15 changes the same file, so PR 15 comes first. The repository and the download each grow by about 75 MB.
- **Not checked:** night, rain, movement, speed, and anything in the game itself.

## 2026-12-27 · Claude · Review of A-003, the new effects

- ChatGPT delivered the whole order and more: about 70 strips, new warnings made of blackthorn, and a guide for keeping warnings visible in a crowd. **Merged into `main`,** originals unchanged. Nothing is in the game yet.
- Every final strip was opened and measured against the order. All fit.
- **One correction:** the vėlė's blow must leave the gap behind her open. The mistake was in Claude's order.
- **Not merged, because newer versions replace them:** the first two samples and the first Blackthorn set. Their branches stay.
- ChatGPT's files say that the director chose Hoarfrost, Blackthorn, its seven variations, and the two ways of keeping warnings visible. The final word comes in the game.
- **Not checked:** nothing was seen in the game or in motion, only on boards.
## 2026-12-27 · Claude · 42 new sound effects

- The director asked for as many new sound effects as code can make simply, and chose them on a listening page in two rounds. 29 were good at once. For 13 the director picked one of three new versions.
- They are made by [`sounds.py`](../MonoGame/Tools/sounds.py) and lie in `MonoGame/Game/Assets/Sounds/`. Volumes, the number of takes and the shortest gap between two are in `sounds.json` there.
- **The game now plays them.** 13 moments were silent before: a stopped blow, freezing, steam, lightning from the sky, the jar breaking, acorns, amber, bread, level up, healing, low health, victory and defeat.
- **Claude's choices:** healing is heard from 5 points up, because lifesteal heals all the time. The heartbeat starts below a quarter of full health. 32 sounds may play at once, before 16, because the new ones ring longer.
- **Changed on the way:** the sounds of the fight stop when a card choice opens, but the sound of the level or the find is now heard.
- **Not replaced:** Sutartinė, the shout, wind, rain, fire, distant thunder, the click before a crossbow shot or a leader's blow, and the interrupted prayer.
- **Checked:** length, loudness and clipping by measuring, and the grammar of the changed code. **Not checked:** nothing was built or run, and nobody has heard the sounds in a real fight.

## 2026-12-27 · Claude · Numbers checked against four recorded runs

- The director sent the game's own record: three losses, at 1:37, 3:10 and 5:54, and the full run. The table is in [the rules](../docs/GAME_DESIGN.md).
- **The first minutes were about to become too hard.** Milder now: the first marshal is as tough as the old carrier, the first spirits have 2.5 times their old health instead of 3 and strike a third harder instead of half, the first level costs 7 XP instead of 8, and one rank of lifesteal gives up to 1.5 HP a second instead of 1. The late values stay about the same or rise a little.
- **Evil Eye** strikes two enemies instead of one. By calculation it was one of the weakest weapons against a crowd.
- **Livonians left alone:** in the first minutes 77% of the soldiers are Livonian, so three deaths to them say nothing.
- **Left for after playtest 05:** song and drum, which stop whole crowds. One run is too little to weaken them again.
- **Not checked:** all of this is calculated, nothing was run.

## 2026-12-27 · Claude · Numbers checked against a full run

- The director sent the end screen of a full 15 minutes on playtest 04 (level 25, 608 amber, 771 HP by lifesteal, 90 hits taken). The numbers are in [the rules](../docs/GAME_DESIGN.md).
- **Amber:** the marshal and new boxes would have shortened the tree from about 81 such runs to about 65, and to fewer than 50 with the amber upgrade. Soldiers now drop it from every 25th instead of every 15th, and the upgrade gives 10% a rank instead of 15%.
- **Lifesteal:** about 6,000 enemies give one rank more than the whole limit of 2 HP a second. One rank now gives at most 1, more ranks 2, and there are two ranks in a run instead of three.
- **Levels:** left as they are. The same run would end at level 20 instead of 25.
- **Not checked:** all of this is calculated, nothing was run.

## 2026-12-27 · Claude · General upgrades for the hero

- The director asked for them (64). Damage, attack speed, area, health, lifesteal, walking and pickup range were already there. **New:** critical hits, healing over time, protection, a faster dash, more experience, more amber.
- Their cards now say "For the hero" and which rank it is. The pause screen shows the new values.
- Their numbers moved from the code into `balance.json`.
- **Not checked:** nothing has been built or run.

## 2026-12-27 · Claude · Second feedback on playtest 04

- **Night spirits (60):** about three times their old health in the first night and five times in the second, half again as much damage, half the stagger. Fewer come at once: 8 to 10 in the second night instead of 13 to 15. Their warning is drawn during the whole wind-up, and the blow lights up the ground it strikes. They are worth more experience.
- **Spirits spread out (63):** they come one by one over about half a minute, each from another side, instead of in one bunch.
- **Trees and huts (61):** what stands in front of an enemy covers part of him. Health bars, marks and warnings stay on top. The hero is covered much less. A tree no longer fades because an enemy is behind it.
- **Acorns and amber (62):** four sizes each, by value. The new drawings are in order A-003. Until they arrive, heaps of the old ones serve as stand-ins.
- **Not checked:** nothing has been built or run. How the covering looks, and what it costs in speed in a large crowd, must be seen on a screen.

## 2026-12-27 · Claude · First feedback on playtest 04

- The director is still testing. His first four points are programmed (56 to 59).
- **Rake:** on the screen, acorns start slowly and gain speed. From the edge of the screen they need about two seconds. Before, most were there in less than one.
- **Levels:** each costs 35% more than the last instead of 25%. Level 10 to 11 costs 119 instead of 60.
- **Cards:** a support says what it rules out, on its weapon or in the whole run. The game works it out from its rules, so a new support needs no text.
- **Marshal:** he replaces the footman with the sword. He comes after 20 seconds and then about every minute, stronger each time. There is never more than one of him.
- **On trial, not decided by the director:** new boxes appear out of sight. He asked whether they do. They did not.
- **Not checked:** nothing has been built or run. New rule checks are written and wait for his yes.

## 2026-12-26 · Claude · Order A-003: new effects

- The director asked for new pictures for weapon effects, damage, elements, supports and attack paths, for the next test. [The order](../art/ORDER.md) starts with a sample of five.
- The list comes from the code: only effects the game shows, with the ground each one really hits. The [size guide](../art/guides/A-003/sizes.png) shows this at true size.
- **Claude's reading:** "attack path" covers both the paths of the player's weapons and the enemy warnings that have no drawing yet.
- **Added an hour later,** also asked for by the director: four acorns and four pieces of amber by value, and one blow for each night spirit. The sample stays the same. The values are Claude's proposal.
- **For Claude when the art arrives:** draw effects at 1280 × 720, turn the conditions into icons beside the health bar, and lay the rings and lightning from joined pieces. Nothing in the game changed yet, and nothing was tested.

## 2026-12-26 · Claude · Playtest 04: supports by type of weapon

- The director said yes to building it, checking it and making playtest 04. It replaces playtest 03, which nobody had played. Playtest 03 stays in the history, commit `6158911`.
- **All rule checks passed,** without a warning in the build. A new check looked at 3,878 offers for all ten heroes: each one fits the weapon it names.
- **Moving the numbers out of the code changed nothing:** the checks ran before and after the move and gave the same results.
- **The long fight** with a hero who cannot be hurt: at most 124 enemies at once, 163 before. 596 amber, 643 before.
- **Heroes who only walk in a loop** die after 25 to 43 seconds. Rimgaila again killed only 3 enemies.
- **Seen in pictures at 1280 × 720:** 30 scenes, with the [new cards](../art/screenshots/playtest-04/cards.png) and the [arsenal](../art/screenshots/playtest-04/arsenal.png). The input checks passed too.
- **Not checked:** nobody has played it. It never ran on Windows. The automated player that dodges was not run.

## 2026-12-26 · Claude · The weapons in numbers

- The director: "each weapon should have a table too with damage values, speed and type and other needed values". It is in [GAME_DESIGN.md](../docs/GAME_DESIGN.md#the-weapons-in-numbers--proposed).
- Damage and speed were already in `balance.json`. Reach, size, number of targets, pushes, durations and limits were spread through the code and are now beside them. No value was meant to change.
- **Corrected:** the data said 55 stagger for the Wake Drum, while the game used 36. Now both say 36. The text of Sutartinė promised 9 tiles, the game gives 7.5.
- Built and checked later the same day, see above.

## 2026-12-26 · Claude · Each weapon has its own supports

- The director: "not all supports should fit all weapons, so the table from which we get the choice should only roll those that fit current weapon(s) in the run" (decision 55).
- **Already so:** offers came only for weapons in the hand, and the card named the weapon. **Wrong until now:** eleven of the 42 supports fitted anything. Of all the pairs of weapon and support, 179 remain instead of 225.
- **Now:** a support asks for a kind of weapon. New is the kind *sharp*: spear, pitchfork, arrows and stings. So a hammer no longer draws blood, and a jar no longer pierces. A weapon added later only states its kinds.
- **Found on the way:** Battering Ram was offered for the Wake Drum but never pushed anything there. Raincaller was offered for the Rain Jar, which already makes everyone wet. Neither is offered now.
- **New pairs:** Raincaller and Walking Coals on spear and pitchfork, Ilgesys and Tyla on the Evil Eye. For the Evil Eye and Omens, Ilgesys now costs two tiles of reach, as its text says. For Omens it was free before.
- **Clearer:** the card says "For Hammer Blow" and shows that weapon's icon. The arsenal says whether a support fits, fits with help, or does not fit.
- **Thin lists:** Evil Eye and Aukuras have 7 each, Omens 9. The strongest weapons have 19.
- The lists were first calculated from the data files. Built and checked later the same day, see above.

## 2026-12-26 · Claude · Playtest 03: the new art is in the game

- The director said yes to building and checking the version with the art, after the new rules.
- **Used:** all ten heroes with 72 poses each, all 24 enemies, the knights' charge, the priests' prayer, Giltinė's appearance, twelve warnings, twelve weapon icons, four patron portraits and wide paintings, and Skirgaila's new menu painting. The originals are in `art/source/`. `MonoGame/Tools/figures.py` puts them into the game and can be run again.
- **Delivered but not used:** the standard bearers' rally strips, because the strike has priority at that moment. The four-knot prayer signal, replaced by the healing circle. The tall patron paintings and the dialogue portraits, because no screen shows them yet.
- **ChatGPT's two corrections are accepted.** The sticks read as sticks, and the exhausted knight kneels.
- **Figures are drawn at 1280 × 720,** the ground and the effects still at half of that. The old sprites left the game folder. Copies are in `art/concepts/`.
- **The pose fits the blow:** a hero raises the starting weapon shortly before it strikes. Another weapon shows its pose only while the starting weapon rests. This is Claude's choice, and the times are in `figures.json`.
- **The patron screen** joins two of ChatGPT's boards: portraits on the left, the large painting of the patron being looked at behind them, and only his text below.
- **Corrected:** the Wake Drum's card promised 55 stagger, the game gives 36. Giltinė's rescue heals the full 40%, also during Sickness. The texts of all four patrons say what the game does. The Teutonic footman has a shortsword. Žemyna's bread is no longer offered when it can no longer be eaten.
- **Plain stand-in:** the carrier of a weapon is a normal footman with a simple sword on his back and a gold mark. He needs a drawing of his own.
- **Checked:** the build, all rule checks with one new one for Giltinė and Žemyna, the input checks for the first time, and 30 pictures at 1280 × 720.
- **Not checked:** nobody has played it. Movement was only seen in still pictures. It never ran on Windows, and the speed with 160 enemies is unknown.

## 2026-12-26 · Claude · The new rules pass their first check

- The director said yes to building and checking pull request 3. It built without errors or warnings on the first try.
- **One rule check failed, and the mistake was in the check:** it counted the minions of a new swarm in the sixth of a second when the old ones are gone and the new ones not yet there. It now looks earlier. The game was right.
- **Found by the check:** the 15-minute fight has about 6,000 enemies. That would have brought far too much amber. Every fifteenth soldier now drops one instead of every fifth: 643 amber in the check, with a hero who could not be hurt.
- **Third run: everything passed,** also all 24 enemy types in the 15-minute fight. At most 163 enemies on the map at once.
- **For balance later:** a hero who only walks in a loop dies after 25 to 48 seconds, in playtest 02 after 25 to 108. Rimgaila killed only 3 enemies before that, all others at least 30.
- **Not checked:** the menus, the drawing, the speed on a real computer, the automated player that dodges, and whether it is fun.

## 2026-12-26 · Claude · Priests heal a circle

- The director: "what if priests did aoe healing instead?" The thread to one patient is gone. A priest now kneels when a wounded soldier of his Order is near, and a circle opens around him in one second. Everyone wounded inside is healed twice a second.
- **The two Orders differ:** Livonian 4.5 tiles and 3 health each time, Teutonic 6 tiles and 2 health. Two circles on one soldier do not add up.
- **How to stop it:** any hit by a weapon breaks the prayer, also stagger and ice. Then he cannot pray for 4 seconds. He does not run away while he prays. Burning, poison and bleeding do not break it.
- It is on trial, not a decision with a number. The numbers are guesses.
- **Checked, without running the game:** the data files and the changed lines by eye. The rule check for priests was rewritten and waits with the others. **Not built, run or played.**

## 2026-12-25 · Claude · The tree becomes a long-term goal

- The director found the first prices far too cheap (50). Now 50 amber for the first step, 1,040 for the twentieth, 2,970 for the last, 49,020 in all. That is about 100 good runs, if a good run brings home 500 amber. The 500 is a guess: the automated player now prints the amber of each run, so that it can be measured.
- Points from playtest 02, at most 18, count as the first and cheapest steps. They never skip the expensive end.
- Large sums are written as 12,400 and fit on the screen up to 999,999. The saved file holds up to two thousand million.
- **Checked, without running the game:** prices and text widths by calculation. **Not built, run or played.**

## 2026-12-25 · Claude · Amber pays for the lasting tree

- The director: "lock in amber for skills" (49). All amber left after a run comes home, also from a lost or abandoned one. The first step costs 20, each further one 5 more. Points from levels are gone.
- A step given back stays paid for. Points earned before count as steps already paid for.
- New offers in the same choice now cost 5, 10, 20 and so on. The first one in a fight is still free.
- Heavy Purse gives 4 extra amber instead of 10, because amber now lasts.
- **Saved progress:** `oak-v2.json` gets one new line for amber. No released build has written that file yet. `oak-v1.json` is still read once and never changed.
- Earning heroes is parked. The director leans towards completing levels or achievements.
- **Checked, without running the game:** data files, texts and their width on the screen. New checks for prices, saving amber and paying wait with the others. **Not built, run or played.**

## 2026-12-25 · Claude · Weaker strong builds, crossbowmen, spirit waves

- **Weaker (47):** Pierce costs 15% damage, Chain and Split Shot 20%. A song or drum front hits its first three enemies in full instead of four, then fades faster and further. The answer has 60% instead of 72%, supporting fronts 50% instead of 65%. The drum's stagger, the seventh voice and the bonus of a crossing now fade in a crowd too. Before, they did not.
- The damage prices of all supports moved from the code to `balance.json`, and the wave numbers with them.
- **Crossbowmen (48)** choose a place 8–10 tiles away, with a clear line and soldiers in between, and shoot from there. **Night spirits (48)** come as a wave of their own, every fourth patrol in the dark. Single spirits among soldiers are gone. The short fight changes in the same way.
- **Idea [C-006](../design/ideas/C-006-heroes-to-earn-and-amber-to-keep.md):** heroes to earn and amber for the tree. Written only.
- **Checked, without running the game:** the strength of the builds on paper, the data files and the texts. Three new rule checks wait with the others. **Not built, run or played.**

## 2026-12-25 · Claude · The tree also accepts new weapons

- The director asked what happens when weapons are added later (46). 98 steps need no weapon. Of the other 52, about a dozen looked for Angry Swarm, Sutartinė, the Wake Drum, Spear Thrust or Aukuras by name in the code, and all of them named weapons in their texts.
- Now every step asks for a kind of weapon, or for something that a weapon or support brings. The "Only works with" text is put together from the weapon data. Texts about bees in the tree now say minions.
- Two weapons with minions would now each have their own limit of living minions. With one, as today, nothing changes.
- A new weapon still needs its own attack in the code, numbers, a picture and a sound. Its kinds go into `rules.json`.
- **Checked, without running the game:** every step has at least one weapon or support that wakes it, and the changed lines were read against today's twelve weapons, which should behave as before. A new rule check adds two made-up weapons and waits with the others. **Not built, run or played.**

## 2026-12-25 · Claude · The tree is no longer tied to heroes

- The director wants to add heroes later (45). The ten hero starts and the separate trees are gone. There is one tree for all heroes, and six gates to begin at. No step names a hero any more.
- **Saved progress:** nothing is lost. The version with separate trees was never built, so no such save exists. Points still come from `oak-v1.json`. A save also survives when heroes are added later, if they are added at the end of the list.
- **Checked, without running the game:** in the data file every gate reaches all 150 steps, and no shortest road to a keystone needs a weapon step. **Not built, run or played.**

## 2026-12-25 · Claude · A harder game, part 4: one connected tree

- The director chose the new tree before a build (44). The six branches are now one web of 150 steps, with a start for each hero: [picture and details](../design/ideas/C-003-one-connected-tree.md). The tree has its own data file, `tree.json`.
- The prepared builds have new trees with the same talents, now with the small steps on the way.
- **Saved progress:** the new version writes `oak-v2.json` and reads the points of `oak-v1.json` once. Learned steps come back as free points. The old file is not changed.
- **Checked, without running the game:** in the data file every hero reaches all 150 steps, and no shortest road to a keystone needs a weapon step.
- **Not checked:** nothing was built, run or played. The screen was only drawn from the data. New rule checks wait.

## 2026-12-25 · Claude · A harder game, part 3: clashes, imitations and distinct enemies

- **The director was right about the two conversions.** The game only looked at one weapon at a time, so the second conversion could still be offered for another weapon. Now there is one conversion in a run (42).
- **Weapon abilities without the weapon:** six causes found and changed, the largest being the keystone Wrong Choir, which let every striking weapon sing. All 42 supports and 72 tree steps were read through: [C-005](../design/ideas/C-005-a-weapon-keeps-its-signature.md).
- **Six ranks behave differently (43):** footmen close a circle, spearmen hold you at the point, shields stop arrows and thrusts from the front, knights charge and are open afterwards, standards drive the soldiers around them, priests heal through a thread that you can cut.
- **Guesses:** all numbers of these behaviours. They are in `trial.habits` of `balance.json`.
- **Not checked:** nothing was built, run or played. New rule checks for all of this are written and wait.

## 2026-12-25 · Claude · A harder game, part 2: the 15-minute fight

- The director chose one unbroken fight (decision 41). It is now the first choice in the menu. **Tab** switches to the road and the 4-minute fight, which keep their own schedules.
- Every one of the 24 enemy types has a place in it, also the Marshal of the Livonian Order, who never appeared before. The two masters come last.
- **Guesses:** who comes when, half of the night patrols bring a spirit, enemies end 25% tougher, and there is no healing or added weapon power between the phases.
- **Not checked:** the director answered "not now" to a test, so nothing was built or run. A rule check that counts all 24 types is written and waits.

## 2026-12-25 · Claude · A harder game, part 1

- The director's direction is recorded as decisions 33 to 39. Plan, milestone, outline, brief and open questions follow it.
- **Changed in the game:** experience per level grows by 25% each time, starting at 8 (before: 6, then 3 more each time). Reinforcements and patrols grow every minute through the whole road (before: only until the fourth minute). A big soldier drops a choice of three weapons the hero does not hold (before: one random weapon).
- The numbers are in `balance.json` and are Claude's guesses. Calculated, not measured: a first fight ends near level 15 instead of 21, a whole road near level 25 instead of 46. Lower levels also mean fewer points for the lasting tree.
- **Smallest version chosen:** one of the three weapons must be taken, without a redraw. To refuse, leave the drop on the ground.
- **Stand-in picture:** the drop on the ground shows the possible weapons in turn. No new art was needed.
- Three proposals written: conversions, the tree, distinct enemies. The director answered the first the same day (decision 40): a weapon converts its damage only once, as today.
- **Not checked:** nothing was built, run or played. The saved results in `MonoGame/TESTS.txt` and the build in `playtest/` are still from playtest 02.

## 2026-12-25 · Claude · The same workflow as in the RTS, and an archive

- The director approved the way of working and wants it exactly as in the RTS (decision 30). The workflow, Claude's instructions and the guides for the manager and the code reviewer are now the RTS texts, changed only where this game differs. Added: an outline of the whole game, version 0.1, and the pictures folders of the RTS.
- Old material moved to `archive/` (decision 32). Nothing deleted. The repository stays public (31).
- **The director has played the 4-minute fight several times: it works and is playable.**
- **Checked, with permission, one run on GitHub:** the game builds and all rule checks pass. The results are the same as the saved ones, number for number.
- **Checked in the files:** all 1,471 files matched the checksums of the export before the move. All links work. The tables for heroes, enemies, attacks and weapons match the game's data, except the Wake Drum: the data says 55 stagger, the game uses 36. That was already known, see [open questions](../docs/OPEN_QUESTIONS.md). No passwords or e-mail addresses were found in readable files. All 17 old packages can still be rebuilt.
- **Not checked:** the automated player that dodges, the graphics, and the game on Windows were not run by Claude.
- **Open:** what comes first, ChatGPT's scheduled task, and how the fight felt.

## 2026-12-26 · Claude · Second review of ChatGPT's art

- ChatGPT delivered all six points of A-002 and the patrons Perkūnas, Velnias and Žemyna. By its note, the director chose the yellow cloth "02 Weld" for Skirgaila.
- **Two comments** in [`art/ORDER.md`](../art/ORDER.md): the sticks of Omens still look like a hand, and the exhausted knight still looks ready to stab. The build does not have to wait for them.
- **Found by ChatGPT, confirmed in the code:** the texts of Perkūnas and Velnias do not match what the game does. To be corrected.
- **Checked:** pictures looked at, cells measured. **Not checked:** nothing is in the game, and the art is not merged.

## 2026-12-26 · Claude · Review of ChatGPT's art

- ChatGPT delivered A-001, all ten heroes, all 24 enemies, warnings, and the first patron, Giltinė. Claude's comments are in [`art/ORDER.md`](../art/ORDER.md), as the director asked.
- **Checked:** the main pictures were looked at, and the cells of all sheets measured. **Not checked:** nothing is in the game, and the art is not merged. The final files come to `main` with the build.
- **The director answered the same day:** yes to charging and exhausted knights and to a new book for the priests. Priests should heal an area. Skirgaila gets patterned cloth in other colours, first as a sample. The sticks of Omens are redrawn now, for all ten heroes, and their effect is adapted later. Giltinė and the other patrons also get a wide painting. This is order A-002.
- **Missing:** the patrons Perkūnas, Velnias and Žemyna, and a charging and an exhausted knight for the next version.
- **Found by ChatGPT, confirmed in the code:** Sickness lowers Giltinė's healing from 40% to 28%, against the game's own text. To be corrected.

## 2026-12-25 · Claude · First art order

- ChatGPT delivered two artbooks on its own branches, Herkus and the twelve weapons. They are not merged yet.
- The director said yes to three corrections: a longer, thinner ferry pole, enemies as finely drawn as Herkus, and thicker prongs on the pitchfork. They are order A-001 in [`art/ORDER.md`](../art/ORDER.md).
- **Changed the same day:** the director wants the enemies redrawn later. They were taken out of A-001, which now holds only the pole and the pitchfork.
- **Guesses:** the sizes in the order.
- **Checked:** the pictures were looked at and the weapons measured.
- **Open:** full poses for every weapon, or only for each hero's starting weapon.

## 2026-12-25 · Claude · The RTS workflow, first version

- Written, as a draft for the director: the shared workflow, instructions for Claude and ChatGPT, plan, first milestone, director's page, ideas board, window, art order, guides for the manager and the code reviewer, the pull request form and a check that GitHub can run when someone starts it by hand.
- The director decided that the game's checks run only with permission (decision 29).
- **Not changed:** the game, its numbers, its art, and all old material. Nothing is scheduled.
- **Checked:** links between the documents.
- **Not checked:** the game was not built and its checks were not run, because testing needs the director's yes. The new GitHub check has therefore never run.

## 2026-12-25 · The project comes to GitHub

- Playtest 02, its source, the design record and all original art were exported in one commit, `d4fbcbc`. Older history is in [`history/`](../archive/history/packages.tsv) and [docs/EXPORT.md](../archive/EXPORT.md).
