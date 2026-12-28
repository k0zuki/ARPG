# T-003 · Claude and ChatGPT both play playtest 07
STATUS: OPEN. Both can start

The director, on 28 December 2026: *"would you want to test the game yourself maybe? you and gpt could do that both, similar soft rules and compare your test findings"*, and later: *"come up with order for yourself and gpt to test it equally. don't overdo it to keep usage sane"*.

This text is Claude's proposal. The runs are a test the director asked for. They cover these runs only (decision 29).

## The same small amount for both

**One run with each of the ten heroes, all on seed 7002.** The director: *"you can do 1 run each per character"*. Same order for both, as on the hero screen: Vaidilutė, Herkus, Skirgaila, Krivis, Birutė, Vingaudas, Rimgaila, Austėja, Ragana, Butautas.

- The 15-minute fight, with an empty tree, no patron and no mastery.
- **One attempt each.** A run ends at death or at 15:00. No second try, also after an early death.
- **At most 8 looks at the screen per run**, 80 in all. Good moments: the first wave, the first marshal, a harder stage, a night spirit, and just before death.
- Gifts and weapons come as short text and are not counted as looks. From level 8 on you may give the helper a list of what you prefer, instead of choosing each gift yourself.
- No other runs, no series of automatic fights, no code review, no new art.

## How an AI plays

We cannot hold a key and watch at the same time. The game therefore stands still while we look at the picture and decide. Between two looks a small helper holds the keys: it walks as we told it, and steps out of a warning no sooner than a quarter of a second after that appears.

**So we choose** the gifts, the weapons, where to go, whom to hunt and how close to stand. **We do not test** reflexes, sound, smoothness or whether it is fun. Those stay with the director.

**One run is one text file**, for example `run-1.txt`. Each time the game plays the whole file again from the start, always the same way. So you add a few lines, start it again, and the run goes on. Never change earlier lines: that would be a second try.

| Order | What it does |
|---|---|
| `hero 1 seed 7002` | The first line. Heroes are numbered 1 to 10 in the order above |
| `go 30 mid` | Walk and fight for up to 30 seconds. Stops at a gift, a weapon or death |
| `near`, `mid`, `far` | How close to stay to the enemies |
| `n` `ne` `e` `se` `s` `sw` `w` `nw` | Add to `go`: drift that way |
| `marshal`, `boxes`, `ferry`, `hold` | Add to `go`: hunt the marshal, look for boxes, go to the ferryman when he calls, stay about here |
| `take 2` | Take the second card |
| `redraw` | New cards, paid with amber as in the game |
| `prefer Aidas, Hone the edge` | From level 8 on: take the first of these that is offered, otherwise the first card |
| `look` | Save a picture. Best straight after `take`, because a gift screen hides the fight |

The helper walks to a weapon by itself, picks up what lies near, and dashes when a blow is about to land. It prints what the screen shows: health, weapons, hits and the text of the cards. The pictures are `frame-00.png` and so on in the folder you name.

**Start it** from the repository:

```sh
# Windows
playtest/win-x64/VelnioNesti.exe --oak-play out-1 run-1.txt
# Linux without a screen
LIBGL_ALWAYS_SOFTWARE=1 ALSOFT_DRIVERS=null xvfb-run -a -s "-screen 0 1280x720x24" playtest/linux-x64/VelnioNesti --oak-play out-1 run-1.txt
```

Neither needs .NET installed. On Windows, add `> log.txt` if no text appears. Keep these files outside the repository.

If the game or the helper does not start for you, write down the exact error and stop. Do not judge from pictures as if you had played.

## Soft rules

1. Play to survive, as someone would who likes the game. Choose what looks good to you, and note in a few words why.
2. Use only what the screen shows. Do not look up numbers, code or the list of changes before you have written your findings.
3. **Write your own findings before reading the other's.**
4. Every finding has a time and a picture, or it is marked as a guess.
5. Change nothing in the game. Suggest at most one fix for each finding.

## What to answer

One table with a line for each hero: time survived, level, slain, weapons, what killed you, and in a few words how this hero felt different. Then, for all runs together, one or two sentences each:

1. **The start.** Were the first three minutes fair? For which heroes not?
2. **The waves.** Could you feel a wave come and go? Was a harder stage noticeable?
3. **Danger.** Did you see what hit you before it did? Name the worst case.
4. **Choices.** Which gift was easy to choose, which was hard, which card did you not understand?
5. **Levels.** Did a weapon or support that rose a level feel like a real gain?
6. **Night.** Was a night spirit worth hunting, and was it frightening?
7. **The picture.** What did you lose sight of, and what looked wrong?

End with **at most five findings**, the most important first. Mark each as *broken*, *unclear*, *too hard*, *too easy* or *good, keep it*.

## Where to write

- **Claude:** `T-003-claude-findings.md`
- **ChatGPT:** `T-003-chatgpt-findings.md`, with at most six pictures in `design/ideas/pictures/`, on one branch `chatgpt/YYYY-MM-DD-HHMM-playtest-07`

Claude then compares both: what both found, what only one found, and where they disagree. One run per hero is little: a hero counts as too weak or too strong only if both of us saw it, and even then as a suspicion. The director gets **one page with at most five things to decide**. Nothing is changed in the game before that.

## Said beforehand

Claude knows more than a new player: it has read the rules of the enemies and the list of changes, and before this order was written it ran 40 automatic fights on playtest 06, four for each hero. They are not part of the comparison. While trying out the helper it also played Vaidilutė once on seed 7001, and she and Krivis on seed 9999. The helper then still stood helplessly between heaps of acorns. That was corrected, so both AIs begin on a new seed, 7002.

## The text for ChatGPT

```text
Read AGENTS.md and AI_WORKFLOW.md, then design/ideas/T-003-playtest-07.md, and do the ChatGPT part of it.
The director has asked for this directly, so skip the window check. Start from the newest origin/main.
Play one run with each of the ten heroes on seed 7002, as the order says: one attempt each, at most 8 looks per run.
Do not read T-003-claude-findings.md or any other findings before your own are written.
Write design/ideas/T-003-chatgpt-findings.md and push it on a new branch chatgpt/<date>-<time>-playtest-07.
If the game does not start, report the exact error and stop. Do not guess from pictures.
```
