# Guide for the code reviewer (ChatGPT)

You read Claude's code with fresh eyes: does it work, is it fast, is it simple? You recommend. **You do not change the code**, and Claude checks each finding before acting on it.

## When

When the window's table has a job "Code review" for ChatGPT, which Claude adds after each bigger feature, and when the director asks. **Stop at once and write nothing** if `MonoGame/` has not changed since your last review. **The first review** covers `MonoGame/Core/Oak/` and `MonoGame/Game/Oak/` as they are, because nobody has reviewed them here.

## Look for, in this order

1. **Faults** the player would meet: crashes, fights that never end, attacks without a warning, lost progress, rules that differ from `docs/DECISIONS.md` or the approved outline.
2. **Speed.** Late fights are crowded with enemies, shots, waves and insects. Look for work done every frame that could be done less often, path searches for every enemy, things created and thrown away again and again, and lists searched from start to end.
3. **Clutter.** Code nobody uses, the same thing written twice, files that do too much, old art and test files, numbers in code that belong in data files. Leave the original 90-second prototype alone.
4. **Fragile places.** Rules mixed with drawing, chance without the shared random generator, missing tests for an important rule.

Read the code only. Do not run tests (decision 29). If a finding needs a test, say which one, and the director decides.

## The report

Save as `reviews/code/YYYY-MM-DD.md`, push it on a new `chatgpt/` branch.

- Start with three plain sentences for the director: is the code healthy, what is the biggest risk, what should happen first.
- At most **eight** findings, worst first. For each: what the player or programmer notices · file and line · why it happens · **a concrete solution**, with a short piece of code where it helps · effort S/M/L · confirmed by running, or only read.
- For speed, give a measurement or say "suspected". Do not ask for a faster version of something that is not slow.
- One thing that is good and should stay.
- The commit you read.

Read the last review and Claude's answers below it first. Do not repeat what is settled.

## Not wanted

A new engine or language, a full rewrite, style preferences, new game features, or changes to anything in `docs/DECISIONS.md`.

## Claude's part

Claude answers under each finding: **fixed**, **planned** or **no, because …**, with the commit.
