# The two Orders · Infantry 02

**PROPOSED** · Six B-scale infantry sets for Split Oak

[Six faces](Boards/Faces.png) · [Footmen before and after](Boards/Footmen.png) · [Approach in motion](Boards/Approach.gif) · [Faction comparison](Boards/Orders.png) · [Five attack poses](Boards/Actions.png) · [Colour and greyscale](Boards/Field.png) · [Day](Boards/Day.png) · [Rain](Boards/Rain.png)

**APPROVED scope** — The director requested a distinct face for each of the six units, removal of both footmen’s capes and a shortsword trial for the Teutonic footman. This pass preserves the frame counts and timing of Infantry 01. The art remains open for review.

## Recognising the soldiers

The two footmen have fitted sleeves. The Livonian wears red wool under a pointed nasal helmet. The Teutonic footman wears a black cross on a chalk sleeve under a broad iron brim. Their weapons come up on opposite sides of the head. The four heavier troops keep their outer cloth. These faction colours and clothing choices serve gameplay.

| Rank | Livonian Order | Teutonic Crusaders |
|---|---|---|
| Footman | Blunt red nose and copper moustache. Hatchet drawn behind the head. | Flax hair and a clean-shaven jaw. Shortsword raised in front. |
| Spearman | Hollow cheek, long nose and tapered black beard. Red binding below the spear point. | High cheekbones and straw moustache. Pale binding below the spear point. |
| Shield bearer | Arched brows and a forked grey beard over a round shield. | Bent nose and square dark beard behind a pointed shield. The rim covers part of his beard when he braces. |

**PROPOSED timing** — The first three poses make up the warning. Contact falls on the fourth drawing and recovery on the fifth. The timing matches across the two factions for each role.

| Role | Last warning | Time to contact | Contact |
|---|---|---:|---|
| Livonian footman | Hatchet clears the back of the helmet | 0.55 s | Downward chop |
| Teutonic footman | Blade rises nearly upright with the guard clear of the chin | 0.55 s | Short forward cut |
| Spearman | Rear heel plants and point levels at hip height | 0.80 s | Straight thrust |
| Shield bearer | Lower rim drops and shield turns face-on | 0.70 s | Shield-first shove |

## Art handover

Gameplay masters are in **art/source/Orders-02/Gameplay**. Review material is in **art/concepts/Orders-02**. The download combines both sets with the standalone Orders-02.html viewer. The original Orders-01 files stay intact.

| Livonian file stem | Teutonic file stem | First idle height including equipment, L / T |
|---|---|---:|
| livonian.levy | teutonic.levy | 61 / 60 px |
| livonian.spear | teutonic.spear | 66 / 70 px |
| livonian.shield | teutonic.shield | 64 / 64 px |

Each 960 × 336 transparent PNG has six columns and three rows. Use its matching JSON for rectangles and equipment points. Read left to right with zero-based indices. Idle uses 0–3, walk 4–11 and attack 12–16. Cell 17 is empty. All 102 used cells are distinct. Their lowest opaque row is 97. All drawings have clear margins. Ground shadows, terrain, captions and the hero's ring stay separate from the sprites.

The cell is **160 × 112**. Use **(64, 96)** for the ground pivot. Draw one source pixel per screen pixel at 1280 × 720 using nearest-neighbour sampling, as in the B-02 hero overlay. The background keeps its original 640 × 360 grid. Preserve the full cell when mirroring the right-facing art and mirror the local points about the same pivot. The spear reaches column 155 in its thrust.

The shortsword belongs to the ordinary **teutonic.levy** in this art trial. Its metadata includes the hand, guard and point. Select the atlas by unit ID. The earlier hatchet assignment in game data remains unchanged. This pass changes no weapon drops, attack reach, damage, collision or combat events. Use the combat clock for hit timing.

## Readability review

Choose **Earlier sprites** in the standalone viewer to compare the same pose against Infantry 01. Use **Show revision 02** to return. The warning examples below the scene and the recognition test use revision 02 throughout. The GIF swaps the factions’ positions at night. The rain study stages six nearby threats among 26 other soldiers.

The different weapon angles remain visible in greyscale. In a crowd the helmet profile helps when the hand is hidden. At native size the beard shapes read more clearly than the smaller features around the eyes. The forest scenes use the Split Oak terrain study and B-02 heroes. They are staged previews.

**UNDECIDED** — Final approval, live lighting, spacing, walk speed and visibility under hit effects. The first engine check should put both wind-ups behind a passing spear in night rain to see how long the player loses sight of the blades.
