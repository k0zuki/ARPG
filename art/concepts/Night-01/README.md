# The night spirits · Night 01

**APPROVED scope** — Wraith, Vėlė, Kaukas and Žaltys. Continue the Orders format at gameplay scale. Use dark Baltic imagery and give each figure a recognisable shape and movement.

**PROPOSED** — Four complete B-scale sprite sets and a study of their attack warnings at Split Oak. All new art, movement and effects await review.

[Four spirits](Boards/Spirits.png) · [Details](Boards/Details.png) · [Silhouettes](Boards/Shapes.png) · [Five attack poses](Boards/Actions.png) · [Where to step](Boards/Warnings.png)

[All four in motion](Boards/Approach.gif) · [Four separate encounters](Boards/Single.gif) · [Greyscale](Boards/Field.png) · [Night](Boards/Night.png) · [Night rain](Boards/Rain.png) · [Daylight](Boards/Day.png) · [Livonian patrol](Boards/Livonian.png) · [Teutonic patrol](Boards/Teutonic.png)

## The dead and the guardians

The earlier painting in `art/concepts/Enemies/night.png` is the visual reference. The two tall figures share the cloth of the dead. One is almost empty. The other still has a face you might recognise. The two smaller figures guard particular places. The forest should feel as though the hero has disturbed something that belongs there.

| PROPOSED figure | What remains visible at 1× | What gives it away in motion |
|---|---|---|
| Wraith | A bent, wet hood, two cold points in the dark and long fingers against black rags. | The hood turns first. One hand draws across the chest and both reach towards a footprint. The shroud trails behind. |
| Vėlė | An old woman in unbleached burial linen. A bronze pin closes the cloth and a strip of red weaving runs down to her bare feet. | Her hands start crossed over her heart. When she unfolds her arms the narrow shroud suddenly fills the space on either side. |
| Kaukas | A crooked nose under a roof of hair. A knotted sack sits high on one shoulder, almost as heavy as the little bearer looks. | The knot bucks twice above the crouched body. He springs low and drops grain where he lands. |
| Žaltys | A grass snake with a blunt head, a low coil and two yellow collar marks. | The neck rises into a tight S. In the next pose the whole body becomes a long, low stroke. |

Kaukas guards the household hoard under an affliction. Žaltys defends a disturbed nest. The existing trial allows the hero to skirt their ground. Once settled, the pair turn home if the player goes more than 15 tiles from their home point. Keep the two guardians grounded. Their different postures carry the threat without a shared supernatural glow.

## Reading the attack

These values follow the trial in `docs/GAME_DESIGN.md`, `MonoGame/Core/Oak/roster.json` and `MonoGame/Core/Oak/Ranks.cs`. All times use the same five poses. The first three warn, the fourth releases and the last recovers. The third pose holds for 27 ticks, or 450 ms, in every set.

| PROPOSED attack | Warning ticks at 60 Hz | Time to release | Ground warning in tiles | Effect on hit |
|---|---|---:|---|---|
| Wraith · Reach | 14 + 19 + 27 | 1.00 s | A ring closes on the original footfall, radius 1.32. | Nightmare for 4 s. Two echoes at +1.1 and +3.1 s. The echoes cannot renew Nightmare. |
| Vėlė · Drifting hem | 19 + 26 + 27 | 1.20 s | A fan reaches 3.1 with a half-angle of 2.35 radians. The first 0.75 at her feet is safe. | 20% slow for 2 s. |
| Kaukas · Bound | 8 + 10 + 27 | 0.75 s | The landing radius is 1.32. A crescent marks the far edge. He can aim ahead of a running hero. | 15% slow for 1.5 s. |
| Žaltys · Lunge | 11 + 13 + 27 | 0.85 s | A lane 5 long and 0.75 either side of the centre line. | 25% slow for 1.5 s. |

The Wraith catches a hero who stays still. Leave the ring or interrupt the reach. Cross the hem at Vėlė’s feet or go around its far edge. Change direction after the sack lifts to draw the leap away from an escape route. Step sideways when the yellow collar rises.

**PROPOSED effects** — Show the inner edge of Vėlė’s fan to make the existing safe gap visible. Mark the far edge of the Kaukas landing with a heavier arc and a few grains, so it differs from Reach even in greyscale. The Wraith closes its ring inwards. Žaltys has a bar travelling along its lane. The hero’s ivory foot ring, shadows and attack effects are separate from the sprite sheets.

## Handover

Use the paired transparent PNG and JSON files in `art/source/Night-01/Gameplay`. The boards and these notes belong in `art/concepts/Night-01`. The downloadable pack has both sets, a combined manifest and the self-contained Night-01.html viewer. The painting in the viewer is the existing project reference.

| PROPOSED file stem | First idle height | Tallest pose | Cell-local markers in the JSON |
|---|---:|---:|---|
| night.wraith | 84 px | 94 px | Hood, both wrists and hem |
| night.vele | 78 px | 81 px | Feet, face, hands and brooch |
| night.kaukas | 53 px | 60 px | Feet, knot, hands and nose |
| night.zaltys | 46 px | 61 px | Eye, yellow mark, jaw and coil |

Each 960 × 336 PNG contains six columns and three rows of 160 × 112 cells. Count from zero across the sheet. Idle takes 0–3, travel 4–11, attack 12–16. Cell 17 stays clear. All 68 occupied cells have transparent margins and a lowest opaque row of 97. Use the same foot pivot **(64, 96)** for hovering, walking, bounding and coiling. Reflect the full right-facing figure and the local marker positions around that pivot. Use nearest-neighbour sampling at one screen pixel per source pixel on a 1280 × 720 canvas. This matches the Roster B-02 study.

The JSON pairs exact 60 Hz tick counts with preview intervals in milliseconds. Use simulation events for damage, aim, release, interruption and displacement. Move the anchor with the actor. Preserve each collision body independently of the visible sleeves, sack or outstretched neck. Resolve Nightmare echoes as separate events. The solo dodge avoids the initial hit, so the preview never applies the mark.

## Reviewing the study

Open Night-01.html locally. Choose **Lineup** and select a single spirit for the clearest look at its warning. Use **Five poses**, pause and step with the arrows. Compare **Night rain** with **Greyscale**, then switch **Warnings** off. **Recognition test** shuffles the four spirits and hides names, references and warning effects. **Crowd** places the four among 28 soldiers from one Order, using all nine ranks. The crowd keeps attacks in place and shows only the Wraith’s ground warning to isolate that ring near the hero.

The combined GIF runs 6.4 seconds, first with Herkus and then with Vaidilutė in rain. The solo GIF runs 12.8 seconds and adds the Huntress and the Guardian. Both show 640 × 360 crops at 1× and 20 fps. Movement, dodges and camera positions are staged. In the four-way comparison, aim points are offset and the serpent’s travel is shortened to keep individual poses visible. The solo studies show the full attack areas. Daylight is a contrast check. Trial night visitors appear between 20:00 and 05:00 and leave at dawn.

**UNDECIDED** — Final art approval, live rendering scale and visibility among skill effects. The Wraith’s hem merges with the darkest roots at Split Oak. Preserve the thin hood edge and the lit fingers when testing against rain and player effects. Keep the knot and collar clear of foreground pickups. Check Vėlė’s inner gap and the boundary of the serpent’s lane in the live hit test. This handover contains no game code or new playable build.
