# Omens and the winded knights

**APPROVED for integration** · The director selected both fixes from the [second review](https://github.com/k0zuki/ARPG/blob/1d984da33584f8f2913bcc65489df0456dff43f4/art/ORDER.md) of 26 December. Final visual approval follows an in-game check.

Use the [source manifest](../../../source/Omens-Knights-01/manifest.json) for the replacement files. The rows labelled “Proposed” show the selected poses. The original boards and animation are unchanged.

[Compare the poses](Comparison.png) · [Watch the change](Motion.gif) · [All ten heroes](Omens.png)

The current row shows the delivered art from A-002 and A-002-Weld. All scenes are staged at 1×. The GIF samples the poses at 25 fps, abbreviates the warning, compresses the travel distance and pauses between casts. The data files retain the game timing. No playable build has been changed.

## Omens

Three marked sticks stay together during Hold, Gather and Lower. During Raise and Mark, the casting hand opens and the sticks tumble above it. The icon uses three crossed sticks. Skirgaila wears 02 Weld. Rimgaila keeps his existing idle toss.

For each hero, draw the full strip or draw the new gear over the new figure. The open palm belongs to the figure. Replace the three Omens strips together, including the figure row for Raise and Mark. Retain all other actions, all 160 × 112 cells, the (64, 96) foot anchor and the existing hand coordinates. Omens occupies row 9 or cells 57–61 of the 72-cell layout, counted from zero. The five phases last 130, 160, 95, 125 and 170 ms. The two icons replace the same sizes in A-002.

## Brother knights

Use the five-cell charge strip for each faction with its matching JSON. The first three frames are unchanged. During the two recovery frames the knight drops to one knee with both hands on the hilt. The tip remains at (96, 96) as the shoulders fall. The old 97 and 98 px outlines narrow to 67 and 66 px. Keep A-002’s lane warning and Orders-03’s close cut. No change to timings.

## Checks

All 50 Omens poses have identical hand anchors to the earlier strips. The new figure and gear layers reproduce every full frame pixel for pixel. Body changes stay within the casting hand area. Both factions retain every warning and run pixel, plus all charge timings. Combat against moving crowds in the new build remains untested.
