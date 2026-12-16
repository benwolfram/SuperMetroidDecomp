# Adding to the game

**English** · [Español](modding-new-things.es.md)

[Making mods](modding.md) says what a mod is, how its files are laid over the game's and how it is published. This guide is
for what a mod adds: enemies, items, rooms, rules and code. It needs game version 2.1.0 or later.

The project's own **Example** mod ([`Mods/example/1.1.0`](../Mods/example/1.1.0)) does each thing this guide tells of, with
comments. Its folder is the best place to start from.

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

| Ability | What it does |
| --- | --- |
| `morph`, `lay_bombs`, `jump_in_ball` | She curls into the ball, lays bombs in it, jumps in it. |
| `high_jump`, `space_jump`, `speed_boost`, `screw_attack` | Higher jumps; jumps again in the air; the run builds to the boost and the shinespark; her spin strikes. |
| `grapple`, `xray` | With what grants it in her hand, she grapples, or sees through the room. |
| `charge_shots`, `ice_shots`, `wave_shots`, `spazer_shots`, `plasma_shots`, `hyper_shots` | Her beam charges, freezes, goes through walls, is three, goes through what it kills, is the hyper beam. |
| `heat_protection`, `lava_protection`, `free_in_liquid` | Heat or lava does no harm; liquid and quicksand do not slow her. |
| `varia_armour`, `gravity_armour`, `drain_protection` | What hurts her hurts less, by each suit's share; what drains her does so at half the rate. |
| `suited`, `varia_look`, `gravity_look` | She wears a suit over her power suit; whose colours she is seen in. |
| `auto_reserves` | Her reserves fill her as her energy runs out. |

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
to one thing in the whole world. An exit leads to an exit that exists. The game checks this before it plays.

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

| Condition | Holds when |
| --- | --- |
| `fact_recorded` | the fact is recorded in the game: a boss beaten, an item taken, anything a rule or code recorded |
| `player_collected` | Samus has the equipment |
| `player_carries` | Samus can hold some of the amount, as `power_bombs` |
| `item_taken` | an item was taken in this room since she came in |
| `room_has_no_enemies`, `enemies_killed` | no enemy is left in the room; at least so many were killed in it |
| `placed_thing_gone`, `enemy_hurt` | the thing of that name in the room is dead or opened; the enemy has been hurt |
| `entered_at`, `player_is_above` | the room was entered there; she is above that height |
| `all`, `any`, `none` | all, any or none of a list of conditions hold |

## Decisions: rules of play

The game asks some questions of its rules by name, and answers no unless a mod answers. `decisions.json` answers them:

```json
{
  "quick_morph": true,
  "landing_holds_still": { "when": { "player_collected": "gravity_suit" }, "answer": true },
  "backflip": { "code": "code/backflip.luau" }
}
```

| Decision | Yes means |
| --- | --- |
| `landing_holds_still` | A landing with speed across holds Samus still while she settles. |
| `fall_keeps_speed_off_floor` | Walking or rolling off a floor keeps the speed up or down she had. |
| `rolling_builds_dash` | The ball builds the dash as a run does, where it may jump. |
| `low_form_falls_as_jump` | The ball falls as it moves in a jump of its own, where it may jump. |
| `jump_gathers_unheard` | A jump gathering itself listens to nothing before its last update. |
| `wall_jump_steered` | A wall jump is steered as any jump is. |
| `wall_jump_strikes_at_once` | A wall jump strikes with the screw attack or a charged spin from its first update. |
| `safety_outlasts_attack` | The safety a hurt left her outlasts an attack of her body. |
| `heavy_spikes_hurt_unpowered` | The Wrecked Ship's heavy spikes hurt before its power is back. |
| `boost_paced_by_stage` | The boost's pace is its stage's. |
| `boost_outlasts_spin_turn` | Her boost outlasts her momentum's end as a spin turns her. |
| `quick_morph` | The item cancel and down held together curl her into the ball. |
| `backflip` | Crouched aiming up, the run and the jump carry her off backward. |
| `damage_boost_lifts` | A damage boost lifts her. |
| `respin` | A fresh press of jump in a fall spins her. |
| `jump_adds_half_dash` | A jump with the speed booster adds half her dash. |
| `spark_launched_as_held` | A shinespark is launched by the way held. |
| `spark_runs_on_from_slopes` | A shinespark lifted onto a slope the way it flies turns into a run at full boost. |
| `spark_costs_nothing` | A shinespark costs no energy. |
| `spark_crash_draws_in` | A shinespark's crash draws its echoes in at once. |
| `spin_free_in_liquid` | A spin under a liquid jumps again and strikes as out of it. |
| `grapple_lets_go_spinning` | Let go of a grapple swing, she spins. |
| `instant_bomb` | A bomb laid on the ground with down held goes off at once. |
| `super_missile_recoil` | A Super Missile fired straight down in the air sends her up. |
| `draygon_lets_go_in_damage_boost` | Draygon lets her go in a damage boost. |
| `passes_frozen_enemies` | Boosting, sparking or with the screw attack, she passes through a frozen enemy. |

## Moments: what follows something

A rule says what follows when something happens. `rules.json` holds rules for every room, each by a name of its own; a room's
file holds rules of that room, under `rules`.

```json
{
  "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" }
}
```

| | |
| --- | --- |
| `on` | `room_entered`, `enemy_died`, `item_collected`, `player_hurt` or `cue_reached` |
| `by` | who or what it is to be by: an enemy by its name in the room or its definition, an item by what its place is remembered as or its definition, an entry point, a cue. Left out, anyone. |
| `when` | a [condition](#conditions) |
| `records` | facts to record, which the saved game keeps |
| `applies_patch` | a patch of the room's layout to put in place |
| `spawns`, `spawns_at` | an enemy to bring in, by its definition, and where |
| `tells`, `what` | a thing of the room to tell a word, and the word: a gate to `open`, a sequence to `start` |
| `plays` | a sound to have heard |
| `shows` | a message to show |
| `runs` | a file of code to run |

A rule does each thing it gives, in this order, at once.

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

**[The reference](mod-api/reference.md)** lists every function the game offers and asks for. For an editor that checks Luau,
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
| a way to play | `modes/<name>.json`, `{ "name", "description", "code" }`: it is offered as a new game begins, after the difficulty |
| a page of your own | `pages/<name>.json`, `{ "name", "code" }`: it is opened from your mod's page among the mods |

A definition's `"numbers"` are for its code: `self:number("speed")` gives one, so that another definition can use the same code
with other numbers.

### Sounds of your own

A sound is an Ogg Vorbis file, `sounds/<name>.ogg`, and code has it heard by that name: `self:sound("my_jump")`. Different sounds
of yours are heard together, and the same one asked for again starts again. They fall silent as a door is passed, the game is
paused or a message is shown.

A name that begins with `samus_`, `enemy_` or `room_` is one of the game's three libraries', of each of which one sound is heard at
a time, as on the cartridge: a new one cuts off the last.

### What code cannot do

- It reaches no files, no network and no clock, and no other mod. Nor `require`: each file stands alone, and things work
  together by words they tell each other (`room:tell("Gate", "open")`) and by facts.
- Chance is the game's: `room:random_below(6)`. Luau's own `math.random` is not there, so that a recording played again is the
  same.
- Nothing stops code that never ends. After a second the game says which mod it is, and the player stops it with Escape, a
  controller's Start, or a touch on the screen.

## When something is wrong

A mod is read through as it is installed, and whenever the mods switched on change: every data file, every file one names, all
code, and the rooms fitted to the world. If anything is wrong the game says which mod, which file, which line and what, leaves
the mod out, and goes on without it. An error in code while the game is played stops it on the same screen, with **TITLE** and
**MODS** beneath. The whole error is in the game's log.

**While you make a mod,** start the game with your mod's folder: `SuperMetroidRebirth.exe --mod="C:\path\to\my-mod"`. It is played
with where it lies, for that run alone, and nothing is installed. On your mod's page **READ AGAIN** takes its files as they are
now, code and all, with no restart. (It stands in **UPDATE**'s place, for a mod with no `source`.) A saved game is played with
exactly the files it was begun with, so after a change begin a new one; one begun so is not played without the mod.

## Saved games

A saved game is played with exactly the mods that change play it was begun with: the same versions, with the same options. If
the player updates, switches off or uninstalls one, the game keeps the old version for the files that need it. So **an update
of your mod reaches new files only**. Mods of look and sound alone follow the MODS page.

## Mods that need each other

In the manifest, `"requires": { "base-mod": "[1.0.0, 2.0.0)" }` names the mods yours needs switched on, with the versions that
serve, and `"conflicts": ["other-mod"]` those it cannot be beside. The player is told, and your mod is left out until it is
put right.
