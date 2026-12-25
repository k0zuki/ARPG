# C-001 · Where does the old material go?
STATUS: APPROVED, option B, done (decision 32)

- **Problem:** the live game is one folder of about 70 MB. Around it lie about 1.2 GB of older studies, finished builds, screenshots and working files. It is hard to see what counts, and an AI can read an old rule and believe it.
- **What you see:** you open the project page and find the game, the plan and the art. Everything old is in one place with a clear name.
- **Touches:** no decision about the game. It would change many links in the documents.
- **Smallest test:** none needed. First decide, then move.
- **Cost:** Code M (links and the map of old packages must be corrected) · Art none
- **Cuts:** wrong turns, and time spent reading old versions.

**What is there**

| Folder | Size | What it is | Claude's proposal |
|---|---|---|---|
| `MonoGame/` | 71 MB | **The live game** | Stays |
| `docs/`, `art/` | 277 MB | Design record and all pictures | Stay |
| `playtest/` | 292 MB | The build you can play now | Stays until there is a newer one. Later builds go to GitHub's download page ("Releases"), not into the project |
| `evidence/` | 48 MB | Screenshots and saved results | Newest screenshots to `art/screenshots/`, the rest to the archive |
| `reference/` | 15 MB | The first brief and five pictures | Stays |
| `output/` | 454 MB | Design passes, cast studies, videos | Archive |
| `Arms/`, `Enemies/`, `Forest/`, `Balance/`, `systems/` | 57 MB | Studies that led to the game | Archive |
| `scratch/`, `tmp/`, `outputs/`, `history/` | 82 MB | Working files and older versions | Archive |

**Three ways**

- **A · Leave everything.** `README.md` and `CLAUDE.md` already say what counts. No risk, but it stays messy.
- **B · One folder called `archive/`.** Nothing is deleted. Links are corrected in the same change.
- **C · A separate archive project on GitHub.** The cleanest, but the most work.

**Good to know**

- Moving or deleting does **not** make the download smaller, because GitHub keeps every old version. Only rewriting the history would, and Claude advises against that.
- The script `history/restore.py` rebuilds old packages from files all over the project, also from `MonoGame/`. It stops working for some packages as soon as the game changes. The complete original always stays available at commit `d4fbcbc`.

## ChatGPT

## Claude

**Support B, but not yet.** Play the game first. Moving hundreds of files helps nobody while the first real feedback is missing, and the notes in `README.md` and `CLAUDE.md` prevent the worst mistakes until then.

## Director

25 December 2026: "archiving old material is good too." Option B, decision 32. The playable build and the first brief (`reference/`) stay where they are.
