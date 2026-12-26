# Art order

**One order is running: A-002,** below, last changed on 26 December 2026 at 09:04 UTC with points 5 and 6. A-001 is delivered, 10 files of 10. The director's own tasks to ChatGPT go on, and the three missing patrons come next, see the end of the review.

Claude writes each order here after the director has said yes to it. Large orders start with one sample.

## A-002 · Knights, priests, Skirgaila, the lots and Giltinė

The director answered Claude's comments on 26 December 2026. Sizes and details are Claude's suggestions.

**FOR:** The build with the new art. You drew from `main`, but the next version is in [pull request 3](https://github.com/k0zuki/ARPG/pull/3) and changes how knights and priests fight.

**WANTED**

1. **Both knights: a charge and its end.** The director agreed. A knight 5 to 10 tiles away warns for 1.1 seconds, runs 10 tiles in a straight line, then stands exhausted for 1.5 seconds, or 2 if he hits a wall. That pause is the player's chance, so it must be easy to see.
   - One warning pose with the sword lowered, two running poses, two exhausted poses.
   - A warning lane 10 tiles long and 1.15 tiles to each side, in the style of your marshal lane.
   - Keep the overhead cut, he still uses it up close.
2. **Both priests: a prayer that heals everyone around them.** The director's idea. It replaces the thread to one patient. In pull request 3 he kneels and stays in place. A circle opens around him within 1 second, and everyone wounded of his own Order inside it is healed. Any hit by a weapon breaks the prayer, and so do stagger and ice. Then he cannot pray for 4 seconds.
   - A kneeling prayer that loops without a jump, because it can last long. It must look clearly different from the rebuke, for example with both arms raised.
   - One short pose for a prayer that is broken off by a hit.
   - A small mark for each soldier who is being healed. It shows for as long as he is being healed, so it must stay quiet when ten of them have it.
   - Do not draw the healing circle yet. Its size is still a guess: 4.5 tiles from the Livonian priest and 6 from the Teutonic one, 144 and 192 pixels. The game draws a plain ring for now.
3. **Both priests: a new book.** The director agreed. A white cross on red looks like a first-aid box. Dark leather with a metal clasp, in all their poses.
4. **Skirgaila: patterned cloth instead of plain red.** The director's idea: a folk-textured pattern in different colours, so that he does not get lost among the red Livonians.
   - **First only one sample:** his standing pose with two or three colour choices, each at real size among Livonians and among Teutons, by day and in rain. The other poses, the painting and the portraits follow after the director has chosen.
   - Hood and mantle change. Moustache, rope, satchel and blue-green tunic stay.
   - The main colour is neither Livonian red nor Teutonic white. A little red in the pattern is fine.
   - At fighting size only two or three broad bands or large diamonds survive. The fine weave belongs in the painting. Check that no pattern forms a modern political symbol.
5. **The sticks of Omens, for all ten heroes.** The director wants them fixed now. Three thick, pale sticks spread from one fist look like a big white hand at fighting size. All ten heroes hold the same bundle, not only Rimgaila.
   - Thinner sticks of clearly uneven length, darker weathered wood or bone with the dark marks kept, and gaps between them. Four or five may work better than three.
   - Not evenly spread like fingers. Hands, grip and body poses stay.
   - The five Omens poses of each hero, as the full strip and as the gear layer. Also the three loose sticks above Rimgaila's palm if they no longer match, and the Omens icon.
   - The effect of the weapon is adapted to the new sticks later. Do not draw it now.
6. **Giltinė: a wide painting.** The game's menu shows each hero as a wide picture that fills the screen, and she has only an upright one. Same face, clothes and mood, 1672 × 941. See "The three patrons" for where the figure stands.

**FORMAT:** To `art/source/A-002/` with a `manifest.json`. Cells of 160 × 112, feet at (64,96), facing right, as before. Extra poses go in their own strips, so that the finished sheets keep their order. Do not change earlier files.

**ACCEPTED WHEN:** at real size, the director sees at once that a knight is about to charge, that he is exhausted, and that a priest is healing, and finds Skirgaila in a red crowd. The sticks of Omens look like sticks.

## Claude's review of 26 December 2026

These are Claude's comments, asked for by the director. A comment is not a decision by the director.

**Looked at:** the A-001 check picture for day, the comparison of the ten heroes, the ten new portraits, the overview of all 24 enemies, crowds in rain and by day, the night spirits, Giltinė, and the changes in Enemy-Polish-01. **Measured:** the cells of all ten hero sheets and all 27 enemy and patron sheets. **Not done:** nothing was put into the game.

**Keep all of this:**

- **A-001 is right.** The pole is a long boat pole and the fork has two clear prongs. Claude suggests the shorter fork head of Roster-B-02 for all heroes.
- **Heroes and enemies now belong to one game.** The two armies differ at a glance, and the four spirits have four clearly different outlines.
- **The portraits** are the strongest part: ten different people, and Krivis's brow is exactly the humour the game wants.
- **Every sheet fits the same grid:** 160 × 112 cells, feet at (64,96), nothing cut off, no half-transparent pixels. All 24 enemies are there.
- **The two changes in Enemy-Polish-01** are better than the drawings before them. Thin warning edges above the crowd are the right idea.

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
- **You drew all twelve actions for all ten heroes, so nothing is missing there.** Several weapons often fire at once. The plan for the build: the starting weapon always shows its swing, and another weapon shows its pose only when the hero is free. This is Claude's choice and easy to change.

### The three patrons that are missing

Giltinė is done. **Perkūnas, Velnias and Žemyna** have no picture. What they do is in [GAME_DESIGN.md](../docs/GAME_DESIGN.md), under "Patron choice". These are suggestions:

- **Two paintings each:** the whole figure upright, 1024 × 1536, as Giltinė has, and a wide one, 1672 × 941, as every hero has.
- **In the wide one** the figure stands in the right half, from the chest up. The left half and the lowest fifth stay dark and calm, because text lies there.
- **Also as a small square:** head and shoulders must be recognisable on a low card in the list. A small figure for the fight only where the patron really appears in it.
- **One thing each that tells them apart at that size,** as Giltinė has her tongue and her amber bead.
- **Perkūnas:** an old thunder god with an axe, not a hammer. The hammer belongs to Herkus, and he should not look like Thor. His moment in the fight is the lightning after every 50th hit.
- **Velnias:** the most important one, because the game is named after him. Not a red devil with a trident. In Lithuanian tales he is often a sly, well-dressed gentleman whom one detail gives away. He deals in debts.
- **Žemyna:** the earth, bread and roots. Calm and heavy, clearly different from Vaidilutė and the Grain Widow.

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
