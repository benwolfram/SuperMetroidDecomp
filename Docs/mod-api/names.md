# The names

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

What data and code call things by.

## Abilities

The names of what Samus's equipment lets her do, which the game's code asks for (can). Which piece grants which is in `equipment.json`, and data that needs one names it.

| Name | What it is |
| --- | --- |
| `heat_protection` | Heat does her no harm. |
| `lava_protection` | Lava does her no harm. |
| `free_in_liquid` | She moves in liquid and quicksand as out of it. |
| `varia_armour` | What hurts her hurts less, by the Varia suit's share. |
| `gravity_armour` | What hurts her hurts less, by the Gravity suit's share, which goes before the Varia suit's. |
| `drain_protection` | The baby Metroid and Mother Brain's beam drain her at half the rate. |
| `suited` | She wears a suit over her power suit. |
| `varia_look` | She is seen in the Varia suit's colours. |
| `gravity_look` | She is seen in the Gravity suit's colours, before the Varia suit's. |
| `morph` | She curls up into the ball. |
| `lay_bombs` | She lays bombs in the ball. |
| `jump_in_ball` | She jumps in the ball. |
| `screw_attack` | Her spin jump strikes. |
| `high_jump` | Her jumps are higher. |
| `space_jump` | She jumps again in the air out of a spin. |
| `speed_boost` | Her run builds up to the boost, and the boost to a shinespark. |
| `grapple` | She grapples, with what grants it in her hand. |
| `xray` | She sees through the room, with what grants it in her hand. |
| `charge_shots` | Her beam charges. |
| `ice_shots` | Her beam freezes. |
| `wave_shots` | Her beam goes through walls. |
| `spazer_shots` | Her beam is three. |
| `plasma_shots` | Her beam goes through what it kills. |
| `hyper_shots` | Her beam is the hyper beam. |
| `auto_reserves` | Her reserves fill her as her energy runs out. |

## Actions

Something the player can ask for, such as jumping, by name: an intent. Play and the menus read these, never buttons; a control scheme says which the player's inputs ask for (control scheme). The engine names the ones its own states and menus need, and a game adds its own.

| Name | What it is |
| --- | --- |
| `left` | Move or aim left. |
| `right` | Move or aim right. |
| `up` | Aim up, or move up where that means something, in play. |
| `down` | Crouch or aim down, or move down where that means something. |
| `jump` | Jump. |
| `attack` | Use the selected weapon. |
| `morph` | To roll up into the ball: the command a control scheme gives where the player means it, which the player's states carry out. |
| `pause` | Pause the game. |
| `confirm` | Accept, in a menu or a message. |
| `cancel` | Go back, in a menu or a message. |
| `menu_up` | Move up in a menu. The menus read their own directions, never the player's: a player may put the player's directions on other buttons, and the menus are still moved about (menu buttons of). |
| `menu_down` | Move down in a menu. |
| `menu_left` | Move left in a menu. |
| `menu_right` | Move right in a menu. |
| `face_left` | Turn to face left without moving, as the on-screen stick's inner zone asks. |
| `face_right` | Turn to face right without moving (face left). |
| `menu_` | What the name of an intent only the menus read begins with, but for confirming and going back. |

## Amounts

The names of the amounts Samus's inventory counts, each with a capacity. Energy is the engine's own.

| Name | What it is |
| --- | --- |
| `energy` | Energy. |
| `reserve_energy` | Energy held in reserve tanks. |
| `missiles` | Missiles. |
| `super_missiles` | Super missiles. |
| `power_bombs` | Power bombs. |

## Areas

The names of the areas of the world, as rooms, maps and progress give them.

| Name | What it is |
| --- | --- |
| `crateria` | Crateria. |
| `brinstar` | Brinstar. |
| `norfair` | Norfair. |
| `wrecked_ship` | The Wrecked Ship. |
| `maridia` | Maridia. |
| `tourian` | Tourian. |
| `ceres` | Ceres Station. |

## Bosses

The names of the bosses and mini-bosses. Each one's defeat is a fact in progress.

| Name | What it is |
| --- | --- |
| `bomb_torizo` | The Bomb Torizo, in Crateria. |
| `spore_spawn` | Spore Spawn, in Brinstar. |
| `kraid` | Kraid, in Brinstar. |
| `crocomire` | Crocomire, in Norfair. |
| `phantoon` | Phantoon, in the Wrecked Ship. |
| `botwoon` | Botwoon, in Maridia. |
| `draygon` | Draygon, in Maridia. |
| `golden_torizo` | The Golden Torizo, in Norfair. |
| `ridley` | Ridley, in Norfair. |
| `ceres_ridley` | Ridley, on Ceres Station. |
| `mother_brain` | Mother Brain, in Tourian. |

## Conditions

The questions a condition can ask.

| Name | What it is |
| --- | --- |
| `fact_recorded` | Has the named fact been recorded in progress? |
| `room_has_no_enemies` | Does this room have no live enemies? |
| `player_collected` | Has the world given the player the named piece of equipment? What they carried over from another world does not count (carry over). |
| `placed_thing_gone` | Is the named thing placed in this room gone: dead, or opened? |
| `all` | Are all of the listed conditions true? |
| `any` | Is any of the listed conditions true? |
| `none` | Is none of the listed conditions true? |
| `player_carries` | The player can carry some of a named amount that the world has given: they have found at least one of what holds it in this world, whatever they carried over from another. |
| `enemies_killed` | Have at least so many enemies been killed in this room since it was set up? The number is what the condition is about. |
| `entered_at` | Was this room entered at the named entry point? |
| `player_is_above` | Is the player's middle above a height in this room? The height, in pixels from the room's top, is what the condition is about. |
| `enemy_hurt` | Has the named enemy been hurt in this room since it was set up, whether or not the hurt cost it health? |
| `item_taken` | Has the player taken an item in this room since it was set up? It is about nothing named. |
| `block_broken` | Is the block at a place in this room broken, nothing solid there now? The place, "x,y" in pixels from the room's top left, is what the condition is about: a part of a room hidden until the block that opens the way to it is broken (the Early Supers Room's top, #5355). |

## Decisions

The decisions of how a player moves (decision).

The decisions of play that are this game's own (decision), beside those of any player's (player decisions). Each is answered no by the game itself, which is the cartridge's way; Super Metroid Redux, a mod, answers yes to them all, each in the option it belongs to.

| Name | What it is |
| --- | --- |
| `landing_holds_still` | A landing with speed across holds the player still while they settle: they neither move nor slow, keeping their speed for whatever they do next. |
| `fall_keeps_speed_off_floor` | One who walks or rolls off a floor keeps the speed up or down they had, in place of falling from rest. |
| `rolling_builds_dash` | The low form, where it may jump, rolling on the ground with the dash action held builds the dash as a run does. |
| `low_form_falls_as_jump` | The low form, where it may jump, falls as it moves in a jump of its own. |
| `jump_gathers_unheard` | A jump gathering itself listens to nothing before its last update. |
| `wall_jump_steered` | A wall jump is steered as any jump is, with no push of its own away from the wall. |
| `safety_outlasts_attack` | The safety a hurt left the player outlasts an attack of their body on what it touches. |
| `wall_jump_strikes_at_once` | A wall jump strikes with the screw attack or a charged spin from its first update (Redux's $90:A734). |
| `body_attack_breaks_bomb_blocks` | A bomb block breaks to her body whenever it is an attack of the speed booster, the shinespark or the screw attack, a wall jump's screw attack among them (Redux's $84:CE83). The cartridge's breaks only to her spin jump's screw attack, a shinespark or the speed booster's full count. |
| `speed_glow_kept_to_its_colours` | Her speed booster's glow, taking up the place her screw attack's left in the colourings they share, goes no further than its own last (Redux's $91:DA89). The cartridge's reads on past its four, so leaving a screw attack's spin in the air at full boost she may show for four updates colours that are none of its own. |
| `heavy_spikes_hurt_unpowered` | A heavy spike of an area without power hurts, as the Wrecked Ship's do before Phantoon is beaten. |
| `boost_paced_by_stage` | The boost reached, its pace is its stage's, not the one the speed booster's echo picks by how many sounds it found waiting, as Redux's is. |
| `boost_outlasts_spin_turn` | Her boost outlasts her momentum's end as a spin turns her (Redux's $91:F66F). |
| `quick_morph` | The item cancel and down held together curl her into the ball out of standing, a run, a jump, a fall or a stop at a wall (Redux's quick morph). |
| `backflip` | Crouched aiming up, the run and the jump held carry her off backward in a damage boost (Redux's pose 85). |
| `damage_boost_lifts` | A damage boost lifts her as it begins and on its updates after, as Redux's backflip does ($A0:FF00). |
| `respin` | A fresh press of jump in any fall, or in a jump aiming level, spins her on the path she was on (Redux's $91:FC99). |
| `jump_adds_half_dash` | A jump off the ground with the speed booster adds exactly half her dash, carried as any sum (Redux's $90:9927). |
| `spark_launched_as_held` | A shinespark's windup launches it as Redux's does (poses C7 and C8): the way behind her pressed afresh turns her and launches her across that way; up with the jump, straight up; the angle-up action, diagonally the way she faces; and the way she faces, across, with the jump or without. |
| `spark_runs_on_from_slopes` | A horizontal shinespark lifted onto a slope the way it flies held turns into a run at full boost (Redux's $94:B1F0). |
| `spark_costs_nothing` | A shinespark costs her no energy as it flies. |
| `spark_crash_draws_in` | A shinespark's crash draws its echoes in from the first update they would circle on (Redux's $90:D396). |
| `spin_free_in_liquid` | A spin wholly under a liquid that hinders her jumps again and hurts as out of any liquid (Redux's $90:A445). |
| `grapple_lets_go_spinning` | Let go of a grapple swing, she flies in a spin and goes on spinning (Redux's $9B:CB97). |
| `instant_bomb` | A bomb laid on the ground with down held goes off on the next update, and throws her not (Redux's $90:F750, $A0:F800). |
| `super_missile_recoil` | A Super Missile fired straight down in the air sends her up (Redux's $90:FAA0). |
| `draygon_lets_go_in_damage_boost` | Draygon lets her go in a damage boost away from the way she faces, in place of standing (Redux's $90:E2E9). |
| `passes_frozen_enemies` | Her body attacking as the speed booster's boost, the shinespark or the screw attack passes through a frozen enemy (Redux's $A0:FFD0). |
| `reserves_keep_the_rest` | Her reserves keep what is left once she is full: a refill, by itself or poured on the pause screen, takes from them only what she needed and ends on the update after the last it gave, the first to give her nothing. The cartridge's empties them of the rest as she becomes full ($82:DC31, $82:AF4F). |
| `refill_holds_safety` | A refill from her reserves holds what is left of her safety from a hurt: every update of it, its last too, adds one to the count of it before the count is taken down, so she comes out of it as safe as she went in. The cartridge's lets the count run down beneath the refill ($82:DC31, $A0:9169). |
| `pouring_can_stop` | The pouring of her reserves on the pause screen can be stopped: it stops as the selector leaves its line, not to go on by itself when the selector comes back, and at a press of confirm while it pours, the selector going back to the line above. The cartridge's goes on where it left off, and a press does nothing to it ($82:AF4F). |
| `suit_search_reaches_last` | Looking down the pause screen's suits for something she has can find the last of them, the Screw Attack. The cartridge's search gives up before it once it passes one she has not got ($82:B4C4). |
| `scope_shows_rock_behind` | The X-ray scope shows in its cone, under the room's tiles, the backdrops that scroll with the room, the rock a room draws behind itself, in any room whose blocks it sees. The cartridge's shows none. |
| `scope_sees_through_darkened_rooms` | The X-ray scope sees the blocks of a room its Firefleas darken as of any other, lifting their dark while it looks. The cartridge's sees none there ($91:D143). Such a room draws its rock behind itself, which the scope hides in a room it sees through unless it shows the rock behind too. |
| `spit_bursts_with_its_eye` | An eye door's spit bursts as its eye is destroyed (Redux's $86:B704). The cartridge's flies on until it meets terrain, its burst written to another shot ($86:B6B9). |

## Equipment

The names of the equipment Samus can own and switch on, as the inventory, data files and saves write them.

| Name | What it is |
| --- | --- |
| `varia_suit` | The Varia suit. |
| `gravity_suit` | The Gravity suit. |
| `morph_ball` | The morph ball. |
| `bombs` | Bombs. |
| `spring_ball` | The spring ball. |
| `screw_attack` | The screw attack. |
| `hi_jump_boots` | The hi-jump boots. |
| `space_jump` | The space jump. |
| `speed_booster` | The speed booster. |
| `grapple_beam` | The grapple beam. |
| `xray_scope` | The X-ray scope. |
| `charge_beam` | The charge beam. |
| `ice_beam` | The ice beam. |
| `wave_beam` | The wave beam. |
| `spazer` | The spazer. |
| `plasma_beam` | The plasma beam. |
| `reserve_tank` | The reserve tanks. Switched on, they refill Samus's energy by themselves when it runs out. |
| `hyper_beam` | The hyper beam, which Samus is given in her last fight and never collects or switches herself; her beam's data says what it fires while this is on. |

## Facts

The names of the story events: things that happen once and are remembered as facts in progress.

| Name | What it is |
| --- | --- |
| `game_completed` | The game has been played through to its end: recorded in the save written at the ending's last screen, as the player leaves it for the title. It changes nothing of play. |
| `zebes_awake` | Zebes has woken: the planet is no longer quiet. |
| `baby_metroid_ate_sidehopper` | The baby Metroid has drained the Sidehopper in Tourian. |
| `mother_brain_glass_destroyed` | Mother Brain's glass has been broken. |
| `phantoon_statue_grey` | Phantoon's statue at the Tourian entrance has turned grey. |
| `ridley_statue_grey` | Ridley's statue at the Tourian entrance has turned grey. |
| `draygon_statue_grey` | Draygon's statue at the Tourian entrance has turned grey. |
| `kraid_statue_grey` | Kraid's statue at the Tourian entrance has turned grey. |
| `tourian_unlocked` | The way into Tourian is open. |
| `maridia_tube_broken` | The glass tube into Maridia has been broken. |
| `lower_norfair_acid_lowered` | The Chozo statue in Lower Norfair has lowered the acid. |
| `bowling_statue_used` | The Chozo statue of the Bowling Alley has been used. |
| `shaktool_cleared_path` | Shaktool has dug its path through. |
| `escape_started` | The countdown to the destruction of Zebes has begun. |
| `animals_escaped` | The animals were let out during the escape. |
| `first_metroid_hall_cleared` | The first Metroid hall has been cleared. |
| `first_metroid_shaft_cleared` | The first Metroid shaft has been cleared. |
| `second_metroid_hall_cleared` | The second Metroid hall has been cleared. |
| `second_metroid_shaft_cleared` | The second Metroid shaft has been cleared. |
| `baby_metroid_music_skipped` | The music of the baby Metroid encounter has been heard once and is skipped after. |
| `outran_lava_quake` | Samus outran the rising lava after the speed booster. |
| `ceres_ridley_escaped` | Ridley is gone from Ceres: he has left with the capsule, or was killed there (ceres ridley killed). |
| `ceres_ridley_killed` | Ridley was killed aboard Ceres, as he can be where play is not held to the cartridge's: the game ends as the station blows up. |
| `ceres_self_destruct_started` | Ceres's self-destruct has begun. |
| `ceres_elevator_door_destroyed` | The way to Ceres's elevator has been blown open. |
| `all_items_spawn` | The game is a randomizer's, in which every item lies in every state of its room, as Map Rando's All Items Spawn patch has it: the items the cartridge's rooms hold only once Phantoon is defeated, Zebes is awake or Samus has the Morph Ball and missiles (the rooms' files). Recorded as a randomizer game begins, and by no other game. |

## Figures

The figures of the game so far that the words of a screen may write, each by its name in braces where it goes (`"{play_hours}:{play_minutes}"`): the pause screen's, and the ending's clear time.

| Name | What it is |
| --- | --- |
| `items_found_percent` | The share of the places items lie in the world whose items she has found, out of a hundred, as three figures, a stop and a tenth: `045.0`. |
| `play_hours` | The hours of the time, in two figures, held at 99: of the time played, or on the ending of the time it shows. |
| `play_minutes` | The minutes of the time past its hours, in two figures. |
| `play_seconds` | The seconds of the time past its minutes, in two figures. |

## Intents

The intents this game adds to the engine's own: what play and the menus read, never buttons.

| Name | What it is |
| --- | --- |
| `run` | Run. |
| `item_select` | Move on to the next item. |
| `item_cancel` | Put the selected item away. |
| `angle_up` | Aim diagonally up. |
| `angle_down` | Aim diagonally down. |
| `choose_missile` | Choose the Missiles, or, chosen already, put them away for the beam. |
| `choose_super_missile` | Choose the Super Missiles, or, chosen already, put them away for the beam. |
| `choose_power_bomb` | Choose the Power Bombs, or, chosen already, put them away for the beam. |
| `choose_xray` | Choose the X-ray scope, or, chosen already, put it away for the beam. |
| `choose_grapple` | Choose the grapple beam, or, chosen already, put it away for the beam. |
| `use_missile` | Fire a Missile at once, whatever is chosen. |
| `use_super_missile` | Fire a Super Missile at once, whatever is chosen. |
| `use_power_bomb` | Lay a Power Bomb at once, whatever is chosen. |
| `use_xray` | Look through the X-ray scope while this is held, whatever is chosen. |
| `use_grapple` | Fire the grapple beam, and keep it out while this is held, whatever is chosen. |
| `use_in_hand` | Use whatever is in her hand: the shot, or, for the X-ray scope, looking through it. |
| `ready_ammunition` | Have ammunition out while this is held, with nothing to choose first: the Power Bombs rolled up in the ball, and otherwise the Missiles or the Super Missiles. Under a scheme that answers it, held or not, the next item is the other of those two, and asked for with a full charge it lets loose the beam's special attack. |
| `keep_angle` | Keep to the diagonal asked for with this: up and down do not aim her away from it, but crouch her and stand her up once she aims that way already, and a spin jump goes on spinning. Rolled up in the ball it is both diagonals, as a crystal flash asks for. |
| `aim_running` | With a way held down only aims: pressed, it does not crouch her out of a run or as she sets off. Running at full boost, she crouches and stores a shinespark as the way is let go with down held, pressed afresh then or not. |
| `shoot_as_aimed` | A shot out of a spin jump leaves the way she is asked to aim, and not always level. |
| `auto_run` | Run wherever she moves, with no run held. Under a scheme that answers it, held or not, the player's AUTO RUN is not asked. |
| `no_moonwalk` | Turn round when the way behind her is asked for, whatever is held: she never moonwalks, though the player's MOONWALK is on. |
| `stand_still` | On the ground, stand and not walk: the directions turn her and aim. In the air she steers as ever. |
| `easy_wall_jump` | With the jump, jump off a wall within reach that she spins toward, with no turn away from it first. |
| `moonwalk` | Walk backwards while aiming: the command a scheme gives while the player's MOONWALK has her, and the scheme does not say she never does. |
| `wall_jump` | With the jump, jump off the wall within reach she spins toward: the command a scheme gives for the touch screen's wall jump (easy wall jump). |
| `pause_on_equipment` | With the pause, pause on the equipment page and not the map. |
| `menu_page_left` | Turn the pause screen's page back. |
| `menu_page_right` | Turn the pause screen's page on. |
| `menu_other` | The menus' other button, the cartridge's SELECT: what it does is each screen's own. |

## Kinds of hit

A named kind of damage. The engine names the two it deals itself; a game names the rest. What can be hit lists its reactions by kind, and barriers and blocks list the kinds they accept.

The names of this game's kinds of damage, beside the engine's own two. A hit carries a set of them: an ice-wave beam shot is beam, ice and wave.

| Name | What it is |
| --- | --- |
| `contact` | Touching something that hurts to touch. |
| `hazard` | A hazard of the room itself. |
| `beam` | Any shot of the beam. |
| `charged` | A charged shot. |
| `ice` | The ice beam. |
| `wave` | The wave beam. |
| `spazer` | The spazer. |
| `plasma` | The plasma beam. |
| `missile` | A missile. |
| `super_missile` | A super missile. |
| `bomb` | A bomb. |
| `power_bomb` | A power bomb. |
| `screw_attack` | Samus's body during a screw attack. |
| `speed_boost` | Samus's body at full speed-booster run. |
| `shinespark` | Samus's body during a shinespark. |
| `charged_spin` | Samus's body spin jumping with a charged beam. |
| `grapple` | The grapple beam. |
| `xray` | Being seen by the X-ray scope; it reveals and never damages. |
| `saw` | A digging machine's saw, which cuts what only it can cut. |
| `escape_beam` | The hyper beam through a randomizer game's escape, which opens what else takes a super missile, a power bomb or a bomb (beam also carries). |

## Moments

The moments of any room (moment).

The moments that are this game's own (moment), beside those of any room (room moments): points its enemies and bosses come to in its story. A mod's rules may follow them, and a room's own: Kraid's room shows what lies above its false roof as Kraid grows.

| Name | What it is |
| --- | --- |
| `room_entered` | The room has been set up and the player stands in it; by the entry point they came in by, or the room's own path. |
| `enemy_died` | An enemy has died; by its name in the room, or its definition. |
| `item_collected` | An item has been taken; by the name its place is remembered by, or its definition. |
| `player_hurt` | The player has been hurt; by the name of what hurt them. |
| `cue_reached` | An enemy's timeline has reached a cue; by the cue, or the enemy's name in the room. |
| `baby_metroid_let_go` | The baby Metroid has drained Samus almost to nothing and lets her go, as her energy falls below 2 ($A9:F29A); by its name in the room, or its definition. |
| `kraid_grows` | Kraid, an eighth of its health gone, begins to rise to its full height through the room's false roof; by its name in the room, or its definition. |

## Music

The names of the pieces of music, each the name of its file in the music folder.

| Name | What it is |
| --- | --- |
| `samus_fanfare` | Samus's fanfare. |
| `item_fanfare` | The fanfare of collecting an item. |
| `elevator` | An elevator ride. |
| `statue_hall` | The hall before a Chozo statue. |
| `title_opening` | The opening of the title sequence. |
| `title_screen` | The title screen. |
| `crateria_arrival` | Crateria on first arriving. |
| `crateria_arrival_zebes_awake` | Crateria once Zebes has woken. |
| `blue_brinstar_arrival` | Blue Brinstar on first arriving. |
| `lower_crateria` | Lower Crateria. |
| `tourian_statues` | The statues at the Tourian entrance. |
| `samus_theme` | Samus's theme. |
| `green_brinstar` | Green Brinstar. |
| `red_brinstar` | Red Brinstar. |
| `upper_norfair` | Upper Norfair. |
| `lower_norfair` | Lower Norfair. |
| `east_maridia` | East Maridia. |
| `west_maridia` | West Maridia. |
| `wrecked_ship_powered_down` | The Wrecked Ship without power. |
| `wrecked_ship_powered_up` | The Wrecked Ship with power. |
| `tourian` | Tourian. |
| `silent_song` | The piece that is silence. |
| `mother_brain_battle` | The fight with Mother Brain. |
| `ridley_and_draygon_battle` | The fights with Ridley and with Draygon. |
| `torizo_awakening` | A Torizo waking. |
| `escape` | The escape. |
| `kraid_and_phantoon_battle` | The fights with Kraid and with Phantoon. |
| `boss_room_tension` | A boss room before its fight. |
| `mini_boss_battle` | A fight with a mini-boss. |
| `baby_metroid_theme` | The baby Metroid. |
| `ceres_flight` | The flight to Ceres. |
| `ceres_station` | Ceres Station. |
| `ceres_explosion` | Ceres exploding. |
| `ceres_explosion_with_samus_aboard` | Ceres exploding with Samus still aboard. |
| `zebes_explosion` | Zebes exploding. |
| `introduction` | The introduction. |
| `samus_death` | Samus's death. |
| `credits` | The credits. |
| `last_metroid_in_captivity` | The last Metroid is in captivity. |
| `galaxy_at_peace` | The galaxy is at peace. |

## Sounds

The names of the sounds this game's code asks for, each the name of its file in the sounds folder: the old game's name for the sound, after which of its three libraries it is in ("samus_", "enemy_" or "room_"). A sound a data file names (a weapon's shot, an enemy's cry) is named there and not here.

| Name | What it is |
| --- | --- |
| `samus_stop` | Stops everything Samus's library is sounding. A stop is asked for like a sound and waits its turn like one. |
| `samus_stop_spin_jump` | Stops a spin jump's sound. |
| `samus_stop_screw_attack` | Stops the screw attack's sound. |
| `samus_resumed_spin_jump` | A spin jump's sound taken up again as she leaves water. |
| `room_stop_speed_booster_or_elevator` | Stops the speed booster's sound, or an elevator's. |
| `enemy_stop` | Stops everything the enemies' library is sounding. |
| `room_stop` | Stops everything the room's library is sounding. |
| `samus_power_bomb_explosion` | A power bomb's blast. |
| `samus_spin_jump` | A spin jump turning over. |
| `samus_space_jump` | A spin jump with the space jump. |
| `samus_screw_attack` | A spin jump with the screw attack. |
| `samus_underwater_space_jump` | A spin jump under water. |
| `room_landing` | Landing on the ground. |
| `room_hard_landing` | Landing hard from a long fall. |
| `samus_samus_damaged` | Samus being hurt. |
| `room_low_health_beep` | The warning while energy is low. |
| `room_speed_booster` | The speed booster reaching full speed. |
| `room_resumed_speed_booster` | The speed booster's sound at full boost going on sounding after something silenced it. |
| `room_stored_shinespark` | A shine being stored. |
| `room_shinespark` | A shinespark launching. |
| `room_shinespark_end` | A shinespark ending against something. |
| `samus_charging_beam` | The beam charging. |
| `samus_resume_charging_beam` | The beam's charge going on sounding after something silenced it. |
| `samus_hud_weapon_select` | The selected item changing. |
| `samus_grapple_start` | The grapple beam firing. |
| `samus_grappling` | The grapple beam latching on. |
| `samus_grapple_end` | The grapple beam letting go. |
| `samus_xray_start` | The X-ray scope switching on. |
| `samus_stop_xray` | The X-ray scope switching off. |
| `room_incremental_energy` | Energy being refilled a point at a time. |
| `enemy_dud_shot` | A shot stopped by something it cannot hurt. |
| `enemy_contact_kill` | Samus's body striking an enemy. |
| `room_enemy_frozen` | An enemy being frozen. |
| `samus_menu_cursor` | A menu's cursor moving. |
| `room_footsteps` | A foot of her run coming down. |
| `enemy_suit_acquired` | A suit becoming hers. |

## Weapons

The names of Samus's weapons, as her weapon data files name them.

| Name | What it is |
| --- | --- |
| `beam` | The beam, with whatever beam equipment is switched on. |
| `missile` | A missile. |
| `super_missile` | A super missile. |
| `bomb` | A bomb, laid in the morph ball. |
| `power_bomb` | A power bomb, laid in the morph ball. |
