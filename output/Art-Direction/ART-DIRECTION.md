# VELNIO NEŠTI  /  Vaidilutė

**Žemaitija, 1259** · Art direction study 01

At the ford a woman sings for the drowned. A second voice starts exactly where she has just been standing. The boatman stops rowing.

## The choice

Use the Listener on the left of the costume sheet. She has the clearest shape in the rain. Her forehead is bare, with flax-blond hair pinned in a plait at the back and one braid falling outside the line of her jaw. A short oat-coloured wrap opens over pine-green wool. On one shoulder a bronze horseshoe brooch catches the last of the firelight. Two red ends trail from the woven waist sash, or *juosta*. This is where the eye follows her turn.

The road cape is for the crossing of the shallows. Save the long veil for when she must name the dead. It makes her smaller and quieter in a room.

These designs draw on Baltic dress and materials. The costume combinations, patterns and supernatural use of song belong to the fiction. The reference to *sutartinės* brings a northeastern Lithuanian tradition into this Samogitian setting deliberately. Before final art, check the exact dress, brooch, weave and language with Lithuanian specialists.

## Two distances

**Selection and dialogue.** Keep faces human. A hard black shadow can carry half the expression, with small hatching for the wet texture. The listener's lips part when she recognises a voice. In the lament her eyes close and her hand goes to her ear. Let the ferryman react a beat later. If he has a dry line, let him say it without a smile.

**At the ford.** Start with the detailed pose at 78 pixels tall in a 1280 × 720 frame, against soldiers about 54–57 pixels tall excluding weapons. At 66 pixels, try the more compact sprite and decide how much animation detail to keep. Avoid stretching the figure to fit a collision shape. Each pose has a foot anchor. The pin and the upper fold of the wrap catch the light. The feet stay dark inside an ivory ellipse.

**Call and answer.** Give the first ring a long amber stitch and the second a short blue one. Their meeting makes two small knots. A hostile crossbow uses a long broken red line with a pointed end. Let the clasp catch a few grains of amber when the song starts, then die down. Keep the marker and the light edge when all spell effects are off.

| Colour | Working value | Use |
| --- | --- | --- |
| Alder | #182727 | Recesses of trees and water |
| Pine | #334934 | Dress and large folds |
| Flax | #E6CE9E | Shoulder and hair highlights |
| Madder | #9B3527 | Woven belt and selvage |
| Bronze | #C48B4E | Pin, small interface details and call |
| Reply | #94CBC1 | Second voice |

## Assets

| Files | How to use them |
| --- | --- |
| 01, 02 | Selection painting and three full-length costumes |
| 03 | Empty environment painting for the ford study, a single static view |
| 04 | Lament portrait with alpha for conversations |
| 05 | Compact RGBA test atlas. Read eight columns left to right and three rows from the top. Each cell is 56 × 48 with origin (28, 42). Row 0 listens, row 1 strides and row 2 sings. The viewer previews each sequence at about seven frames per second. One facing only. |
| 06, 07 | Detailed pixel-style pose concept and separate transparent art for sizing in the mockup. These three key poses still need production redraws and animation. |
| 08 | Three transparent patrol concepts, used to test figure contrast |
| 09–14 | Dialogue, combat, scale comparison, combat with effects off, and selection layout at 1280 × 720 |
| atlas.json | Sprite cells and foot origins for the compact strip and detailed studies. Coordinates are in source pixels from top left. |
| weave.cjs | Source of the compact sprite drawings. Run from a project root containing output/Art-Direction/ with Node and pngjs installed. |

The companion HTML is self-contained. Click the tabs or use the arrow keys to move through six studies. Under **Sprites**, play or step through the drawings. Under **The ford**, switch between treatments and poses. Click the height control to compare 66, 78 and 96 pixels for the detailed figure with the same enemies. The compact figure stays on its own pixel grid.

## Next production test

Draw one directional run and one singing phrase at the chosen detail level. Test a sudden turn with the belt, braid and hem trailing at different speeds. Capture the darkest patch of ground and a crowded crossing in MonoGame. If the jaw disappears, separate the braid from the neck by a pixel before increasing the glow. If the firing line disappears behind the song, lower the ring intensity first.

This package explores art direction. The MonoGame project and its executable builds are unchanged.
