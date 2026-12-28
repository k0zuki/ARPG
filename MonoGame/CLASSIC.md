# VELNIO NEŠTI  /  The Last Crossing

**Žemaitija, 1259.** Hold the ford for 90 seconds. The boatman has been paid to take the dead across. Several have already paid for the return trip.

## Start here

Extract the entire archive. Keep the executable, libraries and Assets folder together. The desktop builds include .NET 8. You need a graphical desktop with an OpenGL driver.

- **Windows x64** · Open VelnioNesti.exe. This prototype is unsigned.
- **Linux x64** · Run `./VelnioNesti` in the extracted folder. If the archive tool dropped the executable bit, use `chmod +x VelnioNesti` first.

Choose a card with **1–4** and press **Enter**, or click the card. Try Heavy lullaby first. Move as soon as the gold ring appears, then turn across a patrol. The answering voice starts where you are one second later. Catch the same soldier with both rings within 0.30 seconds. Watch the gold diamond above your head disappear when the hammer falls.

| Input | Action |
| --- | --- |
| WASD or arrows | Move. Attacks fire automatically. |
| Space | Dash five tiles in the movement direction. A short flash means you can slip through damage. |
| 1–3 during an amber choice | Take a reward and resume. Left, right and Enter also work. |
| Esc or P | Pause, inspect each support and resume. Losing window focus pauses combat. |
| R or Tab while paused or at a result | Retry the same kit or return to loadouts. |
| M / F / F11 | Toggle sound, cosmetic rainfall or fullscreen. |
| Esc on the title | Quit. |

Basic gamepad bindings use the left stick for movement, the D-pad for selection, A for confirm or dash, Start for pause and Y for loadouts while paused or at a result. Keyboard is the tested input path.

## Four experiments

| Card | Character | What to try |
| --- | --- | --- |
| 1 · Iron hail | Kalvis | Walk into hammer range and step sideways. The first hit stuns and breaks mail. Shards shoot again, then the aftershock lands where you swung. |
| 2 · Storm forge | Kalvis | Draw enemies through the western stream. The hammer wets its own footprint, then lightning can jump to three other wet targets. A survivor taking a third charge explodes. |
| 3 · Heavy lullaby | Vaidilutė | Move between voices to turn a distant crossing into a hammer strike. Stand still on the next phrase to see the difference. |
| 4 · Last rites | Krivis | Keep the patrol near the altar. Every two seconds the eldest living bee is sacrificed if available. A dying bee leaves flame and a slam. Only fallen enemies near fire count as offerings. |

The thin gold bar under your life tracks amber. Pick up drops to choose more damage, food and greater pickup range, or faster movement and more frequent dashes. Every level also heals four life. The choice freezes the fight. A standard bearer arrives at 60 seconds. Survival wins, even if he is still standing.

## What this build tests

The four kits use a subset of the shared design catalogue. A fixed seed and one arena make repeat attempts comparable. This is a combat trial with temporary art and synthesized cues. It begins with the supporting skills already active. The singer has both voices immediately. Her spare hammer banks a strike even if there is no nearby target. Dash starts at six seconds of cooldown. Trees and fences are passable scenery. Stream water affects combat and the rain toggle only affects the display.

The trial has no save file, persistent grove, free socket editing, village, story encounters or full-length runs. The remaining catalogue entries are design data. Do not expect arbitrary edits to the JSON to create new gameplay. Each new mechanic still needs code and tests.

**What to judge after two runs** · Can you tell where the second voice will start? Does swapping the smith's build change the route you choose? Can you see the crossbow warning through the swarm? Those answers should guide the next character poses, attack timing and effect art.

## Source build

The source archive includes a .NET 8 solution, the MonoGame DesktopGL project, the framework-independent simulation, checks, prebuilt assets and optional authoring tools. Install the .NET 8 SDK. NuGet access is needed for the first restore. Run from the solution folder.

```sh
dotnet build VelnioNesti.sln -c Release
dotnet run --project Checks -c Release
dotnet run --project Game -c Release
dotnet run --project Game -c Release -- --check-input
dotnet run --project Game -c Release -- --capture captures
dotnet publish Game -c Release -r win-x64 --self-contained true -o publish/win
dotnet publish Game -c Release -r linux-x64 --self-contained true -o publish/linux
```

The game diagnostics need a functioning graphics context. For a Linux machine without a display, set `SDL_VIDEODRIVER=offscreen`, `LIBGL_ALWAYS_SOFTWARE=1` and `ALSOFT_DRIVERS=null` with Mesa installed. The checks project needs no display. The optional `--reel` command expects an empty output directory and writes about 2.9 GB of raw RGBA frames plus a sound event log. Tools/mix.py renders that log using the supplied WAVs. The preview uses scripted movement, skips reward decisions and cuts between runs.

- **Core/Rules.cs** binds each preset to separate skill slots. Each slot applies its own cooldown modifiers.
- **Core/Arena.cs** advances one sixtieth of a second per step. Inputs, enemy windups, damage, pickups and run states live here.
- **Core/Combat.cs** resolves attacks, condition checks and delayed effects. The burst cap is 48 generated effects per tracked cast and four generations. The hammer reserves the delayed strike before spending the rest on debris.
- **Game/** draws a 640 × 360 world beneath a 1280 × 720 interface. Game/Diagnostics.cs exercises input and produces the preview.
- **Tools/** contains optional generators for the terrain, sprites, letters and synthesized sounds. Python is unnecessary to compile or play. Regeneration uses Pillow, NumPy and SciPy. `Tools/type.py` draws the letters from the fonts in Tools/Fonts.

See TESTS.txt for actual results. The timing figures measure the simulation on this machine, excluding rendering. See THIRD-PARTY.txt and Notices for runtime and asset credits.
