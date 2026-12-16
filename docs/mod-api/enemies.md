# Data: enemies

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## AlcoonFireballValues

What the data file of an alcoon fireball gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `slowing` | a number | The speed across it loses each update, as a number of pixels. |
| `steady_speed` | a number | The speed across it slows to and keeps. |

## AlcoonValues

What the data file of an alcoon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `emerge_down_distance` | a whole number | How near Samus's height must be to where it lands, in pixels, for it to come out. |
| `emerge_across_distance` | a whole number | How near across Samus must be, in pixels, for it to come out. |
| `hide_distance` | a whole number | How far across from its hiding place it paces, in pixels, before it hides again. |
| `emerge_jump_speed` | a number | The upward speed its leap out starts with, as a number of pixels. |
| `hide_jump_speed` | a number | The upward speed its hop back into hiding starts with. |
| `gravity` | a number | The downward speed it gains each update in the air. |
| `stride` | a whole number | How far one stride carries it, in pixels. |
| `muzzle_across` | a whole number | Where a fireball leaves from when it faces right, across and down from its middle, in pixels. |
| `muzzle_up` | a whole number | How far above its middle a fireball leaves from, in pixels. |
| `emerge_sound` | text | The sound of it leaping out, by name. |
| `fire_sound` | text | The sound of each fireball it breathes, by name: heard though the room has no place for the fireball. |

## BabyMetroidValues

What the data file of a baby metroid gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `walls_up_patch` | text | The terrain patch that walls its arena in. |
| `walls_down_patch` | text | The terrain patch that opens its arena again. |
| `cry_sound` | text | Its cry while it is calm. |
| `feeding_cry_sound` | text | Its cry while it feeds. |
| `fly_away_cry_sound` | text | Its cry as it flies from Samus's back. |
| `remorse_cry_sound` | text | Its cry of remorse. |
| `calm_pulse_updates` | a whole number | How many updates each beat of its membrane lasts while it is calm. |
| `feeding_pulse_updates` | a whole number | How many updates each beat of its membrane lasts while it feeds. |
| `records_as_it_lets_go` | text | The fact recorded as it has drained Samus almost to nothing and lets her go, as her energy falls below 2 and the music after it is asked for ($A9:F29A); empty for none, as on the cartridge, which records nothing then. |
| `pulse_beats` | a whole number | How many beats its membrane goes round. |
| `cry_beat` | a whole number | The beat, counted from nought, on which it may cry. |
| `beats_a_cry` | a whole number | How many times its membrane comes to that beat for each cry. |

## BabyTurtleValues

What the data file of a baby turtle gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `crawl_speed` | a whole number | How far it crawls each step, in pixels. |
| `travel_distance` | a whole number | How far to either side of where it was placed it crawls, in pixels. |
| `rider_left_delay` | a whole number | How many updates after Samus steps off it stays hidden before it counts her gone. |
| `hide_updates` | a whole number | How many updates it stays hidden once she is gone. |
| `spin_speed` | a whole number | How far it spins across each update, in pixels. |
| `spin_fall_speed` | a whole number | How far it sinks each update while spinning, in pixels. |

## BeetomValues

What the data file of a beetom gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `lunge_distance` | a whole number | How near across Samus must be, in pixels, for it to lunge at her. |
| `shake_off_count` | a whole number | How many times Samus must change what she holds down to shake it off. |
| `idle_updates` | a whole number | How many updates it idles for. |
| `crawl_updates` | a whole number | How many updates one spell of crawling lasts. |
| `ledge_reach` | a whole number | How far ahead of itself it feels for floor while crawling, in pixels. |
| `crawl_speed` | a number | How far it travels across each update of crawling, as a number of pixels. |
| `hop_speed` | a number | How far it travels across each update of a hop. |
| `lunge_speed` | a number | How far it travels across each update of a lunge. |
| `short_hop_height` | a whole number | How high a short hop carries it, in pixels. |
| `long_hop_height` | a whole number | How high a long hop carries it, in pixels. |
| `lunge_height` | a whole number | How high a lunge carries it, in pixels. |
| `short_hop_marks` | a whole number | How many marks of the curve a short hop moves along each update, rising and falling. |
| `long_hop_marks` | a whole number | How many marks of the curve a long hop moves along each update, rising and falling. |
| `lunge_aim_marks` | a whole number | How many marks of the curve its lunge is aimed with. |
| `lunge_rising_marks` | a whole number | How many marks of the curve a lunge moves along each update while rising. |
| `lunge_falling_marks` | a whole number | How many marks of the curve a lunge moves along each update while falling. |
| `flung_marks` | a whole number | How many marks of the curve it moves along each update once shaken off. |
| `fastest_mark` | a whole number | The mark of the curve its falls speed up to and stay at. |
| `cling_above` | a whole number | How far above Samus's middle it rides while it clings, in pixels. |
| `thrown_distance` | a whole number | How far across it is thrown the moment it is shaken off, in pixels. |
| `flung_speed` | a number | How far across it travels each update after being shaken off, as a number of pixels. |
| `drop_speed` | a number | How far it falls each update when something has stopped a leap, as a number of pixels. |
| `bite_every` | a whole number | How many updates pass between the bites that take Samus's energy. |
| `feeding_sound_every` | a whole number | How many updates pass between the sounds of it feeding. |
| `feeding_sound_least_energy` | a whole number | The least energy Samus must have for its feeding to be heard. |
| `feeding_sound` | text | The sound of it feeding, by name. |
| `speed_curve` | text | The data file of the speed curve its leaps follow. |

## BoulderValues

What the data file of a boulder gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `fastest_bouncing_mark` | a whole number | The mark of the curve its speeds while bouncing rise to and stay at. |
| `first_rebound_mark` | a whole number | The mark of the curve its rebound from its first drop starts at. |
| `bouncing_travel_step` | a whole number | How far along the curve its speed across moves each update while it bounces, in 256ths of a mark. |
| `rolling_travel_step` | a whole number | How far along the curve its speed across moves each update while it rolls, in 256ths of a mark. |
| `fastest_rolling_mark` | a whole number | The mark of the curve its speed across while rolling rises to and stays at. |
| `ground_reach` | a whole number | How far it reaches down for the ground while it rolls, in pixels, until it has found level ground. |
| `break_effect` | text | The effect it leaves when it breaks, by the data file of its timeline. |
| `impact_sound` | text | The sound of it landing, by name. |
| `break_sound` | text | The sound of it breaking, by name. |
| `speed_curve` | text | The data file of the speed curve its speeds come from. |
| `rebound_marks` | a list, each a whole number | The mark each later rebound starts at, one for each landing; after the last it rolls. |

## BullValues

What the data file of a bull gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `wait_updates` | a whole number | How many updates it waits before each drift. |
| `acceleration_step` | a number | How much its gain of speed itself grows each time, as a number of pixels. |
| `off_target_turn` | a whole number | How far off its line Samus must be, in 256ths of a turn, for it to slow down. |
| `kick_speed` | a number | The speed a shot that cannot hurt it knocks it away with. |
| `kick_acceleration` | a number | The loss of speed a knock starts with. |
| `kick_guard_updates` | a whole number | How many updates after a knock another cannot move it. |

## CacatacValues

What the data file of a cacatac gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `spike_speed` | a number | How fast a spike thrown straight across or straight up or down flies. |
| `diagonal_spike_speed` | a number | How fast a spike thrown diagonally flies along each axis. |
| `attack_chances` | a whole number | Out of 256, how many of the numbers that can be drawn set off an attack. |

## ChootPathData

A path a Choot falls along.

| Value | Written as | What it is |
| --- | --- | --- |
| `loop_fall` | a whole number | The sample the fall loops back to. |
| `samples` | a list, each a [ChootSampleData](#chootsampledata) | The samples of the path, in order. |

## ChootSampleData

One sample of a Choot's falling path.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies from where the fall began. |
| `y` | a whole number | How far down it lies from where the fall began. |
| `updates` | a whole number | How many updates the Choot takes to reach it. |

## ChootValues

What the data file of a choot gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How near across Samus must come, in pixels, to set it off. |
| `speed_curve` | text | The data file of the speed curve its spring follows. |
| `ascent_step` | a whole number | How far along the curve its spring moves each update, in 256ths of a mark. |
| `falling_paths` | an object, each name with a [ChootPathData](#chootpathdata) | The paths it falls along, each by its name. |

## ChozoFootstepScatterData

The box a walking statue's footsteps throw dust about in.

| Value | Written as | What it is |
| --- | --- | --- |
| `width` | a whole number | How wide it is. |
| `height` | a whole number | How tall it is. |
| `middle_x` | a whole number | How far across its middle lies from the statue's place. |
| `middle_y` | a whole number | How far down its middle lies from the statue's place. |

## ChozoStatueValues

What the data file of a chozo statue gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hand_patch` | text | The terrain patch that clears its hand as it wakes; empty for none. |
| `way_patch` | text | The terrain patch that opens its way as it wakes; it is taken back when it sets Samus down. Empty for none. |
| `shut_patch` | text | The terrain patch that shuts its way as its room is set up, where the room's layout leaves it part open. Empty for none. |
| `plug_patches` | text | The terrain patches of what its feet break through, one for each block that can be: this name, "_", the block's column, "_" and its row. A foot that comes down in a block with no such patch breaks nothing. Empty for none. |
| `footstep_depth` | a whole number | How far below its middle its feet come down, in pixels. |
| `footstep_effect` | text | The effect of a foot breaking through, by the data file of its timeline. |
| `plug_crumble` | text | The effect of a plug breaking up where it was, by the data file of its timeline. |
| `lowering_delay` | a whole number | How many updates after it is told to that the liquid starts to go down. |
| `hand_plug` | a [Point](shared.md#point); may be left out | Where the item in its hand is plugged, from its place; none for a statue with no plug. |
| `footstep_scatter` | a [ChozoFootstepScatterData](#chozofootstepscatterdata); may be left out | The box its footsteps throw dust about in; none for a statue that does not walk. |

## CorpseValues

What the data file of a corpse gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `look` | text | The timeline it lies in. |
| `rows` | a whole number | How many rows of it there are to crumble: the height of its picture. |
| `disturbed_updates` | a whole number | How many updates after Samus comes to rest against it that it starts to crumble. |
| `dust_effect` | text | The effect of the dust it crumbles into, by the data file of its timeline. |
| `dust_sound` | text | The sound of it crumbling, by name. |

## CovernFlickerData

One step of a Covern's flicker.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates it lasts. |
| `shows` | true or false | Whether the Covern shows during it. |

## CovernValues

What the data file of a covern gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reappearance_delay` | a whole number | How many updates it stays away between appearances. |
| `first_extra_delay` | a whole number | How many more updates it stays away before its first appearance. |
| `visible_updates` | a whole number | How many updates it bobs in view. |
| `still_updates` | a whole number | How many updates Samus must stay within a pixel of one spot for it to appear on her. |
| `steady_course_updates` | a whole number | How many updates Samus must keep one course for it to appear ahead of her. |
| `lead_distance` | a whole number | How far ahead of Samus it appears along each way she is moving, in pixels. |
| `bob_start_speed` | a number | The speed its bobbing starts with, as a number of pixels an update. |
| `bob_quickening` | a number | The speed its bobbing gains each update, back toward where it appeared. |
| `flicker` | a list, each a [CovernFlickerData](#covernflickerdata) | The steps of its flicker, in order. |
| `dark` | an object, each name with an object, each name with text | Its colours while dark. |
| `brightening` | a list, each an object, each name with an object, each name with text | The steps of its colours brightening. |
| `materialising` | a list, each an object, each name with an object, each name with text | The steps of its colours materialising. |
| `vanishing` | a list, each an object, each name with an object, each name with text | The steps of its colours vanishing. |

## CrawlerValues

What the data file of a crawler gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `landing_speed` | a number | The speed it takes on landing from a fall when it was placed with none. |
| `pursues` | true or false | Whether it turns toward Samus when it is free to go either way along its surface. |
| `falls_with_shake` | a [RoomShakeData](shared.md#roomshakedata); may be left out | The shake of the room it falls with; none for one that falls with none. |

## DeadSidehopperValues

What the data file of a dead sidehopper gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `pause_updates` | a whole number | How many updates it pauses between hops. |
| `drain_step_updates` | a whole number | How many updates each shade of its draining lasts. |
| `rows` | a whole number | How many rows of the husk there are to crumble: the height of its picture. |
| `disturbed_updates` | a whole number | How many updates after Samus comes to rest against the husk that it starts to crumble. |
| `dust_effect` | text | The effect of the dust it crumbles into, by the data file of its timeline. |
| `dust_sound` | text | The sound of it crumbling, by name. |
| `drain` | a list, each an object, each name with an object, each name with text | The steps of the colours of its drain, in order. |
| `drained` | an object, each name with an object, each name with text | Its colours once drained. |

## DeadTorizoAreaData

An area of the dead Torizo that crumbles at a touch, by its edges from its place.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | Its left edge. |
| `top` | a whole number | Its top edge. |
| `right` | a whole number | Its right edge. |
| `bottom` | a whole number | Its bottom edge. |

## DeadTorizoValues

What the data file of a dead torizo gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `look` | text | The timeline it lies in. |
| `rows` | a whole number | How many rows of it there are to crumble: the height of its picture. |
| `disturbed_updates` | a whole number | How many updates after Samus comes to rest against it that it starts to crumble. |
| `dust_effect` | text | The effect of the dust it crumbles into, by the data file of its timeline. |
| `dust_sound` | text | The sound of it crumbling, by name. |
| `sand_rows` | a whole number | How many rows the heap of sand has. |
| `sand_lines` | a whole number | How many of them gather. |
| `sand_line_updates` | a whole number | How many updates each takes to gather. |
| `touch_areas` | a list, each a [DeadTorizoAreaData](#deadtorizoareadata) | The areas of it that crumble at a touch. |

## DiverDebrisData

One piece of debris a Diver throws up as it burrows.

| Value | Written as | What it is |
| --- | --- | --- |
| `side` | a whole number | The side it is thrown to. |
| `across` | a [Pixels](shared.md#pixels) | Its speed across. |
| `up` | a [Pixels](shared.md#pixels) | Its speed up. |

## DiverValues

What the data file of a diver gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How near across Samus must come, in pixels, to set it off. |
| `dive_speed` | a whole number | How far it dives each update, in pixels. |
| `distance_per_speed` | a whole number | For a diver that dives faster the further below it Samus is: how many pixels of that distance add one pixel to its dive speed. Zero for one that always dives at the same speed. |
| `drift` | a whole number | How far it drifts toward Samus each update of the dive, in pixels. |
| `burrow_updates` | a whole number | How many updates it burrows for before it is gone. |
| `debris_at` | a whole number | How many updates before the end of its burrowing the debris is thrown up. |
| `dive_sound` | text | The sound of the dive beginning, by name. |
| `burrow_sound` | text | The sound of it meeting the ground, by name. |
| `debris` | a list, each a [DiverDebrisData](#diverdebrisdata); may be left out | The debris it throws up as it burrows; none when not given. |

## DragonValues

What the data file of a dragon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `rise_updates` | a whole number | How many updates it takes to rise, and to sink, a pixel each update. |
| `shots_per_attack` | a whole number | How many fireballs it spits each time it is up. |
| `wait_before_sinking` | a whole number | How many updates it waits after its last fireball before sinking. |
| `wait_before_rising` | a whole number | How many updates it waits below before rising again. |
| `muzzle_across` | a whole number | Where a fireball leaves from when it faces right, across from its middle, in pixels. |
| `muzzle_up` | a whole number | How far above its middle a fireball leaves from, in pixels. |
| `fireball_rise` | a number | The upward speed a fireball leaves with, as a number of pixels. |
| `spit_sound` | text | The sound of each fireball it spits, by name: heard though the room has no place for the fireball. |

## EvirSpitValues

What the data file of an evir spit gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `throw_distance` | a whole number | How near across Samus must be to the Evir, in pixels, for it to be thrown. |
| `speed` | a whole number | How fast it flies, in pixels an update. |
| `regrow_margin` | a whole number | How far out of view it must fly, in pixels, before it grows back. |
| `regrow_distance` | a whole number | How far behind the grip it starts growing back, in pixels. |

## EvirValues

What the data file of an evir gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `arms_across` | a whole number | Where its arms are when it faces right, across from its middle, in pixels. |
| `arms_down` | a whole number | How far below its middle its arms are, in pixels. |
| `grip_across` | a whole number | Where it holds its spine ball when it faces right, across from its middle, in pixels. |
| `grip_down` | a whole number | How far below its middle it holds its spine ball, in pixels. |

## EyeDoorEyeValues

What the data file of an eye door eye gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hits_to_destroy` | a whole number | How many missiles destroy it. |
| `hit_sound` | text | The sound of a missile hurting it. |
| `dud_sound` | text | The sound of a shot that does nothing to it. |
| `spit_sound` | text | The sound of it spitting. |
| `smoke_effect` | text | The effect of the smoke a hit knocks out of it. |
| `puff_effect` | text | The effect of the puff of smoke of its destruction. |
| `wake_reach` | a [Point](shared.md#point) | How near in blocks Samus wakes it. |
| `in_front_reach` | a [Point](shared.md#point) | How near in blocks Samus is in front of it. |
| `pulse_reach` | a [Point](shared.md#point) | How near in blocks Samus makes it pulse. |
| `spit_from` | a [EyeDoorSidesData](#eyedoorsidesdata) | Where its spit leaves it, facing each way. |
| `sweat_from` | a [Point](shared.md#point) | Where its sweat leaves it. |
| `sweat_launch` | a [EyeDoorLaunchData](#eyedoorlaunchdata) | The speeds its sweat is launched at. |
| `smoke` | a [ScatterData](shared.md#scatterdata) | Where its smoke is scattered. |
| `puff_at` | a [Point](shared.md#point) | Where its puff is shown. |

## EyeDoorLaunchData

The speeds an eye door's sweat is launched at, facing each way.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a [FinePoint](shared.md#finepoint) | Its speed facing left. |
| `right` | a [FinePoint](shared.md#finepoint) | Its speed facing right. |

## EyeDoorSidesData

Where something of an eye door lies from it, facing each way.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a [Point](shared.md#point) | Where it lies facing left. |
| `right` | a [Point](shared.md#point) | Where it lies facing right. |

## EyeDoorSpitValues

What the data file of an eye door spit gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `burst_timeline` | text | The timeline of its burst, by its data file. |

## EyeDoorSweatValues

What the data file of an eye door sweat gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | How much speed downward it gains each update, in pixels an update. |
| `splash_effect` | text | The effect it leaves where it comes down onto terrain, by the data file of its timeline. |

## FaceBlockValues

What the data file of a face block gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `wakes_with` | text | The equipment the world must have given Samus for it to wake: not what she carried over from another. |
| `glow_updates` | a whole number | How many updates each level of its glow lasts. |
| `glow` | a list, each an object, each name with an object, each name with text | The levels of its glow, in order; at least one. |

## FallingSparkValues

What the data file of a falling spark gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `fall_speed_limit` | a whole number | The whole pixels of falling speed at which it stops gaining more. |
| `skitter_times` | a whole number | How many times faster it moves across after meeting the floor. |
| `skip_speed` | a number | The upward speed it skips with on meeting the floor. |
| `skip_lift` | a whole number | How far it is lifted clear of the floor it met, in pixels. |
| `trail_every` | a whole number | How many updates pass between one piece of its trail and the next. |
| `skitter_timeline` | text | The data file of the timeline it is shown by once it has met the floor, which ends it; empty to go on as it was. |
| `trail_effect` | text | The data file of the timeline of each piece of its trail. |

## FirefleaValues

What the data file of a fireflea gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `second_death_effect` | text | The effect of the second death the cartridge gives one a blow of Samus's own body has killed. |

## FlyValues

What the data file of a fly gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How near across Samus must come, in pixels, for it to dive. |
| `wheel_step` | a whole number | How far round its wheeling it turns each update, in 256ths of a turn. |
| `rest_updates` | a whole number | How many updates after a dive before it may dive again. |
| `dive_across_speed` | a whole number | The most speed across of a dive, in pixels. |
| `dive_down_speed` | a whole number | The most speed up or down of a dive, in pixels. |

## FuneValues

What the data file of a fune gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `mouth_drop` | a whole number | How far below its middle its mouth is, in pixels. |

## GametValues

What the data file of a gamet gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `rise_speed` | a whole number | How far it rises, and spreads, each update, in pixels. |

## GeegaValues

What the data file of a geega gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `trigger_distance` | a whole number | How far in front of it Samus may be, in pixels, and still bring it out. |
| `trigger_height` | a whole number | How near Samus's height must be to its own, in pixels, to bring it out. |
| `emergence_delay` | a whole number | How many updates it waits before flying out. |
| `swoop_distance` | a whole number | How near across it must come to Samus, in pixels, to start its swoop. |
| `swoop_start_mark` | a whole number | The mark of the speed curve its swoop starts from. |
| `speed_curve` | text | The data file of the speed curve its swoop follows. |

## GrowingShutterValues

What the data file of a growing shutter gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `activation_sound` | text | The sound of it starting to grow, by name. |

## HibashiValues

What the data file of a hibashi gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `first_wait` | a whole number | How many updates it waits before its first burst. |
| `half_width` | a whole number | Half the width of the part of the flame that hurts, in pixels. |

## HopperValues

What the data file of a hopper gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `speed_curve` | text | The data file of the speed curve its hops follow. |
| `across_speed` | a whole number | How far it travels across each update of a hop, in pixels. |
| `small_hop_height` | a whole number | How far from its surface a small hop carries it, in pixels. |
| `small_hop_step` | a whole number | How far along the curve a small hop moves each update, in 256ths of a mark. |
| `big_hop_height` | a whole number | How far from its surface a big hop carries it, in pixels. |
| `big_hop_step` | a whole number | How far along the curve a big hop moves each update, in 256ths of a mark. |
| `fastest_mark` | a whole number | The furthest place along the curve its fall back reaches, in marks. |

## KagoBugValues

What the data file of a kago bug gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `jump_speed` | a whole number | The upward speed its lowest jump starts with, in pixels. |
| `across_speed` | a number | How far it travels across each update of a jump, as a number of pixels. |
| `gravity` | a number | The downward speed it gains each update in the air. |
| `fall_start_speed` | a number | The downward speed its fall starts with when something stops its jump. |
| `shortest_wait` | a whole number | The fewest updates it waits on the ground. |
| `homing_distance` | a whole number | How far across from its hive it must be, in pixels, before it always jumps back toward it. |
| `clear_distance` | a whole number | How far across from its hive it must be, in pixels, before shots can land on it. |
| `sound` | text | The sound it makes once, by name: a few updates into the air on its first jump. |
| `first_sound_after` | a whole number | How many updates of jumping and falling pass, after its first wait, before it makes its sound. |
| `jump_start_timeline` | text | The data file of the timeline it sets itself to jump on. |
| `falling_timeline` | text | The data file of the timeline it falls on. |
| `landed_timeline` | text | The data file of the timeline it lands on. |

## KagoValues

What the data file of a kago gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `shake_strength` | a whole number | How hard each hit shakes the room. |
| `shake_updates` | a whole number | How many updates each hit shakes the room for. |
| `shake_way` | one of [ShakeWay](shared.md#shakeway) | The way each hit shakes the room. |
| `shake_reach` | one of [ShakeReach](shared.md#shakereach) | What of the room each hit shakes. |

## KiHunterAcidValues

What the data file of a ki hunter acid gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `launch_shift` | a whole number | How far forward it jumps as it is launched, in pixels. |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `fastest_fall` | a number | The fastest it falls, as a number of pixels an update. |
| `splash` | text | The file of the timeline of its splash on the floor, by its name within the folder its own timeline is in. |

## KiHunterValues

What the data file of a ki hunter gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `swoop_distance` | a whole number | How near across Samus must be, in pixels, for it to swoop. |
| `swoop_least_depth` | a whole number | How far below it Samus must be, in pixels, for it to swoop. |
| `patrol_speed` | a whole number | How far it travels across each update on patrol, in pixels. |
| `patrol_rise` | a whole number | How far above where it is placed its patrol bobs, in pixels. |
| `patrol_depth` | a whole number | How tall its patrol's bobbing is, in pixels. |
| `swoop_quickening` | a whole number | How much faster its swoop turns each update, in 256ths of an angle step. |
| `swoop_fastest_turn` | a whole number | The most angle steps its swoop turns in an update. |
| `strike_after_steps` | a whole number | How many angle steps into its swoop it strikes. |
| `gravity` | a number | The downward speed it gains each update without wings, as a number of pixels. |
| `hop_across_speed` | a whole number | How far it travels across each update of a hop, in pixels. |
| `hop_up_speed` | a whole number | The upward speed its lowest hop starts with, in pixels; by chance one may start a pixel slower. |
| `landing_wait` | a whole number | How many updates it waits after landing before choosing what to do. |
| `spit_wait` | a whole number | How many updates it waits after spitting before choosing what to do. |
| `spit_range` | a whole number | How near across Samus must be, in pixels, for it to spit rather than hop. |
| `spit_reach` | a whole number | How far in front of its middle its acid leaves from, in pixels. |
| `spit_height` | a whole number | How far above its middle its acid leaves from, in pixels. |
| `spit_sound` | text | The sound of each spit, by name: heard though the room has no place for the acid. |
| `wing_arc_radius` | a whole number | The radius of the arcs its loose wings flutter down in, in pixels. |
| `wing_arc_climb` | a whole number | How far down the first arc of its loose wings is aimed, in pixels, which sets how fast they start. |
| `wing_arc_step` | a whole number | How far along the curve its loose wings slow each update, in 256ths of a mark. |
| `wing_half_width` | a whole number | Half the width of its loose wings, in pixels, for meeting the ground. |
| `wing_half_height` | a whole number | Half the height of its loose wings, in pixels, for meeting the ground. |
| `speed_curve` | text | The data file of the speed curve its loose wings turn by. |

## KzanValues

What the data file of a kzan gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `rise_wait` | a whole number | How many updates it rests at the bottom. |
| `rise_speed` | a number | How far it climbs each update, as a number of pixels. |
| `fall_quickening` | a number | The speed its drop gains each update. |
| `fastest_fall` | a number | The fastest it drops. |
| `landing_sound` | text | The sound of it reaching the bottom, by name. |

## MagdolliteValues

What the data file of a magdollite gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hidden_depth` | a whole number | How far below the surface its pillar and hand wait, in pixels. |
| `sunk_depth` | a whole number | How far below the surface its head sinks, in pixels. |
| `surfaced_depth` | a whole number | How far below the surface its head first shows again, in pixels. |
| `maximum_rise` | a whole number | The most its pillar rises, in pixels. |
| `pillar_length` | a whole number | How tall one length of the pillar is, in pixels: it grows a length for every two of these it rises. |
| `most_lengths` | a whole number | The most lengths its pillar grows to. |
| `attack_cooldown` | a whole number | How many updates pass after a throw before it can attack again. |
| `smallest_reach` | a whole number | The least its hurtbox reaches above and below its head, in pixels. |
| `reach_past_hand` | a whole number | How far past its hand its hurtbox reaches, in pixels. |
| `lava_drop` | a whole number | How far below its hand the lava it throws starts, in pixels. |
| `attack_poll_updates` | a whole number | How many updates pass between its looks for Samus while it waits. |
| `glow_updates` | a whole number | How many updates each step of its glow lasts. |
| `throw_sound` | text | The sound of it throwing, by name, heard only while its hand is in view. |
| `grows_at_full_height` | a list, each true or false | For each pillar, by where it is listed, whether it grows at its full height. |
| `glow` | a list, each an object, each name with an object, each name with text | The steps of its glow, in order. |
| `lava_glow` | a list, each an object, each name with an object, each name with text | The steps of its lava's glow, in order: as many as its own. |

## MamaTurtleValues

What the data file of a mama turtle gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `awake_half_height` | a whole number | Half her height once awake, in pixels. |
| `rise_updates` | a whole number | How many updates she rises before she starts to drift. |
| `hover_quickening` | a number | The speed across she gains each update while hovering, as a number of pixels. |
| `fastest_hover` | a whole number | The fastest she drifts, in pixels an update. |
| `ridden_peak` | a whole number | The height in the room, in pixels from its top, above which she stops climbing with a rider. |
| `ridden_climb_speed` | a whole number | How far she climbs each update with a rider, in pixels. |
| `peak_pause` | a whole number | How many updates she hangs at the top of her climb. |
| `fall_quickening` | a number | The downward speed she gains each update falling, as a number of pixels. |
| `fastest_fall` | a whole number | The fastest she falls, in pixels an update. |
| `wall_shake_strength` | a whole number | How hard she shakes the room when she hits a wall. |
| `wall_shake_updates` | a whole number | How many updates the room shakes for. |
| `wall_sound` | text | The sound of her hitting a wall, by name. |
| `shell_left` | a list, each a whole number | The heights of her shell to the left of her middle, by the distance from it. |
| `shell_right` | a list, each a whole number | The heights of her shell to the right of her middle, by one less than the distance from it. |

## MetroidValues

What the data file of a metroid gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `aim_above` | a whole number | How far above Samus's middle it aims and clamps on, in pixels. |
| `latch_distance` | a whole number | How near that spot it must be, in pixels across and down, to clamp on. |
| `fastest_chase` | a whole number | The fastest it flies, in pixels an update. |
| `frozen_updates` | a whole number | How many updates it stays frozen. |
| `drain_hundredths` | a whole number | The energy it drains each update it touches Samus, in hundredths of a point, before her suit lessens it. |
| `feeding_sound_every` | a whole number | How many updates pass between the sounds of it feeding. |
| `feeding_sound_least_energy` | a whole number | The least energy Samus must have for its feeding to be heard. |
| `feeding_sound` | text | The sound of it feeding, by name. |
| `recoil_sound` | text | The sound of a shot knocking it back, by name. |
| `drop_count` | a whole number | How many things it drops when it is destroyed, scattered about where it was, beside its death's own drop. |
| `ice_flash_updates` | a whole number | How many updates an ice shot that lands on it, unfrozen, makes it flash. |
| `escape_flash_updates` | a whole number | How many updates it flashes for on each turn it is frozen while its count of escape moves runs on. |
| `cries` | a list, each text | Its eight cries, by name. |

## MochtroidValues

What the data file of a mochtroid gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `fastest_flight` | a whole number | The fastest it flies, in pixels an update. |
| `attached_speed` | a whole number | How far it creeps toward Samus each update while it touches her, in pixels. |
| `bite_every` | a whole number | How many updates of touching Samus pass between its bites. |
| `feeding_sound_every` | a whole number | How many updates pass between the sounds of it feeding. |
| `feeding_sound_least_energy` | a whole number | The least energy Samus must have for its feeding to be heard. |
| `feeding_sound` | text | The sound of it feeding, by name. |

## NinjaPirateValues

What the data file of a ninja pirate gives it.

It has all a [SpacePirateValues](#spacepiratevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reflect_unhittable_updates` | a whole number | How many updates it cannot be hit after it has turned a shot away. |
| `reflect_sound` | text | The sound of a shot it turns away. |
| `activation_distance` | a whole number | How near across Samus must come, in pixels, to rouse it. |
| `flinch_distance` | a whole number | How near a shot must come, in pixels across and down, to make it flinch. |
| `midpoint_distance` | a whole number | How near the middle between its posts Samus must be, in pixels, for it to somersault or dive. |
| `kick_distance` | a whole number | How near Samus must be, in pixels across and down, for it to kick. |
| `spin_speed_change` | a number | The speed across its somersault gains, then loses, each update, as a number of pixels. |
| `spin_climb_step` | a whole number | How far its somersault climbs, then falls, each update, in pixels. |
| `dive_start_speed` | a whole number | The speed its leap into a dive starts with, and the dive itself, in pixels an update. |
| `dive_speed_change` | a number | The speed its leap, and its dive, lose each update, as a number of pixels. |
| `dive_step` | a whole number | How far across its dive carries it each update, in pixels. |
| `return_step` | a whole number | How far it runs each update on its way back to a post, in pixels. |
| `claw_attack_every` | a whole number | How many updates pass between its chances to throw its claws. |
| `landing_dust_effect` | text | The effect of the dust it kicks up landing, by the data file of its timeline. |
| `landing_dust_spread` | a whole number | How far to either side of it the dust rises, in pixels. |
| `landing_dust_drop` | a whole number | How far below its middle the dust rises from, in pixels. |
| `scattered_drops` | a whole number | How many more drops it scatters about itself as it is destroyed, beside its own; the gold one scatters them. |
| `gold_colours` | an object, each name with an object, each name with text | Its colours shown gold. |

## NuclearWaffleValues

What the data file of a nuclear waffle gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `sweep_middle` | a whole number | The middle of its sweep, in angle steps: straight up, a turn on so that the sweep never passes nothing. |
| `sweep_reach` | a whole number | How far to either side of its middle the sweep reaches, in angle steps. |
| `surface_reach` | a whole number | How far to either side of its middle the lava's surface is, in angle steps, where it splashes. |
| `link_spacing` | a whole number | How far behind one another its burning links follow, in angle steps; the others lie halfway between. |
| `splash_effect` | text | The effect of the lava splashing where a part of it breaks the surface, by the data file of its timeline. |
| `left_burst_effect` | text | The effect thrown up to the left as it breaks the surface. |
| `right_burst_effect` | text | The effect thrown up to the right as it breaks the surface. |
| `surface_sound` | text | The sound of it breaking the surface on its way out, by name. |

## OumPoseData

One pose of an Oum's colliders, and how its parts answer shots and touches.

It has all a [ColliderPoseData](shared.md#colliderposedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `shots` | an object, each name with text; may be left out | How each part answers a shot: "shell" or "soft", by the part's name. |
| `touches` | an object, each name with text; may be left out | How each part answers a touch: "hurts" or "shoves", by the part's name. |

## OumValues

What the data file of an oum gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `pushing_reach_across` | a whole number | How near across Samus must be, in pixels, to set it rolling, and to push or be pushed by it. |
| `pushing_reach_down` | a whole number | How near Samus's height must be to its own, in pixels, to push or be pushed by it. |
| `attack_reach` | a whole number | How near across Samus must be, in pixels, for it to lunge. |
| `attack_cooldown` | a whole number | How many updates pass between its lunges at least. |
| `settling_bounces` | a whole number | How many times it bounces before it lies still. |
| `bounce_step` | a whole number | How far along the curve a bounce moves each update, in 256ths of a mark. |
| `fastest_fall_mark` | a whole number | The mark of the curve its fall speeds up to and stays at. |
| `impact_loss_marks` | a whole number | How many marks of the curve each landing takes off its bounce. |
| `roll_speed` | a whole number | How far it rolls each update, in pixels. |
| `push_reach` | a whole number | How much further ahead, in pixels, it feels for a wall while it rolls toward Samus near it. |
| `shove_distance` | a whole number | How far its touch shoves Samus aside, in pixels. |
| `speed_curve` | text | The data file of the speed curve its bounces follow. |
| `poses` | an object, each name with a [OumPoseData](#oumposedata) | The poses of its colliders, each by its name. |

## OwtchValues

What the data file of an owtch gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `burial_depth` | a whole number | How deep it burrows, in pixels, a pixel an update. |
| `sink_chance` | a whole number | Out of 256, how likely it is on any update of walking to start burrowing. |

## PipeBugValues

What the data file of a pipe bug gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `emergence_height` | a whole number | How far it rises out of its pipe at most, in pixels. |
| `trigger_width` | a whole number | How near across Samus must be, in pixels, to bring it out. |
| `trigger_top` | a whole number | How far above it Samus may be, in pixels, and still bring it out. |
| `respawn_wait` | a whole number | How many updates it waits, back in its pipe, before it can come out again. |
| `flight_step` | a whole number | How far it flies each update, in pixels. |

## PirateClawValues

What the data file of a pirate claw gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `speed_change` | a number | The speed it loses each update going out, and gains coming back, as a number of pixels. |
| `sink` | a whole number | How far it sinks each update, in pixels. |

## PiratePoseData

One pose of a space pirate's colliders, and how its parts answer shots.

It has all a [ColliderPoseData](shared.md#colliderposedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `shots` | an object, each name with text; may be left out | How each part answers a shot in the pose: "plain", "vulnerable" or "armour", by the part's name. |

## PolypRockValues

What the data file of a polyp rock gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `curve_marks` | a whole number | How many marks of the curve it moves along each update. |
| `fastest_fall_mark` | a whole number | The mark of the curve its fall speeds up to and stays at. |
| `speed_curve` | text | The data file of the speed curve it rises and falls by. |

## PolypValues

What the data file of a polyp gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How near Samus must be, in pixels across and down, for it to lob rocks. |
| `first_launch_mark` | a whole number | The mark of the speed curve its lowest lob starts from; a higher lob starts up to fifteen marks further on. |
| `rock_drifts` | a list, each a [Pixels](shared.md#pixels) | The sixteen drifts of its rocks across. |
| `cooldowns` | a list, each a whole number | The eight waits between its launches, in updates. |

## PowampValues

What the data file of a powamp gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `rise_distance` | a whole number | How far above where it rests it climbs by itself, in pixels. |
| `rest_updates` | a whole number | How many updates it rests between climbs. |
| `inflation_updates` | a whole number | How many updates its balloon takes to fill, and to empty. |
| `death_delay` | a whole number | How many updates pass between a fatal hit and its bursting. |
| `wiggle_step_updates` | a whole number | How many updates each step of its wobble lasts. |
| `rise_speed` | a number | How far it climbs each update, as a number of pixels. |
| `sink_speed` | a number | How far it sinks each update, as a number of pixels. |
| `spike_quickening` | a number | The speed each spike gains each update along each way it flies, as a number of pixels. |
| `burst_death` | text | The death it dies in once it has burst, by the data file of its timeline: the one named when its burst's last spike took the first of the room's places for what the enemies launch, or any place after the third, or none. |
| `burst_death_second_place` | text | The death it dies in when its burst's last spike took the second of the room's places. |
| `burst_death_third_place` | text | The death it dies in when its burst's last spike took the third of the room's places. |
| `balloon_heights` | an object, each name with a whole number | The height of its balloon in each pose, by the pose's name. |
| `wiggle` | a list, each a whole number | The offsets of its wiggle, in order; at least one. |

## PuyoHopData

One kind of hop a Puyo makes.

| Value | Written as | What it is |
| --- | --- | --- |
| `height` | a whole number | How high it hops. |
| `across` | a whole number | How far across it hops. |
| `search_step` | a whole number | The step of the speed curve it searches by. |
| `curve_step` | a whole number | The step of the speed curve it hops by. |
| `drop_speed` | a [Pixels](shared.md#pixels) | How fast it drops. |

## PuyoValues

What the data file of a puyo gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `speed_curve` | text | The data file of the speed curve its hops follow. |
| `hops` | an object, each name with a [PuyoHopData](#puyohopdata) | The kinds of hop it makes, each by its name. |

## RinkaValues

What the data file of a rinka gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `aim_updates` | a whole number | How many updates it hangs before it flies. |
| `speed` | a number | How fast it flies, as a number of pixels an update. |
| `view_margin` | a whole number | How far past the edge of the view it may go before it is gone, in pixels. |
| `puff_effect` | text | The effect of a quiet one going out, by the data file of its timeline. |

## RioValues

What the data file of a rio gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How near across Samus must come, in pixels, to set it off. |
| `across_speed` | a number | How far it travels across each update of a swoop, as a number of pixels. |
| `dive_speed` | a number | The downward speed a swoop starts with. |
| `lift` | a number | The downward speed a swoop loses each update. |
| `return_speed` | a number | The upward speed its climb back starts with. |
| `dive_sound` | text | The sound of a swoop beginning, by name: heard only from one inside the window in which enemies take turns. |

## RipperValues

What the data file of a ripper gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `can_be_latched` | true or false | Whether the grapple beam can latch onto it. |

## SbugValues

What the data file of a sbug gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `dash_updates` | a whole number | How many updates one dash lasts. |
| `zigzag_leg_updates` | a whole number | How many updates each leg of its zigzag lasts. |

## ShaktoolPartData

One part of Shaktool.

| Value | Written as | What it is |
| --- | --- | --- |
| `angle` | a whole number | The angle it starts at. |
| `turn` | a whole number | The turn it starts with. |
| `look` | text | Its look. |
| `bob` | text | Its bob. |

## ShaktoolValues

What the data file of a shaktool gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `part_half_size` | a whole number | Half the size of a part, in pixels, for being shot, for meeting walls and for cutting. |
| `straighten_at` | a whole number | How far round, in angle steps, the chain has curled when it starts to straighten. |
| `straighten_restart` | a whole number | The count its curl starts again from once every part points the same way. |
| `straightening_turn` | a whole number | How fast every part turns while the chain straightens, in 256ths of an angle step an update. |
| `convergence_shares` | a whole number | After a wall, each part turns each update by its angle short of the chain's new aim divided by this. |
| `parts` | a list, each a [ShaktoolPartData](#shaktoolpartdata) | Its parts, in order. |
| `orbit` | a list, each a [Pixels](shared.md#pixels) | Its orbit, at each angle step of a turn. |

## ShutterValues

What the data file of a shutter gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `activation_sound` | text | The sound of it setting off, by name. |

## SpacePirateValues

What the data file of a space pirate gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `poses` | an object, each name with a [PiratePoseData](#pirateposedata) | The poses of its colliders, each by its name. |

## SparkValues

What the data file of a spark gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `extra_off_updates` | a whole number | How many more updates a spell of being off lasts than one of being on. |
| `drip_below` | a whole number | How far below itself it lets a falling spark go, in pixels. |
| `spark_drifts` | a list, each a [Pixels](shared.md#pixels); may be left out | The drifts across of its sparks; none when not given. |

## SqueeptValues

What the data file of a squeept gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `flip_speed` | a number | The upward speed, in pixels an update, it must have slowed to before it starts to flip. |
| `screen_height` | a whole number | How tall one screen of a room is, in pixels; it is back in the lava in the lowest block of one. |
| `block_height` | a whole number | How tall the lowest block of a screen is, in pixels. |
| `jump_sound` | text | The sound of it leaping, by name. |
| `launch_speeds` | a list, each a [Pixels](shared.md#pixels) | Its four launch speeds. |

## SwooperValues

What the data file of a swooper gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How near across Samus must come, in pixels, to set it off. |
| `across_speed` | a number | How far it travels across each update of a swoop, as a number of pixels. |
| `dive_speed` | a number | The downward speed a swoop starts with. |
| `slow_dive_speed` | a number | The downward speed a slow swoop starts with; the same as the other for one that never swoops slowly. |
| `lift` | a number | The downward speed a swoop loses each update. |
| `return_speed` | a number | The upward speed its climb back starts with. |
| `dive_sound` | text | The sound of a swoop beginning, by name. |
| `return_sound` | text | The sound of the climb back beginning, by name. |
| `idles_whenever_perched` | true or false | Whether it shows its idle on every update it stays perched. One that does not goes back to its idle only when a timeline it is showing finishes, keeping its climb and its flames until then. |

## TripperValues

What the data file of a tripper gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `resting_depth` | a whole number | How far below where it is placed it rides, in pixels. |
| `speed_curve` | text | The data file of the speed curve its sinking and rising follow. |

## WalkingPirateValues

What the data file of a walking pirate gives it.

It has all a [SpacePirateValues](#spacepiratevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `walk_speed_left` | a number | How far it walks each update to the left, as a number of pixels. |
| `walk_speed_right` | a number | How far it walks each update to the right, as a number of pixels. |
| `firing_band` | a whole number | How near Samus's height must be to its own, in pixels, for it to fire. |
| `flinch_reach` | a whole number | How near a shot must come, in pixels across and down, to make it flinch. |
| `ledge_reach_left` | a whole number | How far ahead of itself it feels for floor walking left, in pixels. |
| `ledge_reach_right` | a whole number | How far ahead of itself it feels for floor walking right, in pixels. |
| `muzzle_ahead` | a whole number | How far in front of its middle its lasers leave from, in pixels. |

## WallPirateValues

What the data file of a wall pirate gives it.

It has all a [SpacePirateValues](#spacepiratevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `detection_band` | a whole number | How near Samus's height must be to its own, in pixels, for it to attack. |
| `muzzle_above` | a whole number | How far above its middle its laser leaves from, in pixels. |
| `muzzle_ahead` | a whole number | How far in front of its middle its laser leaves from, in pixels. |
| `fast_jump_turn` | a whole number | How many angle steps its fast leap turns each update. |
| `slow_jump_turn` | a whole number | How many angle steps its slow leap turns each update. |
| `slow_jump_short_by` | a whole number | How many angle steps short of the far wall its slow leap ends. |
| `block_size` | a whole number | The width of a block, in pixels; it hangs half a block out from the wall. |

## WaverValues

What the data file of a waver gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `speed` | a number | How far it flies across each update, as a number of pixels. |
| `wave_height` | a whole number | The most it rises or falls in one update, in pixels. |
| `wave_step` | a whole number | How many angle steps, of 256 to a full wave, the wave advances each update. |
| `spins_at` | a whole number | The place within each half wave, in angle steps, at which it rolls over. |

## WorkRobotValues

What the data file of a work robot gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed a powered one gains each update in the air, as a number of pixels. |
| `touch_push` | a whole number | How far its touch pushes Samus away from its middle, in pixels. |
| `laser_cooldown` | a whole number | The fewest updates between lasers; by chance up to 31 more. |
| `turn_delay` | a whole number | How many updates turning round adds to its cooldown. |
| `recoil_delay` | a whole number | How many updates being shot adds to its cooldown. |
| `muzzle_ahead` | a whole number | How far in front of its middle its lasers leave from, in pixels. |
| `muzzle_above` | a whole number | How far above its middle its lasers leave from, in pixels. |
| `laser_slant_speed` | a number | How fast a slanting laser rises or falls, as a number of pixels an update. |
| `footstep_sound` | text | The sound of its step, by name, heard only from where its steps can be heard. |
| `laser_sound` | text | The sound of its laser, by name, heard only from where its lasers can be heard. |
| `glow` | a [ColourStepsData](shared.md#colourstepsdata); may be left out | The steps of its glow; none for one without power. |

## YappingMawValues

What the data file of a yapping maw gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `safety_distance` | a whole number | How near Samus must be, in pixels, for it to hold back rather than strike. |
| `longest_reach` | a whole number | The furthest it reaches, in pixels. |
| `grab_cooldown` | a whole number | How many updates after letting go, or drawing back, it refuses to catch Samus; it may catch her from the second update after them. |
| `retracted_hold` | a whole number | How many updates it stays drawn back before it lets go and watches again. |
| `root_distance` | a whole number | How far from its mouth's resting place its root sits, in pixels. |
| `bite_sound` | text | The sound of it biting, by name, heard only while its mouth is in view. |
| `speed_curve` | text | The data file of the speed curve its darting follows. |
| `held_offsets` | an object, each name with a [Point](shared.md#point) | Where what it holds lies from it, by the way it reaches. |

## YardValues

What the data file of a yard gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `aggressive_crawl_speed` | a number | How far it crawls each update once it has been kicked, until it has touched Samus. |
| `hiding_reach_above` | a whole number | How far above it Samus may be, in pixels, and still make it hide by looking at it. |
| `hiding_probe_reach` | a whole number | How far beyond a crawling step it feels for what it clings to while it hides, in pixels; finding nothing, it falls. |
| `turn_lookahead` | a whole number | How far ahead of itself it feels for a corner, in pixels. |
| `turn_rest_updates` | a whole number | How many updates of plain crawling follow a turn before it feels ahead along a floor or ceiling again; until then it goes round a corner there without stopping. |
| `landing_speed_limit` | a whole number | The fastest it can be falling, in whole pixels an update, and still come to rest rather than bounce. |
| `gravity` | a number | The downward speed it gains each update in the air, as a number of pixels. |
| `fall_speed_limit` | a whole number | The whole pixels an update its fall never reaches. |
| `air_drag` | a number | The speed across it loses each update in the air. |
| `shot_launch_speed` | a whole number | The speed, across and upward, a shot knocks it into the air with, in whole pixels an update. |
| `bounce_sound` | text | The sound of it being kicked or bouncing, by name. |
| `falls_with_shake` | a [RoomShakeData](shared.md#roomshakedata) | The shake of the room it falls with. |
| `kick_speeds` | a list, each a [Pixels](shared.md#pixels) | The speed down a kick gives it, which is upward and so below nought, by the whole pixels of the camera's last measure of Samus's movement across; at least one. |

## ZebetiteBarrierData

One barrier of a Zebetite.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies from the Zebetite's place. |
| `y` | a whole number | How far down it lies from the Zebetite's place. |
| `half_height` | a whole number | How far it reaches above and below its middle. |
| `pair` | true or false | Whether it is one of a pair. |

## ZebetitePictureData

The picture of a Zebetite at a health.

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | The health it is shown from. |
| `picture` | text | The picture. |

## ZebetiteValues

What the data file of a zebetite gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `pair_offset` | a whole number | How far above and below the middle the stubs of a pair sit, in pixels. |
| `fall_effect` | text | The effect of one falling, by the data file of its timeline. |
| `shot_sound` | text | The sound of a shot striking it, by name. |
| `barriers` | a list, each a [ZebetiteBarrierData](#zebetitebarrierdata) | Its barriers. |
| `health_pictures` | a list, each a [ZebetitePictureData](#zebetitepicturedata) | Its pictures at each health; at least one. |
| `pair_health_pictures` | a list, each a [ZebetitePictureData](#zebetitepicturedata) | The pictures of a pair at each health; at least one. |

## ZoaValues

What the data file of a zoa gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How near across Samus must come, in pixels, to set it off. |
| `rise_speed` | a number | How far it rises each update, as a number of pixels. |
