# RandoQuest 1.4.0 playtest report

## What changed in play

![Nerelle watches the tide rise in the opening](oath.png) ![The return road to Whisperwood](trail-s1.png)

The opening gives Nerelle a reason to leave Wickfield. New saves can skip the scene. Continuing an existing journey goes straight into play. Release movement to use a nearby object, talk, or operate a puzzle. With movement held, the same button rolls even beside a door.

Repeated patrols were interrupting return trips. On the standard BEACON input replay, version 1.3.0 took 490 room visits and 650 kills to collect 280 rewards. Version 1.4.0 took 455 visits and 433 kills for the same rewards. Defeated patrols stay clear on revisits until you rest. The new bridge shafts and faster road travel also change the route. The pilot learned the new puzzles, so these numbers compare two complete runs and do not isolate any one change.

![A stone puzzle in Porcelain Keep](d5.F.png) ![A twin current in Mirror Foundry](cache-d9.J.png)

## Automated campaign runs

The pilot plans with access to map and puzzle data. It plays through the input system, including movement, fighting, aiming, equipment changes, puzzles, travel and dialogue. Each run reloads the final save and checks all 280 rewards, all ten memories and the final guardian flag.

| Seed | Configuration | Simulation ticks | Visits | Kills | Falls |
| --- | --- | ---: | ---: | ---: | ---: |
| BEACON | Standard | 151,908 | 455 | 433 | 0 |
| DUSK | Shuffled entrances, starting gear, 24 shards | 174,931 | 571 | 451 | 0 |
| DAY | Easy, fixed items, keys and boss rewards, shuffled entrances, zero shards | 157,487 | 460 | 440 | 0 |
| A-1 | Shuffled entrances | 147,592 | 451 | 441 | 1 |
| SVALA | Shuffled entrances | 165,887 | 510 | 428 | 0 |

## Targeted checks

- **Generation.** All 1,000 TEST seeds passed twice with matching spoiler logs. Each had 193 reachable maps, all 280 checks, all 22 temple keys and a route to the ending. The 500 shuffled cases produced 500 entrance layouts. The suite also rejects a deliberately unreachable Dusk Bell.
- **Upgrade.** A separate comparison of 1,000 configurations between 1.3.0 and 1.4.0 produced identical item lists in check order. A temporary harness used BEACON and SALT-1 through SALT-999. For the first 110, it saved the first three progression spheres in 1.3.0 and loaded the files in the new game. These synthetic saves cycled through D, J and K in all eleven temples. All loaded on traversable terrain and passed the remaining progression check.
- **Rooms.** The collision search reached 1,361 markers. All 222 tool alternatives on 183 physical approaches passed individual checks. The suite compares floor plans within each temple, checks the eleven alternate bridge solutions and their round trips, reloads solved bridges, tests powered lifts and checks the minimum equipment for all 22 side vaults. Both bank orders worked in Mirror Foundry. Reloading a solved channel restores its walkways.
- **Combat.** Tests cover pivots, stopping, wall slides, corners, separate aim, swept sword reach, hitstop, knockback, separation, cover, pursuit, all 22 roll frames, a timed counter, a charge into a wall and the opening in the second ward volley. Tool tests include early detonation, launching a bomb, stored light, burning bound enemies and breaking ice.
- **Saves and controls.** Tests exercised skipping and completing the opening, resuming without replaying it, interacting and rolling beside Ylva, acquiring items once, mid-grapple recovery, terrain changes, patrols, death, checkpoints, backup fallback, legacy IDs, profile migration, swaps, quick slots, changed menu bindings, audio and graphics preferences. The damaged-save and damaged-preference cases use temporary files.
- **Presentation.** The Linux SDL smoke run rendered 120 frames with virtual audio and video. A virtual SDL controller navigated the menus, changed a binding, moved and aimed with separate sticks, used a trigger combination and rolled. The mixer generated samples from all twelve scores and all effects. Area ambience and mute checks passed. The gallery exercised thirteen poses. Representative frames from Wickfield, Echo, the introduction, roads, dungeons, the Brass Ram encounter, equipment and controls were inspected.
- **Performance.** One local Release benchmark across 193 maps sampled 1,158 software updates and draws. Median time was 1.044 ms and the 95th percentile was 2.649 ms. These timings exclude the window, audio and display synchronization.

## Reproduce the main checks

Run these commands from a checkout with the .NET 8 SDK and SDL2. On headless Linux use the SDL dummy video and audio drivers for the smoke and virtual controller tests.

```sh
dotnet build -c Release
dotnet bin/Release/net8.0/RandoQuest.dll --test 1000
dotnet bin/Release/net8.0/RandoQuest.dll --playthrough A-1 shuffle
dotnet bin/Release/net8.0/RandoQuest.dll --playthrough SVALA shuffle
SDL_VIDEODRIVER=dummy SDL_AUDIODRIVER=dummy dotnet bin/Release/net8.0/RandoQuest.dll --smoke
SDL_VIDEODRIVER=dummy SDL_AUDIODRIVER=dummy dotnet bin/Release/net8.0/RandoQuest.dll --pad-test
dotnet bin/Release/net8.0/RandoQuest.dll --gallery ../gallery
dotnet bin/Release/net8.0/RandoQuest.dll --benchmark
```

## Remaining limits

- Five full input replays cover a small selection of seeds. The larger suite checks progression and determinism. Human navigation, discovery, difficulty, fatigue and timing still need player feedback.
- The controller checks used a virtual device. Physical dead zones, monitor scaling on individual displays and perceived audio balance on real speakers remain unverified.
- Old profiles can have more secondary bindings than fit in the merged row. Check the three keyboard slots and two controller slots after upgrading. On the default layout, B now cancels or pauses.
- The field tools gain alternate interactions. Stat upgrades, currency, healing supplies and story tokens retain their own roles. They do not each have a separate set of puzzles.
