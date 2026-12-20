# How RandoQuest generates and verifies a run

## A shared world model

Atlas builds a directed graph. A node represents an outdoor map in one world layer or a single indoor room. Each door specifies its destination, coordinates, type and access rule. A check has an identifier, a room, a position, a local rule and a separate field for its placed reward.

| Example | Meaning |
| --- | --- |
| `s5`, `e5` | Wickfield in Day and Echo |
| `c5.1` | Second room of Bumbleburrow |
| `d0.C` | First seal room of Bellroot |
| `d0.C/Seal` | Reward for clearing that room |
| `@d0.C` | Permanent room completion flag |
| `d10.I` | Final boss arena |

The overworld has four columns and three rows. Roads can require different tools in each layer. The Dusk Bell connects the two versions of each region. Fast travel only reaches activated beacons. Each outdoor site has a walking route to its approach. Reaching the far side can take several actions. Moving between rooms always requires a valid door or an unlocked fast travel destination.

## Requirements

A term specifies a name and a minimum count. The default count is one. All groups separated by plus signs must be satisfied. Within a group, alternatives are separated by a slash. The grammar has no nested parentheses.

| Expression | Meaning |
| --- | --- |
| `-` | Free passage |
| `fist` | Stone Gauntlets acquired |
| `hook/tide` | Grapple Chain or Tide Boots |
| `fire+wind/hook` | Ember Wand and either Wind Cloak or Grapple Chain |
| `key2:2` | Both local keys for Tide Maw |
| `@d2.I` | Undertone defeated |
| `boss:8` | At least eight regular guardians defeated |
| `shard:14` | At least fourteen Dawn Shards collected |

### Physical routes

Rule separates permanent conditions such as keys, quests and counts from traversal tools. Every traversal group resolves to a supported obstacle. An unknown combination fails during world construction. The solver checks whether the inventory offers at least one valid action per obstacle. Trial requirements come from the same table used to display the equipped tool in the puzzle room.

Passage builds an approach and a landing for each stage. The first obstacle faces the player. A later one remains behind it. For example, on a road marked `fire+wind/hook`, burn the brush and then glide or grapple. The generated terrain blocks walking around the hazard. The interaction radius of a protected site ends on its bank. Input, projectile impacts, blast events and landing checks change the terrain. Boots allow wading. Ringing the bell at a beacon is a separate action from resting.

The save stores completed spans by room and landing coordinates. Landing after a grapple or glide lowers a return bridge. A half-finished traversal resumes on its safe takeoff bank. Incomplete puzzles, carried rocks and brief combat effects reset on room entry.

The starting weapons have no ammunition limit. The first guardian ward calls for the local technique, such as a bow shot in Bellroot or a bomb in Brass Mine. For the second ward the guardian fires a volley with a gap. Evade it, then strike the gold side or use the guardian's weakness. Shops charge five copper. Cleared outdoor posts persist by room and spawn index. Resting at a beacon resets patrols for subsequent visits so copper remains renewable. The solver assumes the player can earn the price. It does not simulate the current wallet, incoming damage or the number of attempts.

## Generation

1. Read the content tables and construct the map graph. Hash the UTF-8 seed bytes with FNV-1a, then use SplitMix64 for deterministic draws and Fisher–Yates for shuffles. Separate streams control the temple entrances, caves, starting equipment, keys and loot.
2. When entrance shuffle is enabled, permute the first ten temples. Permute the caves separately within Day and Echo. Each exit leads back to the actual entrance. The Last Beacon stays in Skyspire.
3. Place two permanent keys in each temple. The first is in A, B or C. The second is at a different check in A through E. Fixed keys use B and E. With fixed boss rewards, reserve ten of the 24 shards for the guardians.
4. Remove any starting tool from the progression pool. Shuffle the remaining tools and three Celestial Keys. Before each placement, recompute reachability using only starting gear and rewards already placed. Pick an empty reachable location, favoring newly available locations and accessible boss rewards.
5. Distribute the remaining shards outside the final temple. Fill remaining checks with upgrades, healing items and copper. With item shuffle off, the loot stream uses a fixed seed. Other options can still change the eligible locations. Turn off all shuffles and random starting gear for identical placements across seeds.
6. Verify the completed world from the starting inventory with no claimed locations. Accept only if the final boss, every room and every check are reachable. If edits to the data break that guarantee, the generator reports the failing seed and any missing rooms.

Use the same normalized seed, settings, game version and data files to reproduce a run. Region terrain and puzzle layouts are stable across seeds. Content edits can change placements. Keep the matching game version when loading a save from a modified campaign.

## Progression spheres

A breadth-first search from Wickfield follows each door whose conditions and traversal actions are possible with the current inventory. For each reachable room, collect all new room events and eligible unclaimed rewards in two lists. Evaluate the entire sphere using the inventory at its start. Apply the events and rewards only after the search finishes. A key found in one sphere can first open a door in the next sphere.

The search stops when a pass discovers nothing. Each successful pass consumes at least one previously unprocessed event or check. The spoiler log gives a possible order. Players can collect items in a different order or skip optional finds. The hint system reruns the analysis with the player's actual inventory, completed rooms and claimed checks.

## Temples and the final gate

Room diagrams define orthogonal neighbors. Each temple has its own layout, enemy group, accent color, memory, boss and selection of trials.

| Room | Role |
| --- | --- |
| A | Entrance and return route |
| B, E | Combat encounters with local rewards |
| C | First seal |
| D | Bridge, chest and return shaft beyond the first key |
| F | Second seal with the temple's equipment requirement |
| G | Third seal, requiring two keys, C, F and the main equipment requirement |
| H | Combat encounter beyond the third seal |
| I | Guardian after H |
| J, K | Secret rooms with tool requirements and extra puzzles |

Every D room has a switch, race or archery solution using starting equipment. Its alternate field tool is optional. Solving either route sets the D flag, lowers the bridge and opens a two-way shaft to B or C. Both ends check the same flag, so entering from the far end cannot skip the first key. If a previous save already claimed the D chest, entering D restores the crossing. An old position on an unpowered island moves to the safe bank.

The J and K trials use starting gear or the same field tool as their approach. A twin current accepts its designated crossing technique from both sides in either order. The check becomes available after both crossings. Reloading a solved channel restores both walkways.

The third seal powers two lift doors. Both require the persistent G flag. Their endpoints are A and either G or H. H already requires the G flag, so the lift can shorten a return trip without providing a route around either key. The item generator still iterates stable check IDs in Atlas order. Drawing a different floor plan consumes no item or entrance random numbers.

The third seal and guardian share the temple equipment rule. Tide Maw accepts either hook or boots. A player with only the hook needs to cross to the ring, while boots permit swimming through the sluice. In the Galleon, glide to the east landing to arm the race. The first plate starts the clock. In the final mirror room, fire must melt the ice before the prism can finish the alignment. Chamber state resets on a new entry until the room flag is set.

The final gate requires ten guardians, three Celestial Keys, the selected number of shards, the Ember Wand, Echo Lens, Sun Prism and Wick Lantern. The last temple has two more local keys and its own guardian. Defeating the final boss freezes the timer. Continue from the same slot to explore after the ending.

## What the tests cover

* **Seeds** creates two separate worlds per test seed and compares complete spoiler logs. Half of the first thousand use shuffled entrances. The cases include all three difficulty settings and all 25 shard counts.
* **Paths** flood-fills the collision grid. It checks safe access to approaches, doors, props, puzzle targets and spawn positions, and rejects a walking bypass to a protected landing.
* **Chambers** checks the 22 side vault requirements, both bank orders in the Mirror Foundry channel, all 11 alternate bridges and their return shafts, all 11 pairs of lifts before and after the power flag, compares floor plans within each temple, checks arena clearance and exercises both sluice solutions and the wind landing.
* **Controls** checks the shared roll and interaction mapping, legacy profiles, pointer selection, conflicting assignments, a controller swap, remapped navigation, graphics settings, quick slots, reset and recovery from an unreadable configuration.
* **Portraits** checks that the renderer selects and varies all 13 poses, including the chain pull and defeat sequence.
* **Mechanics** checks corner sliding, aim, attack timing, roll immunity, stagger, cover, pursuit, guardian counters and all 222 tool alternatives on the 183 physical approaches of the standard atlas. Each isolated test supplies the tool under test and clears preceding stages. The pilot exercises combined routes in real campaigns.
* **Treasure** checks each item silhouette, the timing of the lid and reward sounds, focus loss, loading a save from the opening sequence and preventing repeat claims. REEF-16 puts Tide Boots in the first guardian chest with standard settings.
* **Travel** checks the landing geometry of all 520 directed entries with a full inventory and exercises door, road, lift and shaft transitions under repeated input.
* **Integration** checks duplicate rewards, alternative routes, combat, movement, terrain, checkpoints, backup recovery, legacy save migration, music and effects. A negative test hides the only bell in Echo and verifies that the solver rejects this circular dependency.
* **Pilot** uses movement, aiming, attacks, active tools and interaction inputs. It reads map and puzzle data to plan actions. It cannot grant items, change health or set completion flags. Three full runs including the final save are part of the main suite. GitHub Actions also plays two entrance-shuffled runs with early boss fights.
* **SDL** starts each published executable on its target platform in GitHub Actions. Virtual drivers allow the tests to check the audio device, rendered output and 120 frames without a physical display. Controller ergonomics, sound quality and human difficulty need separate playtesting.

## Editing the campaign

The Content tables use UTF-8 and pipe separators. Each header describes the field order. Keep identifiers stable and preserve row order for tables referenced by number.

| File | Content |
| --- | --- |
| regions.txt, sites.txt, landforms.txt, patrols.txt | Biomes, palettes, dialogue, landmarks, terrain shapes and encounter posts |
| trails.txt | Two trail junctions and local ground cover per region |
| chambers.txt | Ordered A through K floor plan references, lift destination, obstacle material, palette and entrance clue |
| causeways.txt | D room banks, winch mechanics, optional tool and return shaft endpoints |
| secrets.txt | J and K trials in temple order |
| blueprints.txt | Named indoor tile brushes with inclusive bounds in tile coordinates |
| relics.txt | One 15 × 15 indexed sprite per catalog item. Chamber keys share the key sprite. |
| nerelle.txt, cast.txt, tiles.txt | Original pixel art layers. A slash separates rows and a dot means transparent. |
| roads.txt | Traversal requirements in Day and Echo |
| dungeons.txt | Entrances, room layouts, seal mechanics, memories and enemies |
| promises.txt | Echo quest conditions and clues |
| items.txt, foes.txt | Names, categories, colors, combat values and weaknesses |
| music.txt | Cue IDs, tempos, meters, modes, instruments and three melodic phrases per score |

Room plans use a 27 × 15 tile canvas. Undrawn space stays solid. Draw floor, water, pits, bridges and pillars in order. Chamber construction connects the graph's door coordinates to the floor, then the passage builder reserves interactive approaches. Boss arenas expand to 33–37 by 19–21 tiles and use their actual center for entrances, spawns and attack patterns. Collision probes, pathfinding and sprite placement read the resulting terrain. The temple map displays graph connections and marks powered lifts and return shafts.

New kinds of tools, enemy behavior and puzzle mechanics require corresponding C# code. When adding rooms or checks, update the expected totals in Tests and run the entire suite.
