# Art order

**One order is running: A-001.** The director's own task to ChatGPT, the characters and weapons, goes on beside it.

Claude writes each order here after the director has said yes to it. Large orders start with one sample.

## A-001 · Three corrections to the Herkus and weapon artbooks

The director said yes to these three points on 25 December 2026. The exact sizes are Claude's suggestions. If a drawing looks better a little outside them, say so in the manifest.

**FOR:** The look of the fight, before more heroes, weapons or enemies are drawn in the new style. Nothing goes into the game yet.

**Keep:** the painted style, Herkus B with the combat hammer, and the paintings of both weapons. Only the small fight drawings change.

All sizes below are screen pixels at 1280 × 720, as in your `grips.json`.

### 1. The ferry pole looks like a rifle

- **See:** [plate 03](https://github.com/k0zuki/ARPG/blob/d918d0ccb3f9708adb5f8cce5b239cd124164bfc/art/concepts/Arms/Armoury-01/Plates/03-sweep.png), poses Sweep and Carry.
- **Wrong:** in the painting the shaft is about 38 times as long as it is thick. In his hands it is about 13 times: 75 long and 6 thick. The end flares like a gun stock, and the red tie and rope loop hang below the middle like a trigger and a magazine.
- **Wanted:** much longer and thinner, like the painting. About 115 to 120 long, clearly longer than Herkus is tall (66). Shaft about 4 thick with its outline. The blade is narrow with straight sides and a rounded tip, about 8 wide, and does not flare. Tie and loop are small and sit close to the blade.
- **Hands:** further apart, both on the shaft, with pole showing behind the rear hand.

### 2. The enemies are drawn more coarsely than Herkus

- **See:** [Herkus among the enemies](https://github.com/k0zuki/ARPG/blob/239d9c1dc6a064088d01ba0cd9d5727a6a685006/art/concepts/Herkus-Artbook-01/Plates/08-The-Clearing.png).
- **Wrong:** Herkus is drawn in single screen pixels, the enemies in blocks of about two. They look like two different games.
- **Wanted:** the enemies follow Herkus, because the director chose his finer look. This is Claude's reading of the director's yes.
- **Now only one sample: the Livonian footman,** the first figure in `MonoGame/Game/Assets/Oak/units.png`. One standing drawing, facing left as today, in an 80 × 80 frame with the foot point at (40,72). Same size on screen as now, about 52 tall. Same role, shape and colours, with finer pixels and natural proportions beside Herkus. Do not simply enlarge or smooth the old one.
- **The other enemies wait** until the director has said yes to this sample.

### 3. The pitchfork's prongs nearly vanish

- **See:** [plate 10](https://github.com/k0zuki/ARPG/blob/d918d0ccb3f9708adb5f8cce5b239cd124164bfc/art/concepts/Arms/Armoury-01/Plates/10-fork.png), day and night.
- **Wrong:** each prong is about 2 light pixels thick. At fighting size only the shaft is left.
- **Wanted:** prongs 3 to 4 light pixels thick plus the dark outline, with the thick curved shoulder of the painting. Widen the fork head if needed, so that the gap stays open. Still two prongs.

### Delivery

**FORMAT:** To `art/source/A-001/`, with a `manifest.json`. Do not change the files in `Herkus-Artbook-01` or `Armoury-01`.

| File | What |
|---|---|
| `sweep-whole.png`, `sweep-held.png`, `sweep-equipped.png` | Five poses, 800 × 112, cells and foot point as in Armoury-01. "Equipped" is Herkus holding it |
| `fork-whole.png`, `fork-held.png`, `fork-equipped.png` | The same for the pitchfork |
| `grips.json` | The new hand points for these two weapons |
| `livonian-footman.png` | The enemy sample, 80 × 80 |
| `check-day.png`, `check-night.png` | 1280 × 720, the Split Oak: Herkus with the pole, Herkus with the fork, and the new footman beside two old enemies. Nothing enlarged |

**NOT LIKE THIS:** a rifle, a paddle for a small boat, a dinner fork, a smooth painted enemy without visible pixels.

**ACCEPTED WHEN:** in both check pictures, without zooming in, the director sees at once a long boat pole and a fork with two prongs, and the footman and Herkus look like they belong to one game.

**Not decided, so do not take it from here:** whether each hero gets full poses for every weapon or only for the starting weapon.

## Form for the next order

```text
# A-001 · Title
FOR:            Which stage and what it is needed for
WANTED:         Each picture, with file name
SIZE ON SCREEN: In the 640 × 360 fight view, or in the menu
FORMAT:         Size, frames, foot point, transparent background
REFERENCES:     Which existing pictures to follow
NOT LIKE THIS:  What it must not look like
ACCEPTED WHEN:  What the director will judge
```

The look is described in [`AGENTS.md`](../AGENTS.md) and [`docs/ART_DIRECTION.md`](../docs/ART_DIRECTION.md). Existing pictures are listed in [`CONCEPTS.md`](CONCEPTS.md).
