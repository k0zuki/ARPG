# Archive

Old material, moved here on 25 December 2026 (decision 32). **Nothing was deleted, and nothing here is part of the live game.** Rules, names and numbers may be out of date. The live game is [`MonoGame/`](../MonoGame/).

| Folder | What it is |
|---|---|
| `output/` | Design passes, cast studies, art folio, videos |
| `outputs/` | The first forest trial and its balance study |
| `Arms/`, `Enemies/`, `Forest/`, `Balance/`, `systems/` | Studies that led to the game: weapons, enemies, map, balance, supports |
| `evidence/` | Saved results, and screenshots from before playtest 02. The newest screenshots are in [`art/screenshots/`](../art/screenshots/) |
| `history/` | A map of 17 older packages. `python archive/history/restore.py` rebuilds any of them |
| `scratch/`, `tmp/` | Working files |
| `playtest-02/` | The build before the new rules and the new art, moved here on 26 December 2026. It can still be played |
| [`EXPORT.md`](EXPORT.md), `FILES.tsv`, `SHA256SUMS` | The inventory of the first export, commit `d4fbcbc`. The two lists use the paths from before the move |

The restore script needs some files of the live game exactly as they were exported. When the game changes, some packages can only be rebuilt from commit `d4fbcbc`.
