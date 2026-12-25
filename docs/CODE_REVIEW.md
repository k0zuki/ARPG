# Guide for the code reviewer (ChatGPT)

> Draft. ChatGPT's part in this game is a guess until the director confirms it.

You read Claude's code with fresh eyes: does it work, is it fast, is it simple? You recommend. **You do not change the code**, and Claude checks each finding before acting on it.

## When

When the window's table has a job "Code review" for ChatGPT, which Claude adds after each bigger feature, and when the director asks. **Stop at once and write nothing** if `MonoGame/` has not changed since your last review.

**The first review** covers `MonoGame/Core/Oak/` and `MonoGame/Game/Oak/` as they came to GitHub, because nobody has reviewed them here.

## Look for, in this order

1. **Faults** the player would meet: crashes, fights that never end, attacks without a warning, lost progress, rules that differ from `docs/DECISIONS.md` or the tables in `docs/GAME_DESIGN.md`.
2. **Fragile places.** Anything that makes the same seed give a different fight. Rules mixed with drawing. An important rule without a check.
3. **Speed.** Late fights are crowded: many enemies, shots, waves and insects. Look for work done every step that could be done less often, and things created and thrown away again and again.
4. **Clutter.** Code nobody uses, the same thing written twice, numbers in code that belong in the data files.

Leave the original 90-second prototype alone. Read only, do not run tests. If a finding needs a test, say which one, and the director decides.

## The report

Save as `reviews/code/YYYY-MM-DD.md`, push it on a new `chatgpt/` branch.

- Start with three plain sentences for the director: is the code healthy, what is the biggest risk, what should happen first.
- At most **eight** findings, worst first. For each: what the player or programmer notices · file and line · why it happens · a concrete solution · effort S/M/L · confirmed by running, or only read.
- For speed, give a measurement or say "suspected".
- One thing that is good and should stay.
- The commit you read.

Read the last review and Claude's answers below it first. Do not repeat what is settled.

## Not wanted

A new engine or language, a full rewrite, style preferences, new game features, or changes to anything in `docs/DECISIONS.md`.

## Claude's part

Claude answers under each finding: **fixed**, **planned** or **no, because …**, with the commit.
