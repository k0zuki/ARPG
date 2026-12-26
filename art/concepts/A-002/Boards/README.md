# A-002 · Art for the next combat build

**PROPOSED** · All six points in the [26 December order](../../ORDER.md) at 09:04 UTC. These scenes use the proposed sheets on forest terrain. They are staged art checks. Claude handles integration and gameplay testing.

[Source manifest](../../source/A-002/manifest.json) · [Animation](06-Motion.gif) · [Knights](01-Knights.png) · [Priests](02-Priests.png) · [Skirgaila](03-Skirgaila.png) · [Omens](04-Omens.png) · [Giltinė](05-Giltine.png)

View at 100% on a 1280 × 720 or larger display. One combat pixel occupies one screen pixel except where a detail is labelled. The four-second GIF samples the animation at 20 fps. Refer to the JSON for timing at 60 ticks per second. The preview resets before the priest could pray again.

## Knighthood and prayer

1. **Brother knights.** Use the new five-cell strip for a committed charge. During the 66-tick warning the sword drops and the lane locks to the ground. The two running cells alternate every five ticks for up to 40 ticks. The knight bows his head and lets the point sink to the ground during the opening to attack him. Alternate the two spent cells every 15 ticks for 90 ticks. Use the same exhausted art for the 120-tick stun caused by a wall. Keep the existing close overhead attack. The lane extends 320 pixels along the locked axis and 37 pixels to each side, rounded from 36.8.
2. **Priests.** Use the four stationary kneeling cells in a loop from prayer start. The weight stays on the rear shin with the forward foot planted. Both hands rise above the shoulders. The fifth cell is the interrupted prayer. Show it briefly, then follow the combat state. The proposed nine-tick recoil takes only a small fraction of the four-second prayer cooldown. A weapon hit, stagger or ice can interrupt it. Drop the earlier single-patient thread. The game supplies its own ring.
3. **Books.** Substitute both full priest sheets in the original order. The closed and open covers have the same brass clasp on dark leather. The closed book hangs by the priest's hip on all five extra poses.

Apply one quiet stitch above each wounded soldier of the same Order while the healing state is active. The first heal can occur after 60 ticks and refreshes follow every 30 ticks. Use the current pose's silhouette and keep the mark clear of health bars. No stacking. Leave the effect off healthy soldiers and out-of-range soldiers. The crowd samples show ten marks in each army.

## Cloth and lots

4. **Ferryman Skirgaila.** One standing pose, three dyes, four crowd conditions per dye. I recommend **02 Weld** because the yellow hood is easy to pick out against both armies and the teal diamonds stay visible in rain. **01 Woad** has the strongest cool contrast in daylight. **03 Heather** is more subdued in the Livonian crowd. Wait for the director's choice before extending the cloth to his other frames or painted portraits. The Omens strip uses his existing dress.
5. **Omens.** Replace only zero-based row 9 of the Roster-B-02 attack and gear sheets. On the combined 72-cell sheet these are cells 57–61. Use the full strip alone or draw the new gear layer over the corresponding original figure. Keep the grips and timing. Rimgaila's four idle cells include three separate tumbling lots. Both icon sizes are supplied. The weapon effect is deferred.

## Giltinė

6. **Patron paintings.** The wide painting reserves the left half and bottom fifth for menu copy. A square crop at (800, 0) measuring 792 × 792 keeps the bead and tongue with the face. The full-height painting faces right. The wide one faces left into the menu. Both use a slim tongue resting between the lips with a single sharp tip. The 17-cell apparition sheet follows that shape with the same original markers and rescue timing.

## Integration references

- [Combat changes in PR 3](https://github.com/k0zuki/ARPG/pull/3) at c2fc3627a2ac9c79cb980860296fd9926af82a99.
- [Roster-B-02](https://github.com/k0zuki/ARPG/tree/9155f21e8840922139d263139e21aca7d61e2f7c/art/source/Roster-B-02) supplies the matching figure layers.
- [Orders-03](https://github.com/k0zuki/ARPG/tree/abc3b1576c5687e5c74fb77fb1cc0c32727cf4ee/art/source/Orders-03) supplies the knights' existing close cut.
- [Orders-04C](https://github.com/k0zuki/ARPG/tree/b7bf9583d23fa747203d2ec0b9d83f2c33336912/art/source/Orders-04C) and [Plague-01](https://github.com/k0zuki/ARPG/tree/650587a7451a2f811f0847b661c9b95cf14a7f6f/art/source/Plague-01) supply the original registrations.

## Review checks

- Every occupied actor cell has a clear transparent margin. The only alpha values in actor art are 0 and 255. Signal overlays have their own sizes, origins and alpha.
- All 50 Omens grip positions match the original. Each corresponding original figure with the new gear on top matches its proposed full frame pixel for pixel.
- Each Skirgaila sample changes only cloth colours on the same 399 pixels.
- The two priest sheets and Giltinė's apparition retain their original frame order, timings and marker positions. Each has one empty final slot.
