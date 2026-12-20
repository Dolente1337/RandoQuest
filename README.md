# RandoQuest

**The Ten Beacons** is a top-down action adventure for Windows and Linux. You play as Nerelle, a fish princess and diver from the lost Shoal. Seventeen years ago her father, the beacon keeper, tied the sea to the sky to save Wickfield. Now a dark beacon is speaking in his voice. Follow the sound through the Day and Echo worlds and bring the water home.

[Download the latest release](https://github.com/Dolente1337/RandoQuest/releases/latest) · [Builds and tests](https://github.com/Dolente1337/RandoQuest/actions/workflows/build.yml) · [Progression logic](docs/LOGIC.md) · [1.5.0 playtest report](docs/PLAYTEST-1.5.0.md)

![Wickfield and the sea at sunset](docs/title.png) ![Nerelle at the village beacon](docs/village.png)

## Play

The current build shows **V1.7.0 / ENGLISH** under the title. Close older copies and extract the full archive. If you have an older shortcut, update it to point to the new executable.

| Platform | Instructions |
| --- | --- |
| Windows x64 | Extract [RandoQuest-1.7.0-English-win-x64.zip](https://github.com/Dolente1337/RandoQuest/releases/download/v1.7.0/RandoQuest-1.7.0-English-win-x64.zip). Open the `RandoQuest-1.7.0-English` folder and run `RandoQuest-1.7.0-English.exe`. |
| Linux x64 | Extract [RandoQuest-1.7.0-English-linux-x64.tar.gz](https://github.com/Dolente1337/RandoQuest/releases/download/v1.7.0/RandoQuest-1.7.0-English-linux-x64.tar.gz). Install SDL2 if needed with `sudo apt install libsdl2-2.0-0` on Debian or Ubuntu. Run `./RandoQuest-1.7.0-English/RandoQuest-1.7.0-English`. |

Both builds include the .NET runtime and work offline. Keep the Content folder and libraries beside the executable. This release reads its data from `Content/English`. Previous save slots appear automatically. Select **Continue** to resume in English. A seed such as `LYKTA` keeps its original spelling so the world and rewards stay the same.

1. Select an empty slot with Left or Right and press Enter on **Standard Campaign**.
2. Select **Begin Journey**. The default seed is `BEACON`, with Normal difficulty and a goal of 14 Dawn Shards. The opening lasts 18 seconds. Press the shared action to skip it. The timer starts in Wickfield.
3. Approach Ylva west of the beacon and press **E** to talk. Press again to reveal the current page. Press once more to advance or close the dialogue. Press **M** for the local map. Gold markers show item locations. The red temple northeast of the starting village is Bellroot in the standard campaign.
4. Read the prompt on the near bank. Equip a tool with **Tab** and use it with **X**. Stop at the pennants or stone doorway on the far side and press **E** to travel. **H** suggests a reachable goal or resets the current puzzle.
5. Free the ten beacons. Open the chest in each guardian's chamber before leaving. The Last Beacon stands in Skyspire. You can keep exploring after the ending.

## Treasure and travel

![Bellroot's royal chest](docs/royal.png) ![Nerelle lifting the Tide Boots](docs/boots.png)

The small chests have curved wooden lids with brass straps. Look for a crown and teal inlay on larger chests. Chests holding active tools or Tide Boots use this design. Keys, Copper, shards and other supplies use the smaller wooden chest. At lookouts you can see the item hovering above a shell. Market stalls display the item on offer.

Press the shared action within reach of a chest. The latch clicks and the lid swings open. Nerelle holds main items overhead for 2.5 seconds while a fanfare plays. Movement resumes after you dismiss the item description. The game records the reward immediately. Reopening the save leaves the chest empty, even if you quit during the animation.

Nerelle walks through connected roads and rooms. Cave mouths, lifts and beacons use a short iris transition. Wait for the landing step before interacting again. Release the Use button before ringing the Dusk Bell to cross back.

## Controls

Open **Settings → Controls** on the title screen or **Controls** in the pause menu. Select a key or button cell with the mouse, or move to it and confirm. Press the new key, button or stick direction. If another action uses that input, choose **Swap** or **Cancel**. Use the existing roll / interact or pause binding to confirm or cancel a swap. While waiting for input, click Cancel, right-click or let the timer run out. Escape can itself be assigned.

Switch between keyboard and controller using the tabs or the cycle buttons. Every action has a primary input on each device. Up to two additional keyboard inputs and one additional controller input can be assigned. Right-click a secondary cell or use the Hint action there to clear it. **Restore Defaults** resets both input layouts. Sound levels, fullscreen, integer pixel scaling and camera shake have their own settings. Changes apply immediately and are stored in `controls.json` next to your saves.

![Keyboard controls](docs/controls.png) ![Nerelle and her equipment](docs/inventory.png)

These are the default bindings.

| Action | Keyboard | Xbox-style controller |
| --- | --- | --- |
| Move | WASD or arrow keys | Left stick or D-pad |
| Walk slowly | Hold Ctrl | Hold LT and press left stick while moving, or tilt the stick slightly |
| Aim independently | Hold WASD and aim with arrow keys | Right stick |
| Swing sword, hold to repeat | Space, Z or J | X |
| Roll / interact / confirm | E, Shift or Enter | A |
| Use equipped tool | X or K | Y |
| Cycle tools | Q or C | LB or RB |
| Inventory | Tab or I | Press left stick |
| Quick slots | 1, 2, 3 | LT + X, A, B |
| Use Herbal Salve | R | RT |
| Map | M | View |
| Switch local and world maps | Tab or X on the map | Y |
| Hint or reset puzzle | H | Press right stick |
| Pause, volume, save and spoiler log | Esc | Menu or B |
| Quick save | F5 | LT + Y |
| Toggle fullscreen | F11 | LT + Menu |

Press the shared action near a chest, door or other interaction to use it while moving. Elsewhere, hold it to roll whenever the cooldown ends. A held roll never interacts. Release and press again to use a nearby prompt. A stationary roll goes in the direction you face. Old control profiles combine the previous action and dodge into one row. Check secondary bindings after upgrading.

Highlight an active tool in the inventory and press a quick slot to assign it. Press that slot during play to equip the tool. Each save has its own three slots. With a controller, hold LT first and then press the second button.

Roll as an attack arrives. The first three frames are vulnerable. The next thirteen protect you and the final six leave you open. Dodge a hit during the first six protected frames to earn a stronger counterattack. Strike while **RIPOSTE** is visible. The thin line below your health shows when you can roll again. The Swallow Wing shortens that wait.

Successive swings alternate direction. The sword follows the direction you chose at the start of the swing. You can step sideways during the cut. Tap just before recovery ends to queue a strike or hold to repeat. A dotted line shows an enemy's intended attack. Draw a charging enemy into a wall to stun it, then close in for extra sword damage. The first guardian ward calls for a technique from the temple. Watch for the tool above the guardian and the instruction below its health bar. Dodge through the gap in the second ward's volley. When the guardian exposes a gold arc, strike from that side or interrupt it with the guardian's weakness. Press H for a clue.

![The Brass Ram lining up a charge](docs/ram.png) ![The Ram's first ward](docs/counter.png)

## Crossing the world

![Grappling across a cut in Copper Ridge](docs/grapple.png) ![Wickfield in Echo](docs/e5.png)

| Tool | How to use it |
| --- | --- |
| Grapple Chain | Aim at a brass ring. When it shines green, press X to shoot the chain. You can also pull yourself toward an enemy. |
| Ember Wand | Shoot dry thickets, ice or unlit torches. |
| Stone Gauntlets | Press X to lift a nearby boulder. Press again to throw it or place a puzzle stone one tile ahead. E pushes ordinary blocks. |
| Tide Boots | Nerelle swims in the shallows on her own. Wear the boots to cross rips and deep water. In Tide Maw they also help her hold her ground. Roll in water to hit nearby enemies with a wake. |
| Echo Lens | Press X to reveal hidden paths, enemy weaknesses, matching runes and hidden puzzle marks. |
| Wind Cloak | Follow the leaves in the updraft. Glide across broken decking and over enemies. |
| Mining Bombs | Place one against a fracture. Watch the fuse and move while it burns. Solid walls stop the blast. Shoot the fuse with an arrow, ember or prism ray to detonate early. |
| Dusk Bell | Ring it with X at a beacon to change worlds, at a resonator to open a path or near enemies to interrupt them. |
| Root Flute | Play beside dormant roots to wake them. Bind an enemy, then ignite the roots with an ember. |
| Frost Needle | Cool lava or burning braziers. Hit chilled enemies with the gauntlets or a bomb to shatter the ice. |
| Sun Prism | Aim a ray into a crystal. In mirror rooms, rotate the prisms with E and shoot the center once all four point inward. |
| Wick Lantern | Carry it for more light, then raise it with X to clear dense gloom. Catch a hostile shot to empower your next bow or prism attack. |

Put bombs and the cloak in quick slots. Plant a bomb and face it, then glide to launch it across the room. A gauntlet strike also moves a live bomb. Throw or put down a carried stone before switching tools.

Nerelle picks up speed along clear roads. Defeated patrols stay gone across room changes and saves until you rest at a beacon. Resting lets you hunt for more copper on a return visit.

![Pennants at the north road](docs/trail-s1.png) ![Carved entrances in Bellroot](docs/hall-d0.A.png)

Rest at a beacon with E to refill health and salve and set a checkpoint. To cross between Day and Echo, equip the Dusk Bell and press X at the beacon. Open the world map, select an active beacon and press E to travel. Q and C switch map layers. **Return to Beacon** in the pause menu also works inside a temple.

## Create and share a run

Select **New Seed**. Highlight **Seed** and press Enter. Type up to 24 letters, numbers or hyphens, or paste with Ctrl+V. Press Enter to confirm. **Random Seed** suggests a new code. Share the game version and your settings along with the seed.

| Option | Effect |
| --- | --- |
| Difficulty | Easy, Normal or Hard. Changes movement speed of enemies, boss health and incoming damage. |
| Shuffle Items | Randomizes tools, upgrades, shards and supplies. |
| Shuffle Keys | Changes the locations of both keys within each temple. Keys are permanent. |
| Shuffle Boss Rewards | Allows progression tools at boss altars. When disabled, the ten guardians each give one shard. |
| Shuffle Entrances | Rearranges the first ten temples and the caves within each layer. The final temple stays in Skyspire. |
| Random Starting Gear | Grants an extra tool and upgrade. Nerelle always starts with a sword and bow. |
| Shards Required | Sets the goal from 0 to 24 Dawn Shards. |
| Run Timer | Shows active gameplay time. Menus and dialogue pause the clock. The timer stops after the final boss. |

Open the pause menu to **Copy Seed**. **Write Spoiler Log** exports settings, entrances, locations and progression spheres to a text file and copies the path to the clipboard.

![A plate puzzle inside Bellroot](docs/d0.C.png) ![The Light Smith in the Mirror Foundry](docs/d9.I.png)

## The world

![Nerelle in motion](docs/nerelle.png) ![The broken deck of the Galleon](docs/d6.F.png)

Each of the 12 regions has a Day and an Echo map with different paths and residents' stories. The eleven temples contain 121 rooms, including eleven boss arenas. Each of the 24 caves has two rooms. The full campaign has 193 regions, temples and cave maps, plus fully enterable homes and workshops in Wickfield and Claymarket. There are 280 item checks, 17 regular enemy types and 12 Echo quests.

In room D, lower the bridge to reach the chest and open a return shaft to B or C. The gold pads show where to strike, run or shoot. The icon at the winch shows a second solution using a field tool. Sea-green diamonds mark the open shaft on the temple map.

![A bow crossing in Tide Maw](docs/bridge-2.png) ![A timed winch on the Galleon](docs/bridge-6.png)

Look for the return lift at the entrance. Clearing the third seal in G powers both ends. The lift connects A to G or H depending on the temple. A sea-green star marks each powered landing on the local map. J and K are side rooms. Their trials include lighting both braziers before the first goes dark and reaching the middle of a channel from each bank. A progression item may be waiting in either room.

| Temple | Challenge | Guardian |
| --- | --- | --- |
| Bellroot | Shoot the bells to toggle neighboring switches | Rootmother |
| Brass Mine | Blast stone caps to expose an ordered path | Brass Ram |
| Tide Maw | Grapple the ring or swim through the rip to open the sluice | Undertone |
| Night Loom | Raise the lens near both wisps before shooting the targets | Nightweaver |
| Suntrap | Cool the vents before pushing the stone | Drought Sun |
| Porcelain Keep | Carry a stone around a partition and strike linked plates | Chalk Warden |
| The Galleon | Catch the updraft to start a race across the deck | Whirlwing |
| Bone Choir | Ring bells in order | The Hollow |
| Winter Garden | Wake four buds with the flute before they close | Rime Giant |
| Mirror Foundry | Turn mirrors inward and split rays across sun discs | Light Smith |
| Last Beacon | Melt the ice before aligning the mirrors | Nameless Ferryman |

## Save files

The original slot filenames remain unchanged. Three local slots normally live in `%LOCALAPPDATA%\RandoQuest` on Windows or `~/.local/share/RandoQuest` on Linux. The game saves when you change rooms, claim rewards, clear trials or quit. A .bak file preserves the previous save. Saves include position, equipment, health, cleared rooms, terrain changes, beacons and elapsed time. Unfinished fights and puzzles restart when you leave a room or reload. Completed rooms and opened passages stay clear. Saving during a glide or grapple records the last safe takeoff position. Version 1.1 and later import version 1.0 check identifiers on load.

## Build from source

Install the .NET 8 SDK. Linux also requires the system SDL2 library. The Windows x64 SDL2 library is in the repository.

```sh
git clone https://github.com/Dolente1337/RandoQuest.git
cd RandoQuest
dotnet build -c Release
dotnet run -c Release
```

Build self-contained binaries with the following commands.

```sh
dotnet publish -c Release -r win-x64 --self-contained true -p:DebugType=None -o ../rq-win
dotnet publish -c Release -r linux-x64 --self-contained true -p:DebugType=None -o ../rq-linux
```

## Verification

Run the following commands from the project directory.

```sh
dotnet run -c Release -- --mechanics
dotnet run -c Release -- --test 1000
dotnet run -c Release -- --playthrough BEACON
dotnet run -c Release -- --playthrough DUSK shuffle
dotnet run -c Release -- --spoiler BEACON
dotnet run -c Release -- --smoke
dotnet run -c Release -- --pad-test
dotnet run -c Release -- --benchmark
```

The mechanics check exercises movement, attacks, cover, boss counters and the tool alternatives at every physical approach. The full test also checks saves, sound and a deliberately circular dependency. It plays three complete campaigns through game inputs and generates 1,000 seeds twice each. The backup test intentionally writes a broken save in a temporary directory. The smoke test checks the English title menu, setup, skippable opening and campaign data, runs SDL for 120 frames and writes `smoke.ppm`. For headless use, set both `SDL_VIDEODRIVER` and `SDL_AUDIODRIVER` to `dummy`. The spoiler command uses standard settings and writes `spoiler.txt`.

The controller test drives a virtual gamepad through SDL2, including both sticks, a binding conflict, menu navigation, a trigger combination and a roll. Use SDL 2.0.14 or newer for this test. The benchmark measures simulation and software drawing across all maps, excluding presentation and audio. Run `--gallery <folder>` to export the game screens and animation contact sheet as PPM files.

The test player uses the same controls as the player and knows the map and puzzle solutions. Automated runs do not establish human completion time. Campaign length and difficulty still need human playtesting.

## Technology and assets

The C# game runs at 60 simulation updates per second with a 432 × 270 pixel canvas. SDL2 handles windows, input, audio output and presentation. The renderer combines original indexed pixel sprites, 16 × 16 terrain tiles, bitmap lettering and procedural lighting. Nerelle's fins, crown, clothing and equipment animate independently. The original soundtrack has individual themes for all twelve regions, eleven dungeons and eleven bosses, plus Echo arrangements, cave music, an opening, a title theme and an ending. The score crossfades between scenes, adds percussion during fights and softens in menus. Content files define the story, maps, enemies, quests and equipment. See [Progression logic](docs/LOGIC.md) and [Dependencies and licenses](DEPENDENCIES.txt).
