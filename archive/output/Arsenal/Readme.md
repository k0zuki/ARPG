# Velnio Nešti  /  The arsenal at Skuodas

Open **The-Arsenal.html** in a current desktop browser. It works offline. The video compares every base attack to a build with five supports, finishing with a second treatment of the hammer. It is silent and uses slow motion for short attacks.

## Three things to try

1. **Copper in the rain** opens with Herkus. Pause at about 0.7 seconds. Press **B** to compare bare steel with the lightning strike. Remove Raincaller. Conduction goes dormant. Add Rain Jar in a spare active slot, select the hammer again and notice how the arc comes back.
2. Select **Sutartinė** and **Signature set**. Use **Wide** and **½×**. A pale call and a green answer meet above a soldier. Look for the diamond. The faint third ring comes from the previous singer position. Switch to **First cast** to see how the shade starts.
3. Select **The beekeeper’s debt**, then **Play together**. One bee inherits a target, another disappears into a green pulse. A final flash of orange marks spent wax. Try **Crowd** to check how well these cues survive overlapping enemies.

## How to explore

- Click the large illustration to inspect the menu art alongside the small sprite. The arrows browse all 12 items without altering your build. Save either PNG separately.
- Select a basic skill for its plain attack. **Signature set** applies its chosen five links where available. **Roll links** looks for a fresh working set while preserving the other skills’ live dependencies. Each support can appear only once in the whole build. An occupied socket explains its effect, cue and cost. The × removes it.
- **42 support studies** opens a searchable catalogue of working examples. Choose a study to load its required sources. Export a plan first if you want to keep it. The example selector contains 21 additional plans.
- Add up to four actives with the + buttons. In a multi-skill plan, selecting a new basic skill replaces the focused active. The actor keeps the focused weapon while the other effects play. **Fresh start** restores the focused skill’s usual owner and clears the rest.
- Space pauses. The arrow keys step by 1/24 second. **Bare** temporarily removes all links and talents. **Linked** restores them. **Frame** and both sheet buttons save transparent PNGs from the current view. Use the top **Export** button for a version 1 build file. The earlier **Build-Planner.html** included in the full kit can edit talents. It uses the original role names and the same skill IDs.

## What should stay visible

The first read is the object and its movement. The hammer breaks earth, the pole pulls a wet crescent, the spear leaves one seam and the pitchfork leaves two. Vaidilutė’s ribbon brooch represents her voice in the inventory. She sings empty-handed. Skirgaila and Krivis model the shared jar and drum.

Extra supports usually change an existing trail, hit, timing or target. A large response needs a visible reason. The armour has to break before iron scatters. Charge has to accumulate before the blue wheel opens. A crossing earns the woven knot. No extra flash is awarded simply for filling five sockets.

| Hero or source | Object | Active | Five-link study |
| --- | --- | --- | --- |
| Vaidilutė | Ribbon brooch | Sutartinė | Across the river |
| Herkus the Smith | Smith’s hammer | Hammer Blow | Broken mail |
| Ferryman Skirgaila | Ferry pole | Boat Pole Sweep | Against the pilings |
| Krivis | Offering bowl | Aukuras | Banked embers |
| Beekeeper Birutė | Straw skep | Angry Swarm | The last comb |
| Vingaudas the Guardian | Leaf spear | Spear Thrust | Split the rank |
| Seer Rimgaila | Bone lots | Omens | Black tally |
| The Huntress Austėja | Ash bow | Hunting Bow | Three flights |
| Ragana | Thorn spindle | Evil Eye | Family resemblance |
| Butautas of the Village | Two-tined fork | Pitchfork | Clear the yard |
| Shared | Rain jar | Rain Jar | Water to wire |
| Shared | Hide drum | Wake Drum | The buried answer |

## Scope of the test

This is an art and animation study. The existing MonoGame prototype is unchanged. The compatibility rules and skill data match the previous planner. **Show triggers** brings eligible conditions together for inspection, including previous charges, a paid cost, a broken guard, a cursed death or a prior call. The other cast choices isolate recurring effects. Song uses its second voice. A shared source is assumed to have reached a valid target. Rain in the background is cosmetic.

The actor, targets and arcs are staged. The first projectile shows the main path change in a volley. The extra shots convey its spread. Allied skills are offset by 0.36 s. The interval in the corner is the planner’s value. The preview loops independently of cooldowns. Damage, enemy AI, exact collisions, talent behavior and cooldowns need testing in the game.

**Coverage.json** counts unordered combinations for one active, its default model, choice 1, no talents or patron, and zero to five supports. The checker exercised the schedules of 66,690 fully live setups, including the 12 base states. Many share artwork. Other heroes, talent interactions and multi-skill plans go beyond that count. All 504 individual skill/support pairs were checked for live or dormant behavior. The browser test sampled 1,900 frames and checked plan import, sheet downloads and layout at ten widths.

## Inside the full kit

- **Weapon-studies.png** and **Support-marks.png** are the two review plates.
- **Support-guide.csv** gives each support’s rule, cost, suggested test, visible cue and matching clip IDs. **Sprites.md** explains the art files.
- **Sheets** holds 12 base attacks, 12 signature builds and 42 support examples. Each has a cast PNG and an effects-only PNG. The index records all frame timings, anchors and loadouts.
- **Arms** contains the source, art, fonts and generation scripts. For local browser use, the standalone HTML embeds every image so canvas downloads work without a server.

## Rebuilding from the extracted kit

Run from the folder containing Arms. The viewer itself needs no dependencies. Rebuilding the pixel plates uses Node.js and pngjs 7. The rendering scripts use Playwright 1.62 with Chromium. Set the CHROMIUM environment variable to an installed executable if needed. The video also needs FFmpeg with libx264.

1. Run `node Arms/plates.cjs` to recreate the weapon, actor and support sprites.
2. Run `node Arms/build.cjs` to generate Arms/Explore.html and output/Arsenal/The-Arsenal.html.
3. Run `node Arms/checks/verify.cjs --report` for rule and schedule checks.
4. Run `node Arms/checks/effects.cjs` and `node Arms/checks/catalog.cjs` for the reusable atlas and CSV.
5. The remaining scripts in Arms/checks are `ui.cjs` for offline browser tests, `export.cjs` for 132 sheets, `plates.cjs` for the posters and `film.cjs` for the comparison reel. Run each with Node from the same directory. Rebuilt review files appear in output/Arsenal.

