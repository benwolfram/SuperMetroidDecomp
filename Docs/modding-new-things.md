# Adding to the game

**English** · [Español](modding-new-things.es.md)

[How mods are made](making-mods.md) is where to begin. [Making mods](modding.md) says what a mod is, how its files are laid over the game's and how it is published. This guide is
for what a mod adds: enemies, items, rooms, rules and code. It needs game version 2.1.0 or later.

The project's **Example** mod ([`csharp/test-fixtures/example-mod/example/1.1.0`](../csharp/test-fixtures/example-mod/example/1.1.0)), kept with the game's checks and offered to no one,
does each thing this guide tells of, with comments. Its folder is the best place to start from.

Most of it is data, with no code. Try data first: it is shorter, and it cannot hang or fail while the game is played.

## Definitions: what a thing is

A definition is a data file that says what a thing is. The file's path is the thing's name: whatever places it, drops it or
fires it names that path. A new file is a new thing.

A definition names the `scene` of the kind it is made from, and gives that kind's values. The shortest way to a new one is to
make it from another, and write only what differs:

```json
// enemies/tough_multiviola.json
{
  "made_from": "enemies/multiviola.json",
  "health": 200,
  "contact_damage": 10
}
```

- What is `made_from` another file has all it has, with its own values over them, as deep as they go.
- A value given as `null` is taken away: the new file is without it.
- Any data file can be made from another: a room, a shot, a block.

The game's definitions are in its assets (`enemies/`, `bosses/`, `items/`, `objects/`, `blocks/`, ...) and in the project's
[`godot/game/world`](../godot/game/world), which lie beneath them.

## Items and abilities

An item (`items/<name>.json`) gives Samus a piece of equipment by name. What that equipment lets her do is in
`equipment.json`, as **abilities**:

```json
// items/my_boots.json
{ "made_from": "items/hi_jump_boots.json", "name": "my_boots", "grants_equipment": "my_boots", "message": "my_boots" }

// equipment.json
{ "equipment": { "my_boots": { "grants": { "high_jump": true, "screw_attack": true } } } }
```

The message's words are `my_boots_title` and `my_boots_description`, in `languages/`. A word a mod adds is given in every
language the game has; the game says so if one is missing.

[Every ability](mod-api/names.md#abilities), with what it does, is in the reference.

## Rooms

A room is the file `rooms/<area>/<room>.room`. It is JSON: the room's own settings, and `things`, everything that stands in
it, each by a name of its own.

```json
{
  "area": "crateria",
  "map_cell": [46, 1],
  "map_cells": [[0, 0]],
  "versions": { "otherwise": { "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json", "screens": [2] } },
  "things": {
    "Terrain": { "kind": "terrain", "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json" },
    "Guard": { "definition": "enemies/tough_multiviola.json", "at": [176, 120] }
  }
}
```

- A thing is made from its `definition`, or is of a `kind` a room is made of: `terrain`, `door`, `entry_point`, `trigger`,
  `backdrop`, `liquid`, `camera_zone`, `scripted_sequence` and the rest. Look in the game's rooms for each in use.
- `at` is its place, in pixels from the room's top left corner. Everything else is a setting of it.
- `present_when` is a [condition](#conditions): the thing is there only when it holds.

**To change a room,** give the same file with only what changes. A new name adds a thing, a setting changes it, and `null`
takes it away:

```json
// rooms/crateria/landing_site.room
{ "things": {
  "ToCrateriaTube": { "leads_to_room": "rooms/crateria/my_hall.room", "leads_to_exit": "ToLandingSiteFromHall" },
  "Guard": { "definition": "enemies/tough_multiviola.json", "at": [1400, 1100] }
} }
```

**Names are the world's.** An entry point's name, and what a thing is `remembered_as` (an item taken, a door opened), belong
to one thing in the whole world. An exit leads to an exit that exists.

### Editing rooms in Godot

Rooms open in Godot's editor as scenes, where you see and move what stands in them.

You need:

1. This repository, set up as [its guide](../godot/README.md) says: Godot 4.7.2, the .NET version, the .NET SDK, and the assets
   made from your own ROM.
2. The project opened in Godot, and built once. The plugin **Rooms** is on already.

Then, in the menu **Project > Tools**:

- **Rooms: edit a mod's...** asks for your mod's folder, or an option's folder in it. From then on rooms open with your mod
  laid over them, and saving one writes only what differs into that folder. A room only your mod has is saved whole.
- **Rooms: open by name...** opens a room by its path, as `rooms/crateria/landing_site.room`. A new room begins as a file you
  write by hand: a few lines are enough to open it.
- **Rooms: edit the game's** goes back to the game's own rooms.

What a room's file cannot hold, such as one of Godot's own lights, is refused as you save, and named.

## Conditions

Conditions say when something holds: when a thing is there, when a rule acts, when a decision is answered.

```json
{ "fact_recorded": "zebes_awake" }
{ "all": [ { "player_collected": "bombs" }, { "none": [ { "room_has_no_enemies": true } ] } ] }
```

[Every condition](mod-api/names.md#conditions), with when it holds, is in the reference. One about nothing named is given `true`, and `all`, `any` and
`none` a list of conditions.

## Decisions: rules of play

The game asks some questions of its rules by name, and answers no unless a mod answers. `decisions.json` answers them:

```json
{
  "quick_morph": true,
  "landing_holds_still": { "when": { "player_collected": "gravity_suit" }, "answer": true },
  "backflip": { "code": "code/backflip.luau" }
}
```

[Every decision](mod-api/names.md#decisions), with what yes means, is in the reference.

## Moments: what follows something

A rule says what follows when something happens. `rules.json` holds rules for every room, each by a name of its own; a room's
file holds rules of that room, under `rules`.

```json
{
  "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" }
}
```

A rule gives what it answers, `on`: [a moment](mod-api/names.md#moments); who it is to be `by` and `when`, if it matters; and what
follows. [Everything a rule may give](mod-api/rooms.md#momentrule) is in the reference.

A rule does each thing it gives, in this order, at once.

## Where a new game begins

`menus/new_game.json` says where a new game begins: the `room` and its `entry_point`; whether the `opening` is played first;
and whether it is `saved_first`, the map of where it was saved shown before anything is played, for an entry point the save
map marks. A mod with a world of its own begins in it:

```json
{ "opening": false, "room": "rooms/crateria/my_hall.room", "entry_point": "InMyHall" }
```

## Figures, and panels of your own on the equipment page

The words of the pause screen may write [the figures](mod-api/names.md#figures) of the game so far, each by its name in
braces: `"my_time": "{play_hours}:{play_minutes}"`, in `languages/`. So may the ending's clear time, whose words
`cinematics/ending.json` names.

A panel is a picture, if you want one, and words, laid on the equipment page by a name of your own. Other mods' panels stand
beside it:

```json
// pause/pause.json
{ "equipment": { "panels": { "my_time": {
  "x": 160, "y": 47, "picture": "pause/my_box.png",
  "words": [{ "x": 16, "y": 8, "words": "my_time", "lettering": "pause/equipment_figures.json", "centred": false }]
} } } }
```

The page's `controls` are each by the equipment they switch, so a mod moves one by its name.

## Code

What data cannot say, code can. Code is [Luau](https://luau.org/getstarted), in files ending `.luau`. A mod that has any says
which version of what the game offers it is written for, in its manifest: `"api": 1`.

A file of code returns a table of functions. The game calls each by its name, and one you leave out does as the game does:

```lua
--!strict
local Boss = {}

function Boss.on_enter_room(self)
	self.rest = 0
	self:play("flying")
end

function Boss.behave(self)
	if self:move_across(if self:facing() == "left" then -1.5 else 1.5) then
		self:turn_round()
	end
	self.rest += 1
	if self.rest == 90 then
		self.rest = 0
		local x, y = self:position()
		self:fire("flame", x, y, 0, 2)
	end
end

return Boss
```

- `self` is the thing. What the game offers of it is called with a colon, `self:position()`. You keep what is your own in
  its fields, `self.rest`.
- A thing in the game, such as the room (`self:room()`) or Samus (`self:room():player()`), is always the same one when you ask
  again. One that is gone, as an enemy killed, is an error to use.
- An enemy's touch does the `contact_damage` of its data, unless its code gives `on_touching_player`: then it does what that
  says, as `self:strike_player(20)` only while it leaps.
- `poses` in a definition are shapes by name, each the `colliders` of that shape. `self:take_pose("curled")` takes one.
- A hit says where it came from: `on_hurt(self, damage, kinds, from_x, from_y, part)`. Both are nil for one that came from nowhere.
- What your enemy fires is never refused. The game's own enemies share 18 places in a room for what they launch; yours take none.
- Distances are in pixels and times in updates, sixty a second. Right and down are more.

**[The reference](mod-api/README.md)** has every function the game offers and asks for, every file and value, and every name. For an editor that checks Luau,
its types are in [`mod-api/rebirth.d.luau`](mod-api/rebirth.d.luau).

### Where code goes

| To make | Give |
| --- | --- |
| an enemy, a boss | a definition with `"scene": "res://engine/mods/scripted_enemy.tscn"` and `"code"`; its health, reactions, drops, timelines, colliders and shots are data, as any enemy's are |
| a shot | `"code"` in the shot, in place of `"scene"` |
| a thing in a room | a definition with `"scene": "res://engine/mods/scripted_object.tscn"` and `"code"` |
| a sequence of a room | a thing of the `"kind": "scripted_sequence"` with `"code_file"`, told to `start` by a trigger, a rule, or other code |
| a state of Samus's | a file of code, which other code puts her in: `player:enter_state("code/lifted.luau")` |
| an answer to a decision | `{ "code": "..." }` in `decisions.json`: the function of the decision's name is given the room and the answer it would have had, and returns true or false |
| an answer to a moment | `"runs"` in a rule: the function `on_` and the moment's name is given the room and who it was by |
| a way to play | `modes/<name>.json`, `{ "name", "description", "code" }`: it is offered as a new game begins, after the difficulty. [A way to play](#a-way-to-play) |
| a page of your own | `pages/<name>.json`, `{ "name", "code" }`: it is opened from your mod's page among the mods |
| a way to play with the controls | `controls/<name>.json` and its code beside it: [Controls](#controls) |

A definition's `"numbers"` are for its code: `self:number("speed")` gives one, so that another definition can use the same code
with other numbers.

### A way to play

A way to play has the screen from the moment it is chosen until it begins a game. Its code may write on a black screen
(`self:write`), or add rows in the look of the game's menus as a page of your own does (`self:add_row`, `self:set_value`,
`self:say`, and `on_chosen` and `on_moved_to` given back), with BACK beneath them; `self:words("menu_back")` gives the game's
words, or your mod's from its `languages` folder, in the player's language.

It may read the content's data files as tables (`self:read_data("my_mode/settings.json")`), the world as its rooms give it
(`self:world()`: its rooms, exits, item places and item types), and chance from a seed (`self:random(seed):below(6)`). Work
that takes long is a job, run off the game's own thread: `self:run_job(Module.make, settings)` runs `Module.make(worker,
settings)` in a state of the code of its own, where `worker` reads data, the world and chance as the mode does, and says how
long the job has worked (`worker:seconds_spent()`); the mode asks `job:is_done()` on its updates and takes `job:result()`.
The game goes on while a job works, and leaving the way to play stops its jobs. A job's function is one its file returns. Numbers, booleans, text and tables of them pass to it and back.

It begins its game with `self:begin_game(room, entry_point, layout)`. The layout, which may be left out, lays the world out
anew: where every exit leads, what lies at every place an item does, where every room lies on the maps, and what stands at
exits, the objectives and the escape. It is all play reads of it: play never calls the code. `self:begin_new_game()`
begins the game itself instead, with its opening. The project's Randomizer mod is one.

### Controls

A control scheme turns what the player presses into what they want. It is offered beside CLASSIC and MODERN as the STYLE in
SETTINGS, CONTROLS, or, for a touch screen, as the SCHEME. Its data, `controls/<name>.json`, says which inputs it has, which is
what the player puts buttons on:

```json
{
  "name": "AIM LOCK",
  "for": "physical",
  "code": "controls/aim_lock.luau",
  "inputs": {
    "left": { "name": "mapping_left" },
    "right": { "name": "mapping_right" },
    "up": { "name": "mapping_up" },
    "aim_lock": { "name": "AIM LOCK", "buttons": ["key:F", "pad:9"] }
  }
}
```

Its code gives one function, `step`, called once an update with what each input is doing, Samus as she stands, and the player's
settings of the controls. It returns [intents](mod-api/names.md#intents):

```lua
--!strict
local Scheme = {}

function Scheme.step(self, inputs, situation, configuration)
	return {
		left = inputs.left,
		right = inputs.right,
		up = inputs.up,
		stand_still = inputs.aim_lock,
	}
end

return Scheme
```

- `inputs.left.held` is whether it is down, and `inputs.left.pressed` whether it went down on this update. Pass an input on as it
  is, or give `true` or `false`. An intent you leave out is not asked for.
- `situation` is Samus as she stands: her `state` (`"standing"`, `"crouching"`, `"spin_jumping"` and the rest), `form`, `aim`,
  `facing`, whether she is `on_ground`, `in_anothers_hands` or `boosting`, whether she `may_crawl`, the item `in_hand`, whether she
  `spins_toward_wall` within reach, and whether play is `held_to_cartridge`. `configuration` is the player's settings of the controls:
  `control_style`, `auto_run`, `moonwalk` and the rest. Say what the player intends; the game settles it into what Samus does as it
  does its own schemes', and she does it.
- Some intents say how she is played and ask for nothing themselves, as `auto_run`, which has her run with no button held, and
  `no_moonwalk`. Give `true` for as long as it is to be so. One you leave out is the player's: AUTO RUN and MOONWALK.
- An input named as one of the game's own (`left`, `jump`, `missile`) starts on the buttons the player has for that. A `name` may
  be the name of some of the game's words, which are in every language, or the words themselves.
- For a touch screen, `"for": "touch"`, give no `buttons` but where each input is laid, under `screen`:
  `"jump": { "corner": "bottom_right", "at": { "x": 34, "y": 52 }, "size": 66 }`. One of `"kind": "stick"` has how far it is pulled,
  `inputs.move.x` and `.y`, from -1 to 1. That is where each stands at first: the player can move and resize it, under LAYOUT on the
  TOUCH page.
- A scheme with inputs named `menu_up`, `menu_down`, `menu_left`, `menu_right`, `confirm` and `cancel`, all of them, moves about the
  menus too. One with none leaves the menus to the game.
- The words `<item>_controls_<name>`, as `missile_tank_controls_aim_lock`, say in an item's message how it is used under your scheme.
- Everything of a scheme lies in `controls/`, which nothing else of your mod may use. It does not change play, and TAS SYNC
  plays by CLASSIC.

The project's own GBA mod ([`Mods/gba`](../Mods/gba)) is one whole.

### Sounds of your own

A sound is an Ogg Vorbis file, `sounds/<name>.ogg`, and code has it heard by that name: `self:sound("my_jump")`. Different sounds
of yours are heard together, and the same one asked for again starts again. They fall silent as a door is passed, the game is
paused or a message is shown.

A name that begins with `samus_`, `enemy_` or `room_` is one of the game's three libraries', of each of which one sound is heard at
a time, as on the cartridge: a new one cuts off the last.

### What code cannot do

- It reaches no files, no network and no clock, and no other mod. A file may `require` another file of your mod's code by
  its path, `require("code/shared.luau")`, which is run once and gives every file that requires it the same table; things
  of the game work together by words they tell each other (`room:tell("Gate", "open")`) and by facts.
- Chance is the game's: `room:random_below(6)`. Luau's own `math.random` is not there, so that a recording played again is the
  same.
- Nothing stops code that never ends. After a second the game says which mod it is, and the player stops it with Escape, a
  controller's Start, or a touch on the screen.

## When something is wrong

A file of a mod is read when the game needs it, and code runs when it is called, so a mistake is met where it is. Play then stops
on a screen that says which mod, which file, which line where there is one, and what is wrong, with **TITLE** and **MODS**
beneath. The whole error is in the game's log.

**While you make a mod,** start the game with your mod's folder: `SuperMetroidRebirth.exe --mod="C:\path\to\my-mod"`. It is played
with where it lies, for that run alone, and nothing is installed. On your mod's page **READ AGAIN** takes its files as they are
now, code and all, with no restart. (It stands in **UPDATE**'s place, for a mod with no `source`.)

## Saved games

A saved game holds nothing of mods. It is played with them as the player's MODS page has them: your mod on or off, its options as
they are there, at the version installed. So an update of your mod reaches every game, and a game may go on without it: one saved in a
room of yours cannot be played until the mod is on again.

## Mods that need each other

In the manifest, `"requires": { "base-mod": "[1.0.0, 2.0.0)" }` names the mods yours needs switched on, with the versions that
serve, and `"conflicts": ["other-mod"]` those it cannot be beside. The player is told, and your mod is left out until it is
put right.
