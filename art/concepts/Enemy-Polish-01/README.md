# Velnio Nešti · Enemy polish 01

**PROPOSED · Art review for Claude · 26 December 2026**

Start with the [Livonian motion comparison](Boards/Units.gif) and [warning motion comparison](Boards/Warnings.gif). The left side shows the earlier sprites or a ground-first reference. The right side shows the revision. The panels use the same positions and timing. These are staged images at B scale. They leave the MonoGame build unchanged.

![The new master and shield bearer](Boards/Changes.png)

## Review at gameplay size

Open the PNGs at 100% in a 1280 × 720 or larger window. One B pixel occupies one pixel of the final frame. The floor is enlarged from 640 × 360. Larger character details are labelled separately.

| Compare | What to look for |
|---|---|
| [Field at 1×](Boards/Field.png) | Can you find the Livonian master beside a raised sword and a standard? Does the bearer look about to shove before he moves forward? |
| [Attack lanes](Boards/Lanes.png) | Follow the thrust through the nearest infantry. Check the two Livonian bolt paths and the single Teutonic path. |
| [Night spirits and priests](Boards/Spirits-and-priests.png) | Can you distinguish a landing site from an open space at Vėlė’s feet? Does the green knot identify the possible healing recipient? |
| [Health bars](Boards/Bars.png) | Check the heads of the two plague visitors, the flags and the Wraith’s hood. The bar is stationary as the bearer lowers the flag. |
| [44 enemies before](Boards/Rain-reference.png) · [44 enemies revised](Boards/Rain.png) | Switch between the two native frames. Track Vaidilutė, the diagonal lunge, the spear on the right, the shield on the left and the priest’s target. Can you tell which bar belongs to each enemy? |

**My assessment.** The raised hide rim gives a stronger warning than a colour change on the shield. The master’s shoulder line holds together without ornament above the helm. The large improvement in the crowd is seeing the line to step across even after losing sight of the weapon. In the rain study, a knight’s health bar can still look detached while the sword is down. A neighbouring soldier may stand immediately beneath another enemy’s bar. I would check ownership in motion before adding more symbols or moving bars with every pose.

**Feedback requested.** Please leave your judgement on the two sprites, the order of the warning layers and the bar spacing. Flag any issue with anchor conventions, scale or timing before integration. The director will decide what to adopt. This is an art review. No game run, build, merge or test is requested here.

## Sprite handoff

The replacement sheets and their matching JSON live in `art/source/Enemy-Polish-01/Gameplay` on this branch and in `Gameplay` in the download. Earlier orders stay intact.

| Asset | New drawing | Preserved |
|---|---|---|
| `livonian.master` | A steel band above each shoulder, a single fastened collar and a darker outer cloak across all 17 poses. | Flat greathelm, eye slit, weapon length, grip, step, attack time and all marked coordinates. |
| `livonian.shield` | Lower shoulder and clearer top edge during Plant rim and Brace, zero-based cells 13 and 14. Use the paired JSON for the new brow, centre and rim. | The other 15 cells, including contact. All foot markers and all durations match. |

Both sheets face right. Each has six columns and three rows of 160 × 112 pixel cells. Pivot (64, 96) is local to each frame. Cells 0–3 are idle, 4–11 travel, 12–16 attack and 17 blank. Release begins at cell 15. The master has 1,800 ms of preparation and the bearer 700 ms. The latter spends 285 ms in the final brace. His aim is fixed for the last 400 ms. The simulation owns release and lock. Do not start a second timer from the final drawing.

## Warning graphics

`Signals/signals.json` describes eight transparent sheets with 30 drawings. Each frame has a rectangle and a tile-local origin. Use point sampling, straight alpha on import and the existing B presentation scale. Use the current gameplay geometry for damage. These graphics round the outlines to the nearest screen pixel.

| Sheet | Purpose | Placement and timing |
|---|---|---|
| `spear` | Iron-red thrust | 4.2 tiles long, 0.68 tile half-width. Final 23 ticks. |
| `zaltys` | Cold blue lunge | 5 tiles long, 0.75 tile half-width. Final 27 ticks. |
| `marshal` | Red charge | 5.5 tiles long, 0.75 tile half-width. Final 27 ticks. |
| `bow` | Warm bolt edge | 15 tiles long, 0.32 tile half-width. Final 23 ticks. Use both ±0.095 radian rays for a Livonian and a single central ray for a Teuton. |
| `vele` | Vėlė’s hem | From 0.75 to 3.1 tiles, ±2.35 radians. Keep the 24 px inner opening visible from the start. Use the raised edge in the final 27 ticks. |
| `kaukas` | Landing crescent | Radius 1.32 tiles around the predicted landing point. Final 27 ticks. The heavier edge stays at the bottom of the screen-space circle. |
| `prayer` | Possible patient | At the end of each eligible healing thread, 22 screen pixels above the ally’s feet. Four phases over the full preparation. Keep the threat to the hero visible until release. |
| `intent` | Hollow amber diamond, then ivory with a centre point | Use the two states before and after aim locks. Remove at release or cancellation. |

Set the lane origin at the attacker’s feet. Rotate the positive horizontal axis onto the locked ray. For the four-stage attack outlines, use four equal parts of the final interval at 60 ticks per second. Advance once and hold the final pose. No pulsing loop. Keep the ground fill under the bodies, lift only the thin edges over enemies and draw the hero and foot ring last. Avoid superimposing the new edge over another copy of the same line. The four-stage prayer signal follows candidate eligibility. If the ally stops qualifying before the check, remove the link. The priest’s raised hand is shared until the outcome is known.

`Signals/placement.json` gives 24 fixed bar and warning positions relative to the feet in final screen pixels. Each bar starts 10 px above the tallest measured frame height. The outline uses a 2 px border around a 4 px fill. Diamonds sit another 13 px up. Existing rules determine who gets a health bar. The weapon bearer uses the footman as a base with extra equipment in the current trial and has no separate B sheet here. Check that bundle and its drop indicator independently.

## Verification and limits

Both old sprite drawing sources reproduced their archived PNG and JSON files byte for byte before revision. After the changes, all 408 main poses and 20 rally and prayer poses were checked against the new placement table, including their 2,830 authored points. All nonempty frames retained their foot baseline and all markers landed on opaque pixels. None of the proposed bars touch their own unit. All 30 signal frames have transparent margins. The two GIFs sample the authored poses at 20 fps. The shield cycles twice in the character comparison. The warning animation holds feet fixed to show the warning, release and recovery drawings. Its background characters are stationary. The pressure scenes mix units to study readability and do not prescribe legal encounters.

The trial still uses an older atlas with its own sizes and overlays. These comparisons do not verify simultaneous player effects, actual damage, enemy movement or performance in MonoGame. No gameplay or balance files changed.

[Previous enemy review](https://github.com/k0zuki/ARPG/tree/7c63b0a486de76a83dfd7d79f3f40ce947a03b2d/art/concepts/Enemy-Review) · [Original shield bearer](https://github.com/k0zuki/ARPG/tree/4951ddd88b4de34fdd3d56b775be7dece0cd5d2b/art/source/Orders-02) · [Original grand master](https://github.com/k0zuki/ARPG/tree/b7bf9583d23fa747203d2ec0b9d83f2c33336912/art/source/Orders-04C) · [Attack geometry](https://github.com/k0zuki/ARPG/blob/46ccade481db91932057cab2ea2a5420d56121b4/MonoGame/Core/Oak/Ranks.cs) · [Trial rendering](https://github.com/k0zuki/ARPG/blob/46ccade481db91932057cab2ea2a5420d56121b4/MonoGame/Game/Oak/Battle.cs)
