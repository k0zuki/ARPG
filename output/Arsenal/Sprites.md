# Artwork and playback  /  Skuodas

The compact kit contains the gameplay sprites. The full kit also includes menu art, comparison sheets, the standalone viewer and its sources. All positions are in logical pixels, with +X right and +Y down. The animation study uses 16 pixels per tile. The PNGs have transparency. Use nearest-neighbour sampling for the small artwork.

## Shared art

Read **Arms/atlas.json** for coordinates. Every rectangle is [left, top, width, height]. The listed pivot is local to the rectangle.

| File in Arms/art | Layout | Placement |
| --- | --- | --- |
| weapons.png | Twelve 32 × 32 cells | Place the grip on the hand. Subtract the listed angle in degrees from the intended weapon angle before rotating. |
| actors.png | Ten rows, five 40 × 40 cells per row | Use the foot pivot [20, 36]. Columns are ready, lift, contact, follow-through and recovery. Each pose has a hand point. |
| seals.png | Forty-two 24 × 24 cells | One mark per support ID. The family supplies its colour. |
| vaidilute.png | Eight 56 × 48 frames across | The existing singer sheet supplies idle, movement and singing for Sutartinė. |
| effects-0.png | One 2,048 × 1,696 texture | The companion effects.json indexes 76 reusable clips and 1,043 individually trimmed frames. |

The large menu plates in the full kit have four 627 × 627 cells each. Read across the top row first, then the lower row. Oak holds the brooch, hammer, pole and bowl. Ash holds the skep, spear, lots and bow. Rye holds the spindle, fork, jar and drum. These three PNGs use lowercase filenames. Keep their original aspect ratio.

## Using an effect clip

In **Arms/art/effects.json**, select a clip by ID. Divide its duration in seconds evenly among the frames. Stop at expiry. Select the texture by the frame's page index, use its rect as the source rectangle, and use origin as the draw origin. Some origins sit outside the trimmed rectangle. This places icons above the head and keeps a flying shard or lightning tip attached to the correct point.

For an unrotated draw the top left is **world anchor − origin × scale**. At a different world scale, multiply the logical offsets by the same scale as the sprites. The frame bounds are for drawing only. Hit detection uses the game’s world positions and attack shapes.

- Ground zones and aftershocks keep the original position. A wound, curse or ice effect tracks the target’s feet. A melee swing follows the caster. Draw pools and the ground fire before the characters, then held weapons and the other effects.
- Flight clips show a short 48-pixel path along +X. Rotate to the actual heading. Use the live trajectory for moving targets. Fork, pierce, chain and volley change how many paths are spawned and where they go. They can reuse one set of missile frames.
- The front clips have a reference radius of 64 pixels. Use the event’s actual reach and travel time when driving a complete wave. A shader or a ring drawn from segments can preserve line thickness at much larger radii. The answer starts at the new location one second later.
- **Support-guide.csv** points to suitable clips. For example, Fracture uses break, Shrapnel sends shard to nearby targets, and Echo follows with copy after 0.25 seconds. Keep the final destination and the trigger in the combat code.

## Comparison sheets in the full kit

Each sheet is six columns by six rows, ordered left to right, then top to bottom. **Sheets/index.json** gives the loadout, PNG paths, cell dimensions, centre anchor and 36 sample times. The cast version includes the hero, item and effects. The fx version contains the effects alone. Choose one for a preview to avoid drawing the effect twice.

Ordinary exchanges use 384 × 256 cells. A travelling front uses 640 × 480. Center the cell on the exchange origin. Paired calls place the actor 48 pixels left and right of that origin. The viewer’s custom downloads follow the same layout. The full animation time in milliseconds is in the sheet filename. These are staged samples for comparison. The compact texture contains the individual pieces to attach to actual combat events.

