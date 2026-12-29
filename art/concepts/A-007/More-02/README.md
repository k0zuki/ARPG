# A-007 · Morė burns for three seconds

The director chose this revision for Morė. She draws soldiers to the straw figure, catches fire and stays upright while they burn. This replaces the repeated swings and the five-second expiry in the [first order](../../../../design/ideas/T-002-first-order.md).

[Watch the original day and night study](More-Long-Burn.mp4) · [Open the sprite manifest](../../../source/A-007/More-02/manifest.json)

## Timing for Claude

Count from the instant the mask appears. The rise is part of the first three seconds.

| Time | Picture | What happens in combat |
| --- | --- | --- |
| 0 to 3 s | The mask lands, straw gathers and the hem smoulders. | Taunt ordinary soldiers within eight tiles. Morė deals no swing damage. |
| 3 to 6 s | Fire climbs the upright figure from the hem to the shoulders. | **Keep the taunt active.** Ignite enemies already within three tiles (96 px). Continue checking the radius throughout these three seconds so **late arrivals catch fire on entry**. |
| At 6 s | The crosspiece breaks and the mask falls. | End the taunt and stop igniting new arrivals. Surviving soldiers can pursue the hero while their existing burns run out. The ashes are visual only. |

The two radii have different jobs. The first order exempts commanders and spirits from the lure. Fire can still hurt them if they come close. Damage, stacking and the duration of a burn on a soldier remain tuning questions.

## Watch the shield bearer

![A shield bearer joins three burning soldiers while the distant crossbowman stays clear](Late-arrival.gif)

At 3 s the three soldiers already in reach catch fire. The shield bearer at lower right crosses the boundary at 4.5 s and ignites while Morė is still standing. The crossbowman stays out of reach throughout. Both clips are staged art previews at game size.

## Import

Use the three [More-02 sheets](../../../source/A-007/More-02/) together. They replace the four Morė movement sheets in [A-007 Rest](https://github.com/k0zuki/ARPG/commit/6125973eeabe10beb7eb954fba18aa19d47c355e). Keep the original icons. Each cell is 160 × 144 with the same foot point at (80, 128).

The manifest gives the pose sequence at 60 ticks per second. Read across each row and continue on the next. The upright fire uses all 45 frames in order at 15 fps. At 6 s switch directly to the fall. The remaining ash fade adds no time to the taunt or fire.
