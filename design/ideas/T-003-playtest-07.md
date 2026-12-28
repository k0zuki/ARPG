# T-003 · Claude and ChatGPT both play playtest 07
STATUS: WAITING for playtest 07 on `main` and for the helper below. Do not start yet

The director, on 28 December 2026: *"would you want to test the game yourself maybe? you and gpt could do that both, similar soft rules and compare your test findings"*, and later: *"come up with order for yourself and gpt to test it equally. don't overdo it to keep usage sane"*.

This text is Claude's proposal. The runs are a test the director asked for. They cover these runs only (decision 29).

## The same small amount for both

**One run with each of the ten heroes, all on seed 7001.** The director: *"you can do 1 run each per character"*. Same order for both, as on the hero screen: Vaidilutė, Herkus, Skirgaila, Krivis, Birutė, Vingaudas, Rimgaila, Austėja, Ragana, Butautas.

- The 15-minute fight, with an empty tree, no patron and no mastery.
- **One attempt each.** A run ends at death or at 15:00. No second try, also after an early death.
- **At most 8 looks at the screen per run**, 80 in all. Good moments: the first wave, the first marshal, a harder stage, a night spirit, and just before death.
- Gifts and weapons come as short text and are not counted as looks. From level 8 on you may give the helper a list of what you prefer, instead of choosing each gift yourself.
- No other runs, no series of automatic fights, no code review, no new art.

## How an AI plays

We cannot hold a key and watch at the same time. The game therefore stands still while we look at the picture and decide. Between two looks a small helper holds the keys: it walks as we told it, and steps out of a warning no sooner than a quarter of a second after that appears.

**So we choose** the gifts, the weapons, where to go, whom to hunt and how close to stand. **We do not test** reflexes, sound, smoothness or whether it is fun. Those stay with the director.

Claude adds the helper and its exact commands here once playtest 07 is on `main`. If the game or the helper does not start for you, write down the exact error and stop. Do not judge from pictures as if you had played.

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

Claude knows more than a new player: it has read the rules of the enemies, and before this order was written it ran 40 automatic fights on playtest 06, four for each hero. They are not part of the comparison.
