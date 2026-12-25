# Forest near Skuodas

**VELNIO NEŠTI  ·  Žemaitija, 1259  ·  Area I**

A thin column of smoke marks the farm. From the Split Oak, follow the broken fences northwest or take the shorter track west to the water. On the far bank something is standing between the alders. Blink, and you could swear it was only a branch.

This is a fixed, walkable art and scale study with Vaidilutė. It includes a time and weather model, three example casts and seven places to explore. Combat, loot, enemy spawns, destructible cover and procedural variants still belong to the next MonoGame pass.

## Reading the ground

The worn road has slightly more contrast. Fires now have smaller ochre cores and cast a much shorter pool of light. Reeds, thorns, exposed roots and stones follow the transition into blocked ground. A seam of foam marks the drop into deep water. The northern bridge reaches solid ground on both sides.

**B** or **Edges** shows an amber outline at solid features and a blue one at deep water. The optional contours join points between clear and blocked tile centres. They round off corners visually. Foot contact still uses a circle against the underlying tiles, so allow a little space at sharp corners. A short local outline appears when you bump an obstacle. A tap into dense trees now aims for the near edge.

Ravens vary in number, flight direction, spacing, altitude, speed and time between flights. A very occasional pair of eyes or a standing shadow appears only in the woods beyond the outside boundary. These figures cannot deal damage. Move towards them and they slip away. They are separate from the proposed night enemies. The scripted look at the west bank in the video is also available through **G → Visit the treeline**. Look left of Vaidilutė, slightly uphill. This preview moves her to the west bank at clear dusk.

## First walk

Download **Forest-near-Skuodas.html** and open it in a desktop browser. It contains its own assets. With the source kit, extract everything and open **Forest/Explore.html** with its art folder in place. If local files are blocked, run `python3 -m http.server 8080 --bind 127.0.0.1 --directory Forest` from the extracted kit and visit `http://127.0.0.1:8080/Explore.html`.

1. At the oak, watch the wind catch the offering cords. Press **V** for sound.
2. Open **M** and choose **Farm road**. Start the walk. It begins at the western approach and takes you across the ford and past the farm to the eastern road. Steering by hand takes over immediately.
3. Return to the map and try **Crossing via oak**. Run it at base speed, then use **Speed** to try +25% and +50%. The clock and weather keep their own pace.
4. For a storm, jump to **03 Alder Ford** on the map. Cycle **R** to Storm and watch the far bank. Lightning fades into delayed thunder. Toggle **L** to disable storm flashes. The single flash in the short video is baked in.
5. Press **G** for the menu painting. Compare the oak, the ferry and the burning farm with their silhouettes on the ground.

| Control | Action |
|---|---|
| WASD, arrows or click / tap | Move or choose a destination. Dark river channels and solid trunks block the way. |
| M or minimap | Pick a timed walk, change movement speed, or tap the map to walk. |
| Map buttons or 1–7 on the map | Jump to a site. |
| B / Edges | Toggle the walking boundary overlay. |
| T / Cycle | Step through the four phases or change the sky clock between 1× and 6×. |
| R | Cycle through automatic weather, clear, rain and storm. |
| 1 / 2 / 3 while walking | Sample Sutartinė, Aukuras or Thunderstrike. Space cycles through them. |
| V / L | Toggle sound or storm flashes. Sound starts off. Reduced motion starts with flashes off. |
| P / G / F | Pause, field notes, full screen. |

## Scale and routes

Keep **200 × 135 tiles** for the first combat test. The original brief gives the forest five camera widths by six heights at 40 × 22.5 tiles per view. At 16 logical pixels per tile, that is a 640 × 360 view into a 3,200 × 2,160 world. Inside the irregular boundary, 14,689 of 21,850 tiles are walkable (67.23%). Every walkable tile connects to the oak.

At the oak there is room to turn a crowd. The western route breaks sightlines with trees, fencing and the river. The eastern route opens below the platform, then splits near the cart. Switch loops along the high road or the southern edge without returning to spawn. Dark water blocks movement, pale stones mark the ford and the planks to the north give a dry crossing.

| Timed route | Base · 6 tiles/s | +25% · 7.5 tiles/s | +50% · 9 tiles/s |
|---|---:|---:|---:|
| West to east via oak | 32.1 s | 25.7 s | 21.4 s |
| West to east via farm | 37.0 s | 29.6 s | 24.7 s |
| West to east via idol and tower | 40.0 s | 32.0 s | 26.6 s |
| Western loop | 34.3 s | 27.5 s | 22.9 s |
| Eastern loop | 35.8 s | 28.6 s | 23.9 s |
| Both loops | 70.1 s | 56.1 s | 46.7 s |
| North, farm to platform | 16.7 s | 13.4 s | 11.2 s |
| South, idol to mound | 15.1 s | 12.1 s | 10.1 s |

Automated movement times use the same foot collision as free walking, with no enemies. Crossings run between the road ends at (11,73) and (190,68). The two longer crossings meet the original 35–45 second target. The shortcut cuts that to 32 seconds, about 16 seconds from the oak to either road end. The printed map traces the main lanes. The interactive map shows the precise selected path.

**Next test.** Put a shield line near the ford and ranged pressure under the platform. Try a three-minute fight at the three speeds. If every build can stay in the oak clearing, put an appealing reward or tactical advantage at a turnaround first. If fast builds still skip the choices, lengthen one outer road while keeping the central escape route. Check that the player can read enemy attacks at midnight in heavy rain.

### How the other areas should differ

| Original encounter | Bounds in tiles | Movement emphasis |
|---|---:|---|
| Boss enclosure | 72 × 45 | A compact dodge circuit with side lanes around cover |
| Timber hillfort | 120 × 90 | Tight gate and rampart passages with a breach for flanking |
| Drowned bog | 160 × 112 | Three island clearings joined by exposed planks and conductive shallows |
| Forest near Skuodas | 200 × 135 | Two connected loops, winding cuts and open junctions |
| Flooded meadow | 240 × 135 | Long open runs broken up by carts and shallow ditches |

## Light, weather and builds

The study starts in late afternoon. One day takes **eight minutes** at 1×. Dawn runs from 05:00 to 08:00, dusk from 17:00 to 20:00. During transitions the fire and spirit bonuses trade places gradually. Automatic weather follows a repeatable 112-second pattern so two runs can be compared. A passing shower builds, peaks and clears. Storm flashes are spaced 11–23 seconds apart while the front is strong, with thunder roughly a second later.

| Condition | Proposed bonus | Example power before armour |
|---|---|---|
| Full day | Fire +8% | Aukuras 32 → 35 |
| Full night | Spirit +8% | Sutartinė 60 → 65 |
| Steady rain or storm | Cold and lightning +10% | Thunderstrike 100 → 110 |

Numbers are provisional. The preview samples the matching damage type when a pulse is created. The song's answer samples again when it sounds. For production, apply the bonus once to each matching damage component after conversion. A converted strike should never collect the original and new element’s bonus on the same damage.

**Rain and Wet are separate.** A shower can strengthen lightning without soaking every enemy. Otherwise it would constantly extinguish Burn and remove much of the reason to bring Rain Jar or Raincaller. The ford gives Vaidilutė a Wet indicator that lasts three seconds after she leaves the shallows. Enemy status interactions still need a combat test.

Motion has three rhythms. Foot movement and collision run at 60 updates per second. Branch tips, grass, cords, birds, fire, smoke and glimpses of eyes in the treeline use stepped animation around 12 frames per second. Rain and drifting mist use 24 steps per second. The storm briefly picks out the far bank. Vaidilutė keeps her warm outline and foot marker through the change.

## Source kit

- **Forest/scene.json** contains seed 1259, seven sites, fires, route spines, sprite bounds, 6,521 placements, 3,448 contour segments and a 135-row tile grid. Coordinates are tile centres, increasing right and down. The collision radius is 0.45 tile.
- **Tile values** are 0 open, 1 forest, 2 deep water, 3 shallows, 4 bridge, 5 solid feature. Block 1, 2 and 5. Scenery can overlap a lane without blocking the player's head.
- **Forest/art/** contains the ground, Vaidilutė's frames, the painting, three prop sheets and the Noto fonts with their licence. Each sheet has six 512 × 512 cells in three columns. IDs 0–5 use alder, 6–11 timber, 12–17 undergrowth. Each sprite stores ID, x, y, width in tiles, mirror flag, shade and landmark flag. Each box gives local crop x, y, width, height and two fractional pivot coordinates. Mirror the horizontal pivot with the image.
- **Forest/routes.json** holds path points, lengths and base times. **Forest/forest.js** defines the ground, foot collision and pathfinding. **Forest/ambient.js** controls the living backdrop and walking boundary cues. **Forest/live.js** drives movement, sound, lighting, weather, the map and the three samples.
- **Study/** contains the route plate, seven gameplay views and the short tour. It uses quick cuts, accelerated lighting and a separate synthesized sound mix.

Run `node Forest/build.cjs` from the kit root to regenerate both HTML versions. Only run `node Forest/bake.cjs` before building if you want to regenerate terrain, props, route data and the floor image from the layout. The bake requires pngjs 7.

For the automated checks, install Playwright with Chromium, then run `node Forest/checks/verify.cjs single` after building. Set the CHROMIUM environment variable if you use a custom executable. The check runs all eight walks in both directions and repeats 100 seeded point-to-point tests at each speed. All 48 preset walks and 300 point-to-point checks passed in Chromium. The test also exercises the sample casts, storm flash switch, route interruption, sound, pause, landmark jump and mobile layout. Run `node Forest/checks/edge.cjs` to exercise the crossing, obstacle feedback and 26 accelerated ambient events. These are navigation and interface checks. Crowd density, balance and performance in MonoGame remain open.

