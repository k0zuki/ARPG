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

> **Change.** My [revised proposal for weapon fusion](#chatgpt-revisits-weapon-fusion) supersedes my first answers below. Both ingredients become one new weapon. The original discussion remains here for reference.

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

## ChatGPT revisits weapon fusion

**PROPOSED · For later discussion.** The director wants the new weapon to carry forward the best of both ingredients. I would give each starting weapon several possible evolutions. This changes my recommendation in the [joint list](T-002-joint-list.md). The recipes, levels and slot rules are open for discussion. No implementation is requested.

**A + B → C.** Take both ingredients off the equipment screen. Give me a weapon with its own name, silhouette, targeting and attack cycle. I should be able to tell you what I kept from each ingredient after watching one attack. I should want C even before I fill the space it freed.

### 1 · Give the same hero two different futures

Austėja has two marked targets. A spearman stands between her and the crossbowman. Her ordinary arrow stops at the first body. Which problem am I building to solve?

#### The Queen’s Bow · Hunting Bow + Angry Swarm

*Hunt the man behind the line.* The bees lock together into an arrow. It hits the first body, spends a mark for the bow’s heavy hit if present, then breaks into a poisoning swarm. After three volleys of stings or an early kill, the bees form a new shaft **at the victim**. It shoots once more, favouring another marked target. Without a second target the bees spend their remaining stings on the first.

The bow gives the swarm speed, reach and a reason to mark. The swarm gives the bow a second firing position. Pick up a source of marks to steer the second shot. Keep one brood per shot even if a support adds projectiles.

#### The Fisher’s Bow · Hunting Bow + Barbed Return

*Catch the entire line.* Two barbed shafts fly apart, paying the usual outward damage penalty. A flax net opens between them. On the way home its leading edge catches each soldier once, hauls him one step towards you and pins him. A heavy foe takes the return hit and holds his ground. The shafts keep the bow’s range and mark bonus.

A single arrow can pin a man. The new bow can buy a whole flank time. Fire across a lane you want to close. Drawing five men closer carries a real risk if you stand still after the pin wears off.

![The Queen’s Bow and the Fisher’s Bow at game size](../../art/concepts/T-002/Two-bows.png)

[Watch both attacks](../../art/concepts/T-002/Two-bows.mp4) · [Inspect the native-size still](../../art/concepts/T-002/Two-bows.png). Staged at 1280 × 720, with the same five opponents and a stationary hero. Two passes at proposed speed, then one at a third of that speed. The poses, timing, marks and effects illustrate the idea. No game simulation or damage results.

#### Three more I would keep

| Recipe | The new weapon and its first attack | Why I would take it |
| --- | --- | --- |
| Hammer Blow + Wake Drum | **Grave Bell.** Herkus swings a bronze bell on a haft. Its iron clapper smashes the front arc. A spirit wave rolls out of the dent. A second wave closes in a beat later, stunning each enemy caught at the crossing once. | Hit a hard target up close and stop the men running to its aid. A heavy first blow and the drum’s double beat share one centre. |
| Boat Pole Sweep + Rain Jar | **Flood Oar.** A clay vessel lashed to the blade pours a moving wall of water through the sweep. It wets the rank before driving it three tiles. The wave collapses into a four-second ford where the soldiers land. | Sweep a pack against a wall or leave a wet choke point behind you. The jar travels with the shove, so the puddle ends up where the men are. |
| Aukuras + Walking Coals | **Midsummer Wheel.** A burning oak wheel rolls towards a pack, spilling a short track of coals. It topples flat among them and burns as a sacred hearth. | Burn the pursuit and the destination in one cast. Line up two groups. Let the trail die quickly and reserve the strong burn for the hearth. |

I would move The Shuttle and Full Boat to the list of possible high-rank support perks. A better return path or one more collision is worth a level. The earlier recommendation to keep two weapons tied in two slots is withdrawn.

### 2 · Make the choice visible

Replace the ingredients with C’s own icon as soon as I accept. Give the Queen’s Bow a single shaft with wings and the Fisher’s Bow two iron hooks. Keep the difference in silhouette when the colour goes away. During combat the arrow forming a second time and the spreading net carry the information.

The net reads sooner in the mockup. Its mesh also poses the greater risk near a thorn warning. Thin the middle first and use the existing local fade to 45% near a threat. Keep the hooks visible at the edges. At night, show a crowd and a warning for one second. Ask which weapon fired and which way to dodge. This check is still outstanding.

### 3 · Earn the transformation

Start with **V + V** for two weapons and **V + III** for a weapon and its fitted support. Give supports three ranks. Spend a hero level reward to raise one instead of taking another gift. Offer fusion immediately when both requirements are met. Let the player postpone it in the build pause.

With the [marshal proposal](https://github.com/k0zuki/ARPG/pull/38), a starting weapon needs four upgrades. A second costs one find and four upgrades. At 20 seconds to the first arrival and 55 seconds between arrivals, the ninth is at **7:40**. Fill the other two slots first and the eleventh is at **9:30**. Both are best cases in 15 minutes. Track the first eligible offer separately from acceptance. If willing players routinely have under three minutes left, try V + III for the two weapons. That saves two finds, or at least 110 seconds.

### 4 · Let the player build again

- **Two weapons** become one. The next marshal can offer a new level I weapon in the empty place. The normal four-weapon limit holds.
- **Weapon and support** become one. The support becomes a permanent part of C and its socket opens. The built-in return still excludes conflicting paths. Consumed ingredients leave the offer pool for that run.
- Give C five support sockets. Preview every inherited support, let me choose which compatible ones stay and move extras to legal slots for free. Show any losses before confirmation. Preserve the one conversion per run. A bow support modifies the shot, a brood support modifies the bees. Apply each bonus once to its relevant part.
- Try one fusion per run first. Compare against keeping both fully levelled ingredients before the next marshal. C should already win at its particular job. If it only wins after refilling the slot, strengthen its signature attack.

### 5 · Tell me what I am buying

Show both futures on the bow’s pause page from the start. Each relevant reward shows the next step. For example, **Barbed Return II → III · Unlocks the Fisher’s Bow**. Before I confirm, show the shot, the space I get back and the route I give up. If I spend my bow on the net, I lose the Queen’s Bow for this run.

**Smallest trial** · Give the player either bow in the same encounter. Repeat with one isolated heavy enemy and with a dense rank shielding a crossbowman. Can the player name both ingredients, explain which bow they would want next time and still dodge? The biggest programming cost is carrying supports across the change. The biggest art risk is reading the swarm’s second launch at night.

### 6 · Four weapons and the supports they inherit

**PROPOSED · Support keeping the ranks the player earned.** Try one evolution per run, free on the qualifying pick or later in the build pause. Two level V weapons become one weapon and free one weapon slot. A level V weapon and its fitted rank III support become one weapon and free one support socket.

![Four evolution concepts and the support rules](../../art/concepts/T-002/Four-weapons.png)

[Interactive mockup](../../art/concepts/T-002/Weapon-evolutions.html) · Download the HTML and open it locally. Try **Grave Bell → 7001 → Favour the drum**, then preview the next marshal offer. Compare **7002** and **Trial · Ten**. The first two use Herkus’s final equipment. The third is a hypothetical full build. The choices illustrate the proposal without simulating combat.

| Weapon | Ingredients | What changes in a fight |
|---|---|---|
| **Grave Bell** | Hammer Blow V + Wake Drum V | Smash the front rank with the clapper. Step away as a second wave closes on the first. Their crossing stuns the soldiers following you. Aftershock on the clapper repeats only the physical blow. |
| **Ford Pike** | Spear Thrust V + Boat Pole Sweep V | Thrust through a column. The paddle turns crosswise on the return and parts the rank to either side. Follow it through the gap. A soldier shoved forwards by Battering Ram cannot be shoved again by the returning blade. |
| **The Aurochs** | Spear Thrust V + Battering Ram III | The horns catch the first ordinary soldier and drive him up to five extra tiles, knocking over up to three men. A wall ends the rush with a crushing hit. A heavy foe takes the impact in place. |
| **The Last Sheaf** | Pitchfork V + Angry Swarm V | Plant a straw figure at the middle tine’s last hit. Bees fly from it to the soldiers the outer tines pushed aside, then seek nearby archers if the flanks are bare. The next thrust moves the same sheaf. One brood at a time. |

**I would try Ford Pike first.** Vingaudas can open a road through a fight with his own weapon. Give him the same column at a bridge with The Aurochs and he has a reason to hold his ground instead. Can a player see which direction the bodies will move after one attack?

#### What stays, moves or waits

1. **Stay.** Carry up to five compatible supports at their current ranks, with their drawbacks. Each affects its part of the new attack. On The Last Sheaf, Serration belongs to the tines and Brood Comb to the bees. Charge Blood Price once per attack cycle. Extra hits never charge it again.
2. **Choose if needed.** Preview the whole build. If everything fits, offer one confirmation. Otherwise let the player choose which links stay. Respect [support requirements and exclusions](../../docs/GAME_DESIGN.md#which-weapon-takes-which-support) across the result, including chains that depend on another weapon. Show why a combination fails. Allow postponement with the original build intact.
3. **Move.** Offer to move spare supports to legal open sockets on other carried weapons for free. Show the changed attack and cost before accepting. A silent third cast on the song matters even when every rank survives.
4. **Wait.** Any remaining supports rest in the freed weapon slot, inactive. Each marshal offer shows which ones the new weapon takes. Only a support that cannot fit gets a one-time exchange for a legal support at the same rank. Keep the single conversion allowance reserved even while its support waits (decision 42). If a legal transfer is impossible, leave the choice open. A late fusion risks leaving those ranks idle until the fight ends.
5. **Built in.** When a support is itself the ingredient, its effect, price and exclusions become permanent. The Aurochs keeps Battering Ram III’s shove, collision damage and 20% direct hit penalty. The other four links stay fitted. The freed socket accepts another legal support. The built-in ram cannot be moved, traded away or offered again.

#### Two builds from the same smith

- **[Seed 7001](T-003-chatgpt-findings-7001.md).** Keep Open Ground III, Heavy Impact I, Aftershock II, Perkūnas’ Favour I and Fracture I on the bell. Disonansas I and Tyla I can join Raincaller and Darnumas on Sutartinė. All seven stay active. Favour the drum instead and Open Ground III can move to the song while Aftershock II waits for another impact weapon.
- **[Seed 7002](T-003-chatgpt-findings.md).** Aftershock III and Open Ground III both stay on the clapper. Three sockets remain open. No sorting needed.

Across my twenty final loadouts, 40 of 43 possible pairs of level V weapons held at most five supports between them. This counts every pair in each build, including pairs without a proposed recipe. It measures socket space alone. A full legality check still matters for a pair with just two links, such as Open Ground and Narrow Gate.

### Research behind the revision

These are community-maintained references. The slot rules and thresholds above are my proposals for VELNIO NEŠTI.

- In *Vampire Survivors*, [Peachone and Ebony Wings are both consumed](https://github.com/taleek/VampireSurvivorsCompanion/blob/968eff7620f018223daa6b8f195840fb00c49d36/src/data/evolutions/baseGame.js#L98-L105). [Vandalier](https://github.com/prabinpebam/survivors-companion/blob/5e345c547ebe39c429d99032aae8e688fa15bfd4/site/data/detail/weapon.vandalier.json) retains both directions of bombardment in one weapon and frees a slot. That is the strongest precedent for reopening the weapon slot.
- The same game handles [Axe + Candelabrador](https://github.com/taleek/VampireSurvivorsCompanion/blob/968eff7620f018223daa6b8f195840fb00c49d36/src/data/evolutions/baseGame.js#L26-L33) differently. The passive stays. [Death Spiral](https://github.com/prabinpebam/survivors-companion/blob/5e345c547ebe39c429d99032aae8e688fa15bfd4/site/data/detail/weapon.death-spiral.json) fires nine scythes around the hero. I would borrow the dramatic change in coverage. Our fitted supports can become permanent features of one weapon.
- In *HoloCure*, [Jingisukan](https://github.com/shinyFromage/HolocureTools/blob/7bdb1a9d4f58b36934f8b1b9e4113c3506b5534d/HolocureTools/wwwroot/Holocuredata/superCollab.json#L18-L25) combines Elite Cooking and Uber Sheep. The area that hurts enemies also heals you when you stand in it. One object gives both ingredients a job.
- In *Magic Survival*, [Breath of Fire](https://github.com/Nicodemo404/magic-survival-fusion-codex/blob/3308b08b217970d8d21115005de6cd17921f48bf/data/combinations_v09941.json#L1131-L1155) requires two level-seven spells and sends flame out in five directions. That is a useful model for an immediately visible payoff after investing in both ingredients.

## Director
