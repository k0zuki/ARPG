# Giltinė and her companions · Plague 01

**APPROVED scope** — Continue the night spirits format with Giltinė and her plague companions. Keep each figure distinct in the dark at gameplay scale.

**PROPOSED** — The Sheet Keeper and the Grain Widow are the two rare plague visitors in the current roster. Giltinė is the patron of death. Her temporary appearance during a rescue is a visual proposal. Her sheet belongs to the patron presentation and has no enemy attack.

[Character study](Boards/Visitors.png) · [Giltinė at full resolution](Boards/Giltine.png) · [The pact](Boards/Pact.png) · [Faces](Boards/Details.png) · [Silhouettes with Vėlė](Boards/Shapes.png) · [Five poses](Boards/Actions.png)

[Day and rain in motion](Boards/Approach.gif) · [Separate encounters and rescue](Boards/Single.gif) · [Where to step](Boards/Warnings.png) · [Day](Boards/Day.png) · [Night](Boards/Night.png) · [Night rain](Boards/Rain.png) · [Greyscale](Boards/Field.png) · [Livonian patrol](Boards/Livonian.png) · [Teutonic patrol](Boards/Teutonic.png) · [Marked knight](Boards/Rescue.png)

## Who has come to the clearing

The project painting in `art/concepts/Enemies/plague.png` supplied the faces, clothing and household objects for the two companions. The new full-length portrait explores Giltinė’s poisonous tongue, long dark hair and white burial wrappings. The amber bead is a proposed visual metaphor for the life she spares. Its flight is part of the apparition and gives no currency. These are character designs for the game. The visitors’ titles and the details of their clothing have no claim to historical authenticity.

| PROPOSED subject | At rest | In motion |
|---|---|---|
| The Sheet Keeper | An elongated neck, narrow chin, bare feet and soiled flax. A strip of burial linen sags between her hands. | The hanging U rises into a straight crossbar. Flies settle along the seam. The forearms snap forward and the cloth slackens. |
| The Grain Widow | A weather-beaten face beneath a wreath of rye, a thick ochre wrap, a heavy wicker basket and bound boots. | She braces the base of the basket, lifts it and turns it over. A few black kernels fall from the rim. |
| Giltinė | The tallest and narrowest figure. One white streak through black hair, a long dark tongue, diagonal windings of pale cloth and a bronze clasp. | Her mantle and hair stream behind her. She lifts a bead of amber between thumb and finger, opens her hand and leaves the green diamond over the marked elite. |

The Keeper and Widow share bronze spiral earrings. Their props carry the threat. In silhouette the Keeper holds a straight horizontal line, the Widow tips a heavy round mass and Giltinė is drawn out sideways by the wind. Vėlė is included in the comparison and recognition test because her pale burial cloth and raised arms could be confused with the Keeper.

## Warnings and escape routes

These trial numbers come from `docs/GAME_DESIGN.md`, `MonoGame/Core/Oak/roster.json` and `MonoGame/Core/Oak/Ranks.cs`. The current encounter roll is 3% per fight, at any hour. A visit can replace one eligible patrol from 45 seconds. Both companions can be interrupted. The trial permits one visitor at most in a fight.

| PROPOSED attack | Warning ticks at 60 Hz | Warning | Shape in tiles | Active time |
|---|---|---:|---|---|
| Sheet Keeper · Linen strip | 30 + 36 + 27 | 1.55 s | Segment extending 3.2 either way from the aim point, radius 0.85 including rounded ends | 4 s |
| Grain Widow · Seed patch | 26 + 31 + 27 | 1.40 s | Three circles of radius 1.1 at offsets −2.7, 0 and +2.7 across the direction of aim | 5 s per patch, starting at +0, +0.25 and +0.50 s |

The simulation chooses the aim point. The warning can lead a moving hero. The last 27 ticks hold the most legible pose. The fourth frame releases and the fifth recovers. Move clear of the strip or round its end. Turn away from the rings before the basket empties. The first patch clears half a second before the last. A pursuing soldier can also be caught in the hazard.

**PROPOSED** — Use a light edge with a travelling seam or shrinking inner rings during wind-up. The field darkens to olive when active. Flies or black grain occupy the interior. The ends of the strip are rounded to show the full segment-distance check in `Area.Includes`. Keep the outlines visible when another actor crosses them.

## The patron’s intervention

The existing pact can save the hero once per run at 1 HP. An eligible elite becomes the quarry. Killing that elite within 30 seconds triggers a base heal of 40% of maximum health. With no eligible target the game calls the heal immediately. Missing the deadline ends the run.

**PROPOSED** — Show the existing green diamond as soon as the simulation assigns a quarry. Start the five-pose apparition at the same moment. Its 61 ticks are a presentation suggestion. It never delays the rescue, selects a target or starts a second timer. Draw the figure beside the hero, keep the hero’s feet readable and fade her away while the diamond remains. When there is no quarry, skip the diamond. The amber bead represents the hero’s reprieve. Keep the diamond distinct from amber and the ordinary gold mark.

**UNDECIDED · For Claude** — The Sickness entry in `MonoGame/Core/Oak/roster.json` says Giltinė’s rescue retains its full heal. Both the no-quarry path in `Run.Impact` and the successful kill path in `Damage.cs` call the ordinary `Heal` method in `Run.cs`. If Sickness is already active at that call, the 0.7 multiplier reduces the 40% heal to approximately 28% before the health cap and rounding. Check the two paths with and without Sickness. I recommend honouring the roster’s full rescue heal. This art delivery changes no simulation behaviour.

## Asset handover

Use the paired PNG and JSON files in `art/source/Plague-01/Gameplay` and `art/source/Plague-01/Signals`. The boards and notes are in `art/concepts/Plague-01`. The downloadable pack includes both folders, the combined manifest and the standalone viewer.

| PROPOSED file stem | First idle height | Tallest pose | Cell-local markers |
|---|---:|---:|---|
| plague.sheet | 88 px | 90 px | Feet, hands, eye, earring and centre seam |
| plague.grain | 83 px | 86 px | Feet, hands, eye, earring, basket rim and seed |
| patron.giltine | 94 px | 95 px | Feet, hands, eye, pin, tongue and bead position |

Each transparent character sheet is 960 × 336 with six 160 × 112 cells across and three down. Count from zero across the sheet. Idle takes 0–3, travel 4–11, attack or rescue 12–16. Cell 17 is clear. All 51 occupied cells have a lowest opaque row of 97. Use the same foot pivot **(64, 96)** for all three. Mirror the whole right-facing drawing and its markers around that point. Use nearest-neighbour sampling at one screen pixel per source pixel on a 1280 × 720 canvas. This is the Roster B-02 review scale with 32 screen pixels per tile. The heel, cloth, tongue and basket do not define new collision volumes. The patron has no collision.

| PROPOSED signal stem | Cell | Pivot | Playback |
|---|---|---|---|
| plague.sheet | 272 × 68 | (136, 34) | Rotate the long axis along the line between endpoints. Place it at their midpoint. |
| plague.grain | 84 × 84 | (42, 42) | Place a separate upright instance at each patch centre. Start them 15 ticks apart. |
| patron.giltine | 36 × 36 | (18, 18) | Place above the target’s head. Clear when the actual quarry clears. |

Each transparent signal atlas has four columns and four rows. Use cells 0–7 for the warning and 8–15 for the active loop. The diamond uses the first eight cells for its reveal and the second eight for its pulse. The JSON files contain the anchors, rectangles, durations and stage names. The viewer adds separate fly, falling grain and bead particles using the character markers. The patrols, forest and heroes are staging references. Ground shadows and the hero’s ring remain separate.

## Review

Open Plague-01.html locally. In **Lineup**, select a visitor for the full lifetime of the hazard, or Giltinė for the rescue with a brother knight. The three-way comparison places both hazards side by side and shortens the viewing cycle. It is an art comparison only. In **Crowd**, choose either visitor and either Order. Each scene shows one visitor among 31 soldiers. Try **Night rain**, **Greyscale** and **Effects** off, then step through **Five poses** with the arrows. **Recognition test** hides labels and effects and mixes Vėlė into the group.

Both GIFs are 640 × 360 crops at 1× and 20 fps. The 8.6-second loop compares day and night rain. The 18.65-second loop stages both attacks and Giltinė’s intervention with Krivis. The forest movement and dodges are staged. The portrait and effects are proposals. There is no new playable build in this delivery.

**UNDECIDED** — Final art approval, the live size and position of Giltinė’s apparition, the visibility of the amber bead near a fire and the legibility of the ground edges under heavy effects. At gameplay size the Widow’s rye wreath carries more of her identity than the individual seeds. Check it against pale foliage and the Keeper’s cloth against Teutonic shields.
