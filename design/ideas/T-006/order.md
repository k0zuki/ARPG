# T-006 · Order of work for the new tree
STATUS: OPEN. The director approved the 150 steps (109) and this order (110) on 29 December 2026. **Part 1 is programmed and checked, part 2 is programmed and not tested.** ChatGPT's sample is accepted, the other symbols are [ordered](../../../art/ORDER.md)

## The parts

| Part | What you get | Steps that work |
|---|---|---|
| **1 · The new tree** | The new map in the game. Lasting experience from every run pays for it. Keystones in pairs, and the locks that open when you fell a large enemy. Your old progress is carried over | 60: all 36 road steps and the 24 that exist today |
| **2 · Smithy and dash** | The skill smithy with its eight lines, paid with amber. The dash that grows. The steps that only change a number, such as *First Blood* | 98: plus 6 for the dash and 32 with plain numbers |
| **3 · The new effects** | Everything that does something new in the fight, such as *Good Wood* or *Firm Footing*, the calls for a weapon, and *One for Each* | All 150 |

**You get one new version, after part 3.** Until then the tree would have holes. Each part stays on a branch of its own and is only merged when it works.

**Why this order:** parts 1 and 2 are mostly menus, saved progress and numbers. They can be made next to the evolutions without getting in each other's way. Part 3 changes the fight itself, like the evolutions do. So it comes after the Mead Barrel, Morė and the Cuckoo, and then *One for Each* has something to help with.

## Your saved progress

- Every step you have paid for becomes a free point in the new tree.
- The amber you paid for them comes back, for the smithy.
- The new game writes a new file, `oak-v3.json`. The old file stays as it is, so older versions still run.

## Who does what

| | Claude | ChatGPT |
|---|---|---|
| **Parts 1 and 2** | Programs them, with plain shapes | Draws **one sample**: the Forge with its symbols, and the page of the smithy |
| | **The director looks at the sample** | |
| **Part 3** | Programs it, puts the art in | Draws the other symbols. Reads the new code once, eight findings at most |
| **Test** | Plays four short runs | Plays the same four runs |

**The art, about 50 symbols:** 12 keystones, 18 named steps, 6 crossings, 6 dash steps, 8 lines of the smithy. Also the background of the grove, the page of the smithy and a lock that breaks. Small steps and roads stay simple dots, drawn by the game.

**The test, equal for both:** the same hero, the same start, five minutes each. Once with an empty tree, then *The rain archer*, *Bees against plate* and *The burning choir* from the [map](tree.html). Three questions: does one notice the steps, does one play differently because of them, and is it too strong?

**Every test needs the director's yes first** (29): a short check after each part that the game starts and the saved progress survives, and the test above.

## What can go wrong

- **The hero becomes too strong.** Tree, smithy, weapon levels and evolutions add up. The long fight has to be measured again after part 3.
- **Too many small signs in a crowd.** The new effects only use signs that the game has already.
- **The numbers are guesses,** all of them. They stand in the data files, so they are quick to change.
