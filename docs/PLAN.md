# The plan

> **PROPOSED on 25 December 2026.** The order of these stages is Claude's guess. The director has not chosen between "one great fight first" and "build towards the campaign".

The RTS starts on paper, because it has no game yet. This game can already be played, so its plan starts with playing.

| Stage | What happens | Finished when |
|---|---|---|
| **1. One good fight** ← now | The 4-minute fight at the Split Oak becomes fun, fair and readable. See the [milestone](MILESTONE.md) | The director wants to press "retry" |
| **2. A whole run** | The four-fight road: growing stronger, choosing rewards, amber, the grove, what one carries over | The director has finished a run and started another for a different build |
| **3. Look and sound** | Final style, animation, voices and music, first for the heroes and enemies that stage 2 proved | The director approves them in the game |
| **4. The campaign** | The village between runs, more regions, bosses, story events, an ending | To be planned when stage 2 is done |

Nothing from a later stage is built early. A good idea for later goes to the [ideas board](../design/ideas/README.md).

## Next, in this order

| | Task | Who | Waits for |
|---|---|---|---|
| 1 | Say yes, or what to change, to this workflow | Director | |
| 2 | Play the Windows build in `playtest/win-x64` and note how it feels. It has never run on a real Windows PC | Director | |
| 3 | Run the game's checks once in their new home, so we know the starting point is sound | Claude | The director's yes to testing |
| 4 | Decide how hard a first run should be | Director | 2 |
| 5 | Tune the weaker heroes. In the saved results an automated player that dodges survived with 7 of 10. The beekeeper, the witch and the farmer lost | Claude | 3, 4 |
| 6 | Settle the reward questions: lifesteal, unwanted weapons, what amber buys | Director, with options from Claude | 2 |
| 7 | Move from .NET 8 to .NET 10. [Microsoft ended support for .NET 8 on 10 November 2026](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/). The game still works, but gets no more security fixes | Claude | 3, and the director's yes |
| 8 | Tidy up the old material, idea [C-001](../design/ideas/C-001-where-old-material-goes.md) | Claude | The director's yes |

Claude keeps this list in order and removes what is done. The log keeps the history.
