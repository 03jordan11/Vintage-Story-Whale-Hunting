# The Whaler's Trade

A Vintage Story 1.22.7 code mod by tralen. The mod ID and asset domain are `whalehunting`.

## Current scope

Manually spawn `whalehunting:spermwhale` in open water. Cruise alternates long swims with occasional glides. During Observe the whale can investigate a point, circle, swim alongside a moving player, approach at an angle or drift past. The server logs `[whalehunting]` transitions between Cruise and Observe. Natural spawning is disabled.

For a movement check, move beyond 80 blocks to see Cruise, then come back within 60 blocks. Look for smooth acceleration, banks into broad turns and a return to ordinary swimming or idle. Check the nose and tail near shore since the collision box covers only the central body.

The [species settings](WhaleHunting/src/Entities/EntitySpermWhale.cs) give each new visitor within 60 blocks a 100% chance to attract interest for 90–330 seconds. Move beyond 80 blocks and return to start a fresh encounter. Observation requires at most 16 blocks of water above the whale and no solid shoreline within 8 blocks of its center at the waterline. A whale cruising deeper than 16 blocks can notice you once it comes back up.

## Tuning movement

Each species supplies its own `SwimSettings`. Use blocks, seconds and degrees. The five style weights are relative. Set a weight to zero to disable that style and keep at least one positive. Rebuild and refresh the test ZIP after changing settings.

| Setting | Cruise | Observe |
| --- | --- | --- |
| Target speed in blocks per second | 1.7–2.8 | 2.2–3.2 |
| Target depth below the surface | 3–12 | 2–6 |
| Course length in seconds | 15–35 | 5–12 |
| Ascent / descent speed limits | 1.2 / 1.5 | 0.9 / 1.2 |
| Body pitch limit | 20° | 15° |

Observe uses a player position from 2–5 seconds ago when choosing a course. The whale holds its plan until the next decision, so a turn can take longer to affect its path. The 12–30 block radius guides destination selection. Wide turns can take the whale outside that range. Terrain checks run every quarter second even while the whale holds a course.

## Build

On the configured development machine, run these commands from any PowerShell directory. Close the test client before deploying or resetting the world.

| Command | Result |
| --- | --- |
| `vs build` | Validate assets, compile the release and package it in `Releases/`. |
| `vs deploy` | Install the built ZIP in the isolated profile, back up the previous ZIP and verify the copy. Rebuild first if the source changed. |
| `vs open dev` | Replace Whaler Creative with the clean ocean template and open it with the existing character. Changes made during the last session are discarded. |

The local launcher calls [dev.ps1](dev.ps1) for build and deployment. The reset applies only when launching through `vs open dev` or its Creative shortcut. Reopening a save through the in-game menu resumes that save.

Use the .NET 10 SDK and a Vintage Story 1.22.7 test installation. [Directory.Build.props](Directory.Build.props) defaults to the project's isolated test folder under LocalAppData. To use another location, set `$env:WhaleTestRoot` to the folder containing `Game` and `Data` before opening the solution.

From the repository root in PowerShell, run `dotnet build` to compile or `.\build.ps1` to validate JSON and package a release in `Releases/`. The script runs the [Cake build project](ZZCakeBuild/Program.cs), which validates assets, publishes the mod and creates the ZIP.

Open [WhaleHunting.sln](WhaleHunting.sln) and choose the WhaleHunting Client or Server profile to debug with the test data folder. Keep packaged copies out of that profile's Mods folder when debugging to avoid loading the mod twice.

## Project files

- [State machine](WhaleHunting/src/AI/WhaleStateMachine.cs) and [transition design](.docs/SPERM-WHALE-STATE-MACHINE.md)
- [Steering and clip selection](WhaleHunting/src/AI/WhaleSteering.cs) and [world movement](WhaleHunting/src/Entities/EntityWhale.cs)
- [Sperm whale class](WhaleHunting/src/Entities/EntitySpermWhale.cs) and [planned properties](.docs/SPERM-WHALE-PROPERTIES.md)
- [Animation handoff](.docs/ANIMATION-HANDOFF.md) and [source artwork](art/assets/whalehunting/)

The build combines `art/assets/` with `WhaleHunting/assets/`. Keep each asset in one source location.
