# Data: objects

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## BarrierValues

What the data file of a barrier gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | How much damage opens it. |
| `any_hit` | a whole number | The amount a hit of any kind not listed takes off; zero when only listed kinds damage it. |
| `opens_around_player` | true or false | Whether, resting shut, it opens for good as the middle of the player comes to lie inside its solid part, as when it shut on them: a gate never keeps the player in its column ("opens_around_player"). |
| `shown_on_first_turn` | true or false | Whether, shut as its room is set up, it shows itself and stands in the way only from its first turn: until then it is unseen and passable, and nothing lands on it ("shown_on_first_turn"). Entered while the room's objects are held still, as in indirect G-Mode, it stays so until they are let go, as players see a gate not appear and walk through it then: the cartridge's gate draws its column on its own first update. |
| `open_sound` | text | The sound of it opening, by name; empty for none. |
| `close_sound` | text | The sound of it closing, by name; empty for none. |
| `hurt_sound` | text | The sound of a hit wearing it down, by name; empty for none. |
| `refused_sound` | text | The sound of a hit that does nothing to it, being of no kind that wears it down, by name; empty for none. |
| `sealed_sound` | text | The sound asked for when it is hit while it is held shut, by name; empty for none. |
| `plain_opened_by` | a list, each text; may be left out | The kinds of hit that open it while it is plain; any hit does when none are given. |
| `reactions` | an object, each name with a [ReactionData](shared.md#reactiondata); may be left out | How it answers hits of each kind. |
| `damaged_by` | an object, each name with a whole number; may be left out | The amount each accepted hit kind takes off, by the kind's name; none when not given. |

## CeresElevatorDoorValues

What the data file of a ceres elevator door gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `blocked` | text | The picture of it shut. |
| `explosion` | text | The effect of a blast, by the data file of its timeline. |
| `smoke` | text | The effect of a burst of smoke. |
| `explosion_sound` | text | The sound of a blast, by name. |
| `glow` | a list, each an object, each name with an object, each name with text | The steps of the room's glow, in order; at least one. |

## DachoraGlowData

The frames of the Dachora's glows, each the colours it changes.

| Value | Written as | What it is |
| --- | --- | --- |
| `speed` | a list, each an object, each name with text | The frames of its glow running at speed; at least one. |
| `shine` | a list, each an object, each name with text | The frames of its glow shining; at least one. |

## DachoraValues

What the data file of a dachora gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `echo_updates` | a whole number | How many updates each echo it leaves as it shoots up lasts. |
| `echo_spacing` | a whole number | How many updates apart it leaves its echoes as it shoots up. |
| `activation_sound` | text | The sound of it noticing Samus, by name. |
| `speed_sound` | text | The sound of it running at full speed. |
| `speed_stop_sound` | text | The sound that takes the place of that one when it stops. |
| `charge_sound` | text | The sound of it gathering itself. |
| `launch_sound` | text | The sound of it shooting up. |
| `ceiling_sound` | text | The sound of it striking the ceiling. |
| `glow_colours` | a [DachoraGlowData](#dachoraglowdata) | The frames of its glows. |

## DoorColoursData

A change of the colours of a room's doors.

| Value | Written as | What it is |
| --- | --- | --- |
| `colours` | an object, each name with an object, each name with text | The colours, place by place. |

## ElevatorValues

What the data file of an elevator gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `leaving_up_speed` | a number | How far it moves each update of leaving upward, in pixels. |
| `leaving_down_speed` | a number | How far it moves each update of leaving downward until its door's wait begins, in pixels. |
| `leaving_down_speed_into_door` | a number | How far it moves each update of leaving downward while its door waits, in pixels. One leaving upward holds still from the update its door is reached. |
| `arriving_speed` | a number | How far it moves each update of coming to rest in the room reached, either way, in pixels. |

## EtecoonValues

What the data file of an etecoon gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `wake_sound` | text | Its cry as it wakes, by name. |
| `jump_sound` | text | The sound of it hopping. |
| `wall_sound` | text | The sound of it kicking off a wall. |

## GlassTubeValues

What the data file of a glass tube gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `intact` | text | The picture of it whole. |
| `cracking` | text | The picture of it cracking. |
| `shattered` | text | The picture of it burst. |
| `crack` | text | The effect of the crack, by the data file of its timeline. |
| `bubble` | text | The timeline of a bubble of the air let out, by its data file. |
| `open_patch` | text | The terrain patch that opens it. |
| `break_sound` | text | The sound of it bursting, by name. |
| `dud_sound` | text | The sound of a shot that does nothing to it. |
| `shards` | a list, each text | The timelines of its shards, one for each. |
| `mirrors` | an object, each name with text | The picture each picture is mirrored by, by the picture. |

## GunshipValues

What the data file of a gunship gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `pad_closed` | text | The timelines of its hatch, by their data files. |
| `pad_opening` | text | The timeline of its hatch opening. |
| `pad_closing` | text | The timeline of its hatch closing. |
| `top` | text | The picture of its top half. |
| `glow` | text | The steps of its lights' glow, by their data file. |
| `bottom` | text | The picture of its bottom half. |
| `bottom_below_top` | a whole number | How far its bottom half lies below its top one, in pixels. |
| `pad_above_top` | a whole number | How far its hatch lies above its top half, in pixels. |
| `descent_slows_above` | a whole number | How far above where it rests it slows, coming down to land with her aboard, from 4.5 pixels an update to 2.5, in pixels. |
| `hover_sound` | text | The sound of it hovering, by name. |
| `pad_opening_sound` | text | The sound of its hatch opening. |
| `pad_closing_sound` | text | The sound of its hatch closing. |
| `saving_sound` | text | The sound of the game being saved, heard as its question goes away answered yes. |
| `saving_updates` | a whole number | How many updates pass between its question going away answered yes and its message of having saved. |
| `saved_message_hold_updates` | a whole number | How many updates its message of having saved stays up before it can be dismissed. |
| `saved_message_before_opening_updates` | a whole number | How many updates nothing shows before its message of having saved begins to open. |
| `dust_effects` | a list, each text | The dust effects, one for each place its engines raise dust. |

## HazardValues

What the data file of a hazard gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | a whole number | The damage of the hit it delivers on contact; zero for none. |
| `hits_without_damage` | true or false | Whether its contact is a hit even when the hit does no damage: the player is knocked back, and safe for a moment, all the same. |

## MorphBallEyeMountData

The mount of the Morph Ball eye on one side.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Its picture. |
| `x` | a whole number | How far across it lies from the eye's place. |
| `y` | a whole number | How far down it lies from the eye's place. |

## MorphBallEyeValues

What the data file of a morph ball eye gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `glow_updates` | a whole number | How many updates each level of its glow lasts. |
| `transition_updates` | a whole number | How many updates it takes to open or close. |
| `activation_sound` | text | The sound of it opening and its beam coming on, by name. |
| `beam_stop_sound` | text | The sound that takes the place of its beam's when the beam goes off. |
| `mounts` | an object, each name with a [MorphBallEyeMountData](#morphballeyemountdata) | Its mounts, by the side. |
| `aims` | a list, each text | The pictures it looks with, by aim; at least one. |
| `glow` | a list, each an object, each name with an object, each name with text | The levels of its glow; at least one. |

## PlantChewData

A step of a plant's chewing.

| Value | Written as | What it is |
| --- | --- | --- |
| `look` | text | The patch it shows. |
| `updates` | a whole number | How many updates it shows for. |
| `bites` | true or false | Whether it hurts her. |
| `sound` | true or false | Whether the chewing is heard. |

## PlantKindData

A kind of plant that eats Samus: the block it is, its reach, and its chewing.

| Value | Written as | What it is |
| --- | --- | --- |
| `block` | text | The data file of the block it is. |
| `reach_left` | a whole number | How many tiles to its left it reaches. |
| `held_offset` | a whole number | How far from where she was seized she is held, down. |
| `chew` | a list, each a [PlantChewData](#plantchewdata) | The steps of a chew. |
| `chews` | a whole number | How many times it chews. |
| `released` | text | The patch it shows as it lets her go. |

## SamusEatersData

The plants that eat Samus: the floor's and the ceiling's, and what their chewing does to her.

| Value | Written as | What it is |
| --- | --- | --- |
| `floor` | a [PlantKindData](#plantkinddata) | The plants of the floor. |
| `ceiling` | a [PlantKindData](#plantkinddata) | The plants of the ceiling. |
| `release_updates` | a whole number | How long a plant stays shut after it lets her go. |
| `damage_hundredths` | a whole number | The damage a bite does, in hundredths. |
| `chew_sound` | text | The sound of chewing. |
| `held_invincible_updates` | a whole number | How long she cannot be hurt while held. |
| `released_invincible_updates` | a whole number | How long she cannot be hurt once let go. |

## SaveRefillData

One amount a save station fills before it asks to save, and by how much an update.

| Value | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The amount it fills, by its name in the inventory: "energy", "reserve_energy", "missiles" and so on. |
| `each_update` | a whole number | How much of it is filled on each update, no further than full; more than none. |

## SaveStationValues

What the data file of a save station gives it.

It has all a [StationValues](#stationvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `fills_before_asking` | a list, each a [SaveRefillData](#saverefilldata) | What it fills of the player's amounts before it asks to save, holding them while it does, each by its own step an update: the cartridge's station fills nothing and asks at once ($84:AFEE). With any given it asks on the first update that finds them all full, and the save written on a yes keeps them full. |

## StationValues

What the data file of a station gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `refills` | a list, each text | The inventory amounts a refilling station fills to their capacity as it finishes, by name. |
| `works_when_full` | true or false | Whether a refilling station takes the player when every amount it fills is full already, and works and says it is done all the same. The cartridge's turns them away. |

## WingLeftoversData

What each of Ridley's wing pictures leaves behind as he flies off.

| Value | Written as | What it is |
| --- | --- | --- |
| `stride_updates` | a list, each a list, each a whole number | The updates of each stride, by the wing picture. |
