# Data: randomizer

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## EscapeEnd

An end of the escape (escape times): a room, and an exit of it or the ship.

| Value | Written as | What it is |
| --- | --- | --- |
| `room` | text | The room's name, as a map names it (scene of). |
| `exit` | text | The exit's name, or ship end. |

## EscapeRoom

A room's timings of the escape (escape times).

| Value | Written as | What it is |
| --- | --- | --- |
| `room` | text | The room's name, as a map names it (scene of). |
| `ways` | a list, each a [EscapeWay](#escapeway) | Its timings, from a door of it to another. |

## EscapeTimes

The escape's timings of a world of MAP, beside the settings (escape file): Map Rando's, written in this game's rooms and exits, each room named as the maps name theirs (scene of). A world's escape is timed as Map Rando times it: the shortest way, by the rooms' timings and the world's doors, from Mother Brain's room's left door to the ship, each timing scaled by the settings' multiplier but for its share that is not, rounded up to five seconds (to a second where the multiplier is under 1.1), and no more than 5995 seconds.

| Value | Written as | What it is |
| --- | --- | --- |
| `start` | a [EscapeEnd](#escapeend) | Where the escape begins: Mother Brain's room's left door. |
| `ship` | a [EscapeEnd](#escapeend) | Where it ends: the ship, in the Landing Site. |
| `rooms` | a list, each a [EscapeRoom](#escaperoom) | Each room's timings. |

## EscapeWay

One timing of a room of the escape (escape times): from a door of it to another.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | text | The exit it starts at, or ship end. |
| `to` | text | The exit it ends at, or ship end. |
| `seconds` | a number | Its time, in seconds of play. |
| `unscaled` | a number | The share of its time the escape's multiplier does not scale. |
| `requires` | a list, each text | Map Rando's conditions it holds only under; none for always. |

## ItemPlacement

How a randomized world's items are placed (item filler): Map Rando's item progression settings, each item by its type's data file.

| Value | Written as | What it is |
| --- | --- | --- |
| `rate` | a number | How many times over their even share of the places the items not placed before are placed at each step: Map Rando's progression rate, Uniform 1 and Fast 2. |
| `early` | a list, each text | The items likelier to come early among those placed to open more of the world. |
| `late` | a list, each text | The items likelier to come late among them. |
| `last` | text | The item placed to open more only when there is no other. |
| `early_fillers` | a list, each text | The items one of which is placed as soon as there is room, whether or not it opens anything. |
| `fillers` | a list, each text | The items placed for nothing but to fill a place, with last and early fillers; any other fills one only where none of these is left. |
| `in_order` | a list, each text | Two items of which the first comes before the second. |
| `traded` | a list, each text | Two items that trade places in the order half the time, at each step anew. |
| `ammunition_counted` | a number | The share of the ammunition found that the logic counts on (holdings). |

## Logic

The randomizer's logic: every room of the world as nodes (its doors, its items, places between) and the ways from one to another, each with what it requires; what leaving by each door requires with its room's own cap, and what opens a cap of each colour; the flags reaching a node gives; where play begins and what finishes the game. It is read from logic file, made from sm-json-data, and names only this game's rooms, exits and items.

## MapPool

The maps MAP draws from, beside the settings (maps file): made ahead of time by the map maker (`tools/map-maker`), as Map Rando makes its own, and given by the Randomizer mod. Each puts every room of the world on the map of an area, any area, and says where every exit leads; a door it joins to none leads nowhere, and the room walls it up.

| Value | Written as | What it is |
| --- | --- | --- |
| `shapes` | an object, each name with text | The cells of the map each room takes on these maps that takes others than its scene gives it, by the room's name (name of): its rows from its top-left screen, parted by "/", each cell taken a "#" and each not a ".". Map Rando's rooms take their own screens; on the cartridge's maps some are given a passage or an elevator's shaft besides, or share a cell. A pool laid with the rooms' own cells gives none. |
| `maps` | a list, each a [PoolMap](#poolmap) | The maps. |

## PoolMap

One map of the pool (map pool). Its rooms are named short, by their files' paths within rooms folder without scene ending (`crateria/landing_site`), so that the pool the mod carries is the smaller.

| Value | Written as | What it is |
| --- | --- | --- |
| `places` | an object, each name with text | Where every room lies, each as the game's `RoomPlace.Written` writes it, by the room's name. |
| `leads` | an object, each name with text | Where every exit that leads anywhere leads, each written as its room's name and the exit's, parted by "\|"; an exit it does not name leads nowhere. |

## RandomizerSettings

The randomizer's settings, the data file file laid over the game by the Randomizer mod. The game's own assets hold none, so the randomizer is there only while a mod gives it: the file is the feature's switch, and its values are what a new file is randomized by.

| Value | Written as | What it is |
| --- | --- | --- |
| `items` | true or false | Whether the page of features begins with items randomized. |
| `areas` | true or false | Whether the page of features begins with the doors between areas shuffled; not with map (rooms at first). |
| `map` | true or false | Whether the page of features begins with the rooms laid out on a map drawn from the pool; not with areas. |
| `kept_areas` | a list, each text | The areas whose doors the shuffle of doors between areas keeps as they are, by the names rooms give them. |
| `difficulty` | a whole number | The difficulty a new file is randomized at: as the file gives it, the one the page of features begins on. |
| `difficulties` | an object, each name with a [RandomizerSkill](#randomizerskill) | What each difficulty counts on of the player, every one of them given. |
| `doors` | an object, each name with a whole number | How many pairs of doors a world of MAP is dealt of each colour, by its name: red, green and yellow (deal). |
| `placement` | a [ItemPlacement](#itemplacement) | How the items are placed. |
| `starting` | an object, each name with a whole number | The capacity of each amount the player begins with, by the amount's name. |
| `attempts` | a whole number | The most layouts tried while the doors are shuffled, before the randomizer says it could make none. |
| `seconds` | a number | The most processor time the randomizer takes, in seconds, before it says it could make no game. |

## RandomizerSkill

What a difficulty counts on of the player (difficulties), from one of Map Rando's skill presets.

| Value | Written as | What it is |
| --- | --- | --- |
| `techniques` | a list, each text | The techniques the logic counts on the player knowing, by sm-json-data's names. |
| `notables` | a list, each text | The named strats of rooms the logic counts on the player doing, each "Room\|Strat". |
| `runway` | a whole number | The fewest tiles of runway the logic counts on the speed booster charging on. |
| `heated_runway` | a whole number | The same in a heated room, in neither suit. |
| `ball_runway` | a whole number | The fewest tiles of runway the logic counts on rolling at full speed after. |
| `charge_spared` | a whole number | How many of the updates a shinespark's charge lasts the logic spares the player. |
| `energy_share` | a number | How many times over the energy that heat, lava, acid and the like take of a player who loses no time the logic counts on. |
| `phantoon` | a number | How good the logic counts on the player being at the fight with each boss, from 0 to 1 (boss fights). |
| `draygon` | a number | How good the logic counts on the player being at the fight with each boss, from 0 to 1 (boss fights). |
| `ridley` | a number | How good the logic counts on the player being at the fight with each boss, from 0 to 1 (boss fights). |
| `botwoon` | a number | How good the logic counts on the player being at the fight with each boss, from 0 to 1 (boss fights). |
| `mother_brain` | a number | How good the logic counts on the player being at the fight with each boss, from 0 to 1 (boss fights). |
| `escape_timer_multiplier` | a number | How many times over Map Rando's timings a world of MAP gives the player to escape in, but for the share of each timing it does not scale (escape times). |
