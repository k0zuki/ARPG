# A-002 follow-up · Skirgaila and Giltinė

The director chose **02 Weld** for Ferryman Skirgaila. That choice is APPROVED. The new artwork is PROPOSED for review in the next build.

[Skirgaila’s artbook](Skirgaila.pdf) · [All 72 poses](Skirgaila-All-Poses.png) · [Motion](Skirgaila-Motion.gif) · [Offline viewer](Skirgaila-Viewer.html) · [Giltinė’s artbook](Giltine/Giltine.pdf) · [Source manifest](../../source/A-002-Weld/manifest.json)

## Ferryman Skirgaila

Use [the updated source pack](../../source/A-002-Weld/) for this hero. Keep the rest of the roster as delivered. The approved sample has three large diamonds on the hood and shoulder. The small diamonds on the painted trim condense into that pattern in combat. His rope, leather satchel, moustache and river-blue tunic stay with him.

- Use Masters/Skirgaila-Ford.png for the wide menu slot, Dialogue/Skirgaila.png for the front portrait, and Masters/1-Watch.png through Masters/4-Grief.png for the other four expressions. Masters also holds the standing and T-pose cutouts.
- Under Gameplay, use Skirgaila-72.png with Skirgaila-72.json. The 8 × 9 atlas has four idle cells, eight steps and five poses for each of twelve actions. Read left to right with a local foot origin of (64, 96) in each 160 × 112 cell. Flip the entire cell and its markers together.
- The strip alternative is idle.png, walk.png and attacks.png. For separate equipment, use gear.png over figure.png at the same origin. The attack and layer sheets have five columns and twelve rows.
- The boat pole has the A-001 reach and grips. The two-pronged pitchfork has the shorter Roster-B-02 head. Omens uses the four marked sticks from A-002. The Omens attack now has the chosen clothes as well. There is no separate weapon effect in this delivery.
- The offline viewer includes both layer controls, grip marks, mirroring, frame export, staged crowds and three zoom levels. Save and open the HTML file locally to use it. The GIF samples the drawings at 20 fps. Combat timing belongs to the game.

## Giltinė

Use [the new upright](../../source/A-002-Weld/Giltine/upright.png) for the full-length patron slot. It supersedes the painted figure in Plague-01 and the earlier A-002 upright. The thinner base rests against the lower lip and tapers to a single upturned point. The wide painting and the 17 apparition poses are unchanged from A-002. Both are included for a complete handover.

The [menu study](Giltine/05-Giltine.png) and [pact study](Giltine/Pact.png) use the new upright. The study pages are review material. The game should load the paintings directly.

## Checks

- The opening idle cell matches 02 Weld exactly. Every new frame differs from Roster-B-02 plus the A-002 Omens revision only in the original cloth colours. All markers, frame intervals, pivots, silhouettes and grip positions remain registered.
- All 60 paired body and gear frames recompose the equipped art exactly. The viewer's 384 right-facing and mirrored exports match their source pixels in a canvas test.
- All twelve PDF pages were rendered for review. Each of the four embedded Giltinė pages matches the source RGB data exactly.
- The crowds are staged over the Split Oak terrain. This is an art handover. MonoGame integration and playtesting remain with Claude.
