# A-003 · Dynamic ground warning visibility

**APPROVED direction** — Let the player trace the thorns across wet ground. First quiet distracting effects, drops and bars near a warning (A). Close to impact, briefly fade the lower half of an idle or walking soldier only when that soldier covers the warning (B). Protect the hero, attackers and faces. Keep every attack path under the figures. Leave overlapping paths distinct.

**PROPOSED implementation for Claude** — Use the [animated comparison](../../../concepts/A-003/Boards/Dynamic-Visibility/Dynamic.png) as a visual target. Watch the shield bearer below the wraith on the left of Herkus. The helmet stays solid while the copper charge lane emerges through the bottom of the shield. The first frame holds on the busiest moment. The forced cancellation tests restoration. All values below are art trial settings at 1280 × 720 and 60 simulation ticks per second. Tune against the next playtest.

## Bring in the art

1. Integrate [Blackthorn 02 at 596035e](https://github.com/k0zuki/ARPG/tree/596035e5c8070440cc3b68639f5c987ed2dc1073/art/source/A-003/Blackthorn-02) first or alongside this branch. Its manifest owns the visible art, clocks, aim, placement and palette. This branch starts from main and carries only the additional masks and handover. The earlier crowd study is optional.
2. Use [manifest.json](manifest.json) to pair each `field-*.png` with its named ground sheet. It lists source digests, zero-based source cells in row order, mask dimensions and anchors. Each mask cell adds 32 px on every side. Use the supplied anchor, the same snapped position, facing, rotation and current frame as the visible warning. Use point sampling at scene resolution without mipmaps. Keep the 15 fields and one body gradient out of the visible sprite list.
3. Read the alpha byte only. For a field, 255 is a painted thorn pixel (source alpha above 40), zero is out of range. Intermediate values give approximate distance in pixels, `d = 32 × (1 − byte / 255)`. The field extends beyond the artwork to soften clutter. Only the core can trigger B. Never use these masks for hits, pathfinding or safe zones.
4. Keep one list of the currently drawn ground marks. In `Figures.cs`, check both `WarningSignal` calls around `Among`. Draw every path and target below all figures. Leave `intent` in `Marks` above them. Suppress duplicate primitive warnings in `Battle.Warning` when their art is present. If a visibility mask fails to load, leave its normal warning visible. If only B is unavailable, A can run alone.

## When to apply each treatment

| Phase | A · Local clutter | B · Covering soldiers |
| --- | --- | --- |
| No warning | Normal scene | Fully opaque |
| Tracking before lock | Follow the visible aim at 34% strength | Fully opaque |
| Aim locks | Rise from 34% to full over 8 ticks | Start only in the last 24 ticks and only after lock |
| Whole preparation or independent hazard warning | Rise from zero to full over its first 8 ticks | Start in the final 24 ticks before that individual strike or hazard starts |
| Release, interruption or disappearance | Drop that warning immediately | Recalculate from remaining warnings immediately |

Use the game's actual warning intervals. For an attack with a lock, the length of B is the smaller of 24 ticks and `Run.Lock(e)`. For independent warnings cap it at the visible time remaining from creation. Ease B from zero to full over the first 8 ticks of its window, shortened for a shorter window. Count the first eligible tick as one. For all ramps use smoothstep, `S(u) = u² × (3 − 2u)` after clamping u to 0…1. Pause with simulation time. Never extend a wind-up or wait for a fade to finish.

## A · Give the ground room

Apply each row once. For each warning calculate `strength × S((outer − d) / (outer − inner))`, using its own A strength from the table above. At each pixel or sample use the **largest** contribution. Multiply existing opacity by one minus that contribution times the maximum cut. Keep premultiplied colours consistent. Avoid multiple cuts on the same pixel when paths cross.

| Layer | Inner / outer | Maximum cut or adjustment |
| --- | --- | --- |
| Friendly hit and support graphics | 3 / 16 px | 73.5% opacity cut where pixels overlap |
| Acorns and amber | 10 / 31 px | 73% cut. Take the strongest sample at (0,−6), (0,−16), (±5,−9) from the drop |
| Ordinary enemy health bars and minor badges | 8 / 24 px | 69% cut. Probe the centre and 14 px either side |
| Soil directly under the thorns | 1 / 8 px | Darken toward RGB (11,12,15) by 30–43% with stable soil variation, once below the paint |
| Bright thorn tips | Core only | Lift straight RGB by up to 11% once where the source RGB sum exceeds 192. Preserve alpha and hue family |

Keep the player sprite, held weapon, foot marker, weather, hostile attacks, missiles, active hazards, critical status cues, intent marks and HUD at normal opacity. Keep copper in the spirit warnings. No outlines above sprites, filled threat shapes or merged boundaries.

## B · Reveal only what a soldier covers

- Only consider idle or walking Livonian and Teutonic soldiers. Protect every attacker, including someone else's attacker. Check `FoePose`, wind-up, prayer, charge, rush, release and recovery. Keep the hero, spirits, plague figures, bosses and special poses solid. When a soldier starts an attack or stops overlapping, restore it that frame.
- Use the actual opaque parts of the current flipped sprite. Sample `lower-body.png` in the same 160 × 112 local frame with feet at (64,96) before mirroring. Rows 0–63 stay unchanged. Weight rises to 1 at the feet. An empty rectangle, a near miss, or just a helmet crossing a line cannot trigger a fade.
- For the reference, count each overlapping core pixel once, weighted by original sprite alpha × body weight, both normalized. For weighted area p, use `S((p − 4) / 44)`. At 4 or fewer equivalent pixels keep the sprite solid. At 48 or more allow full strength. Multiply by B's time ramp.
- For unequal ramps, keep the strongest ramp at each core pixel. For each distinct positive ramp r, measure area p covered at strength ≥ r. Use the maximum of `r × S((p − 4) / 44)` as the soldier's factor. Apply once to that sprite. The opacity multiplier is `1 − 0.73 × factor × body weight`. Even a fully covered boot keeps 27% opacity. No global enemy-count threshold.
- Cull by transformed field bounds first. Cache small alpha spans for the sprite frames and the mask cores at import or load. Reuse buffers. Avoid GPU readback, per-enemy render targets and full-screen work per enemy. Skip visibility work when there are no warnings.

## Cases to check in MonoGame

| Case | Expected |
| --- | --- |
| Livonian bow, Teutonic bow, knight follow-up | Two lanes at ±0.095 rad or one as appropriate. Recompute the repeat strike from its new facing. Clear the charge warning on departure |
| Priest, wraith and Nightmare | Use spot row 0 for priest attacks and row 1 for wraith strikes. Prayer is separate. Give each echo its own clock. Cells 0–7 warn through tick 65. At tick 66 retire the mask. Skip impacts 8–9 |
| Vėlė, Kaukas and Žaltys | Retain Vėlė's open rear and centre, the actual landing target and the lunge direction. Leave the post-hit sweep alone |
| Plague | Only row 0 warns. Keep grain cell 7 over each waiting patch until its own start at offsets 0, 15 and 30 ticks. Row 1 is active and cannot drive a fade |
| One warning cancels as another locks | Remove just the cancelled instance. Preserve other committed paths, including independent patches and echoes. Check paused, interrupted and off-screen cases |
| Night rain with stacked supports | Compare the matched crops at 1×. Confirm heads and all attackers remain solid, bars recover, and no warning pops above the hero. Check frame cost with and without the effect |

**Art checks completed.** The 76 mask cores match the source threshold pixel for pixel. In the staged peak, 12 of 88 enemies received some lower-body fade. Cancelling every warning returned the two scene renders to an exact match. The comparison uses the supplied masks and project sprites. This is an art test. Runtime cost, player recognition and in-engine behaviour still need checking.
