# Data: bosses

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## BombTorizoCrumbleStepData

One step of the Bomb Torizo's hand crumbling.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture shown. |
| `updates` | a whole number | How many updates it lasts. |
| `fragment` | text | The fragment that falls from it, by name. |

## BombTorizoFragmentData

A fragment that falls from the Bomb Torizo's hand.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it falls from, from the hand's place. |
| `y` | a whole number | How far down it falls from, from the hand's place. |
| `shot` | text | The shot it falls as, by its data file. |

## BombTorizoHandValues

What the data file of a bomb torizo hand gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `debris_look` | text | The look Bomb Torizo's body takes on as the hand begins to crumble. |
| `crumble` | a list, each a [BombTorizoCrumbleStepData](#bombtorizocrumblestepdata) | The steps of its crumbling, in order; at least one. |
| `fragments` | an object, each name with a [BombTorizoFragmentData](#bombtorizofragmentdata) | The fragments that fall from it, each by its name. |

## BotwoonPathData

A path Botwoon takes from one hole to another.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The hole it starts at. |
| `to` | a whole number | The hole it ends at. |
| `inside_wall` | true or false | Whether it runs inside the wall. |
| `steps` | text | Its steps, each a digit of the eight ways, 0 through 7. |

## BotwoonValues

What the data file of a botwoon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `opening_delay` | a whole number | How many updates pass before it first moves. |
| `floor_y` | a whole number | How far down the room its floor is, in pixels: where its pieces land. |
| `pre_fall_wait` | a whole number | How many updates pass between its death and its head falling. |
| `wall_updates` | a whole number | How many updates the wall takes to come down. |
| `wall_drops` | a whole number | How many things it drops as the wall comes down. |
| `wall_x` | a whole number | How far across the room the wall is, in pixels: where its explosions are. |
| `explosion_effect` | text | The effect of an explosion, by the data file of its timeline. |
| `wall_explosion_effect` | text | The effect of an explosion on its wall as it falls. |
| `smoke_effect` | text | The effect of a puff of smoke. |
| `explosion_sound` | text | The sound of an explosion, by name. |
| `speed_curve` | text | The data file of the speed curve its falls follow. |
| `holes` | a list, each a [Point](shared.md#point) | Its four holes: left, bottom, top, right. |
| `paths` | a list, each a [BotwoonPathData](#botwoonpathdata) | The paths it takes. |
| `health_shades` | a list, each a [HealthShadeData](#healthshadedata) | The shades it is shown in below each health. |
| `wall_crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The crumbling of the wall it breaks out of. |

## CrocomireFragmentsData

The fragments of the bridge Crocomire breaks.

| Value | Written as | What it is |
| --- | --- | --- |
| `y` | a whole number | The height they fall from. |
| `slowest_fall` | a [Pixels](shared.md#pixels) | The slowest of their falls. |
| `xs` | a list, each a whole number | Where each lies across. |

## CrocomireMeltLookData

The look of a row of Crocomire melting.

| Value | Written as | What it is |
| --- | --- | --- |
| `from_y` | a whole number | The height it holds from. |
| `timeline` | text | Its timeline. |

## CrocomirePoseData

One pose of Crocomire's colliders, how its parts answer shots and touches, and its mouth.

It has all a [ColliderPoseData](shared.md#colliderposedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `shots` | an object, each name with text | How each part answers a shot, by the part's name. |
| `touches` | an object, each name with text | How each part answers a touch, by the part's name. |
| `mouth` | text | The state of its mouth in the pose. |

## CrocomireRumbleData

One rumble of Crocomire's.

| Value | Written as | What it is |
| --- | --- | --- |
| `return` | a whole number | Where it returns to. |
| `extreme` | a whole number | Its extreme. |
| `repeats` | a whole number | How many times it repeats. |
| `speed` | a whole number | Its speed. |

## CrocomireScreensData

The screens of Crocomire's rooms.

| Value | Written as | What it is |
| --- | --- | --- |
| `behind_wall` | a list, each a [Point](shared.md#point) | The screens behind the wall. |
| `arena` | a list, each a [Point](shared.md#point) | The screens of the arena. |
| `hidden_wall` | a [Point](shared.md#point) | The screen of the hidden wall. |
| `bridge_left` | a [Point](shared.md#point) | The screen left of the bridge. |
| `bridge` | a [Point](shared.md#point) | The screen of the bridge. |
| `bridge_left_shut_from_x` | a whole number | Where across the screen left of the bridge is shut from. |

## CrocomireSpikePieceData

One piece of the spike wall Crocomire breaks.

| Value | Written as | What it is |
| --- | --- | --- |
| `depth` | a whole number | Its depth. |
| `growth` | a [Pixels](shared.md#pixels) | Its growth. |
| `most` | a [Pixels](shared.md#pixels) | The most it grows. |
| `fastest` | a whole number | Its fastest. |
| `sound` | text | Its sound. |

## CrocomireSpikePiecesData

The pieces of the spike wall Crocomire breaks.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | Where the wall's top lies across. |
| `y` | a whole number | Where the wall's top lies down. |
| `launch_speed` | a [Pixels](shared.md#pixels) | The speed the pieces are launched at. |
| `gravity` | a [Pixels](shared.md#pixels) | The speed they gain falling, each update. |
| `landing_y` | a whole number | The height they land at. |
| `pieces` | a list, each a [CrocomireSpikePieceData](#crocomirespikepiecedata) | The pieces. |

## CrocomireSpitData

Where Crocomire's spit leaves it.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across. |
| `y` | a whole number | How far down. |
| `first_step` | a whole number | The first step of its flight. |

## CrocomireValues

What the data file of a crocomire gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `wake_distance` | a whole number | How near across Samus must come, in pixels, to wake it. |
| `spike_wall_charge_x` | a whole number | How far across the room, in pixels, it charges the spike wall from. |
| `bridge_approach_x` | a whole number | How far across the room the bridge begins to crumble under it, in pixels. |
| `bridge_collapse_x` | a whole number | How far across the room the bridge gives way under it, in pixels. |
| `sunken_y` | a whole number | How far down the room it sinks to in the acid, and rises back to, in pixels. |
| `risen_y` | a whole number | How far down the room it rises to out of the acid, in pixels. |
| `submerged_pause` | a whole number | How many updates it rests under the acid between heaves. |
| `melt_updates` | a whole number | How many updates each of its two meltings takes. |
| `acid_sound_updates` | a whole number | How many updates apart the acid is heard burning it. |
| `acid_smoke_updates` | a whole number | How many updates apart the acid smokes about it while it sinks, rises and melts. |
| `acid_smoke_depth` | a whole number | How far below the acid's surface its smoke starts before its rise, in pixels. |
| `wall_approach_x` | a whole number | How far across the room Samus must have come back, in pixels, for its skeleton to break out. |
| `sinking_half_height` | a whole number | How far above and below its middle it is solid to Samus once the bridge has given way under it, in pixels. |
| `latched_flash_updates` | a whole number | How many updates it flashes as Samus's grapple takes hold of it. |
| `spiked_wall_updates` | a whole number | How many updates the wall shows its spikes after it has rumbled, before the skeleton breaks through. |
| `fall_delay` | a whole number | How many updates its skeleton waits, broken out, before it falls. |
| `death_drops` | a whole number | How many things it drops when its skeleton falls apart. |
| `samus_in_view_facing_right` | a whole number | How many pixels from the view's left edge its fight keeps Samus while she faces right. |
| `samus_in_view_facing_left` | a whole number | How many pixels from the view's left edge its fight keeps Samus while she faces left. |
| `samus_in_view_at_break_out` | a whole number | How many pixels from the view's left edge its skeleton's break-out keeps Samus, whichever way she faces. |
| `step_back_screen_reach` | a whole number | How far past the left of the view its near edge may be for a step back to move it, in pixels. |
| `mouth_shot_screen_reach` | a whole number | How far past the left of the view its near edge may be for a shot in the mouth to count for what it is, in pixels. |
| `mouth_shot_hold` | a whole number | How many updates a shot in the mouth holds it as it is. |
| `mouth_shot_flash` | a whole number | How many updates a shot in the mouth makes it flash. |
| `power_bomb_flash` | a whole number | How many updates a power bomb makes it flash. |
| `charged_beam_steps` | a whole number | How many steps back a charged beam in the mouth drives it. |
| `missile_steps` | a whole number | How many steps back a missile in the mouth drives it. |
| `super_missile_steps` | a whole number | How many steps back a super missile in the mouth drives it. |
| `power_bomb_steps` | a whole number | How many steps a power bomb sets it charging. |
| `claw_push` | a whole number | How far a claw's touch knocks Samus back, in pixels; left, when less than nothing. |
| `tongue_across` | a whole number | How far right of its place its tongue is, in pixels. |
| `dust_effect` | text | The effect of a cloud of dust, by the data file of its timeline. |
| `acid_smoke_effect` | text | The effect of the smoke the acid raises about it. |
| `dud_effect` | text | The effect of a shot bursting harmlessly on it. |
| `big_dud_effect` | text | The effect of a super missile bursting harmlessly on it. |
| `spit_sound` | text | The sound of it spitting fire, by name. |
| `shake_sound` | text | The sound of its step shaking the room. |
| `bridge_sound` | text | The sound of the bridge giving way. |
| `acid_sound` | text | The sound of the acid burning it. |
| `rumble_sound` | text | The sound of the wall rumbling before its skeleton breaks out. |
| `explosion_sound` | text | The sound of a big explosion. |
| `crumble_sound` | text | The sound of the wall crumbling as its skeleton breaks through. |
| `wall_break_sound` | text | The sound of the spike wall breaking apart. |
| `bridge_wall_patch` | text | The terrain patch that walls Samus in behind the fallen bridge until its skeleton is carried off. |
| `skeleton_wall_patch` | text | The terrain patch that walls Samus in before the hidden wall until its skeleton lies dead. |
| `spike_wall_breaking_patch` | text | The terrain patch of the spike wall as the skeleton breaks through it: the way it came by opened, the way on still shut. |
| `break_through_patch` | text | The terrain patch of the blocks beyond the bridge that the skeleton's breaking through clears. |
| `poses` | an object, each name with a [CrocomirePoseData](#crocomireposedata) | The poses of its colliders, each by its name. |
| `volley` | a [CrocomireVolleyData](#crocomirevolleydata) | Its volley of spit. |
| `spit` | a [CrocomireSpitData](#crocomirespitdata) | Where its spit leaves it. |
| `rumbles` | a list, each a [CrocomireRumbleData](#crocomirerumbledata) | Its rumbles. |
| `acid_script` | a list, each text | What it does in the acid, each step a word and its numbers, parted by colons; it begins with a sink. |
| `melt_looks` | an object, each name with a list, each a [CrocomireMeltLookData](#crocomiremeltlookdata) | The looks of its rows melting, by its body. |
| `bridge_fragments` | a [CrocomireFragmentsData](#crocomirefragmentsdata) | The fragments of the bridge it breaks. |
| `spike_pieces` | a [CrocomireSpikePiecesData](#crocomirespikepiecesdata) | The pieces of the spike wall it breaks. |
| `screens` | a [CrocomireScreensData](#crocomirescreensdata) | The screens of its rooms. |

## CrocomireVolleyData

Crocomire's volley of spit.

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How far it reaches. |
| `gradients` | a list, each a whole number | Its gradients. |

## CuedProjectileValues

What the data file of a projectile that changes as its timelines cue it gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `timelines` | an object, each name with text; may be left out | The timelines it changes to, each by the data file of the timeline, under the name its class uses. |

## DoorFragmentData

One fragment of the door of Mother Brain's room breaking for the escape.

| Value | Written as | What it is |
| --- | --- | --- |
| `down` | a whole number | How far down it lies. |
| `rise` | a [Pixels](shared.md#pixels) | Its speed up. |

## DraygonBurierData

One of the brood that buries Draygon.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it starts. |
| `y` | a whole number | How far down it starts. |
| `heading` | a whole number | The way it heads. |
| `effect` | text | The effect it is shown as. |

## DraygonCannonOffsetsData

Where a cannon's pictures lie from its place facing each way.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a [Point](shared.md#point) | Where they lie facing left. |
| `right` | a [Point](shared.md#point) | Where they lie facing right. |

## DraygonCannonShotValues

What the data file of a draygon cannon shot gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `chamber_size` | a whole number | How wide and how tall the chamber is, from the room's corner, in pixels: a shot outside it is gone. |

## DraygonCannonTurnData

The turn of a cannon a draw of Draygon's choice of cannon stands for.

| Value | Written as | What it is |
| --- | --- | --- |
| `cannon` | text | The cannon, by name. |
| `x` | a whole number | How far across it aims. |
| `y` | a whole number | How far down it aims. |

## DraygonCannonValues

What the data file of a draygon cannon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `grapple_drain` | a whole number | How much energy it drains each update from Samus while her grapple beam holds it, in hundredths. |
| `picture_offsets` | a [DraygonCannonOffsetsData](#draygoncannonoffsetsdata) | Where its pictures lie from its place facing each way. |

## DraygonFacingCollidersData

The sizes of Draygon's colliders facing each way, each by its name.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | an object, each name with a [Box](shared.md#box) | Their sizes facing left. |
| `right` | an object, each name with a [Box](shared.md#box) | Their sizes facing right. |

## DraygonGoopValues

What the data file of a draygon goop gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `reach_across` | a whole number | How near Samus it must come across, in pixels, to stick. |
| `reach_down` | a whole number | How near Samus it must come up or down, in pixels, to stick. |
| `most_stuck` | a whole number | The most that can be stuck to her at once; one more does not stick. |
| `stuck_updates` | a whole number | How many updates one stays stuck. |
| `stack_top` | a whole number | How far below her middle the first stuck one sits, in pixels; it may be above. |
| `stack_spacing` | a whole number | How far below the one before each stuck one sits, in pixels. |
| `chamber_size` | a whole number | The size of the chamber, in pixels each way; one that flies out of it is gone. |
| `stuck_timeline` | text | The timeline of one stuck to her. |

## DraygonValues

What the data file of a draygon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `swim_line_y` | a whole number | How far down the room the line it swims along is, in pixels. |
| `right_side_distance` | a whole number | How far across the room it turns back on the right, in pixels; a goop pass leaves the room there. |
| `intro_updates` | a whole number | How many updates pass before its brood begins to dance. |
| `intro_dance_updates` | a whole number | How many updates its brood dances for before it first comes at Samus. |
| `swoop_quickening` | a number | The speed its swoop gains each update to start with, as a number of pixels. |
| `swoop_quickening_per_hit` | a number | How much more its swoop gains each update for every hit it takes. |
| `swoop_quickening_limit` | a number | What its swoop's gain each update must stay under. |
| `goop_range` | a whole number | How near across Samus must be, in pixels, for it to start spitting goop. |
| `goops_per_pass` | a whole number | How many goops it spits in one pass at most. |
| `chase_speed` | a whole number | How fast it chases a slowed Samus, and carries her, in pixels an update. |
| `escape_presses` | a whole number | How many times Samus must press a new way on the pad to struggle free. |
| `grapple_shock_damage` | a whole number | The harm the current does it each time it runs through, while Samus holds a broken cannon. |
| `whip_shake_strength` | a whole number | How hard the room shakes when its tail lands. |
| `death_drops` | a whole number | How many things it drops when it has sunk away. |
| `dancer_effect` | text | The effect that shows one of its brood dancing, by the data file of its timeline. |
| `foam_effect` | text | The effect of the foam at its mouth. |
| `bubble_effect` | text | The effect of its breath bubbling up. |
| `eye_bubble_effect` | text | The effect of the bubbles that rise from by its eye. |
| `dust_effect` | text | The effect of dust where its tail strikes. |
| `smoke_effect` | text | The effect of the smoke over where it lies. |
| `intro_dance` | a list, each a [Point](shared.md#point) | The steps of the dance of its coming. |
| `intro_dancer_delays` | a list, each a whole number | The delays of the dancers of its coming. |
| `burial_brood` | a list, each a [DraygonBurierData](#draygonburierdata) | The brood that buries it. |
| `facing_colliders` | a [DraygonFacingCollidersData](#draygonfacingcollidersdata) | The sizes of its colliders facing each way. |
| `health_bands` | a list, each a whole number | The bands of its health; at least one. |
| `cannon_choice` | a [DigitFieldData](shared.md#digitfielddata) | The digits of the draw that choose a cannon. |
| `cannon_turns` | a list, each a [DraygonCannonTurnData](#draygoncannonturndata) | The cannon's turn for every number its choice of cannon can draw. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What its death scatters. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | Where what its death leaves is scattered. |
| `dying_scatter` | a [ScatterData](shared.md#scatterdata) | Where its dying is scattered. |

## FakeKraidValues

What the data file of a fake kraid gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `step_pixels` | a whole number | How far each step carries it, in pixels. |
| `death_drops` | a whole number | How many things it scatters when killed. |
| `cry_sound` | text | Its cry, by name. |
| `spike_sound` | text | The sound of a spike flying, by name. |

## GlassStageData

One stage of the breaking of Mother Brain's glass.

| Value | Written as | What it is |
| --- | --- | --- |
| `patch` | text | The patch shown at it. |
| `cells` | a list, each a [Point](shared.md#point) | The cells of the glass it shows broken. |
| `hits` | a whole number | How many hits it takes. |
| `first` | a list, each a whole number; may be left out | The shards that burst first at it; none when not given. |
| `second` | a list, each a whole number; may be left out | The shards that burst second at it; none when not given. |

## HealthShadeData

The shade a boss is shown in below a health.

| Value | Written as | What it is |
| --- | --- | --- |
| `below` | a whole number | The health it is shown below. |
| `shade` | text | The shade's name. |

## KraidBackdropFadesData

The fades of Kraid's backdrop.

| Value | Written as | What it is |
| --- | --- | --- |
| `growing` | a list, each an object, each name with an object, each name with text | Its fade as he grows. |
| `dying` | a list, each an object, each name with an object, each name with text | Its fade as he dies. |
| `dying_before_grown` | a list, each an object, each name with an object, each name with text | Its fade as he dies before he has grown. |
| `sunk` | a list, each an object, each name with an object, each name with text | Its fade once he has sunk. |

## KraidEdgeData

A row of Kraid's body's edge.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The height it holds from. |
| `left` | a whole number | Where the edge lies across. |

## KraidEyeColoursData

The colours of Kraid's eyes.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictured` | a list, each text | The colours of his eyes as pictured, each six hexadecimal digits. |
| `hurt` | a list, each text | The colours of his eyes hurt. |
| `steps` | a list, each a whole number | The steps of a channel of colour, from the darkest to the brightest. |

## KraidFlashStepData

One step of Kraid's flash on being hurt.

| Value | Written as | What it is |
| --- | --- | --- |
| `hurt` | true or false | Whether he is shown hurt in it. |
| `updates` | a whole number | How many updates it lasts. |

## KraidHurtColoursData

Kraid's colours as he is hit in the mouth.

| Value | Written as | What it is |
| --- | --- | --- |
| `body` | an object, each name with an object, each name with text | The colours of his body. |
| `parts` | an object, each name with an object, each name with text | The colours of his parts. |

## KraidHurtFlashData

Kraid's flash on being hurt.

| Value | Written as | What it is |
| --- | --- | --- |
| `wait` | a whole number | How many updates pass before it. |
| `steps` | a list, each a [KraidFlashStepData](#kraidflashstepdata) | Its steps. |

## KraidLedgeData

A ledge of Kraid's body that a nail can land on.

| Value | Written as | What it is |
| --- | --- | --- |
| `top` | a whole number | How far down its top lies from Kraid's place. |
| `left` | a whole number | How far across its left end lies from Kraid's place. |

## KraidLintValues

What the data file of a kraid lint gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `emerge_pixels` | a whole number | How far it pushes out of the belly before it gathers, in pixels. |
| `charge_updates` | a whole number | How many updates it gathers for. |
| `fire_speed` | a number | How fast it flies, as a number of pixels an update. |
| `harmless_x` | a whole number | Left of here, in the room's pixels, it can no longer hurt. |
| `return_x` | a whole number | Left of here it is gone, to be loaded again. |
| `reload_updates` | a whole number | How many updates pass before a fired one comes out again. |
| `fire_sound` | text | The sound of its firing, by name. |
| `point_x` | a whole number | How far its point lies from its place, in pixels; left, when less than nothing. |

## KraidNailValues

What the data file of a kraid nail gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `launch_delay` | a whole number | How many updates one that follows another waits before it sets off. |
| `below_arm` | a whole number | How far below Kraid's arm it sets off from, in pixels. |
| `launch_reach` | a whole number | How far left of Kraid's place it sets off from beside the body, in pixels, before it is put on a block's edge. |
| `past_ledges_left` | a whole number | The left edge of Kraid's body that turns back one above every ledge, from Kraid's place, in pixels. |
| `second_death_effect` | text | The effect of the second death the cartridge gives one a blow of Samus's own body has killed while another is to follow it. |
| `ledges` | a list, each a [KraidLedgeData](#kraidledgedata) | The ledges of Kraid's body it can land on; at least one. |

## KraidRockData

A rock of the ceiling that crumbles as Kraid rises.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | Where it lies across. |
| `crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | Its crumbling. |
| `also` | a list, each a [PatchSequenceData](shared.md#patchsequencedata); may be left out | The crumblings made with it; none when not given. |

## KraidRockValues

What the data file of a kraid rock gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `drift` | a number | The speed across to the right it gains each update; nothing for one that falls straight. |
| `drift_limit` | a number | The speed to the right at which its drift starts over, flying left as fast. |

## KraidShadeData

Kraid's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | The health they are shown from. |
| `body` | an object, each name with an object, each name with text | The colours of his body. |
| `parts` | an object, each name with an object, each name with text | The colours of his parts. |
| `eyes` | a list, each text | The colours of his eyes. |

## KraidSinkCrumbleData

A crumbling of the floor as Kraid sinks.

| Value | Written as | What it is |
| --- | --- | --- |
| `y` | a whole number | The height it is made at. |
| `x` | a whole number | Where it lies across. |
| `crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The crumbling. |

## KraidSpitData

Kraid's spit.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it leaves him. |
| `y` | a whole number | How far down it leaves him. |
| `rise` | a [Pixels](shared.md#pixels) | Its speed up. |
| `speeds` | a list, each a [Pixels](shared.md#pixels) | The eight speeds across its roll of eight picks from. |

## KraidValues

What the data file of a kraid gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `rise_wait_updates` | a whole number | How many updates it waits under the floor. |
| `lunge_delay_updates` | a whole number | How many updates pass between its lunges. |
| `thinking_step_updates` | a whole number | How many updates each step of its thinking lasts; chance says how many steps. |
| `spit_cadence_updates` | a whole number | How many updates apart the rocks leave its wide-open mouth. |
| `backdrop_fade_steps` | a whole number | How many steps the room's backdrop takes to fade. |
| `death_drops` | a whole number | How many things it drops when it has sunk. |
| `samus_in_view_facing_right` | a whole number | How many pixels from the view's left edge its fight keeps Samus while she faces right. |
| `samus_in_view_facing_left` | a whole number | How many pixels from the view's left edge its fight keeps Samus while she faces left. |
| `dud_effect` | text | The effect of a shot that does it no harm, by the data file of its timeline. |
| `big_dud_effect` | text | The effect of a super missile or a power bomb that does it no harm. |
| `mouth_dud_effect` | text | The effect of a shot in its mouth that does it no harm, by the data file of its timeline. |
| `dud_sound` | text | The sound of a shot that does it no harm, by name. |
| `rock_sound` | text | The sound of a rock flying, and of its rumbling as it sinks, by name. |
| `head_poses` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The poses of his head's colliders, each by its name. |
| `arm_poses` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The poses of his arm's colliders, each by its name. |
| `foot_poses` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The poses of his foot's colliders, each by its name. |
| `eye_colours` | a [KraidEyeColoursData](#kraideyecoloursdata) | The colours of his eyes. |
| `health_shades` | a list, each a [KraidShadeData](#kraidshadedata) | His colours from each health down; at least one. |
| `mouth_hit_colours` | a [KraidHurtColoursData](#kraidhurtcoloursdata) | His colours as he is hit in the mouth. |
| `death_colours` | an object, each name with an object, each name with text | His colours as he dies. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What his death scatters. |
| `backdrop_fades` | a [KraidBackdropFadesData](#kraidbackdropfadesdata) | The fades of his backdrop. |
| `hurt_flash` | a [KraidHurtFlashData](#kraidhurtflashdata) | His flash on being hurt. |
| `spit` | a [KraidSpitData](#kraidspitdata) | His spit. |
| `death_spikes` | a [PatchSequenceData](shared.md#patchsequencedata) | The spikes that show as he dies. |
| `body_edge` | a list, each a [KraidEdgeData](#kraidedgedata) | The rows of his body's edge; at least one. |
| `ceiling_rocks` | a list, each a [KraidRockData](#kraidrockdata) | The rocks of the ceiling that crumble as he rises. |
| `sink_crumbles` | a list, each a [KraidSinkCrumbleData](#kraidsinkcrumbledata) | The crumblings of the floor as he sinks. |
| `walks` | a list, each a [KraidWalksData](#kraidwalksdata) | The walks he may take, by the place they start at. |

## KraidWalkData

A walk Kraid may take from a place.

| Value | Written as | What it is |
| --- | --- | --- |
| `weight` | a whole number | How likely it is beside the others. |
| `to` | a whole number | Where it ends. |
| `updates` | a whole number | How many updates it takes. |

## KraidWalksData

The walks Kraid may take from a place.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The place. |
| `to` | a list, each a [KraidWalkData](#kraidwalkdata) | The walks. |

## LiquidMotionData

One motion of a room's liquid.

| Value | Written as | What it is |
| --- | --- | --- |
| `height` | a whole number | The height it heads for. |
| `speed` | a [Pixels](shared.md#pixels) | How fast it moves. |
| `delay` | a whole number | How many updates pass before it moves. |

## LiquidMotionsData

The rise and drain of a room's liquid.

| Value | Written as | What it is |
| --- | --- | --- |
| `rise` | a [LiquidMotionData](#liquidmotiondata) | Its rise. |
| `drain` | a [LiquidMotionData](#liquidmotiondata) | Its drain. |

## MotherBrainBabyColoursData

The colours of the baby Metroid at Mother Brain.

| Value | Written as | What it is |
| --- | --- | --- |
| `arrived` | an object, each name with an object, each name with text | Its colours once it has come. |
| `fade` | a list, each an object, each name with an object, each name with text | The steps of its colours fading as it dies, in order. |

## MotherBrainBabyValues

What the data file of a mother brain baby gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `cry_sound` | text | Its cry. |
| `remorse_cry_sound` | text | The cry it gives now and then as it comes to Samus. |
| `death_sound` | text | The sound of its death. |
| `heal_sound` | text | The sound of the energy it gives Samus. |
| `explosion_sound` | text | The sound of the blasts of its death. |
| `dust_effect` | text | The effect of the dust it leaves as it lets go of Mother Brain. |
| `explosion_effect` | text | The effect of the blasts of its death. |
| `shielding_health` | a whole number | How much of Mother Brain's rings it can take while it shields Samus. |
| `colours` | a [MotherBrainBabyColoursData](#motherbrainbabycoloursdata) | Its colours as it comes and as it dies. |

## MotherBrainBombValues

What the data file of a mother brain bomb gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `flare` | text | The data file of the shot of the fire it leaves. |
| `flame_damage` | a whole number | The damage the flames of the fire it leaves deal: that of the fire of its room's area. |
| `dust_effect` | text | The effect it leaves when one of Samus's bombs destroys it. |
| `explosion_effect` | text | The effect of its burst. |
| `explosion_sound` | text | The sound of its burst. |
| `floor` | a whole number | How far down the room the floor it bounces on is. |
| `right_wall` | a whole number | How far across the room the wall it turns back at is. |

## MotherBrainCeilingPipeValues

What the data file of a mother brain ceiling pipe gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `floor` | a whole number | How far down the room it ends, in pixels. |

## MotherBrainColoursData

Mother Brain's colours as her fight changes them.

| Value | Written as | What it is |
| --- | --- | --- |
| `phase_two` | an object, each name with an object, each name with text | Her colours in her second phase. |
| `fake_death_to_grey` | a list, each an object, each name with an object, each name with text | The steps of her going grey in her seeming death. |
| `fake_death_from_grey` | a list, each an object, each name with an object, each name with text | The steps of her coming back from grey after her seeming death. |
| `rainbow` | a list, each an object, each name with an object, each name with text | The steps of her rainbow. |
| `drained_rainbow` | a whole number | The step of her rainbow left after her beam runs out. |
| `restored` | an object, each name with an object, each name with text | Her colours restored. |
| `to_grey` | a list, each an object, each name with an object, each name with text | The steps of her going grey. |
| `from_grey` | a list, each an object, each name with an object, each name with text | The steps of her coming back from grey. |
| `health` | a list, each a [MotherBrainHealthColoursData](#motherbrainhealthcoloursdata) | Her colours of how hurt she is, the last holding all health down to none. |
| `death` | a list, each an object, each name with an object, each name with text | The steps of her death. |
| `corpse` | a list, each an object, each name with an object, each name with text | The steps of her corpse. |

## MotherBrainDroolValues

What the data file of a mother brain drool gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `floor` | a whole number | How far down the room the floor it splashes on is. |
| `release_drop` | a whole number | How far it drops as it lets go, in pixels. |
| `splash_rise` | a whole number | How far above where it lands its splash is shown, in pixels. |
| `splash_timeline` | text | The timeline of its splash, by its data file. |

## MotherBrainFlashData

The flash of Mother Brain's room as she seems to die.

| Value | Written as | What it is |
| --- | --- | --- |
| `images` | a list, each an object, each name with an object, each name with text | The images of the flash. |
| `image_updates` | a whole number | How many updates each image lasts. |
| `grey` | an object, each name with an object, each name with text | The room's colours grey. |

## MotherBrainGlassShardValues

What the data file of a mother brain glass shard gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `bottom` | a whole number | How far down the room it is gone, in pixels. |
| `sparkle_effect` | text | The effect of a sparkle it sheds, by the data file of its timeline. |
| `sparkle_spread` | a whole number | How many pixels across, and down, the places a sparkle may show at span: a power of two. |
| `sparkle_centre` | a whole number | How far into that span its own place lies, each way. |

## MotherBrainGlassValues

What the data file of a mother brain glass gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `shard_drop` | a whole number | How far below its place shards fly from, in pixels. |
| `shatter_sound` | text | The sound of a pane bursting, by name. |
| `burst_updates` | a whole number | How many updates pass between the two throws of shards of one burst. |
| `shatter_updates` | a whole number | How many updates the shattered tank shows before the glass is gone for good. |
| `shattered_patch` | text | The terrain patch that is the tank with its glass gone. |
| `shard_arcs` | a whole number | How many arcs of the turn it has a shard's shot for. |
| `stages` | a list, each a [GlassStageData](#glassstagedata) | The stages of its breaking, in order; the last of them bursts. |

## MotherBrainHealthColoursData

Mother Brain's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `least` | a whole number | The least health they are shown at. |
| `colours` | an object, each name with an object, each name with text | The colours. |

## MotherBrainLightsData

The lights of Mother Brain's room.

| Value | Written as | What it is |
| --- | --- | --- |
| `out` | an object, each name with an object, each name with text | Its colours with the lights out. |
| `back` | a list, each an object, each name with an object, each name with text | The steps of the lights coming back. |

## MotherBrainRingValues

What the data file of a mother brain ring gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `mouth_updates` | a whole number | How many updates it sits at her mouth. |
| `top` | a whole number | How far down the room the fighting floor's top is; a ring above it bursts. |
| `floor` | a whole number | How far down the room the fighting floor is; a ring at or below it bursts. |
| `view_right` | a whole number | How far across the view a ring may go before it bursts. |

## MotherBrainTurretBulletValues

What the data file of a mother brain turret bullet gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `smoke_timeline` | text | The timeline of the smoke it becomes when it is shot or touches Samus. |

## MotherBrainTurretValues

What the data file of a mother brain turret gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `least_turn_wait` | a whole number | The least number of updates between one turn and the next; chance may make it up to 255. |
| `least_fire_wait` | a whole number | The least number of updates between one shot and the next; chance may make it up to 255. |
| `smoke_effect` | text | The effect it leaves when it is put out, by the data file of its timeline. |
| `view_across` | a whole number | How far right of its place the point lies that must be in view for it to turn and fire. |
| `view_down` | a whole number | How far below its place that point lies. |
| `view_width` | a whole number | How far from the view's left edge that point may lie. |
| `view_height` | a whole number | How far from the view's top that point may lie. |
| `muzzles` | a list, each a [Point](shared.md#point) | Where its shots leave it for each of the eight ways it can point, from its place. |

## MotherBrainValues

What the data file of a mother brain gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `first_phase_health` | a whole number | Her health in the tank. |
| `second_phase_health` | a whole number | Her health once she has her body. |
| `third_phase_health` | a whole number | Her health once she has come back to life. |
| `full_strength_health` | a whole number | At or above this health, with her body, she mostly walks and only now and then attacks. |
| `explosion_sound` | text | The sound of one of her blasts, by name. |
| `dust_effect` | text | The effects she leaves, by the data files of their timelines: small dust, a small blast, smoke, a big blast. |
| `explosion_effect` | text | The effect of a small blast. |
| `smoke_effect` | text | The effect of smoke. |
| `big_explosion_effect` | text | The effect of a big blast. |
| `big_dust_effect` | text | The effect of the bigger dust her rising throws up as often as not. |
| `fake_death_grey_step_updates` | a whole number | How many updates each step of a change of her colours takes when she seems to die. |
| `from_grey_step_updates` | a whole number | How many updates each step of her colours coming back takes. |
| `ascent_dust_sound` | text | The sound of the dust of her rising, by name. |
| `rainbow_beam_sound` | text | The sound of her great beam while it fires, by name. |
| `rainbow_beam_stop_sound` | text | The sound that takes the place of her great beam's when it stops. |
| `charge_stop_sound` | text | The sound that takes the place of her gathering her beam when she has gathered it. |
| `attack_cry_sound` | text | Her cry as she attacks the giant Metroid. |
| `samus_stands_energy` | a whole number | With at least this much energy Samus can get up after the beam. |
| `finish_off_energy` | a whole number | With less than this much energy after the beam, she is finished off rather than fired on again. |
| `drained_grey_step_updates` | a whole number | How many updates each step of her colours takes as she is drained grey and as she comes back. |
| `footstep_sound` | text | The sound of her footfall, by name. |
| `hand_beam_sound` | text | The sound of the beam from her hand. |
| `laser_sound` | text | The sound of the laser from her eye. |
| `charge_sound` | text | The sound of her gathering her great beam. |
| `small_breath_effect` | text | The effect of the little breath at her mouth, by the data file of its timeline. |
| `big_breath_effect` | text | The effect of the big breath at her mouth. |
| `corpse_dust_effect` | text | The effect of the dust her corpse crumbles into. |
| `corpse_dust_sound` | text | The sound of her corpse crumbling. |
| `door_fragment_effect` | text | The effect that shows a piece thrown from the way out. |
| `contacts` | an object, each name with a list, each a [EdgesData](shared.md#edgesdata) | The boxes each part of her touches with, by the part, each by its edges. |
| `shapes` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The shapes of her colliders, each by its name. |
| `colours` | a [MotherBrainColoursData](#motherbraincoloursdata) | Her colours as her fight changes them. |
| `room_lights` | a [MotherBrainLightsData](#motherbrainlightsdata) | The lights of her room. |
| `liquid` | a [LiquidMotionsData](#liquidmotionsdata) | The rise and drain of her room's liquid. |
| `tube_drops` | a list, each a [TubeDropData](#tubedropdata) | The drops of her room's tubes as she seems to die. |
| `fake_death_explosions` | a list, each a [Point](shared.md#point) | Where the explosions of her seeming death are shown. |
| `ascent_dust` | a list, each a [Point](shared.md#point) | Where the dust of her ascent is shown. |
| `sealed_wall_dust` | a list, each a [Point](shared.md#point) | Where the dust of the sealed wall is shown. |
| `sealed_wall_patches` | a list, each text | The patches of the sealed wall. |
| `mural_patches` | a list, each text | The patches of the mural. |
| `ceiling_patch` | text | The patch of the ceiling. |
| `room_flash` | a [MotherBrainFlashData](#motherbrainflashdata) | The flash of her room as she seems to die. |
| `rainbow_explosions` | a list, each a [Point](shared.md#point) | Where the explosions of her rainbow beam are shown, from her place. |
| `death_explosions` | a list, each a list, each a [Point](shared.md#point) | The groups of four places the explosions of her death are shown at, from her place. |
| `escape_door_dust` | a list, each a [Point](shared.md#point) | Where the dust of the escape door is shown. |
| `escape_door_fragments` | a list, each a [DoorFragmentData](#doorfragmentdata) | The fragments of the escape door. |
| `escape_door_change` | a [PatchSequenceData](shared.md#patchsequencedata) | The change of the escape door. |

## PhantoonDoorData

The door of Phantoon's fight.

| Value | Written as | What it is |
| --- | --- | --- |
| `held` | text | The patch that holds it shut. |
| `closes` | a [PatchSequenceData](shared.md#patchsequencedata) | Its closing. |
| `opens` | a [PatchSequenceData](shared.md#patchsequencedata) | Its opening. |

## PhantoonFlameValues

What the data file of a phantoon flame gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update falling, as a number of pixels. |
| `ring_radius` | a whole number | The radius of the ring the opening flames keep, in pixels. |
| `ring_hold_updates` | a whole number | How many updates the opening ring keeps its size before it closes in. |
| `landing_drop` | a whole number | How far a landed flame sinks into the floor, in pixels. |
| `landing_pause` | a whole number | How many updates a dropped flame rests where it lands before it leaps up. |
| `leap_speed` | a whole number | The upward speed a dropped flame leaps with, and the speed of its next two bounces, in pixels an update. |
| `drift_speed` | a number | How fast a leaping flame drifts across, as a number of pixels an update. |
| `falling_timeline` | text | The timeline of a flame falling from Phantoon's mouth. |
| `landing_timeline` | text | The timeline of a dropped flame hitting the ground. |
| `burning_timeline` | text | The timeline of a flame burning. |
| `resting_timeline` | text | The timeline of a flame burning out where it came to rest. |
| `rain_impact_timeline` | text | The timeline of a rained flame bursting on the ground. |
| `rain_sound` | text | The sound of a rained flame starting to fall, and landing, by name. |

## PhantoonRainData

One pattern of Phantoon's flame rain.

| Value | Written as | What it is |
| --- | --- | --- |
| `path_place` | a whole number | The place on its path it rains from. |
| `x` | a whole number | How far across it rains from. |
| `y` | a whole number | How far down it rains from. |

## PhantoonValues

What the data file of a phantoon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `fade_steps` | a whole number | How many steps a fade in or out takes; it takes one every other update. |
| `round_damage` | a whole number | The harm, in one opening of its eye, that makes it shut and go. |
| `death_drops` | a whole number | How many things it drops when it dies. |
| `big_explosion_effect` | text | The effect of a big explosion, by the data file of its timeline. |
| `small_explosion_effect` | text | The effect of a small explosion. |
| `flame_sound` | text | The sound of a flame, by name. |
| `spiral_sound` | text | The sound of the spiral of eight flames it throws out as its eye opens, by name. |
| `shot_cry` | text | Its cry when shot, by name. |
| `dying_cry` | text | Its cry as it dies. |
| `rage_sound` | text | The sound of a wave of its rage. |
| `big_explosion_sound` | text | The sound of a big explosion on it as it dies. |
| `small_explosion_sound` | text | The sound of a small explosion on it as it dies. |
| `path` | text | Its path, each step a way on a number pad. |
| `cleared_place` | a [Point](shared.md#point) | The place it clears. |
| `fight_door` | a [PhantoonDoorData](#phantoondoordata) | The door of its fight. |
| `rain_patterns` | a list, each a [PhantoonRainData](#phantoonraindata) | Its eight rain patterns. |
| `appear_sounds` | a list, each text | The sounds of its appearing; at least one. |
| `health_bands` | a list, each a whole number | The bands of its health; at least one. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What its death scatters. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | Where what its death leaves is scattered. |
| `power_on` | a list, each an object, each name with an object, each name with text | The steps of the ship's power coming back; at least one. |

## RidleyArenaData

The colours of Ridley's arena in Norfair.

| Value | Written as | What it is |
| --- | --- | --- |
| `hidden` | an object, each name with an object, each name with text | Its colours hidden. |
| `reveal` | a list, each an object, each name with an object, each name with text | The steps of its reveal. |

## RidleyBandData

A band of Ridley's health, or aboard Ceres of the hits he has taken.

| Value | Written as | What it is |
| --- | --- | --- |
| `hits` | a whole number; may be left out | Aboard Ceres, the hits taken from which the band holds. |
| `below` | a whole number; may be left out | In Norfair, the health below which the band holds; it holds unhurt when not given. |
| `hover_divisor` | a whole number; may be left out | In Norfair, the divisor of his hovering. |
| `grab_divisor` | a whole number; may be left out | In Norfair, the divisor of his grabbing. |
| `colours` | an object, each name with an object, each name with text | His colours in the band. |
| `pogo` | a list, each a [RidleyPogoData](#ridleypogodata); may be left out | In Norfair, his four pogo launches. |

## RidleyColoursData

Ridley's colours as he shows himself.

| Value | Written as | What it is |
| --- | --- | --- |
| `hidden` | an object, each name with an object, each name with text | His colours hidden. |
| `eyes` | a list, each an object, each name with an object, each name with text | His eyes' colours at each step of their showing. |
| `body` | a list, each an object, each name with an object, each name with text | His body's colours at each step of its showing but the last. |
| `own` | an object, each name with an object, each name with text; may be left out | His own colours aboard Ceres. |

## RidleyFireballValues

What the data file of a ridley fireball gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `is` | text | What it is: "fireball", "flare" or "flame". |
| `flare_across` | text | The data file of the shot of a flare whose flames run across, left where a fireball strikes a floor. |
| `flare_down` | text | The data file of the shot of a flare whose flames run up and down, left where a fireball strikes a wall. |
| `flame` | text | The data file of the shot of a flame. |
| `final_timeline` | text | The timeline of a flame dying where its surface ends. |
| `flame_speed` | a whole number | How fast a flame races away, in pixels an update. |

## RidleyPieceData

One piece of Ridley's breakup.

| Value | Written as | What it is |
| --- | --- | --- |
| `effect` | text | Its effect. |
| `x` | a whole number; may be left out | How far across it lies from his place; none when not given. |
| `y` | a whole number; may be left out | How far down it lies from his place; none when not given. |
| `tail` | a whole number; may be left out | The link of his tail it lies at; none when not given. |
| `updates` | a whole number | How many updates pass before it shows. |

## RidleyPogoData

One launch of Ridley's pogo.

| Value | Written as | What it is |
| --- | --- | --- |
| `across` | a [Pixels](shared.md#pixels) | Its speed across. |
| `up` | a [Pixels](shared.md#pixels) | Its speed up. |
| `rise_gain` | a [Pixels](shared.md#pixels) | The speed gained rising, each update. |
| `fall_gain` | a [Pixels](shared.md#pixels) | The speed gained falling, each update. |

## RidleyValues

What the data file of a ridley gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hits_to_drive_off` | a whole number | How many hits drive it off; where play is not held to the cartridge's, own play hits times as many kill it. |
| `own_play_hits_times` | a whole number | How many times the hits given here it takes where play is not held to the cartridge's: those that kill it, and those its bands' looks come at. |
| `samus_low_energy` | a whole number | Below this energy of Samus's it stops fighting and goes. |
| `roar_hold_updates` | a whole number | How many updates its opening roar holds it on the ground. |
| `hit_flash_updates` | a whole number | How many updates each hit makes it flash. |
| `baby_cry_sound` | text | The capsule's cry, by name. |
| `reveal_delay` | a whole number | How many updates pass, once Samus is in the room, before its eyes show. |
| `fade_steps` | a whole number | How many steps its eyes, and then its body, take to come out of the dark. |
| `eye_fade_step_updates` | a whole number | How many updates each step of its eyes' showing lasts. |
| `eye_hold_updates` | a whole number | How many updates its eyes glow alone before the rest of it begins to show. |
| `body_fade_step_updates` | a whole number | How many updates each step of its body's showing lasts. |
| `tail_tip_arc_start` | a whole number | The angle the first of its tail tip's pictures begins at, in 256ths of a turn from straight down toward the right. |
| `before_roar_updates` | a whole number | How many updates pass between its body showing and its roar. |
| `tail_damage` | a whole number | The harm its tail's tip does. |
| `roar_sound` | text | Its roar, by name. |
| `arena_reveal_updates` | a whole number | How many updates the room takes to come out of the dark as it roars. |
| `arena_reveal_step_updates` | a whole number | How many updates each step of the room's coming out of the dark shows. |
| `wounded_health` | a whole number | Below this health it no longer waits for Samus to be low in the room to bounce. |
| `death_lunges` | a whole number | How many lunges it makes with its health gone before it dies without taking hold of her. |
| `dust_effect` | text | The effect of dust where its tail strikes the floor, by the data file of its timeline. |
| `explosion_effect` | text | The effect of one of the blasts of its death. |
| `piece_end_effect` | text | What a piece of it goes off as when it has lasted its time, by the data file of its timeline. |
| `bounce_sound` | text | The sound of its tail striking the floor, by name. |
| `explosion_sound` | text | The sound of one of the blasts of its death. |
| `death_drops` | a whole number | How many things it drops when it is gone. |
| `touch_margin_across` | a whole number | How far left of the view's corner the window in which it meets Samus begins, in pixels. |
| `touch_margin_down` | a whole number | How far above the view's corner that window begins, in pixels. |
| `touch_window_width` | a whole number | How wide that window is, in pixels. |
| `touch_window_height` | a whole number | How tall that window is, in pixels. |
| `wing_pictures` | a list, each text | His wing pictures. |
| `tail_pictures` | a list, each text | A picture for each link of his tail but the tip. |
| `tail_tip_pictures` | a list, each text | The pictures of his tail's tip. |
| `pose_boxes` | an object, each name with a list, each a [Box](shared.md#box) | The boxes of each of his poses, by the pose's picture. |
| `flight_bounds` | a [EdgesData](shared.md#edgesdata) | The bounds of his flight, by their edges. |
| `colours` | a [RidleyColoursData](#ridleycoloursdata) | His colours as he shows himself. |
| `health_bands` | a list, each a [RidleyBandData](#ridleybanddata) | The bands of his health, or aboard Ceres of the hits he has taken. |
| `arena_colours` | a [RidleyArenaData](#ridleyarenadata); may be left out | In Norfair, the colours of his arena. |
| `liquid` | a [LiquidMotionsData](#liquidmotionsdata); may be left out | In Norfair, the motions of his arena's liquid. |
| `death_explosions` | a list, each a [Point](shared.md#point); may be left out | Where his death's explosions are shown, from his place. |
| `breakup` | a list, each a [RidleyPieceData](#ridleypiecedata); may be left out | The pieces of his breakup. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata); may be left out | In Norfair, what his death scatters. |
| `piece_drops` | a [DropTableData](shared.md#droptabledata); may be left out | In Norfair, what the pieces of his breakup leave; nothing when not given. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata); may be left out | In Norfair, where what his death leaves is scattered. |

## SporeEmitterData

A place Spore Spawn's spores are emitted from.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies from Spore Spawn's place. |
| `y` | a whole number | How far down it lies from Spore Spawn's place. |
| `drift` | text | The way its spores drift: "left" or "right". |

## SporeSpawnHardeningData

One step of Spore Spawn's hardening.

| Value | Written as | What it is |
| --- | --- | --- |
| `shade` | text | The shade it is shown in. |
| `body` | an object, each name with an object, each name with text | The colours of its body. |
| `stalk` | an object, each name with an object, each name with text | The colours of its stalk. |
| `room` | an object, each name with an object, each name with text | The colours of the room. |

## SporeSpawnPoseData

One pose of Spore Spawn's colliders, and whether its core takes shots in it.

It has all a [ColliderPoseData](shared.md#colliderposedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `core_takes_shots` | true or false | Whether its core takes shots in the pose. |

## SporeSpawnShadeData

Spore Spawn's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | The health they are shown from. |
| `body` | an object, each name with an object, each name with text | The colours of its body. |
| `stalk` | an object, each name with an object, each name with text | The colours of its stalk. |

## SporeSpawnSporeValues

What the data file of a spore spawn spore gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `fall_distance` | a whole number | How far below where it started it is gone, in pixels. |
| `burst_timeline` | text | The timeline of its burst when it is shot, by its data file. |
| `drift` | a list, each a [Point](shared.md#point) | The steps of its drift, each how far it moves; at least one. |

## SporeSpawnValues

What the data file of a spore spawn gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `start_rise` | a whole number | How far above where it hangs for the fight it waits to begin, in pixels. |
| `descent_speed` | a whole number | How far it lowers itself each update, in pixels. |
| `ceiling_above` | a whole number | How far above where it hangs the ceiling end of its stalk is, in pixels. |
| `stalk_anchor_above` | a whole number | How far above where it hangs its stalk's bend starts from, in pixels. |
| `stalk_body_gap` | a whole number | How far above its middle its stalk joins it, in pixels. |
| `vertical_sway_narrowing` | a whole number | How much narrower its swing is up and down than across, in pixels. |
| `widened_sway_limit` | a whole number | The widest its swing grows to, in pixels. |
| `sway_widening` | a whole number | How much wider each closing makes its swing, in pixels. |
| `fast_swing_below` | a whole number | The health below which it swings fast. |
| `fast_sway_step` | a whole number | How many angle steps a fast swing turns each update. |
| `death_drops` | a whole number | How many things it drops when it dies, scattered below it. |
| `dust_effect` | text | The effect of the dust that bursts about it as it hardens, by the data file of its timeline. |
| `ceiling_dust_effect` | text | The effect of the dust that falls from the ceiling while it drifts back to the middle. |
| `explosion_effect` | text | The effect of the explosions on it as it dies. |
| `hardening_sound` | text | The sound of dust falling as it hardens, by name. |
| `explosion_sound` | text | The sound of an explosion on it as it dies, by name. |
| `emitters` | a list, each a [SporeEmitterData](#sporeemitterdata) | The places its spores are emitted from. |
| `poses` | an object, each name with a [SporeSpawnPoseData](#sporespawnposedata) | The poses of its colliders, each by its name. |
| `ceiling_crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The crumbling of the ceiling it comes down from. |
| `health_shades` | a list, each a [SporeSpawnShadeData](#sporespawnshadedata) | Its colours from each health down. |
| `hardening_colours` | a list, each a [SporeSpawnHardeningData](#sporespawnhardeningdata) | The steps of its hardening; at least one. |

## TorizoDroolValues

What the data file of a torizo drool gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `drag` | a number | The speed across it loses each update. |
| `drift` | a number | The speed across it is left with once the drag has carried it past rest. |

## TorizoEggValues

What the data file of a torizo egg gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hatch_updates` | a whole number | How many updates it bounces before it hatches. |
| `quickening` | a number | The speed it gains each update, falling or charging, as a number of pixels. |
| `bounce_drag` | a number | The speed across a bounce on the floor costs it. |

## TorizoHealthColouringData

A Torizo's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | The health they are shown from. |
| `colours` | an object, each name with an object, each name with text | The colours. |

## TorizoOrbValues

What the data file of a torizo orb gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `bounces` | true or false | Whether it bounces rather than bursting at once. |
| `bounce_drag` | a number | The speed across a bounce on the floor costs it. |

## TorizoSonicBoomValues

What the data file of a torizo sonic boom gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `quickening` | a number | The speed it gains each update, as a number of pixels. |

## TorizoSuperMissileValues

What the data file of a torizo super missile gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `throw_speed` | a whole number | The speed it is thrown at, in pixels an update. |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |

## TorizoValues

What the data file of a torizo gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `start_timeline` | text | The timeline it starts on. |
| `awakening_timeline` | text | The timeline of its waking. |
| `start_look` | text | The look its body starts with. |
| `start_colouring` | text | The colouring it starts with, by name. |
| `gut_health` | a whole number | Below this health it drools, and Bomb Torizo's gut blows up. |
| `face_health` | a whole number | Below this health Bomb Torizo's face blows up. |
| `first_attack_missiles` | a whole number | With fewer missiles than this, Samus always gets its first attack. |
| `turn_delay` | a whole number | How many updates it walks on with Samus behind it before it turns. |
| `orbs_per_burst` | a whole number | How many orbs it spews at a time. |
| `orb_speed_across` | a number | The speed across of an orb as it is spewed, before chance has its say, as a number of pixels. |
| `orb_speed_up` | a number | The upward speed of an orb as it is spewed, before chance has its say. |
| `close_in_front` | a whole number | How near in front Samus must be for it to jump back, in pixels. |
| `close_behind` | a whole number | How near behind Samus must be for Bomb Torizo to swipe, in pixels. |
| `eggs_health` | a whole number | At this health or less the golden one may let out its eggs. |
| `stagger_health` | a whole number | Above this health the golden one staggers when stunned. |
| `space_jump_updates` | a whole number | How long Samus must have been in the space jump's spin, in updates, for the golden one to leap at her whatever she does. |
| `repeated_jump_steps` | a whole number | How many steps the golden one takes before it jumps back wherever Samus is. |
| `landing_shake_strength` | a whole number | How hard the room shakes when it lands. |
| `death_drops` | a whole number | How many things it drops when it is gone. |
| `colourings` | an object, each name with an object, each name with an object, each name with text | Its colourings, each by its name. |
| `health_colourings` | a list, each a [TorizoHealthColouringData](#torizohealthcolouringdata); may be left out | Its colours from each health down; none when not given. |
| `glowing_bellies` | an object, each name with an object, each name with an object, each name with text | The colours of its belly glowing, each by its name. |
| `belly_glow` | a [ColourStepsData](shared.md#colourstepsdata) | The steps of its belly's glow. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What its death scatters. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | Where what its death leaves is scattered. |
| `fight_body` | a [Box](shared.md#box); may be left out | The box of its body in its fight; none when not given. |

## TubeDropData

One drop of the tubes of Mother Brain's room as she seems to die.

| Value | Written as | What it is |
| --- | --- | --- |
| `effect` | text; may be left out | The effect shown; none when not given. |
| `shot` | text; may be left out | The shot it falls as; none when not given. |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `floor` | a whole number; may be left out | The floor it falls to; none when not given. |
| `patch` | text | The patch that takes the tube away. |
| `wait` | a whole number | How many updates pass before it. |
| `main` | true or false; may be left out | Whether it is the main drop. |
| `delay` | a whole number; may be left out | How many updates it is delayed; none when not given. |
| `half_width` | a whole number; may be left out | How far it reaches across from its middle; it has no box when not given. |
| `half_height` | a whole number; may be left out | How far it reaches up and down from its middle. |
