# T-002 · First order: the Mead Barrel, Morė and the Cuckoo
STATUS: OPEN. On 29 December 2026 the director allowed **only the drawing for now**. ChatGPT has drawn all of it, [review in A-007](../../art/ORDER.md). **Programmed on 31 December 2026** together with the other nine (130). The numbers in the game are higher than here, see [the table](../../docs/GAME_DESIGN.md#the-joined-weapons--proposed)

The director chose these three on 29 December 2026 (107), the barrel first. The rules for joining are decided (103). **The numbers here are Claude's guesses**, except those with a decision, and will stand in the data file.

## What you will see

1. Two of your weapons are at level 5 and belong together. The game stops and shows one card: both old weapons, the new one, and what happens to each support.
2. You take it, or leave it for later. In the pause you find it again.
3. The old weapons are gone. The new one is there, complete, and one place is free for a new weapon.

The pause also shows what each of your weapons could become and what is missing. When a marshal offers weapons, a card says if it is the partner of one you carry.

## The three weapons

| | The Mead Barrel | Morė | The Cuckoo |
|---|---|---|---|
| **From** | Angry Swarm + Rain Jar | Pitchfork + Aukuras | Omens + Evil Eye |
| **How often** | Every 4 seconds, into the thickest crowd within 10 tiles | **Every 10 seconds (108)**, one at a time, 5 tiles away in the thickest crowd | Always flying, one loop in 4 seconds, 5 tiles round you |
| **What it does** | Bursts, 3 tiles wide to each side. The mead stays 4 seconds. Whoever stands in it is drunk, and 2 seconds longer | Ordinary soldiers within 8 tiles go for her instead of you. For 3 seconds she only lures. Then she burns upright for 3 more and still lures: whoever is within 3 tiles, or comes there, catches fire. Then she falls. *Changed on 29 December: the director chose this with ChatGPT, see [Morė burns for three seconds](../../art/concepts/A-007/More-02/README.md)* | Eight calls in a loop. At each one everybody within 2 tiles below her gets a notch. When the loop closes, all with a notch are struck, harder for each |
| **Who is immune** | Commanders and spirits are hurt by the burst but stay sober | Commanders and spirits ignore her, but her fire can hurt them | Nobody |
| **Kinds, for the supports** | Thrown, area, ground | Flame, area | Curse, area |
| **Supports that must move** | Those only for helpers, such as Brood Comb | Those for close weapons, heavy blows and blades, such as Iron Tines | Staring Match and Bad News Travels |

## What Claude found in the code

- **Drunk soldiers must hit harder than they do now.** The confusion we have makes a man hit one friend once, at the moment when he would have hit you, with his own small damage. A footman does 10 damage and has 72 health, so he would need 8 blows for one friend. So a drunk man's blow counts as damage of the barrel, and he turns to his neighbour at once.
- **Morė is the largest piece.** Today every soldier knows only one target, the hero. A second target touches walking, aiming and shooting. That is why she comes after the barrel.
- **The Cuckoo is the smallest piece.** Curses and marks exist.
- **Moving supports is mostly there.** The rules already know which kinds a support fits. New is moving them, and the choice of three when one cannot move.

## Who does what

| Step | Claude | ChatGPT |
|---|---|---|
| **1** | Programs the joining, the card and the barrel, with plain shapes | Draws **one sample**: the cask in flight and the puddle with its froth |
| | **The director looks at the sample** | |
| **2** | Programs the Cuckoo and Morė | Draws the rest of the list below |
| **3** | Puts the art in, finds three sounds: the burst, straw that catches fire, the cuckoo's call | Reads the new code once, eight findings at most |
| **4** | Builds, when the director allows it | |
| **5** | Plays three short runs, one for each weapon | Plays the same three runs |
| **6** | Writes one page: where both agree and where not | |

**The test is equal and small.** Same hero, same start and same three runs for both, five minutes of fight each. For this Claude adds a practice start: two weapons are at level 5 from the beginning. The director can use it too, because in a normal run an evolution comes after 7:40 at the earliest. Each run answers three questions: does one see what it does, does one play differently because of it, and is it too strong or too weak?

**When:** the drawing of the sample now, everything else after playtest 08, so that one can tell which change did what. The lasting tree stays a separate piece of work.

## What ChatGPT draws

**All delivered on 29 December.** Morė came differently from the table: no strikes, but 45 pictures of standing fire.

Same look and light as the [drawings so far](T-002-joint-list.md#revised-concepts-for-claude), seen at game size, one tile is 32 pixels. No further animals, no long animations.

| | Picture | How many poses | Size of a cell |
|---|---|---|---|
| **Sample** | The cask in flight: squat, iron hoops, tumbling | 8 | 40 × 40 |
| **Sample** | The puddle: honey and amber, uneven cream froth at the edge, a split half floating in it. It must not look like the Rain Jar's water, also at night | 8, a loop | 224 × 224 |
| | Bubbles above a drunk man | 4 | 32 × 32 |
| | Morė rises: the mask lands, straw flies up round it | 5 | 160 × 144, feet at 80, 128 |
| | Morė stands and strikes to the right. The game mirrors it | 2 and 4 | the same |
| | Morė burns and falls | 5 | the same |
| | The Cuckoo: the six poses exist. Deliver them as game art | 6 | 56 × 56 |
| | An icon for each of the three | 3 | 64 × 64 and 32 × 32 |

The swaying of drunk soldiers, the notches and the marks of the call are made by the game. If a picture is missing, the game shows a plain shape.

## What is still open

- The numbers, until somebody has played.
- Whether Morė makes the hero too safe. She stands for 6 of 10 seconds, nobody can tear her down early, and commanders keep coming.
- Whether three evolutions among twelve weapons are met often enough in normal runs. Many runs will not see one until there are more.
