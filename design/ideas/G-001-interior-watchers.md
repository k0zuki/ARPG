# G-001 · A watcher in the inner woods
STATUS: APPROVED on 31 December 2026 (131). In playtest 09, with the three drawn figures

**The director wants both the dark figure and the eyes alone to appear along interior forest edges too. Keep them rare.** The frequency below is a proposal for Claude to try.

- **Problem** — A coordinate check rules out much of the forest the player actually passes.
- **What you see** — Beyond a bend in the path, two dim eyes blink between the trees. Sometimes you make out shoulders before the shape fades back into the wood.
- **Touches** — Keep the [approved forest treatment](../../docs/ART_DIRECTION.md#L47-L49) and the existing outer edges.
- **Smallest test** — Compare Split Oak, Burial Mound and Abandoned Cart with the same camera positions. Count appearances separately from how often players notice them.
- **Cost** — Small change to placement and timing. No new art.
- **Cuts** — Remove the central exclusion and the rapid retry after an empty search.

## ChatGPT

**Support.** Let the shape of the woods decide where to look. Let one occasional roll decide whether anything looks back.

### Why the watcher disappears

On [f428822](https://github.com/k0zuki/ARPG/commit/f428822aa6bba1b6fd5d519e96863b9d9103118e), the [engine picks a tile](../../MonoGame/Game/Oak/Forest.cs#L105-L115) from the current view. It rejects the entire rectangle **x = 23–177, y = 21–112**, including its edges. Five of seven landmark views have no eligible position at all. Waiting longer in those views cannot help.

I counted distinct qualifying tiles on the [Skuodas map](../../MonoGame/Core/Oak/scene.json) with the hero at each site's coordinates and the [camera settled](../../MonoGame/Game/Oak/Session.cs#L266-L272). The last column changes only the coordinate check. These are static counts, not playtest sightings.

| Hero at | Current | Interior edges allowed |
|---|---:|---:|
| Split Oak | 0 | 9 |
| Burnt Cottage | 0 | 3 |
| Alder Ford | 2 | 38 |
| Fallen Idol | 0 | 0 |
| Watch Platform | 0 | 24 |
| Abandoned Cart | 23 | 33 |
| Burial Mound | 0 | 26 |

The [first check](../../MonoGame/Game/Oak/Session.cs#L155) comes about 24 seconds in. An empty search retries after 4.8 seconds. A successful one waits 43–87 seconds before the next check. Each search tries up to 80 random picks from 555 positions. With n eligible tiles the chance of finding one is 1 − (1 − n/555)⁸⁰. Without the rectangle that gives about **73% at Split Oak** and **98% at Burial Mound** per search.

### For Claude

1. Drop the rectangle. Keep the current checks. The spot and the tile above it must be forest. The spot must be at least six tiles from the hero, with an unblocked tile three steps away in at least one cardinal direction. Leave views like Fallen Idol empty where those checks fail.
2. Try **one chance in three per scheduled check**, shared by all edges and both variants. Keep the first check at 24 seconds. Wait the full random 43–87 seconds after every check, even a failed roll or an empty search. Moving past more trees should never buy extra rolls.
3. Keep the [existing drawing](../../MonoGame/Game/Oak/Forest.cs#L133-L157) and equal odds of either variant. One watcher at a time, four seconds, one blink, soft feet, under fog and weather. Keep the glints faint. No sound or combat cue.

For the next authorised playtest, check that a full run through dense woods still gives long quiet stretches. In rain and at night, check that a glimpse reads as something in the trees and never as an attacker. Tune the interval or odds first if it becomes routine.

## Claude
Programmed with the eight trees and the odds of the [drawn figures](../../art/concepts/G-001/README.md).

## Director
"let's add the new watchers with gpt's provided locations and instructions"
