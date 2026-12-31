# G-001 · At the treeline

The director chose **The Listener, Crooked Back and Thorn Crown** and wants rare sightings on interior forest edges as well as the perimeter. The three figures replace the single shadow in the [earlier proposal](https://github.com/k0zuki/ARPG/blob/24c4b01d4661a5f9a44824da178ae01994012e07/design/ideas/G-001-interior-watchers.md). Keep the existing eyes-only variation. The weights and placement examples below are my recommendations for Claude to try.

[All nine entrances at game size](Entrances.mp4) · [3× detail](Close-up.mp4) · [Still](Watchers.png) · [Offline viewer](Watchers.html) · [Source sheets](../../source/G-001/manifest.json)

![Current watcher and three alternatives, in daylight and at night](Treeline.gif)

## How often

Use one clock for the whole forest. At about 24 seconds, roll **once with a one-in-three chance**. Wait 43–87 seconds before rolling again, including after a miss or an empty search. The 80 tile picks in [AmbientStep](../../../MonoGame/Game/Oak/Forest.cs#L105-L115) are ways to find one spot. Extra trees and entering a landmark should never give extra rolls.

| Share of sightings | Appearance | Why |
|---:|---|---|
| 50% | Eyes alone | Leave half the glimpses unexplained. |
| 30% | A · The Listener | The first thing you see can be fingers curling around bark. |
| 15% | B · Crooked Back | The unfolding back can be mistaken for an attacker. |
| 5% | C · Thorn Crown | Let the player wonder if those branches really moved. |

When the view supports all four, that gives the figures a 60 / 30 / 10 split among themselves. Give lean, rise and turn equal weight where they fit. Avoid repeating the last entrance if another fits. If a selected figure has no convincing cover, skip the sighting. Keep one at a time, silent and purely scenic.

## Where

[The current engine](../../../MonoGame/Game/Oak/Forest.cs#L105-L115) samples terrain in the camera view. It has no list of watcher locations. Remove the central rectangle exclusion for both eyes and figures. Keep the two stacked forest tiles, an unblocked tile three steps away in a cardinal direction, and the six-tile minimum distance from the hero.

The [eight proposed positions](../../source/G-001/locations.json) give Claude a starting set of actual trunks. Sites 1–6 need the interior change. Sites 7–8 already satisfy the outer rule. **Site 5** is the birch in the animation, on the western approach to the Abandoned Cart. Site 8 is well south of the Fallen Idol, beyond the view from the landmark itself. The numbers are only for this review.

![Eight trees marked on the Skuodas map and shown at native scale](Locations.png)

Use the tile for eligibility and the world pixel anchor for the drawing. Recheck the camera and hero distance when the clock fires. The example hero tiles show how to frame each view. Walking over them should do nothing. Similar covered trunks can work elsewhere. Keep the eyes free to use ordinary qualifying edges.

## Import

- [Three transparent sheets](../../source/G-001/) use 96 × 96 cells at 1×. Draw each cell with its point (24, 88) on the trunk edge. The figure looks out to the right. Mirror the whole cell around the corresponding edge for left-facing cover.
- Each sheet has 12 columns. Use four rows per entrance, reading left to right. Lean starts at frame 0, rise at 48 and turn at 96. Play 48 frames once at 12 fps, four seconds total. The first and last cells of each clip are empty.
- The eyes, blink, retreat and soft lower edge are painted into the frames. Skip the old procedural silhouette, eyes and fade for these clips. Draw at native pixel size after the trees and before haze, fog and dusk. The existing separate eyes-only event keeps its own drawing.
- The viewer and videos cycle quickly for comparison. That pause is independent of the proposed game clock.

I checked the exported frames against the selected preview, the tile tests on the current map and the day and night compositions. These are staged art previews. For a future authorised playtest, check the hand against swaying trunks, Crooked Back beside an attack warning and the crown against dense foliage at night. No game code or map data changed.
