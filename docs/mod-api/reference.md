# What the game offers mods' code

Written by `tools/mod-api.ps1` from what the game's classes mark for mods; not to be changed by hand.
[The guide to mods](../modding.md) says how a mod carries code and what each kind of thing is for.

A place, a speed and a distance are numbers of the game's pixels, held to a 65536th; right and down are more.

## enemy

What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `energy()` | whole number | The energy it has left. |
| `most_energy()` | whole number | The energy it began with. |
| `player_position()` | x: number, y: number | Where the player is. |
| `turn_round()` |  | Turns it to face the other way. |
| `move_across(distance)` | boolean, whether it was stopped | Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it. |
| `move_down(distance)` | boolean, whether it was stopped | Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it. |
| `walk(distance)` | boolean, whether it was stopped | Walks it across by `distance`, rightward or, where that is less than nothing, leftward: as move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks stopped it. |
| `is_on_ground()` | boolean | Whether it stands on the room's blocks. |
| `set_shown(shown)` |  | Shows or hides it, as one that blinks is. Only what is seen changes. |
| `restore_energy(amount)` |  | Gives it `amount` of its energy back, up to what it began with. |
| `leave_effect(file, at_x, at_y)` |  | Leaves an effect, the timeline `file`, at `at`. |
| `position()` | x: number, y: number | Where it is, exactly. |
| `set_position(x, y)` |  | Sets it: where it is, exactly. |
| `velocity()` | x: number, y: number | Its speed. |
| `set_velocity(x, y)` |  | Sets it: its speed. |
| `facing()` | one of "left", "right" | The way it faces. |
| `set_facing(facing)` |  | Sets it: the way it faces. `facing` is one of "left", "right". |
| `room()` | room | The room it is in. |
| `status()` | text | The status it is in, by name; empty for none. |
| `status_updates_left()` | whole number | How many more updates the enemy's status lasts; none when it is in no status. |
| `is_dead()` | boolean | Whether it has been destroyed. |
| `updates()` | whole number | How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count. |
| `playing()` | text | The name of the timeline it is showing; empty for none. |
| `animation_is_over()` | boolean | Whether the timeline it is showing, one that does not loop, has played through. |
| `toward_player()` | one of "left", "right" | The side of it the player is on, by whole pixels: left when the player's whole pixel across is less than its own, right otherwise, so right when the two are in the same pixel. |
| `play(name, restart?)` |  | Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for. |
| `fire(shot, at_x, at_y, velocity_x, velocity_y, keeps_part_pixel?)` | shot | Launches one of its shots from `at` at `velocity`, and returns the projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own place lends it, as the cartridge starts nearly everything its enemies launch; with `keeps_part_pixel` it begins exactly there, part of a pixel and all, as a Cacatac's spike does. |
| `sound(sound, priority?)` |  | Asks for a sound, with a priority for a name that does not say its own. `priority` is one of "when_idle", "low", "normal", "high", "essential". |
| `flash_for(updates)` |  | Makes the enemy flash for `updates` updates, as a hit that hurt it does. |
| `be_unhittable_for(updates)` |  | Makes it one no hit can land on for `updates` updates, as after a hit whose reaction says so. |
| `die()` |  | Destroys the enemy: it is recorded as gone and taken out of its room, and it leaves its remains, which play its death and then leave its drop. One with no death to play leaves its drop at once. The death is the one its data gives for what destroyed it. |
| `begin_status(status, updates)` |  | Puts the enemy in a status for a number of updates. Frozen, it stops and blocks and carries: by its solid collider, or, having none, by one the shape of its body. |
| `shake_for(shows)` |  | Shakes the enemy where it is shown: for the next `shows` updates it is shown a pixel to the right or to the left by turns, by its own count of turns. Only what is seen moves: it is met where it is. |
| `strike_player(damage)` | boolean | Strikes the player with the enemy's body for `damage`, as its touch does: they are knocked away from it, unless they are safe from hits or their own body is an attack, which strikes the enemy. Returns whether it hurt them. |

## player

The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `can(ability)` | boolean | Whether the equipment the player has on lets them do `ability`. |
| `owns(equipment)` | boolean | Whether the player owns `equipment`. |
| `grant(equipment)` |  | Gives the player `equipment`, switched on. |
| `amount(what)` | whole number | How much of `what` the player has: "energy", "missiles" and the others their data names. |
| `capacity(what)` | whole number | The most of `what` the player can hold. |
| `add(what, quantity)` |  | Gives the player `quantity` of `what`, up to the most they can hold. |
| `expand(what, by)` |  | Makes the most of `what` the player can hold `by` more, and gives them as much. |
| `spend(what, quantity)` | boolean | Takes `quantity` of `what` from the player, and says whether they had it: where they had not, none is taken. |
| `holds(action)` | boolean | Whether the player holds `action`: "left", "jump", "attack" and the others their bindings name. |
| `pressed(action)` | boolean | Whether the player began to hold `action` on this update. |
| `speed()` | x: number, y: number | The player's speed across and down, an update. |
| `move_across(distance)` | boolean, whether it was stopped | Moves the player across by `distance` as far as the room lets them, and says whether it stopped them: for a state of code's. |
| `move_down(distance)` | boolean, whether it was stopped | Moves the player down by `distance`, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's. |
| `enter_state(file)` |  | Puts the player in the state that is the code `file`, a path in the mod, until it finishes. |
| `position()` | x: number, y: number | Where the player is, exactly. |
| `set_position(x, y)` |  | Sets it: where the player is, exactly. |
| `rise(speed)` |  | Starts the player rising at `speed`. |
| `facing()` | one of "left", "right" | The way the player faces. |
| `set_facing(facing)` |  | Sets it: the way the player faces. `facing` is one of "left", "right". |
| `form()` | text | The form the player's body is in, by name. |
| `room()` | room | The room the player is in. |
| `is_dying()` | boolean | Whether the player is dying: their energy is gone, nothing saved them, and the game plays their death. |
| `is_invincible()` | boolean | Whether the player cannot be hurt just now, having just been hurt. |
| `is_on_ground()` | boolean | Whether the player stands on terrain or a solid. |
| `be_invincible_for(updates)` |  | Makes the player unable to be hurt for `updates` updates, as after a hit. |
| `come_to_rest()` |  | Brings the player's own speed across to rest and makes them steered. A dash is left as it is. |

## shot

Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `end_now()` |  | Ends it where it is, leaving what its data says it leaves. |
| `move_across(distance)` | boolean | Moves it across by `distance`, for one its code moves itself, until the room's blocks are in the way, and says whether they were. |
| `move_down(distance)` | boolean | Moves it down by `distance`, or up where that is less than nothing, for one its code moves itself, until the room's blocks are in the way, and says whether they were. |
| `set_shown(shown)` |  | Shows or hides it, as one that flickers is. Only what is seen changes. |
| `position()` | x: number, y: number | Where it is, exactly. |
| `set_position(x, y)` |  | Sets it: where it is, exactly. |
| `velocity()` | x: number, y: number | Its speed. |
| `set_velocity(x, y)` |  | Sets it: its speed. |
| `room()` | room | The room it is in. |
| `has_ended()` | boolean | Whether it has ended. |
| `age()` | whole number | How many updates it has been in its room. |
| `play_timeline(file)` |  | Starts the projectile on another timeline, by its data file. |

Its code may give:

| Function | Gives | What it does |
| --- | --- | --- |
| `on_launched(self, room)` |  | Called once as the projectile enters its room. |
| `on_cue(self, room, cue)` |  | Called for each cue the projectile's timeline reaches, but a cue of its size, which the projectile takes itself. A projectile of its own class acts on its cues here. |
| `before_travel(self, room)` |  | Called each update before the projectile changes speed and travels. A projectile of its own class acts here. |
| `moves_itself(self)` | boolean | Whether the projectile's own class moves it (in before travel, as by move against terrain), so that its speed carries it nowhere of itself: it then only meets what is where its class left it. Its speed is still its speed, for whatever reads it. |
| `on_met_terrain(self, room)` |  | Called as the projectile is stopped by terrain or a solid, before it ends. |
| `on_ended(self, room)` |  | Called as the projectile ends, after it has left what its settings say it leaves. |

## scripted_enemy

An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its colliders are whatever the definition gives, each with the role of its name.

It has all a [enemy](#enemy) has.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `take_pose(name)` |  | Takes the pose `name` of those its data file gives in its poses: each collider the pose names is put where the pose has it, and every other that any pose names is switched off. |
| `number(name)` | number | The number its data file gives under `name` in its numbers. |

Its code may give:

| Function | Gives | What it does |
| --- | --- | --- |
| `on_enter_room(self)` |  | Called once as the enemy enters its room, after its values are loaded. |
| `behave(self)` |  | This enemy's own behaviour for one update. |
| `while_hurt(self)` |  | Called in its behaviour's place on each turn a hurt holds the behaviour off: what of the enemy goes on while its body flashes. Nothing, unless the enemy says otherwise. |
| `on_cue(self, cue)` |  | Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself: "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far from the view it is, and "not_always_active" ends that. |
| `stops(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)` | boolean | Whether it stops `hit`, a shot that would go on through it, where the shot met `part` of it. |
| `dies_at_once(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)` | boolean | Called when a hit has emptied the enemy's health. An enemy whose death plays out over some updates returns false, takes no more hits, and calls die itself when it is done. |
| `on_hurt(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)` |  | Called when a hit hurt the enemy without destroying it. |
| `on_died(self)` |  | Called as the enemy is destroyed, before it leaves its room. |
| `on_status_began(self, status)` |  | Called as the enemy is put in a status. |
| `on_status_ended(self, status)` |  | Called as a status the enemy was in ends. |
| `while_frozen(self)` |  | Called in its behaviour's place on each turn that begins with it frozen and no hurt holding it, as while hurt is on a turn a hurt holds it: what of the enemy goes on while its body stands frozen. The turn that finds the freeze's time run out is one of them: the freeze has ended by the time this is called on it (is frozen is false), and its behaviour comes back on the turn after. Nothing, unless the enemy says otherwise. |
| `on_touching_player(self, part)` |  | Called each update that a part of the enemy touches the player. The engine's enemy hurts the player with its contact damage; an enemy that does something else to whoever it touches says so here. |
| `on_touched_player(self)` |  | Called when the enemy's touch has hurt the player. |

## scripted_object

A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is.

It has all a [creature](#creature) has.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `number(name)` | number | The number its data file gives under `name` in its numbers. |

Its code may give:

| Function | Gives | What it does |
| --- | --- | --- |
| `on_enter_room(self)` |  | Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up. |
| `on_meet_player(self)` |  | What this object finds of the player on this update (meet player): nothing, unless a kind says so. |
| `behave(self)` |  | This creature's own behaviour for one update. |
| `on_cue(self, cue)` |  | Called for each cue its timeline reaches that is its own. The base acts on one itself: "sound:" and a sound's name asks for that sound. |
| `on_told(self, what)` |  | It is told `what` by a trigger of the room, a rule, or other code. |

## state

A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `player()` | player | The player. |
| `look()` | text | The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise. |
| `set_look(look)` |  | Sets it: the look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise. |
| `finish()` |  | Ends the state as the update ends: the player is at rest, standing or falling, from the next. |

Its code may give:

| Function | Gives | What it does |
| --- | --- | --- |
| `enter(self)` |  | The player has come into the state. |
| `move(self)` |  | One update of the state: what moves the player in it. |
| `exit(self)` |  | The player is leaving the state, finished with or thrown out of it by a hurt. |

## creature

A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain.

It has all a [object](#object) has.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `move_across(distance)` | boolean | Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it. |
| `move_down(distance)` | boolean | Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it. |
| `velocity()` | x: number, y: number | The speed it is moving at, an update. |
| `set_velocity(x, y)` |  | Sets it: the speed it is moving at, an update. |
| `facing()` | one of "left", "right" | The way it faces. |
| `set_facing(facing)` |  | Sets it: the way it faces. `facing` is one of "left", "right". |
| `playing()` | text | The name of the timeline it is showing. |
| `play(name, restart?)` |  | Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for. |
| `sound(sound)` |  | Asks for a sound; an empty name asks for none. |

## room

One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `has_fact(fact)` | boolean | Whether `fact` is recorded in the game's progress. |
| `record_fact(fact)` |  | Records `fact` in the game's progress, which the saved game keeps. |
| `random_below(count)` | whole number | A whole number from 0 up to, and not, `count`, by the game's own chance: a recording played again draws the same. |
| `spawn(definition, name, at_x, at_y)` | enemy | Brings in an enemy made from `definition` at `at`, named `name` in the room. |
| `enemy(name)` | enemy or nil | The enemy named `name` in the room; nil where none is there any more. |
| `object(name)` | object or nil | The thing named `name` in the room that is no enemy; nil where none is. |
| `sequence(name)` | sequence or nil | The sequence named `name` of the room; nil where it has none. |
| `tell(name, what)` |  | Tells the thing named `name` in the room `what`, as a trigger does: a gate to "open", a sequence to "start". |
| `apply_patch(name)` |  | Puts the patch `name` of the room's layout in place. |
| `play_sound(name)` |  | Has the sound `name` heard. |
| `show_message(name)` |  | Has the message `name`, one of the game's words, shown as soon as none is. |
| `size()` | x: number, y: number | The width and height of the room. |
| `view()` | x: number, y: number | The corner of the view at the top left, and what of the room is seen is right of it and below. |
| `path()` | text | The name the world knows the room by: its scene, or for a room made by code, its node's name. |
| `player()` | player | The player. |
| `enemies_killed()` | whole number | How many enemies have been killed in the room since it was set up, counting each time one that comes back is killed. |
| `has_live_enemies()` | boolean | Whether any enemy in the room is alive. |
| `shake(strength, updates, way, reach)` |  | Starts the room shaking: so hard, for so long, thrown which way, and what of it is thrown (its tiles, its backdrops, what its enemies have launched and left). A room with no earthquake of its own is given one. `way` is one of "across", "down", "both". `reach` is one of "tiles", "tiles_and_backdrops", "everything", "backdrops_and_things". |
| `show_backdrops(shown)` |  | Shows or hides the pictures behind the room (its backdrops): a player's scope that sees through the room hides them while it looks, as the cartridge's X-ray shows what it reveals in place of the room's background. A floor (turning floor) is the picture of the room's rock, the cartridge's first layer, which its X-ray keeps, not its background: it stays. |

## object

A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `position()` | x: number, y: number | Where it is, exactly. |
| `set_position(x, y)` |  | Sets it: where it is, exactly. |
| `room()` | room | The room it is in. |
| `is_remembered()` | boolean | Whether progress remembers this thing's fact. |

## sequence

A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `elapsed()` | whole number | How many updates the sequence has played since it started. |
| `room()` | room | The room the sequence is of, from the room's setting up on. |
| `start()` |  | Starts the sequence from the beginning. Starting one that is playing changes nothing. |

Its code may give:

| Function | Gives | What it does |
| --- | --- | --- |
| `on_started(self)` |  | Called as the sequence starts, before its first update is played: as its room is set up, for one that starts by itself, with the player already in the room. What must hold from the first moment is done here. |
| `play(self, room, elapsed)` | boolean | Plays the update that comes `elapsed` updates after the sequence started, and returns whether that was its last. |
| `while_room_held(self, room)` |  | Called in place of an update of the sequence while the room is held still, as under a player's state that stops it: the sequence does not move on, and nothing happens. A sequence with something that goes on all the same, a count kept through held time say, plays that here. |
| `on_told(self, what)` |  | Called when the sequence is told anything but "start". A sequence that knows other words acts on them here. |

## mode

A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `write(name, text, x, y)` |  | Writes `text` in the menus' small lettering, each letter 8 pixels wide, on the screen of 256 by 224 pixels, in place of what was last written as `name`; no text takes it away. |
| `pressed(action)` | boolean | Whether `action` was pressed on this update: "confirm", "cancel", "menu_up", "menu_down" and the rest. |
| `play_sound(name)` |  | Has the sound `name` heard. |
| `record_fact(fact)` |  | Has the game it begins record `fact` as it begins. |
| `grant(equipment)` |  | Has the game it begins begin with `equipment` hers, switched on. |
| `expand(what, by)` |  | Has the game it begins begin with `by` more of `what`, and room for as much. |
| `begin_game(room, entry_point)` |  | Begins its game, in `room` at the entry point `entry_point`, and saves it there. |
| `go_to_title()` |  | Goes to the title, no game begun. |

Its code may give:

| Function | Gives | What it does |
| --- | --- | --- |
| `enter(self)` |  | It has the screen: what it shows is put there. |
| `step(self)` |  | One update of it. |

## page

A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus. Going back, by cancel or BACK, goes to the mod's page again.

It has:

| Function | Gives | What it does |
| --- | --- | --- |
| `add_row(name)` | whole number | Adds a row named `name`, and gives its number, from 1. Rows are added as the page is opened. |
| `set_value(row, value)` |  | Shows `value` beside the row `row`. |
| `say(words)` |  | Says `words` beneath the rows, in place of what it said before. |
| `play_sound(name)` |  | Has the sound `name` heard. |
| `close()` |  | Closes the page. |

Its code may give:

| Function | Gives | What it does |
| --- | --- | --- |
| `enter(self)` |  | The page is opened: its rows are added here. |
| `on_chosen(self, row)` |  | The row `row` was chosen, by the number it was added as. |
| `on_moved_to(self, row)` |  | The cursor has come to the row `row`. |
