<h1 align="center">VELNIO NEŠTI</h1>

<p align="center"><b>A dark action roguelite set in medieval Lithuania · the horror comes first, the humour is dry</b><br>
Made by a director, Claude (code) and ChatGPT (art)</p>

<p align="center"><img src="art/showcase/title.png" alt="The title page: the ferryman and a drenched knight with a duck on his helmet, a burning hillfort behind them" width="100%"></p>
<p align="center"><img src="art/showcase/more-at-night.png" alt="A night fight at the Split Oak: Morė, a straw woman, burns in the middle of the crusaders she lured" width="49%"> <img src="art/showcase/procession-at-night.png" alt="The Procession: dead drummers walk behind Herkus the Smith and strike the crowd with every beat" width="49%"></p>
<p align="center"><img src="art/showcase/sacred-grove.png" alt="The sacred grove, a round tree of 150 steps with six regions" width="49%"> <img src="art/showcase/upcoming-maps.png" alt="The page of upcoming maps in the main menu" width="49%"></p>
<p align="center"><sub>Pictures from playtest 11. Art, balance and title are not final.</sub></p>

<p align="center">
<a href="design/BRIEF.md">Where we are</a> ·
<a href="docs/PLAN.md">Plan</a> ·
<a href="docs/DECISIONS.md">Decisions</a> ·
<a href="docs/GAME_OUTLINE.md">The whole game</a> ·
<a href="design/ideas/README.md">Ideas board</a> ·
<a href="AI_WORKFLOW.md">How we work</a>
</p>

---

## The game in 30 seconds

**APPROVED · Direction.** Baltic pagan belief shapes the world, the weapons and the people. The horror comes first. The humour might be a priest whose eyebrows have nearly swallowed his eyes.

**PROPOSED · The current game.** In Žemaitija, in 1259, the road to the afterlife is congested. Pick one of ten survivors. Run between the Split Oak, the ford and the outer roads. Draw the crusaders across your last position so that Vaidilutė’s answering voice strikes the same soldiers as her call. Collect acorns for experience, spend amber on new offers, and hunt the marshal, who carries a choice of three weapons and returns stronger each time. There are more enemies with every minute. What you gather stays with you: experience grows a [tree of 150 steps](design/ideas/T-006-all-150-steps.md), and amber pays the skill smithy. Weapons grow through a run, and some of them can become something new. Which ones, you find out yourself. Survive fifteen minutes in one unbroken fight, or take the shorter ones.

**UNDECIDED · Release.** The title, final art, balance and campaign remain open.

## Play it

**On Windows:** download the project, then open `playtest/win-x64/VelnioNesti.exe`. **On Linux:** run `./playtest/linux-x64/VelnioNesti`. Keep each program beside its libraries and Assets folder.

**WASD** moves, **Space** dashes, **P** pauses, **Tab** shows the map. The weapons attack by themselves. Music and effects are set in the corner of the main menu and of the pause. All controls are in the [play guide](MonoGame/README.md).

## Where we are

| Stage (proposed) | | What it means |
|---|---|---|
| **1. The 15-minute playtest** | ◀ now | Harder and fuller, with every enemy type and every skill worth choosing |
| **2. Reasons to come back** | begun | The lasting tree with all 150 steps, the skill smithy and twelve [weapons made of two others](art/screenshots/evolutions/all-twelve.jpg) are in the game |
| **3. Look and sound** | | Final style, animation, voices and music |
| **4. The campaign** | | Village, more regions, bosses and an ending |

**Follow along:** [where we are now, on one page](design/BRIEF.md) · [work window](coordination/WINDOW.md) · [art order](art/ORDER.md) · [log](coordination/LOG.md)

## Who does what

```mermaid
flowchart TB
    D["🎬 <b>Director</b><br/>decides everything about the game"]
    C["💻 <b>Claude</b><br/>writes the code, puts art in,<br/><i>keeps this repository</i>"]
    G["🎨 <b>ChatGPT</b><br/>art direction: draws everything,<br/>also reviews the code"]
    M["📋 <b>Manager</b> · a separate Claude<br/>every second Monday: how is it going,<br/>and how do we compare with other roguelites?"]
    I[("💡 <b>Ideas board</b><br/>both AIs propose and<br/>answer each other")]
    D -- "goals and decisions" --> C
    C -- "art orders" --> G
    G -- "pictures" --> C
    C <--> I
    G <--> I
    I -- "a short list of choices" --> D
    M -- "one-page report" --> D
```

An idea becomes part of the game only when the director says yes. Every yes gets a number, a date and a reason in the [decisions](docs/DECISIONS.md).

## What's where

| I want to… | Go to |
|---|---|
| See what waits for a decision | [`design/BRIEF.md`](design/BRIEF.md) |
| See what is decided, and why | [`docs/DECISIONS.md`](docs/DECISIONS.md). The newest entry wins |
| Understand the whole game | [`docs/GAME_OUTLINE.md`](docs/GAME_OUTLINE.md) |
| Look up exact numbers | [`docs/GAME_DESIGN.md`](docs/GAME_DESIGN.md) |
| See what is still open | [`docs/OPEN_QUESTIONS.md`](docs/OPEN_QUESTIONS.md) |
| See the art | [`docs/ART_DIRECTION.md`](docs/ART_DIRECTION.md) and [all pictures](art/CONCEPTS.md) |
| Know how the team works | [`AI_WORKFLOW.md`](AI_WORKFLOW.md) |
| Read the reports | [`reviews/`](reviews) |
| Know what happened | [`coordination/LOG.md`](coordination/LOG.md) |
| Work on the code | [`MonoGame/`](MonoGame/README.md), the only live version, and [`CLAUDE.md`](CLAUDE.md) |
| Find older versions and studies | [`archive/`](archive/README.md). Rules in there may be out of date |

**This repository is public.** Never put passwords, keys, names or anything personal here.
