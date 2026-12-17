# Data: shared

Written by the build from the game's own classes and their comments (`core/Rebirth.Mods.Generator`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## AreaCellData

A cell of an area's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `column` | a whole number | Its column. |
| `row` | a whole number | Its row. |
| `shows` | text | The small picture it shows. |
| `secret` | true or false; may be left out | Whether it is secret. |
| `explores_above` | true or false; may be left out | Whether exploring it explores the cell above. |
| `fill` | text; may be left out | The colour it is filled with, as six hexadecimal digits; none when not given. |

## AreaCellEdge

The edge of a map cell a marker lies on, as a half of a door does.

| Word | What it is |
| --- | --- |
| `left` | The cell's left wall. |
| `right` | The cell's right wall. |
| `top` | The cell's ceiling. |
| `bottom` | The cell's floor. |

## AreaData

An area's map: its cells, its markers and its labels, and the sheets of their pictures.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | The area's name. |
| `revealed_by` | text; may be left out | What reveals its map. |
| `sheet` | text | The sheet of its small pictures. |
| `unexplored_sheet` | text; may be left out | The sheet of its small pictures unexplored. |
| `here_sheet` | text; may be left out | The sheet of the small pictures of where Samus is. |
| `fill_sheet` | text | The sheet of its fills. |
| `tile_size` | a whole number | The size of a small picture, in pixels. |
| `doorway` | a [AreaDoorwayData](#areadoorwaydata); may be left out | Where a way's gap lies along each edge of its small pictures; none for pictures whose ways are never walled up. |
| `tiles` | an object, each name with a [TilePlaceData](#tileplacedata) | Where each small picture lies in the sheet, by its name. |
| `cells` | a list, each a [AreaCellData](#areacelldata) | Its cells. |
| `markers` | a list, each a [AreaMarkerData](#areamarkerdata); may be left out | Its markers. |
| `labels` | a list, each a [AreaLabelData](#arealabeldata); may be left out | Its labels. |

## AreaDoorwayData

Where a way's gap lies in the wall along any edge of an area map's small pictures: from how many pixels along the edge, and how many long. A cell whose doorway is walled up has the gap drawn closed.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The first pixel of the gap along the edge, from the edge's top or left. |
| `length` | a whole number | How many pixels long the gap is. |

## AreaLabelData

A label on an area's map.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `picture` | text | Its picture. |
| `words` | a list, each a [PlacedWordsData](#placedwordsdata) | The words written over it, placed from its corner. |
| `when` | text; may be left out | A fact under which alone it shows. |
| `unless` | text; may be left out | A fact under which it does not show. |

## AreaMarkerData

A marker on an area's map: a small picture it shows, or a picture of its own.

| Value | Written as | What it is |
| --- | --- | --- |
| `column` | a whole number | The column of its cell. |
| `row` | a whole number | The row of its cell. |
| `when` | one of [AreaMarkerShows](#areamarkershows); may be left out | When it shows; with its cell when not given. |
| `shows` | text; may be left out | The small picture it shows. |
| `picture` | text; may be left out | A picture of its own. |
| `x` | a whole number; may be left out | How far across its own picture lies in its cell. |
| `y` | a whole number; may be left out | How far down its own picture lies in its cell. |
| `facts` | a list, each text; may be left out | The facts that change its own picture. |
| `changed_picture` | text; may be left out | Its picture once the facts hold. |
| `unless` | text; may be left out | A fact under which it does not show. |
| `edge` | one of [AreaCellEdge](#areacelledge); may be left out | The edge of its cell it lies on, as a half of a door does; none for one within its cell. |

## AreaMarkerShows

When a marker on an area's map shows.

| Word | What it is |
| --- | --- |
| `with_cell` | While the cell it marks shows: explored, or revealed with the map. |
| `explored` | Only once the cell it marks has been explored. |
| `always` | Always. |

## Box

A box in whole pixels: its top-left corner from a thing's place, and its size.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | How far its left edge lies across from the thing's place. |
| `top` | a whole number | How far its top edge lies down from the thing's place. |
| `width` | a whole number | How wide it is. |
| `height` | a whole number | How tall it is. |

## CapitalsData

Where a lettering's capitals stand in their cells, as an H's ink does: how far down they begin, and how tall they are.

| Value | Written as | What it is |
| --- | --- | --- |
| `top` | a whole number | How far down a cell its capitals begin. |
| `height` | a whole number | How tall its capitals are. |

## CellSizeData

The size of a cell, in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `width` | a whole number | Its width. |
| `height` | a whole number | Its height. |

## ColliderPoseData

One pose of a thing's colliders: the size of each it changes, by its name.

| Value | Written as | What it is |
| --- | --- | --- |
| `colliders` | an object, each name with a [Box](#box) | The sizes of the colliders the pose changes, each by its name. |

## ColourStepData

One step of a run of colours.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates it lasts; at least one. |
| `colours` | an object, each name with an object, each name with text | The colours shown. |
| `sound` | text; may be left out | The sound heard as it begins. |

## ColourStepsData

A run of colours shown one step after another.

| Value | Written as | What it is |
| --- | --- | --- |
| `steps` | a list, each a [ColourStepData](#colourstepdata) | The steps, in order; at least one. |
| `loops_to` | a whole number; may be left out | The step gone back to after the last; it stays on its last when not given. |

## DefinitionData

What every definition says, whatever it defines: the scene a thing made from it is made from. The rest of the file is the values of the thing's own class, which reads them itself.

| Value | Written as | What it is |
| --- | --- | --- |
| `scene` | text; may be left out | The scene, a path of the project's: one of the kinds of thing the game has. |

## DigitFieldData

A run of the binary digits of a random draw, read as a number.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The lowest digit of the run. |
| `digits` | a whole number | How many digits the run holds. |

## DropNeedData

A need a drop table follows: while the player is short of some amounts, only some pickups are offered.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | The need's name. |
| `amounts` | a list, each text | The amounts that together are what the player may be short of. |
| `below` | a whole number | The sum of the amounts below which the need begins. |
| `until` | a whole number | The sum of the amounts at which the need ends. |
| `only` | a list, each text | The pickups offered while the need lasts, by their data files. |

## DropTableData

What something leaves behind when it is destroyed: the chance of each pickup, and of nothing.

| Value | Written as | What it is |
| --- | --- | --- |
| `out_of` | a whole number; may be left out | What every chance is out of; the sum of the chances when not given. |
| `nothing` | a whole number; may be left out | The chance of nothing. |
| `minor` | an object, each name with a whole number; may be left out | The minor pickups, which share out what the offered major ones leave. |
| `major` | an object, each name with a whole number; may be left out | The major pickups, which keep exactly the chances given them. |
| `need` | a [DropNeedData](#dropneeddata); may be left out | The need the table follows; none when it follows none. |

## DudShotValues

What the data file of a dud shot gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `dud_sound` | text | The sound of a shot it stops, by name. |

## EdgesData

A box by its four edges.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | Its left edge. |
| `top` | a whole number | Its top edge. |
| `right` | a whole number | Its right edge. |
| `bottom` | a whole number | Its bottom edge. |

## EnemyEffectData

What an enemy shows and sounds as a shot dies on it, or as it dies.

| Value | Written as | What it is |
| --- | --- | --- |
| `effect` | text; may be left out | The effect shown, by its data file. |
| `sound` | text; may be left out | The sound heard, by name. |
| `by_kind` | an object, each name with text; may be left out | The effect shown in place of the plain one for a death by a hit of a kind, by the kind. |

## EnemyValues

What the data file of an enemy gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `scene` | text; may be left out | The scene a thing placed by this file is made from (definition data); none for values no thing is placed by. |
| `health` | a whole number | How much damage destroys it. |
| `contact_damage` | a whole number | The damage it does to the player on contact; zero for none. |
| `reactions` | an object, each name with a [ReactionData](#reactiondata); may be left out | How it answers hits of each kind, each answer by a name of its own, so that a mod may add one or change one by its name; every hit does its full damage when none are given. |
| `drops` | a [DropTableData](#droptabledata); may be left out | What it leaves behind when it is destroyed; nothing when not given. |
| `timelines` | an object, each name with a [TimelineData](#timelinedata); may be left out | Its timelines, each by its name. |
| `colliders` | an object, each name with a [Box](#box); may be left out | The sizes of its colliders, each by its name; as its scene sizes them when not given. |
| `hurt_flash_updates` | a whole number; may be left out | How many updates it flashes on being hurt; 8 when not given. |
| `hurt_colours` | an object, each name with an object, each name with text; may be left out | The colours it shows while hurt. |
| `frozen_colours` | an object, each name with an object, each name with text; may be left out | The colours it shows while frozen. |
| `in_front_of_tiles` | true or false; may be left out | Whether it is drawn in front of the room's tiles. |
| `standing` | one of [Standing](#standing); may be left out | Where it stands among what stands in the room; behind the player when not given. |
| `stunned_while_hurt` | true or false; may be left out | Whether it is held still while it is hurt; it is when not given. |
| `hurt_sound` | text; may be left out | The sound of it being hurt. |
| `dud` | a [EnemyEffectData](#enemyeffectdata); may be left out | What it shows and sounds as a shot is spent on it doing nothing. |
| `death` | a [EnemyEffectData](#enemyeffectdata); may be left out | What it shows and sounds as it dies. |
| `status_sounds` | an object, each name with text; may be left out | The sound of it being put into each status, by the status. |
| `shots` | an object, each name with a [ShotData](#shotdata); may be left out | The shots it fires, each by its name. |
| `picture_offset` | a [Point](#point); may be left out | Where its pictures lie from its place. |

## FinePoint

A point measured in pixels and their fractions.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a [Pixels](#pixels) | How far across. |
| `y` | a [Pixels](#pixels) | How far down. |

## HalfwayReadData

A tile whose block is read halfway through.

| Value | Written as | What it is |
| --- | --- | --- |
| `column` | a whole number | Its column. |
| `row` | a whole number | Its row. |
| `block` | text | The block read. |

## IntroEggValues

What the data file of an intro egg gives it.

It has all a [RoomObjectValues](#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hatch_sound` | text | The sound of it hatching, by name. |
| `cry_sound` | text | The larva's cry. |
| `slime` | text | The effect of a drop of slime, by the data file of its timeline. |
| `slime_splash` | text | The effect of a drop of slime landing. |
| `shell` | a list, each text | The pictures of the pieces of its shell, one for each piece. |
| `shell_offset` | a [Point](#point) | Where the pieces of its shell lie from its place. |
| `shell_curve_updates` | a whole number | How many updates the pieces of its shell take to fly their curve. |

## IntroMotherBrainValues

What the data file of an intro mother brain gives it.

It has all a [EnemyValues](#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `ring` | text | The effect of a ring, by the data file of its timeline. |
| `small_explosion` | text | The effect of a small blast. |
| `big_explosion` | text | The effect of a big blast. |

## LeftEffectData

An effect left behind, and where.

| Value | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the timeline it plays. |
| `at` | a [Point](#point) | Where it is left, from the place of what leaves it. |

## PatchSequenceData

A change to a room's terrain made in steps.

| Value | Written as | What it is |
| --- | --- | --- |
| `steps` | a list, each a [PatchStepData](#patchstepdata) | Its steps, in order; at least one. |
| `delay` | a whole number; may be left out | How many updates pass before its first step; none when not given. |

## PatchStepData

One step of a change to a room's terrain.

| Value | Written as | What it is |
| --- | --- | --- |
| `patch` | text; may be left out | The patch applied. |
| `reverts` | text; may be left out | The patch taken back. |
| `updates` | a whole number; may be left out | How many updates it stands for; only the last step may stand for none. |
| `sound` | text; may be left out | The sound heard as it is made. |

## PixelFontData

A font drawn from a picture of its characters side by side, each in a cell of one size.

| Value | Written as | What it is |
| --- | --- | --- |
| `cell` | a [CellSizeData](#cellsizedata) | The size of each character's cell. |
| `characters` | text | The characters, in the order the picture holds them. |
| `picture` | text | The picture of the characters. |
| `capitals` | a [CapitalsData](#capitalsdata); may be left out | Where its capitals stand in their cells; none for a lettering with no H. |
| `line_height` | a whole number; may be left out | How far apart its lines lie; the height of a cell when not given. |
| `widths` | a list, each a whole number; may be left out | How wide each character is, in the order of characters, for a lettering whose letters are not all a cell wide: each still lies at the left of its own cell of the picture. A cell wide each when not given. |
| `kerning` | an object, each name with a whole number; may be left out | For a pair of letters spaced otherwise than a letter's width keeps, by the pair: how many pixels further apart, or nearer, the second lies. None when not given. |

## Pixels

An exact distance along one axis: whole pixels plus a fraction of a pixel. Gameplay positions, speeds and distances are made of these and never of floating-point numbers, so the same inputs always give the same result. The whole part counts pixels rightward or downward and may be negative. The fraction is always a non-negative part of one pixel on top of it, so minus a quarter of a pixel is whole -1 with a fraction of three quarters. In a data file it is written as a number of pixels, whose fraction is a whole number of fractions per pixelths: a number between those is rounded to the nearest, half away from zero.

## PlaceData

A place on the screen, or from a thing.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |

## PlacedWordsData

Words the game writes at a place on a screen: the words by name, and the lettering they are written in.

It has all a [PlaceData](#placedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `words` | text | The words, by the name the game's text files give them under. |
| `lettering` | text | The lettering they are written in, a font's data file. |
| `centred` | true or false | Whether the cartridge laid them in the middle of what they are written on: in a language laid out as another, they keep their middle where that one's words have it. |

## Point

A place or an offset in whole pixels: across, rightward, and down.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across, rightward. |
| `y` | a whole number | How far down. |

## ProjectileData

How a projectile behaves, as settings: each not given is the projectile's own default.

| Value | Written as | What it is |
| --- | --- | --- |
| `width` | a whole number; may be left out | How wide it is. |
| `height` | a whole number; may be left out | How tall it is. |
| `meeting_terrain` | one of [ProjectileTerrain](#projectileterrain); may be left out | What it does on meeting terrain or a solid. |
| `terrain_by` | one of [ProjectileTerrainBy](#projectileterrainby); may be left out | What of it meets terrain. |
| `ends_at_front` | true or false; may be left out | Whether it ends at the front of what stops it. |
| `standing` | one of [Standing](#standing); may be left out | Where it stands among what stands in the room. |
| `meeting_target` | one of [ProjectileTarget](#projectiletarget); may be left out | What it does on hurting a target. |
| `met_by_shot` | one of [ProjectileMetBy](#projectilemetby); may be left out | What happens to it met by the other side's shot. |
| `motion` | one of [ProjectileMoves](#projectilemoves); may be left out | How it moves. |
| `acceleration` | a [Pixels](#pixels); may be left out | How much speed it gains each update. |
| `speed_limit` | a [Pixels](#pixels); may be left out | The speed it gains no more than. |
| `diagonal_acceleration` | a [Pixels](#pixels); may be left out | How much speed it gains each update going corner to corner. |
| `terrain_shake` | a [RoomShakeData](#roomshakedata); may be left out | The shake of the room as it meets terrain. |
| `target_shake` | a [RoomShakeData](#roomshakedata); may be left out | The shake of the room as it meets a target. |
| `terrain_sound` | text; may be left out | The sound of it meeting terrain. |
| `delivers_hit` | true or false; may be left out | Whether it delivers its hit. |
| `meets_room_things` | true or false; may be left out | Whether it meets the room's things. |
| `hits_each_update` | true or false; may be left out | Whether it hits again on every update it touches. |
| `holds_no_place` | true or false; may be left out | Whether it holds no place among the launched things of the room. |
| `lasts_updates` | a whole number; may be left out | How many updates it lasts; none for as long as nothing ends it. |
| `view_margin` | a whole number; may be left out | How far outside the view it lasts. |
| `launch_delay_updates` | a whole number; may be left out | How many updates pass between its launch and its first move. |
| `view_margin_below` | a whole number; may be left out | How far below the view it lasts. |
| `picture` | text; may be left out | Its picture. |
| `picture_offset` | a [Point](#point); may be left out | Where its picture lies from its place. |
| `timeline` | text; may be left out | Its timeline, by its data file. |
| `falling_timeline` | text; may be left out | Its timeline while it falls. |
| `trail` | text; may be left out | The data file of what it leaves behind it as it flies. |
| `ending_effect` | text; may be left out | The effect it leaves as it ends. |
| `ending_effect_standing` | one of [Standing](#standing); may be left out | Where the effect it leaves stands. |
| `ending_effect_holds_place` | true or false; may be left out | Whether the effect it leaves holds a place among the launched things. |
| `ending_effect_stays_within` | a whole number; may be left out | How far within the view the effect it leaves stays. |
| `shot_timeline` | text; may be left out | Its timeline once shot. |
| `ending_burst` | text; may be left out | The burst it leaves as it ends. |
| `ending_sound` | text; may be left out | The sound it makes as it ends. |
| `ending_rumble` | a [RumbleData](#rumbledata); may be left out | The rumble the player feels as it ends, as its explosion is felt. |
| `drops` | a [DropTableData](#droptabledata); may be left out | What it leaves behind when it is destroyed. |

## ProjectileMetBy

What happens to a projectile met by the other side's shot.

| Word | What it is |
| --- | --- |
| `ignored` | Nothing: the shot passes it. |
| `destroyed` | It is destroyed. |
| `stops` | It stops the shot, which is spent on it, and stays as it was, taking nothing from it. |

## ProjectileMoves

How a projectile moves.

| Word | What it is |
| --- | --- |
| `straight` | In a straight line at its launch speed. |
| `accelerating` | In a straight line, gaining speed each update, once it has moved that update. |
| `homing` | Steering toward its target. |
| `still` | Not at all. |
| `falling` | Under gravity, which changes its speed each update once it has moved that update. |

## ProjectileTarget

What a projectile does on hurting a target.

| Word | What it is |
| --- | --- |
| `ends` | It ends. |
| `passes_through` | It passes through and can hurt others, but not the same one again. |
| `passes_through_and_rehits` | It passes through and can hurt the same one again once that one can be hit again. |
| `stays_through_all` | It passes through and meets the same one again on every update, and nothing a target answers its hit with ends it: not a dud, which the target shows each time, nor a hit taken in, nor a target that stops what passes through others. Only a target that turns it back does anything to it. |

## ProjectileTerrain

What a projectile does on meeting terrain or a solid.

| Word | What it is |
| --- | --- |
| `ends` | It ends. |
| `ends_and_hits` | It ends and delivers its hit to the terrain it met. |
| `passes_through` | It passes through. |
| `passes_through_and_hits` | It passes through and still delivers its hit to the terrain it crosses. |
| `bounces` | It bounces off. |

## ProjectileTerrainBy

What of a projectile meets terrain.

| Word | What it is |
| --- | --- |
| `body` | All it covers, tried at every pixel of its way: anything solid in it stops it, and so does the room's edge. |
| `middle` | Its middle point alone, tried once for each way it moves, where the move ended: it moves the whole of its speed across and its middle is tried, then, if that did not stop it, the whole of its speed down and its middle is tried again. So a fast one passes what it steps over, and one that is stopped ends where the move left it, inside what it met. Its width and height are only what targets and solids meet. Outside the room nothing stops it, and a way out of the room does. |
| `front_edge` | The edge it leads with, tried once for each way it moves, where the move ended: it moves the whole of its speed across and its leading side is tried, then, if that did not stop it, the whole of its speed down and that side is tried. It is stopped only when every tile the edge lies in stops it (`Terrain.MeetShotEdge`), its hit lands on every tile the edge reached whether it is stopped or not, and it is tried once more where it was launched, before it first moves: going right and down whichever way it will go, but for one launched straight left. Outside the room nothing stops it, and a way out of the room does. It cannot bounce. |
| `leading_side` | The side it leads with, tried once for each way it moves, where the move ended: it moves the whole of its speed across and that side is tried, then, if that did not stop it, the whole of its speed down. Any tile the side lies in that stops a body stops it (`Terrain.StopsEdge`), and it comes to rest against that tile on whole pixels, unless that would put it back behind where the move began. So one launched with its body in a ceiling and its leading side clear falls out of the ceiling. It cannot bounce. |

## ProjectileTrailData

What a projectile leaves behind it as it flies: a missile its smoke, a beam its sparkles.

| Value | Written as | What it is |
| --- | --- | --- |
| `first_after` | a whole number | On which of its updates it leaves the first. |
| `every` | a whole number | How many updates pass from one to the next. |
| `steps` | a list, each a [ProjectileTrailStepData](#projectiletrailstepdata) | What it leaves while each step of its timeline shows, in the timeline's order. |

## ProjectileTrailStepData

What a projectile leaves behind it while one step of its timeline shows.

| Value | Written as | What it is |
| --- | --- | --- |
| `leaves` | a list, each a [LeftEffectData](#lefteffectdata) | Each thing left; none for a step that leaves nothing. |

## ReactionDamage

How much of a hit's damage a reaction lets through: a share of it, times over over. It is written as a word for the shares that have one, "none", "half", "full" and "double", and otherwise as the whole number of times the damage is taken.

## ReactionData

What a hit of some kinds does to what it hits.

| Value | Written as | What it is |
| --- | --- | --- |
| `kinds` | a list, each text | The kinds of hit the reaction answers. |
| `damage` | a [ReactionDamage](#reactiondamage); may be left out | How much of the hit's damage is taken; all of it when not given. |
| `status` | text; may be left out | The status the hit puts the target into; none when it puts it into none. |
| `status_when` | one of [StatusWhen](#statuswhen); may be left out | When the status is put on; always when a status is named and this is not given, never when none is. |
| `status_updates` | a whole number; may be left out | How many updates the status lasts. |
| `unhittable_updates` | a whole number; may be left out | How many updates the target cannot be hit again after the hit. |
| `status_unhittable_updates` | a whole number; may be left out | How many updates the target cannot be hit again after the hit puts it into the status. |
| `passes` | true or false; may be left out | Whether the hit passes through the target. |
| `swallows` | true or false; may be left out | Whether the target takes the hit in. |
| `touches` | true or false; may be left out | Whether the reaction is to touching the target rather than to a shot. |

## RoomObjectValues

What the data file of a room object gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `scene` | text; may be left out | The scene a thing placed by this file is made from (definition data); none for values no thing is placed by. |
| `colliders` | an object, each name with a [Box](#box); may be left out | The sizes of its colliders, each by its name; as its scene sizes them when not given. |
| `picture_offset` | a [Point](#point); may be left out | Where its pictures lie from its place. |
| `timelines` | an object, each name with a [TimelineData](#timelinedata); may be left out | Its timelines, each by its name. |

## RoomShakeData

A shake of the room.

| Value | Written as | What it is |
| --- | --- | --- |
| `strength` | a whole number | How hard the room is thrown about. |
| `updates` | a whole number | How many updates it lasts. |
| `way` | one of [ShakeWay](#shakeway); may be left out | The way the room is thrown; across when not given. |
| `reach` | one of [ShakeReach](#shakereach) | What of the room is thrown about. |

## RumbleData

A rumble felt in the player's hands.

| Value | Written as | What it is |
| --- | --- | --- |
| `strength` | one of [RumbleStrength](#rumblestrength) | How hard it is felt. |
| `updates` | a whole number | How many updates it lasts. |

## RumbleStrength

How hard something is felt in the player's hands: a controller's weak motor or its strong one.

| Word | What it is |
| --- | --- |
| `light` | Light: the weak motor, as a missile's explosion is felt. |
| `heavy` | Heavy: the strong motor, as a super missile's, a power bomb's and the escapes' explosions are felt. |

## ScatterData

A box things are scattered about in, at places drawn at random.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across its corner lies. |
| `y` | a whole number | How far down its corner lies. |
| `across` | a [DigitFieldData](#digitfielddata) | The digits of the draw that place a thing across from the corner. |
| `down` | a [DigitFieldData](#digitfielddata) | The digits of the draw that place a thing down from the corner. |

## ScreenScroll

How one screen of a room lets the view in.

| Word | What it is |
| --- | --- |
| `closed` | The view is kept out of it. |
| `open` | The view may show it, and may rest with its bottom at the screen's bottom. |
| `open_aligned_to_top` | The view may show it, and rests with its top at the screen's top. |

## ScriptedEnemyValues

What the data file of an enemy whose behaviour is a mod's code gives it.

It has all a [EnemyValues](#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `code` | text | The file of code that behaves for it, by its path in the mod. |
| `numbers` | an object, each name with a number; may be left out | The numbers its code asks for, each by its name. |
| `poses` | an object, each name with a [ColliderPoseData](#colliderposedata); may be left out | The poses its code has it take, each by its name. |

## ScriptedObjectValues

What the data file of a thing in a room whose behaviour is a mod's code gives it.

It has all a [RoomObjectValues](#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `code` | text | The file of code that behaves for it, by its path in the mod. |
| `numbers` | an object, each name with a number; may be left out | The numbers its code asks for, each by its name. |

## ShakeReach

What of a room a shake throws about. The player is never thrown.

| Word | What it is |
| --- | --- |
| `tiles` | The room's tiles alone. |
| `tiles_and_backdrops` | The room's tiles and its backdrops. |
| `everything` | The room's tiles, its backdrops, and what its enemies have launched and left. |
| `backdrops_and_things` | The room's backdrops, and what its enemies have launched and left; its tiles stay still. |

## ShakeWay

The way a shaking room is thrown about.

| Word | What it is |
| --- | --- |
| `across` | From side to side. |
| `down` | Up and down. |
| `both` | Both at once, corner to corner. |

## ShotData

A kind of shot something fires: the hit it delivers and the projectile that carries it.

| Value | Written as | What it is |
| --- | --- | --- |
| `code` | text; may be left out | The file of code that behaves for its projectile, by its path in the mod, in place of a scene; none for one the game's own behaves for. |
| `damage` | a whole number | The damage it does. |
| `kinds` | a list, each text; may be left out | The kinds of hit it carries; contact alone when not given. |
| `speed` | a [Pixels](#pixels); may be left out | How fast it is launched. |
| `sound` | text; may be left out | The sound of it being fired. |
| `scene` | text; may be left out | The scene of its projectile; the plain projectile when not given. |
| `projectile` | a [ProjectileData](#projectiledata); may be left out | How its projectile behaves. |

## SlopeAnchor

Which edge of its tile a slope's solid part is measured from.

| Word | What it is |
| --- | --- |
| `bottom` | From the tile's bottom: a floor. |
| `top` | From the tile's top: a ceiling. |

## Standing

Where something stands among what stands in a room, against the player: which of them is drawn over the other, whenever each came into the room. Each is one of the room's depths (`RoomDepth.Of`); things of one standing are drawn in the order they stand in the room. An enemy's data names its own ("standing"), written as "in_front", "far_behind" and so on.

| Word | What it is |
| --- | --- |
| `rearmost` | Behind everything else standing in the room. |
| `far_behind` | Behind the things that are simply behind the player. |
| `behind` | Behind the player: where a thing stands unless it says otherwise. |
| `just_behind` | Behind the player and in front of everything else behind them. |
| `in_front` | In front of the player. |
| `frontmost` | In front of the player and of everything else in front of them. |
| `hindmost` | Behind everything standing in the room, the rearmost of it too, whenever each came into the room: where something launched lies that the room's own things are all drawn over. |
| `foremost` | In front of everything standing in the room, the frontmost of it too, whenever each came into the room: where something launched lies that is drawn over all the room's own things, which is where what is launched and left lies when nothing says otherwise. |
| `topmost` | In front of everything standing in the room and of everything launched and left in it, whenever each came into the room, and of every tile of the room, those drawn in front of its things too: where something launched lies that is drawn over what the other side launches in front too, and over the wall it bursts against. |

## StatusWhen

When a reaction puts its target into its status.

| Word | What it is |
| --- | --- |
| `never` | Never: the reaction has no status. |
| `always` | On every such hit. |
| `instead_of_dying` | Only when the hit would otherwise kill, and the target is not already under the status with time of it left: the target takes the status afresh and lives. One whose status's time has run out, on the turn that still holds it, takes it again, as the cartridge's lethal ice beam freezes an enemy whose freeze clock reads nought. |

## TerrainLayoutData

A room's terrain: its tiles, row by row, each a letter of its legend.

| Value | Written as | What it is |
| --- | --- | --- |
| `tile_size` | a whole number | The size of a tile, in pixels. |
| `tiles` | an object, each name with a [TileData](#tiledata) | The kind of tile each letter stands for. |
| `rows` | a list, each text | Its rows of tiles, each a letter a tile. |
| `patches` | an object, each name with a [TerrainPatchData](#terrainpatchdata); may be left out | Its patches, each by its name. |
| `backdrop` | text; may be left out | The colour behind it, as six hexadecimal digits. |
| `halfway` | a list, each a [HalfwayReadData](#halfwayreaddata); may be left out | The tiles whose blocks are read halfway through. |
| `graphics` | text; may be left out | Its graphics. |

## TerrainPatchData

A change to a layout's tiles in one place.

| Value | Written as | What it is |
| --- | --- | --- |
| `column` | a whole number | The column of its corner. |
| `row` | a whole number | The row of its corner. |
| `rows` | a list, each text | Its rows of tiles, each a letter a tile. |

## TileData

A kind of tile a layout's letter stands for.

| Value | Written as | What it is |
| --- | --- | --- |
| `kind` | one of [TileKind](#tilekind) | What kind of tile it is. |
| `picture` | text; may be left out | Its picture. |
| `solid` | a list, each a whole number; may be left out | For a slope, how many pixels are solid in each column of its width. |
| `from` | one of [SlopeAnchor](#slopeanchor); may be left out | For a slope, the edge its solid columns are measured from; the bottom when not given. |
| `share` | a whole number; may be left out | For a slope, the 256ths of a move along it that get through; all when not given. |
| `holds` | text; may be left out | For a slope that holds things up by their middle, "middle". |
| `step` | a whole number; may be left out | For a slope, the pixels of each step its shape is cut in; 1 when not given. |
| `block` | text; may be left out | For a block, the data file of its kind. |
| `width` | a whole number; may be left out | For a block, how many tiles wide it is; 1 when not given. |
| `height` | a whole number; may be left out | For a block, how many tiles tall it is; 1 when not given. |
| `pictures` | a list, each text; may be left out | For a tile that moves as it is looked at, its pictures in turn. |
| `updates` | a whole number; may be left out | For a tile that moves as it is looked at, how many updates each picture shows. |
| `lights` | true or false; may be left out | Whether its glow lights the room about it. |
| `seen` | text; may be left out | Its picture to a revealing ability. |
| `continues` | a list, each a whole number; may be left out | For an open tile that continues another, its two steps, across and down, to that tile. |

## TileKind

What a tile of terrain is.

| Word | What it is |
| --- | --- |
| `empty` | Nothing: open space. |
| `solid` | Solid all through. |
| `slope` | Sloped ground, solid below or above its surface. |
| `block` | A reactive block, whose rules are its block type's. |

## TilePlaceData

Where a small picture lies in a sheet of them.

| Value | Written as | What it is |
| --- | --- | --- |
| `column` | a whole number | Its column. |
| `row` | a whole number | Its row. |

## TimelineData

A timed sequence of pictures and cues, as a data file writes it.

| Value | Written as | What it is |
| --- | --- | --- |
| `steps` | a list, each a [TimelineStepData](#timelinestepdata) | The steps, in order. |
| `loops_to` | a whole number; may be left out | The step played after the last one; none when the timeline ends there. |
| `offset` | a [Point](#point); may be left out | Where the top-left corner of each picture lies from the place of the thing shown; none for where the thing puts them. |

## TimelineStepData

One step of a timeline: the picture shown, for how long, and the cues it gives.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text; may be left out | The picture shown, by its path; none when the thing shows nothing for the step. |
| `updates` | a whole number | How many updates the step lasts. |
| `cues` | a list, each text; may be left out | The cues the step gives as it begins; none when it gives none. |
| `offset` | a [Point](#point); may be left out | Where the picture lies from the timeline's own offset, for a picture that moves about as the timeline plays. |
| `pictures` | a list, each text; may be left out | The pictures of the parts of a thing drawn in parts, in place of one picture. |
