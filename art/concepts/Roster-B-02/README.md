# Velnio Nešti · The ten together II

**PROPOSED · B scale · Roster B-02**

[Cast and costume](Boards/Cast.jpg) · [Day and night](Boards/Field.png) · [Herkus and Vaidilutė](Boards/Herkus-Vaidilute.png) · [Fork comparison](Boards/Fork.png) · [New expressions](Boards/Dialogue.jpg)

**APPROVED direction** — Keep B scale, retire the 40 px studies and give each weapon the same frame count across all characters. The art, smaller pitchfork head and preview intervals in this revision are proposed. The original artbooks and A-001 remain available.

## The cast

Idle height counts all visible pixels, including headwear and equipment. The full figures on the cast board come from the earlier artbooks. The ten new dialogue paintings add one expression each to the existing forty.

| Hero | Idle | New portrait | Silhouette | Movement |
|---|---:|---|---|---|
| Vaidilutė | 70 px | Doubt | The wider oat-coloured wrap frames the slim green dress. A strip of shadow keeps the braid away from her jaw and brooch. | She walks upright and draws one hand to her ear before the call. |
| Herkus the Smith | 73 px | Last nerve | A larger head, broader shoulders and rolled sleeves sit over a patched apron with fewer, larger shapes. The sole stays level as he starts moving. | He drops his weight through the blow and comes back up with the hammer. |
| Ferryman Skirgaila | 69 px | Quiet warning | The hanging rope has a darker inner turn and a longer oval opening beside the satchel. | He rocks from foot to foot and lets the mantle follow through the sweep. |
| Krivis | 71 px | One brow | Both brows stay enormous. The raised lots move three pixels forward with the hand to clear the nearer brow. | He takes short steps and barely turns his shoulders as he raises the lots. |
| Beekeeper Birutė | 73 px | Reproach | A dark fold separates the headcloth from the straw. A single skep moves from her back into her arms. | One arm stays close to the strap as she walks under the load. |
| Vingaudas the Guardian | 80 px | Cold anger | The crest is a darker oxblood red. The bare throat stays visible above the hauberk. | He plants his feet wide and keeps the stance through the recovery. |
| Seer Rimgaila | 73 px | Apparition | A quieter hem keeps attention on the palm, loose lots and bronze pin. The bound fan belongs to Omens. | He walks palm up. The fabric trails his forearm as he lowers it. |
| The Huntress Austėja | 74 px | Private joke | A dark edge separates her elbow and quiver at full draw. The cap leaves the silver fringe visible. | She reaches forward from a lower stance and springs into the next step. |
| Ragana | 74 px | Delight | The hair breaks into stronger locks behind the pale streak. The spindle holds a bright amber centre and a length of red thread. | Her head lifts on the wind-up. The mantle and hair follow the turn. |
| Butautas of the Village | 74 px | Still alive | The double sash stands out against the quieter cuff and hem. The repaired clothing keeps him distinct from the smith. | An even stride and a slight tug of the mantle carry him into the jab. |

## Shared equipment

- Herkus grew from 66 to 73 px at rest, Vaidilutė from 67 to 70. Compare the newly drawn smith with both fork heads at the same size. The shorter iron leaves four fewer pixels at the end of the jab. Two separate points still show clearly in the night example. All ten use this variant. The shaft and both hand positions stay fixed relative to A-001 in each pose. Keep combat range independent of this visual adjustment.
- All ten use the A-001 pole and hand positions. Follow Austėja for the bow. At Draw the string pulls towards the face and the shaft runs four pixels above the grip. At Loose the arrow separates. Check the visible arrow against any projectile drawn by the game to avoid a double arrow. Check the Rain Jar the same way.
- Use Rimgaila’s bound lots for Omens and Ragana’s amber spindle for Evil Eye, with a grip fitted to each figure. In Rimgaila’s idle, let the loose lots come to hand before cutting to the fan where timing permits. No transition frame is required.

## Animation handover

The repository stores the masters in **art/source/Roster-B-02** and these review boards in **art/concepts/Roster-B-02**. The download groups both in one folder. Gameplay contains one folder per hero. Dialogue contains the new full-size square paintings. The manifests include checksums, artbook sources and the generation prompts for the new paintings. The sprite sheets are pixel drawings.

Use the 1280 × 1008 PNG ending in -72 with its JSON. Read across in eight columns. Frame indices and strip rows below are zero-based. Keep each complete **160 × 112** cell, with the ground pivot at **(64, 96)**. The 80 × 80 body guide would cut into 46 of the 120 idle and walking cells. Mirror the whole cell around the pivot together with the points. Use nearest-neighbour scaling. The alternate PNG strips supply the same images. For attacks choose the combined strip or draw figure.png first and gear.png over it. The gear layer already leaves space for fingers. Its rows match attacks.png, not the inventory order.

| Action | Atlas frames | Attack row | Pose order |
|---|---|---|---|
| Idle | 0–3 | — | Four character poses, see each index |
| Walk | 4–11 | — | Contact → Weight → Pass → Lift → Contact → Weight → Pass → Lift |
| Hammer Blow | 12–16 | 0 | Raise → Load → Drive → Strike → Return |
| Boat Pole Sweep | 17–21 | 1 | Plant → Coil → Sweep → Carry → Return |
| Spear Thrust | 22–26 | 2 | Set → Draw → Thrust → Extend → Withdraw |
| Pitchfork | 27–31 | 3 | Set → Brace → Jab → Lift → Withdraw |
| Hunting Bow | 32–36 | 4 | Nock → Raise → Draw → Loose → Lower |
| Rain Jar | 37–41 | 5 | Cradle → Wind up → Release → Flight → Recover |
| Sutartinė | 42–46 | 6 | Breathe → Listen → Call → Answer → Fall quiet |
| Aukuras | 47–51 | 7 | Cradle → Lift → Kindle → Offer → Lower |
| Angry Swarm | 52–56 | 8 | Hold → Lift → Present → Send → Lower |
| Omens | 57–61 | 9 | Hold → Gather → Raise → Mark → Lower |
| Evil Eye | 62–66 | 10 | Hold → Turn → Sight → Curse → Lower |
| Wake Drum | 67–71 | 11 | Set → Lift → Strike → Rebound → Settle |

Every weapon and rite has **five** poses. The preview holds them for 130, 160, 95, 125 and 170 ms respectively. That gives every hero the same 680 ms reference cycle. Preserve phase alignment when scaling by attack speed. Hammer impact and bow release occur on pose four, fork and spear thrust on pose three. Gameplay event timing remains **UNDECIDED**.

## Verification and next in-engine check

All ten atlases reproduce their strips, with 72 distinct cells per hero. No opaque pixel touches the frame boundary. The lowest opaque row is 97 throughout, including the smith’s first moving step. The 600 composited attacks match their layers pixel for pixel. All 100 pole and fork poses match the A-001 grip coordinates. All ten bow sequences pass the draw and release checks.

The forest views are staged against Split Oak day and night backgrounds with unchanged hero colours. For the first MonoGame test, walk Herkus, Vaidilutė and Butautas across the same dark ground in rain, with the ring both on and off. Check foot sliding, silhouette, fork contact against the hit, and transitions out of attacks at higher speeds. Compare the same action on Vingaudas and Austėja. The different stances should survive the shared timing. Live lighting, collision, effects and camera motion still need that test.
