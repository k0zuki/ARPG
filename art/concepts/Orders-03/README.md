# The two Orders · Infantry 03

**PROPOSED** · Crossbowmen, brother knights and standard bearers at B scale

[Faces](Boards/Faces.png) · [Weapon poses](Boards/Orders.png) · [Five attack frames](Boards/Actions.png) · [Rally](Boards/Rally.png) · [Animated comparison](Boards/Approach.gif)

[One Order at a time](Boards/Ranks.png) · [Single-faction motion](Boards/Single.gif) · [Livonian crowd](Boards/Livonian.png) · [Teutonic crowd](Boards/Teutonic.png) · [Greyscale](Boards/Field.png) · [Day](Boards/Day.png) · [Mixed night wave](Boards/Rain.png)

**APPROVED scope** — The director requested these six units with individual faces, in the same format as Infantry 02. Each role should be identifiable when only one Order appears on screen.

**PROPOSED** — Each map could feature just one crusader faction. The comparisons test this idea with all six ranks from the same Order. The map assignments remain undecided.

## Recognising the soldiers

The crossbowman carries a low stock and a case of quarrels. The knight carries a long blade in both hands and wears a swept crest. The standard bearer is the only one with a tall, moving field of cloth. The silhouette stays consistent between factions. A change of hood, crest or banner identifies the Order.

| Role | Livonian Order | Teutonic Crusaders |
|---|---|---|
| Crossbowman | Hood of madder wool, hooked nose, bristled chin, paired red flights | Chalk hood, freckled cheek, jutting lower lip, pale flight |
| Brother knight | Scarred cheek and drooping dark moustache. Rust crest, brass guard and pale cross. | Set teeth and pointed rust beard. Ash crest, steel guard and black cross. |
| Standard bearer | Clouded eye, swept silver whiskers and wool cap. Forked red pennant. | Deep-set eyes and a linen dressing wound around his head. Square cloth with a black cross. |

The two liveries are visual proposals for the game. The six faces are individual drawings. Faction recognition at a distance should come from the clothing and equipment.

## Reading the attack

**PROPOSED** — The warning lengths follow the trial combat tables in docs/GAME_DESIGN.md. The first three drawings form the warning. The fourth shows release and the fifth shows recovery.

| Rank | Last warning | Time to release | Release |
|---|---|---:|---|
| Crossbowman | The stock rises to the cheek. The limbs frame a taut V. | 1.10 s | The string snaps forward. The Livonian fires a pair of bolts and the Teuton fires one faster bolt. |
| Brother knight | The sword comes up behind the crest. | 0.90 s | The knight steps through a cut. The Teuton winds up a second cut on the same five drawings. |
| Standard bearer | The staff tips back. The lower end lifts clear of the ground. | 1.25 s | The bearer drives the ferrule forward. The cloth trails behind his head. |

**PROPOSED** — For a rally, the bearer keeps his staff upright and points with his free hand. The two optional signal strips show the same five poses over 38 ticks, matching the duration of the existing rally effect. Ranks.cs can call the rally during a wind-up. Give the strike warning priority in that case and let the existing rally effect carry the signal. Keep ally orders on the simulation clock.

## Handover

Use the gameplay PNG and matching JSON under **art/source/Orders-03/Gameplay**. The optional full-body gestures are in **art/source/Orders-03/Signals**. Review material is under **art/concepts/Orders-03**. The downloadable pack combines both folders with the standalone Orders-03.html viewer.

| Livonian file stem | Teutonic file stem | Height in the first idle pose including equipment, L / T |
|---|---|---:|
| livonian.bow | teutonic.bow | 58 / 58 px |
| livonian.knight | teutonic.knight | 75 / 76 px |
| livonian.banner | teutonic.banner | 94 / 94 px |

The six transparent 960 × 336 sheets use 160 × 112 cells, six per row. Read across from zero. Idle occupies 0–3, walk 4–11 and attack 12–16. Cell 17 is empty. The two 800 × 112 rally strips use the same size and pivot in one row, cells 0–4. All 112 occupied cells have a lowest opaque row of 97 and clear margins. The empty corners allow the blade, bolts and cloth to travel.

Use the foot pivot **(64, 96)** and nearest-neighbour sampling at one source pixel per screen pixel at 1280 × 720, matching Roster B-02. Mirror the whole right-facing drawing and its local markers about that pivot. Preserve the full height above the pivot for the lifted flags and high guard. Keep ground shadows, projectile sprites, aiming lines, hit effects and the hero's ring on separate layers.

The JSON gives cell-local hand and equipment markers plus preview timing. The combat system owns hits, projectile count, flight path, repeat attacks, movement and the collision body. A banner's height and a sword's reach in the art should have no effect on collision. This handover changes no game code.

## Review at gameplay scale

Choose **Both Orders** to see the three new pairs. Select **Livonians** or **Teutons** to see all six roles alongside the footman, spearman and shield bearer from Orders-02. In **Crowd**, each selection shows 32 soldiers. **Recognition test** shuffles six soldiers and asks for a particular role. Try it in night rain with greyscale on. **Attack cycle** includes the projectiles, second cut and optional rally. **Five poses** isolates one attack. **Rally signal** isolates the pointing gesture.

The GIFs stage an approach and reset the spacing. The single-Order loop shows Livonians by day and Teutons at night. The viewer lets either Order use the same conditions. All forest comparisons use the existing Split Oak terrain study and B-02 heroes.

**UNDECIDED** — Final approval, map assignments and live visibility under player effects. In the staged night crowd the most vulnerable cue is the width of the crossbow when it overlaps another shoulder. Check whether the pale aiming lanes and the raised stock both survive a passing shield in MonoGame. Check the bearer’s pointing hand against the hero’s effects and keep the high guard visible during the Teutonic knight’s second warning.
