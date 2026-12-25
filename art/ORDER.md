# Art order

**One order is running: A-001.** The director's own task to ChatGPT, the characters and weapons, goes on beside it.

Claude writes each order here after the director has said yes to it. Large orders start with one sample.

## A-001 · Two corrections to the weapon artbook

The director said yes to these points on 25 December 2026. **Changed the same day: the enemies will be redrawn later. Draw no enemies now, also no footman sample.** The exact sizes are Claude's suggestions. If a drawing looks better a little outside them, say so in the manifest.

**FOR:** The look of the fight, before more heroes or weapons are drawn in the new style. Nothing goes into the game yet.

**Keep:** the painted style, Herkus B with the combat hammer, and the paintings of both weapons. Only the small fight drawings change.

All sizes below are screen pixels at 1280 × 720, as in your `grips.json`.

### 1. The ferry pole looks like a rifle

- **See:** [plate 03](https://github.com/k0zuki/ARPG/blob/d918d0ccb3f9708adb5f8cce5b239cd124164bfc/art/concepts/Arms/Armoury-01/Plates/03-sweep.png), poses Sweep and Carry.
- **Wrong:** in the painting the shaft is about 38 times as long as it is thick. In his hands it is about 13 times: 75 long and 6 thick. The end flares like a gun stock, and the red tie and rope loop hang below the middle like a trigger and a magazine.
- **Wanted:** much longer and thinner, like the painting. About 115 to 120 long, clearly longer than Herkus is tall (66). Shaft about 4 thick with its outline. The blade is narrow with straight sides and a rounded tip, about 8 wide, and does not flare. Tie and loop are small and sit close to the blade.
- **Hands:** further apart, both on the shaft, with pole showing behind the rear hand.

### 2. The pitchfork's prongs nearly vanish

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
| `check-day.png`, `check-night.png` | 1280 × 720, the Split Oak: Herkus with the pole and Herkus with the fork, among today's enemies. Nothing enlarged |

**NOT LIKE THIS:** a rifle, a paddle for a small boat, a dinner fork.

**ACCEPTED WHEN:** in both check pictures, without zooming in, the director sees at once a long boat pole and a fork with two prongs.

**Later, not now:** the enemies are drawn more coarsely than Herkus and will be redrawn. They get their own order.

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
