# The two Orders · Infantry 04B

**PROPOSED** · Priests, marshals and grand masters at B scale

[Before and after](Boards/Revision.png) · [Grand masters in the ranks](Boards/Masters.png) · [Six head studies](Boards/Faces.png) · [Weapon poses](Boards/Orders.png) · [Five attack frames](Boards/Actions.png) · [Rebuke and prayer](Boards/Prayer.png)

[Animated comparison](Boards/Approach.gif) · [Nine ranks per Order](Boards/Ranks.png) · [Single-faction motion](Boards/Single.gif) · [Livonian crowd](Boards/Livonian.png) · [Teutonic crowd](Boards/Teutonic.png) · [Greyscale](Boards/Field.png) · [Day](Boards/Day.png) · [Mixed night wave](Boards/Rain.png)

**APPROVED scope** — The director requested a closer fit between the priests’ heads and robes, a review of the Livonian marshal’s dark eyes, a crusader great helm study and two distinct eyes on the Teutonic grand master.

**PROPOSED revision** — Use 04B as one complete set in place of Orders-04 for review. The previous set remains available at commit 5ceb59ad821c8ae39a22101dbdfb665806c512e3. The Teutonic marshal is unchanged. The other five characters have new head drawings or placement across all 17 main poses, including the two priest variants in Signals. Frame counts, timings, pivots, weapon and hand markers stay the same. Use the paired JSON for the updated brow coordinates.

- Both priests sit three pixels farther back and one pixel lower in their collars in the first pose. The cloth now rises behind the head. Shaded necks meet a fold beneath the jaw, including when either priest lifts his arm.
- The Livonian marshal wears a dark leather eye patch. His uncovered eye was lost in profile. Turning his face slightly and defining the bridge of the nose makes the eye visible beside the patch.
- The Livonian master wears a closed, flat-topped great helm. The brass cross meets twin sight slits above punched vents. The ivory horns preserve his height and outline in the crowd. The earlier open-helm study preserves his face for reference.
- The Teutonic master keeps his winged helm. His two eyes blink together under separate brows on either side of the nose. The face remains open during the call.

**PROPOSED** — Each Order could appear on its own map. The two crowd studies each put a single master among 31 other soldiers from his Order. The earlier ranks come from Orders-02 and Orders-03.

## Spotting the mini-boss

The master's crest sits 19 pixels above the brother knight's crest in the first idle pose. A standard can reach the same height as a master. Look for the full width of the shoulders below the crest. The master's fur mantle and plate form a solid triangle down to the hem of his cloak. A standard has a narrow shaft and a gap below the cloth.

The knight lifts his sword high behind his head. The master plants his sword, turns and draws the blade back at waist height. The last 450 ms of his warning leave the blade nearly horizontal. The greyscale row on the [master study](Boards/Masters.png) compares the mace, sweep and high cut at native size.

## Faces and equipment

| PROPOSED rank | Livonian Order | Teutonic Crusaders |
|---|---|---|
| Priest | Grey fringe, sunken cheeks and a long nose. Dark madder wool. | Chestnut fringe, freckled cheeks and a pursed mouth. Chalk hood over the shoulders. |
| Marshal | Bald head, leather eye patch, cropped black beard and bared teeth. | Banded helm, blond sideburns and a crooked nose. |
| Grand master | Closed great helm, worn brass cross, ivory horns and a red cloak. | Heavy brows and a tapering grey beard. Steel wings and a pale cloak. |

The crests are stylised game heraldry. Both review labels use “Grand master” for the shared role. The campaign calls the Livonian commander “Master of Livonia” and the Teutonic commander “Grand Master”.

## Reading the attack

The warning lasts for the first three poses. The fourth pose shows release and the fifth shows recovery. Timing follows the trial combat tables in docs/GAME_DESIGN.md.

| PROPOSED rank | Warning | Time to release | Release |
|---|---|---:|---|
| Priest | Opens a red book and raises two fingers. | 1.60 s | Points to rebuke or opens his hand to heal. |
| Marshal | Raises a flanged mace and holds it above his shoulder. | 1.35 s | Drives forward along one lane. |
| Grand master | Plants his greatsword and turns for a low backswing. | 1.80 s | Sweeps across a broad arc, then recovers. |

The priest checks for eligible allies at release. Both strips share Read, Open and Invoke pixel for pixel. On a healing event, switch to Bless and Lower in the prayer strip. Otherwise continue with Rebuke and Close on the main sheet. Use the actual target list for the pale threads. The Livonian prayer can reach one ally and the Teutonic prayer up to three. The preview stages the gesture with example targets.

## Handover

Use the PNG and matching JSON in **art/source/Orders-04B/Gameplay**. The two priest alternatives live in **art/source/Orders-04B/Signals** with the suffix **.prayer**. The boards and these notes live in **art/concepts/Orders-04B**. The downloadable pack brings them together with the standalone Orders-04B.html viewer.

| Livonian file stem | Teutonic file stem | First idle height including equipment, L / T |
|---|---|---:|
| livonian.priest | teutonic.priest | 62 / 63 px |
| livonian.marshal | teutonic.marshal | 69 / 73 px |
| livonian.master | teutonic.master | 94 / 95 px |

The six transparent 960 × 336 sheets use 160 × 112 cells, six per row. Read across from zero. Idle occupies 0–3, walk 4–11 and attack 12–16. Cell 17 is empty. The two 800 × 112 prayer strips use the same cell size in one row, cells 0–4. All 112 occupied cells have a lowest opaque row of 97 and clear margins.

Draw at one source pixel per screen pixel at 1280 × 720, matching Roster B-02. Use nearest-neighbour sampling. Mirror the whole right-facing drawing and its local markers about the foot pivot **(64, 96)**. Keep the full cell above the feet for the crests. The tallest pose reaches 96 px. Keep shadows, prayer threads, sweep arcs, aim lines and the hero's ring on separate layers.

The JSON gives cell-local hand and equipment markers and preview intervals in milliseconds. Use the simulation for collision, movement, target selection, commands, healing and hit timing. Preserve the existing collision bodies independently of the size of the equipment. This handover changes no game code.

## Review at gameplay scale

The offline viewer opens on **04B · Revised**. Select **04 · Before** to see the same scene with the original sprites, then switch back. Pause first to compare one pose. The reference sheets below the scene document version 04B.

Choose **Both Orders** in **Lineup** to compare the six new soldiers. Select **Livonians** or **Teutons** to compare all nine roles from one Order. **Crowd** shows 32 soldiers. For the hardest silhouette check, choose **Night rain**, **Greyscale**, **1× native** and **Last warning**. Use **Recognition test** to pick out each rank in a shuffled lineup. **Healing prayer** isolates the alternate priest gesture. Pause and step through the five poses with the arrows.

The two 8.8-second GIFs show staged motion at 20 fps in 600 × 320 crops of the Split Oak study. Herkus stands in the day scene and Vaidilutė in the night scene. The single-faction loop shows Livonians by day and Teutons at night. In the viewer, either Order can use either setting and any of the ten heroes.

**UNDECIDED** — Final art approval, map assignments and live visibility in MonoGame. A passing shield bearer can hide the tip of a master's sword in the night crowd. His crest and shoulders remain easy to find. During integration, check the last 450 ms of the sweep under player effects and keep the hero visible when the cloak crosses the hero's feet.
