# Art direction · VELNIO NEŠTI

[Full-size image catalogue](../art/CONCEPTS.md) · [Earlier art direction](../archive/output/Art-Direction/ART-DIRECTION.md) · [Cast II](../archive/output/Cast-II/Gallery.html) · [Weapon and effect art](../archive/output/Arsenal/Sprites.md) · [Latest game captures](../art/screenshots/playtest-02/)

## The two viewing distances

**APPROVED · Atmosphere.** Start in mud, damp wool, smoke and dark timber. Keep the medieval Lithuanian setting and Baltic pagan character visible. Let a face, an impatient reaction or a practical habit carry the humour. Krivis’s brows can nearly hide his eyes. The scene around him still needs to feel dangerous.

**APPROVED · Faces.** Menu and dialogue art combines believable human proportions with comic illustration. Avoid squeezed faces and gestures that look grafted on. The live characters use pixel-style art and must remain distinct without excessive glow. Compare the same person in both views before treating a study as a production asset.

**PROPOSED · Portrait execution.** Give cheekbones, weathered hands and the folds of a hood a firm, irregular edge. Use hard shadow masses and lighter woodcut hatching. Keep a believable shoulder, wrist and palm relationship. Check facial width at the asset’s native aspect ratio. Rain and smoke soften the background behind sharp eyes and hands. Save the closest views for selection, conversations, events, divine choices, boss introductions and death.

**PROPOSED · Materials and place.** Linen, wool, rough timber, mail, worn hunting implements, bronze ornaments, woven belts, alders, dark peat and the shallow ford supply the references. The Listener study uses flax-blond hair, a short oat wrap over pine wool, a horseshoe clasp and a juosta with two madder ends. The road cape and veil are alternate costume studies. Their exact historical suitability is undecided. Consult local specialists on clothing, metalwork, weaving, singing and language.

## Character continuity

| Status | Working identity | Direction or existing study |
|---|---|---|
| APPROVED | Vaidilutė | Blondish, distinctly Lithuanian. Avoid the earliest forehead-band silhouette. Separate braid, neck shadow and jaw so the small sprite reads cleanly. |
| PROPOSED | Vaidilutė | Follow the ends of the woven sash through turns. The brooch catches a little warm light when the voice enters. The lament brings a hand toward the ear. |
| APPROVED | Herkus | An ordinary, rougher working man. Keep the design simple. |
| PROPOSED | Skirgaila | Patched shield, red hood and a long ferry pole. A tired boatman can deliver a line without smiling. |
| APPROVED | Krivis | Keep the eyebrows large enough to almost cover the eyes. Let the expression do the work. |
| PROPOSED | Birutė | A straw skep, heavy veil and small amber points for the swarm. |
| APPROVED | Vingaudas | Body hauberk is fine. Remove the mail under the helmet. |
| APPROVED | Rimgaila | Rebuild hand, forearm, gesture and eye line together. Inspect the curved hand, palm, raised arm and later lots studies side by side. |
| APPROVED | Austėja | Move away from the young red-haired archer type. Check individual fingers, the draw and which way the bow bends. |
| PROPOSED | Austėja | The later portrait has a weathered face. In the trial, both facings use a hand-anchored stave bent away from the archer, with a nock that follows the string. The weapon atlas preserves the earlier study. |
| PROPOSED | Ragana | Use an irregular hair silhouette and the red-wrapped thorn spindle as readable identifiers. |
| APPROVED | Butautas | Avoid reducing the character to a stock peasant joke. |
| UNDECIDED | Entire cast | Final likenesses, signature idle actions, names, family histories, personal arcs and alternate outfits are undecided. |

## Colour and value

**PROPOSED** · The six swatches come directly from the first art guide. The remaining descriptions have no approved hex values.

| Status | Colour | Value | Use |
|---|---|---|---|
| PROPOSED | Alder | `#182727` | Tree recesses and water |
| PROPOSED | Pine | `#334934` | Wool and large folds |
| PROPOSED | Flax | `#E6CE9E` | Shoulder and hair highlights |
| PROPOSED | Madder | `#9B3527` | Woven sash and selvage |
| PROPOSED | Bronze | `#C48B4E` | Clasp, fine interface work and call |
| PROPOSED | Reply | `#94CBC1` | Answering voice |
| UNDECIDED | Peat, charcoal, dried blood, dirty flax, warm ivory, cold turquoise | undecided | Broader material palette, shadow and combat accents |

**APPROVED** · Keep modest texture contrast in the ground. Fires should belong to the illumination of the scene. Shadows in the woods belong to the same black range as the trees. An occasional glint or suggestion of a body is enough.

**PROPOSED** · The treeline watcher now has a tapered body fading at the feet. It is rendered beneath the weather, fog and dusk pass. The eyes blink. Fire uses ochre cores, flicker, a small light pool and rising smoke. The treatment can be compared in the [earlier forest study](../archive/output/Skuodas/Light-and-terrain.png) and the [updated cottage view](../art/screenshots/playtest-02/frame-24.png).

## Camera and scale

| Status | Measurement | Specification and origin |
|---|---|---|
| PROPOSED | Camera | High three-quarter overhead, orthographic, no horizon in gameplay. Exact camera angle in degrees is undecided. Portraits and landscapes can show the horizon. |
| PROPOSED | Reference view | 16:9, 40 × 22.5 ground tiles. Six tiles per second at 100% movement before surface and class adjustments. |
| PROPOSED | Logical pixels | 32 per tile. Since playtest 05 the game draws everything at 1280 × 720, then scales for the window. Since playtest 06 only rain, fog and small marks on the ground are still 640 × 360, doubled. |
| PROPOSED | Units in the early brief | Ordinary infantry 20–24 logical pixels high. Hero 115–125% of infantry. Bosses larger. Costume width does not determine collision. |
| PROPOSED | Detailed ford mockup | At 1280 × 720, compare hero heights 66, 78 and 96 pixels with soldiers around 54–57 pixels excluding weapons. These are comparison heights. |
| PROPOSED | Standing figure plates | Cast II studies are 760 × 1040 with soles aligned near y = 1000. These are static studies. |
| PROPOSED | Hero atlas | Ten rows, five 40 × 40 cells, foot anchor (20, 36). Ready, lift, contact, follow-through and recovery. Hand coordinates vary by pose. |
| PROPOSED | Singer | Eight columns of 56 × 48, three rows, foot anchor (28, 42). Listening, walking, singing. Single facing mirrored in game. |
| PROPOSED | Weapons and seals | Twelve 32 × 32 objects. Forty-two 24 × 24 support marks. Sheet coordinates and grip data in [atlas.json](../archive/Arms/atlas.json). |
| PROPOSED | Enemy atlas | The two Orders share role silhouettes and have separate liveries. Normal scale varies by role, commander scale increases and weapon carriers use a 1.55 multiplier. |
| UNDECIDED | Final animation budget | Eight-direction movement and 6–10 drawn walking frames are targets from the brief. The live sprites still use limited poses, mirroring and procedural movement. |

## Reading a fight

**APPROVED** · Keep the base weapon recognisable across support combinations. Use a stronger graphic when a rare or unusually complex interaction earns it. Make crusader attacks and personalities distinct.

**PROPOSED** · The hammer breaks earth. The pole pulls a wet crescent. A spear leaves one seam and a fork two. The singer’s brooch represents the voice in the inventory. In combat she sings empty-handed. A call and an answer carry different marks. A knot appears when the two reach the same foe in time. Keep a thin ivory foot ellipse visible beneath the action. Give hostile lanes, arcs, circles and locked positions distinct movement. The main game uses a pale call and green reply. The earlier palette trial used amber and blue-green.

**PROPOSED** · Livonian madder and a split pennant distinguish the looser patrols from chalk mantles, black crosses and square standards. Spears lower into the lane. Twin crossbow lines and a single fast shot need different sidesteps. A shield edge leads the shove. Knight crests, a marshal’s mace, the banner’s rally and the priest’s healing threads should remain readable through a pack. The full cue list and 42 reference builds are in [Support-guide.csv](../archive/output/Arsenal/Support-guide.csv). The [sprite notes](../archive/output/Arsenal/Sprites.md) give the 76-clip atlas, frame origins, timing and compositing rules.

**PROPOSED** · Acorns read as capped seeds, amber as warm angular fragments and rye bread as a small loaf. A gold marker distinguishes a weapon carrier. The loose weapon has a beam and a ground ring. The rake gathers XP in a short spinning pass. The empty container produces a shout and two expanding rings. The final icon palette and animation timing are undecided.

## Environment and motion

**APPROVED** · Keep wind, ravens, smoke and burning fires subtle. Drop the rider silhouette. Retain the treeline as the place for rare shadows or watching eyes. Show physical reasons for collision. A lower branch should remain visible while the player stands in front.

**PROPOSED** · The trial samples the character against the actual opaque part of each foreground sprite and checks its foot position. Occluding scenery eases toward 58% visibility for the player, 80% for enemies. Ferns, boulders, reeds and fallen timber follow the solid side of the terrain contour. Compare [behind the Split Oak](../art/screenshots/playtest-02/frame-22.png) with [in front](../art/screenshots/playtest-02/frame-23.png).

**PROPOSED** · The 60-step simulation is independent of the lower ambient cadence. Wind and related forest drawing use a five-tick step for a 12 Hz look. Rain can briefly brighten the landscape. F toggles lightning flashes. The 24 Hz alternative remains undecided. The weather schedule and damage effects appear in [game design](GAME_DESIGN.md).

## Reference record

| Status | Source | Use |
|---|---|---|
| PROPOSED | [Cast](../reference/art/01-cast.png) | Portrait proportions and small sprite translations. Earlier identities are not final roster evidence. |
| PROPOSED | [Ford](../reference/art/02-ford.png) | Combat spacing, wet terrain and physical impacts. |
| PROPOSED | [Ferry](../reference/art/03-ferry.png) | The scale of the tragedy and a dry exchange. |
| PROPOSED | [Portraits](../reference/art/04-portraits.png) | Vocal expression, gesture and Krivis’s reactions. |
| PROPOSED | [Song](../reference/art/05-song.png) | Night lighting, ribbon movement, woven wave motif and ivory ground marker. |
| APPROVED | Halls of Torment and Rogue: Genesia | References for spatial variety, pressure and open or constrained movement. |
| APPROVED | Path of Exile | Reference for interlocking skills and supports. |
| PROPOSED | Battle Brothers, Sea of Thieves and Path of Exile 2 in the supplied brief | Personality, caricature and build references. |
| UNDECIDED | Final art lock | Gauge the hero at the darkest point of the map and while surrounded. Inspect hands, bow draw, shadows, rain, effects and directional movement before choosing a final look. |
