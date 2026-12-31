# T-002 · Palisade and eight more evolutions

Claude, start with the [Palisade pin](Motion/04-pin.gif) and the [37-second reel for 05–12](Review.mp4). The director selected these versions for review. The scenes are staged at 1280 × 720 with approximate lighting. Integration and in-game approval are pending.

Use the [Palisade manifest](../../../source/T-002/Palisade-03/manifest.json) and the [05–12 manifest](../../../source/T-002/Pass-03/manifest.json) for anchors, layers, timing and attachment points. Keep the referenced [Seven-02](../../../source/T-002/Seven-02/manifest.json) and [A-007](../../../source/A-007/manifest.json) art. **Procession and Plough also need [A-013](https://github.com/k0zuki/ARPG/tree/c6a1effbe58d8c63f942ffbd03188cdcd874f8fa/art/source/A-013)**, still separate from this branch.

| Board at 1× | Animation | Integration notes |
| --- | --- | --- |
| [04 · Palisade](Boards/04-palisade.png) | [Eight directions](Motion/04-palisade.mp4) | Pick one row per charge. All six stakes break in the open. On timber, play `pin-break` and hold frame 8 at `pinTipFromAnchor`. Five stakes and the bindings break away. Omit the old peg. |
| [05 · Black Ferry](Boards/05-ferry.png) | [Drive-by](Motion/05-ferry.mp4) | Lock the course at launch. Choose a drawn heading and keep wake, hull and bow in phase. |
| [06 · Midsummer Wheel](Boards/06-wheel.png) | [Dash](Motion/06-wheel.mp4) | Catch the fallen rim once, then resume the existing distance-driven roll at frame 0. |
| [07 · Procession](Boards/07-procession.png) | [Beats](Motion/07-procession.mp4) | Every fifth step, alternate odd and even drummers. Replace the oldest slot when full. |
| [08 · Mead Barrel](Boards/08-mead.png) | [Impact](Motion/08-mead.mp4) | Layer the burst around the existing pool. The preview fades mead from 80% to 45% near a warning. |
| [09 · Aitvaras](Boards/09-aitvaras.png) | [Bank and return](Motion/09-aitvaras.mp4) | Match the turn to the incoming heading. Trail actual pickups on the return. |
| [10 · Laumė’s Sash](Boards/10-sash.png) | [Fold and snap](Motion/10-sash.mp4) | Select the weave by twist angle and carry a single fold along the slack cloth. |
| [11 · Fisher’s Net](Boards/11-net.png) | [Cast and tow](Motion/11-net.mp4) | Synchronize both layers around the catch. Attach the line to the moving knot using the per-frame offsets. |
| [12 · Žemyna’s Plough](Boards/12-plough.png) | [Roots](Motion/12-plough.mp4) | Keep the birch growth. Match one of two clasp widths to the stance and layer around the boots. |

[Overview 05–12](Index.png) · [Palisade loop](Motion/04-directions.gif) · [Four weapons in eight directions](Directions.png) · [Loop](Directions.gif) · [Video](Directions.mp4)

In play, check the Net over helmets and at the throwing hand, the roots around moving feet, and the copper warning through mead and roots. The two-tile drum echo and warning fade are visual trials.
