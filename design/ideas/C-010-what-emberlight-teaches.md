# C-010 · What Emberlight teaches us
STATUS: OPEN. Proposals only, nothing is programmed

The director, on 28 December 2026: *"review how emberlight is doing, they have a pretty fleshed out skill tree system. also scan for anything else that could inspire a good feature or optimization for us"*.

Claude read the public repository of [Oruun Sleeps: Emberlight](https://github.com/zamanegames/emberlight) at version 0.95 (commit `29fea18`): its pages, its tree data and its change list. **Claude did not play it.** It has no general licence, so we borrow ideas only: no code, text or pictures.

- **Problem:** in our tree most of the exciting steps sleep until the right weapon turns up, and all three keystones can be reached early.
- **What you see:** you choose how your dash works before the run, and it works from the first second, with any hero and any weapon.
- **Touches:** 44 to 46 and 50, and the open question in [T-004](T-004-tree-for-evolutions.md). It changes no decision.
- **Smallest test:** two dashes in the tree, one run with each.
- **Cost:** Code S for two dashes, M for six · Art S
- **Cuts:** nothing yet. Part 3 below would replace some small steps.

## How Emberlight is doing

It is a turn-based role-playing game for phones, not a crowd fighter. It is also made by a director, Claude and ChatGPT.

- **Fast and complete:** first version on 14 November, 0.95 today. It can be played to the end: 12 bosses and a last one, 105 pieces of gear, a village.
- **Its own weekly scores** rose from 4.4 to 6.7 out of 10 by 22 December. Those are its AI's marks, not players' opinions.
- **The big tree is brand new.** The version with 150 talents came on 28 December. It grew from 12 talents to 33, then to 150. Its director has not yet judged the builds, and all numbers are first values. **So the design is worth studying, but nobody has shown that it is fun.**
- **Its last full test** was seven versions before the tree, played by a program. It has not been checked on a real phone since version 0.43.

## The two trees

| | Emberlight | Ours, from `tree.json` |
|---|---|---|
| Size | 150 steps, about 28 points | 150 steps, 40 can be learned |
| Strongest steps | 12 in six pairs. You take one of a pair, the other closes | 12 keystones, any three |
| What they change | **A move the hero already has.** Each names its price | Mostly **a weapon you may not find** |
| How deep | 11 steps on that side first, so one or two in a game, never three | The first after 6 steps, three after 14 |
| Small steps | Half have a condition you play for, such as "+8% on a burning foe" | All 78 are plain. There are only nine different ones |
| A new toy on the way | The first strong step of a side teaches its move. You carry one | None |
| Taking steps back | Costs gold, after a quest. The great choice stays for good | Free. **Ours is better for trying builds** |

**Two things Claude counted in our own tree**

1. **Eleven of our twelve keystones need a certain weapon or support.** Only *Inland Sea* always works. With nothing but her bow, Austėja wakes one keystone, and none of the 52 steps that need something. Krivis wakes one of each. You pay before the run and learn during it whether it was worth it.
2. **Three keystones take only 14 steps,** 3,900 amber, about 8 good runs. The other 26 steps cost 45,120 amber, about 90 good runs, and no new keystone waits there. The long goal (50) has its best moments at the start.

## What Claude would borrow, best first

**1 · Six dashes, one for each region.** This is Emberlight's best idea, fitted to our rules. *Break Away* is the one move that every hero has, so a step that changes it always works, names no hero (45) and no weapon (46). You know the ones you have learned and carry one. Examples, all open:

| Region | The dash | Its price |
|---|---|---|
| Song | Leaves an echo that draws nearby soldiers for a moment | Ready 1 second later |
| Forge | Knocks over whoever stands in the way | Shorter |
| River | Leaves a strip of water that slows | You are slower on dry ground just after it |
| Storm | Two short dashes instead of one | Less protection in each |
| Hive | Leaves smoke, and marksmen lose you | No damage from you for a moment |
| Graves | A shadow stays behind and takes the next blow | Costs a little health |

**2 · Keystones in pairs: one or the other.** Ours already stand in pairs, two in each region. Taking one closes its neighbour until you give it back, which stays free. The screen shows both side by side, each with its price in red, before you pay. Each keystone would also ask for about ten steps in its own region, so the third comes late and gives the 90 runs a goal. *Needs care:* nobody may lose steps already paid for.

**3 · Small steps you play for.** Swap about a third of the plain ones for steps with a condition that every weapon can meet: more damage just after a dash, while standing still, against someone who is wet, above 80% health. Emberlight builds each group from one step that **causes** something and one that **uses** it. That is the test for ours too.

**4 · Deeds that open a step.** Each boss in Emberlight gives a talent point the first time it falls. Ours could do the same once for each commander and each kind of night spirit. It gives a reason to hunt them, beside amber. It also fits the signs in way B of T-004.

**What this means for T-004.** Claude still recommends A, the smithy in the middle. Two things could be added: its last step becomes a choice, *a fifth place for a weapon* **or** *evolutions one weapon level sooner*, and the deeds of point 4 pay for part of it. Emberlight itself took its middle out, because what stood there had grown without being asked for. That is a warning to keep ours small.

## Other finds

| Find | For us | Size |
|---|---|---|
| **A heavy blow stops the picture for an instant,** and the camera jolts | We have neither. Only for a commander, a spirit or a marshal, never for ordinary soldiers, or 6,000 of them would make the game stutter. Drawing only, the rules do not notice. With a switch to turn it off | S |
| **"Take what it fought with":** each boss leaves something of its own | Our four stage commanders leave a little amber and nothing special. Each could leave one gift that only he has | M |
| **A bestiary that fills in** as you discover weak points | Our field guide shows everything at once. It could fill, and count as a deed | S |
| **A list of everything added without being asked for** | Many of our numbers and some mechanics are "Claude's choice". One page where the director says keep or out would end the searching | S |
| **Fewer leaves and raindrops when the picture slows down** | We have no such brake. The director saw no slowness in playtest 05. Worth having only if the great crowds of 07 stutter | S |
| **A check of every talent in a real fight,** in 8 seconds | Our checks prove that every step can be reached and has some weapon that wakes it. They do not try what each one does. A test, so only with the director's yes | S |

**Not for us:** talents that can never be taken back, gear in many slots, a village that must be fed. The first punishes trying things out, the others are for the campaign at the earliest.

## Order

Playtest 07 or 08 is played first. Then 1, as the smallest thing with the largest effect. Then 2 together with T-004, so that the tree is rebuilt once and not twice. 3 and 4 after that.

**Guesses:** every example, price and number of steps in the proposals. "Good run" means 500 amber, as in T-004. The counts of our own tree are exact.

## ChatGPT

## Claude

**Support** for 1 and 2. For 3 and 4 I would wait until the first two have been played.

## Director
