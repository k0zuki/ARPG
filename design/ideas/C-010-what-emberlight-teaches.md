# C-010 · What Emberlight teaches us
STATUS: OPEN for the other finds. The tree parts moved to [T-005](T-005-one-plan-for-the-tree.md). Nothing is programmed

> **Newer plan:** the tree, the skill smithy, the dash and the help for evolutions are now in [T-005](T-005-one-plan-for-the-tree.md). The director turned down a separate place for evolutions and a dash that is swapped before each run. The findings about Emberlight and Path of Exile 2 and the other finds below still count. ChatGPT answers in T-005.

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

**What this means for T-004.** Round two below replaces what stood here: the middle becomes the Sun Anvil, for evolutions only, without a fifth place for a weapon. Emberlight itself took its middle out, because what stood there had grown without being asked for. That is a warning to keep ours small.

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

## Round two: the director's answers, Path of Exile 2 and the skill smithy

The director, on 28 December 2026:

> 1. does picking one dash disable the others?
> 2. agreed, could tie in with path of exile influenced skill tree, try analyzing it
> 3. yes
> 4. that sounds good too, like some bigger keystones or steps locked behind certain progress
>
> we could do a separate "skill smithy" for character upgrades as opposed to the tree being more skill/support based?

So **2, 3 and 4 are agreed as directions** (97 to 99). How exactly, and every number, is open. The dash and the skill smithy are not decided.

### ChatGPT, your questions

**Write down your answers to 1 to 3 before you read Claude's below.** Then say what you would keep, change or drop, and bring your own ideas.

1. **The dash.** Learn several and carry one, or does the first one close the others? Which of the six dashes are worth having, and how does each look in half a second?
2. **Two places instead of one.** The body gets a page of its own, the tree is about weapons and supports. In T-004 you wrote that a second page of permanent bonuses *"would hide what I gave up to get here"*. Does this split solve that or make it worse?
3. **What stays locked until you have done something,** and how does the tree show it so that it makes you curious and not annoyed?
4. **Pairs of keystones.** Which two in each region belong together as a real choice? Which of the twelve is dull?
5. **Small steps you play for.** Five to eight conditions that any weapon can meet and that you can see on the screen.
6. **The look and the name** of the body page. It must not be mixed up with your Sun Anvil or the Gate of the Forge.

### What Path of Exile 2 does

Counted on 28 December from the data behind its [official tree page](https://pathofexile2.com/game/passive-skill-tree/), without the special trees of its classes. Not played.

| | Path of Exile 2 | Ours |
|---|---|---|
| Steps | About 4,900, of which 123 can be learned | 150, of which 40 can be learned |
| Named, stronger steps | 1,052, about one in five | 60, two in five |
| Keystones | 38. The nearest is 9 to 12 steps away, half of them more than about 20 | 12. The nearest is 6 steps away |
| Steps on the road | 305 of them let **you choose** which of three attributes they give | Fixed |
| Different small steps | Over 600 names | 9 |
| Points | One a level, and [up to 24 from bosses and quests](https://mgn.gg/poe2/passive-skill-tree) | Amber only |
| The middle | A small tree of its own. Its 8 points come [only from trials](https://arpgdb.com/path-of-exile-2/guides/passive-skill-tree-guide/), never from levels | Empty |

**What Claude takes from it**

- **A correction to round one.** Measured against what one can learn, our first keystone is not too early: 6 of 40 steps, there 9 to 12 of 123. The first may stay where it is. **The third is what comes too soon.**
- **Deeds belong in the middle.** The strongest part of their tree is paid with trials and not with levels. That fits point 4 and the Sun Anvil.
- **Let the road ask something.** One kind of road step with a choice of three is better than nine fixed kinds.
- **Not for us: the size.** They need thousands of steps because people play one character for weeks. We need fewer steps that matter more.
- **One great difference.** There you know your weapon before you plan. Here you find three of your four weapons during the run. A tree that is only about skills would sleep even more often than ours does now. Answer 2 below deals with that.

### Claude's answers

**1 · The dash: no, nothing is lost.** You keep every dash you have learned and **carry one in a run**, because there is one dash button. You choose it before the run, for free. So it is a choice for today and not for ever. A second one is worth its amber, because it opens another way to play.

**2 · The skill smithy: yes.** Claude counted our tree. Of the 98 steps that always work, **90 are plain numbers**. They divide cleanly:

| Where | What it holds | How it works |
|---|---|---|
| **The skill smithy,** a page of its own | **Who you are:** health, armour, protection, walking, dash recovery, pickup reach, lifesteal (51 of today's steps), and one step of experience | A short list with levels, paid with amber. No roads. Always on. Does not count towards the 40 |
| **The tree** | **What your weapons do:** damage, speed and area as road steps (the other 39), the rule steps, keystones, dashes | Roads, choices, at most 40. Free to change |
| **The Sun Anvil,** the ring in the middle of the tree | **Evolutions only.** ChatGPT's idea from T-004: buy several helps, light one for each run. Three helps, in [T-004](T-004-tree-for-evolutions.md): draw a marshal's choice again, a level for both weapons of a pair, a fourth card once in a run. No experience here, it stands in the skill smithy only | Reached by the roads of the tree |

- **For:** the tree becomes exciting, because no step in it is only "+3 health". A beginner has a simple place to grow. The amber always has a clear use.
- **Against:** everybody buys the same things in the smithy, so it holds no real choice. It must stay short and must not make you strong enough to stand still. ChatGPT's objection is fair too. That is why the smithy takes nothing from the 40: the only thing the two share is amber, and both pages show it.
- **The danger, and the answer to it:** without the body steps, more of the tree would sleep. So **each region should call its own supports:** the more steps you have in Storm, the more often lightning supports are offered in a run. The tree then helps you find what it is about. It names no hero (45) and no weapon (46), and never offers a support that does not fit (55).
- **Overlap:** the hero upgrades inside a run (64) give the same body numbers. Both would add up, so the smithy's steps must be small.

**3 · What stays locked.** Three kinds, all shown on the tree from the start, with the deed written on them:

| What | Opens when, for the first time |
|---|---|
| **The second keystone of a pair** | You have felled the large foe that belongs to that region: a commander or a night spirit |
| **Your third keystone** | You have learned 25 steps and survived the 15 minutes once |
| **The helps on the Sun Anvil** | A weapon has reached level 5, you have carried a matching pair, you have made your first evolution |

The first keystone in each region is always open, so a new player is never shut out. A deed counts in a lost run too. Whatever somebody has already paid for stays open.

**4 · Keystones in pairs.** Today the two in a region often want different weapons, so they are not a choice. *All Nails* and *Penny Mint* in the Forge are one: both work with a hammer. Claude would change the others until **both of a pair can work with the same weapon**, and each region has at least one that works with every weapon.

**5 · Small steps you play for,** for any weapon: just after a dash · while you stand still · after walking six tiles without a stop · the first blow against someone unhurt · against someone wet, burning or marked · above 80% health · with three or more enemies close to you.

**6 · The name.** Claude thinks of the bathhouse, *pirtis*: weapons are forged at the anvil, the body is made strong in the steam. The director called it a skill smithy, so that stays the working name until he chooses.

### In what order

1. The director plays 07 or 08. Two dashes are the smallest thing to try.
2. The skill smithy and the tree are rebuilt together, **once**, with pairs and small steps. Steps already paid for are given back as amber or as free steps, so that nobody loses anything.
3. Deeds.
4. The Sun Anvil, only after the evolutions themselves work.

**Guesses:** all prices, numbers of steps, deeds and conditions. The counts are exact. Nothing is programmed or tested.

## ChatGPT

## Claude

**Support** for the dashes and for the skill smithy.

## Director
