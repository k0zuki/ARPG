# VELNIO NEŠTI • systems kit 02

This kit contains a planning tool and a design proposal. The Godot script times one part of combat. It does not launch a game.

## Read and explore

The top-level Markdown file has the full rules. The separately delivered PDF includes the illustrated grove. The interactive planner is a standalone HTML file. Save it locally and open it in a current desktop browser. It works offline. If the browser restricts storage on local files, use Export build to save a JSON plan. Importing an example from the builds folder restores the same loadout. The page shows one current plan. Changing heroes keeps the current skills. Choose Fresh start to reset to the selected hero’s starter. Production would remember separate plans per hero.

The simulator assumes level 7+, full socket access and a budget of 12 points. It resolves link potential, forms, dependencies, exclusions and equipped attack intervals. It does not model movement, implemented combat, final DPS, enemy states, actual time, shop rolls or awarded unlocks. An active condition means the source exists. For example, a wet target may still be too far from the next enemy to conduct. A previously legal link can fall dormant after a respec.

## Read the data

- systems/src/rules.json contains all proposed skills, support definitions, talent prerequisites, hero choices, patrons and examples. Edit systems/src/catalog.py to regenerate it. Some tuning is in prose. Implement an operator and numeric schema for combat before importing the proposals as production assets.
- systems/src/rules.js contains the compatibility resolver shared by the planner, matrix and checks. A support accepts any listed form. A requirement without a prefix is local. A plus prefix means a shared source. A granted capability cannot enable itself. After conversion, physical-only conditions sleep. Tree nodes use two-character string IDs. Do not parse them as integers.
- systems/Compatibility.csv has one row per support and one column per skill followed by the rule and tradeoff. It uses no talents, no patron and a hero who grants no extra sources. It describes level 7+. Live means it works with no other links. Needs identifies a missing condition. Other form means the base form is different, which a keystone may change. Unavailable describes a hard source mismatch despite the form. It is not a permanent ban on future systems.
- systems/research/sources.json contains official engine references linked in the guide. The included artwork comes from the original production ZIP. It is supplied here for the project’s own offline planner and guide.

## Reproduce

From the extracted folder with Python 3 and Node.js 18 or later, run the following commands. The first step writes the planner and regenerates the JSON. The tests and compatibility table do not require browser automation.

```sh
python3 systems/src/build.py
node systems/checks/test.js
node systems/checks/matrix.js
```

With Playwright for Python, Chromium and the Noto Serif and Open Sans fonts, run the following. Both scripts load the generated HTML into an intercepted test origin. They need no HTTP server. The verification script also uses PyMuPDF.

```sh
python3 systems/checks/ui.py
python3 systems/src/guide.py
python3 systems/checks/view.py
```

The test environment used /usr/bin/chromium. Adjust executable_path in the browser scripts to use a local installation. The guide expects the included reference artwork.

## Godot timing probe

```sh
godot --headless --script systems/checks/waves.gd
```

The raw samples are in systems/checks/samples.log. The test deliberately scans all front-target pairs at 60 simulated ticks per second. It moves point targets with a 0.4-tile contact radius, checks damage once per wave and adds damage to an integer buffer. It neither renders nor measures full frame time. The three timed trials exclude 240 warm-up ticks per case. The printed guide uses the median of the three separately calculated percentiles for each case. The guide does not claim measurements of another engine.

## Verification summary

All 504 base pairings were evaluated. After classifying pitchfork collisions as stun sources, 164 were live in isolation, 57 needed another condition, 252 needed a different form and 31 lacked a compatible base source. All 42 supports have a live example in a reachable context. The tests check all 60 node paths, exclusivity, duplicate and socket limits, cross-skill dependency loss, all eight examples and 632 individual slot orderings across the examples. The browser check covers tree edits, refunds, support dormancy, undo, export, import, persistence and widths of 380, 760, 1024 and 1440 pixels. These are planner checks. Combat and balance still need playtesting.
