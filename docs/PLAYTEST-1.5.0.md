# RandoQuest 1.5.0 playtest report

## Treasure

![Brass and wood chest by the village pond](chest.png) ![A Sea Plum over a lookout shell](lookout.png)

To reproduce the first guardian reward, choose **New Seed**, enter **REEF-16** and leave the other settings at their defaults. Defeat Bellroot's guardian and stop beside the crowned chest. Press Roll / Interact once. The Tide Boots appear above Nerelle and in the item panel. Other seeds can put a different item here.

![Closed Bellroot chest](royal.png) ![Tide Boots after the lid opens](boots.png)

The focused test places Nerelle beside each reward. It checks that the guardian reward is unavailable, sets the clear flag and then uses the shared action. The full REEF-16 replay fights the guardian through the input system.

- The latch sounds on activation and the reward cue fires on tick 9. The small chest takes 19 ticks and the royal chest takes 28 at 60 ticks per second. Repeated movement and roll input could not interrupt the reveal.
- Losing focus after six ticks paused the opening for 90 ticks. Resuming preserved the pose and played the reward cue once.
- Loading the save written at pickup preserved the open chest or empty shell. Trying to take the reward again left the item count unchanged.
- The sprite test checked all 35 item IDs, the color indices, the 15 × 15 dimensions and distinct silhouettes. Captures include the inventory, both chests and the lookout.

![Item sprites rendered by the game](relics.png)

## Travel

![Walking through a temple doorway](passage.png) ![Entering a cave](iris.png)

The clearance test checked 520 directed arrivals with full equipment, including the player's footprint and a step away from the destination. Selected crossings also ran through the 13-tick animation with repeated input. Tests covered travel cues, the landing, blocked attacks, accidental return trips and a held Dusk Bell. The gallery shows a single traveler during the pan.

## Automated campaigns

The pilot uses room and puzzle data to plan, then sends game inputs. All six runs cleared the final guardian, collected all 280 rewards and passed the final save reload.

| Seed | Configuration | Ticks | Room visits | Kills | Falls |
| --- | --- | ---: | ---: | ---: | ---: |
| BEACON | Standard | 162,437 | 455 | 434 | 0 |
| DUSK | Shuffled entrances, starting gear, 24 shards | 187,058 | 571 | 450 | 0 |
| DAY | Easy, fixed items, keys and boss rewards, shuffled entrances, zero shards | 168,102 | 460 | 440 | 0 |
| A-1 | Shuffled entrances | 158,373 | 451 | 443 | 1 |
| SVALA | Shuffled entrances | 177,151 | 510 | 431 | 0 |
| REEF-16 | Standard settings | 171,892 | 531 | 439 | 1 |

The separate progression test passed 1,000 seeds, including 500 distinct shuffled entrance layouts. The suite also checked 1,361 reachable markers on 193 maps, 222 tool alternatives on 183 approaches, all 22 side vaults, alternate bridges, lifts, backups, settings and control swaps.

## Upgrading from 1.4.0

A temporary comparison harness ran BEACON and SALT-1 through SALT-999 on both versions. All 1,000 ordered reward lists matched. The harness saved 110 synthetic runs in 1.4.0 after three progression spheres, cycling through chambers D, J and K across all eleven temples. Version 1.5.0 loaded each save on traversable terrain and the solver confirmed a route to victory.

## Reproducing the checks

Run these commands from the repository root with .NET 8. The first three campaigns are part of the test suite.

```sh
dotnet build -c Release
dotnet bin/Release/net8.0/RandoQuest.dll --test 1000
dotnet bin/Release/net8.0/RandoQuest.dll --playthrough A-1 shuffle
dotnet bin/Release/net8.0/RandoQuest.dll --playthrough SVALA shuffle
dotnet bin/Release/net8.0/RandoQuest.dll --playthrough REEF-16
dotnet bin/Release/net8.0/RandoQuest.dll --gallery ../captures
dotnet bin/Release/net8.0/RandoQuest.dll --benchmark
```

The Linux software benchmark across 193 maps measured a median of 0.978 ms and a 95th percentile of 3.687 ms for 1,158 update and draw samples. These timings depend on the machine and exclude presentation to a display.

The 120-frame SDL smoke test used dummy video and audio. The controller test used a virtual pad. Rendered frames were reviewed visually. Audio checks covered event timing and the mixer. Speaker balance, physical controller feel and display latency still need a hardware playtest.
