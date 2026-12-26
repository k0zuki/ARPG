# The two Orders · Infantry 01

**PROPOSED · Six B-scale enemy sheets for review at Split Oak**

[Approach in motion](Boards/Approach.gif) · [Faction comparison](Boards/Orders.png) · [Five attack poses](Boards/Actions.png) · [Colour and greyscale](Boards/Field.png) · [1280 × 720 by day](Boards/Day.png) · [32 soldiers in rain](Boards/Rain.png)

**APPROVED scope** — The director requested footmen, spearmen and shield bearers for both Orders. Each weapon must have a consistent frame count. These six studies follow the hero roster pass. They are separate from weapon order A-001.

## How to read a rank

Look first at the helmet, then at the hands. The Livonian wears a pointed nasal helmet, a short split madder cloak and warm fittings. His shield is round with a raised boss. The Teutonic soldier wears an iron kettle hat with a broad brim. A black cross sits on his square chalk shoulder cloth. His shield tapers to a point. These dress differences serve gameplay. They are a proposed distinction between two related medieval forces.

| Role | Visible before the attack | Last warning | Time to contact | Contact |
|---|---|---|---:|---|
| Footman | Compact hatchet and uncovered forward fist | Elbow goes back. The whole blade clears the helmet. | 0.55 s | Short downward chop |
| Spearman | Long diagonal shaft with a bright leaf point and cloth binding | The rear heel plants. The point levels at hip height. | 0.80 s | Straight thrust |
| Shield bearer | Slanted shield held across the body | The rim touches the ground. The shield turns face-on and widens. | 0.70 s | Shield-first shove |

**PROPOSED timing** — The three warning lengths follow the trial values in the game design tables. The JSON divides each wind-up among three drawings. Pose four is contact, pose five is recovery. Both factions use matching frame counts, pose names and timings per role. In the engine, combat owns hit events, range and movement speed. Keep character height independent of collision.

## Art handover

Gameplay masters are in **art/source/Orders-01/Gameplay**. Review material is in **art/concepts/Orders-01**. The download combines both folders alongside the standalone viewer.

| Livonian file stem | Teutonic file stem | First idle height including equipment, L / T |
|---|---|---:|
| livonian.levy | teutonic.levy | 58 / 57 px |
| livonian.spear | teutonic.spear | 66 / 70 px |
| livonian.shield | teutonic.shield | 63 / 62 px |

Each 960 × 336 transparent PNG has six columns and three rows. Use its matching JSON for rectangles and equipment points. Read left to right with zero-based indices. Idle uses 0–3, walk 4–11 and attack 12–16. Cell 17 is empty. All 102 used cells are distinct. All have a lowest opaque row of 97. No drawing touches its cell edge. No terrain, captions, glows, hero rings or ground shadows are baked into the sprites.

The full cell is **160 × 112**. Use **(64, 96)** for the ground pivot. Draw at one source pixel per screen pixel at 1280 × 720 using nearest-neighbour sampling. Match the B-02 hero overlay. The background still uses its original 640 × 360 grid. Preserve the full cell when mirroring the right-facing art and mirror the local points about the same pivot. The spear reaches column 155 in its thrust. Cropping to the torso would remove its tip.

## Readability review

The four forest crops preserve native pixels. The two bottom crops have identical placements and poses, with colour removed on the right. The position of the factions reverses in the night half of the GIF. The loop stages the six moves for comparison and resets the spacing. It does not simulate enemy movement rules. The crowd board shows the final warning in the six nearest enemies amid 26 other figures. The comparison uses the Roster B-02 heroes and the Split Oak terrain study.

My strongest cue is the shield turning broadside. The smallest cue is the footman’s axe when another soldier crosses his arm. In rain, check that a passing spear cannot hide the lifted axe. Compare the Livonian cloak with Skirgaila’s hood and the iron brim with Vingaudas’s crest. The existing ground ring helps distinguish the hero. The optional recognition test shuffles identities and positions so a player can check both cues without team labels.

**UNDECIDED** — Live crowd spacing, in-game lighting, walk rate, limb overlap with hit effects, hit reactions, death poses and final approval. First engine check should use six approaching from mixed sides, then a crowded night wave with effects on. Compare warnings at normal and increased game speed before deciding whether another accent is needed.
