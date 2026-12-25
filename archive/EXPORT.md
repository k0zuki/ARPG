# Repository export · VELNIO NEŠTI

> **Archived on 25 December 2026.** This is the inventory of the first export. Most of the folders it describes now live here in `archive/`. For the current state start with the [README](../README.md).

## Reading order

| Standing | Path | Contents |
|---|---|---|
| APPROVED | [Decisions](../docs/DECISIONS.md) | Explicit directions from the creator and reasons given. |
| PROPOSED | [Game design](../docs/GAME_DESIGN.md) | The playable rules and clearly separated proposals. Includes the stat, damage, cost and timing tables. |
| UNDECIDED | [Open questions](../docs/OPEN_QUESTIONS.md) | Conflicts between studies, deferred choices and items awaiting a test. |
| PROPOSED | [Art direction](../docs/ART_DIRECTION.md) | Style, historical grounding, corrections, palette, composition, sprite dimensions and motion. |
| PROPOSED | [Catalogue](../art/CONCEPTS.md) and [image ledger](../art/concepts.tsv) | 257 distinct full-size images. Includes the five supplied references, all 50 generated originals, figure treatments, layouts, maps, comparisons and 132 animation sheets. |
| PROPOSED | [MonoGame](../MonoGame/) | The current .NET 8 solution, content, checks, renderers, combat, audio generators, notices and earlier 90-second crossing. |
| PROPOSED | [Desktop playtest](../playtest/) | Unsigned self-contained Windows x64 and Linux x64 distributions. Each needs its entire folder. |
| PROPOSED | [Evidence](evidence/) | Dated by build sequence, including the 25 latest captures, scripted input checks and simulations. Some render checks deliberately give temporary immunity or place objects for inspection. |
| PROPOSED | [Production reference](../reference/) | Supplied Markdown and five full-resolution references. The brief records earlier defaults and targets. It is not evidence that every instruction was approved. |
| PROPOSED | [Design passes](output/) | Full design, systems and illustrated PDFs. Standalone HTML tests, both cast studies, art folio, animated arsenal demonstration, forest, guide and the original crossing video. |
| PROPOSED | [Planner](systems/) | Rules, examples through the historical systems kit, complete compatibility matrix, source scripts, checks, technical research links and timing experiment. |
| PROPOSED | [Forest](Forest/) and [Enemies](Enemies/) | Map generation, baked assets, measured routes, two circuits, enemy roster, visual source and encounter study. |
| PROPOSED | [Arms](Arms/) and [sheets](output/Arsenal/Sheets/) | Weapon atlas, effects index, support studies, UI sources, cast frames, isolated effects and checks. |
| PROPOSED | [Balance](Balance/) and [trial records](outputs/skuodas-balance/) | Simulation sources, full recorded trials, fixture tables, workbook, viewer, revisions and written analysis. |
| PROPOSED | [Integrated trial 01](outputs/skuodas/) | Original play guide, check record and screenshots. Its download checksums belong to the historical packages. |
| PROPOSED | [Earlier packages](history/packages.tsv) | A file map for 17 existing packages, including the original supplied production package. |
| PROPOSED | [Authoring files](scratch/) and [page production](tmp/pdfs/) | Game-specific art, film, layout, test and earlier map and balance sources. Historical paths and dependency assumptions may differ from the current solution. |
| PROPOSED | [Complete inventory](FILES.tsv) | A status, byte count and hash per file. Status applies to the artefact as a whole. The fine-grained decisions in the written guides take precedence. |

## Using the export · PROPOSED

Extract once. Start with [MonoGame’s play guide](../MonoGame/README.md). Playtest 02 includes the revised grove, direct-hit lifesteal, XP pickups, carrier drops, caches, changing sky, reinforcements, new attack cues, visibility and bow fixes. For the source, build the solution with the .NET 8 SDK. No profile or private settings are supplied. App data is created locally on first use.

The [Linux input test](evidence/published-check.txt) used Mesa offscreen rendering and null audio. The [full checks](evidence/results.txt) include packet fixtures, terrain connectivity, reward behaviour, offscreen positions, a fixed movement trace and a protected full road. The [mobile route](evidence/travel.txt) uses an automated moving character on a desktop build. Seven starters completed the timer on seed 5001. An earlier revision completed five. The fixed ellipse lost with all ten. The moving route is not a mobile-device port or a human win rate. Windows binaries were cross-published. Native Windows play, actual sound output, hardware controller input and frame rate on a gaming PC are unverified.

Earlier designs are intentionally available in full. An old document can refer to an old name or ruleset, including the original amber economy, the earlier Godot recommendation and the Burned Farm. The numerical source of the current playtest is [Core/Oak](../MonoGame/Core/Oak/) including runtime multipliers. Keep the two [planner](output/VELNIO-NESTI-Planner.html) and [balance](outputs/skuodas-balance/First-Crossing.html) tools separate from the live game.

## Historical packages · PROPOSED

The file map records 1,549 archive members. Matching files share a stored copy in the tree. The map lists every original member path, mode, SHA-256 and actual storage path. The map retains the directory hierarchy without nesting old delivery ZIPs. Third-party contact email addresses were omitted from the distributed copies of notices and from browser pages that inline those notices. Required credits remain. The ledger records original and exported hashes, and flags any affected entries. Run `python archive/history/restore.py` from the repository root to list package names. For example, `python archive/history/restore.py VELNIO-NESTI-Production restored-brief` restores the six supplied files to a new directory. The tool checks each referenced file before writing. Run it on an unchanged export if a working tree has since been edited.

The top-level [SHA256SUMS](SHA256SUMS) checks the files and inventory. The inventory excludes itself and that checksum list. Historical redistribution and third-party notices travel with their original material. A distribution licence for the complete game is undecided.

## Unavailable or deliberately excluded

- **UNDECIDED** · Exact generation prompts and unrecorded final approvals. No prompt text was recovered. Descriptions are observations of the files.
- **UNDECIDED** · Missing final mechanics, production costs, unbuilt maps, voice recordings and future artwork are not supplied as finished assets.
- **PROPOSED** · The export retains project work and authored material. It excludes credentials, accounts, personal save data, Git internals, machine and browser state, downloaded development tools, general dependency caches, third-party research page dumps, temporary encoding buffers, duplicate QA frames and intermediate PDF rendering proofs. Copyright attributions and licence terms are included.
- **PROPOSED** · The assembled ZIP is the fallback delivery. No change was made to the remote repository.
