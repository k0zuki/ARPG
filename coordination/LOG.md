# Log

Newest first. What was done, how it was checked, what is still open.

## 2026-12-25 · Claude · The same workflow as in the RTS, and an archive

- The director approved the way of working and wants it exactly as in the RTS (decision 30). The workflow, Claude's instructions and the guides for the manager and the code reviewer are now the RTS texts, changed only where this game differs. Added: an outline of the whole game, version 0.1, and the pictures folders of the RTS.
- Old material moved to `archive/` (decision 32). Nothing deleted. The repository stays public (31).
- **The director has played the 4-minute fight several times: it works and is playable.**
- **Checked, with permission, one run on GitHub:** the game builds and all rule checks pass. The results are the same as the saved ones, number for number.
- **Checked in the files:** all 1,471 files matched the checksums of the export before the move. All links work. The tables for heroes, enemies, attacks and weapons match the game's data, except the Wake Drum: the data says 55 stagger, the game uses 36. That was already known, see [open questions](../docs/OPEN_QUESTIONS.md). No passwords or e-mail addresses were found in readable files. All 17 old packages can still be rebuilt.
- **Not checked:** the automated player that dodges, the graphics, and the game on Windows were not run by Claude.
- **Open:** what comes first, ChatGPT's scheduled task, and how the fight felt.

## 2026-12-26 · Claude · Second review of ChatGPT's art

- ChatGPT delivered all six points of A-002 and the patrons Perkūnas, Velnias and Žemyna. By its note, the director chose the yellow cloth "02 Weld" for Skirgaila.
- **Two comments** in [`art/ORDER.md`](../art/ORDER.md): the sticks of Omens still look like a hand, and the exhausted knight still looks ready to stab. The build does not have to wait for them.
- **Found by ChatGPT, confirmed in the code:** the texts of Perkūnas and Velnias do not match what the game does. To be corrected.
- **Checked:** pictures looked at, cells measured. **Not checked:** nothing is in the game, and the art is not merged.

## 2026-12-26 · Claude · Review of ChatGPT's art

- ChatGPT delivered A-001, all ten heroes, all 24 enemies, warnings, and the first patron, Giltinė. Claude's comments are in [`art/ORDER.md`](../art/ORDER.md), as the director asked.
- **Checked:** the main pictures were looked at, and the cells of all sheets measured. **Not checked:** nothing is in the game, and the art is not merged. The final files come to `main` with the build.
- **The director answered the same day:** yes to charging and exhausted knights and to a new book for the priests. Priests should heal an area. Skirgaila gets patterned cloth in other colours, first as a sample. The sticks of Omens are redrawn now, for all ten heroes, and their effect is adapted later. Giltinė and the other patrons also get a wide painting. This is order A-002.
- **Missing:** the patrons Perkūnas, Velnias and Žemyna, and a charging and an exhausted knight for the next version.
- **Found by ChatGPT, confirmed in the code:** Sickness lowers Giltinė's healing from 40% to 28%, against the game's own text. To be corrected.

## 2026-12-25 · Claude · First art order

- ChatGPT delivered two artbooks on its own branches, Herkus and the twelve weapons. They are not merged yet.
- The director said yes to three corrections: a longer, thinner ferry pole, enemies as finely drawn as Herkus, and thicker prongs on the pitchfork. They are order A-001 in [`art/ORDER.md`](../art/ORDER.md).
- **Changed the same day:** the director wants the enemies redrawn later. They were taken out of A-001, which now holds only the pole and the pitchfork.
- **Guesses:** the sizes in the order.
- **Checked:** the pictures were looked at and the weapons measured.
- **Open:** full poses for every weapon, or only for each hero's starting weapon.

## 2026-12-25 · Claude · The RTS workflow, first version

- Written, as a draft for the director: the shared workflow, instructions for Claude and ChatGPT, plan, first milestone, director's page, ideas board, window, art order, guides for the manager and the code reviewer, the pull request form and a check that GitHub can run when someone starts it by hand.
- The director decided that the game's checks run only with permission (decision 29).
- **Not changed:** the game, its numbers, its art, and all old material. Nothing is scheduled.
- **Checked:** links between the documents.
- **Not checked:** the game was not built and its checks were not run, because testing needs the director's yes. The new GitHub check has therefore never run.

## 2026-12-25 · The project comes to GitHub

- Playtest 02, its source, the design record and all original art were exported in one commit, `d4fbcbc`. Older history is in [`history/`](../archive/history/packages.tsv) and [docs/EXPORT.md](../archive/EXPORT.md).
