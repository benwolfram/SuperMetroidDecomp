# How mods are made

**English** · [Español](making-mods.es.md)

This is where to begin. It says what a mod is, makes a small one from nothing, and shows where everything else is told.
It needs game version 2.1.0 or later.

## What a mod is

A mod is a folder of files laid over the game's own. The game is itself made of such files, and a mod reaches everything the
game does by the same five things:

| | What it is | Where |
| --- | --- | --- |
| **Definition** | A data file that says what a thing is: an enemy, an item, a block, a weapon | [The data files](mod-api/data.md) |
| **Placement** | What stands where in a room | [Rooms](mod-api/rooms.md) |
| **Ability** | What a piece of equipment lets Samus do | [The names](mod-api/names.md#abilities) |
| **Decision** | A rule of play, as a question a mod may answer | [The names](mod-api/names.md#decisions) |
| **Moment** | Something has happened, and a rule says what follows | [The names](mod-api/names.md#moments) |

Where data cannot say what you want, **code** can: [Luau](https://luau.org/getstarted), a small language much like Lua. Code
plugs into those same five things.

**Try data first.** It is shorter, and it cannot go wrong while the game is played.

## Before you begin

- The game, version 2.1.0 or later, started once so that its assets are made. They are in the folder `assets` beside it: plain
  JSON, PNG and OGG. Whatever you want to change or copy is there to be read.
- A text editor. One that checks Luau can be given [the types](mod-api/rebirth.d.luau).

## Your first mod

It puts a new enemy at the Landing Site: one that walks at Samus, hops, and hurts only as it hops.

### 1. The manifest

Make a folder named `hopper`, and in it `mod.json`, which says what the mod is:

```json
// mod.json
{
  "id": "hopper",
  "name": "Hopper",
  "version": "1.0.0",
  "description": "A new enemy at the Landing Site.",
  "game_versions": "2.1.0-unstable",
  "api": 1
}
```

`api` is for a mod with code. Every other file lies at the path the game reads it at.

### 2. The enemy, as data

The quickest way to a new enemy is to make it from one there is, and write only what differs:

```json
// enemies/hopper.json
{
  "made_from": "enemies/boyon.json",
  "scene": "res://engine/mods/scripted_enemy.tscn",
  "code": "code/hopper.luau",
  "health": 40,
  "numbers": { "speed": 0.75, "hop": 4, "damage": 10 }
}
```

`made_from` gives it the Boyon's pictures, its reactions to each weapon and its drops. The `scene` is the one for an enemy whose
behaviour is code, and `numbers` are for that code to ask for.

### 3. Where it stands

A room's file in a mod gives only what it adds or changes:

```json
// rooms/crateria/landing_site.room
{
  "things": {
    "Hopper": { "definition": "enemies/hopper.json", "at": [900, 1100] }
  }
}
```

Its place is in pixels from the room's top left corner, here to the left of Samus's ship. An enemy wakes as it comes into view.

### 4. Its behaviour, as code

```lua
-- code/hopper.luau
--!strict
local Hopper = {}

-- The game calls this once, as the enemy enters its room.
function Hopper.on_enter_room(self)
	self.down = 0
	self.rest = 60
	self.hopping = false
	self:play("idle")
end

-- And this on every update, sixty times a second.
function Hopper.behave(self)
	local way = if self:toward_player() == "left" then -1 else 1
	if self:is_on_ground() and not self.hopping then
		self:walk(way * self:number("speed"))
		self.rest -= 1
		if self.rest <= 0 then
			self.hopping = true
			self.down = -self:number("hop")
			self:play("bouncing")
		end
		return
	end
	self.down = math.min(self.down + 0.1875, 4)
	self:move_across(way)
	if self:move_down(self.down) and self.down > 0 then
		self.hopping = false
		self.down = 0
		self.rest = 60
		self:play("idle")
	end
end

-- What its touch does. Without this it would do the contact_damage of its data.
function Hopper.on_touching_player(self, _part)
	if self.hopping then
		self:strike_player(self:number("damage"))
	end
end

return Hopper
```

- A file of code gives back a table of functions. The game calls each by its name, and does as it always does for one you leave
  out. [The reference](mod-api/reference.md#scripted_enemy) has every one.
- `self` is the enemy. What the game offers is called with a colon, `self:walk(1)`; what is your own is kept in its fields,
  `self.rest`.

### 5. Play it

Start the game with your folder. Nothing is installed:

```
SuperMetroidRebirth.exe --mod="C:\path\to\hopper"
```

Begin a **new** game, as a saved game is played with exactly the mods it was begun with, and it is there at the Landing Site.

## As you work

- **Change a file and see it.** On the **MODS** page in the title's settings, your mod's **READ AGAIN** takes the files as they are now, with no
  restart.
- **When something is wrong,** the game says which mod, which file, which line and what. It reads a mod through before it is
  played: every file, every name one gives, all code.
- **Nothing it reaches is hidden.** [The reference](mod-api/README.md) is written from the game itself, and the game cannot be
  built with anything in it left unexplained.

## Where to go from here

| To | See |
| --- | --- |
| add items, rooms, rules, sounds, a way to play, a page of your own | [Adding to the game](modding-new-things.md) |
| change what is there: pictures, music, words, values | [Making mods](modding.md) |
| give it options, previews and tags, and publish it | [Making mods](modding.md#options) |
| look up a function, a file, a setting or a name | [The reference](mod-api/README.md) |
| read one mod that does each thing | [The Example mod](../Mods/example/1.1.0) |
