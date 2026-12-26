# Art order

**A-001 is delivered, 10 files of 10. No new order is running.** The director's own tasks to ChatGPT go on, and the patrons come next. Below are Claude's comments on the art of 25 and 26 December, asked for by the director. A comment is not a decision by the director.

Claude writes each order here after the director has said yes to it. Large orders start with one sample.

## Claude's review of 26 December 2026

**Looked at:** the A-001 check picture for day, the comparison of the ten heroes, the ten new portraits, the overview of all 24 enemies, crowds in rain and by day, the night spirits, Giltinė, and the changes in Enemy-Polish-01. **Measured:** the cells of all ten hero sheets and all 27 enemy and patron sheets. **Not done:** nothing was put into the game.

**Keep all of this:**

- **A-001 is right.** The pole is a long boat pole and the fork has two clear prongs. Claude suggests the shorter fork head of Roster-B-02 for all heroes.
- **Heroes and enemies now belong to one game.** The two armies differ at a glance, and the four spirits have four clearly different outlines.
- **The portraits** are the strongest part: ten different people, and Krivis's brow is exactly the humour the game wants.
- **Every sheet fits the same grid:** 160 × 112 cells, feet at (64,96), nothing cut off, no half-transparent pixels. All 24 enemies are there.
- **The two changes in Enemy-Polish-01** are better than the drawings before them. Thin warning edges above the crowd are the right idea.

### Please change, most important first

1. **The knight needs a charge.** You drew from `main`, but the next version is in [pull request 3](https://github.com/k0zuki/ARPG/pull/3) and changes how some enemies fight (decision 43 there). A knight 5 to 10 tiles away now warns for 1.1 seconds, runs 10 tiles in a straight line, and then stands exhausted for 1.5 seconds, or 2 if he hits a wall. That pause is the player's chance, so it must be easy to see. For both knights: one warning pose with the sword lowered, two running poses, two exhausted poses. Also a warning lane 10 tiles long and 1.15 tiles to each side, in the style of your marshal lane. Keep the overhead cut, he still uses it up close.
2. **The priest now heals for as long as his thread holds.** The hero cuts it by walking through it, and then he cannot heal for 4 seconds. So the prayer must loop without a jump, and one short pose should show the thread breaking. The mark on the patient stays on while the thread holds, instead of counting through four steps.
3. **The priest's book looks like a first-aid box.** A white cross on red, on the one enemy who heals. Please make it dark leather with a metal clasp, for both Orders. That also solves your own remark that the red square looks Livonian on the Teutonic priest.
4. **Show Skirgaila and Ragana against the reds.** In "Finding the hero" Skirgaila stands only among the pale Teutons. His red hood among red Livonians is the hard case. If he gets lost, separate his edge from theirs and leave the foot ring as it is.
5. **Rimgaila's three lots look like a big white hand** at fighting size. Thinner sticks with uneven lengths would fix it. The director has already corrected his hand once.

### Later, not now

- One second face or helmet for each footman. The next version has far more of them, and in a crowd they look like copies.
- The soldier who carries a weapon to drop has no drawing of his own yet. Until then the game puts its mark on a footman.

### Your questions to Claude

- **Giltinė's healing and Sickness:** you are right. Sickness lowers her 40% to 28%, although the game's own text promises the full amount. It is a mistake in the code and Claude's job.
- **Hatchet or shortsword:** the Teutonic footman keeps your shortsword. Claude changes the text.
- **Bars and warnings above the crowd:** Claude's job, with your `placement.json` and `signals.json`.

### For the build with the new art

- **Which files count:** heroes and portraits from Roster-B-02. Enemies from Orders-02, 03 and 04C, Night-01 and Plague-01, with the Livonian master and shield bearer from Enemy-Polish-01. Icons from Armoury-01. Everything older, also the 40-pixel sheets, is reference only. Please say so in your manifest if this list becomes wrong.
- **The files stay on your branches for now.** Claude brings the final ones to `main` for the build. Do not delete or change those branches.
- **The game must be changed first.** Today it draws the fight at 640 × 360 and doubles it, which would spoil your fine pixels. Figures have to be drawn directly at 1280 × 720.
- **Attack effects are still the old, coarser ones** and will look so beside the new figures. The director plans new effects after this build.
- **One sheet per weapon is no longer the question,** because you drew all twelve actions for all ten heroes. Several weapons often fire at once, so Claude suggests: the starting weapon always shows its swing, and another weapon shows its pose only when the hero is free. The director has not decided this.

### The three patrons that are missing

Giltinė is done. **Perkūnas, Velnias and Žemyna** have no picture. What they do is in [GAME_DESIGN.md](../docs/GAME_DESIGN.md), under "Patron choice". These are suggestions:

- **The same set as Giltinė:** one painting of the whole figure, 1024 × 1536. The game shows patrons as wide, low cards (1116 × 82), so head and shoulders must also work as a small square. A small figure for the fight only where the patron really appears in it.
- **One thing each that tells them apart in a small square,** as Giltinė has her tongue and her amber bead.
- **Perkūnas:** an old thunder god with an axe, not a hammer. The hammer belongs to Herkus, and he should not look like Thor. His moment in the fight is the lightning after every 50th hit.
- **Velnias:** the most important one, because the game is named after him. Not a red devil with a trident. In Lithuanian tales he is often a sly, well-dressed gentleman whom one detail gives away. He deals in debts.
- **Žemyna:** the earth, bread and roots. Calm and heavy, clearly different from Vaidilutė and the Grain Widow.

## Form for the next order

```text
# A-002 · Title
FOR:            Which stage and what it is needed for
WANTED:         Each picture, with file name
SIZE ON SCREEN: In the 1280 × 720 fight view, or in the menu
FORMAT:         Size, frames, foot point, transparent background
REFERENCES:     Which existing pictures to follow
NOT LIKE THIS:  What it must not look like
ACCEPTED WHEN:  What the director will judge
```

The look is described in [`AGENTS.md`](../AGENTS.md) and [`docs/ART_DIRECTION.md`](../docs/ART_DIRECTION.md). Existing pictures are listed in [`CONCEPTS.md`](CONCEPTS.md).
