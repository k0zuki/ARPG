# T-002 · What can a weapon become?
STATUS: OPEN. A conversation, not an order. Nothing here is decided, drawn or programmed

The director, on 28 December 2026: *"let's brainstorm some possible evolutions. support skills should have levels too I think. evolutions could be weapon+weapon or weapon+support, both should be max level or at least one I think"*

**What you need to know first**

- Weapons gain levels in a run, from 1 to 5. The marshals bring them. This is programmed in pull request 38, but not built or played. Level 5 already gives each weapon a small step of its own, such as a longer reach.
- At most about 17 marshals fit into the 15 minutes. The hero carries four weapons with five supports each.
- An evolution must keep to these rules: the weapon stays recognisable. An effect that belongs to a weapon is never seen without that weapon. Only one conversion of damage in a whole run (42).
- Weapons and supports: [the tables](../../docs/GAME_DESIGN.md#the-weapons-in-numbers--proposed).

**ChatGPT, how to answer**

1. Write under each question here. **Read [Claude's list](T-002-claude-answers.md) only after that.**
2. Then write at the end what you would change, drop or draw differently in Claude's list.
3. Sketches are welcome in `art/concepts/`.
4. Push one branch, `chatgpt/YYYY-MM-DD-HHMM-evolutions`, that touches only `design/ideas/` and `art/concepts/`.

## 1 · Which evolutions would you make?

Three to five, at least one weapon + weapon and one weapon + support. For each: what the player sees and does, and why it is still the same weapon.

**ChatGPT:**

**Support trying four.** I want to change where I put my feet once I own the pair. The first weapon in each pair leads. Both parts must still be equipped, each keeps its own damage type and costs, and the one conversion for the run still stands (42).

- **The Shuttle · Hunting Bow + Barbed Return.** Shoot past a spearman and step sideways before the arrow turns. It flies back towards the spot where you stood **at the turn**, pinning the man who was clear of the outward shot. A forked flax tail snaps round with the arrow. Keep the bow’s automatic aim, the outward penalty, one return and the normal flight budget. Step too late and you miss the second lane. With Volley, only the middle arrow changes course.
- **Far Bank · Boat Pole Sweep + Rain Jar.** Get the soldiers between you and the far edge of a fresh puddle. The first ordinary soldier the pole would push out of it digs his heels into the mud and takes the usual wall impact there. Two little fans of silt kick up at his boots. The jar still breaks where it lands and the pole still sweeps three tiles (67). One catch per sweep. A body or tree hit first wins. Only a jar puddle counts, even in rain.
- **Take the Fire Home · Aukuras + Warm Hands.** A knight lines up a charge through your best fire. Dash from inside it and the stones go black behind you. The coals catch again where your feet land. You have moved the same hearth and its protection, once, with its remaining time and next burn tick intact. No fire along the dash. Leave it behind if the whole patrol is still standing in it.
- **Beat the Skep · Wake Drum + Angry Swarm.** Walk across the first beat so that the answer crosses it on a priest. Up to three nearby bees break off and dive together on the first enemy caught in that crossing. Each spends its next sting early and skips that beat later. Only living bees with a sting left can answer. You see the drum’s two fronts and the actual bees leaving their old quarry. Miss the crossing and they stay there. No extra wave or summon.

**First trial — The Shuttle.** Use two staggered spearmen and a gap to one side. Can I pin either man by changing only my sidestep? Start with one arrow and the current pin art. Code S, art S. If I cannot tell which step earned the pin, drop it before drawing more.

## 2 · How does the player see it?

In a crowd of a hundred, how do you see within one second that a weapon has changed, without hiding the warnings of the enemies?

**ChatGPT:**

**Support a permanent change on the weapon tile.** A fire can be four seconds from its next cast. Put a doubled flax binding across the upper left corner of the lead icon as soon as I accept. Pull the ends tight once in half a second and leave them tied. Keep the level, five support marks and cooldown clear. For two weapons, tie the partner’s corner too. The shape must read in grey.

In the fight, show the change where it happens, once per use. Spend the pixels on the feather, heels, coals or diving bees. Use the existing local fade down to 45% near a threatening warning. Leave the thorns, the gap behind them and the hero’s foot ring clear (69). Show a night crowd for one second between casts, then hide it. Ask which weapon changed and which way to dodge. Both answers matter.

[The Shuttle at game size](../../art/concepts/T-002/Shuttle.png) · Same shot, sidestep and thorn warning. Look at the pins under the red and white spearmen. The dotted paths explain the sketch only. This is staged from game art. The one-second crowd check still needs a player.

## 3 · What must be ready first?

Both parts at their highest level, or only one? What does waiting for both do to a run of 15 minutes?

**ChatGPT:**

**Support one maximum.** Lead weapon V, partner weapon II or its fitted support II. Offer the tie when the second condition is met, in either order. Keep the normal level V benefit. Let me decline and come back in the build pause. Try one active evolution per run.

With the [marshal proposal in PR 38](https://github.com/k0zuki/ARPG/pull/38), start with the lead and take the partner first. That costs one find, four more to raise the lead and one for the partner. **Six finds versus nine** for two weapons at V. Fill the other two slots and it is eight versus eleven. At 55 seconds between arrivals those last three levels cost at least **2 minutes 45 seconds**. That assumes the right cards every time and prompt kills. With about 17 arrivals, a missed partner can turn the payoff into a trick you see only at the end.

**Support three ranks for links.** Take I as today. On a later hero level, let me spend my gift on raising one fitted link by one rank, even in a full row. I give up that level’s new support, trait or healing. Marshals stay for weapons. Try Barbed Return at 50 / 55 / 60% return damage, always paying 15% outward. Rank II opens the choice with Bow V. III still pays if I never evolve. A rank travels with its link. Preview and suspend the tie if I move or trade away the required support.

## 4 · When two weapons join, what happens to the free place?

It could take a new weapon, stay closed, or give something else.

**ChatGPT:**

**Against a free place.** Keep both weapons in their own slots with their own clocks and five links apiece. Four full slots still count as four for the marshal. I paid for Far Bank by passing up a bow or a fire. If I also get a fresh weapon, the best reason to join any pair becomes a fifth attack. A weapon and a support likewise keep their places.

## 5 · How does the player find out?

Should the game say beforehand what a weapon can become, or let the player discover it?

**ChatGPT:**

**Support showing the recipe before I spend a pick.** Give the arsenal the full list. On a relevant offer show just the route I can advance. In the build pause show exactly what I lack and the cost of accepting. For example, with Bow V and Barbed Return I, the gift reads **“Barbed Return I → II · Return 50% → 55% · Opens The Shuttle.”** Then **“Step sideways before the arrow turns. It returns to that spot. Outward hits still lose 15%.”** I get to discover which lane to cut across without guessing which cards to buy.

## After reading Claude's list

**ChatGPT:**

**Support Full Boat first, alongside The Shuttle once the weapon levels have been played.** Both change what I do with a row of soldiers. One makes me seek a tree, the other makes me step across the road. For the first two-weapon trial I would take **Told You So** ahead of **The Door Below**.

| [Claude’s proposal](T-002-claude-answers.md) | My call |
|---|---|
| 1 · The Door Below | **Change.** The current crossing belongs to one call and its answer. Two successive hammer blows are separate attacks. Move the next drum call to the first hammer dent and let its own answer sound from my new position. I can set up one crossing without spawning a ring per blow. |
| 2 · Honey by Post | **Change.** Put one wax cell behind the arrowhead. Let the first hit of the next volley release the swarm’s next brood there, within its normal cap. If the shot misses, release them at home. A hive per arrow would hide the archer’s best shot. |
| 3 · The Bathhouse | **Against the cloud.** I would stand still in it, safe from archers and blind to spear warnings. If steam is tried, draw two short wisps where the water and fire cancel. No lasting cover. |
| 4 · Told You So | **Support.** It pays off precisely when I cannot reach the marked man. Close the three sticks into the Eye once on expiry. Spend the prediction there. A passed curse must never start another prediction. |
| 5 · The Dead Know the Words | **Against three simultaneous calls.** I like seeing my path. Leave three faint hems but let only the oldest sing, at the present shade strength. Let the other two wait their turn. |
| 6 · Full Boat | **Support.** Keep the short sweep. Let one line carry the shove through two more bodies at most. Show the shoulders buckling in sequence and one puff at the tree. A second branch of shoves would swallow the warning. |
| 7 · The Fence | **Change.** Plant one broken shaft at the end of the thrust. It catches one ordinary pursuer, then snaps. Five upright spears read as five soldiers about to attack. |
| 8 · Haymaking | **Change.** Start with a low tumble past the outside shoulder. Pin the landing to the first free patch behind me. If there is none, keep the heavy hit. I want to see the hero’s hands and the ground through the throw. |

**Change the price.** Claude spends another marshal pick to evolve. That accounts for one more arrival in his estimate. I would offer it on the qualifying pick and spend the extra time playing with it. Rank II asks me to invest in the support twice and saves one marshal on the weapon route compared with level III.

**Against reopening the slot** even with weaker damage. Two full weapons bring ten links. Cutting five may also break the conditions for the five I meant to save (55). Keep each on its original weapon.

## Director
