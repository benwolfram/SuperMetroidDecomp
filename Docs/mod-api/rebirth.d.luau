--!strict
-- The things of the game a mod's code knows, and the functions it may give for each. Written by tools/mod-api.ps1
-- from what the game's classes mark for mods; not to be changed by hand.

-- A cell of a map, as a column and a row.
export type Cell = {
    -- 
    x: number,
    -- 
    y: number,
}

-- Where Samus arriving through an exit is held across her screen in a layout (clamps, arrival clamp).
export type Clamp = {
    -- 
    room: string,
    -- 
    exit: string,
    -- 
    least: number,
    -- 
    most: number,
}

-- The escape from Zebes in a layout (escape, layout escape).
export type Escape = {
    -- 
    records_as_it_begins: {string},
    -- 
    stations_save: boolean,
    -- 
    beam_also_carries: {string},
    -- 
    time: number?,
}

-- An exit of the world (mode world): a door, or another way out of a room, as a fall through sand.
export type Exit = {
    -- 
    room: string,
    -- 
    name: string,
    -- 
    leads_to_room: string?,
    -- 
    leads_to_exit: string?,
    -- 
    way: "right" | "left" | "down" | "up"?,
    -- 
    samus_step: number,
    -- 
    caps: {string},
    -- 
    cell_at: Cell?,
    -- 
    left_from: Cell?,
}

-- What stands at an exit in a layout (heads, exit head).
export type Head = {
    -- 
    room: string,
    -- 
    exit: string,
    -- 
    data_file: string,
    -- 
    remembered_as: string,
    -- 
    plain_once: string,
    -- 
    scene_holds: boolean,
}

-- A place an item lies, and the item type that lies there.
export type ItemPlace = {
    -- 
    place: string,
    -- 
    type: string,
}

-- What an item type gives the one who takes it.
export type ItemType = {
    -- 
    file: string,
    -- 
    grants_equipment: string,
    -- 
    expands: string,
    -- 
    expands_by: number,
}

-- Where an area lies on one map of the world (joined at): how far its own map's cells are moved there.
export type Joined = {
    -- 
    area: string,
    -- 
    x: number,
    -- 
    y: number,
}

-- The world laid out anew, as a way to play's code gives it as its game begins: what play reads of it (world layout). The game reads only this, and never calls the code during play.
export type Layout = {
    -- 
    leads: {Lead},
    -- 
    items: {ItemPlace},
    -- 
    places: {Place},
    -- 
    joined_at: {Joined}?,
    -- 
    shapes: {Shape}?,
    -- 
    heads: {Head}?,
    -- 
    clamps: {Clamp}?,
    -- 
    objectives: {Objective}?,
    -- 
    escape: Escape?,
}

-- Where an exit leads in a layout (mode layout).
export type Lead = {
    -- 
    room: string,
    -- 
    exit: string,
    -- 
    to_room: string?,
    -- 
    to_exit: string?,
}

-- An objective of a layout (objectives, layout objective).
export type Objective = {
    -- 
    done: string,
    -- 
    words: string,
    -- 
    kind: string,
    -- 
    room: string,
    -- 
    cells: {Cell},
}

-- Where a room lies on the maps in a layout (mode layout).
export type Place = {
    -- 
    room: string,
    -- 
    area: string,
    -- 
    map_x: number,
    -- 
    map_y: number,
}

-- A room of the world (mode world).
export type Room = {
    -- 
    scene: string,
    -- 
    area: string,
    -- 
    map_x: number,
    -- 
    map_y: number,
    -- 
    cell_width: number,
    -- 
    cell_height: number,
    -- 
    cells: {Cell},
}

-- The cells a room takes in a layout (shapes).
export type Shape = {
    -- 
    room: string,
    -- 
    cells: {Cell},
}

-- The world as its rooms' scenes give it, as a way to play's code reads it`): its rooms, its exits, the places items lie and what each item type gives. Read-only: code that lays the world out anew gives the game a layout (mode layout).
export type World = {
    -- 
    rooms: {Room},
    -- 
    exits: {Exit},
    -- 
    item_places: {ItemPlace},
    -- 
    item_types: {ItemType},
}

-- What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes.
export type Enemy = {
    -- The energy it has left.
    energy: (self: Enemy) -> number,
    -- The energy it began with.
    most_energy: (self: Enemy) -> number,
    -- Where the player is.
    player_position: (self: Enemy) -> (number, number),
    -- Turns it to face the other way.
    turn_round: (self: Enemy) -> (),
    -- Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    move_across: (self: Enemy, distance: number) -> boolean,
    -- Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether the room's blocks stopped it short.
    move_down: (self: Enemy, distance: number) -> boolean,
    -- Walks it across by `distance`, rightward or, where that is less than nothing, leftward: as move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks stopped it.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    walk: (self: Enemy, distance: number) -> boolean,
    -- Whether it stands on the room's blocks.
    is_on_ground: (self: Enemy) -> boolean,
    -- Shows or hides it, as one that blinks is. Only what is seen changes.
    --   shown: True to show it, false to hide it.
    set_shown: (self: Enemy, shown: boolean) -> (),
    -- Gives it `amount` of its energy back, up to what it began with.
    --   amount: How much energy, a whole number from 0 up.
    restore_energy: (self: Enemy, amount: number) -> (),
    -- Leaves an effect, the timeline `file`, at `at`.
    --   file: The timeline's data file, by its path, as "effects/dud_shot.json".
    --   at_x: Where in the room it is left. Across.
    --   at_y: Where in the room it is left. Down.
    leave_effect: (self: Enemy, file: string, at_x: number, at_y: number) -> (),
    -- Where it is, exactly.
    position: (self: Enemy) -> (number, number),
    -- Sets it: where it is, exactly.
    --   x: Where it is, exactly. Across.
    --   y: Where it is, exactly. Down.
    set_position: (self: Enemy, x: number, y: number) -> (),
    -- Its speed.
    velocity: (self: Enemy) -> (number, number),
    -- Sets it: its speed.
    --   x: Its speed. Across.
    --   y: Its speed. Down.
    set_velocity: (self: Enemy, x: number, y: number) -> (),
    -- The way it faces.
    facing: (self: Enemy) -> "left" | "right",
    -- Sets it: the way it faces.
    --   facing: The way it faces.
    set_facing: (self: Enemy, facing: "left" | "right") -> (),
    -- The room it is in.
    room: (self: Enemy) -> Room,
    -- The status it is in, by name; empty for none.
    status: (self: Enemy) -> string,
    -- How many more updates the enemy's status lasts; none when it is in no status.
    status_updates_left: (self: Enemy) -> number,
    -- Whether it has been destroyed.
    is_dead: (self: Enemy) -> boolean,
    -- How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count.
    updates: (self: Enemy) -> number,
    -- The name of the timeline it is showing; empty for none.
    playing: (self: Enemy) -> string,
    -- Whether the timeline it is showing, one that does not loop, has played through.
    animation_is_over: (self: Enemy) -> boolean,
    -- The side of it the player is on, by whole pixels: left when the player's whole pixel across is less than its own, right otherwise, so right when the two are in the same pixel.
    toward_player: (self: Enemy) -> "left" | "right",
    -- Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.
    --   name: The timeline, by its name among the definition's `timelines`.
    --   restart: Whether it begins again where it is the one showing already; it goes on when not given.
    play: (self: Enemy, name: string, restart: boolean?) -> (),
    -- Launches one of its shots from `at` at `velocity`, and returns the projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own place lends it, as the cartridge starts nearly everything its enemies launch; with `keeps_part_pixel` it begins exactly there, part of a pixel and all, as a Cacatac's spike does.
    --   shot: The shot, by its name among the definition's `shots`.
    --   at_x: Where in the room it is launched from. Across.
    --   at_y: Where in the room it is launched from. Down.
    --   velocity_x: Its speed across and down, in pixels an update. Across.
    --   velocity_y: Its speed across and down, in pixels an update. Down.
    --   keeps_part_pixel: Whether it begins exactly there, and not on the whole pixel; on the whole pixel when not given.
    --   Gives: The shot launched. One the room had no place for is in no room: it has ended.
    fire: (self: Enemy, shot: string, at_x: number, at_y: number, velocity_x: number, velocity_y: number, keeps_part_pixel: boolean?) -> Shot,
    -- Asks for a sound, with a priority for a name that does not say its own.
    --   sound: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    --   priority: How readily it gives way where many of the game's own sounds wait; normal when not given.
    sound: (self: Enemy, sound: string, priority: "when_idle" | "low" | "normal" | "high" | "essential"?) -> (),
    -- Makes the enemy flash for `updates` updates, as a hit that hurt it does.
    --   updates: For how many updates, sixty to a second.
    flash_for: (self: Enemy, updates: number) -> (),
    -- Makes it one no hit can land on for `updates` updates, as after a hit whose reaction says so.
    --   updates: For how many updates, sixty to a second; 0 ends it.
    be_unhittable_for: (self: Enemy, updates: number) -> (),
    -- Destroys the enemy: it is recorded as gone and taken out of its room, and it leaves its remains, which play its death and then leave its drop. One with no death to play leaves its drop at once. The death is the one its data gives for what destroyed it.
    die: (self: Enemy) -> (),
    -- Puts the enemy in a status for a number of updates. Frozen, it stops and blocks and carries: by its solid collider, or, having none, by one the shape of its body.
    --   status: The status, by its name, as "frozen".
    --   updates: For how many updates, sixty to a second.
    begin_status: (self: Enemy, status: string, updates: number) -> (),
    -- Shakes the enemy where it is shown: for the next `shows` updates it is shown a pixel to the right or to the left by turns, by its own count of turns. Only what is seen moves: it is met where it is.
    --   shows: For how many updates, sixty to a second.
    shake_for: (self: Enemy, shows: number) -> (),
    -- Strikes the player with the enemy's body for `damage`, as its touch does: they are knocked away from it, unless they are safe from hits or their own body is an attack, which strikes the enemy. Returns whether it hurt them.
    --   damage: The energy it takes before the player's suits lessen it, a whole number from 0 up.
    --   Gives: Whether it hurt the player: false where they were safe from hits, or struck the enemy instead.
    strike_player: (self: Enemy, damage: number) -> boolean,
    [string]: any,
}

-- The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own.
export type Player = {
    -- Whether the equipment the player has on lets them do `ability`.
    --   ability: The ability, by its name, as "high_jump".
    --   Gives: Whether they can.
    can: (self: Player, ability: string) -> boolean,
    -- Whether the player owns `equipment`.
    --   equipment: The equipment, by its name, as "morph_ball".
    --   Gives: Whether they own it, switched on or not.
    owns: (self: Player, equipment: string) -> boolean,
    -- Gives the player `equipment`, switched on.
    --   equipment: The equipment, by its name, as "morph_ball".
    grant: (self: Player, equipment: string) -> (),
    -- How much of `what` the player has: "energy", "missiles" and the others their data names.
    --   what: The amount, by its name, as "missiles".
    --   Gives: How much of it they have now.
    amount: (self: Player, what: string) -> number,
    -- The most of `what` the player can hold.
    --   what: The amount, by its name, as "missiles".
    --   Gives: The most of it they can hold.
    capacity: (self: Player, what: string) -> number,
    -- Gives the player `quantity` of `what`, up to the most they can hold.
    --   what: The amount, by its name, as "missiles".
    --   quantity: How much is given.
    add: (self: Player, what: string, quantity: number) -> (),
    -- Makes the most of `what` the player can hold `by` more, and gives them as much.
    --   what: The amount, by its name, as "missiles".
    --   by: How many more can be held, and are given.
    expand: (self: Player, what: string, by: number) -> (),
    -- Takes `quantity` of `what` from the player, and says whether they had it: where they had not, none is taken.
    --   what: The amount, by its name, as "missiles".
    --   quantity: How much is taken.
    --   Gives: Whether they had it, and it was taken.
    spend: (self: Player, what: string, quantity: number) -> boolean,
    -- Whether the player holds `action`: "left", "jump", "attack" and the others their bindings name.
    --   action: The action, by its name, as "jump".
    --   Gives: Whether it is held on this update.
    holds: (self: Player, action: string) -> boolean,
    -- Whether the player began to hold `action` on this update.
    --   action: The action, by its name, as "jump".
    --   Gives: Whether it was pressed on this update and not before.
    pressed: (self: Player, action: string) -> boolean,
    -- The player's speed across and down, an update.
    speed: (self: Player) -> (number, number),
    -- Moves the player across by `distance` as far as the room lets them, and says whether it stopped them: for a state of code's.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether something stopped them short.
    move_across: (self: Player, distance: number) -> boolean,
    -- Moves the player down by `distance`, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether something stopped them short.
    move_down: (self: Player, distance: number) -> boolean,
    -- Puts the player in the state that is the code `file`, a path in the mod, until it finishes.
    --   file: The file of code, by its path in the mod, as "code/lifted.luau".
    enter_state: (self: Player, file: string) -> (),
    -- Where the player is, exactly.
    position: (self: Player) -> (number, number),
    -- Sets it: where the player is, exactly.
    --   x: Where the player is, exactly. Across.
    --   y: Where the player is, exactly. Down.
    set_position: (self: Player, x: number, y: number) -> (),
    -- Starts the player rising at `speed`.
    --   speed: The speed upward, in pixels an update.
    rise: (self: Player, speed: number) -> (),
    -- The way the player faces.
    facing: (self: Player) -> "left" | "right",
    -- Sets it: the way the player faces.
    --   facing: The way the player faces.
    set_facing: (self: Player, facing: "left" | "right") -> (),
    -- The form the player's body is in, by name.
    form: (self: Player) -> string,
    -- The room the player is in.
    room: (self: Player) -> Room,
    -- Whether the player is dying: their energy is gone, nothing saved them, and the game plays their death.
    is_dying: (self: Player) -> boolean,
    -- Whether the player cannot be hurt just now, having just been hurt.
    is_invincible: (self: Player) -> boolean,
    -- Whether the player stands on terrain or a solid.
    is_on_ground: (self: Player) -> boolean,
    -- Makes the player unable to be hurt for `updates` updates, as after a hit.
    --   updates: For how many updates, sixty to a second; 0 ends it.
    be_invincible_for: (self: Player, updates: number) -> (),
    -- Brings the player's own speed across to rest and makes them steered. A dash is left as it is.
    come_to_rest: (self: Player) -> (),
    [string]: any,
}

-- Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one.
export type Shot = {
    -- Ends it where it is, leaving what its data says it leaves.
    end_now: (self: Shot) -> (),
    -- Moves it across by `distance`, for one its code moves itself, until the room's blocks are in the way, and says whether they were.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    move_across: (self: Shot, distance: number) -> boolean,
    -- Moves it down by `distance`, or up where that is less than nothing, for one its code moves itself, until the room's blocks are in the way, and says whether they were.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether the room's blocks stopped it short.
    move_down: (self: Shot, distance: number) -> boolean,
    -- Shows or hides it, as one that flickers is. Only what is seen changes.
    --   shown: True to show it, false to hide it.
    set_shown: (self: Shot, shown: boolean) -> (),
    -- Where it is, exactly.
    position: (self: Shot) -> (number, number),
    -- Sets it: where it is, exactly.
    --   x: Where it is, exactly. Across.
    --   y: Where it is, exactly. Down.
    set_position: (self: Shot, x: number, y: number) -> (),
    -- Its speed.
    velocity: (self: Shot) -> (number, number),
    -- Sets it: its speed.
    --   x: Its speed. Across.
    --   y: Its speed. Down.
    set_velocity: (self: Shot, x: number, y: number) -> (),
    -- The room it is in.
    room: (self: Shot) -> Room,
    -- Whether it has ended.
    has_ended: (self: Shot) -> boolean,
    -- How many updates it has been in its room.
    age: (self: Shot) -> number,
    -- Starts the projectile on another timeline, by its data file.
    --   file: The timeline's data file, by its path, as "effects/dud_shot.json".
    play_timeline: (self: Shot, file: string) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "shot"; each left out does as the game does.
export type ShotCode = {
    -- Called once as the projectile enters its room.
    --   room: The room it enters.
    on_launched: ((self: Shot, room: Room) -> ())?,
    -- Called for each cue the projectile's timeline reaches, but a cue of its size, which the projectile takes itself. A projectile of its own class acts on its cues here.
    --   room: The room it is in.
    --   cue: The cue, as the timeline's step writes it.
    on_cue: ((self: Shot, room: Room, cue: string) -> ())?,
    -- Called each update before the projectile changes speed and travels. A projectile of its own class acts here.
    --   room: The room it is in.
    before_travel: ((self: Shot, room: Room) -> ())?,
    -- Whether the projectile's own class moves it (in before travel, as by move against terrain), so that its speed carries it nowhere of itself: it then only meets what is where its class left it. Its speed is still its speed, for whatever reads it.
    moves_itself: ((self: Shot) -> boolean)?,
    -- Called as the projectile is stopped by terrain or a solid, before it ends.
    --   room: The room it is in.
    on_met_terrain: ((self: Shot, room: Room) -> ())?,
    -- Called as the projectile ends, after it has left what its settings say it leaves.
    --   room: The room it is in.
    on_ended: ((self: Shot, room: Room) -> ())?,
    [string]: any,
}

-- An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name.
export type ScriptedEnemy = Enemy & {
    -- Takes the pose `name` of those its data file gives in its `poses`: each collider the pose names is put where the pose has it, and every other that any pose names is switched off.
    --   name: The pose, by its name among the definition's `poses`.
    take_pose: (self: ScriptedEnemy, name: string) -> (),
    -- The number its data file gives under `name` in its `numbers`.
    --   name: The number's name among the definition's `numbers`.
    --   Gives: The number.
    number: (self: ScriptedEnemy, name: string) -> number,
    [string]: any,
}

-- What code may give for a thing of the kind "scripted_enemy"; each left out does as the game does.
export type ScriptedEnemyCode = {
    -- Called once as the enemy enters its room, after its values are loaded.
    on_enter_room: ((self: ScriptedEnemy) -> ())?,
    -- This enemy's own behaviour for one update.
    behave: ((self: ScriptedEnemy) -> ())?,
    -- Called in its behaviour's place on each turn a hurt holds the behaviour off: what of the enemy goes on while its body flashes. Nothing, unless the enemy says otherwise.
    while_hurt: ((self: ScriptedEnemy) -> ())?,
    -- Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself: "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far from the view it is, and "not_always_active" ends that.
    --   cue: The cue, as the timeline's step writes it.
    on_cue: ((self: ScriptedEnemy, cue: string) -> ())?,
    -- Whether it stops `hit`, a shot that would go on through it, where the shot met `part` of it.
    --   hit_damage: How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it.
    --   hit_kinds: Every kind the hit carries, with a space between each, as "beam charged ice".
    --   hit_from_x: How far across the room the hit came from; nil for one that came from nowhere.
    --   hit_from_y: How far down the room the hit came from; nil for one that came from nowhere.
    --   part: The collider of the enemy's it met, by its name.
    --   Gives: True to stop the shot there, false to let it go on.
    stops: ((self: ScriptedEnemy, hit_damage: number, hit_kinds: string, hit_from_x: number?, hit_from_y: number?, part: string) -> boolean)?,
    -- Called when a hit has emptied the enemy's health. An enemy whose death plays out over some updates returns false, takes no more hits, and calls die itself when it is done.
    --   hit_damage: How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it.
    --   hit_kinds: Every kind the hit carries, with a space between each, as "beam charged ice".
    --   hit_from_x: How far across the room the hit came from; nil for one that came from nowhere.
    --   hit_from_y: How far down the room the hit came from; nil for one that came from nowhere.
    --   Gives: True to die now, false to be dead only once `die` is called.
    dies_at_once: ((self: ScriptedEnemy, hit_damage: number, hit_kinds: string, hit_from_x: number?, hit_from_y: number?) -> boolean)?,
    -- Called when a hit hurt the enemy without destroying it.
    --   hit_damage: How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it.
    --   hit_kinds: Every kind the hit carries, with a space between each, as "beam charged ice".
    --   hit_from_x: How far across the room the hit came from; nil for one that came from nowhere.
    --   hit_from_y: How far down the room the hit came from; nil for one that came from nowhere.
    --   part: The collider of the enemy's it met, by its name.
    on_hurt: ((self: ScriptedEnemy, hit_damage: number, hit_kinds: string, hit_from_x: number?, hit_from_y: number?, part: string) -> ())?,
    -- Called as the enemy is destroyed, before it leaves its room.
    on_died: ((self: ScriptedEnemy) -> ())?,
    -- Called as the enemy is put in a status.
    --   status: The status, by its name.
    on_status_began: ((self: ScriptedEnemy, status: string) -> ())?,
    -- Called as a status the enemy was in ends.
    --   status: The status, by its name.
    on_status_ended: ((self: ScriptedEnemy, status: string) -> ())?,
    -- Called in its behaviour's place on each turn that begins with it frozen and no hurt holding it, as while hurt is on a turn a hurt holds it: what of the enemy goes on while its body stands frozen. The turn that finds the freeze's time run out is one of them: the freeze has ended by the time this is called on it (is frozen is false), and its behaviour comes back on the turn after. Nothing, unless the enemy says otherwise.
    while_frozen: ((self: ScriptedEnemy) -> ())?,
    -- Called each update that a part of the enemy touches the player. The engine's enemy hurts the player with its contact damage; an enemy that does something else to whoever it touches says so here.
    --   part: The collider of the enemy's that touches the player, by its name.
    on_touching_player: ((self: ScriptedEnemy, part: string) -> ())?,
    -- Called when the enemy's touch has hurt the player.
    on_touched_player: ((self: ScriptedEnemy) -> ())?,
    [string]: any,
}

-- A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is.
export type ScriptedObject = Creature & {
    -- The number its data file gives under `name` in its `numbers`.
    --   name: The number's name among the definition's `numbers`.
    --   Gives: The number.
    number: (self: ScriptedObject, name: string) -> number,
    [string]: any,
}

-- What code may give for a thing of the kind "scripted_object"; each left out does as the game does.
export type ScriptedObjectCode = {
    -- Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up.
    on_enter_room: ((self: ScriptedObject) -> ())?,
    -- What this object finds of the player on this update (meet player): nothing, unless a kind says so.
    on_meet_player: ((self: ScriptedObject) -> ())?,
    -- This creature's own behaviour for one update.
    behave: ((self: ScriptedObject) -> ())?,
    -- Called for each cue its timeline reaches that is its own. The base acts on one itself: "sound:" and a sound's name asks for that sound.
    --   cue: The cue, as the timeline's step writes it.
    on_cue: ((self: ScriptedObject, cue: string) -> ())?,
    -- It is told `what` by a trigger of the room, a rule, or other code.
    --   what: The word it is told.
    on_told: ((self: ScriptedObject, what: string) -> ())?,
    [string]: any,
}

-- A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again.
export type State = {
    -- The player.
    player: (self: State) -> Player,
    -- The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.
    look: (self: State) -> string,
    -- Sets it: the look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.
    --   look: The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.
    set_look: (self: State, look: string) -> (),
    -- Ends the state as the update ends: the player is at rest, standing or falling, from the next.
    finish: (self: State) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "state"; each left out does as the game does.
export type StateCode = {
    -- The player has come into the state.
    enter: ((self: State) -> ())?,
    -- One update of the state: what moves the player in it.
    move: ((self: State) -> ())?,
    -- The player is leaving the state, finished with or thrown out of it by a hurt.
    exit: ((self: State) -> ())?,
    [string]: any,
}

-- A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain.
export type Creature = Object & {
    -- Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    move_across: (self: Creature, distance: number) -> boolean,
    -- Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether the room's blocks stopped it short.
    move_down: (self: Creature, distance: number) -> boolean,
    -- The speed it is moving at, an update.
    velocity: (self: Creature) -> (number, number),
    -- Sets it: the speed it is moving at, an update.
    --   x: The speed it is moving at, an update. Across.
    --   y: The speed it is moving at, an update. Down.
    set_velocity: (self: Creature, x: number, y: number) -> (),
    -- The way it faces.
    facing: (self: Creature) -> "left" | "right",
    -- Sets it: the way it faces.
    --   facing: The way it faces.
    set_facing: (self: Creature, facing: "left" | "right") -> (),
    -- The name of the timeline it is showing.
    playing: (self: Creature) -> string,
    -- Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.
    --   name: The timeline, by its name among the definition's `timelines`.
    --   restart: Whether it begins again where it is the one showing already; it goes on when not given.
    play: (self: Creature, name: string, restart: boolean?) -> (),
    -- Asks for a sound; an empty name asks for none.
    --   sound: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    sound: (self: Creature, sound: string) -> (),
    [string]: any,
}

-- One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour.
export type Room = {
    -- Whether `fact` is recorded in the game's progress.
    --   fact: The fact, by its name: the game's own or one of your own.
    --   Gives: Whether it is recorded.
    has_fact: (self: Room, fact: string) -> boolean,
    -- Records `fact` in the game's progress, which the saved game keeps.
    --   fact: The fact, by its name. Begin your own with your mod's name, so that no other mod's is the same.
    record_fact: (self: Room, fact: string) -> (),
    -- A whole number from 0 up to, and not, `count`, by the game's own chance: a recording played again draws the same.
    --   count: How many numbers there are to draw from, 1 or more.
    --   Gives: The number drawn.
    random_below: (self: Room, count: number) -> number,
    -- Brings in an enemy made from `definition` at `at`, named `name` in the room.
    --   definition: The enemy's definition, by its path, as "enemies/multiviola.json".
    --   name: What the room knows it by; no other thing in the room has it.
    --   at_x: Where in the room it comes in. Across.
    --   at_y: Where in the room it comes in. Down.
    --   Gives: The enemy.
    spawn: (self: Room, definition: string, name: string, at_x: number, at_y: number) -> Enemy,
    -- The enemy named `name` in the room; nil where none is there any more.
    --   name: Its name in the room's file, or the one it was brought in by.
    --   Gives: The enemy, or nil.
    enemy: (self: Room, name: string) -> Enemy?,
    -- The thing named `name` in the room that is no enemy; nil where none is.
    --   name: Its name in the room's file.
    --   Gives: The thing, or nil.
    object: (self: Room, name: string) -> Object?,
    -- The sequence named `name` of the room; nil where it has none.
    --   name: Its name in the room's file.
    --   Gives: The sequence, or nil.
    sequence: (self: Room, name: string) -> Sequence?,
    -- Tells the thing named `name` in the room `what`, as a trigger does: a gate to "open", a sequence to "start".
    --   name: The name of what is told, in the room's file. It is an error where the room has no such thing that can be told.
    --   what: The word it is told.
    tell: (self: Room, name: string, what: string) -> (),
    -- Puts the patch `name` of the room's layout in place.
    --   name: The patch, by its name in the room's layout.
    apply_patch: (self: Room, name: string) -> (),
    -- Has the sound `name` heard.
    --   name: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    play_sound: (self: Room, name: string) -> (),
    -- Has the message `name`, one of the game's words, shown as soon as none is.
    --   name: The message, by its name among the words of `languages/`.
    show_message: (self: Room, name: string) -> (),
    -- The width and height of the room.
    size: (self: Room) -> (number, number),
    -- The corner of the view at the top left, and what of the room is seen is right of it and below.
    view: (self: Room) -> (number, number),
    -- The name the world knows the room by: its scene, or for a room made by code, its node's name.
    path: (self: Room) -> string,
    -- The player.
    player: (self: Room) -> Player,
    -- How many enemies have been killed in the room since it was set up, counting each time one that comes back is killed.
    enemies_killed: (self: Room) -> number,
    -- Whether any enemy in the room is alive.
    has_live_enemies: (self: Room) -> boolean,
    -- Starts the room shaking: so hard, for so long, thrown which way, and what of it is thrown (its tiles, its backdrops, what its enemies have launched and left). A room with no earthquake of its own is given one.
    --   strength: How hard, in pixels it is thrown.
    --   updates: For how many updates, sixty to a second.
    --   way: Which way it is thrown.
    --   reach: What of the room is thrown.
    shake: (self: Room, strength: number, updates: number, way: "across" | "down" | "both", reach: "tiles" | "tiles_and_backdrops" | "everything" | "backdrops_and_things") -> (),
    -- Shows or hides the pictures behind the room (its backdrops): a player's scope that sees through the room hides them while it looks, as the cartridge's X-ray shows what it reveals in place of the room's background. A floor (turning floor) is the picture of the room's rock, the cartridge's first layer, which its X-ray keeps, not its background: it stays.
    --   shown: True to show them, false to hide them.
    show_backdrops: (self: Room, shown: boolean) -> (),
    [string]: any,
}

-- A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods.
export type Object = {
    -- Where it is, exactly.
    position: (self: Object) -> (number, number),
    -- Sets it: where it is, exactly.
    --   x: Where it is, exactly. Across.
    --   y: Where it is, exactly. Down.
    set_position: (self: Object, x: number, y: number) -> (),
    -- The room it is in.
    room: (self: Object) -> Room,
    -- Whether progress remembers this thing's fact.
    is_remembered: (self: Object) -> boolean,
    [string]: any,
}

-- A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names.
export type Sequence = {
    -- How many updates the sequence has played since it started.
    elapsed: (self: Sequence) -> number,
    -- The room the sequence is of, from the room's setting up on.
    room: (self: Sequence) -> Room,
    -- Starts the sequence from the beginning. Starting one that is playing changes nothing.
    start: (self: Sequence) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "sequence"; each left out does as the game does.
export type SequenceCode = {
    -- Called as the sequence starts, before its first update is played: as its room is set up, for one that starts by itself, with the player already in the room. What must hold from the first moment is done here.
    on_started: ((self: Sequence) -> ())?,
    -- Plays the update that comes `elapsed` updates after the sequence started, and returns whether that was its last.
    --   room: The room the sequence is of.
    --   elapsed: How many updates have gone by since it started: none on its first.
    --   Gives: True once it is over.
    play: ((self: Sequence, room: Room, elapsed: number) -> boolean)?,
    -- Called in place of an update of the sequence while the room is held still, as under a player's state that stops it: the sequence does not move on, and nothing happens. A sequence with something that goes on all the same, a count kept through held time say, plays that here.
    --   room: The room the sequence is of.
    while_room_held: ((self: Sequence, room: Room) -> ())?,
    -- Called when the sequence is told anything but "start". A sequence that knows other words acts on them here.
    --   what: The word it is told.
    on_told: ((self: Sequence, what: string) -> ())?,
    [string]: any,
}

-- Work a way to play's code has done off the game's own thread: one of its functions, run in a state of the code of its own that reaches only what it is given, the worker (mode worker), and the values it was given. The game goes on while it works, so it is not code that hangs the game, whose notice (hung script) would stand over a game that answers: the player stops it by leaving the way to play that ran it (stop), and it fails there as stopped code does.
export type Job = {
    -- Whether it is done: its function has given its result, or failed.
    --   Gives: Whether it is done.
    is_done: (self: Job) -> boolean,
    -- What its function gave, once it is done; where it failed, it fails here as it did.
    --   Gives: The first value its function gave; nil for none.
    result: (self: Job) -> any,
    [string]: any,
}

-- Chance drawn from a seed: the same seed draws the same numbers, in the same order.
export type Random = {
    -- A whole number from 0 up to, and not, `count`.
    --   count: How many numbers there are to draw from, 1 or more.
    --   Gives: The number drawn.
    below: (self: Random, count: number) -> number,
    [string]: any,
}

-- What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked.
export type Worker = {
    -- A data file of the content, as the mods switched on lay it, read as a table.
    --   path: The file, by its path, as "randomizer/logic.json".
    --   Gives: What it holds: an object as a table by its names, an array as one by 1 to its count.
    read_data: (self: Worker, path: string) -> any,
    -- The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.
    --   Gives: The world.
    world: (self: Worker) -> World,
    -- Chance drawn from `seed`: the same seed draws the same numbers.
    --   seed: What the numbers are drawn from.
    --   Gives: What draws them.
    random: (self: Worker, seed: number) -> Random,
    -- How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the Randomizer's seconds out on a phone before it had worked them.
    --   Gives: The seconds.
    seconds_spent: (self: Worker) -> number,
    [string]: any,
}

-- A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may write on a black screen, or add rows as a mod's page does (scripted rows), headed by its name, whose BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the game's own thread (mode job); the game it begins may be laid out anew (mode layout), which is all play reads of it: play never calls the code.
export type Mode = {
    -- Writes `text` in the menus' small lettering, each letter 8 pixels wide, on the screen of 256 by 224 pixels, in place of what was last written as `name`; no text takes it away.
    --   name: What this writing is known by, to write over it or take it away later.
    --   text: What is written; empty to take it away.
    --   x: Where its left edge is, in pixels from the screen's left.
    --   y: Where its top edge is, in pixels from the screen's top.
    write: (self: Mode, name: string, text: string, x: number, y: number) -> (),
    -- Adds a row named `name`, and gives its number, from 1. Rows are added as the way to play has the screen, and BACK is put beneath them.
    --   name: The words of the row.
    --   Gives: The row's number, the first being 1.
    add_row: (self: Mode, name: string) -> number,
    -- Shows `value` beside the row `row`.
    --   row: The row's number, as it was given when the row was added.
    --   value: What is shown.
    set_value: (self: Mode, row: number, value: string) -> (),
    -- Says `words` beneath the rows, in place of what it said before.
    --   words: What is said; empty for nothing.
    say: (self: Mode, words: string) -> (),
    -- The game's words named `name`, in the player's language: the game's own, or a mod's (its `languages` folder).
    --   name: The words' name, as "menu_back".
    --   Gives: The words.
    words: (self: Mode, name: string) -> string,
    -- Whether `action` was pressed on this update: "confirm", "cancel", "menu_up", "menu_down" and the rest.
    --   action: The action, by its name, as "confirm".
    --   Gives: Whether it was pressed on this update and not before.
    pressed: (self: Mode, action: string) -> boolean,
    -- Has the sound `name` heard.
    --   name: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    play_sound: (self: Mode, name: string) -> (),
    -- A data file of the content, as the mods switched on lay it, read as a table.
    --   path: The file, by its path, as "randomizer/logic.json".
    --   Gives: What it holds: an object as a table by its names, an array as one by 1 to its count.
    read_data: (self: Mode, path: string) -> any,
    -- The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.
    --   Gives: The world.
    world: (self: Mode) -> World,
    -- Chance drawn from `seed`: the same seed draws the same numbers. With none, from a seed of the game's own, another each time.
    --   seed: What the numbers are drawn from.
    --   Gives: What draws them.
    random: (self: Mode, seed: number?) -> Random,
    -- Runs `function` off the game's own thread, in a state of the code of its own, given the worker (what it reaches of the game: data files, the world and chance) and then `given`. It goes on while this does, and the game answers meanwhile; leaving this way to play stops it.
    --   function: The function, one its file returns: that state finds it there.
    --   given: What it is given after the worker: numbers, booleans, text and tables of them.
    --   Gives: The job, which says when it is done and what it gave.
    run_job: (self: Mode, function: any, ...any) -> Job,
    -- Has the game it begins record `fact` as it begins.
    --   fact: The fact, by its name: the game's own or one of your own.
    record_fact: (self: Mode, fact: string) -> (),
    -- Has the game it begins begin with `equipment` hers, switched on.
    --   equipment: The equipment, by its name, as "morph_ball".
    grant: (self: Mode, equipment: string) -> (),
    -- Has the game it begins begin with `by` more of `what`, and room for as much.
    --   what: The amount, by its name, as "missiles".
    --   by: How many more can be held, and are given.
    expand: (self: Mode, what: string, by: number) -> (),
    -- Begins its game, in `room` at the entry point `entry_point`, and saves it there: in the world as authored, or as `layout` lays it out, which must say where every exit of the world leads, what lies at every place an item does and where every room lies.
    --   room: The room's file, by its path, as "rooms/crateria/landing_site.room".
    --   entry_point: The way in, by its name in that room.
    --   layout: The world laid out anew; nil for the world as authored.
    begin_game: (self: Mode, room: string, entry_point: string, layout: Layout?) -> (),
    -- Begins the game itself, in the world as authored, as a new game of it begins: with its opening, unless its data has it begin elsewhere; with the facts recorded so far.
    begin_new_game: (self: Mode) -> (),
    -- Goes to the title, no game begun.
    go_to_title: (self: Mode) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "mode"; each left out does as the game does.
export type ModeCode = {
    -- It has the screen: what it shows is put there, and its rows added.
    enter: ((self: Mode) -> ())?,
    -- One update of it.
    step: ((self: Mode) -> ())?,
    -- The row `row` was chosen, by the number it was added as.
    --   row: The row's number, the first being 1.
    on_chosen: ((self: Mode, row: number) -> ())?,
    -- The cursor has come to the row `row`.
    --   row: The row's number, the first being 1.
    on_moved_to: ((self: Mode, row: number) -> ())?,
    [string]: any,
}

-- A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again.
export type Page = {
    -- Adds a row named `name`, and gives its number, from 1. Rows are added as the page is opened.
    --   name: The words of the row.
    --   Gives: The row's number, the first being 1.
    add_row: (self: Page, name: string) -> number,
    -- Shows `value` beside the row `row`.
    --   row: The row's number, as it was given when the row was added.
    --   value: What is shown.
    set_value: (self: Page, row: number, value: string) -> (),
    -- Says `words` beneath the rows, in place of what it said before.
    --   words: What is said; empty for nothing.
    say: (self: Page, words: string) -> (),
    -- Has the sound `name` heard.
    --   name: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    play_sound: (self: Page, name: string) -> (),
    -- Closes the page.
    close: (self: Page) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "page"; each left out does as the game does.
export type PageCode = {
    -- The page is opened: its rows are added here.
    enter: ((self: Page) -> ())?,
    -- The row `row` was chosen, by the number it was added as.
    --   row: The row's number, the first being 1.
    on_chosen: ((self: Page, row: number) -> ())?,
    -- The cursor has come to the row `row`.
    --   row: The row's number, the first being 1.
    on_moved_to: ((self: Page, row: number) -> ())?,
    [string]: any,
}

-- A way to play with the controls that is a mod's code. Its data says which inputs it has; once an update its code is given what each is doing, and gives what the player wants. What you keep in `self` is there on the next update.
export type Scheme = {
    [string]: any,
}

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

return nil
