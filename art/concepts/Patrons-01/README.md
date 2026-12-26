# The four patrons

**PROPOSED** · Patron studies 01 · Art for review

Open [Patrons.pdf](Patrons.pdf). Choose a figure on the cover. On a patron page, select the large portrait to see the full figure, then the wide painting. Select that painting to return. The small faces switch patrons. The empty diamond opens the [five choices](Boards/Choice.png).

The [lineup](Boards/Patrons.png) puts the new paintings beside Giltinė from [A-002-Weld](https://github.com/k0zuki/ARPG/commit/8c542708dfc5a1029239b019d76d519587955954). Use her revised upright with the thin tongue. Her paintings and rescue poses stay in that delivery.

## PROPOSED · What should read first

| Patron | List portrait | Full figure |
| --- | --- | --- |
| [Perkūnas](Boards/Perkunas.png) | A cold axe edge beside a square beard. | The cloak hangs heavy despite the wind. Oak leaves sit behind the open brooch. |
| [Velnias](Boards/Velnias.png) | A gold coin and a smile higher on one side. | Follow his courtly bow down to the cloven hoof beside the polished boot. |
| [Žemyna](Boards/Zemyna.png) | A dark ring of braids over three cuts in a rye loaf. | Follow the roots between her fingers to the soil around her feet. The Grain Widow keeps the wheat crown. |
| [Giltinė](Boards/Giltine.png) | The profile, amber bead and tapering tongue. | Winding cloth and hair trail in the same wind. Existing art for comparison. |

## PROPOSED · Handoff for the trial

Source PNGs are in `art/source/Patrons-01/`. The source manifest records the crop coordinates, original generation prompts and layout revisions. The paintings include the setting. No lettering is baked in.

| File | Dimensions | Use |
| --- | --- | --- |
| upright.png | 1024 × 1536 | Full figure for each new patron. Keep both feet in frame. |
| wide.png | 1672 × 941 | Full-screen painting for each new patron. Preserve proportions. Keep text left and controls low. |
| card.png | 512 × 512 | Master portrait for all four patrons. |
| card-64.png | 64 × 64 | Native row portrait for all four patrons. Draw at 1×. |

The choice board uses the current grove and the five existing row rectangles in Menu.cs at 1280 × 720. In each 1116 × 82 row the portrait starts 67 px from the left and 9 px from the top. The name starts at 154 px and the description at 361 px. The number diamond stays centred at 39 px. The gold row shows the choice being inspected. The current pledge remains unbound. The proof uses proposed type, spacing and shorter text. The four separate detail boards explore an inspection view. These are mockups. No new input or game state is implied.

Inspect the PNGs at 100% for the size check. All 20 portrait placements across the five menu boards were compared with the source cards pixel for pixel. The PDF uses compressed copies. The three new patrons act through their favours in this trial. They have no on-screen bodies in combat, so this set contains no new fight strips.

## UNDECIDED · Text for Claude to reconcile

The boards follow the trial behaviour in `MonoGame/Core/Oak/` and the patron choice table in GAME_DESIGN.md. Gameplay, planner data and the live menu are unchanged.

| Patron | Check before the next build |
| --- | --- |
| Perkūnas | rules.json says 200%. Damage.cs passes 200 base lightning damage within two tiles on every 50th primary hit. |
| Velnias | rules.json describes two locked sockets. Run.cs offers two early drafts in a regular run. Build.cs charges 5 maximum HP to move a support out of starter position 2 or 3 and refuses a move that would leave less than 25. |
| Žemyna | Screen.cs can still offer bread after a crossing. Run.cs only lets the player eat before spending the first morsel. Actions.cs roots nearby foes on the first three qualifying pairs. |
| Giltinė | The 40% heal is the base amount. Run.cs applies the sickness reduction to healing. The earlier order already flags the difference. |

**UNDECIDED** · The director still needs to judge the faces at game size in a build. Claude handles integration. This branch changes art only.
