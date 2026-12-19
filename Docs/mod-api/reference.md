# What the game offers mods' code

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

A place, a speed and a distance are numbers of the game's pixels, held to a 65536th; right and down are more. Times are in updates, sixty to a second.

| Thing | What it is |
| --- | --- |
| [enemy](#enemy) | What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes. |
| [player](#player) | The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own. |
| [shot](#shot) | Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one. |
| [scripted_enemy](#scripted_enemy) | An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name. |
| [scripted_object](#scripted_object) | A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is. |
| [state](#state) | A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again. |
| [creature](#creature) | A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain. |
| [room](#room) | One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour. |
| [object](#object) | A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods. |
| [sequence](#sequence) | A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names. |
| [job](#job) | Work a way to play's code has done off the game's own thread: one of its functions, run in a state of the code of its own that reaches only what it is given, the worker (mode worker), and the values it was given. The game goes on while it works, so it is not code that hangs the game, whose notice (hung script) would stand over a game that answers: the player stops it by leaving the way to play that ran it (stop), and it fails there as stopped code does. |
| [random](#random) | Chance drawn from a seed: the same seed draws the same numbers, in the same order. |
| [worker](#worker) | What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked. |
| [mode](#mode) | A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may write on a black screen, or add rows as a mod's page does (scripted rows), headed by its name, whose BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the game's own thread (mode job); the game it begins may be laid out anew (mode layout), which is all play reads of it: play never calls the code. |
| [page](#page) | A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again. |
| [scheme](#scheme) | A way to play with the controls that is a mod's code. Its data says which inputs it has; once an update its code is given what each is doing, and gives what the player wants. What you keep in `self` is there on the next update. |

## enemy

What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes.

### enemy: what you can call

#### `self:energy()`

The energy it has left.

**Gives** whole number.

#### `self:most_energy()`

The energy it began with.

**Gives** whole number.

#### `self:player_position()`

Where the player is.

**Gives** x: number, y: number.

#### `self:turn_round()`

Turns it to face the other way.

#### `self:move_across(distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:walk(distance)`

Walks it across by `distance`, rightward or, where that is less than nothing, leftward: as move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:is_on_ground()`

Whether it stands on the room's blocks.

**Gives** boolean.

#### `self:set_shown(shown)`

Shows or hides it, as one that blinks is. Only what is seen changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it, false to hide it. |

#### `self:restore_energy(amount)`

Gives it `amount` of its energy back, up to what it began with.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | whole number | How much energy, a whole number from 0 up. |

#### `self:leave_effect(file, at_x, at_y)`

Leaves an effect, the timeline `file`, at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

#### `self:position()`

Where it is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where it is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it is, exactly. Across. |
| `y` | number | Where it is, exactly. Down. |

#### `self:velocity()`

Its speed.

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: its speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed. Across. |
| `y` | number | Its speed. Down. |

#### `self:facing()`

The way it faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:status()`

The status it is in, by name; empty for none.

**Gives** text.

#### `self:status_updates_left()`

How many more updates the enemy's status lasts; none when it is in no status.

**Gives** whole number.

#### `self:is_dead()`

Whether it has been destroyed.

**Gives** boolean.

#### `self:updates()`

How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count.

**Gives** whole number.

#### `self:playing()`

The name of the timeline it is showing; empty for none.

**Gives** text.

#### `self:animation_is_over()`

Whether the timeline it is showing, one that does not loop, has played through.

**Gives** boolean.

#### `self:toward_player()`

The side of it the player is on, by whole pixels: left when the player's whole pixel across is less than its own, right otherwise, so right when the two are in the same pixel.

**Gives** one of "left", "right".

#### `self:play(name, restart?)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean; may be left out | Whether it begins again where it is the one showing already; it goes on when not given. |

#### `self:fire(shot, at_x, at_y, velocity_x, velocity_y, keeps_part_pixel?)`

Launches one of its shots from `at` at `velocity`, and returns the projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own place lends it, as the cartridge starts nearly everything its enemies launch; with `keeps_part_pixel` it begins exactly there, part of a pixel and all, as a Cacatac's spike does.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room it is launched from. Across. |
| `at_y` | number | Where in the room it is launched from. Down. |
| `velocity_x` | number | Its speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Its speed across and down, in pixels an update. Down. |
| `keeps_part_pixel` | boolean; may be left out | Whether it begins exactly there, and not on the whole pixel; on the whole pixel when not given. |

**Gives** shot: the shot launched. One the room had no place for is in no room: it has ended.

#### `self:sound(sound, priority?)`

Asks for a sound, with a priority for a name that does not say its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `priority` | one of "when_idle", "low", "normal", "high", "essential"; may be left out | How readily it gives way where many of the game's own sounds wait; normal when not given. |

#### `self:flash_for(updates)`

Makes the enemy flash for `updates` updates, as a hit that hurt it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `self:be_unhittable_for(updates)`

Makes it one no hit can land on for `updates` updates, as after a hit whose reaction says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `self:die()`

Destroys the enemy: it is recorded as gone and taken out of its room, and it leaves its remains, which play its death and then leave its drop. One with no death to play leaves its drop at once. The death is the one its data gives for what destroyed it.

#### `self:begin_status(status, updates)`

Puts the enemy in a status for a number of updates. Frozen, it stops and blocks and carries: by its solid collider, or, having none, by one the shape of its body.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name, as "frozen". |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `self:shake_for(shows)`

Shakes the enemy where it is shown: for the next `shows` updates it is shown a pixel to the right or to the left by turns, by its own count of turns. Only what is seen moves: it is met where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows` | whole number | For how many updates, sixty to a second. |

#### `self:strike_player(damage)`

Strikes the player with the enemy's body for `damage`, as its touch does: they are knocked away from it, unless they are safe from hits or their own body is an attack, which strikes the enemy. Returns whether it hurt them.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | The energy it takes before the player's suits lessen it, a whole number from 0 up. |

**Gives** boolean: whether it hurt the player: false where they were safe from hits, or struck the enemy instead.

## player

The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own.

### player: what you can call

#### `self:can(ability)`

Whether the equipment the player has on lets them do `ability`.

| Given | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability, by its name, as "high_jump". |

**Gives** boolean: whether they can.

#### `self:owns(equipment)`

Whether the player owns `equipment`.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "morph_ball". |

**Gives** boolean: whether they own it, switched on or not.

#### `self:grant(equipment)`

Gives the player `equipment`, switched on.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "morph_ball". |

#### `self:amount(what)`

How much of `what` the player has: "energy", "missiles" and the others their data names.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "missiles". |

**Gives** whole number: how much of it they have now.

#### `self:capacity(what)`

The most of `what` the player can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "missiles". |

**Gives** whole number: the most of it they can hold.

#### `self:add(what, quantity)`

Gives the player `quantity` of `what`, up to the most they can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "missiles". |
| `quantity` | whole number | How much is given. |

#### `self:expand(what, by)`

Makes the most of `what` the player can hold `by` more, and gives them as much.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "missiles". |
| `by` | whole number | How many more can be held, and are given. |

#### `self:spend(what, quantity)`

Takes `quantity` of `what` from the player, and says whether they had it: where they had not, none is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "missiles". |
| `quantity` | whole number | How much is taken. |

**Gives** boolean: whether they had it, and it was taken.

#### `self:holds(action)`

Whether the player holds `action`: "left", "jump", "attack" and the others their bindings name.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it is held on this update.

#### `self:pressed(action)`

Whether the player began to hold `action` on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it was pressed on this update and not before.

#### `self:speed()`

The player's speed across and down, an update.

**Gives** x: number, y: number.

#### `self:move_across(distance)`

Moves the player across by `distance` as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `self:move_down(distance)`

Moves the player down by `distance`, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `self:enter_state(file)`

Puts the player in the state that is the code `file`, a path in the mod, until it finishes.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The file of code, by its path in the mod, as "code/lifted.luau". |

#### `self:position()`

Where the player is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where the player is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the player is, exactly. Across. |
| `y` | number | Where the player is, exactly. Down. |

#### `self:rise(speed)`

Starts the player rising at `speed`.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed upward, in pixels an update. |

#### `self:facing()`

The way the player faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way the player faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way the player faces. |

#### `self:form()`

The form the player's body is in, by name.

**Gives** text.

#### `self:room()`

The room the player is in.

**Gives** room.

#### `self:is_dying()`

Whether the player is dying: their energy is gone, nothing saved them, and the game plays their death.

**Gives** boolean.

#### `self:is_invincible()`

Whether the player cannot be hurt just now, having just been hurt.

**Gives** boolean.

#### `self:is_on_ground()`

Whether the player stands on terrain or a solid.

**Gives** boolean.

#### `self:be_invincible_for(updates)`

Makes the player unable to be hurt for `updates` updates, as after a hit.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `self:come_to_rest()`

Brings the player's own speed across to rest and makes them steered. A dash is left as it is.

## shot

Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one.

### shot: what you can call

#### `self:end_now()`

Ends it where it is, leaving what its data says it leaves.

#### `self:move_across(distance)`

Moves it across by `distance`, for one its code moves itself, until the room's blocks are in the way, and says whether they were.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, for one its code moves itself, until the room's blocks are in the way, and says whether they were.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:set_shown(shown)`

Shows or hides it, as one that flickers is. Only what is seen changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it, false to hide it. |

#### `self:position()`

Where it is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where it is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it is, exactly. Across. |
| `y` | number | Where it is, exactly. Down. |

#### `self:velocity()`

Its speed.

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: its speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed. Across. |
| `y` | number | Its speed. Down. |

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:has_ended()`

Whether it has ended.

**Gives** boolean.

#### `self:age()`

How many updates it has been in its room.

**Gives** whole number.

#### `self:play_timeline(file)`

Starts the projectile on another timeline, by its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |

### shot: what your code may give

#### `on_launched(self, room)`

Called once as the projectile enters its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters. |

#### `on_cue(self, room, cue)`

Called for each cue the projectile's timeline reaches, but a cue of its size, which the projectile takes itself. A projectile of its own class acts on its cues here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `before_travel(self, room)`

Called each update before the projectile changes speed and travels. A projectile of its own class acts here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `moves_itself(self)`

Whether the projectile's own class moves it (in before travel, as by move against terrain), so that its speed carries it nowhere of itself: it then only meets what is where its class left it. Its speed is still its speed, for whatever reads it.

**Gives** boolean.

#### `on_met_terrain(self, room)`

Called as the projectile is stopped by terrain or a solid, before it ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `on_ended(self, room)`

Called as the projectile ends, after it has left what its settings say it leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

## scripted_enemy

An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name.

It has all a [enemy](#enemy) has.

### scripted_enemy: what you can call

#### `self:take_pose(name)`

Takes the pose `name` of those its data file gives in its `poses`: each collider the pose names is put where the pose has it, and every other that any pose names is switched off.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The pose, by its name among the definition's `poses`. |

#### `self:number(name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.

### scripted_enemy: what your code may give

#### `on_enter_room(self)`

Called once as the enemy enters its room, after its values are loaded.

#### `behave(self)`

This enemy's own behaviour for one update.

#### `while_hurt(self)`

Called in its behaviour's place on each turn a hurt holds the behaviour off: what of the enemy goes on while its body flashes. Nothing, unless the enemy says otherwise.

#### `on_cue(self, cue)`

Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself: "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far from the view it is, and "not_always_active" ends that.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `stops(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Whether it stops `hit`, a shot that would go on through it, where the shot met `part` of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider of the enemy's it met, by its name. |

**Gives** boolean: true to stop the shot there, false to let it go on.

#### `dies_at_once(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Called when a hit has emptied the enemy's health. An enemy whose death plays out over some updates returns false, takes no more hits, and calls die itself when it is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: true to die now, false to be dead only once `die` is called.

#### `on_hurt(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Called when a hit hurt the enemy without destroying it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider of the enemy's it met, by its name. |

#### `on_died(self)`

Called as the enemy is destroyed, before it leaves its room.

#### `on_status_began(self, status)`

Called as the enemy is put in a status.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `on_status_ended(self, status)`

Called as a status the enemy was in ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `while_frozen(self)`

Called in its behaviour's place on each turn that begins with it frozen and no hurt holding it, as while hurt is on a turn a hurt holds it: what of the enemy goes on while its body stands frozen. The turn that finds the freeze's time run out is one of them: the freeze has ended by the time this is called on it (is frozen is false), and its behaviour comes back on the turn after. Nothing, unless the enemy says otherwise.

#### `on_touching_player(self, part)`

Called each update that a part of the enemy touches the player. The engine's enemy hurts the player with its contact damage; an enemy that does something else to whoever it touches says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The collider of the enemy's that touches the player, by its name. |

#### `on_touched_player(self)`

Called when the enemy's touch has hurt the player.

## scripted_object

A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is.

It has all a [creature](#creature) has.

### scripted_object: what you can call

#### `self:number(name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.

### scripted_object: what your code may give

#### `on_enter_room(self)`

Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up.

#### `on_meet_player(self)`

What this object finds of the player on this update (meet player): nothing, unless a kind says so.

#### `behave(self)`

This creature's own behaviour for one update.

#### `on_cue(self, cue)`

Called for each cue its timeline reaches that is its own. The base acts on one itself: "sound:" and a sound's name asks for that sound.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `on_told(self, what)`

It is told `what` by a trigger of the room, a rule, or other code.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

## state

A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again.

### state: what you can call

#### `self:player()`

The player.

**Gives** player.

#### `self:look()`

The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.

**Gives** text.

#### `self:set_look(look)`

Sets it: the look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise. |

#### `self:finish()`

Ends the state as the update ends: the player is at rest, standing or falling, from the next.

### state: what your code may give

#### `enter(self)`

The player has come into the state.

#### `move(self)`

One update of the state: what moves the player in it.

#### `exit(self)`

The player is leaving the state, finished with or thrown out of it by a hurt.

## creature

A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain.

It has all a [object](#object) has.

### creature: what you can call

#### `self:move_across(distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:velocity()`

The speed it is moving at, an update.

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: the speed it is moving at, an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it is moving at, an update. Across. |
| `y` | number | The speed it is moving at, an update. Down. |

#### `self:facing()`

The way it faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |

#### `self:playing()`

The name of the timeline it is showing.

**Gives** text.

#### `self:play(name, restart?)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean; may be left out | Whether it begins again where it is the one showing already; it goes on when not given. |

#### `self:sound(sound)`

Asks for a sound; an empty name asks for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

## room

One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour.

### room: what you can call

#### `self:has_fact(fact)`

Whether `fact` is recorded in the game's progress.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact, by its name: the game's own or one of your own. |

**Gives** boolean: whether it is recorded.

#### `self:record_fact(fact)`

Records `fact` in the game's progress, which the saved game keeps.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact, by its name. Begin your own with your mod's name, so that no other mod's is the same. |

#### `self:random_below(count)`

A whole number from 0 up to, and not, `count`, by the game's own chance: a recording played again draws the same.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many numbers there are to draw from, 1 or more. |

**Gives** whole number: the number drawn.

#### `self:spawn(definition, name, at_x, at_y)`

Brings in an enemy made from `definition` at `at`, named `name` in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `definition` | text | The enemy's definition, by its path, as "enemies/multiviola.json". |
| `name` | text | What the room knows it by; no other thing in the room has it. |
| `at_x` | number | Where in the room it comes in. Across. |
| `at_y` | number | Where in the room it comes in. Down. |

**Gives** enemy: the enemy.

#### `self:enemy(name)`

The enemy named `name` in the room; nil where none is there any more.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name in the room's file, or the one it was brought in by. |

**Gives** enemy or nil: the enemy, or nil.

#### `self:object(name)`

The thing named `name` in the room that is no enemy; nil where none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name in the room's file. |

**Gives** object or nil: the thing, or nil.

#### `self:sequence(name)`

The sequence named `name` of the room; nil where it has none.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name in the room's file. |

**Gives** sequence or nil: the sequence, or nil.

#### `self:tell(name, what)`

Tells the thing named `name` in the room `what`, as a trigger does: a gate to "open", a sequence to "start".

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name of what is told, in the room's file. It is an error where the room has no such thing that can be told. |
| `what` | text | The word it is told. |

#### `self:apply_patch(name)`

Puts the patch `name` of the room's layout in place.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The patch, by its name in the room's layout. |

#### `self:play_sound(name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `self:show_message(name)`

Has the message `name`, one of the game's words, shown as soon as none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The message, by its name among the words of `languages/`. |

#### `self:size()`

The width and height of the room.

**Gives** x: number, y: number.

#### `self:view()`

The corner of the view at the top left, and what of the room is seen is right of it and below.

**Gives** x: number, y: number.

#### `self:path()`

The name the world knows the room by: its scene, or for a room made by code, its node's name.

**Gives** text.

#### `self:player()`

The player.

**Gives** player.

#### `self:enemies_killed()`

How many enemies have been killed in the room since it was set up, counting each time one that comes back is killed.

**Gives** whole number.

#### `self:has_live_enemies()`

Whether any enemy in the room is alive.

**Gives** boolean.

#### `self:shake(strength, updates, way, reach)`

Starts the room shaking: so hard, for so long, thrown which way, and what of it is thrown (its tiles, its backdrops, what its enemies have launched and left). A room with no earthquake of its own is given one.

| Given | Written as | What it is |
| --- | --- | --- |
| `strength` | whole number | How hard, in pixels it is thrown. |
| `updates` | whole number | For how many updates, sixty to a second. |
| `way` | one of "across", "down", "both" | Which way it is thrown. |
| `reach` | one of "tiles", "tiles_and_backdrops", "everything", "backdrops_and_things" | What of the room is thrown. |

#### `self:show_backdrops(shown)`

Shows or hides the pictures behind the room (its backdrops): a player's scope that sees through the room hides them while it looks, as the cartridge's X-ray shows what it reveals in place of the room's background. A floor (turning floor) is the picture of the room's rock, the cartridge's first layer, which its X-ray keeps, not its background: it stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show them, false to hide them. |

## object

A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods.

### object: what you can call

#### `self:position()`

Where it is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where it is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it is, exactly. Across. |
| `y` | number | Where it is, exactly. Down. |

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:is_remembered()`

Whether progress remembers this thing's fact.

**Gives** boolean.

## sequence

A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names.

### sequence: what you can call

#### `self:elapsed()`

How many updates the sequence has played since it started.

**Gives** whole number.

#### `self:room()`

The room the sequence is of, from the room's setting up on.

**Gives** room.

#### `self:start()`

Starts the sequence from the beginning. Starting one that is playing changes nothing.

### sequence: what your code may give

#### `on_started(self)`

Called as the sequence starts, before its first update is played: as its room is set up, for one that starts by itself, with the player already in the room. What must hold from the first moment is done here.

#### `play(self, room, elapsed)`

Plays the update that comes `elapsed` updates after the sequence started, and returns whether that was its last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |
| `elapsed` | whole number | How many updates have gone by since it started: none on its first. |

**Gives** boolean: true once it is over.

#### `while_room_held(self, room)`

Called in place of an update of the sequence while the room is held still, as under a player's state that stops it: the sequence does not move on, and nothing happens. A sequence with something that goes on all the same, a count kept through held time say, plays that here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |

#### `on_told(self, what)`

Called when the sequence is told anything but "start". A sequence that knows other words acts on them here.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

## job

Work a way to play's code has done off the game's own thread: one of its functions, run in a state of the code of its own that reaches only what it is given, the worker (mode worker), and the values it was given. The game goes on while it works, so it is not code that hangs the game, whose notice (hung script) would stand over a game that answers: the player stops it by leaving the way to play that ran it (stop), and it fails there as stopped code does.

### job: what you can call

#### `self:is_done()`

Whether it is done: its function has given its result, or failed.

**Gives** boolean: whether it is done.

#### `self:result()`

What its function gave, once it is done; where it failed, it fails here as it did.

**Gives** any value: the first value its function gave; nil for none.

## random

Chance drawn from a seed: the same seed draws the same numbers, in the same order.

### random: what you can call

#### `self:below(count)`

A whole number from 0 up to, and not, `count`.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many numbers there are to draw from, 1 or more. |

**Gives** whole number: the number drawn.

## worker

What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked.

### worker: what you can call

#### `self:read_data(path)`

A data file of the content, as the mods switched on lay it, read as a table.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The file, by its path, as "randomizer/logic.json". |

**Gives** any value: what it holds: an object as a table by its names, an array as one by 1 to its count.

#### `self:world()`

The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.

**Gives** table, a World: the world.

#### `self:random(seed)`

Chance drawn from `seed`: the same seed draws the same numbers.

| Given | Written as | What it is |
| --- | --- | --- |
| `seed` | whole number | What the numbers are drawn from. |

**Gives** random: what draws them.

#### `self:seconds_spent()`

How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the Randomizer's seconds out on a phone before it had worked them.

**Gives** number: the seconds.

## mode

A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may write on a black screen, or add rows as a mod's page does (scripted rows), headed by its name, whose BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the game's own thread (mode job); the game it begins may be laid out anew (mode layout), which is all play reads of it: play never calls the code.

### mode: what you can call

#### `self:write(name, text, x, y)`

Writes `text` in the menus' small lettering, each letter 8 pixels wide, on the screen of 256 by 224 pixels, in place of what was last written as `name`; no text takes it away.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | What this writing is known by, to write over it or take it away later. |
| `text` | text | What is written; empty to take it away. |
| `x` | whole number | Where its left edge is, in pixels from the screen's left. |
| `y` | whole number | Where its top edge is, in pixels from the screen's top. |

#### `self:add_row(name)`

Adds a row named `name`, and gives its number, from 1. Rows are added as the way to play has the screen, and BACK is put beneath them.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words of the row. |

**Gives** whole number: the row's number, the first being 1.

#### `self:set_value(row, value)`

Shows `value` beside the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `value` | text | What is shown. |

#### `self:say(words)`

Says `words` beneath the rows, in place of what it said before.

| Given | Written as | What it is |
| --- | --- | --- |
| `words` | text | What is said; empty for nothing. |

#### `self:words(name)`

The game's words named `name`, in the player's language: the game's own, or a mod's (its `languages` folder).

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words' name, as "menu_back". |

**Gives** text: the words.

#### `self:pressed(action)`

Whether `action` was pressed on this update: "confirm", "cancel", "menu_up", "menu_down" and the rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "confirm". |

**Gives** boolean: whether it was pressed on this update and not before.

#### `self:play_sound(name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `self:read_data(path)`

A data file of the content, as the mods switched on lay it, read as a table.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The file, by its path, as "randomizer/logic.json". |

**Gives** any value: what it holds: an object as a table by its names, an array as one by 1 to its count.

#### `self:world()`

The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.

**Gives** table, a World: the world.

#### `self:random(seed?)`

Chance drawn from `seed`: the same seed draws the same numbers. With none, from a seed of the game's own, another each time.

| Given | Written as | What it is |
| --- | --- | --- |
| `seed` | whole number; may be left out | What the numbers are drawn from. |

**Gives** random: what draws them.

#### `self:run_job(function, given)`

Runs `function` off the game's own thread, in a state of the code of its own, given the worker (what it reaches of the game: data files, the world and chance) and then `given`. It goes on while this does, and the game answers meanwhile; leaving this way to play stops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `function` | any value | The function, one its file returns: that state finds it there. |
| `given` | any values, as many as are given | What it is given after the worker: numbers, booleans, text and tables of them. |

**Gives** job: the job, which says when it is done and what it gave.

#### `self:record_fact(fact)`

Has the game it begins record `fact` as it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact, by its name: the game's own or one of your own. |

#### `self:grant(equipment)`

Has the game it begins begin with `equipment` hers, switched on.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "morph_ball". |

#### `self:expand(what, by)`

Has the game it begins begin with `by` more of `what`, and room for as much.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "missiles". |
| `by` | whole number | How many more can be held, and are given. |

#### `self:begin_game(room, entry_point, layout?)`

Begins its game, in `room` at the entry point `entry_point`, and saves it there: in the world as authored, or as `layout` lays it out, which must say where every exit of the world leads, what lies at every place an item does and where every room lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | text | The room's file, by its path, as "rooms/crateria/landing_site.room". |
| `entry_point` | text | The way in, by its name in that room. |
| `layout` | table, a Layout; may be left out | The world laid out anew; nil for the world as authored. |

#### `self:begin_new_game()`

Begins the game itself, in the world as authored, as a new game of it begins: with its opening, unless its data has it begin elsewhere; with the facts recorded so far.

#### `self:go_to_title()`

Goes to the title, no game begun.

### mode: what your code may give

#### `enter(self)`

It has the screen: what it shows is put there, and its rows added.

#### `step(self)`

One update of it.

#### `on_chosen(self, row)`

The row `row` was chosen, by the number it was added as.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `on_moved_to(self, row)`

The cursor has come to the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

## page

A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again.

### page: what you can call

#### `self:add_row(name)`

Adds a row named `name`, and gives its number, from 1. Rows are added as the page is opened.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The words of the row. |

**Gives** whole number: the row's number, the first being 1.

#### `self:set_value(row, value)`

Shows `value` beside the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, as it was given when the row was added. |
| `value` | text | What is shown. |

#### `self:say(words)`

Says `words` beneath the rows, in place of what it said before.

| Given | Written as | What it is |
| --- | --- | --- |
| `words` | text | What is said; empty for nothing. |

#### `self:play_sound(name)`

Has the sound `name` heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |

#### `self:close()`

Closes the page.

### page: what your code may give

#### `enter(self)`

The page is opened: its rows are added here.

#### `on_chosen(self, row)`

The row `row` was chosen, by the number it was added as.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

#### `on_moved_to(self, row)`

The cursor has come to the row `row`.

| Given | Written as | What it is |
| --- | --- | --- |
| `row` | whole number | The row's number, the first being 1. |

## scheme

A way to play with the controls that is a mod's code. Its data says which inputs it has; once an update its code is given what each is doing, and gives what the player wants. What you keep in `self` is there on the next update.

### scheme: what your code gives

```lua
-- What an input of the scheme is doing: whether it is down, whether it went down on this update, and for a stick how far it is pulled each way, from -1 to 1, right and down being more.
export type SchemeInput = { held: boolean, pressed: boolean, x: number, y: number }

-- What the player wants, by the names of the game's intents: an input passed on as it is, or true or false. One left out is not answered.
export type SchemeIntents = { [string]: SchemeInput | boolean }

-- Samus as she stands as the update's input is read (#5254): her state ("standing", "crouching", "spin_jumping" and the rest, "" with no one in play), her form, her aim ("forward", "up", "down", "diagonal_up" or "diagonal_down"), the way she faces ("left" or "right"), whether she is on the ground, in another's hands or boosting, whether she may crawl, which she needs to roll up, the item in her hand ("" for none), whether she spins toward a wall within reach, and whether play is held to the cartridge's.
export type SchemeSituation = { state: string, form: string, aim: string, facing: string, on_ground: boolean, in_anothers_hands: boolean, boosting: boolean, may_crawl: boolean, in_hand: string, spins_toward_wall: boolean, held_to_cartridge: boolean }

-- The player's settings of the controls (#5253): the control style and the touch screen's scheme, how solid the touch controls are, the sticks' deadzone and diagonal, AUTO RUN, MOONWALK, HAPTICS and BACKGROUND INPUT.
export type SchemeConfiguration = { control_style: string, touch_scheme: string, touch_opacity: number, deadzone: number, diagonal: number, auto_run: boolean, moonwalk: boolean, haptics: boolean, background_input: boolean }

-- What the code of a control scheme gives.
export type SchemeCode = {
    -- One update: what the player wants, by what the scheme's own inputs are doing, each by its name. One the scheme does not declare is an error to ask for.
    -- It is given Samus as she stands and the player's settings of the controls too, and what it answers is settled into what Samus does as the game's own schemes' answers are: AUTO RUN and MOONWALK by the player's settings, unless it answers auto_run or no_moonwalk.
    step: (self: Scheme, inputs: { [string]: SchemeInput }, situation: SchemeSituation, configuration: SchemeConfiguration) -> SchemeIntents,
    [string]: any,
}
```
