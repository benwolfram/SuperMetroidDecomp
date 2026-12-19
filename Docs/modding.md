# Making mods

**English** · [Español](modding.es.md)

A mod is a folder of files that the game lays over its own assets. It can change the game's pictures, music, sounds,
words and filters, and the values its play is made of; and it can add enemies, items, rooms, rules and code, which
[Adding to the game](modding-new-things.md) tells of. This guide is for making and publishing mods. For finding,
installing and switching them, see [Mods](mods.md).

## Start from the game's assets

The game's assets are every file it reads. They are made from your ROM the first time the game starts, and kept in a
folder named `assets`: beside the game's executable on Windows and Linux, and in the game's own folder of the device's
storage on Android. They are plain JSON, PNG and OGG, made to be read and changed.

A mod gives files at the same paths as the assets. To find what to change, find the file in `assets` that holds it.
The formats of the data files are described in [the asset formats](../godot/engine/content/asset-formats.md).

## How a mod's files are laid over the game's

- **A file** (a picture, a sound, a piece of music) is read whole from the first mod that has it.
- **A data file** (`.json`) is read value by value. Give only the values you change: each value comes from the first
  mod whose copy of the file gives it, and a value no mod gives comes from the game's own. An object is laid key by key
  however deep it lies, so a mod changes one value inside it and leaves the rest.
- **A list** (`[...]`) is taken whole from the first mod that gives it. Where a file names its things, as
  `samus/samus.json` names its `mediums` and a weapon names its `variants`, they are an object, so a mod changes one
  by its name.
- **`null`** is a value: a mod that gives `null` for a key gives `null`, and the mods below it and the game's own are
  not asked for it. In a room, it takes the thing of that name away.

To change how high Samus jumps in water, for one, a mod's `samus/samus.json` gives just that value:

```json
{ "mediums": { "water": { "jump_speed": 5.5 } } }
```

A mod higher on the player's INSTALLED list wins over the mods below it.

### Pictures

The game asks for a picture by its name, a path such as `samus/body/running_aim_diagonal_down_left_pose_run_0.png`. The
assets store each picture once, in `pictures/<xx>/<id>.png`, and `pictures.json` lists every name with the id of the
file that shows it, how it is turned from it (`turn`: 1 flipped left for right, 2 upside down, 4 its axes swapped), and
its size in the game's pixels. A mod changes pictures either way:

- **By name:** a PNG at a picture's name path is shown for that name, as it is.
- **By what it shows:** a mod's `pictures.json` gives the names it changes, laid over the game's as any data file's
  values are, and the stored files it names, at `pictures/<xx>/<id>.png` in the mod. A name the mod gives a new `id`
  shows the mod's file, turned as its `turn` says. One drawing then serves every name that shows it, its mirror images
  and turns among them.
- **From parts:** a name in a mod's `pictures.json` may give `parts` in place of an `id`: pictures stored in files, each
  with where its corner lies (`x`, `y`), an optional `turn`, and, for a piece of the picture and not all of it, `from`, the
  piece's left, top, width and height in it. They are drawn in order, each over those before, within the
  name's `size`. A mod draws a picture the game does not hold so from the game's own.
  The highest mod that gives a name an `id` or `parts` says which it has.

## A mod's folder

```
my-mod/
├── mod.json
├── samus/
│   └── samus.json
├── previews/
│   ├── 1.png
│   └── 2.png
└── options/
    └── floaty/
        └── samus/
            └── samus.json
```

- `mod.json`: the mod's manifest, below. A mod published in a repository has none of its own: the repository's
  `mods.json` describes it.
- Everything else lies at an asset's path, but for the previews, which lie wherever the manifest names them, and
  `options/`, which holds each option's files.

## The manifest

```json
{
  "id": "my-mod",
  "name": "My Mod",
  "version": "1.0.0",
  "author": "Me",
  "description": "Samus jumps higher in water, and floats as on the moon if you want.",
  "game_versions": "[1.5.0, 1.6.0)",
  "source": "me/my-mods",
  "tags": ["physics", "water"],
  "previews": ["previews/1.png", "previews/2.png"],
  "options": [
    { "id": "floaty", "name": "Floaty", "description": "Samus falls slower.", "on": false }
  ]
}
```

| Key | | What it is |
| --- | --- | --- |
| `id` | required | What the mod is known by: lower-case letters, figures, `-` and `_`, beginning with a letter or figure. A mod installed under an id already installed takes its place. |
| `name` | required | Its name, as the MODS page shows it. |
| `version` | required | Its version, written as NuGet writes one: `1.0.0`, `1.2.0-test.1`. |
| `author` | | Who made it. |
| `description` | | What it does. |
| `game_versions` | required | The [game versions](#game-versions) it is made for. |
| `source` | | The GitHub repository, `owner/repository`, whose `Mods` folder holds it, so that **UPDATE** finds newer versions there. The game writes it for a mod installed from a repository. |
| `tags` | | Words it is found by. |
| `previews` | | Its preview pictures. |
| `options` | | Its [options](#options). |
| `requires` | | The mods it needs switched on, each by its id with the versions that serve: `{ "base-mod": "1.2.0" }`, a range as `game_versions` is. From game version 2.1.0. |
| `conflicts` | | The mods it cannot be beside, by their ids: `["other-mod"]`. From 2.1.0. |
| `api` | | For a mod with [code](modding-new-things.md#code): the version of what the game offers it that the code is written for, `1`. |

## Descriptions, tags and previews

- **Description.** A mod's **DETAILS** show the whole of its description, after its version, maker and tags, a page at
  a time.
- **Tags.** A mod's **DETAILS** list its tags, **SEARCH** finds a mod by them, and SEARCH's **TAG** finds the mods with
  one of them. Give each tag once; case does not count.
- **Previews.** PNG pictures in the mod, by their paths in it, which **PREVIEWS** shows one at a time over the whole
  screen, in the order given. It is shown as it is or
  enlarged the most whole number of times that fits: a 128 by 112 picture is shown twice as large. A screenshot of the
  game at its own size is 256 by 224. One larger than that is not shrunk: its middle is shown. On BROWSE a mod's
  previews are downloaded when **PREVIEWS** is chosen, so a player sees them before installing it.

## Options

Options are parts of a mod the player switches on and off on their own, on the mod's page. Each option's files lie in
the mod's folder `options/<id>/`, laid out as the mod's own files are, and are laid over the game only while the mod
and the option are both on.

```json
"options": [
  { "id": "heavy", "name": "Heavy", "description": "Samus falls harder.", "on": false },
  { "id": "floaty", "name": "Floaty", "description": "Samus jumps higher.", "on": true }
]
```

- **id**: lower-case letters, figures, `-` and `_`, beginning with a letter or figure; it names the option's folder.
- **name**, **description** (optional): as the mod's page shows them. The description is shown while the cursor is on
  the option, in two lines at most.
- **on**: whether the option is on when the mod is installed, until the player switches it.

An option with no folder is not offered. The options that are on are laid over the
mod's own files, and an option higher in the list over those below it where both give a value. The player's choices
are kept when the mod is updated, for the options it still has.

## TAS SYNC

With **TAS SYNC** on, play is held to the original game's, frame for frame, and whatever may change play is set aside.
A mod's own files, and each of its options, are judged apart. A part is only look or sound, and stays on under TAS
SYNC, when every file in it is one of these (code, `.luau`, never is, but a control scheme's):

- pictures (`.png`);
- sounds and music (`.ogg`), and music tracks (`.pcm`, `.wav`);
- a sound's list of layers (`.layers.json`);
- languages (`languages/`);
- filters (`filters/`);
- Samus's colours (`samus/colours.json`);
- the pictures' names (`pictures.json`);
- control schemes (`controls/`), though TAS SYNC plays by CLASSIC.

A mod with any other part shows CHANGES PLAY among its details. To let players keep a mod's looks
under TAS SYNC, put what changes play in an option.

## Game versions

`game_versions` is a range of versions as NuGet writes one:

| Range | Game versions |
| --- | --- |
| `1.5.0` | 1.5.0 and every later one |
| `[1.5.0, 2.0.0)` | from 1.5.0, up to but not 2.0.0 |
| `[1.5.0, 2.0.0]` | from 1.5.0 to 2.0.0 |
| `(, 2.0.0]` | up to 2.0.0 |
| `[1.5.0]` | 1.5.0 alone |

A square bracket takes its end in, and a round one leaves it out. A test version comes before its release, so
`1.5.0-test.3` is before `1.5.0`: write `1.5.0-test` to take in 1.5.0's test versions too. A game you built yourself
has no version, and takes every mod.

## Trying it out

Zip the mod's folder, `mod.json` at the top of the zip or at the top of its one folder, and **IMPORT** it on the MODS
page. Import it again after a change: a mod of the same id takes the place of the one installed, keeping its place in the
order, whether it is on, and how its options are switched. If it cannot be installed, the page says why, and what was
installed stays as it was. To try small changes without importing again, see
[When something is wrong](modding-new-things.md#when-something-is-wrong).

## Publishing it in a repository

Any GitHub repository holds its mods as the game's own does, in a folder `Mods` at its top. Players add it on BROWSE's
**REPOSITORIES** as `owner/repository`.

```
Mods/
├── mods.json
└── my-mod/
    ├── 1.0.0/
    │   ├── samus/
    │   │   └── samus.json
    │   └── previews/
    │       └── 1.png
    └── 1.1.0/
        └── ...
```

`Mods/mods.json`, the repository's version manifest, names each mod by its id, with each version of it and the game
versions it is made for. A version's files are in `Mods/<id>/Release/<version>/`. Whatever else is kept in `Mods/<id>/`, beside
`Release`, such as the mod's tools and tests, is never downloaded.

```json
{
  "mods": {
    "my-mod": {
      "name": "My Mod",
      "author": "Me",
      "description": "Samus jumps higher in water.",
      "versions": {
        "1.0.0": "[1.5.0, 1.6.0)",
        "1.1.0": "1.6.0"
      },
      "tags": ["physics", "water"],
      "previews": ["previews/1.png"],
      "options": []
    }
  }
}
```

The keys are the manifest's, but for `versions`, which takes the place of `version` and `game_versions`. `requires`, `conflicts`
and `api` are not given here, where a game older than 2.1.0 would refuse them, but in a file `needs.json` at the top of each
version's folder that has any: `{ "api": 1, "requires": { "base-mod": "1.2.0" } }`. `previews`
are paths in each version's folder. The game writes an installed mod's `mod.json` from this entry, with `source` the
repository.

The game reads the repository at its newest commit. The project's own repository is read on the branch the player's game
was released from: a release on its release branch (`release/vX.Y.0` for every X.Y.Z), an unstable build on main. A version's folder holds no `mod.json`, no submodules and no files kept by Git LFS. **BROWSE** offers each mod at its
newest version made for the player's game, and **UPDATE** installs a newer one.

## Sharing it as a file

To share a mod as a file, zip its folder as for [trying it out](#trying-it-out). Give it a `source` to let **UPDATE**
find newer versions in your repository.

## Kinds of mods

- [Custom music (MSU-1 packs)](custom-music.md): **IMPORT** an MSU-1 pack as it is, or make a mod of tracks named for the
  pieces they replace.
- [RetroArch shader filters](retroarch-shaders.md)
- [Samus sprite sets](samus-sprites.md): **IMPORT** a SpriteSomething sheet, which the game makes into a mod, or make a
  mod of her pictures and colours yourself.
- Languages: a file in `languages/`, named for the language, holding every name of the English file, among them
  `language`, the language's own name, and `language_flag`, its country's flag in Unicode (`"🇧🇷"`), which the
  LANGUAGE option shows beside it.
- Physics: a mod's `samus/samus.json` gives the values of how Samus moves that it changes, and its `decisions.json` switches on
  any of [the rules](modding-new-things.md#decisions-rules-of-play) the game has that the original does not. (Before game version
  2.1.0 the rules were `rules` in `samus/samus.json`.)
- New enemies, items, rooms, rules, bosses and ways to play: [Adding to the game](modding-new-things.md).
- Weapons: a mod's `samus/weapons/<weapon>.json` gives the values of a weapon it changes, its waits between shots among
  them. A weapon's forms with each set of equipment, its `variants`, are named by their beams (`wave_ice`,
  `spazer_plasma`, `hyper`), so a mod changes one by its name.
- The randomizer: the project's own Randomizer mod is a way to play written in Luau (`modes/randomizer.json`, its code in
  `randomizer/`), and its files are its own, which its code reads as the mods switched on lay them, so a mod laid over it
  changes them. Its `randomizer/randomizer.json` gives what new files are randomized by: which features the page begins with (`items`, `areas`,
  `map`) and on which difficulty (`difficulty`: `easy`, `medium` or `hard`), the areas whose doors stay as they are
  (`kept_areas`), what each of the three difficulties counts on (`difficulties`, all three given: the techniques and named
  strats, `techniques` and `notables`, the shortest runway to charge the speed booster on, `runway`, in a heated room,
  `heated_runway`, and to roll at full speed after, `ball_runway`, how many updates of a shinespark's charge it spares the
  player, `charge_spared`, how many times over the energy that heat, lava and acid take of one who loses no time it counts
  on, `energy_share`, how good it counts on the player being at the fight with each boss, from 0 to 1, `phantoon`,
  `draygon`, `ridley`, `botwoon` and `mother_brain`, and how many times over Map Rando's
  timings a world of MAP gives the player to escape in, `escape_timer_multiplier`), the capacities a player begins with
  (`starting`), how many pairs of doors a world of MAP is dealt of each colour (`doors`: `red`, `green`, `yellow`), how the items are placed (`placement`, each item by its data file: how
  many times over their even share those not placed before are placed at each step, `rate`; which come likelier `early` and
  `late`, and the one that comes `last`; which fill a place that opens nothing, `fillers`, and one of which is placed as soon
  as there is room, `early_fillers`; two that come in that order, `in_order`, and two that trade places at random, `traded`;
  and the share of the ammunition found that the logic counts on, `ammunition_counted`), and how many layouts and seconds of processor time it may take (`attempts`, `seconds`). Its logic is
  `randomizer/logic.json` beside it, the maps MAP draws from `randomizer/maps.json` (every room, area and exit the maps
  name, once, `rooms`, `areas` and `exits`, a room named by its file's path within `rooms/` without `.room`, as
  `crateria/landing_site`, and an exit as `room|exit`; each map one line of `maps`, which numbers those from 0: every
  room's place in the order of `rooms`, as `area,column,row` parted by `/`, then `;`, then where every exit leads in the
  order of `exits`, as the number of the exit it leads to parted by `/`, empty where it leads nowhere and is walled up;
  beside the maps, `shapes`, the cells a room takes on them where they are not its own, as rows of `#` and `.` parted by
  `/`), and the escape's timings a world of MAP is timed
  by, `randomizer/escape.json` (where it begins, `start`, and ends, `ship`, each a `room`, named as the maps name rooms, and an `exit`, and each room's
  `ways` from one exit to another, `from` and `to`, in `seconds`, the share the multiplier does not scale, `unscaled`,
  and Map Rando's conditions it holds under, `requires`). The map maker beside the mod (`Mods/randomizer/Tools/MapMaker`)
  makes the maps, and owns how they are written.

## Examples

The game's own repository's [`Mods`](../Mods) folder holds three:

- **Example** does each thing a mod can do, to be read and copied from: in **New Things**, a room past the Landing Site with a new
  enemy and a new item in it, all data; in **Rules**, decisions and a rule, all data; in **Code**, a boss in an arena, with its
  shots, a lift that carries Samus, an ending, a way to play and a page of hints. Its version 1.0.0 changes one word.
- **Super Metroid Redux** is made of options, its **Physics**, its **Heavy Physics** (laid over the physics where both
  are on), its **Classic Booster** (laid over the physics too: Redux's optional patch that gives the Speed Booster back
  the cartridge's, its `boost_stage_step` 1 and the rules `boost_outlasts_spin_turn` and `spark_costs_nothing` off), its
  **Weapon Cooldown**, its **Weapon Tuning**, its **One-Shot Doors**, its **Coloured Samus**, its **X-ray Scope**, its **Gunship Landing**, its
  **Door Speed**, its **Message Boxes**, its **Equipment Page**, its **Clear Time**, its **Item
  Sounds**, its **Fireflea X-ray**, its **Power Bomb Reveal**, its **Missile Station**, its **Save Refill**, its **Skip
  Ceres**, its **Tourian Doors**, its **Enemy Drops**, its **Quicksand**, its **Spazer + Plasma** and its **Reserve
  Tanks**, each a folder of data files that give only the values Redux changes. One-Shot Doors gives each red door cap's
  `health` as 1 (`objects/door_cap_red_<side>.json`), so one missile opens it. Weapon Tuning gives her bomb spread's
  fuses and throws, and, from game version 2.1.0, the beam's `charge_updates` and her `charge_pulse_updates`
  as 44, each beam variant's own `speed` and `diagonal_speed` (`samus/weapons/beam.json`) and the ice special attack's
  circle, `ice_special_attack_circle_radius` 96 and `ice_special_attack_circle_hold_updates` 1 (`samus/samus.json`).
  X-ray Scope gives her `xray_widest_half_width` as 26, so the cone opens to 26 256ths of a turn each side, and her
  `xray_widening_step` as 27, so it is fully open the first update it widens; and, from game version 2.1.0,
  her `xray_swing_step`, how far the cone swings each update, as 2 (`samus/samus.json`). Gunship Landing gives, from
  game version 2.1.0, the gunship's `descent_slows_above` (`objects/gunship.json`), how many pixels above
  where it rests the ship coming down to land slows from 4.5 pixels an update to 2.5, as 373 in place of the cartridge's
  351; older versions of the mod carry the option empty. Door Speed, from game version 2.1.0, gives the pace of every
  door's passage (`rooms/door_passage.json`): its `scroll_step` 8 pixels an update for the cartridge's 4, so the scroll
  takes half the updates and carries Samus twice as far each, and its `fade_parts` 6 for the cartridge's 12, so each
  fade takes nine updates for fifteen. VARIA's fast doors double only the cartridge's own scroll, so with both the
  scroll is Door Speed's. It also gives each door cap's looks Redux's pace (`objects/door_cap_<colour>_<side>.json`,
  Redux's InstructionLists.asm): a cap opens in three updates, one for each of its ajar, half-open and nearly open
  pictures, where the cartridge's shows each for four (grey, and yellow facing left) or six. Closing behind her, a grey,
  green or yellow cap shows its cleared doorway for eight updates in place of two and each picture after it for one in
  place of two, but the yellow cap facing right its cleared doorway for one, so it closes unheard, its sound asked for
  while the room still fades in; a blue cap, one back as blue once opened, and a red cap facing left, right or down show
  their cleared doorway for eight and close at the cartridge's pace, a red one facing left or right to the gunship
  hatch's sound (`sound:` on its step); the red cap facing up closes as the cartridge's. Older versions of the mod carry
  the option's door caps, their red caps closing with the door's own sound, and no passage. Message Boxes, from game
  version 2.1.0, gives every item's `message_hold_updates` (`items/<item>.json`), how many updates its
  message holds before a press closes it, as 32 for the cartridge's 360 ($85:8491); a station's messages keep their own.
  Older versions of the mod carry the option empty. Equipment Page, from game version 2.1.0, lays two
  `panels` on the equipment page (`pause/pause.json`): the share of the world's item places whose items she has found, as
  `045.0%`, in a box headed ITEMS above the supply box, and the time she has played, as `01:23:45`, in a box headed TIME
  above the suit box. Their words write the game's figures (`languages/`, `{items_found_percent}%`), and their boxes are
  pieces of the page's own (`pictures.json` `parts`). To make room, the page's `base` is drawn from pieces of the
  cartridge's with the right side a row lower, and that side's `controls` and their `selector` places are a row lower with
  it. It also answers the decision `suit_search_reaches_last` yes (`decisions.json`), so a search down the suits
  for something she has, moving right from the beams or her reserves or down the column, goes on past a Spring Ball she
  has not got to the Screw Attack, where the cartridge's gives up one place short and goes to the boots or stays put
  ($82:B4C4, `CPX #$000A` for Redux's `#$000C`). Older versions of the mod carry the option empty. Clear Time, from game
  version 2.1.0, has the ending's clear time show the seconds of play after the minutes
  (`cinematics/ending.json`): its `clear_time_figures` say the `words` `ending_time_to_the_second`, hours, minutes and
  seconds, and `put_up` each number's two figures together in the cartridge's five steps (2, 1, 2, 1, 2), and the words and the figures set farther left to make
  room, `result_texts`' `ending_clear_time` at `x` 48 for the cartridge's 64 and `clear_time_figures` at `x` 144 for
  152. Older versions of the mod carry the option empty. Item Sounds, from game version 2.1.0, gives each
  expansion tank (`items/<item>.json`: the Energy Tank, the Reserve Tank and the Missile, Super Missile and Power Bomb
  tanks) the `sound` `samus_charged_plasma` and an empty `fanfare`, so the room's music plays on, but gives the Missile,
  Super Missile and Power Bomb tanks' `in_shell`, how one in a Chozo ball is heard, the cartridge's empty `sound` and
  its `fanfare` `item_fanfare` back, as Redux leaves those three alone; and message boxes (`messages/box.json`) a
  `silences_sounds` of false, so a box leaves the sounds playing, and a `fanfare_silences_sounds` of true, so the sounds
  still stop for a fanfare. Older versions of the mod carry the option empty. Fireflea X-ray gives, from game version
  2.1.0, two decisions a yes (`decisions.json`). By `scope_shows_rock_behind`, in any room whose
  blocks it sees, the X-ray scope shows inside its cone, under the room's tiles, the backdrops that scroll with the
  room, the rock the room draws behind itself. By `scope_sees_through_darkened_rooms` it sees the hidden blocks of a room
  its Firefleas darken too, lifts their dark while it looks and washes the room outside its cone, as in any other room. The cartridge's shows no
  backdrop in its cone and sees no blocks in a Fireflea room. Older versions of the mod carry the option empty. Power
  Bomb Reveal gives `hidden_until` as `bomb` and `power_bomb` to the Super Missile blocks
  (`blocks/shot_block_respawning_super_missile_block.json` and `blocks/shot_block_permanent_super_missile_block.json`),
  the crumble blocks (`blocks/special_respawning_crumble1x1.json` and the other seven `blocks/special_*_crumble*.json`)
  and the Speed Booster blocks (`blocks/special_respawning_speed_block.json`,
  `blocks/special_permanent_speed_block.json` and `blocks/special_brinstar_respawning_speed_block.json`), so a Power
  Bomb's blast shows a hidden one for what it is, as a bomb's does, and leaves it whole. The cartridge's blast leaves
  them hidden: their setups ($84:CF67 and $84:CFA0) keep a bomb's reaction alone. Redux's change to the crumble and
  Speed Booster blocks' setup ($84:CFA9) returns from it early, so it keeps the reaction to any blast. Older versions of
  the mod carry the option empty. Missile Station gives, from game version 2.1.0, the missile station's
  `refills` (`objects/missile_station.json`) as `missiles`, `super_missiles` and `power_bombs`, so it fills all three at
  once as it finishes, where the cartridge's fills the Missiles alone, and its `works_when_full` as true, so it takes
  her, works and says it is done though she is full, where the cartridge's turns her away once her Missiles are. Older
  versions of the mod carry the option empty. Save Refill gives, from game version 2.1.0, the save station's
  `fills_before_asking` (`objects/save_station.json`): before it asks to save it holds her and fills her `energy` and
  `reserve_energy` by 5 an update and her `missiles`, `super_missiles` and `power_bombs` by 2, no further than full, and
  asks once all are full, so the game saved keeps them full. The cartridge's station fills nothing. Older versions of
  the mod carry the option empty. Skip Ceres, off unless chosen, gives, from game version 2.1.0, where a new
  game begins (`menus/new_game.json`): its `opening` false, its `room` and `entry_point` Samus's gunship at the Landing
  Site, and `saved_first` true. Once its difficulty is chosen, a new game has no opening
  and no Ceres, but is saved at once in the gunship, shows that place on its map, and is taken
  up from there as a game saved in the gunship is, as Redux's START GAME sends a new game to Crateria's first load
  station by the cartridge's debug path ($82:EEB7). On the cartridge the opening plays and she starts on Ceres.
  Older versions of the mod carry the option empty. Tourian Doors, Redux's Fixed Tourian Unlocked Doors, gives, from
  game version 2.1.0, a rule (`rules.json`) that on the moment `baby_metroid_let_go`, as it has drained Samus below 2
  energy and lets her go, records `baby_metroid_let_samus_go`, where Redux sets Tourian's Torizo bit ($A9:F29A); and the
  right doors of Dust Torizo's room and Big Boy's room (`rooms/tourian/`), the way back from the baby Metroid, each a grey
  door's cap `held_shut_by` that fact not being recorded: shut until that fact is recorded and
  remembered once opened, as Redux's grey doors there wait on that bit and keep their door bits ($8F:C823, $8F:C836).
  As she first comes into Big Boy's room another rule records `baby_metroid_music_skipped`, where Redux marks an event
  ($8F:E9A0), so that from then on that room has no baby Metroid and no Sidehopper for it to drain, and it and the two
  rooms before it play Tourian's music ($8F:DC45, $8F:DCDD, $8F:E9A8).
  The game's own leaves those doors blue, so that a game saved before Mother Brain is never shut in (#4420); the
  cartridge's are grey doors that never open. Older versions of the mod carry the option empty. Enemy Drops gives, in
  every version of the mod, the `drops` of each enemy whose drop chances Redux rewrites in bank $B4 ($B4:F1F4 to
  $B4:F4B7) (`enemies/<enemy>.json`, `nothing`, `minor` and `major`), and the drops of a Magdollite's lava and of Spore
  Spawn's spores (`shots`, as `projectile`'s `drops`): most leave nothing no more and offer a Super Missile and a Power
  Bomb each 60 in 255, where the cartridge's offer each 5 or 10. Quicksand gives the quicksand surface's
  `moving_contact_speed`, what it pulls her down by in an update she rises or falls in it, as 0 for the cartridge's 2
  pixels, and its `eased` one, with the Gravity Suit, as 0.00390625 (a 256th of a pixel) for 2 ($84:B48B); and its
  `rise_limit` and `eased` `rise_limit`, the most it lets her rise at, as 6 for the cartridge's 2.5 and 3.5 ($84:B493),
  so a jump leaves it at its full speed (`blocks/air_quicksand_surface.json`). Standing still she sinks as on the
  cartridge ($84:B48F). A fast sand fall's `contact_speed` is 0 for the cartridge's 1.75 ($84:B4B6,
  `blocks/air_fast_sandfall.json`), so it pulls her down no more. Older versions of the mod carry the option empty, as
  their Physics has the same change. Spazer + Plasma lets the Spazer and the Plasma Beam be on together: the equipment
  page's `apart` is empty (`pause/pause.json`, $82:AFD6) and picking up either no longer switches the other off
  (`items/spazer_beam.json`, `items/plasma_beam.json`, `switches_off` empty, $84:88C5). It gives the beam's variants of
  the two together, with the Wave Beam, the Ice Beam or both (`samus/weapons/beam.json`): Redux's hits, 350, 450, 400
  and 500, charged 1050, 1350, 1200 and 1500 ($93:83A1, $93:83C1), the Plasma Beam's kinds, sounds and walls, so enemies
  take them as they take the Plasma Beam, and the hyper beam's `damage` as 2000 ($93:83BF). Every beam flies at the
  cartridge's `speed` and `diagonal_speed`, as Redux's speeds with the option on are ($90:B1B3, $90:FEC0); the option is
  above Weapon Tuning, so this wins over its speeds. Their timelines show three Plasma beams in the Spazer's, Wave
  Beam's or Ice Beam's colours, drawn from pieces of the game's own shots (`pictures.json` `parts`). Her beams show the
  Spazer's colours, or the Spazer with the Wave Beam's, Ice Beam's or both (`samus/colours.json` `beams`, $90:FF20), her
  charge flare is the Plasma Beam's (`samus/samus.json`, $90:FF40), and the Power Beam's fifth colour is $10A0 for
  $10AD, as Redux's word at $90:C3E8 leaves it (`shades`). It changes play, so it is off with TAS SYNC. Older versions
  of the mod carry the option empty. Reserve Tanks, Nodever2's and Benox50's reserve tank fixes, gives, in every version
  of the mod, the reserve tank's `fills` as true (`items/reserve_tank.json`), so one collected fills her reserves to
  their new capacity, as Redux's grant stores that capacity as what they hold ($84:8986); the cartridge's gives none of
  it. From game version 2.1.0 it answers three decisions yes (`decisions.json`). By `reserves_keep_the_rest` a refill,
  by the reserves themselves or poured on the pause screen, takes from them only what she needed and ends on the update
  after its last, as Redux's ends once it finds her full or them empty ($82:DC46, $82:AF4F); the cartridge's empties
  them of the rest as she becomes full. By `refill_holds_safety` every update of a refill
  by the reserves themselves, its last too, adds one to what is left of her safety from a hurt before it is counted
  down, as Redux's refill does every frame ($82:DC34), so she comes out of it as safe as she went in; the cartridge's
  safety runs down beneath the refill, and a hit just after it lands. And by
  `pouring_can_stop` pouring them by hand stops as the selector leaves the pouring line, as
  Redux's page zeroes its count whenever the selector is off that line ($82:AC52, $82:DC60), and at a press while it
  pours, the selector going back to the line above ($82:AF57); the cartridge's goes on by itself as the selector comes
  back and takes no notice of a press.
  Coloured Samus holds no pictures. The extractor draws Samus in colour for each of the equipment page's four
  wireframes (`pause/pause_equipment_samus_<suit>_<boots>.png`), from the ending's Samus waiting in her suit with the
  wireframe's pointing lines over her. The option's `pictures.json` gives the wireframes' names
  (`pause/pause_equipment_wireframe_<suit>_<boots>.png`) those pictures' ids, and the suits' colourings
  (`suit_power_0`, `suit_varia_0`, `suit_gravity_0` in `samus/colours.json`) change the ending's colours to each suit's
  own on them. It needs game version 2.1.0, whose page shows the wireframe in the colouring of the suit she is
  seen in, so any mod of her colours can colour it too; Redux 1.0.0 and 1.1.0 list it, and it changes nothing there.
- **Randomizer** randomizes a new file, as a way to play, from game version 2.1.0: its `randomizer` folder gives its code,
  written in Luau, the logic, the maps and the page's settings, its three difficulties among them. Its checks and its map
  maker are beside what is downloaded, in `Mods/randomizer/Tests` and `Mods/randomizer/Tools`.
