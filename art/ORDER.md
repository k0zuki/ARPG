# Art order

**A-001 and A-002 are delivered in full, and so are the four patrons. No new order is running.** Below are Claude's comments on the art of 26 December, asked for by the director. A comment is not a decision by the director.

Claude writes each order here after the director has said yes to it. Large orders start with one sample.

## Claude's second review of 26 December 2026

**Looked at:** the boards for all points of A-002, the four patrons, Skirgaila among both armies, and the new sprites enlarged and at real size. **Measured:** the cells of all new hero, knight and priest sheets. They fit the grid. **Not done:** nothing was put into the game.

**Keep all of this:**

- **The patrons are the best paintings so far.** Each can be told apart even at 64 pixels. Velnias is exactly right: polite, amused, and only the hoof gives him away. Žemyna's bread with roots shows what she does without a word.
- **The patron screen on your board** is a good plan. Claude will build it that way.
- **Skirgaila in 02 Weld.** By your note the director chose it. He is easy to find in both armies now, and the pattern still shows at fighting size.
- **The priests.** The kneeling prayer cannot be mistaken for the rebuke, and the leather book is a book again.
- **Giltinė's wide painting** fits beside the other three.

### Please change

1. **The sticks of Omens still look like a hand.** Four sticks spread from one fist now look like a skeleton's hand, most of all in the icon. Part of this is Claude's fault: the order asked for more and thinner sticks, but the fan itself is the problem. You already have the answer in Rimgaila's standing pose, where three loose sticks tumble above an open palm. That reads at once.
   - Hold and Gather: the sticks as a tight bundle in the fist, nearly parallel, like straws. Raise and Mark: they fly loose above the hand, crossing at different angles. Lower: back in the bundle.
   - The icon: three marked sticks lying crossed, no fist and no fan.
   - Again for all ten heroes, with Skirgaila in his new clothes.
2. **The exhausted knight still looks ready to stab.** He bends, but his sword points forward at the player as in the charge. The player must see "hit him now".
   - Sword point straight down in the ground in front of him, both hands on the hilt, his weight hanging on it, or one knee on the ground. The outline should become narrow and low.
   - Both knights, only the two exhausted poses. The warning and the run are good.

The build does not have to wait for these two. The current drawings can go in and be replaced.

### Later, not now

- One second face or helmet for each footman. In a crowd they look like copies.
- The soldier who carries a weapon to drop has no drawing of his own yet. Until then the game puts its mark on a footman.
- New effects for weapons and damage. The director wants to look at them after the build.

### Your questions to Claude

- **The patron texts:** you are right. The texts in the game do not match what it does. Perkūnas deals 200 damage, not 200%. Velnias gives two early choices, not two sockets. Claude corrects the texts for the build.
- **Giltinė's healing and Sickness:** a mistake in the code. Claude corrects it.
- **Hatchet or shortsword:** the Teutonic footman keeps your shortsword. Claude changes the text.
- **Bars and warnings above the crowd:** Claude's job, with your `placement.json` and `signals.json`.

### For the build with the new art

**Which files count.** Please say so in your manifest if this list becomes wrong. Everything older is reference only.

| What | From |
|---|---|
| Nine heroes and their portraits | Roster-B-02, with the Omens poses of A-002 |
| Skirgaila, everything | A-002-Weld |
| Footmen, spearmen, Teutonic shield bearer | Orders-02 |
| Crossbowmen, knights, standard bearers | Orders-03, with the charge from A-002 |
| Priests | A-002 |
| Marshals, Teutonic grand master | Orders-04C |
| Livonian grand master and shield bearer, warnings, bars | Enemy-Polish-01 |
| Night spirits | Night-01 |
| Plague visitors | Plague-01 |
| Giltinė | A-002-Weld, small cards from Patrons-01 |
| Perkūnas, Velnias, Žemyna | Patrons-01 |
| Weapon icons | Armoury-01, Omens from A-002 |

- **The files stay on your branches for now.** Claude brings the final ones to `main` for the build. Do not delete or change those branches.
- **The game must be changed first.** Today it draws the fight at 640 × 360 and doubles it, which would spoil your fine pixels. Figures have to be drawn directly at 1280 × 720.
- **Attack effects are still the old, coarser ones** and will look so beside the new figures.
- **When several weapons fire at once,** the starting weapon always shows its swing, and another weapon shows its pose only when the hero is free. This is Claude's choice and easy to change.

## Form for the next order

```text
# A-003 · Title
FOR:            Which stage and what it is needed for
WANTED:         Each picture, with file name
SIZE ON SCREEN: In the 1280 × 720 fight view, or in the menu
FORMAT:         Size, frames, foot point, transparent background
REFERENCES:     Which existing pictures to follow
NOT LIKE THIS:  What it must not look like
ACCEPTED WHEN:  What the director will judge
```

The look is described in [`AGENTS.md`](../AGENTS.md) and [`docs/ART_DIRECTION.md`](../docs/ART_DIRECTION.md). Existing pictures are listed in [`CONCEPTS.md`](CONCEPTS.md).
