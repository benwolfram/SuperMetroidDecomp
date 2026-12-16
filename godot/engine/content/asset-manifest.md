# What the project asks of the assets

Written by `tools/godot-rooms/asset_manifest.py`; do not edit it by hand. It lists every asset file the
project's scenes, rooms, definitions and scripts name. What lies inside each kind of file is in
[asset-formats.md](asset-formats.md).

## Data files given to things

Each is read by the type shown, which takes the listed values from it by name: every value its values
class in core/Rebirth.Core/Values reads, as its JSON reader names them.

| File | Read by | Values by name |
| --- | --- | --- |
| `bosses/bomb_torizo.json` | `Torizo` | awakening_timeline, belly_glow, close_behind, close_in_front, colliders, colourings, contact_damage, death, death_drops, drop_scatter, drops, dud, eggs_health, face_health, fight_body, first_attack_missiles, frozen_colours, glowing_bellies, gut_health, health, health_colourings, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_shake_strength, orb_speed_across, orb_speed_up, orbs_per_burst, picture_offset, reactions, repeated_jump_steps, scattered_drops, scene, shots, space_jump_updates, stagger_health, standing, start_colouring, start_look, start_timeline, status_sounds, stunned_while_hurt, timelines, turn_delay |
| `bosses/bomb_torizo_hand.json` | `BombTorizoHand` | colliders, crumble, debris_look, fragments, picture_offset, scene, timelines |
| `bosses/botwoon.json` | `Botwoon` | colliders, contact_damage, death, drops, dud, explosion_effect, explosion_sound, floor_y, frozen_colours, health, health_shades, holes, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, opening_delay, paths, picture_offset, pre_fall_wait, reactions, scene, shots, smoke_effect, speed_curve, standing, status_sounds, stunned_while_hurt, timelines, wall_crumble, wall_drops, wall_explosion_effect, wall_updates, wall_x |
| `bosses/botwoon_segment.json` | `BotwoonSegment` | dud_sound |
| `bosses/ceres_ridley.json` | `Ridley` | arena_colours, arena_reveal_step_updates, arena_reveal_updates, baby_cry_sound, before_roar_updates, body_fade_step_updates, bounce_sound, breakup, colliders, colours, contact_damage, death, death_drops, death_explosions, death_lunges, drop_scatter, drops, dud, dust_effect, explosion_effect, explosion_sound, eye_fade_step_updates, eye_hold_updates, fade_steps, flight_bounds, frozen_colours, health, health_bands, hit_flash_updates, hits_to_drive_off, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, liquid, picture_offset, piece_drops, piece_end_effect, pose_boxes, reactions, reveal_delay, roar_hold_updates, roar_sound, samus_low_energy, scattered_drops, scene, shots, standing, status_sounds, stunned_while_hurt, tail_damage, tail_pictures, tail_tip_arc_start, tail_tip_pictures, timelines, touch_margin_across, touch_margin_down, touch_window_height, touch_window_width, wing_pictures, wounded_health |
| `bosses/crocomire.json` | `Crocomire` | acid_script, acid_smoke_depth, acid_smoke_effect, acid_smoke_updates, acid_sound, acid_sound_updates, big_dud_effect, break_through_patch, bridge_approach_x, bridge_collapse_x, bridge_fragments, bridge_sound, bridge_wall_patch, charged_beam_steps, claw_push, colliders, contact_damage, crumble_sound, death, death_drops, drops, dud, dud_effect, dust_effect, explosion_sound, fall_delay, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, latched_flash_updates, melt_looks, melt_updates, missile_steps, mouth_shot_flash, mouth_shot_hold, mouth_shot_screen_reach, picture_offset, poses, power_bomb_flash, power_bomb_steps, reactions, risen_y, rumble_sound, rumbles, samus_in_view_at_break_out, samus_in_view_facing_left, samus_in_view_facing_right, scene, screens, shake_sound, shots, sinking_half_height, skeleton_wall_patch, spike_pieces, spike_wall_breaking_patch, spike_wall_charge_x, spiked_wall_updates, spit, spit_sound, standing, status_sounds, step_back_screen_reach, stunned_while_hurt, submerged_pause, sunken_y, super_missile_steps, timelines, tongue_across, volley, wake_distance, wall_approach_x, wall_break_sound |
| `bosses/draygon.json` | `Draygon` | bubble_effect, burial_brood, cannon_choice, cannon_turns, chase_speed, colliders, contact_damage, dancer_effect, death, death_drops, drop_scatter, drops, dud, dust_effect, dying_scatter, escape_presses, eye_bubble_effect, facing_colliders, foam_effect, frozen_colours, goop_range, goops_per_pass, grapple_shock_damage, health, health_bands, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, intro_dance, intro_dance_updates, intro_dancer_delays, intro_updates, picture_offset, reactions, right_side_distance, scattered_drops, scene, shots, smoke_effect, standing, status_sounds, stunned_while_hurt, swim_line_y, swoop_quickening, swoop_quickening_limit, swoop_quickening_per_hit, timelines, whip_shake_strength |
| `bosses/draygon_cannon.json` | `DraygonCannon` | colliders, contact_damage, death, drops, dud, frozen_colours, grapple_drain, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, picture_offsets, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `bosses/draygon_cannon_shot.json` | `DraygonCannonShot` | chamber_size |
| `bosses/draygon_goop.json` | `DraygonGoop` | chamber_size, most_stuck, reach_across, reach_down, stack_spacing, stack_top, stuck_timeline, stuck_updates |
| `bosses/golden_torizo.json` | `Torizo` | awakening_timeline, belly_glow, close_behind, close_in_front, colliders, colourings, contact_damage, death, death_drops, drop_scatter, drops, dud, eggs_health, face_health, fight_body, first_attack_missiles, frozen_colours, glowing_bellies, gut_health, health, health_colourings, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_shake_strength, orb_speed_across, orb_speed_up, orbs_per_burst, picture_offset, reactions, repeated_jump_steps, scattered_drops, scene, shots, space_jump_updates, stagger_health, standing, start_colouring, start_look, start_timeline, status_sounds, stunned_while_hurt, timelines, turn_delay |
| `bosses/golden_torizo_drool.json` | `TorizoDrool` | drag, drift, gravity, timelines |
| `bosses/golden_torizo_orb.json` | `TorizoOrb` | bounce_drag, bounces, gravity, timelines |
| `bosses/golden_torizo_sonic_boom.json` | `TorizoSonicBoom` | quickening, timelines |
| `bosses/kraid.json` | `Kraid` | arm_poses, backdrop_fade_steps, backdrop_fades, big_dud_effect, body_edge, ceiling_rocks, colliders, contact_damage, death, death_colours, death_drops, death_spikes, drops, dud, dud_effect, dud_sound, eye_colours, foot_poses, frozen_colours, head_poses, health, health_shades, hurt_colours, hurt_flash, hurt_flash_updates, hurt_sound, in_front_of_tiles, lunge_delay_updates, mouth_dud_effect, mouth_hit_colours, picture_offset, reactions, rise_wait_updates, rock_sound, samus_in_view_facing_left, samus_in_view_facing_right, scattered_drops, scene, shots, sink_crumbles, spit, spit_cadence_updates, standing, status_sounds, stunned_while_hurt, thinking_step_updates, timelines, walks |
| `bosses/kraid_ceiling_rock.json` | `KraidRock` | drift, drift_limit, gravity |
| `bosses/kraid_lint.json` | `KraidLint` | charge_updates, colliders, contact_damage, death, drops, dud, emerge_pixels, fire_sound, fire_speed, frozen_colours, harmless_x, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, point_x, reactions, reload_updates, return_x, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `bosses/kraid_nail.json` | `KraidNail` | below_arm, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, launch_delay, launch_reach, ledges, past_ledges_left, picture_offset, reactions, scene, second_death_effect, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `bosses/kraid_rock.json` | `KraidRock` | drift, drift_limit, gravity |
| `bosses/kraid_second_nail.json` | `KraidNail` | below_arm, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, launch_delay, launch_reach, ledges, past_ledges_left, picture_offset, reactions, scene, second_death_effect, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `bosses/mother_brain.json` | `MotherBrain` | ascent_dust, ascent_dust_sound, attack_cry_sound, big_breath_effect, big_dust_effect, big_explosion_effect, ceiling_patch, charge_sound, charge_stop_sound, colliders, colours, contact_damage, contacts, corpse_dust_effect, corpse_dust_sound, death, death_explosions, door_fragment_effect, drained_grey_step_updates, drops, dud, dust_effect, escape_door_change, escape_door_dust, escape_door_fragments, explosion_effect, explosion_sound, fake_death_explosions, fake_death_grey_step_updates, finish_off_energy, first_phase_health, footstep_sound, from_grey_step_updates, frozen_colours, full_strength_health, hand_beam_sound, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, laser_sound, liquid, mural_patches, picture_offset, rainbow_beam_sound, rainbow_beam_stop_sound, rainbow_explosions, reactions, room_flash, room_lights, samus_stands_energy, scene, sealed_wall_dust, sealed_wall_patches, second_phase_health, shapes, shots, small_breath_effect, smoke_effect, standing, status_sounds, stunned_while_hurt, third_phase_health, timelines, tube_drops |
| `bosses/mother_brain_baby.json` | `MotherBrainBaby` | colliders, colours, contact_damage, cry_sound, death, death_sound, drops, dud, dust_effect, explosion_effect, explosion_sound, frozen_colours, heal_sound, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, remorse_cry_sound, scene, shielding_health, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `bosses/mother_brain_bomb.json` | `MotherBrainBomb` | dust_effect, explosion_effect, explosion_sound, flame_damage, flare, floor, right_wall |
| `bosses/mother_brain_ceiling_pipe.json` | `MotherBrainCeilingPipe` | floor, gravity |
| `bosses/mother_brain_charge_particle.json` | `MotherBrainDrool` | floor, release_drop, splash_rise, splash_timeline |
| `bosses/mother_brain_drool.json` | `MotherBrainDrool` | floor, release_drop, splash_rise, splash_timeline |
| `bosses/mother_brain_dying_drool.json` | `MotherBrainDrool` | floor, release_drop, splash_rise, splash_timeline |
| `bosses/mother_brain_glass.json` | `MotherBrainGlass` | burst_updates, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shard_arcs, shard_drop, shatter_sound, shatter_updates, shattered_patch, shots, stages, standing, status_sounds, stunned_while_hurt, timelines |
| `bosses/mother_brain_glass_shard.json` | `MotherBrainGlassShard` | bottom, gravity, sparkle_centre, sparkle_effect, sparkle_spread |
| `bosses/mother_brain_ring.json` | `MotherBrainRing` | floor, mouth_updates, top, view_right |
| `bosses/mother_brain_turret.json` | `MotherBrainTurret` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, least_fire_wait, least_turn_wait, muzzles, picture_offset, reactions, scene, shots, smoke_effect, standing, status_sounds, stunned_while_hurt, timelines, view_across, view_down, view_height, view_width |
| `bosses/mother_brain_turret_bullet.json` | `MotherBrainTurretBullet` | smoke_timeline |
| `bosses/phantoon.json` | `Phantoon` | appear_sounds, big_explosion_effect, big_explosion_sound, cleared_place, colliders, contact_damage, death, death_drops, drop_scatter, drops, dud, dying_cry, fade_steps, fight_door, flame_sound, frozen_colours, health, health_bands, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, path, picture_offset, power_on, rage_sound, rain_patterns, reactions, round_damage, scattered_drops, scene, shot_cry, shots, small_explosion_effect, small_explosion_sound, spiral_sound, standing, status_sounds, stunned_while_hurt, timelines |
| `bosses/phantoon_flame.json` | `PhantoonFlame` | burning_timeline, drift_speed, falling_timeline, gravity, landing_drop, landing_pause, landing_timeline, leap_speed, rain_impact_timeline, rain_sound, resting_timeline, ring_hold_updates, ring_radius |
| `bosses/ridley.json` | `Ridley` | arena_colours, arena_reveal_step_updates, arena_reveal_updates, baby_cry_sound, before_roar_updates, body_fade_step_updates, bounce_sound, breakup, colliders, colours, contact_damage, death, death_drops, death_explosions, death_lunges, drop_scatter, drops, dud, dust_effect, explosion_effect, explosion_sound, eye_fade_step_updates, eye_hold_updates, fade_steps, flight_bounds, frozen_colours, health, health_bands, hit_flash_updates, hits_to_drive_off, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, liquid, picture_offset, piece_drops, piece_end_effect, pose_boxes, reactions, reveal_delay, roar_hold_updates, roar_sound, samus_low_energy, scattered_drops, scene, shots, standing, status_sounds, stunned_while_hurt, tail_damage, tail_pictures, tail_tip_arc_start, tail_tip_pictures, timelines, touch_margin_across, touch_margin_down, touch_window_height, touch_window_width, wing_pictures, wounded_health |
| `bosses/ridley_fireball.json` | `RidleyFireball` | final_timeline, flame, flame_speed, flare_across, flare_down, is |
| `bosses/ridley_flame.json` | `RidleyFireball` | final_timeline, flame, flame_speed, flare_across, flare_down, is |
| `bosses/ridley_flare.json` | `RidleyFireball` | final_timeline, flame, flame_speed, flare_across, flare_down, is |
| `bosses/spore_spawn.json` | `SporeSpawn` | ceiling_above, ceiling_crumble, ceiling_dust_effect, colliders, contact_damage, death, death_drops, descent_speed, drops, dud, dust_effect, emitters, explosion_effect, explosion_sound, fast_sway_step, fast_swing_below, frozen_colours, hardening_colours, hardening_sound, health, health_shades, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, poses, reactions, scene, shots, stalk_anchor_above, stalk_body_gap, standing, start_rise, status_sounds, stunned_while_hurt, sway_widening, timelines, vertical_sway_narrowing, widened_sway_limit |
| `bosses/spore_spawn_spore.json` | `SporeSpawnSpore` | burst_timeline, drift, fall_distance |
| `bosses/torizo_drool.json` | `TorizoDrool` | drag, drift, gravity, timelines |
| `bosses/torizo_egg.json` | `TorizoEgg` | bounce_drag, hatch_updates, quickening, timelines |
| `bosses/torizo_eye_beam.json` | `TorizoEyeBeam` | timelines |
| `bosses/torizo_orb.json` | `TorizoOrb` | bounce_drag, bounces, gravity, timelines |
| `bosses/torizo_shot.json` | `CuedProjectile` | timelines |
| `bosses/torizo_sonic_boom.json` | `TorizoSonicBoom` | quickening, timelines |
| `bosses/torizo_super_missile.json` | `TorizoSuperMissile` | gravity, throw_speed, timelines |
| `cinematics/intro_egg.json` | `IntroEgg` | colliders, cry_sound, hatch_sound, picture_offset, scene, shell, shell_curve_updates, shell_offset, slime, slime_splash, timelines |
| `cinematics/intro_mother_brain.json` | `IntroMotherBrain` | big_explosion, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, ring, scene, shots, small_explosion, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/alcoon.json` | `Alcoon` | colliders, contact_damage, death, drops, dud, emerge_across_distance, emerge_down_distance, emerge_jump_speed, emerge_sound, fire_sound, frozen_colours, gravity, health, hide_distance, hide_jump_speed, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, muzzle_across, muzzle_up, picture_offset, reactions, scene, shots, standing, status_sounds, stride, stunned_while_hurt, timelines |
| `enemies/alcoon_fireball.json` | `AlcoonFireball` | slowing, steady_speed |
| `enemies/armored_zoomer.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/atomic.json` | `Atomic` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/baby_metroid.json` | `BabyMetroid` | beats_a_cry, calm_pulse_updates, colliders, contact_damage, cry_beat, cry_sound, death, drops, dud, feeding_cry_sound, feeding_pulse_updates, fly_away_cry_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, pulse_beats, reactions, records_as_it_lets_go, remorse_cry_sound, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, walls_down_patch, walls_up_patch |
| `enemies/baby_turtle.json` | `BabyTurtle` | colliders, contact_damage, crawl_speed, death, drops, dud, frozen_colours, health, hide_updates, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, rider_left_delay, scene, shots, spin_fall_speed, spin_speed, standing, status_sounds, stunned_while_hurt, timelines, travel_distance |
| `enemies/beetom.json` | `Beetom` | bite_every, cling_above, colliders, contact_damage, crawl_speed, crawl_updates, death, drop_speed, drops, dud, fastest_mark, feeding_sound, feeding_sound_every, feeding_sound_least_energy, flung_marks, flung_speed, frozen_colours, health, hop_speed, hurt_colours, hurt_flash_updates, hurt_sound, idle_updates, in_front_of_tiles, ledge_reach, long_hop_height, long_hop_marks, lunge_aim_marks, lunge_distance, lunge_falling_marks, lunge_height, lunge_rising_marks, lunge_speed, picture_offset, reactions, scene, shake_off_count, short_hop_height, short_hop_marks, shots, speed_curve, standing, status_sounds, stunned_while_hurt, thrown_distance, timelines |
| `enemies/boulder.json` | `Boulder` | bouncing_travel_step, break_effect, break_sound, colliders, contact_damage, death, drops, dud, fastest_bouncing_mark, fastest_rolling_mark, first_rebound_mark, frozen_colours, ground_reach, health, hurt_colours, hurt_flash_updates, hurt_sound, impact_sound, in_front_of_tiles, picture_offset, reactions, rebound_marks, rolling_travel_step, scene, shots, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/boyon.json` | `Boyon` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/bull.json` | `Bull` | acceleration_step, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, kick_acceleration, kick_guard_updates, kick_speed, off_target_turn, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, wait_updates |
| `enemies/cacatac.json` | `Cacatac` | attack_chances, colliders, contact_damage, death, diagonal_spike_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, spike_speed, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/choot.json` | `Choot` | ascent_step, colliders, contact_damage, death, drops, dud, falling_paths, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, scene, shots, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/chozo_statue_lower_norfair.json` | `ChozoStatue` | colliders, contact_damage, death, drops, dud, footstep_depth, footstep_effect, footstep_scatter, frozen_colours, hand_patch, hand_plug, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, lowering_delay, picture_offset, plug_crumble, plug_patches, reactions, scene, shots, shut_patch, standing, status_sounds, stunned_while_hurt, timelines, way_patch |
| `enemies/chozo_statue_wrecked_ship.json` | `ChozoStatue` | colliders, contact_damage, death, drops, dud, footstep_depth, footstep_effect, footstep_scatter, frozen_colours, hand_patch, hand_plug, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, lowering_delay, picture_offset, plug_crumble, plug_patches, reactions, scene, shots, shut_patch, standing, status_sounds, stunned_while_hurt, timelines, way_patch |
| `enemies/corpse_ripper_level.json` | `Corpse` | colliders, contact_damage, death, disturbed_updates, drops, dud, dust_effect, dust_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, look, picture_offset, reactions, rows, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/corpse_ripper_tilted.json` | `Corpse` | colliders, contact_damage, death, disturbed_updates, drops, dud, dust_effect, dust_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, look, picture_offset, reactions, rows, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/corpse_skree.json` | `Corpse` | colliders, contact_damage, death, disturbed_updates, drops, dud, dust_effect, dust_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, look, picture_offset, reactions, rows, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/corpse_zoomer_on_its_back.json` | `Corpse` | colliders, contact_damage, death, disturbed_updates, drops, dud, dust_effect, dust_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, look, picture_offset, reactions, rows, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/corpse_zoomer_upright.json` | `Corpse` | colliders, contact_damage, death, disturbed_updates, drops, dud, dust_effect, dust_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, look, picture_offset, reactions, rows, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/covern.json` | `Covern` | bob_quickening, bob_start_speed, brightening, colliders, contact_damage, dark, death, drops, dud, first_extra_delay, flicker, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, lead_distance, materialising, picture_offset, reactions, reappearance_delay, scene, shots, standing, status_sounds, steady_course_updates, still_updates, stunned_while_hurt, timelines, vanishing, visible_updates |
| `enemies/dead_sidehopper.json` | `DeadSidehopper` | colliders, contact_damage, death, disturbed_updates, drain, drain_step_updates, drained, drops, dud, dust_effect, dust_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, pause_updates, picture_offset, reactions, rows, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/dead_torizo.json` | `DeadTorizo` | colliders, contact_damage, death, disturbed_updates, drops, dud, dust_effect, dust_sound, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, look, picture_offset, reactions, rows, sand_line_updates, sand_lines, sand_rows, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, touch_areas |
| `enemies/dessgeega.json` | `Hopper` | across_speed, big_hop_height, big_hop_step, colliders, contact_damage, death, drops, dud, fastest_mark, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, small_hop_height, small_hop_step, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/dessgeega_large.json` | `Hopper` | across_speed, big_hop_height, big_hop_step, colliders, contact_damage, death, drops, dud, fastest_mark, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, small_hop_height, small_hop_step, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/dragon.json` | `Dragon` | colliders, contact_damage, death, drops, dud, fireball_rise, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, muzzle_across, muzzle_up, picture_offset, reactions, rise_updates, scene, shots, shots_per_attack, spit_sound, standing, status_sounds, stunned_while_hurt, timelines, wait_before_rising, wait_before_sinking |
| `enemies/evir.json` | `Evir` | arms_across, arms_down, colliders, contact_damage, death, drops, dud, frozen_colours, grip_across, grip_down, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/evir_spit.json` | `EvirSpit` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, regrow_distance, regrow_margin, scene, shots, speed, standing, status_sounds, stunned_while_hurt, throw_distance, timelines |
| `enemies/eye_door_eye.json` | `EyeDoorEye` | colliders, contact_damage, death, drops, dud, dud_sound, frozen_colours, health, hit_sound, hits_to_destroy, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, in_front_reach, picture_offset, puff_at, puff_effect, pulse_reach, reactions, scene, shots, smoke, smoke_effect, spit_from, spit_sound, standing, status_sounds, stunned_while_hurt, sweat_from, sweat_launch, timelines, wake_reach |
| `enemies/eye_door_spit.json` | `EyeDoorSpit` | burst_timeline |
| `enemies/eye_door_sweat.json` | `EyeDoorSweat` | gravity, splash_effect |
| `enemies/face_block.json` | `FaceBlock` | colliders, contact_damage, death, drops, dud, frozen_colours, glow, glow_updates, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, wakes_with |
| `enemies/fake_kraid.json` | `FakeKraid` | colliders, contact_damage, cry_sound, death, death_drops, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, spike_sound, standing, status_sounds, step_pixels, stunned_while_hurt, timelines |
| `enemies/falling_spark.json` | `FallingSpark` | fall_speed_limit, gravity, skip_lift, skip_speed, skitter_timeline, skitter_times, trail_effect, trail_every |
| `enemies/fireflea.json` | `Fireflea` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, second_death_effect, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/fune.json` | `Fune` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, mouth_drop, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/gamet.json` | `Gamet` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, rise_speed, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/geega.json` | `Geega` | colliders, contact_damage, death, drops, dud, emergence_delay, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, speed_curve, standing, status_sounds, stunned_while_hurt, swoop_distance, swoop_start_mark, timelines, trigger_distance, trigger_height |
| `enemies/geruta.json` | `Swooper`, `SwooperFlames` | across_speed, colliders, contact_damage, death, dive_sound, dive_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, idles_whenever_perched, in_front_of_tiles, lift, picture_offset, reach, reactions, return_sound, return_speed, scene, shots, slow_dive_speed, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/geruta_flames.json` | `SwooperFlames` | across_speed, colliders, contact_damage, death, dive_sound, dive_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, idles_whenever_perched, in_front_of_tiles, lift, picture_offset, reach, reactions, return_sound, return_speed, scene, shots, slow_dive_speed, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/grapple_ripper.json` | `Ripper` | can_be_latched, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/hibashi.json` | `Hibashi` | colliders, contact_damage, death, drops, dud, first_wait, frozen_colours, half_width, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/holtz.json` | `Swooper` | across_speed, colliders, contact_damage, death, dive_sound, dive_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, idles_whenever_perched, in_front_of_tiles, lift, picture_offset, reach, reactions, return_sound, return_speed, scene, shots, slow_dive_speed, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/holtz_flames.json` | `SwooperFlames` | across_speed, colliders, contact_damage, death, dive_sound, dive_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, idles_whenever_perched, in_front_of_tiles, lift, picture_offset, reach, reactions, return_sound, return_speed, scene, shots, slow_dive_speed, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/jet_ripper.json` | `Ripper` | can_be_latched, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/kago.json` | `Kago` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shake_reach, shake_strength, shake_updates, shake_way, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/kago_bug.json` | `KagoBug` | across_speed, clear_distance, fall_start_speed, falling_timeline, first_sound_after, gravity, homing_distance, jump_speed, jump_start_timeline, landed_timeline, shortest_wait, sound |
| `enemies/kamer.json` | `Shutter` | activation_sound, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/ki_hunter_acid.json` | `KiHunterAcid` | fastest_fall, gravity, launch_shift, splash |
| `enemies/ki_hunter_green.json` | `KiHunter` | colliders, contact_damage, death, drops, dud, frozen_colours, gravity, health, hop_across_speed, hop_up_speed, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_wait, patrol_depth, patrol_rise, patrol_speed, picture_offset, reactions, scene, shots, speed_curve, spit_height, spit_range, spit_reach, spit_sound, spit_wait, standing, status_sounds, strike_after_steps, stunned_while_hurt, swoop_distance, swoop_fastest_turn, swoop_least_depth, swoop_quickening, timelines, wing_arc_climb, wing_arc_radius, wing_arc_step, wing_half_height, wing_half_width |
| `enemies/ki_hunter_red.json` | `KiHunter` | colliders, contact_damage, death, drops, dud, frozen_colours, gravity, health, hop_across_speed, hop_up_speed, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_wait, patrol_depth, patrol_rise, patrol_speed, picture_offset, reactions, scene, shots, speed_curve, spit_height, spit_range, spit_reach, spit_sound, spit_wait, standing, status_sounds, strike_after_steps, stunned_while_hurt, swoop_distance, swoop_fastest_turn, swoop_least_depth, swoop_quickening, timelines, wing_arc_climb, wing_arc_radius, wing_arc_step, wing_half_height, wing_half_width |
| `enemies/ki_hunter_yellow.json` | `KiHunter` | colliders, contact_damage, death, drops, dud, frozen_colours, gravity, health, hop_across_speed, hop_up_speed, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_wait, patrol_depth, patrol_rise, patrol_speed, picture_offset, reactions, scene, shots, speed_curve, spit_height, spit_range, spit_reach, spit_sound, spit_wait, standing, status_sounds, strike_after_steps, stunned_while_hurt, swoop_distance, swoop_fastest_turn, swoop_least_depth, swoop_quickening, timelines, wing_arc_climb, wing_arc_radius, wing_arc_step, wing_half_height, wing_half_width |
| `enemies/kzan.json` | `Kzan` | colliders, contact_damage, death, drops, dud, fall_quickening, fastest_fall, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_sound, picture_offset, reactions, rise_speed, rise_wait, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/magdollite.json` | `Magdollite` | attack_cooldown, attack_poll_updates, colliders, contact_damage, death, drops, dud, frozen_colours, glow, glow_updates, grows_at_full_height, health, hidden_depth, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, lava_drop, lava_glow, maximum_rise, most_lengths, picture_offset, pillar_length, reach_past_hand, reactions, scene, shots, smallest_reach, standing, status_sounds, stunned_while_hurt, sunk_depth, surfaced_depth, throw_sound, timelines |
| `enemies/mama_turtle.json` | `MamaTurtle` | awake_half_height, colliders, contact_damage, death, drops, dud, fall_quickening, fastest_fall, fastest_hover, frozen_colours, health, hover_quickening, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, peak_pause, picture_offset, reactions, ridden_climb_speed, ridden_peak, rise_updates, scene, shell_left, shell_right, shots, standing, status_sounds, stunned_while_hurt, timelines, wall_shake_strength, wall_shake_updates, wall_sound |
| `enemies/maridia_fly.json` | `Fly` | colliders, contact_damage, death, dive_across_speed, dive_down_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, rest_updates, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, wheel_step |
| `enemies/mella.json` | `Fly` | colliders, contact_damage, death, dive_across_speed, dive_down_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, rest_updates, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, wheel_step |
| `enemies/mellow.json` | `Fly` | colliders, contact_damage, death, dive_across_speed, dive_down_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, rest_updates, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, wheel_step |
| `enemies/metaree.json` | `Diver` | burrow_sound, burrow_updates, colliders, contact_damage, death, debris, debris_at, distance_per_speed, dive_sound, dive_speed, drift, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/metroid.json` | `Metroid` | aim_above, colliders, contact_damage, cries, death, drain_hundredths, drop_count, drops, dud, escape_flash_updates, fastest_chase, feeding_sound, feeding_sound_every, feeding_sound_least_energy, frozen_colours, frozen_updates, health, hurt_colours, hurt_flash_updates, hurt_sound, ice_flash_updates, in_front_of_tiles, latch_distance, picture_offset, reactions, recoil_sound, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/mochtroid.json` | `Mochtroid` | attached_speed, bite_every, colliders, contact_damage, death, drops, dud, fastest_flight, feeding_sound, feeding_sound_every, feeding_sound_least_energy, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/multiviola.json` | `Multiviola` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/namihe.json` | `Fune` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, mouth_drop, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/ninja_pirate_gold.json` | `NinjaPirate` | activation_distance, claw_attack_every, colliders, contact_damage, death, dive_speed_change, dive_start_speed, dive_step, drops, dud, flinch_distance, frozen_colours, gold_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, kick_distance, landing_dust_drop, landing_dust_effect, landing_dust_spread, midpoint_distance, picture_offset, poses, reactions, reflect_sound, reflect_unhittable_updates, return_step, scattered_drops, scene, shots, spin_climb_step, spin_speed_change, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/ninja_pirate_silver.json` | `NinjaPirate` | activation_distance, claw_attack_every, colliders, contact_damage, death, dive_speed_change, dive_start_speed, dive_step, drops, dud, flinch_distance, frozen_colours, gold_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, kick_distance, landing_dust_drop, landing_dust_effect, landing_dust_spread, midpoint_distance, picture_offset, poses, reactions, reflect_sound, reflect_unhittable_updates, return_step, scattered_drops, scene, shots, spin_climb_step, spin_speed_change, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/nuclear_waffle.json` | `NuclearWaffle` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, left_burst_effect, link_spacing, picture_offset, reactions, right_burst_effect, scene, shots, splash_effect, standing, status_sounds, stunned_while_hurt, surface_reach, surface_sound, sweep_middle, sweep_reach, timelines |
| `enemies/nuclear_waffle_link.json` | `NuclearWaffleLink` | dud_sound |
| `enemies/orange_zoomer.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/oum.json` | `Oum` | attack_cooldown, attack_reach, bounce_step, colliders, contact_damage, death, drops, dud, fastest_fall_mark, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, impact_loss_marks, in_front_of_tiles, picture_offset, poses, push_reach, pushing_reach_across, pushing_reach_down, reactions, roll_speed, scene, settling_bounces, shots, shove_distance, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/owtch.json` | `Owtch` | burial_depth, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, sink_chance, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/pirate_claw.json` | `PirateClaw` | sink, speed_change |
| `enemies/polyp.json` | `Polyp` | colliders, contact_damage, cooldowns, death, drops, dud, first_launch_mark, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, rock_drifts, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/polyp_rock.json` | `PolypRock` | curve_marks, fastest_fall_mark, speed_curve |
| `enemies/powamp.json` | `Powamp` | balloon_heights, burst_death, burst_death_second_place, burst_death_third_place, colliders, contact_damage, death, death_delay, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, inflation_updates, picture_offset, reactions, rest_updates, rise_distance, rise_speed, scene, shots, sink_speed, spike_quickening, standing, status_sounds, stunned_while_hurt, timelines, wiggle, wiggle_step_updates |
| `enemies/puyo.json` | `Puyo` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hops, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/rinka.json` | `Rinka` | aim_updates, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, puff_effect, reactions, scene, shots, speed, standing, status_sounds, stunned_while_hurt, timelines, view_margin |
| `enemies/rinka_spawner.json` | `RinkaSpawner` | colliders, picture_offset, scene, timelines |
| `enemies/rio.json` | `Rio` | across_speed, colliders, contact_damage, death, dive_sound, dive_speed, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, lift, picture_offset, reach, reactions, return_speed, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/ripper.json` | `Ripper` | can_be_latched, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/sbug.json` | `Sbug` | colliders, contact_damage, dash_updates, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, zigzag_leg_updates |
| `enemies/sciser.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/shaktool.json` | `Shaktool` | colliders, contact_damage, convergence_shares, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, orbit, part_half_size, parts, picture_offset, reactions, scene, shots, standing, status_sounds, straighten_at, straighten_restart, straightening_turn, stunned_while_hurt, timelines |
| `enemies/shutter_destroyable.json` | `Shutter` | activation_sound, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/shutter_growing.json` | `GrowingShutter` | activation_sound, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/shutter_shootable.json` | `Shutter` | activation_sound, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/sidehopper.json` | `Hopper` | across_speed, big_hop_height, big_hop_step, colliders, contact_damage, death, drops, dud, fastest_mark, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, small_hop_height, small_hop_step, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/sidehopper_large.json` | `Hopper` | across_speed, big_hop_height, big_hop_step, colliders, contact_damage, death, drops, dud, fastest_mark, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, small_hop_height, small_hop_step, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/sidehopper_tourian.json` | `Hopper` | across_speed, big_hop_height, big_hop_step, colliders, contact_damage, death, drops, dud, fastest_mark, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, small_hop_height, small_hop_step, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/skree.json` | `Diver` | burrow_sound, burrow_updates, colliders, contact_damage, death, debris, debris_at, distance_per_speed, dive_sound, dive_speed, drift, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/skultera.json` | `Skultera` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/sova.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/spark.json` | `Spark` | colliders, contact_damage, death, drip_below, drops, dud, extra_off_updates, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, spark_drifts, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/squeept.json` | `Squeept` | block_height, colliders, contact_damage, death, drops, dud, flip_speed, frozen_colours, gravity, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, jump_sound, launch_speeds, picture_offset, reactions, scene, screen_height, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/squeept_flame.json` | `SqueeptFlame` | colliders, picture_offset, scene, timelines |
| `enemies/suspensor_platform.json` | `Tripper` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, resting_depth, scene, shots, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/tripper.json` | `Tripper` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, resting_depth, scene, shots, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/viola.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/walking_pirate_gold.json` | `WalkingPirate` | colliders, contact_damage, death, drops, dud, firing_band, flinch_reach, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, ledge_reach_left, ledge_reach_right, muzzle_ahead, picture_offset, poses, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, walk_speed_left, walk_speed_right |
| `enemies/walking_pirate_green.json` | `WalkingPirate` | colliders, contact_damage, death, drops, dud, firing_band, flinch_reach, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, ledge_reach_left, ledge_reach_right, muzzle_ahead, picture_offset, poses, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, walk_speed_left, walk_speed_right |
| `enemies/walking_pirate_grey.json` | `WalkingPirate` | colliders, contact_damage, death, drops, dud, firing_band, flinch_reach, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, ledge_reach_left, ledge_reach_right, muzzle_ahead, picture_offset, poses, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, walk_speed_left, walk_speed_right |
| `enemies/walking_pirate_magenta.json` | `WalkingPirate` | colliders, contact_damage, death, drops, dud, firing_band, flinch_reach, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, ledge_reach_left, ledge_reach_right, muzzle_ahead, picture_offset, poses, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, walk_speed_left, walk_speed_right |
| `enemies/walking_pirate_red.json` | `WalkingPirate` | colliders, contact_damage, death, drops, dud, firing_band, flinch_reach, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, ledge_reach_left, ledge_reach_right, muzzle_ahead, picture_offset, poses, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, walk_speed_left, walk_speed_right |
| `enemies/walking_pirate_silver.json` | `WalkingPirate` | colliders, contact_damage, death, drops, dud, firing_band, flinch_reach, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, ledge_reach_left, ledge_reach_right, muzzle_ahead, picture_offset, poses, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, walk_speed_left, walk_speed_right |
| `enemies/wall_pirate_gold.json` | `WallPirate` | block_size, colliders, contact_damage, death, detection_band, drops, dud, fast_jump_turn, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, muzzle_above, muzzle_ahead, picture_offset, poses, reactions, scene, shots, slow_jump_short_by, slow_jump_turn, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/wall_pirate_grey.json` | `WallPirate` | block_size, colliders, contact_damage, death, detection_band, drops, dud, fast_jump_turn, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, muzzle_above, muzzle_ahead, picture_offset, poses, reactions, scene, shots, slow_jump_short_by, slow_jump_turn, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/wall_pirate_magenta.json` | `WallPirate` | block_size, colliders, contact_damage, death, detection_band, drops, dud, fast_jump_turn, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, muzzle_above, muzzle_ahead, picture_offset, poses, reactions, scene, shots, slow_jump_short_by, slow_jump_turn, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/wall_pirate_silver.json` | `WallPirate` | block_size, colliders, contact_damage, death, detection_band, drops, dud, fast_jump_turn, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, muzzle_above, muzzle_ahead, picture_offset, poses, reactions, scene, shots, slow_jump_short_by, slow_jump_turn, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/waver.json` | `Waver` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, speed, spins_at, standing, status_sounds, stunned_while_hurt, timelines, wave_height, wave_step |
| `enemies/work_robot.json` | `WorkRobot` | colliders, contact_damage, death, drops, dud, footstep_sound, frozen_colours, glow, gravity, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, laser_cooldown, laser_slant_speed, laser_sound, muzzle_above, muzzle_ahead, picture_offset, reactions, recoil_delay, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, touch_push, turn_delay |
| `enemies/work_robot_unpowered.json` | `WorkRobot` | colliders, contact_damage, death, drops, dud, footstep_sound, frozen_colours, glow, gravity, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, laser_cooldown, laser_slant_speed, laser_sound, muzzle_above, muzzle_ahead, picture_offset, reactions, recoil_delay, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, touch_push, turn_delay |
| `enemies/yapping_maw.json` | `YappingMaw` | bite_sound, colliders, contact_damage, death, drops, dud, frozen_colours, grab_cooldown, health, held_offsets, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, longest_reach, picture_offset, reactions, retracted_hold, root_distance, safety_distance, scene, shots, speed_curve, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/yard.json` | `Yard` | aggressive_crawl_speed, air_drag, bounce_sound, colliders, contact_damage, death, drops, dud, fall_speed_limit, falls_with_shake, frozen_colours, gravity, health, hiding_probe_reach, hiding_reach_above, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, kick_speeds, landing_speed_limit, picture_offset, reactions, scene, shot_launch_speed, shots, standing, status_sounds, stunned_while_hurt, timelines, turn_lookahead, turn_rest_updates |
| `enemies/zeb.json` | `PipeBug` | colliders, contact_damage, death, drops, dud, emergence_height, flight_step, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, respawn_wait, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, trigger_top, trigger_width |
| `enemies/zebbo.json` | `PipeBug` | colliders, contact_damage, death, drops, dud, emergence_height, flight_step, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, respawn_wait, scene, shots, standing, status_sounds, stunned_while_hurt, timelines, trigger_top, trigger_width |
| `enemies/zebetite.json` | `Zebetite` | barriers, colliders, contact_damage, death, drops, dud, fall_effect, frozen_colours, health, health_pictures, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, pair_health_pictures, pair_offset, picture_offset, reactions, scene, shot_sound, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/zeela.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/zero.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/zoa.json` | `Zoa` | colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reach, reactions, rise_speed, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/zoomer.json` | `Crawler` | colliders, contact_damage, death, drops, dud, falls_with_shake, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, landing_speed, picture_offset, pursues, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `hud/hud.json` | `Hud` | ammo_digits, area_folder, auto_reserve, counters, digits, energy_at, icons, max_counters, max_digits, minimap_at, minimap_backing, selected_max_digits, tank_empty, tank_full, tank_places, template, timer |
| `items/bombs.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/charge_beam.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/energy_tank.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/grapple_beam.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/gravity_suit.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/hi_jump_boots.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/ice_beam.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/missile_tank.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/morph_ball.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/plasma_beam.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/power_bomb_tank.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/reserve_tank.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/screw_attack.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/space_jump.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/spazer_beam.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/speed_booster.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/spring_ball.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/super_missile_tank.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/varia_suit.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/wave_beam.json` | `Item` | colliders, picture_offset, scene, timelines |
| `items/xray_scope.json` | `Item` | colliders, picture_offset, scene, timelines |
| `objects/ceres_door_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_door_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_elevator_door.json` | `CeresElevatorDoor` | blocked, colliders, explosion, explosion_sound, glow, picture_offset, scene, smoke, timelines |
| `objects/ceres_ridley_room_door.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_steam_down.json` | `Hazard` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/ceres_steam_left.json` | `Hazard` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/ceres_steam_right.json` | `Hazard` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/ceres_steam_up.json` | `Hazard` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/dachora.json` | `Dachora` | activation_sound, ceiling_sound, charge_sound, colliders, echo_spacing, echo_updates, glow_colours, launch_sound, picture_offset, scene, speed_sound, speed_stop_sound, timelines |
| `objects/door_cap_blue_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_eye_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_eye_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/elevator.json` | `Elevator` | arriving_speed, colliders, leaving_down_speed, leaving_down_speed_into_door, leaving_up_speed, picture_offset, scene, timelines |
| `objects/energy_station.json` | `Station` | colliders, picture_offset, refills, scene, timelines, works_when_full |
| `objects/escape_dachora.json` | `EscapeDachora` | colliders, picture_offset, scene, timelines |
| `objects/escape_etecoon.json` | `EscapeEtecoon` | colliders, picture_offset, scene, timelines |
| `objects/etecoon.json` | `Etecoon` | colliders, jump_sound, picture_offset, scene, timelines, wake_sound, wall_sound |
| `objects/gate.json` | `Gate` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_blue_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_blue_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_green_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_green_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_red_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_red_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_yellow_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch_yellow_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/glass_tube.json` | `GlassTube` | break_sound, bubble, colliders, crack, cracking, dud_sound, intact, mirrors, open_patch, picture_offset, scene, shards, shattered, timelines |
| `objects/gunship.json` | `Gunship` | bottom, bottom_below_top, colliders, descent_slows_above, dust_effects, glow, hover_sound, pad_above_top, pad_closed, pad_closing, pad_closing_sound, pad_opening, pad_opening_sound, picture_offset, saved_message_before_opening_updates, saved_message_hold_updates, saving_sound, saving_updates, scene, timelines, top |
| `objects/item_shell.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/map_station.json` | `Station` | colliders, picture_offset, refills, scene, timelines, works_when_full |
| `objects/missile_station.json` | `Station` | colliders, picture_offset, refills, scene, timelines, works_when_full |
| `objects/morph_ball_eye.json` | `MorphBallEye` | activation_sound, aims, beam_stop_sound, colliders, glow, glow_updates, mounts, picture_offset, scene, timelines, transition_updates |
| `objects/save_station.json` | `SaveStation` | colliders, fills_before_asking, picture_offset, refills, scene, timelines, works_when_full |
| `samus/power_bomb.json` | `PowerBomb` | blast_glows, blast_ovals, blast_reaches, flash_blast_glows, flash_blast_ovals, flash_blast_reaches, fuse_updates, height_parts, rehit_after, width_parts |
| `samus/samus.json` | `Samus` | arm_cannon, ball_roll, body_powers, bomb_jump_fuse_left, bomb_spread_charge_updates, bomb_spread_fuses, bomb_spread_throws, bomb_spread_updates_per_pixel, bomb_spread_wind_up_updates, boost_stage_step, boost_stride_counts, boost_stride_updates, boosted_dash_cap, breath_bubble_below_top, breath_bubble_effect, breath_bubble_every, breath_bubble_hold_updates, breath_high_sound, breath_low_sound, breath_mouth_above_top, can_crawl, can_crouch, can_jump_while_crawling, charge_flare, charge_pulse_updates, charge_sound_updates, charged_spin_updates, climb_per_pixel, crawl_bounce_fall_speed, crawl_bounce_speed, crawl_enter_pictures, crawl_leave_pictures, crawl_needs, crawl_second_bounce_speed, crouch_jump_lift, crouch_pictures, crouch_while_running, crystal_flash_ammunition, crystal_flash_drain_every, crystal_flash_energy_below, crystal_flash_energy_each, dash_acceleration, dash_action, dash_boost_needs, dash_cap, dash_stride_updates, fast_fall_look_speed, forms, grapple, grapple_origins, gravity_damage_over, half_width, hand_items, hard_landing_speed, hazard_invincible_updates, hazard_knockback_updates, hurt_end_count, hurt_flash_coloured_counts, hurt_recovery_count, hurt_sound_count, ice_special_attack_circle_hold_updates, ice_special_attack_circle_radius, invincible_updates, jump_boost_needs, jump_buffer_updates, jump_cut_speed, jump_start_pictures, jump_while_crawling_needs, jumpless_turn_aims, knockback_updates, land_effect, landing_pictures, low_energy, mediums, most_whole_across, muzzles, ongoing_damage_cancelled_by, refill_holds_invincibility, reserve_refill_per_update, reserves_keep_the_rest, room_damage_sound, room_damage_sound_every, room_damage_sound_least_energy, run_stride_updates, screw_attack_turn_pictures, shinespark_crash_updates, shinespark_echo_pool, shinespark_echo_shot, shinespark_least_energy, shinespark_lift, shinespark_most_rise, shinespark_rise_gain, shinespark_speed, shinespark_top_speed, shinespark_windup_updates, shot_heights, space_jump_turn_pictures, spark_finished_glow_updates, spark_glow_updates, spark_hurt_count, spark_windup_glow_updates, special_attack_trails, special_attack_updates, special_attacks, spin_landing_pictures, spin_start_updates, spin_turn_pictures, stand_pictures, standing_turn_pictures, starting_energy, stored_shine_sound_updates, stored_shine_updates, suit_light, timelines, turn_pictures, underwater_spin_sound_pictures, varia_damage_over, wall_jump_effect, wall_jump_effect_behind, wall_jump_launch_pictures, wall_jump_reach, wall_jump_ready_pictures, weapons, xray_aim_bands, xray_closing_updates, xray_reach, xray_shows_backdrops_scrolling_with_room, xray_swing_step, xray_warm_up_updates, xray_widening_step, xray_widest_half_width |

## Room layouts

Each is a terrain layout. Those with patches listed must hold patches of those names.

| File | Patches |
| --- | --- |
| `cinematics/intro_discovery_room.json` |  |
| `cinematics/intro_mother_brain_room.json` |  |
| `rooms/brinstar/alpha_power_bomb_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/below_spazer_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/beta_power_bomb_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/big_pink_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/billy_mays_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/blue_brinstar_boulders_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/blue_brinstar_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/brinstar_pre_map_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/brinstar_reserve_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/caterpillar_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/construction_zone_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/dachora_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/early_supers_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/energy_refill_room_door_on_right_in_blue_refill.json` |  |
| `rooms/brinstar/etecoon_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/etecoon_super_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/first_missile_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_beetoms_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_firefleas_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_main_shaft_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_main_shaft_in_green_blue_brinstar_way_down.json` |  |
| `rooms/brinstar/green_brinstar_missile_refill_in_yellow_refill.json` |  |
| `rooms/brinstar/green_hill_zone_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/hellway_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/hopper_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/kraid_eye_door_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/kraid_in_kraid.json` | ceiling_clear, ceiling_fill_clear, spikes_clear |
| `rooms/brinstar/kraid_refill_in_yellow_refill.json` |  |
| `rooms/brinstar/map_station_room_door_on_right_in_map_statues.json` |  |
| `rooms/brinstar/mini_kraid_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/morph_ball_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/noob_bridge_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/pink_brinstar_hoppers_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/pink_brinstar_power_bombs_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/red_brinstar_firefleas_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/red_tower_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/save_room_door_on_left_in_save_station.json` |  |
| `rooms/brinstar/save_room_door_on_right_in_save_station.json` |  |
| `rooms/brinstar/skree_boost_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/spazer_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/spore_spawn_farming_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/spore_spawn_in_green_blue_brinstar.json` | ceiling_open |
| `rooms/brinstar/spore_spawn_kihunters_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/spore_spawn_super_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/varia_suit_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_energy_tank_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_entrance_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_kihunter_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_zeela_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/waterway_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/xray_scope_in_red_brinstar_kraid.json` |  |
| `rooms/ceres/ceres_elevator_in_blue_ceres_elevator.json` |  |
| `rooms/ceres/ceres_elevator_in_white_ceres_elevator.json` |  |
| `rooms/ceres/ceres_ridley_hallway_in_blue_ceres.json` |  |
| `rooms/ceres/ceres_ridley_hallway_in_white_ceres.json` |  |
| `rooms/ceres/ceres_ridley_in_blue_ceres_ridley.json` |  |
| `rooms/ceres/ceres_ridley_in_white_ceres_ridley.json` |  |
| `rooms/ceres/dead_scientist_in_blue_ceres.json` |  |
| `rooms/ceres/dead_scientist_in_white_ceres.json` |  |
| `rooms/ceres/falling_tile_in_blue_ceres.json` |  |
| `rooms/ceres/falling_tile_in_white_ceres.json` |  |
| `rooms/ceres/magnet_stairs_in_blue_ceres.json` |  |
| `rooms/ceres/magnet_stairs_in_white_ceres.json` |  |
| `rooms/crateria/bomb_torizo_in_lower_crateria.json` | wall_shot_blocks |
| `rooms/crateria/bowling_alley_path_in_upper_crateria.json` |  |
| `rooms/crateria/climb_in_lower_crateria.json` |  |
| `rooms/crateria/climb_in_old_tourian.json` |  |
| `rooms/crateria/crab_maze_in_upper_crateria.json` |  |
| `rooms/crateria/crateria_kihunter_in_upper_crateria.json` |  |
| `rooms/crateria/crateria_power_bombs_in_upper_crateria.json` |  |
| `rooms/crateria/crateria_super_in_lower_crateria.json` |  |
| `rooms/crateria/crateria_tube_in_upper_crateria.json` |  |
| `rooms/crateria/east_ocean_in_upper_crateria.json` |  |
| `rooms/crateria/elevator_to_blue_brinstar_in_lower_crateria.json` |  |
| `rooms/crateria/final_missile_bombway_in_lower_crateria.json` |  |
| `rooms/crateria/final_missile_in_lower_crateria.json` |  |
| `rooms/crateria/flyway_in_lower_crateria.json` |  |
| `rooms/crateria/forgotten_highway_elbow_in_upper_crateria.json` |  |
| `rooms/crateria/forgotten_highway_elevator_in_lower_crateria.json` |  |
| `rooms/crateria/forgotten_highway_kagos_in_upper_crateria.json` |  |
| `rooms/crateria/gauntlet_energy_tank_in_upper_crateria.json` |  |
| `rooms/crateria/gauntlet_entrance_in_upper_crateria.json` |  |
| `rooms/crateria/green_brinstar_elevator_in_lower_crateria.json` |  |
| `rooms/crateria/green_pirates_shaft_in_lower_crateria.json` |  |
| `rooms/crateria/landing_site_in_upper_crateria.json` |  |
| `rooms/crateria/lower_mushrooms_in_lower_crateria.json` |  |
| `rooms/crateria/map_station_room_door_on_left_in_map_statues.json` |  |
| `rooms/crateria/moat_in_upper_crateria.json` |  |
| `rooms/crateria/parlor_in_upper_crateria.json` | animals_passage_open |
| `rooms/crateria/pit_in_lower_crateria.json` |  |
| `rooms/crateria/pit_in_old_tourian.json` |  |
| `rooms/crateria/pre_bowling_in_upper_crateria.json` |  |
| `rooms/crateria/pre_map_flyway_in_lower_crateria.json` |  |
| `rooms/crateria/red_brinstar_elevator_in_lower_crateria.json` |  |
| `rooms/crateria/save_room_door_on_right_in_save_station.json` |  |
| `rooms/crateria/statues_hallway_in_statues_hall.json` |  |
| `rooms/crateria/statues_in_map_statues.json` | floor_clear |
| `rooms/crateria/terminator_in_lower_crateria.json` |  |
| `rooms/crateria/west_ocean_in_upper_crateria.json` |  |
| `rooms/maridia/aqueduct_in_sandy_maridia.json` |  |
| `rooms/maridia/below_botwoon_energy_tank_in_sandy_maridia.json` |  |
| `rooms/maridia/botwoon_energy_tank_in_sandy_maridia.json` |  |
| `rooms/maridia/botwoon_hallway_in_sandy_maridia.json` |  |
| `rooms/maridia/botwoon_in_sandy_maridia.json` | wall_down |
| `rooms/maridia/botwoon_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/bug_sand_hole_in_sandy_maridia.json` |  |
| `rooms/maridia/butterfly_in_sandy_maridia.json` |  |
| `rooms/maridia/colosseum_in_sandy_maridia.json` |  |
| `rooms/maridia/crab_hole_in_sandless_maridia.json` |  |
| `rooms/maridia/crab_shaft_in_sandless_maridia.json` |  |
| `rooms/maridia/crab_tunnel_in_sandless_maridia.json` |  |
| `rooms/maridia/draygon_in_draygon.json` | draygon_cannon_lower_left_broken, draygon_cannon_lower_right_broken, draygon_cannon_upper_left_broken, draygon_cannon_upper_right_broken |
| `rooms/maridia/east_aqueduct_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/east_cactus_alley_in_sandy_maridia.json` |  |
| `rooms/maridia/east_pants_in_sandy_maridia.json` |  |
| `rooms/maridia/east_sand_hall_in_sandy_maridia.json` |  |
| `rooms/maridia/east_sand_hole_in_sandy_maridia.json` |  |
| `rooms/maridia/east_tunnel_in_sandless_maridia.json` |  |
| `rooms/maridia/energy_refill_room_door_on_left_in_blue_refill.json` |  |
| `rooms/maridia/fish_tank_in_sandless_maridia.json` |  |
| `rooms/maridia/glass_tunnel_default_in_sandless_maridia.json` |  |
| `rooms/maridia/glass_tunnel_when_maridia_noob_tube_broken_in_sandless_maridia.json` |  |
| `rooms/maridia/halfie_climb_in_sandy_maridia.json` |  |
| `rooms/maridia/kassiuz_in_sandless_maridia.json` |  |
| `rooms/maridia/main_street_in_sandless_maridia.json` |  |
| `rooms/maridia/mama_turtle_in_sandless_maridia.json` |  |
| `rooms/maridia/map_station_room_door_on_left_in_map_statues.json` |  |
| `rooms/maridia/maridia_elevator_in_sandless_maridia.json` |  |
| `rooms/maridia/maridia_missile_refill_in_blue_refill.json` |  |
| `rooms/maridia/mt_everest_in_sandless_maridia.json` |  |
| `rooms/maridia/northwest_maridia_bug_in_sandless_maridia.json` |  |
| `rooms/maridia/oasis_in_sandy_maridia.json` |  |
| `rooms/maridia/pants_in_sandy_maridia.json` |  |
| `rooms/maridia/plasma_beach_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/plasma_in_sandless_maridia.json` |  |
| `rooms/maridia/plasma_spark_in_sandless_maridia.json` |  |
| `rooms/maridia/plasma_tutorial_in_sandless_maridia.json` |  |
| `rooms/maridia/pseudo_plasma_spark_in_sandless_maridia.json` |  |
| `rooms/maridia/red_fish_in_sandless_maridia.json` |  |
| `rooms/maridia/save_room_door_on_left_in_save_station.json` |  |
| `rooms/maridia/save_room_door_on_right_in_save_station.json` |  |
| `rooms/maridia/save_room_doors_on_both_sides_in_save_station.json` |  |
| `rooms/maridia/shaktool_default_in_sandy_maridia.json` |  |
| `rooms/maridia/shaktool_when_shaktool_cleared_path_in_sandy_maridia.json` |  |
| `rooms/maridia/space_jump_in_sandy_maridia.json` |  |
| `rooms/maridia/springball_in_sandy_maridia.json` |  |
| `rooms/maridia/the_precious_in_sandy_maridia.json` |  |
| `rooms/maridia/thread_the_needle_in_sandless_maridia.json` |  |
| `rooms/maridia/toilet_in_sandy_maridia.json` |  |
| `rooms/maridia/watering_hole_in_sandless_maridia.json` |  |
| `rooms/maridia/west_aqueduct_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/west_cactus_alley_in_sandy_maridia.json` |  |
| `rooms/maridia/west_sand_hall_in_sandy_maridia.json` |  |
| `rooms/maridia/west_sand_hall_tunnel_in_sandless_maridia.json` |  |
| `rooms/maridia/west_sand_hole_in_sandy_maridia.json` |  |
| `rooms/maridia/west_tunnel_in_sandless_maridia.json` |  |
| `rooms/norfair/acid_snakes_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/acid_statue_in_heated_norfair.json` |  |
| `rooms/norfair/amphitheatre_in_heated_norfair.json` |  |
| `rooms/norfair/bat_cave_in_heated_norfair.json` |  |
| `rooms/norfair/bubble_mountain_in_heated_norfair.json` |  |
| `rooms/norfair/business_center_in_unheated_norfair.json` |  |
| `rooms/norfair/cathedral_entrance_in_heated_norfair.json` |  |
| `rooms/norfair/cathedral_in_heated_norfair.json` |  |
| `rooms/norfair/crocomire_escape_in_heated_norfair.json` |  |
| `rooms/norfair/crocomire_in_crocomire.json` | bridge_collapsed, bridge_crumbles_1, bridge_crumbles_2, spike_wall_open |
| `rooms/norfair/crocomire_speedway_in_heated_norfair.json` |  |
| `rooms/norfair/crumble_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/double_chamber_in_heated_norfair.json` |  |
| `rooms/norfair/energy_refill_room_door_on_left_in_blue_refill.json` |  |
| `rooms/norfair/fast_pillars_setup_in_heated_norfair.json` |  |
| `rooms/norfair/fast_ripper_in_heated_norfair.json` |  |
| `rooms/norfair/frog_speedway_in_unheated_norfair.json` |  |
| `rooms/norfair/golden_torizo_in_heated_norfair.json` |  |
| `rooms/norfair/grapple_beam_in_unheated_norfair.json` |  |
| `rooms/norfair/grapple_tutorial1_in_unheated_norfair.json` |  |
| `rooms/norfair/grapple_tutorial2_in_unheated_norfair.json` |  |
| `rooms/norfair/grapple_tutorial3_in_unheated_norfair.json` |  |
| `rooms/norfair/green_bubbles_missiles_in_heated_norfair.json` |  |
| `rooms/norfair/hi_jump_boots_in_unheated_norfair.json` |  |
| `rooms/norfair/hi_jump_energy_tank_in_unheated_norfair.json` |  |
| `rooms/norfair/ice_beam_acid_in_heated_norfair.json` |  |
| `rooms/norfair/ice_beam_gate_in_unheated_norfair.json` |  |
| `rooms/norfair/ice_beam_in_unheated_norfair.json` |  |
| `rooms/norfair/ice_beam_snake_in_heated_norfair.json` |  |
| `rooms/norfair/ice_beam_tutorial_in_heated_norfair.json` |  |
| `rooms/norfair/kronic_boost_in_heated_norfair.json` |  |
| `rooms/norfair/lava_dive_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_elevator_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_escape_power_bombs_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_farming_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_fireflea_in_unheated_norfair.json` |  |
| `rooms/norfair/lower_norfair_spring_ball_maze_in_heated_norfair.json` |  |
| `rooms/norfair/magdollite_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/main_hall_in_heated_norfair.json` |  |
| `rooms/norfair/map_station_room_door_on_right_in_map_statues.json` |  |
| `rooms/norfair/metal_pirates_in_heated_norfair.json` |  |
| `rooms/norfair/mickey_mouse_in_heated_norfair.json` |  |
| `rooms/norfair/norfair_reserve_tank_in_heated_norfair.json` |  |
| `rooms/norfair/pillar_in_heated_norfair.json` |  |
| `rooms/norfair/plowerhouse_in_heated_norfair.json` |  |
| `rooms/norfair/post_crocomire_farming_in_heated_norfair.json` |  |
| `rooms/norfair/post_crocomire_jump_in_unheated_norfair.json` |  |
| `rooms/norfair/post_crocomire_missile_in_unheated_norfair.json` |  |
| `rooms/norfair/post_crocomire_power_bombs_in_heated_norfair.json` |  |
| `rooms/norfair/post_crocomire_shaft_in_unheated_norfair.json` |  |
| `rooms/norfair/purple_farming_in_heated_norfair.json` |  |
| `rooms/norfair/purple_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/red_kihunter_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/red_pirate_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/ridley_energy_tank_in_heated_norfair.json` |  |
| `rooms/norfair/ridley_in_heated_norfair.json` |  |
| `rooms/norfair/rising_tide_in_heated_norfair.json` |  |
| `rooms/norfair/save_room_door_on_left_in_save_station.json` |  |
| `rooms/norfair/save_room_door_on_right_in_save_station.json` |  |
| `rooms/norfair/save_room_doors_on_both_sides_in_save_station.json` |  |
| `rooms/norfair/screw_attack_in_heated_norfair.json` |  |
| `rooms/norfair/single_chamber_in_heated_norfair.json` |  |
| `rooms/norfair/speed_booster_hall_in_heated_norfair.json` |  |
| `rooms/norfair/speed_booster_in_heated_norfair.json` |  |
| `rooms/norfair/spiky_acid_snakes_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/spiky_platforms_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/three_musketeers_in_heated_norfair.json` |  |
| `rooms/norfair/upper_norfair_farming_in_heated_norfair.json` |  |
| `rooms/norfair/upper_norfair_refill_in_blue_refill.json` |  |
| `rooms/norfair/volcano_in_heated_norfair.json` |  |
| `rooms/norfair/wasteland_in_heated_norfair.json` |  |
| `rooms/norfair/wave_beam_in_heated_norfair.json` |  |
| `rooms/norfair/worst_room_in_the_game_in_heated_norfair.json` |  |
| `rooms/tourian/big_boy_in_tourian.json` |  |
| `rooms/tourian/blue_hopper_in_tourian.json` |  |
| `rooms/tourian/dust_torizo_in_tourian.json` |  |
| `rooms/tourian/metroids1_in_tourian.json` |  |
| `rooms/tourian/metroids2_in_tourian.json` |  |
| `rooms/tourian/metroids3_in_tourian.json` |  |
| `rooms/tourian/metroids4_in_tourian.json` |  |
| `rooms/tourian/mother_brain_in_mother_brain.json` | ceiling_clear, escape_door, glass_cleared, glass_rim_gone, sealed_wall_1, sealed_wall_2, tube_gone_1, tube_gone_2, tube_gone_3, tube_gone_4, tube_gone_5, tube_gone_6, tube_gone_7, tube_gone_8, tube_gone_9 |
| `rooms/tourian/rinka_shaft_in_tourian.json` |  |
| `rooms/tourian/save_room_door_on_left_in_save_station.json` |  |
| `rooms/tourian/save_room_door_on_right_in_save_station.json` |  |
| `rooms/tourian/seaweed_in_tourian.json` |  |
| `rooms/tourian/tourian_escape1_in_tourian.json` |  |
| `rooms/tourian/tourian_escape2_in_tourian.json` |  |
| `rooms/tourian/tourian_escape3_in_tourian.json` |  |
| `rooms/tourian/tourian_escape4_in_tourian.json` |  |
| `rooms/tourian/tourian_eye_door_in_tourian.json` |  |
| `rooms/tourian/tourian_first_in_tourian.json` |  |
| `rooms/tourian/tourian_recharge_in_yellow_refill.json` |  |
| `rooms/wrecked_ship/assembly_line_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/assembly_line_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/attic_default_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/attic_when_area_boss_dead_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/basement_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/basement_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/bowling_alley_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/bowling_alley_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/electric_death_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/electric_death_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/gravity_suit_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/gravity_suit_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/map_station_room_door_on_right_in_map_statues.json` |  |
| `rooms/wrecked_ship/map_station_room_door_on_right_in_wrecked_ship_map_power_off.json` |  |
| `rooms/wrecked_ship/phantoon_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/phantoon_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/save_room_door_on_left_in_map_statues.json` |  |
| `rooms/wrecked_ship/save_room_door_on_left_in_wrecked_ship_map_power_off.json` |  |
| `rooms/wrecked_ship/spiky_death_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/spiky_death_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/sponge_bath_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/sponge_bath_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_east_super_default_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_east_super_when_area_boss_dead_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_energy_tank_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_energy_tank_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_entrance_in_wrecked_ship_power_off.json` | treadmill_leftwards, treadmill_rightwards |
| `rooms/wrecked_ship/wrecked_ship_entrance_in_wrecked_ship_power_on.json` | treadmill_leftwards, treadmill_rightwards |
| `rooms/wrecked_ship/wrecked_ship_main_shaft_default_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_main_shaft_when_area_boss_dead_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_west_super_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_west_super_in_wrecked_ship_power_on.json` |  |

## Other files named

| File | Named in |
| --- | --- |
| `areas/objective.png` | `game/maps/AreaMaps.cs` |
| `audio/music_loops.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/music_sets.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/music_sound_effects.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/music_versions.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/sound_hearing.json` | `game/compatibility/HeardLibraries.cs`, `game/data/DataForms.cs` |
| `audio/sound_versions.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `backdrops/scrolling_sky_bands.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/east_ocean.room`, `game/world/rooms/crateria/landing_site.room` and 2 more |
| `backdrops/{graphics}/brinstar_blue_grid_blocks.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/spazer.room` |
| `backdrops/{graphics}/brinstar_dark_pattern.png` | `game/world/rooms/brinstar/big_pink.room` |
| `backdrops/{graphics}/brinstar_horizontal_glow_patches.png` | `game/world/rooms/brinstar/etecoon_energy_tank.room`, `game/world/rooms/brinstar/etecoon_super.room`, `game/world/rooms/brinstar/green_brinstar_beetoms.room` and 2 more |
| `backdrops/{graphics}/brinstar_large_horizontal_pattern.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room` |
| `backdrops/{graphics}/brinstar_mechanical_room.png` | `game/world/rooms/brinstar/warehouse_entrance.room` |
| `backdrops/{graphics}/brinstar_mechanical_room_spike_floor.png` | `game/world/rooms/brinstar/xray_scope.room` |
| `backdrops/{graphics}/brinstar_medium_horizontal_pattern.png` | `game/world/rooms/brinstar/brinstar_pre_map.room` |
| `backdrops/{graphics}/brinstar_narrow_vertical_tower_brick.png` | `game/world/rooms/brinstar/beta_power_bomb.room`, `game/world/rooms/brinstar/skree_boost.room` |
| `backdrops/{graphics}/brinstar_narrow_vertical_tower_brick_vines.png` | `game/world/rooms/brinstar/mini_kraid.room` |
| `backdrops/{graphics}/brinstar_small_pattern.png` | `game/world/rooms/brinstar/construction_zone.room`, `game/world/rooms/brinstar/first_missile.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `backdrops/{graphics}/brinstar_spheres_pattern.png` | `game/world/rooms/brinstar/green_hill_zone.room` |
| `backdrops/{graphics}/brinstar_thin_horizontal_pattern.png` | `game/world/rooms/brinstar/early_supers.room`, `game/world/rooms/brinstar/pink_brinstar_hoppers.room`, `game/world/rooms/brinstar/pink_brinstar_power_bombs.room` and 1 more |
| `backdrops/{graphics}/brinstar_varied_small_pattern.png` | `game/world/rooms/brinstar/billy_mays.room`, `game/world/rooms/brinstar/blue_brinstar_boulders.room`, `game/world/rooms/brinstar/blue_brinstar_energy_tank.room` and 1 more |
| `backdrops/{graphics}/brinstar_vertical_brick.png` | `game/world/rooms/brinstar/below_spazer.room` |
| `backdrops/{graphics}/brinstar_vertical_glow_patches.png` | `game/world/rooms/brinstar/green_brinstar_main_shaft.room` |
| `backdrops/{graphics}/brinstar_vertical_tower.png` | `game/world/rooms/brinstar/hellway.room` |
| `backdrops/{graphics}/brinstar_wide_vertical_tower_brick.png` | `game/world/rooms/brinstar/red_tower.room` |
| `backdrops/{graphics}/ceres_baby_horizontal.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_baby_round.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_baby_vertical.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_capsule_hall.png` | `game/world/rooms/ceres/ceres_ridley_hallway.room`, `game/world/rooms/ceres/falling_tile.room`, `game/world/rooms/ceres/magnet_stairs.room` |
| `backdrops/{graphics}/ceres_elevator_dark.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_elevator_lamp.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_elevator_light.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_elevator_shaft.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_ridley_floor.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_wings_lowered.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_wings_raised.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/crateria_brick_room.png` | `game/world/rooms/crateria/final_missile_bombway.room`, `game/world/rooms/crateria/green_pirates_shaft.room` |
| `backdrops/{graphics}/crateria_brick_room_wall_art.png` | `game/world/rooms/crateria/pre_map_flyway.room` |
| `backdrops/{graphics}/crateria_brick_room_wall_art_dark.png` | `game/world/rooms/crateria/flyway.room` |
| `backdrops/{graphics}/crateria_elevator.png` | `game/world/rooms/crateria/forgotten_highway_elevator.room`, `game/world/rooms/crateria/red_brinstar_elevator.room` |
| `backdrops/{graphics}/crateria_horizontal_pattern_rocks.png` | `game/world/rooms/crateria/bowling_alley_path.room`, `game/world/rooms/crateria/gauntlet_energy_tank.room`, `game/world/rooms/crateria/gauntlet_entrance.room` |
| `backdrops/{graphics}/crateria_mechanical.png` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/crateria_super.room` and 2 more |
| `backdrops/{graphics}/crateria_purple_rocks.png` | `game/world/rooms/crateria/lower_mushrooms.room`, `game/world/rooms/crateria/terminator.room` |
| `backdrops/{graphics}/crateria_rocks.png` | `game/world/rooms/crateria/crab_maze.room`, `game/world/rooms/crateria/crateria_kihunter.room`, `game/world/rooms/crateria/crateria_power_bombs.room` and 2 more |
| `backdrops/{graphics}/crateria_vertical_pattern_rocks.png` | `game/world/rooms/crateria/forgotten_highway_elbow.room`, `game/world/rooms/crateria/forgotten_highway_kagos.room` |
| `backdrops/{graphics}/level_aqueduct.png` | `game/world/rooms/maridia/aqueduct.room` |
| `backdrops/{graphics}/level_bat_cave.png` | `game/world/rooms/norfair/bat_cave.room` |
| `backdrops/{graphics}/level_below_botwoon_energy_tank.png` | `game/world/rooms/maridia/below_botwoon_energy_tank.room` |
| `backdrops/{graphics}/level_botwoon.png` | `game/world/rooms/maridia/botwoon.room` |
| `backdrops/{graphics}/level_botwoon_energy_tank.png` | `game/world/rooms/maridia/botwoon_energy_tank.room` |
| `backdrops/{graphics}/level_botwoon_hallway.png` | `game/world/rooms/maridia/botwoon_hallway.room` |
| `backdrops/{graphics}/level_botwoon_quicksand.png` | `game/world/rooms/maridia/botwoon_quicksand.room` |
| `backdrops/{graphics}/level_bowling_alley.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `backdrops/{graphics}/level_bug_sand_hole.png` | `game/world/rooms/maridia/bug_sand_hole.room` |
| `backdrops/{graphics}/level_butterfly.png` | `game/world/rooms/maridia/butterfly.room` |
| `backdrops/{graphics}/level_caterpillar.png` | `game/world/rooms/brinstar/caterpillar.room` |
| `backdrops/{graphics}/level_cathedral.png` | `game/world/rooms/norfair/cathedral.room` |
| `backdrops/{graphics}/level_cathedral_entrance.png` | `game/world/rooms/norfair/cathedral_entrance.room` |
| `backdrops/{graphics}/level_ceres_ridley.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/level_colosseum.png` | `game/world/rooms/maridia/colosseum.room` |
| `backdrops/{graphics}/level_crab_hole.png` | `game/world/rooms/maridia/crab_hole.room` |
| `backdrops/{graphics}/level_crab_shaft.png` | `game/world/rooms/maridia/crab_shaft.room` |
| `backdrops/{graphics}/level_crateria_tube.png` | `game/world/rooms/crateria/crateria_tube.room` |
| `backdrops/{graphics}/level_crocomire_escape.png` | `game/world/rooms/norfair/crocomire_escape.room` |
| `backdrops/{graphics}/level_dachora.png` | `game/world/rooms/brinstar/dachora.room` |
| `backdrops/{graphics}/level_dead_scientist.png` | `game/world/rooms/ceres/dead_scientist.room` |
| `backdrops/{graphics}/level_double_chamber.png` | `game/world/rooms/norfair/double_chamber.room` |
| `backdrops/{graphics}/level_east_aqueduct_quicksand.png` | `game/world/rooms/maridia/east_aqueduct_quicksand.room` |
| `backdrops/{graphics}/level_east_cactus_alley.png` | `game/world/rooms/maridia/east_cactus_alley.room` |
| `backdrops/{graphics}/level_east_pants.png` | `game/world/rooms/maridia/east_pants.room` |
| `backdrops/{graphics}/level_east_sand_hole.png` | `game/world/rooms/maridia/east_sand_hole.room` |
| `backdrops/{graphics}/level_east_tunnel.png` | `game/world/rooms/maridia/east_tunnel.room` |
| `backdrops/{graphics}/level_elevator_to_blue_brinstar.png` | `game/world/rooms/crateria/elevator_to_blue_brinstar.room` |
| `backdrops/{graphics}/level_energy_refill_room_door_on_left.png` | `game/world/rooms/maridia/maridia_energy_refill.room`, `game/world/rooms/norfair/golden_torizo_energy_refill.room` |
| `backdrops/{graphics}/level_energy_refill_room_door_on_right.png` | `game/world/rooms/brinstar/dachora_energy_refill.room`, `game/world/rooms/brinstar/red_tower_refill.room` |
| `backdrops/{graphics}/level_fish_tank.png` | `game/world/rooms/maridia/fish_tank.room` |
| `backdrops/{graphics}/level_glass_tunnel_default.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `backdrops/{graphics}/level_glass_tunnel_when_maridia_noob_tube_broken.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `backdrops/{graphics}/level_golden_torizo.png` | `game/world/rooms/norfair/golden_torizo.room` |
| `backdrops/{graphics}/level_green_brinstar_elevator.png` | `game/world/rooms/crateria/green_brinstar_elevator.room` |
| `backdrops/{graphics}/level_green_brinstar_firefleas.png` | `game/world/rooms/brinstar/green_brinstar_firefleas.room` |
| `backdrops/{graphics}/level_green_brinstar_missile_refill.png` | `game/world/rooms/brinstar/green_brinstar_missile_refill.room` |
| `backdrops/{graphics}/level_halfie_climb.png` | `game/world/rooms/maridia/halfie_climb.room` |
| `backdrops/{graphics}/level_hi_jump_energy_tank.png` | `game/world/rooms/norfair/hi_jump_energy_tank.room` |
| `backdrops/{graphics}/level_hopper_energy_tank.png` | `game/world/rooms/brinstar/hopper_energy_tank.room` |
| `backdrops/{graphics}/level_kassiuz.png` | `game/world/rooms/maridia/kassiuz.room` |
| `backdrops/{graphics}/level_kraid_eye_door.png` | `game/world/rooms/brinstar/kraid_eye_door.room` |
| `backdrops/{graphics}/level_kraid_refill.png` | `game/world/rooms/brinstar/kraid_refill.room` |
| `backdrops/{graphics}/level_kronic_boost.png` | `game/world/rooms/norfair/kronic_boost.room` |
| `backdrops/{graphics}/level_lower_norfair_fireflea.png` | `game/world/rooms/norfair/lower_norfair_fireflea.room` |
| `backdrops/{graphics}/level_main_street.png` | `game/world/rooms/maridia/main_street.room` |
| `backdrops/{graphics}/level_mama_turtle.png` | `game/world/rooms/maridia/mama_turtle.room` |
| `backdrops/{graphics}/level_map_station_room_door_on_left.png` | `game/world/rooms/crateria/crateria_map.room`, `game/world/rooms/maridia/maridia_map.room` |
| `backdrops/{graphics}/level_map_station_room_door_on_right.png` | `game/world/rooms/brinstar/green_brinstar_map.room`, `game/world/rooms/norfair/norfair_map.room`, `game/world/rooms/wrecked_ship/wrecked_ship_map.room` |
| `backdrops/{graphics}/level_maridia_elevator.png` | `game/world/rooms/maridia/maridia_elevator.room` |
| `backdrops/{graphics}/level_maridia_missile_refill.png` | `game/world/rooms/maridia/maridia_missile_refill.room` |
| `backdrops/{graphics}/level_mt_everest.png` | `game/world/rooms/maridia/mt_everest.room` |
| `backdrops/{graphics}/level_northwest_maridia_bug.png` | `game/world/rooms/maridia/northwest_maridia_bug.room` |
| `backdrops/{graphics}/level_oasis.png` | `game/world/rooms/maridia/oasis.room` |
| `backdrops/{graphics}/level_pants.png` | `game/world/rooms/maridia/pants.room` |
| `backdrops/{graphics}/level_plasma.png` | `game/world/rooms/maridia/plasma.room` |
| `backdrops/{graphics}/level_plasma_beach_quicksand.png` | `game/world/rooms/maridia/plasma_beach_quicksand.room` |
| `backdrops/{graphics}/level_plasma_spark.png` | `game/world/rooms/maridia/plasma_spark.room` |
| `backdrops/{graphics}/level_plasma_tutorial.png` | `game/world/rooms/maridia/plasma_tutorial.room` |
| `backdrops/{graphics}/level_post_crocomire_farming.png` | `game/world/rooms/norfair/post_crocomire_farming.room` |
| `backdrops/{graphics}/level_post_crocomire_jump.png` | `game/world/rooms/norfair/post_crocomire_jump.room` |
| `backdrops/{graphics}/level_pseudo_plasma_spark.png` | `game/world/rooms/maridia/pseudo_plasma_spark.room` |
| `backdrops/{graphics}/level_red_brinstar_firefleas.png` | `game/world/rooms/brinstar/red_brinstar_firefleas.room` |
| `backdrops/{graphics}/level_red_fish.png` | `game/world/rooms/maridia/red_fish.room` |
| `backdrops/{graphics}/level_save_room_door_on_left.png` | `game/world/rooms/brinstar/red_brinstar_save.room`, `game/world/rooms/brinstar/warehouse_save.room`, `game/world/rooms/maridia/forgotten_highway_save.room` and 6 more |
| `backdrops/{graphics}/level_save_room_door_on_right.png` | `game/world/rooms/brinstar/big_pink_save_room.room`, `game/world/rooms/brinstar/etecoon_save.room`, `game/world/rooms/brinstar/green_brinstar_save.room` and 5 more |
| `backdrops/{graphics}/level_save_room_doors_on_both_sides.png` | `game/world/rooms/maridia/draygon_save.room`, `game/world/rooms/norfair/frog_save.room` |
| `backdrops/{graphics}/level_shaktool_default.png` | `game/world/rooms/maridia/shaktool.room` |
| `backdrops/{graphics}/level_shaktool_when_shaktool_cleared_path.png` | `game/world/rooms/maridia/shaktool.room` |
| `backdrops/{graphics}/level_single_chamber.png` | `game/world/rooms/norfair/single_chamber.room` |
| `backdrops/{graphics}/level_space_jump.png` | `game/world/rooms/maridia/space_jump.room` |
| `backdrops/{graphics}/level_spore_spawn.png` | `game/world/rooms/brinstar/spore_spawn.room` |
| `backdrops/{graphics}/level_spore_spawn_farming.png` | `game/world/rooms/brinstar/spore_spawn_farming.room` |
| `backdrops/{graphics}/level_springball.png` | `game/world/rooms/maridia/springball.room` |
| `backdrops/{graphics}/level_the_precious.png` | `game/world/rooms/maridia/the_precious.room` |
| `backdrops/{graphics}/level_thread_the_needle.png` | `game/world/rooms/maridia/thread_the_needle.room` |
| `backdrops/{graphics}/level_toilet.png` | `game/world/rooms/maridia/toilet.room` |
| `backdrops/{graphics}/level_tourian_recharge.png` | `game/world/rooms/tourian/tourian_recharge.room` |
| `backdrops/{graphics}/level_upper_norfair_farming.png` | `game/world/rooms/norfair/upper_norfair_farming.room` |
| `backdrops/{graphics}/level_upper_norfair_refill.png` | `game/world/rooms/norfair/upper_norfair_refill.room` |
| `backdrops/{graphics}/level_varia_suit.png` | `game/world/rooms/brinstar/varia_suit.room` |
| `backdrops/{graphics}/level_volcano.png` | `game/world/rooms/norfair/volcano.room` |
| `backdrops/{graphics}/level_warehouse_energy_tank.png` | `game/world/rooms/brinstar/warehouse_energy_tank.room` |
| `backdrops/{graphics}/level_warehouse_kihunter.png` | `game/world/rooms/brinstar/warehouse_kihunter.room` |
| `backdrops/{graphics}/level_warehouse_zeela.png` | `game/world/rooms/brinstar/warehouse_zeela.room` |
| `backdrops/{graphics}/level_watering_hole.png` | `game/world/rooms/maridia/watering_hole.room` |
| `backdrops/{graphics}/level_west_aqueduct_quicksand.png` | `game/world/rooms/maridia/west_aqueduct_quicksand.room` |
| `backdrops/{graphics}/level_west_cactus_alley.png` | `game/world/rooms/maridia/west_cactus_alley.room` |
| `backdrops/{graphics}/level_west_sand_hall_tunnel.png` | `game/world/rooms/maridia/west_sand_hall_tunnel.room` |
| `backdrops/{graphics}/level_west_sand_hole.png` | `game/world/rooms/maridia/west_sand_hole.room` |
| `backdrops/{graphics}/level_west_tunnel.png` | `game/world/rooms/maridia/west_tunnel.room` |
| `backdrops/{graphics}/level_wrecked_ship_energy_tank.png` | `game/world/rooms/wrecked_ship/wrecked_ship_energy_tank.room` |
| `backdrops/{graphics}/maridia_brown_wall.png` | `game/world/rooms/maridia/crab_tunnel.room` |
| `backdrops/{graphics}/maridia_green_wall.png` | `game/world/rooms/maridia/east_sand_hall.room`, `game/world/rooms/maridia/west_sand_hall.room` |
| `backdrops/{graphics}/norfair_bubbles.png` | `game/world/rooms/norfair/bubble_mountain.room`, `game/world/rooms/norfair/green_bubbles_missiles.room` |
| `backdrops/{graphics}/norfair_cavern_horizontal_ruins.png` | `game/world/rooms/norfair/worst_room_in_the_game.room` |
| `backdrops/{graphics}/norfair_cavern_room_pillars.png` | `game/world/rooms/norfair/acid_statue.room`, `game/world/rooms/norfair/lower_norfair_escape_power_bombs.room`, `game/world/rooms/norfair/ridley.room` and 3 more |
| `backdrops/{graphics}/norfair_cavern_stalactites.png` | `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/grapple_tutorial1.room`, `game/world/rooms/norfair/lower_norfair_elevator.room` and 7 more |
| `backdrops/{graphics}/norfair_cavern_vertical.png` | `game/world/rooms/norfair/business_center.room`, `game/world/rooms/norfair/crumble_shaft.room`, `game/world/rooms/norfair/grapple_beam.room` and 3 more |
| `backdrops/{graphics}/norfair_cavern_vertical_ruins.png` | `game/world/rooms/norfair/fast_ripper.room`, `game/world/rooms/norfair/main_hall.room`, `game/world/rooms/norfair/pillar.room` |
| `backdrops/{graphics}/norfair_purple_patches.png` | `game/world/rooms/norfair/lower_norfair_spring_ball_maze.room`, `game/world/rooms/norfair/mickey_mouse.room`, `game/world/rooms/norfair/norfair_reserve_tank.room` and 3 more |
| `backdrops/{graphics}/norfair_room_statues.png` | `game/world/rooms/norfair/lower_norfair_farming.room`, `game/world/rooms/norfair/metal_pirates.room`, `game/world/rooms/norfair/plowerhouse.room` |
| `backdrops/{graphics}/norfair_small_pattern_brown_purple.png` | `game/world/rooms/norfair/amphitheatre.room`, `game/world/rooms/norfair/crocomire_speedway.room`, `game/world/rooms/norfair/grapple_tutorial3.room` and 6 more |
| `backdrops/{graphics}/norfair_small_pattern_brown_purple_bright.png` | `game/world/rooms/norfair/frog_speedway.room`, `game/world/rooms/norfair/hi_jump_boots.room`, `game/world/rooms/norfair/ice_beam_acid.room` and 2 more |
| `backdrops/{graphics}/norfair_vertical_pattern_brick.png` | `game/world/rooms/norfair/fast_pillars_setup.room` |
| `backdrops/{graphics}/scrolling_sky_east_ocean.png` | `game/world/rooms/crateria/east_ocean.room` |
| `backdrops/{graphics}/scrolling_sky_east_ocean_crateria_lake.json` | `game/world/rooms/crateria/east_ocean.room` |
| `backdrops/{graphics}/scrolling_sky_landing_site.png` | `game/world/rooms/crateria/landing_site.room` |
| `backdrops/{graphics}/scrolling_sky_pre_bowling.png` | `game/world/rooms/crateria/pre_bowling.room` |
| `backdrops/{graphics}/scrolling_sky_west_ocean.png` | `game/world/rooms/crateria/west_ocean.room` |
| `backdrops/{graphics}/scrolling_sky_west_ocean_crateria_lake.json` | `game/world/rooms/crateria/west_ocean.room` |
| `backdrops/{graphics}/statues_hallway_grey_tower_brick.png` | `game/world/rooms/crateria/statues_hallway.room` |
| `backdrops/{graphics}/tourian_mechanical_room.png` | `game/world/rooms/tourian/metroids2.room`, `game/world/rooms/tourian/metroids4.room`, `game/world/rooms/tourian/tourian_first.room` |
| `backdrops/{graphics}/tourian_mechanical_room_letterbox.png` | `game/world/rooms/tourian/metroids1.room`, `game/world/rooms/tourian/metroids3.room` |
| `backdrops/{graphics}/tourian_pipe_room.png` | `game/world/rooms/tourian/tourian_escape3.room`, `game/world/rooms/tourian/tourian_escape4.room` |
| `backdrops/{graphics}/tourian_pipe_room_dark.png` | `game/world/rooms/tourian/mother_brain.room` |
| `backdrops/{graphics}/tourian_pipe_room_letterbox.png` | `game/world/rooms/tourian/tourian_escape1.room` |
| `backdrops/{graphics}/tourian_pipe_room_vertical_separation.png` | `game/world/rooms/tourian/rinka_shaft.room`, `game/world/rooms/tourian/tourian_escape2.room` |
| `backdrops/{graphics}/tourian_statues.png` | `game/world/rooms/crateria/statues.room` |
| `backdrops/{graphics}/tourian_vertical_structures.png` | `game/world/rooms/tourian/big_boy.room`, `game/world/rooms/tourian/blue_hopper.room`, `game/world/rooms/tourian/dust_torizo.room` and 2 more |
| `backdrops/{graphics}/wrecked_ship_columns_tubes.png` | `game/world/rooms/wrecked_ship/basement.room`, `game/world/rooms/wrecked_ship/spiky_death.room` |
| `backdrops/{graphics}/wrecked_ship_entrance_hall.png` | `game/world/rooms/wrecked_ship/wrecked_ship_entrance.room` |
| `backdrops/{graphics}/wrecked_ship_experiment_room.png` | `game/world/rooms/wrecked_ship/attic.room` |
| `backdrops/{graphics}/wrecked_ship_experiment_room_wrecked_ship_screen.json` | `game/world/rooms/wrecked_ship/attic.room` |
| `backdrops/{graphics}/wrecked_ship_panels_vents.png` | `game/world/rooms/wrecked_ship/gravity_suit.room`, `game/world/rooms/wrecked_ship/sponge_bath.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` and 1 more |
| `backdrops/{graphics}/wrecked_ship_panels_vents_horizontal.png` | `game/world/rooms/wrecked_ship/electric_death.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room`, `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `backdrops/{graphics}/wrecked_ship_panels_vents_vertical.png` | `game/world/rooms/wrecked_ship/assembly_line.room` |
| `bosses/mother_brain_baby.json` | `game/bosses/mother_brain/mother_brain.tscn` |
| `cinematics/ceres_destruction.json` | `game/cinematics/CeresDestruction.cs`, `game/data/DataForms.cs` |
| `cinematics/ending.json` | `game/cinematics/Ending.cs`, `game/data/DataForms.cs` |
| `cinematics/intro.json` | `game/cinematics/Intro.cs`, `game/data/DataForms.cs` |
| `cinematics/intro_mother_brain_room_lights.json` | `game/data/DataForms.cs`, `game/world/cinematics/intro_mother_brain_room.room` |
| `colours/{graphics}/beacon_flashing.json` | `game/world/rooms/brinstar/caterpillar.room`, `game/world/rooms/brinstar/red_tower.room`, `game/world/rooms/brinstar/warehouse_energy_tank.room` and 3 more |
| `colours/{graphics}/brinstar_blue_background_spores.json` | `game/world/rooms/brinstar/etecoon_energy_tank.room`, `game/world/rooms/brinstar/etecoon_super.room`, `game/world/rooms/brinstar/green_brinstar_main_shaft.room` and 3 more |
| `colours/{graphics}/brinstar_red_background_glow.json` | `game/world/rooms/brinstar/caterpillar.room`, `game/world/rooms/brinstar/hellway.room`, `game/world/rooms/brinstar/red_tower.room` |
| `colours/{graphics}/crateria_escape_yellow_lightning.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/landing_site.room` |
| `colours/{graphics}/crateria_lightning.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/landing_site.room` |
| `colours/{graphics}/maridia_background_waterfalls.json` | `game/world/rooms/maridia/colosseum.room`, `game/world/rooms/maridia/east_cactus_alley.room`, `game/world/rooms/maridia/halfie_climb.room` |
| `colours/{graphics}/maridia_sand_falls.json` | `game/world/rooms/maridia/aqueduct_save.room`, `game/world/rooms/maridia/botwoon.room`, `game/world/rooms/maridia/botwoon_quicksand.room` and 3 more |
| `colours/{graphics}/maridia_sand_pits.json` | `game/world/rooms/maridia/aqueduct.room`, `game/world/rooms/maridia/below_botwoon_energy_tank.room`, `game/world/rooms/maridia/botwoon_energy_tank.room` and 11 more |
| `colours/{graphics}/norfair_dark_foreground_heat_glow.json` | `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/acid_statue.room`, `game/world/rooms/norfair/amphitheatre.room` and 45 more |
| `colours/{graphics}/norfair_foreground_and_heat_phase.json` | `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/acid_statue.room`, `game/world/rooms/norfair/amphitheatre.room` and 45 more |
| `colours/{graphics}/norfair_green_foreground_heat_glow.json` | `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/acid_statue.room`, `game/world/rooms/norfair/amphitheatre.room` and 45 more |
| `colours/{graphics}/norfair_purple_foreground_heat_glow.json` | `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/acid_statue.room`, `game/world/rooms/norfair/amphitheatre.room` and 45 more |
| `colours/{graphics}/old_tourian_background_panels_flash_yellow.json` | `game/world/rooms/crateria/climb.room` |
| `colours/{graphics}/old_tourian_background_railings_flash_yellow.json` | `game/world/rooms/crateria/climb.room` |
| `colours/{graphics}/old_tourian_red_flashing.json` | `game/world/rooms/crateria/climb.room` |
| `colours/{graphics}/parlor_escape_sky_flicker.json` | `game/world/rooms/crateria/parlor.room` |
| `colours/{graphics}/spore_spawn_blue_background_spores.json` | `game/world/rooms/brinstar/spore_spawn.room` |
| `colours/{graphics}/tourian_background_red_flashing.json` | `game/world/rooms/tourian/mother_brain.room`, `game/world/rooms/tourian/tourian_escape1.room`, `game/world/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/tourian_general_level_red_flashing.json` | `game/world/rooms/tourian/mother_brain.room`, `game/world/rooms/tourian/tourian_escape1.room`, `game/world/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/tourian_glowing_arkanoid_blocks_and_red_orbs.json` | `game/world/rooms/tourian/big_boy.room`, `game/world/rooms/tourian/blue_hopper.room`, `game/world/rooms/tourian/dust_torizo.room` and 9 more |
| `colours/{graphics}/tourian_red_flashing_arkanoid_blocks_and_red_orbs.json` | `game/world/rooms/tourian/mother_brain.room`, `game/world/rooms/tourian/tourian_escape1.room`, `game/world/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/upper_crateria_red_flashing.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/landing_site.room`, `game/world/rooms/crateria/parlor.room` |
| `colours/{graphics}/wrecked_ship_green_lights.json` | `game/world/rooms/wrecked_ship/assembly_line.room`, `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/basement.room` and 10 more |
| `effects/backdrop_wave_heat.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/crateria_power_bombs.room`, `game/world/rooms/crateria/gauntlet_energy_tank.room` and 50 more |
| `effects/backdrop_wave_water.json` | `game/world/rooms/brinstar/below_spazer.room`, `game/world/rooms/brinstar/blue_brinstar_boulders.room`, `game/world/rooms/brinstar/skree_boost.room` and 42 more |
| `effects/big_dust_cloud.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/ceres_debris_dark.json` | `game/world/rooms/ceres/falling_tile.room` |
| `effects/ceres_debris_light.json` | `game/world/rooms/ceres/falling_tile.room` |
| `effects/ceres_haze.json` | `game/world/rooms/ceres/ceres_elevator.room`, `game/world/rooms/ceres/ceres_ridley.room`, `game/world/rooms/ceres/ceres_ridley_hallway.room` and 3 more |
| `effects/ceres_haze_escape.json` | `game/world/rooms/ceres/ceres_elevator.room`, `game/world/rooms/ceres/ceres_ridley.room`, `game/world/rooms/ceres/ceres_ridley_hallway.room` and 3 more |
| `effects/enemy_death_normal.json` | `game/menus/GraphicsPreview.cs` |
| `effects/fog.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room` and 18 more |
| `effects/rain.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/landing_site.room` |
| `effects/short_big_dust_cloud.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/small_explosion.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/smoke.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/smoke_puff.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/spores.json` | `game/data/DataForms.cs`, `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/dachora.room` and 2 more |
| `enemies/evir_spit.json` | `game/enemies/evir/evir.tscn` |
| `liquids/acid.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/gauntlet_energy_tank.room` and 24 more |
| `liquids/acid_lava.json` | `game/world/rooms/norfair/crocomire.room`, `game/world/rooms/tourian/metroids1.room`, `game/world/rooms/tourian/metroids3.room` and 2 more |
| `liquids/acid_water.json` | `game/world/rooms/crateria/crateria_power_bombs.room`, `game/world/rooms/crateria/crateria_super.room` |
| `liquids/lava.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/bat_cave.room` and 37 more |
| `liquids/water.json` | `game/world/rooms/brinstar/below_spazer.room`, `game/world/rooms/brinstar/blue_brinstar_boulders.room`, `game/world/rooms/brinstar/skree_boost.room` and 13 more |
| `liquids/water_green.json` | `game/world/rooms/maridia/east_pants.room`, `game/world/rooms/maridia/east_sand_hall.room`, `game/world/rooms/maridia/oasis.room` and 5 more |
| `liquids/water_indigo.json` | `game/world/rooms/maridia/aqueduct_save.room`, `game/world/rooms/maridia/bug_sand_hole.room`, `game/world/rooms/maridia/butterfly.room` and 7 more |
| `liquids/water_purple.json` | `game/world/rooms/maridia/aqueduct.room`, `game/world/rooms/maridia/below_botwoon_energy_tank.room`, `game/world/rooms/maridia/botwoon.room` and 11 more |
| `liquids/water_teal.json` | `game/world/rooms/maridia/crab_hole.room`, `game/world/rooms/maridia/crab_shaft.room`, `game/world/rooms/maridia/crab_tunnel.room` and 9 more |
| `menus/file_select.json` | `game/data/DataForms.cs`, `game/menus/FileSelectMode.cs`, `game/menus/ImportSaveMode.cs` |
| `menus/game_over.json` | `game/data/DataForms.cs`, `game/menus/GameOverMode.cs` |
| `menus/new_game.json` | `game/data/DataForms.cs`, `game/menus/GameLoad.cs` |
| `menus/options.json` | `game/data/DataForms.cs`, `game/menus/OptionsMenuLook.cs`, `game/menus/OptionsMode.cs` |
| `menus/save_map.json` | `game/data/DataForms.cs`, `game/menus/SaveMapMode.cs` |
| `menus/title.json` | `game/data/DataForms.cs`, `game/menus/TitleMode.cs` |
| `messages/box.json` | `game/data/DataForms.cs` |
| `objects/ceres_arrival_pad.json` | `game/world/rooms/ceres/ceres_elevator.room` |
| `objects/ceres_arrival_platform.json` | `game/world/rooms/ceres/ceres_elevator.room` |
| `objects/ceres_doors_escaping.json` | `game/data/DataForms.cs`, `game/world/rooms/ceres/ceres_elevator.room`, `game/world/rooms/ceres/ceres_ridley.room` and 4 more |
| `objects/ceres_getaway_wings.json` | `game/data/DataForms.cs`, `game/world/rooms/ceres/ceres_ridley.room` |
| `objects/energy_station_arm_left.json` | `game/objects/station/energy_station.tscn` |
| `objects/energy_station_arm_right.json` | `game/objects/station/energy_station.tscn` |
| `objects/energy_station_rest.json` | `game/objects/station/energy_station.tscn` |
| `objects/gunship/glow.json` | `game/data/DataForms.cs` |
| `objects/map_station_arm_left.json` | `game/objects/station/map_station.tscn` |
| `objects/map_station_arm_right.json` | `game/objects/station/map_station.tscn` |
| `objects/map_station_done.json` | `game/objects/station/map_station.tscn` |
| `objects/map_station_rest.json` | `game/objects/station/map_station.tscn` |
| `objects/missile_station_arm_left.json` | `game/objects/station/missile_station.tscn` |
| `objects/missile_station_arm_right.json` | `game/objects/station/missile_station.tscn` |
| `objects/missile_station_rest.json` | `game/objects/station/missile_station.tscn` |
| `objects/samus_eater.json` | `game/data/DataForms.cs`, `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/below_spazer.room` and 52 more |
| `objects/save_station_electricity.json` | `game/objects/station/save_station.tscn` |
| `objects/save_station_rest.json` | `game/objects/station/save_station.tscn` |
| `objects/save_station_working.json` | `game/objects/station/save_station.tscn` |
| `pause/objective_done.png` | `game/pause/PauseScreen.cs` |
| `pause/pause.json` | `game/data/DataForms.cs`, `game/pause/PauseScreen.cs` |
| `rooms/door_locks.json` | `game/data/DataForms.cs` |
| `rooms/door_passage.json` | `game/data/DataForms.cs`, `game/rooms/doors/DoorTransitionMode.cs` |
| `rooms/escape_shaft_wall_blast.json` | `game/world/rooms/crateria/climb.room` |
| `rooms/scroll_layouts.json` | `game/compatibility/KeptScrollCells.cs`, `game/data/DataForms.cs` |
| `rooms/tourian_statue_hall.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/statues.room` |
| `samus/colours.json` | `game/data/DataForms.cs`, `game/samus/Samus.Colours.cs`, `game/sprites/SamusSpriteImport.cs` |
| `samus/death.json` | `game/data/DataForms.cs`, `game/samus/DeathMode.cs` |
| `samus/shots/missile_burst.json` | `game/menus/GraphicsPreview.cs` |
| `text/emergency.json` | `game/data/DataForms.cs`, `game/world/rooms/ceres/ceres_ridley.room` |
| `tiles/green_blue_brinstar/100.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/100_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/green_blue_brinstar/101.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/101_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/green_blue_brinstar/102.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/102_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/green_blue_brinstar/69.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/69_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/green_blue_brinstar/70.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/70_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/green_blue_brinstar/71.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/71_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/green_blue_brinstar/72.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/72_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/green_blue_brinstar/73.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `tiles/green_blue_brinstar/73_h.png` | `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/first_missile.room` |
| `tiles/heated_norfair/100.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/heated_norfair/101.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/heated_norfair/102.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/heated_norfair/69.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/heated_norfair/70.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/heated_norfair/71.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/heated_norfair/72.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/heated_norfair/73.png` | `game/world/rooms/norfair/screw_attack.room`, `game/world/rooms/norfair/speed_booster.room`, `game/world/rooms/norfair/wave_beam.room` |
| `tiles/lower_crateria/100_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/lower_crateria/101_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/lower_crateria/102_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/lower_crateria/69_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/lower_crateria/70_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/lower_crateria/71_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/lower_crateria/72_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/lower_crateria/73_h.png` | `game/world/rooms/crateria/final_missile.room` |
| `tiles/red_brinstar_kraid/100.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/100_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/red_brinstar_kraid/101.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/101_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/red_brinstar_kraid/102.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/102_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/red_brinstar_kraid/69.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/69_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/red_brinstar_kraid/70.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/70_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/red_brinstar_kraid/71.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/71_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/red_brinstar_kraid/72.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/72_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/red_brinstar_kraid/73.png` | `game/world/rooms/brinstar/spazer.room` |
| `tiles/red_brinstar_kraid/73_h.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/xray_scope.room` |
| `tiles/sandless_maridia/100.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/101.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/102.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/69.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/70.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/71.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/72.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/73.png` | `game/world/rooms/maridia/plasma.room` |
| `tiles/sandless_maridia/806.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/806_h.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/807.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/807_h.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/808.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/808_h.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/809.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/809_h.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/810.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/810_h.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/862.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/862_h.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/863.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandless_maridia/863_h.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `tiles/sandy_maridia/100.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/100_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/sandy_maridia/101.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/101_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/sandy_maridia/102.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/102_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/sandy_maridia/69.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/69_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/sandy_maridia/70.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/70_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/sandy_maridia/71.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/71_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/sandy_maridia/72.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/72_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/sandy_maridia/73.png` | `game/world/rooms/maridia/springball.room` |
| `tiles/sandy_maridia/73_h.png` | `game/world/rooms/maridia/space_jump.room` |
| `tiles/unheated_norfair/100.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/100_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/unheated_norfair/101.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/101_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/unheated_norfair/102.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/102_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/unheated_norfair/69.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/69_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/unheated_norfair/70.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/70_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/unheated_norfair/71.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/71_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/unheated_norfair/72.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/72_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/unheated_norfair/73.png` | `game/world/rooms/norfair/ice_beam.room` |
| `tiles/unheated_norfair/73_h.png` | `game/world/rooms/norfair/grapple_beam.room`, `game/world/rooms/norfair/hi_jump_boots.room` |
| `tiles/upper_crateria/100_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/upper_crateria/101_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/upper_crateria/102_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/upper_crateria/69_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/upper_crateria/70_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/upper_crateria/71_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/upper_crateria/72_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/upper_crateria/73_h.png` | `game/world/rooms/crateria/gauntlet_energy_tank.room` |
| `tiles/wrecked_ship_power_off/100.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_off/101.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_off/102.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_off/350.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `tiles/wrecked_ship_power_off/350_v.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_off/351.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `tiles/wrecked_ship_power_off/351_v.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_off/458.png` | `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_off/459.png` | `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_off/69.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_off/70.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_off/71.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_off/72.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_off/73.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/100.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/101.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/102.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/382.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `tiles/wrecked_ship_power_on/382_v.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_on/383.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `tiles/wrecked_ship_power_on/383_v.png` | `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_on/458.png` | `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_on/459.png` | `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` |
| `tiles/wrecked_ship_power_on/69.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/70.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/71.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/72.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/wrecked_ship_power_on/73.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/{graphics}/1023.png` | `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `tiles/{graphics}/door_lit.json` | `game/rooms/doors/DoorTransitionMode.cs` |
