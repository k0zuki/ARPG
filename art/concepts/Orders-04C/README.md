# The two Orders · Infantry 04C

**PROPOSED** · Priests, marshals and grand masters at B scale

[Before and after](Boards/Revision.png) · [Grand masters in the ranks](Boards/Masters.png) · [Six head studies](Boards/Faces.png) · [Weapon poses](Boards/Orders.png) · [Five attack frames](Boards/Actions.png) · [Rebuke and prayer](Boards/Prayer.png)

[Animated comparison](Boards/Approach.gif) · [Nine ranks per Order](Boards/Ranks.png) · [Single-faction motion](Boards/Single.gif) · [Livonian crowd](Boards/Livonian.png) · [Teutonic crowd](Boards/Teutonic.png) · [Greyscale](Boards/Field.png) · [Day](Boards/Day.png) · [Mixed night wave](Boards/Rain.png)

**APPROVED scope** — Remove the horns from the Livonian grand master’s great helm. Explore a modest change to his sword profile, keeping its length.

**PROPOSED revision** — 04C is a complete replacement set for review. Only **Gameplay/livonian.master.png** changes among the source files. If 04B has already been imported, swap that one sheet. The original 04B set remains at commit d1a9c31f8f6902eb494dbfcadb107dc0a5cfd798.

The Livonian now wears a flat-topped steel great helm with the same worn brass cross, sight slits and vents. His new sword has a straight crossguard with squared ends, a broader blade and a shorter taper. The existing grip, pommel and tip positions match in all 17 poses. Foreshortening, hit timing and reach stay the same. The Teutonic grand master keeps his winged helm and curved guard.

**PROPOSED** — Each Order could appear on its own map. The two crowd studies each put a single master among 31 other soldiers from his Order. The earlier ranks come from Orders-02 and Orders-03.

## Spotting the mini-boss

The Livonian grand master now stands 79 pixels tall in the first idle pose, down from 94 with the horns. His brother knight stands 75 pixels tall. Look for the flat crown against the knight’s swept plume, the brass cross on the faceplate and the broad mantle. In the night crowd, these shapes remain visible when a passing shield covers the sword tip. The Teutonic master and his knight stand 95 and 76 pixels tall respectively.

The knight lifts his sword high behind his head. The master plants his sword, turns and draws the blade back at waist height. The last 450 ms of his warning leave the blade nearly horizontal. The greyscale row on the [master study](Boards/Masters.png) compares the mace, sweep and high cut at native size.

## Faces and equipment

| PROPOSED rank | Livonian Order | Teutonic Crusaders |
|---|---|---|
| Priest | Grey fringe, sunken cheeks and a long nose. Dark madder wool. | Chestnut fringe, freckled cheeks and a pursed mouth. Chalk hood over the shoulders. |
| Marshal | Bald head, leather eye patch, cropped black beard and bared teeth. | Banded helm, blond sideburns and a crooked nose. |
| Grand master | Closed great helm, worn brass cross, straight crossguard and a red cloak. | Heavy brows and a tapering grey beard. Steel wings and a pale cloak. |

The armour and heraldry are stylised for the game. Both review labels use “Grand master” for the shared role. The campaign calls the Livonian commander “Master of Livonia” and the Teutonic commander “Grand Master”.

## Reading the attack

The warning lasts for the first three poses. The fourth pose shows release and the fifth shows recovery. Timing follows the trial combat tables in docs/GAME_DESIGN.md.

| PROPOSED rank | Warning | Time to release | Release |
|---|---|---:|---|
| Priest | Opens a red book and raises two fingers. | 1.60 s | Points to rebuke or opens his hand to heal. |
| Marshal | Raises a flanged mace and holds it above his shoulder. | 1.35 s | Drives forward along one lane. |
| Grand master | Plants his greatsword and turns for a low backswing. | 1.80 s | Sweeps across a broad arc, then recovers. |

The priest checks for eligible allies at release. Both strips share Read, Open and Invoke pixel for pixel. On a healing event, switch to Bless and Lower in the prayer strip. Otherwise continue with Rebuke and Close on the main sheet. Use the actual target list for the pale threads. The Livonian prayer can reach one ally and the Teutonic prayer up to three. The preview stages the gesture with example targets.

## Handover

Use the PNG and matching JSON in **art/source/Orders-04C/Gameplay**. The two priest alternatives live in **art/source/Orders-04C/Signals** with the suffix **.prayer**. The boards and these notes live in **art/concepts/Orders-04C**. The downloadable pack brings them together with the standalone Orders-04C.html viewer.

| Livonian file stem | Teutonic file stem | First idle height including equipment, L / T |
|---|---|---:|
| livonian.priest | teutonic.priest | 62 / 63 px |
| livonian.marshal | teutonic.marshal | 69 / 73 px |
| livonian.master | teutonic.master | 79 / 95 px |

The six transparent 960 × 336 sheets use 160 × 112 cells, six per row. Read across from zero. Idle occupies 0–3, walk 4–11 and attack 12–16. Cell 17 is empty. The two 800 × 112 prayer strips use the same cell size in one row, cells 0–4. All 112 occupied cells have a lowest opaque row of 97 and clear margins.

Draw at one source pixel per screen pixel at 1280 × 720, matching Roster B-02. Use nearest-neighbour sampling. Mirror the whole right-facing drawing and its local markers about the foot pivot **(64, 96)**. Keep the full cell above the feet for the Teutonic wings. The tallest pose reaches 96 px. Keep shadows, prayer threads, sweep arcs, aim lines and the hero's ring on separate layers.

The JSON gives cell-local hand and equipment markers and preview intervals in milliseconds. Use the simulation for collision, movement, target selection, commands, healing and hit timing. Preserve the existing collision bodies independently of the size of the equipment. This handover changes no game code.

## Review at gameplay scale

The offline viewer opens on **04C · Revised**. Select **04B · Before** for the previous horned helm and curved guard. Choose **Livonians** or **Both Orders** to see the change. Pause first to compare one pose. The reference sheets below the scene document version 04C.

Choose **Both Orders** in **Lineup** to compare the six new soldiers. Select **Livonians** or **Teutons** to compare all nine roles from one Order. **Crowd** shows 32 soldiers. For the hardest silhouette check, choose **Night rain**, **Greyscale**, **1× native** and **Last warning**. Use **Recognition test** to pick out each rank in a shuffled lineup. **Healing prayer** isolates the alternate priest gesture. Pause and step through the five poses with the arrows.

The two 8.8-second GIFs show staged motion at 20 fps in 600 × 320 crops of the Split Oak study. Herkus stands in the day scene and Vaidilutė in the night scene. The single-faction loop shows Livonians by day and Teutons at night. In the viewer, either Order can use either setting and any of the ten heroes.

**UNDECIDED** — Final art approval, map assignments and live visibility in MonoGame. A passing shield bearer can hide the tip of a master's sword in the night crowd. Use the helm and shoulders to identify him. During integration, check the last 450 ms of the sweep under player effects and keep the hero visible when the cloak crosses the hero's feet.
