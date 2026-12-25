# The plan

> The goal and the place of the campaign are the director's (decision 33, 25 December 2026). The split into stages and the order of the list are Claude's **proposal**.

The RTS starts on paper, because it has no game yet. This game can already be played, so its plan starts with playing.

| Stage | What happens | Finished when |
|---|---|---|
| **1. The 15-minute playtest** ← now | Harder, fuller, with every enemy type and every skill worth choosing. See the [milestone](MILESTONE.md) | The director wants to press "retry" |
| **2. Reasons to come back** | The lasting tree, rewards, amber, what one carries over from run to run | The director has finished a run and started another for a different build |
| **3. Look and sound** | Final style, animation, voices and music, first for the heroes and enemies that the playtest proved | The director approves them in the game |
| **4. The campaign** | The village between runs, more regions, bosses, story events, an ending | To be planned later (decision 33) |

Nothing from a later stage is built early. A good idea for later goes to the [ideas board](../design/ideas/README.md).

## Next, in this order

| | Task | Who | Waits for |
|---|---|---|---|
| 1 | Steeper levels, more enemies every minute, a choice of three weapons (35, 36, 37) | Claude | Programmed. The director's yes to a check run |
| 2 | Conversions that meet on one weapon, [C-002](../design/ideas/C-002-when-conversions-meet.md) | Claude | The director's choice |
| 3 | The 15-minute mode, with every enemy type in it | Claude | The director's choice: one unbroken fight or four with rests |
| 4 | More distinct enemies, [C-004](../design/ideas/C-004-every-enemy-asks-something-else.md) | Claude, later ChatGPT for the look | The director's yes |
| 5 | A more Path of Exile-like tree, [C-003](../design/ideas/C-003-one-connected-tree.md) | Claude | The director's yes |
| 6 | Balance of all 12 weapons and 42 supports, in the 15-minute mode. Wave builds first, they are known to be too strong | Claude | 1 to 3, and a yes to testing |
| 7 | A new build for the director to play | Claude | 1 to 3 |
| 8 | Set up ChatGPT's scheduled task for this game, [section 8](../AI_WORKFLOW.md#8-setting-up-chatgpt-the-director-once) | Director | |
| 9 | First code review, [guide](CODE_REVIEW.md) | ChatGPT | 8, and an open window |
| 10 | Review the outline chapter by chapter, [GAME_OUTLINE.md](GAME_OUTLINE.md) | Director, with comments from ChatGPT | 8 |
| 11 | Move from .NET 8 to .NET 10. [Microsoft ended support for .NET 8 on 10 November 2026](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/). The game still works, but gets no more security fixes | Claude | The director's yes |

Claude keeps this list in order and removes what is done. The log keeps the history.
