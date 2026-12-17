# Making mods

**English** · [Español](modding.es.md)

A mod is a folder of files that the game lays over its own assets. It can change the game's pictures, music, sounds,
words and filters, and the values its play is made of. This guide is for making and publishing mods. For finding,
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
  not asked for it.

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

## Descriptions, tags and previews

- **Description.** A mod's **DETAILS** show the whole of its description, after its version, maker and tags, a page at
  a time.
- **Tags.** A mod's **DETAILS** list its tags, **SEARCH** finds a mod by them, and SEARCH's **TAG** finds the mods with
  one of them. Give each tag once; case does not count.
- **Previews.** PNG pictures in the mod, by their paths in it, which **PREVIEWS** shows one at a time over the whole
  screen, in the order given. A preview is at most the game's screen, 256 by 224 pixels, and is shown as it is or
  enlarged the most whole number of times that fits: a 128 by 112 picture is shown twice as large. A screenshot of the
  game at its own size is 256 by 224. A preview larger than the screen is refused, not shrunk. On BROWSE a mod's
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

Each option the mod lists has its folder, and `options/` holds nothing else. The options that are on are laid over the
mod's own files, and an option higher in the list over those below it where both give a value. The player's choices
are kept when the mod is updated, for the options it still has.

## TAS SYNC

With **TAS SYNC** on, play is held to the original game's, frame for frame, and whatever may change play is set aside.
A mod's own files, and each of its options, are judged apart. A part is only look or sound, and stays on under TAS
SYNC, when every file in it is one of these:

- pictures (`.png`);
- sounds and music (`.ogg`), and music tracks (`.pcm`, `.wav`);
- a sound's list of layers (`.layers.json`);
- languages (`languages/`);
- filters (`filters/`);
- Samus's colours (`samus/colours.json`);
- the pictures' names (`pictures.json`).

A mod with any other part shows CHANGES PLAY among its details. To let players keep a mod's looks under TAS SYNC, put
what changes play in an option.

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
installed stays as it was.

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
versions it is made for. A version's files are in `Mods/<id>/<version>/`.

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

The keys are the manifest's, but for `versions`, which takes the place of `version` and `game_versions`. `previews`
are paths in each version's folder. The game writes an installed mod's `mod.json` from this entry, with `source` the
repository.

The game reads the repository at its newest commit, and checks every file it downloads against the hash GitHub gives of
it. A version's folder holds no `mod.json`, no submodules and no files kept by Git LFS. **BROWSE** offers each mod at its
newest version made for the player's game, and **UPDATE** installs a newer one.

## Sharing it as a file

To share a mod as a file, zip its folder as for [trying it out](#trying-it-out). Give it a `source` to let **UPDATE**
find newer versions in your repository.

## Kinds of mods

- [Custom music (MSU-1 packs)](custom-music.md)
- [RetroArch shader filters](retroarch-shaders.md)
- [Samus sprite sets](samus-sprites.md): **IMPORT** a SpriteSomething sheet, which the game makes into a mod, or make a
  mod of her pictures and colours yourself.
- Languages: a file in `languages/`, named for the language, holding every name of the English file, among them
  `language`, the language's own name, and `language_flag`, its country's flag in Unicode (`"🇧🇷"`), which the
  LANGUAGE option shows beside it.
- Physics: a mod's `samus/samus.json` gives the values of how Samus moves that it changes, and switches on, in its
  `rules`, any of the rules the game has that the original does not: `landing_holds_still`, `respin`, `quick_morph`,
  `backflip` and the rest of the game's list, and those the game's own file leaves out: `jump_press_spins` (VARIA's
  respin), `landing_keeps_speed` (speedkeep), `charge_glow_strikes` (the charge saw) and `space_jump_at_any_fall` (the infinite Space Jump). Each medium's `speeds` give the Space Jump's window,
  `space_jump_least_fall` to `space_jump_most_fall`. `respin` is Redux's, from a fall or a jump aiming ahead;
  `jump_press_spins` is VARIA's, from any plain jump or fall unless she aims down with down held.
- Items: a mod's `items/<item>.json` gives how an item is announced: its `fanfare` (none when empty), how many updates
  its message holds (`message_hold_updates`), and the `sound` it asks for as it is collected, on its `sound_channel`
  (`objects` where left out). `messages/box.json`'s `silences_sounds` says whether a message box cuts the sounds off.
- Elevators: a mod's `objects/elevator.json` gives an elevator's pace in pixels an update, each way: `leaving_up_speed`,
  `leaving_down_speed`, `arriving_speed`, and how many updates into the door's passage one going down still moves
  (`leaving_down_updates_into_door`). Where left out, it moves at the cartridge's speed.
- Doors: a mod's `rooms/door_passage.json`, a file the game itself does not have, gives a door's pace: the pixels an
  update the view is squared (`square_pixels_per_update`) and the steps of the scroll an update
  (`scroll_steps_per_update`), each 1 where left out.
- Controls: a mod's `controls/controls.json` gives rules laid over the input of play after the control style's, each by
  a name of its own under `rules`: while every action of its `held` is held and none of its `not_held`, it holds the
  actions of its `gives` (and presses them on an update one of `held` was pressed) and then takes away those of its
  `drops`. A rule's `on_ground` and `morphed` put it in force only while Samus stands on the ground or not, and is in
  the morph ball or not, as they ask (either where left out). A rule whose `latches` is true turns on and off with each
  press of its `held` instead: on, it holds its `held` and `gives` actions and takes away its `drops`; off, it takes
  away its `held` actions; it is off as play begins. The action `morph`, which no button gives, curls Samus into the
  morph ball wherever she may crawl. Rules are laid in order of their `order`, then of their names, each reading the
  input the ones before it left. An action is named as the game's controls name it (`attack`, `jump`, `run`, `angle_up`,
  `angle_down`, `down`, `missile`); a name the game does not know is an error. TAS SYNC sets every rule aside. A mod
  also gives buttons of its own, each by a name of its own under `actions`: its `buttons` are what it is on until the
  player binds it otherwise (`key:W`, `axis:4+`), and its `words` name the words of its row on the Mapping page, the
  action's own name where there are none. A rule names it as it names the game's; play reads it only as the rules and
  hands do. Its name may not be one of the game's actions or controls. A mod's `hands`, each by a name of its own, put
  an item in Samus's hand: while every action of its `held` is held, and she is in the morph ball or not as its
  `morphed` asks (either where left out), the first of its `items` she can select (`missiles`, `super_missiles`,
  `power_bombs`, `grapple_beam`, `xray_scope`) is in her hand, and what she chose comes back as it is let go. Hands are
  tried after the control style's, in order of their `order`, then of their names; an item button a hand holds no longer
  toggles its item. The Mods page reads a mod's controls as it is switched on, installed or moved, and switches it back
  off, saying why, where they cannot be taken.
- Control styles: each style the CONTROLS page offers is a file of `controls/schemes/`, the game's own `classic.json`,
  `gba.json` and `modern.json` among them, so a mod changes one by giving its file and adds one by giving a file of a
  new name. A style's `order` places it among the others, its `words` name the words it is shown by
  (`menu_control_style_<name>` where left out), its `item_choice` says how the item is chosen (`toggle`, the item select
  button stepping through them, or `armed`, the item in hand only while ARM is held), and its `hands` and `rules` are
  written as a mod's controls are. A style's `free_aim` lets Samus aim at any angle while every action of its `held` is
  held and she stands on the ground: the directions (or the actions its `up`, `down`, `left` and `right` name) turn her
  aim toward their way by `turn_per_update` 256ths of a turn each update (2 where left out) instead of moving her, the
  aim stays where they are let go, her shots, missiles and grapple leave along it and fly straight, her arm takes the
  nearest pose and she faces its side, and a sight line shows it unless `sight` is false: soft light with light moving along it that lights the room about it, to the first wall or enemy with a point where it lands throwing back sparks, or fading out at the suit's reach: light red and 88 pixels in the Power Suit, where it wavers, crawls with grain and now and then cuts out for a moment, deep red and 112 in the Varia Suit, steady with ripples and a faint pulse running out along it, green and without end in the Gravity Suit, tighter and holding its strength; it flares as her beam charges, marks where a missile would land with a small diamond, turns the grapple's blue on a block the grapple would latch to, throws sparks in the colour of what it lands on, bends at the water's surface as its waves tilt it, with a glint where it goes in and a faint line thrown back when it meets it slant, and fades with depth under water, red soon, green hardly, lights rain falling through it, shoots out and runs out rather than popping, and keeps to the SNES's colours;
  each stick its `sticks` names (`left`, `right`), pushed, swings her aim half the way to where it points each update, settling exactly there; her body follows her aim through three of her poses, looking up with her arm cannon over her helmet within about 11 degrees of straight up, the cannon leaning from her hand, leaning down past about 22 degrees under level, and diagonally up between, each held a little past its edge, the sight leaving her arm cannon, gliding to it over a few updates when a change of pose or side moves it, and her whole arm turns from the shoulder to the angle, so her arm cannon points along it, her visor's light thrown along her aim, her side holding a little past straight up or straight down, then facing the other way at once, with no turning pictures, where she stands, and a shot leaving from the sight's start; facing left her arm cannon is on her far side, so her whole arm is drawn behind her body and helmet; her aim reaches every way round, by stick or D-pad, and a shot leaves along the aim of its own update; the D-pad stops at straight down and turns back up the side held, or the side she faces; down from straight up goes the side she faces, and out of the stand (a jump, the X-ray scope, a hit) her free aim is forgotten. A rule of no `held` or `not_held` drops its actions
  always, and the Mapping page lists no row for an action the style drops. A style switched off with its mod leaves the
  first style in force.
- Difficulties: each difficulty a new game may begin on is a file of `difficulties/`, the game's own `normal.json`
  alone, so a mod adds one by giving a file of a new name; a new game opens on the page of difficulties only where more
  than one is offered. A difficulty's `order` places it, its `words` name its row (`difficulty_<name>` where left out,
  its description the words of that name with `_description`), its `fact` is recorded as a game begins on it and kept
  with its save, and its `mark` names the file select's words that mark such a save below its time. While the game has
  its fact and the mod is on, it takes the damage of a hit she takes `damage_to_samus_times` over, before her suit, and
  the part of a point of the ongoing damage a liquid adds to `liquid_part_times` over; halves, rounded up, her shots of
  the hit kinds of its `halved_shots` (`beam`, `missile`, `super_missile`, `bomb`); leaves no drop that adds to an amount
  of its `drops_withheld` and half of one of its `drops_halved` (`energy`, `missiles`); and has a save station fill the
  amounts of its `save_refill` by so many an update before it asks to save. TAS SYNC sets it aside. **VARIA Hard Mode**
  gives `difficulties/hard.json`, VARIA's hard mode.
- Weapons: a mod's `samus/weapons/<weapon>.json` gives the values of a weapon it changes, its waits between shots among
  them. A weapon's forms with each set of equipment, its `variants`, are named by their beams (`wave_ice`,
  `spazer_plasma`, `hyper`), so a mod changes one by its name.
- The randomizer: a mod's `randomizer/randomizer.json` switches on the page of the randomizer's features after the
  difficulty, and gives what new files are randomized by: which features the page begins with (`items`, `areas`,
  `map`), the areas whose doors stay as they are (`kept_areas`), the techniques and named strats the logic counts on
  (`techniques`, `notables`), the shortest runway it counts on charging the speed booster on (`runway`), how many times
  over a strat's damage it asks the player to carry in energy (`energy_share`), how many times over Map Rando's
  timings a world of MAP gives the player to escape in (`escape_timer_multiplier`), the capacities a player begins with
  (`starting`), how many pairs of doors a world of MAP is dealt of each colour (`doors`: `red`, `green`, `yellow`), and how many layouts and seconds of processor time it may take (`attempts`, `seconds`). Its logic is
  `randomizer/logic.json` beside it, the maps MAP draws from `randomizer/maps.json` (each map: every room's place,
  `places`, as its room and `area|column|row`, and where every exit that leads anywhere leads, `leads`, each as
  `room|exit`, a room named by its scene's path within `res://game/rooms/` without `.tscn`, as `crateria/landing_site`;
  an exit it names not leads nowhere and is walled up; beside the maps, `shapes`, the cells a room takes on them where they
  are not its own, as rows of `#` and `.` parted by `/`), and the escape's timings a world of MAP is timed
  by, `randomizer/escape.json` (where it begins, `start`, and ends, `ship`, each a `room`, named as the maps name rooms, and an `exit`, and each room's
  `ways` from one exit to another, `from` and `to`, in `seconds`, the share the multiplier does not scale, `unscaled`,
  and Map Rando's conditions it holds under, `requires`). The project's own Randomizer mod is one, its options harder
  sets of techniques.

## Examples

The game's own repository's [`Mods`](../Mods) folder holds these:

- **Example** changes one word: the title's PLAY reads START.
- **Super Metroid Redux** is made of options, its **Physics**, its **Heavy Physics** (laid over the physics where both
  are on) and its **Weapon Cooldown**, each a folder of data files that give only the values Redux changes.
- **GBA Controls** is a GBA ARM button of its own in `controls/controls.json`, on the right trigger and E, and two
  hands: held, it arms the missiles, or the super missiles once they run out, and the power bombs in the morph ball,
  with nothing to choose first, as in Zero Mission and Fusion.
- **GBA Aim** is a GBA AIM button of its own in `controls/controls.json`, on the left trigger and W, and two rules: it
  alone aims diagonally up, and with down held diagonally down, without crouching, as in Zero Mission and Fusion.
- **Pad Controls** is a control style, PAD (`controls/schemes/pad.json`), for a modern controller with the D-pad first,
  made of buttons of its own (`controls/controls.json`), hands and rules: Y shoots, B jumps, A dashes, X fires the
  grapple at once; the right trigger held arms the missiles, or the power bombs in the morph ball, and the left trigger
  swaps between missiles and super missiles (a latching rule); L1 held plants her feet and the left stick aims her exactly where pushed while the D-pad turns her aim
  over her whole reach, with a sight line (`free_aim`); R1 angles her aim, down held for diagonally down; L1 and R1
  together look through the X-ray scope; the right stick aims too (`sticks`); either stick pressed morphs and unmorphs her (the `morph`
  action).
- **VARIA Tweaks** is VARIA's quality of life patches, each an option made of data alone: **Fast Doors**
  (`rooms/door_passage.json`), **Fast Elevators** (`objects/elevator.json`), **No Item Fanfare** (every
  `items/<item>.json` and `messages/box.json`), and **Respin**, **Speedkeep** and **Infinite Space Jump**
  (rules in `samus/samus.json`).
- **Auto Run** gives `dash_unheld` in `samus/samus.json`: her dash builds while she runs without the run held. **Charge
  Saw** switches on one rule there.
- **Randomizer** randomizes a new file, from game version 2.0.0: its `randomizer` folder gives the logic, the maps and
  the page's settings, and its options **Hard** and **Medium** harder sets of techniques for the logic to count on.
