# Rooms

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](../making-mods.md)

A room is the file `rooms/<area>/<room>.room`: its own settings, and `things`, everything that stands in it, each by a name of its own.

Beside the settings of its kind, every thing may give `at`, its place in pixels from the room's top left corner, `[across, down]`; `parts`, the things that stand on it, written as `things` is; and `visible`, whether it is shown.

## Kinds

What a room itself is made of, each named by `kind`. A thing of the kind `group` is nothing of itself, and holds `parts`.

| Kind | Settings | What it is |
| --- | --- | --- |
| `actor_visual` | [ActorVisual](#actorvisual) | Shows an actor: the picture gameplay selects, which way it faces, whether it is flashing or tinted. It only shows. Nothing here advances gameplay, and gameplay never reads anything back from it. |
| `backdrop` | [Backdrop](#backdrop) | One layer drawn behind or in front of a room: a picture that may scroll more slowly than the room, as distant scenery does. It affects nothing in play. A picture may have beside it the part of it that lies in front of the things standing in the room, as a tile's may: the picture stays whole where it is, and that part is drawn again at its own depth (backdrop in front), over the room's things and the tiles behind them. |
| `backdrop_wave_effect` | [BackdropWaveEffect](#backdropwaveeffect) | A room effect that waves the rows of what lies behind the room: its backdrops read their pictures a pixel or so further on from one row to the next, by a table gone round a row at a time, as what lies behind water wavers below its surface and what lies behind lava and acid sways with the heat. It plays the steps of its data file (backdrop wave steps): each step shows for its updates and the next draws the table a row further up, or further down. Like every room effect it is stepped before the player and the enemies act, and it affects play in no way. |
| `banded_backdrop` | [BandedBackdrop](#bandedbackdrop) | A backdrop whose picture slides sideways in bands of rows, each at its own speed, as the layers of a sky do. The picture lies in the room as its scroll share says, and every band of it is shown moved along by how far that band has drifted, in whole pixels, coming round again at the picture's width. Rows no band covers are shown where they lie. |
| `boiling_liquid` | [BoilingLiquid](#boilingliquid) | The look of a room's lava or acid (the experiment of #3999, in place of the cartridge's tiled pictures), a hot liquid that boils, in the colours of its own pictures (liquid, which it hides and follows: the liquid, its level and its moving stay the room's). Lava is thick molten rock: the original overlay's own colour, plain, added over what lies behind it as the original layer is, so what is under its surface (Samus wading in it) shows through, small bright bubbles rising through its top. Its surface lies nearly still, too thick to wave, stirring only in a small, slow swell: its bubbles break it, swelling into domes all along it and bursting, flinging glowing droplets up that arc and fall back. Acid is a seething liquid: what lies behind it seen through it, darkened and tinted by it, small bubbles fizzing up through it fast and popping in a froth along a bright surface. Both shine of themselves whatever the world's dark, and give off light from the surface: lamps just over it, spread along each stretch of it open to the air (each pool its own, one at the least), each casting the terrain's shadows as every light does, so the rock about it is lit on the faces turned to it, along their edges, and Samus with it, and shown in the room's air. With effects in depth switched off (in depth) the liquid shows its own pictures, as the cartridge's, and only the lights stand over it. Presentation alone: nothing of play reads it. |
| `boss_encounter` | [BossEncounter](#bossencounter) | What is special about a boss fight, kept apart from the boss. When the player enters its region it wakes the boss; when the boss is destroyed it records the defeat. It asks for no music: the music of a fight and of its end is the boss's own to ask for. It does not touch the room's barriers: they hold themselves shut on a condition about this fight's fact. The boss itself knows nothing of any of this. |
| `camera_zone` | [CameraZone](#camerazone) | One screen of a room, by where this node stands, as something that can be told how to let the view in. The screen's state is the room's (i scroll cells); this is the handle a trigger, a boss or a sequence tells: "close" keeps the view out; "open" opens the screen the way this zone opens it (opens to); "open_fully" and "open_to_top" open it one way or the other whatever the zone's own way. |
| `ceres_arrival` | [CeresArrival](#ceresarrival) | Samus set down in Ceres: she stands facing forward on a pad that, after a moment, lowers her a pixel at a time to the platform below, and then she is free to move. |
| `ceres_debris` | [CeresDebris](#ceresdebris) | Pieces of Ceres's ceiling coming down once Ridley has gone: every few updates one drops from the top of the room in a column chosen by chance, and breaks into dust where it lands. |
| `ceres_door_colours` | [CeresDoorColours](#ceresdoorcolours) | The colours Ceres's doors take once Ridley has gone. A door is given them as its room is set up, or, as a door that opens when the player is near stands open and unseen until it first looks about it, the moment it first shows a picture of its own: either way before it is ever seen. A door that was there while he left keeps the colours it had until the room is entered again. The colours are changed where the doors' pictures are drawn; no picture is kept twice. |
| `ceres_getaway` | [CeresGetaway](#ceresgetaway) | Ridley's getaway from Ceres and what follows it. Told to start as he leaves with the capsule, it shows him flying off over the turning floor toward the screen, throws Samus aside as he passes, and then begins the station's self-destruct: the warning comes up, the escape music starts, the words are typed out, and the countdown begins. The warning stays up, flashing, for as long as the room is there. In the VISOR HUD style the warning is light on Samus's visor, as the HUD is: the heading powers on as it comes up, and the words power on as they begin to be typed. Where he was killed instead (ceres ridley killed) nobody flies off, and it begins with the self-destruct. |
| `ceres_shaft` | [CeresShaft](#ceresshaft) | The elevator shaft of Ceres in its last moments. Once the way to the elevator has been blown open the whole shaft tilts, one way and then the other, slowly near each end of its swing; and when Samus stands on the elevator it takes her and her departure begins (ceres departure), the shaft tilting on beneath it. |
| `ceres_shaking` | [CeresShaking](#ceresshaking) | Ceres shaking itself apart: once its self-destruct has begun, the room is never still. Each time a shake dies away another starts, a light one, or now and then a short strong one, corner to corner. Each is felt in the player's hands, heavy, for as long as it lasts. |
| `colour_effect` | [ColourEffect](#coloureffect) | A room-wide change of colours over time: rock that glows, lights that flicker, lightning. It plays the steps of its data file, each showing some colours of the pictures it is shown on as other colours for a number of updates, on the room's terrain, its backdrops and whatever placed things it names. The colours are changed by a shader where the pictures are drawn; no picture is kept twice. Like every room effect it is stepped before the player and the enemies act, shows its first step on its first update, and affects play in no way of its own. One active as the room is set up shows its first step's colours from then on, so that the room is never shown in its pictures' own colours while a door brings it in before its first update: East Cactus Alley's waterfalls showed green. |
| `crocomire_room_shaking` | [CrocomireRoomShaking](#crocomireroomshaking) | The wall of Crocomire's room rattling as his skeleton gathers itself behind it: while he rumbles there, the room's terrain is shown shifted up and down by as much as he says. |
| `dachora_shaft_camera` | [DachoraShaftCamera](#dachorashaftcamera) | The view in the Dachora's room, drawn toward the shaft that drops from its top corridor: on every update the screen over the top of the shaft stands open, with the view's corner above and left of the shaft's bounds, the view is moved right a few pixels, and the player's next following starts from there. A screen open only with the view resting at its top does not move it. No screen is opened or closed by it. |
| `door` | [Door](#door) | A door of this game: a way out of a room that knows what the cartridge's door knows of the passage through it, each fact of its own side alone. Samus is carried through by door transition mode, which reads the door she leaves by as it stands and the door she arrives at as the world's index gives it (authored door), so that a door may lead to any other the world's layout joins it to. One with no region and leading nowhere is a way in alone, as the foot of a sand fall is. |
| `dripping_water` | [DrippingWater](#drippingwater) | Water dripping from a ceiling, in place of the drips the cartridge draws there as blocks. Of the places the drips hung (drips file, written by the asset extractor beside the room's layout: the ceiling's tile edge each hung from) every other one drips, the first, the third and on, each at its own pace: the owner asked for half the drops, fewer and not slower (2026-12-03). There a bead of water swells, lets go and falls, faster as it falls, and splashes where it comes down on solid ground: a few droplets thrown up and out that fall back. A drip that hangs within rock falls clear of it first. The beads are lit by the room's lights, her visor's too, like anything in the room. How long each bead takes to swell is drawn from a generator of the effect's own, never the game's random number. With effects in depth switched off (in depth) no water drips, and the cartridge's drip blocks, which the file lists too, are drawn where they hung. Presentation alone: nothing of play reads it. |
| `entry_point` | [EntryPoint](#entrypoint) | A place in a room where play may begin, as at a save point or a landing: where the player is put, and, when it says so, where the view is put when play begins there. A room's exits and anything else with a place may be entered at too; this is for a place that is nothing else. |
| `escape_room` | [EscapeRoom](#escaperoom) | The escape as one of its rooms shows it: the room shakes with no length, harder and corner to corner for a moment now and then, and blasts and smoke go off all over what the camera shows. It goes on for as long as the room is there. A harder spell is the escape's own count (harder shake left): one the room before left goes on being counted here, the room shaking its own way meanwhile, and no chance of another is drawn until it is over. The shaking has no length only until something gives it one: indoors a shake started by anything else, a super missile against a wall, runs its length and leaves the room still, the harder spells then changing a shake that does not run; out of doors the length is taken from it again on every update, and the room shakes on with that shake's look. Each blast is felt in the player's hands, heavy, for as long as it goes off. |
| `escape_shaft_wall` | [EscapeShaftWall](#escapeshaftwall) | The wall of the old Tourian shaft that gives way in the escape. Told to "open", it leaves a small blast at the wall's middle, which its own timeline throws a little way by chance and sounds, and opens the wall's blocks. A trigger tells it as Samus passes the point the cartridge watches for. |
| `falling_spores` | [FallingSpores](#fallingspores) | Spores falling through a room as petals one by one (the experiment of #3999, in place of the cartridge's tiled spore pictures): the same little petals, cut from the overlay's own pictures (its look file, as an overlay effect reads it), each tumbling through its shapes as the pictures step, drifting down at the look's own drift (a little faster or slower each) and swaying from side to side, lying in the room or on the screen as the look says, drawn as the look blends and behind the room where it says so. Lying in the room, they fill all of it from the start and fall through it, from its bottom round to its top, so wherever the view goes they are already falling there; only those about the view are drawn. Where they start is chosen by a generator of the effect's own, never the game's random number. Presentation alone: nothing of play reads it. |
| `fireflea_darkness` | [FirefleaDarkness](#firefleadarkness) | The dark of a Fireflea room. The room's light comes from its Firefleas: it pulses gently, and each Fireflea that dies leaves the room darker, until with five gone it is as dark as it gets. It is told to "darken". |
| `gunship_landing` | [GunshipLanding](#gunshiplanding) | Samus arriving on Zebes in her gunship: as the room is entered that way, the ship is told to come down and land. |
| `heat_glow` | [HeatGlow](#heatglow) | The glow of a hot room's rock (the experiment of #3999): the rock's glowing colours, which the room's heat colour effects pulse, give off light. Each of those effects shows its colours on this as on the room's tiles (glows with). What glows of the room's tiles in an effect's colours the asset extractor works out once and writes beside the room's layout ("<layout>.<effect>.glow.png" for what lies in parts of tiles drawn behind the room's things, ".glow_front.png" for what lies in parts drawn in front); this loads them. The glow is drawn again over the tiles, added on and unshaded, each part at its own depth (behind what stands in the room, or in front of it with the tiles' front parts), so it shines whatever the world's dark; and its light, the glow softened on the graphics card (baked), falls on the rock about it and on Samus, and shows in the room's air. Each effect's glow pulses with how bright its step shows its colours against the pictures' own. A tile glows only while it shows what it showed as the room began: a block broken or taken away, or a tile a patch changes, glows no more, and its light goes with it, until it shows that picture again (a block grown back). What glows of the room's backdrops glows the same way: the extractor writes it beside a backdrop's picture ("<picture>.<effect>.glow.png", ".glow_front.png") where any of it glows, and it is drawn laid as the picture is, over it, its light thrown from where the picture lies, scrolling with it. Presentation alone: nothing of play reads it. |
| `heat_shimmer` | [HeatShimmer](#heatshimmer) | The shimmer of the air in a hot room (the experiment of #3999, in place of the cartridge's swaying of what lies behind the room), in two layers. Everything the room has drawn is seen through rising, wavering heat: it reads back what is already on the screen and draws it again a little bent, the bending drifting upward and stronger toward the display's bottom; what is laid over play (the HUD) is not bent. Behind the room, what lies behind it (its backdrop) wavers again, tighter and quicker, as the far air does through more of the heat, before the room's tiles are drawn over it. Each reads the screen as it stands at its own depth, the screen read again for the nearer layer. Presentation alone: nothing of play reads it. |
| `hidden_area` | [HiddenArea](#hiddenarea) | Parts of a room kept hidden on a display larger than the camera's view until the player has been in one of the places that reveal it, and shown for good from then on: for a secret the cartridge hides only by the edges of its screen, which a larger display would show. It covers what it hides with black, or, where black would stand out against what is about it, with a picture of the room's own repeated (cover, #4532), whatever the camera shows: what it hides is to lie where the cartridge's camera never goes before a place that reveals it is reached. Revealed while the room is played it fades away; found revealed as the room is entered, by progress, by where the player arrives or by what reveals it then (revealed when), it is not there at all. Its revealing is remembered in progress by its name, so it stays shown however the room is left and come back to. With nothing that reveals it, it is never revealed: what lies past the room's edges, which the cartridge's camera never goes near, covered for good, with black over a thing that stands past an edge (Spikey Platforms Tunnel's shutter, #5338) or with the room's own tiles where the room goes on past them (East Ocean's ceiling, #5348). Presentation alone: nothing of play reads it. |
| `kraid_room_colours` | [KraidRoomColours](#kraidroomcolours) | The colours of Kraid's room once he is beaten: the room shows the colours his death's last fade ends on from the moment it is set up, so through the door's passage too, as the cartridge shows them as the room loads. |
| `lava_bubbling` | [LavaBubbling](#lavabubbling) | The bubbling of lava: every so many of the liquid's moves, while its surface lies within the room, one of the bubbling sounds is asked for, chosen by the number chance last gave, read and not drawn. It counts with the liquid's moves as each update opens, so it does not count while the room is held still. |
| `liquid` | [Liquid](#liquid) | A room's body of liquid: its surface level, its rise and fall, and the answer to "is this point under it". It applies no physics and no damage; the player and enemies ask it and act on the answer. It can be told to "rise" and "fall" between its two levels. It draws itself as its type says: a strip along its surface and a picture tiled under it, across the view. |
| `objective_barriers` | [ObjectiveBarriers](#objectivebarriers) | What bars the way to Mother Brain in a randomizer game with objectives: columns of wall in a frame inside her room's right door, one for each objective not done as the room is set up, the first one's nearest the door; with more objectives than columns all of them, until every objective is done. Map Rando's, of its room and its `mb_barrier_clear.asm`. |
| `opened_doorway` | [OpenedDoorway](#openeddoorway) | A doorway the cartridge has walled up, standing open from the room's setting up on, in a world that leads Samus through it: Mother Brain's way out before her death has opened it, and the first escape room's way back to her. Map Rando opens both (its `mb_left_entrance.asm` and `patch.rs`). |
| `overlay_effect` | [OverlayEffect](#overlayeffect) | A room-wide condition that may show as pictures laid over the whole view, tiled and drifting: fog, rain, falling spores. Like any room effect it may also do ongoing damage, and one given no look shows nothing: heat. It affects play in no other way. |
| `particle_rain` | [ParticleRain](#particlerain) | Rain on the surface of Zebes, as falling drops (the experiment of #3999, in place of the cartridge's tiled rain picture): streaks in two sheets, a nearer one fast and bright and a further one slower and fainter, driven a little sideways by the wind, which now and then gusts and swings them for a moment, falling through the room across whatever the display shows; and a third far off, behind the room (distant rain). A drop that comes down onto solid ground stops there and splashes: a few droplets thrown up and out that fall back. The drops are lit by the room's lights like anything else in it. Where they start is chosen by a generator of the effect's own, never the game's random number. It falls always while always when holds (the beginning, #4331), and otherwise as the session's weather has it (weather); the room has it only where it may rain (never in the escape). With rain switched off (in depth) the rain overlay's own pictures show, while cartridge when holds, as on the cartridge. Presentation alone: nothing of play reads it. |
| `real_fog` | [RealFog](#realfog) | Fog filling a room (the experiment of #3999, in place of the cartridge's tiled fog picture), or a low haze lying over its floors, in the look of haze look, anchored in the room so it stays where it is as the view moves. It lies over everything, what a room keeps hidden too, and takes none of the room's lights, whose shadows would show in it. With fog switched off (in depth) the overlay's own pictures show, and a low haze, which the cartridge has not, shows nothing. Presentation alone: nothing of play reads it. |
| `real_water` | [RealWater](#realwater) | The look of a room's water (the experiment of #3999, in place of the cartridge's tiled water pictures): what lies behind the water seen through it, bent by its moving, losing the colours the water has not more the deeper it lies, with a net of light gathered by the surface playing on it near the top, what lies above mirrored faintly just under the surface, and a surface that swells in slow waves, drawn as a fine bright line with glints running along it. It takes no light itself: it draws again all that lies behind it, Samus and what stands in front of her too, and a light on it would fall on all of that alike; a lamp's beam shows in the water as it does in air (air light), at the depth it is thrown at, which the water shows through. It is not darkened twice by the world's dark. It takes its colours from the water's own picture and draws from the water's surface to the bottom of the display. The water itself (the liquid placed beside it with its own number), its level and its rising and falling, stays the room's liquid's, which it hides and follows. Presentation alone: nothing of play reads it. |
| `relay` | [Relay](#relay) | Something placed in a room that turns one word into what the room does about it. Things that only know that something has happened to them (a door that has been come in by, an escape that has begun) tell a relay a word, and its rules say what follows: which patch of terrain changes. It holds no behaviour of its own, and a word none of its rules is for is a mistake. |
| `rising_liquid_quake` | [RisingLiquidQuake](#risingliquidquake) | The quake of rising lava and acid: on every update the room's liquid, where it is one of these, waited to move or moved, the room's shake is kept going and, unless the room's quakes are silent, the quake's rumble is heard in its own uneven rhythm. |
| `room_watch` | [RoomWatch](#roomwatch) | A watch kept on a room: once what it waits for is true, it records the facts it names and is done. The Metroid rooms of Tourian are remembered as cleared this way, and Zebes wakes when a room's guard has been killed. |
| `samus_eaters` | [SamusEaters](#samuseaters) | The plants of Brinstar that seize Samus: each is a block of the room's terrain, in a floor or a ceiling. When she comes into one, level with it, it holds her where she is and chews, hurting her at each bite, and then lets her go and stays shut a while before it can seize her again. It holds her by the whole pixel: she moves as she would on each update and is put back at the pixel she is held at, keeping whatever part of a pixel her own move left her, as the cartridge's plant writes her position and leaves her subposition alone. |
| `screen_closed_to_display` | [ScreenClosedToDisplay](#screenclosedtodisplay) | One screen of a room, by where this node stands, closed to the display alone as the room is set up, until it is told to "open" (close to display): for what the cartridge never shows before the player reaches it, which a display wider than the camera's view would. The camera, and play with it, go by the room's own screens as the cartridge's do; only what the display shows beyond the camera's view keeps out of this one. Presentation alone: nothing of play reads it. |
| `screen_shown_from_top` | [ScreenShownFromTop](#screenshownfromtop) | One screen of a room, by where this node stands, whose top the display keeps at its own top while the camera's view rests in it (show from top), for as long as the room is played: for a screen in which the camera lets its view rest lower than in the screen beside it, where a display taller than the camera's view would follow the view down as it comes in and up again as it leaves, though the display could show the whole of both from one place. The camera, and play with it, go by the room's own screens as the cartridge's do. Presentation alone: nothing of play reads it. |
| `screen_shown_to_display` | [ScreenShownToDisplay](#screenshowntodisplay) | One screen of a room, by where this node stands, shown to the display alone though closed to the camera (show to display), for as long as the room is played: for a room whose camera keeps to one screen at the room's edge, where a display wider than the camera's view would stand about that screen and show nothing past the room's edge; it shows the screen beside it instead, and keeps the room's edge at its own. The camera, and play with it, go by the room's own screens as the cartridge's do. Presentation alone: nothing of play reads it. |
| `scripted_sequence` | [ScriptedSequence](#scriptedsequence) | A sequence of a room that is a mod's code, which the room's file places as `scripted_sequence`: it starts as any sequence does, and is played by the code it names. |
| `shaktool_path` | [ShaktoolPath](#shaktoolpath) | The watch kept on Shaktool's room until its path has been cleared. From its second update on, on every update: while a power bomb of Samus's explodes it opens every screen of the room to the view, each held to its top, so that she can follow what the blast has dug out; and once her place is past the far end of the path it is done, which records that the path was cleared, and the room is as cleared from her next visit. In a randomizer game she may come in at the far end, and it is done once she has come as far as the path's beginning, as Map Rando has it (its `shaktool.asm`): the cartridge would have it done where she stands, with nothing dug. |
| `speed_booster_lavaquake` | [SpeedBoosterLavaquake](#speedboosterlavaquake) | The lava that chases Samus out once she has the Speed Booster. Entering the hall from the Speed Booster's room with it, the lava will rise once its wait is over; once she has run far enough left it waits no longer, and at each of three lines she passes it is brought up to a height and made faster. When she has passed them all the lava has been outrun, and it never comes again. |
| `surface_emission` | [SurfaceEmission](#surfaceemission) | A thing whose surface gives off light (the experiment of #3999): its picture, as its visual shows it now, drawn again over itself unlit and added on, at the picture's own depth and with the world's dark undone for it, so its surface shines whatever the dark (only what its emission map shows, where the picture has one beside it: a door's cap, not the band behind it), over the part drawn in front of the room's things too; and a light cast from all of it, shaped as the picture spread out and softened, in the picture's own colour, that shows in the room's air about it too. It follows its visual from picture to picture and goes dark while the visual shows nothing, or while its thing is dark (i darkened). No other light falls on the picture. Presentation alone: nothing of play reads it. |
| `terrain` | [Terrain](#terrain) | A room's tile grid. It owns every tile's collision, the state of every block, and the drawing of its tiles. The layout is an asset the room names; a room scene never stores its tiles. Terrain does not know the player, enemies or weapons: it is told a rectangle touched it or a hit landed on it, and answers from its tiles' and blocks' rules. |
| `tiles_beside` | [TilesBeside](#tilesbeside) | What lies beside a room past its edges, shown on a display wider than the camera's view: another room's look, its backdrop and then its tiles, drawn where that room lies beside this one, within the areas it shows. For a room the cartridge draws as running through others, narrower than the display, whose sides would otherwise be black: The Toilet, a tube through the rooms of Maridia, shows the rock of the rooms it passes on either side. It reads the other room's layout and set of graphics, and draws its tiles as they lie in it, still, whatever that room's state in play. Presentation alone: nothing of play reads it. |
| `tourian_statue_hall` | [TourianStatueHall](#tourianstatuehall) | The hall of the golden statue at the way into Tourian. The eyes of each of its four guardians glow and dim in turn. A guardian whose boss has been beaten is let go, one at a time: its eyes go out, a light gathers at them and bursts into sparks that fall into the water, its spirit rises out of the room, and it turns grey for good. When all four are grey the statue sinks, shaking the room, and the way down is open from then on. The sinking is played as each update opens, before the update's random number is drawn, as the cartridge played it; the rest with the room's sequences. |
| `trigger` | [Trigger](#trigger) | A region that tells one thing to do one thing when the player enters it, optionally only while a condition holds. One can instead fire as the room is entered at a named entry point. It holds no logic of its own. |
| `tube_ride` | [TubeRide](#tuberide) | The ride through Maridia's tube, update for update as the cartridge's. It starts as Samus comes in by one end's door. While it plays she is held still, as she came in: her own update does not run. At the end of each update the room puts her on the tube's middle line and moves her by the ride's speed through the terrain, and then the speed gains unless that would take it past the fastest. The door at the far end takes her as any door does. |
| `turning_floor` | [TurningFloor](#turningfloor) | A backdrop that can be turned and brought nearer or farther about a point: a floor seen from above, or a whole room's picture that tilts. Whatever is placed under it as a child turns with it, so a part of the floor that changes its picture is a visual under it. It is level and at its own size until it is told otherwise. Whether it is cut at its room is the floor's own (cut at room): the tilting Ceres shaft is not, and fills the display past its terrain's one screen, the room's area taking in what it covers (covers); Ceres Ridley's floor is, drawn only within the room's terrain however it is turned. A screen that shows one by itself draws all of it. In the lighting experiment a room's floor is the picture of its rock (the Ceres shaft's walls and ledges, Ridley's floor): its rock takes the room's light as the tiles' does (terrain light, read where the pixel lies with the floor level), its open part, behind, none. |
| `typed_warning` | [TypedWarning](#typedwarning) | A warning typed out across the screen a letter at a time, as when a self-destruct begins. Its typing begins the update after it is started. Once it is all there and the wait after its last letter has passed, what is listed is told so; the words stay written for as long as the room does. A second wording, in the languages that have one, is put up once the typing has gone on a while, and stays as the words do. |
| `view_floor` | [ViewFloor](#viewfloor) | A height the view's top is kept at or below for as long as this holds: once the view has followed the player each update, it is brought down to here if it stands higher. Told to "release", it holds no more; told to "hold", it holds again. |
| `widened_doorway` | [WidenedDoorway](#wideneddoorway) | A way out too low to stand in, made as high as a doorway from the room's setting up on, in a world that leads Samus in by it on foot: either end of the ball tunnel between Main Street and Mt. Everest, where she would come to stand in the rock. Map Rando's rooms have both so (sm-json-data's `h_EverestMorphTunnelExpanded`). |
| `zebes_departure` | [ZebesDeparture](#zebesdeparture) | Samus leaving Zebes: told to start once her gunship has left the planet, it lets the screen go dark over the room, which is still shaking itself apart, and then the ending follows. |

Whatever else stands in a room names its `definition`: [the kinds made from one](data.md#definitions).

## Room

One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour.

| Setting | Written as | What it is |
| --- | --- | --- |
| `area` | text | The name of the area the room is in as authored; empty for a room on no map. Play reads where the world's layout puts the room (place), of which this is the template. |
| `map_cell` | `[across, down]` | The map cell of the room's top-left corner as authored, the template of place's. |
| `map_cells` | a list, each `[across, down]` | The cells of its area's map that are the room's own, from map cell: those it is drawn in, which go with it wherever the world's layout puts it. Empty for a room on no map, or one whose every cell another room holds, as a room lying over another does. |
| `map_cell_size` | `[across, down]` | The width and height of one map cell, in room pixels. |
| `versions` | an object, each name with a [RoomVersion](#roomversion) | The room's versions, in order; the first whose condition holds is used. Empty for a room with one version. |
| `rules` | an object, each name with a [MomentRule](#momentrule) | What follows the moments of this room (moment rule), each by its name, in order; after them come the rules of every room (rules). |
| `status_updates` | an object, each name with a whole number | How many updates a status lasts in this room, by the status's name, in place of what the hit that gave it says. A status not listed lasts as long as the hit says. |
| `player_in_view` | `[across, down]` | Where in the view the player is kept: how many pixels from its left edge while they face right, and while they face left. The room's own until something says otherwise for a while (keep player in view at). |
| `hides_below_view_rest` | true or false | Whether a display taller than the camera's view shows nothing lower than the view itself can reach: for a room that hides something in the rows of a screen the view rests short of. Elsewhere the display shows them. |
| `priority_screens` | a list, each `[across, down]` | The room's screens, by column and row, whose closing wins over another's on a display wider than the camera's view: where an open stretch is narrower than the display and it must show a closed screen on one side or the other, it shows the side without one of these while they are closed (shown view). Not the cartridge's, whose screen is no wider than its view: Parlor's hidden area at its top left, closed beside its shaft, over the screens its triggers close only to steer the camera. |
| `shown_against_right` | true or false | Whether a stretch of the room narrower than a wide display, that reaches the room's right edge, is shown against the display's right edge, not in its middle (shown view): for a door on the room's right edge reached by a way too narrow to fill the display, which stays at the display's edge as Samus goes to it and through it (Big Pink's door to the Spore Spawn Farming room, #5191). Not the cartridge's, whose screen is no wider than its view. |
| `shown_against_bottom` | true or false | Whether a stretch of the room shorter than a tall display, that reaches the room's bottom, is shown against the display's bottom, not about its middle (shown view): for a way along the room's bottom too short to fill the display, which would otherwise show past the room's bottom, where there is nothing (the Landing Site's passage to its lower left door, #5184). Not the cartridge's, whose screen is no taller than its view. |
| `shown_across_from_middle_row` | true or false | Whether what a wide display shows across is read from the row of screens the middle of the camera's view is in alone, not from every row the view is in (shown view): for a way under a floor whose row of screens opens differently from the row above it, which the view straddles, so that a jump lifting the view's top into the row above does not slide the display sideways (West Ocean's way under the ground, #5349). Not the cartridge's, whose screen is no wider than its view. |
| `shown_against_left` | true or false | Whether a stretch of the room narrower than a wide display, that reaches the room's left edge, is shown against the display's left edge, not in its middle (shown view), as shown against right is at the right: for a door on the room's left edge, which stays at the display's edge as Samus comes in by it (the Pillar Room, #5375). Not the cartridge's, whose screen is no wider than its view. |
| `view_above_while_rising` | a whole number | How many pixels above the player the view's top makes for while they move up. |
| `view_above_otherwise` | a whole number | How many pixels above the player the view's top makes for while they move any other way. |
| `view_held` | true or false | Whether the view stays where the room holds it and does not follow the player. |
| `view_held_at` | `[across, down]` | Where the view's top-left corner stands in a room that holds it. |

## ActorVisual

Shows an actor: the picture gameplay selects, which way it faces, whether it is flashing or tinted. It only shows. Nothing here advances gameplay, and gameplay never reads anything back from it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture shown before gameplay selects one, as a path within the assets tree; empty for none. |
| `picture_offset` | `[across, down]` | Where the picture's top-left corner lies from the actor's origin, in whole pixels. |
| `front_under_caps` | true or false | Whether the part of its picture drawn in front of the room's things lies under the doors' caps there, as a Draygon cannon's sparks do, which the cartridge draws behind the cap beside them. |
| `lit_as_one_body` | true or false | Whether it is lit as one body with its thing's other pictures wherever it is drawn: drawn in front of the player, it is still lit all over, not about its outline alone. Kraid's head, arm and foot, drawn over Samus as the cartridge draws them, are lit as his body behind her is; lit about their outlines, his head showed a flat shade against his body, flashing grey where his body flashed white. Botwoon's head, drawn in front of the room's things once out of its hole, took none of her visor's light and flashed grey. |

## Alcoon

An Alcoon: a fire-breather that hides below the floor. When Samus comes near, it leaps up out of its hiding place, lands, and paces back and forth, stopping to breathe three fireballs at her when she is in front of it. Once it has paced far enough from where it hides, it hops back down.

It has all a [Enemy](#enemy) has.

## Atomic

An Atomic: a spinning ball of energy that closes on Samus a little each update, across and up or down alike. Nothing in the room stops it.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `spin` | text | The timeline of the way it spins. |
| `speed` | a number | How far it closes on Samus along each axis each update, as a number of pixels. |

## BabyMetroid

The giant Metroid of Tourian. When Samus comes into its room the room closes behind her. It falls on a Sidehopper and drains it, then turns on her: it hovers, then chases, clamps on and drains her nearly to nothing, slowing her as it does. Then it knows her. It lets go, hovers at her shoulders, stays near her a while as she gets up, and flies off. Shots and a spinning Samus only push it about.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `victim` | the name of a thing in the room | The Sidehopper it feeds on. |
| `told_of_room` | a list, each the name of a thing in the room | What is told "close" as its room closes and "open" as it opens again. |
| `attack_music` | text | The music of its attack, by name. |
| `afterward_music` | text | The music once it has let Samus go, by name. |
| `arena_left` | a whole number | How far across the room its arena starts, in pixels; it wakes once the view's left edge is at or left of this, and puts the view's left edge there as it does. |

## BabyTurtle

A Baby Turtle: it crawls back and forth near where it was placed, over its mother's shell while she sleeps. Samus can stand on it; stood on, it hides in its shell, and stood on again while hiding it spins away across the room. Bumped from the side it turns round, and its mother wakes.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `mother` | the name of a thing in the room | Its mother. |

## Backdrop

One layer drawn behind or in front of a room: a picture that may scroll more slowly than the room, as distant scenery does. It affects nothing in play. A picture may have beside it the part of it that lies in front of the things standing in the room, as a tile's may: the picture stays whole where it is, and that part is drawn again at its own depth (backdrop in front), over the room's things and the tiles behind them.

| Setting | Written as | What it is |
| --- | --- | --- |
| `glows_red_as_shown` | true or false | Whether it glows red as its colour effects show it (red as shown): what lies behind the escape's rooms flashing red, which shines red in a flash through the world's dark. |
| `picture` | text | The layer's picture, as a path within the assets tree. |
| `scroll_share` | `[across, down]` | How much of the view's scrolling the layer follows: 1 scrolls with the room, 0 stays still on screen. |
| `moving_file` | text | The data file of the pictures the layer steps through, as a path within the assets tree; empty for a layer that shows its one picture. It lists the whole picture as it is shown by turns ("pictures") and how many updates each is shown ("updates"), counted as a room's moving tiles are, so the two keep time. |
| `shines` | true or false | Whether it shines through the world's dark (the experiment of #3999), as what gives off light does: the open sky over the escape, flashing red, the light of the scene. Otherwise it is darkened as everything is. |
| `darkens_room` | true or false | Whether the picture is not shown behind the room but taken from the colours of the room it lies behind: its tiles, what stands in it and the colour behind everything are darkened by it, and where it has nothing they are as they are. The cartridge shows a background so where a room's effect lays the background behind the room with the effect's own picture, as its waterfall rooms do (the Colosseum's waterfalls). The room draws such a layer over itself (taken from room); no part of it is drawn again in front of the room's things. |
| `repeats` | true or false | Whether the picture repeats to fill the room. |
| `lies_at` | `[across, down]` | Where the layer's picture lies in the room, in pixels. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## BackdropWaveEffect

A room effect that waves the rows of what lies behind the room: its backdrops read their pictures a pixel or so further on from one row to the next, by a table gone round a row at a time, as what lies behind water wavers below its surface and what lies behind lava and acid sways with the heat. It plays the steps of its data file (backdrop wave steps): each step shows for its updates and the next draws the table a row further up, or further down. Like every room effect it is stepped before the player and the enemies act, and it affects play in no way.

It has all a [RoomEffect](#roomeffect) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `wave_file` | text | The data file of its wave. |

## BandedBackdrop

A backdrop whose picture slides sideways in bands of rows, each at its own speed, as the layers of a sky do. The picture lies in the room as its scroll share says, and every band of it is shown moved along by how far that band has drifted, in whole pixels, coming round again at the picture's width. Rows no band covers are shown where they lie.

It has all a [Backdrop](#backdrop) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `bands_file` | text | The data file of its bands, as a path within the assets tree. |

## Barrier

A solid object with health that only certain damage wears down, or that opens when told to. It stands wherever something must be got through and knows nothing about exits. Door caps, gates, shutters, breakable walls and the shell around a held item are all barriers with different settings. It can be told to "open" and "close", and can tell others when it opens.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `held_shut_by` | a [condition](names.md#conditions) | A condition that holds the barrier shut while it is false; null when nothing does. |
| `held_open_by` | a [condition](names.md#conditions) | A condition that holds the barrier open while it is true, from the room's setting up on: it stands open, nothing remembered and no one told, showing its "held_open" look over and over. The condition is looked at each time that look has played through: no longer held, the barrier plays its "let_go" look, standing open still until a step of that shuts it. Null when nothing holds it open. A door's cap that does not shut behind the player until something has happened is held so. |
| `shuts_once_clear` | true or false | Whether one let go (held open by) waits to be shut until the player is clear of where it stands, so that it never shuts on them. |
| `comes_back` | `never`: It stays open.; `after_passing`: It closes once the player has gone through and is clear of it.; `next_setup`: It is closed again when its room is next set up.; `at_once`: It never opens: a hit that would open it only tells whom it tells, every time. A switch. | What an open barrier does. |
| `remembered` | `open`: Already open.; `plain`: Closed, but as a plain barrier any hit opens and no condition holds shut. | How the barrier is set up once it has been opened and remembered. |
| `plain_once` | text | The fact that, once recorded, has it set up plain, as one opened and remembered so (plain); empty for none. |
| `tells_when_opened` | a list, each the name of a thing in the room | The things told when it opens. |
| `tells_what` | text | What they are told. |
| `closes_behind_entry` | text | The entry point of its room whose use has it stand open as the room is set up and close behind the player: arriving there they have come through it, and it plays its "closing_behind" look, open and letting through until the step of that look that shuts it. One that is open anyway stays open. Empty for none. |
| `opens_when_near` | a whole number | How near the player must come, in whole pixels both across and down from where it stands, for it to open by itself; it closes again once they are farther. Zero for one that does not. One held shut stays shut however near they are. It does not look on every update: it looks each time the look it rests in, shut, held shut or open, has played through, and the look that follows is played from that very update. As its room is set up it stands open and unseen; looking for the first time it stays so, or is shut at once with no closing shown, or, held shut, shows itself shutting. |

## Beetom

A Beetom: a small leech. Far from Samus it idles, crawls and hops about by chance; near her it lunges. One that reaches her clings on and saps her energy, riding with her until she has shaken it off by changing what she holds down often enough, or has frozen it. She keeps full control all the while.

It has all a [Enemy](#enemy) has.

## BoilingLiquid

The look of a room's lava or acid (the experiment of #3999, in place of the cartridge's tiled pictures), a hot liquid that boils, in the colours of its own pictures (liquid, which it hides and follows: the liquid, its level and its moving stay the room's). Lava is thick molten rock: the original overlay's own colour, plain, added over what lies behind it as the original layer is, so what is under its surface (Samus wading in it) shows through, small bright bubbles rising through its top. Its surface lies nearly still, too thick to wave, stirring only in a small, slow swell: its bubbles break it, swelling into domes all along it and bursting, flinging glowing droplets up that arc and fall back. Acid is a seething liquid: what lies behind it seen through it, darkened and tinted by it, small bubbles fizzing up through it fast and popping in a froth along a bright surface. Both shine of themselves whatever the world's dark, and give off light from the surface: lamps just over it, spread along each stretch of it open to the air (each pool its own, one at the least), each casting the terrain's shadows as every light does, so the rock about it is lit on the faces turned to it, along their edges, and Samus with it, and shown in the room's air. With effects in depth switched off (in depth) the liquid shows its own pictures, as the cartridge's, and only the lights stand over it. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `liquid` | the name of a thing in the room | The liquid whose look it is. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## BombTorizoHand

The statue hand that holds an item out to Samus, on the cartridge the Bombs. Once crumbles when holds it crumbles away piece by piece, and when the last piece has gone Bomb Torizo wakes.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `crumbles_when` | a [condition](names.md#conditions) | What has it crumble: that Samus has the Bombs, or in a randomizer game that she has taken what it holds. |

## BossEncounter

What is special about a boss fight, kept apart from the boss. When the player enters its region it wakes the boss; when the boss is destroyed it records the defeat. It asks for no music: the music of a fight and of its end is the boss's own to ask for. It does not touch the room's barriers: they hold themselves shut on a condition about this fight's fact. The boss itself knows nothing of any of this.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `boss` | the name of a thing in the room | The boss. |
| `size` | `[across, down]` | The width and height of the region that starts the fight, in pixels; its top-left is where the encounter stands. |

## Botwoon

Botwoon: a serpent that lives in a wall full of holes. It weaves out of one hole and into another along set paths, its long body following exactly where its head went, and now and then stops with its head out to spit a fan of acid at Samus. Only its head can be hurt. As it weakens it moves and spits faster. Killed, it falls to the floor piece by piece, and the wall it lived in crumbles.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `told_when_wall_falls` | a list, each the name of a thing in the room | The things told as the first row of its wall crumbles, so that the view may go on past it. |
| `wall_falls_message` | text | What they are told. |
| `victory_music` | text | The music that plays once it is dead, by name. |

## Boulder

A Boulder: it hangs out of sight until Samus passes below and ahead of it, then drops, bounces a few times, each lower than the last, and rolls on, gathering speed, until it breaks against a wall. Some break on their first landing, and some roll from the start.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `trigger_height` | a whole number | How far below it Samus may be, in pixels, and still set it off. |
| `trigger_reach` | a whole number | How far ahead of it across Samus may be, in pixels, and still set it off. |
| `drop_height` | a whole number | How far above where it is placed it hangs, in pixels, before it drops. None, and it rolls from the start. |
| `rolls` | `left`: Toward the room's left edge.; `right`: Toward the room's right edge. | The way it rolls. |
| `breaks_on_landing` | true or false | Whether it breaks the first time it lands rather than bouncing on. |

## Boyon

A Boyon: a blob that rests until Samus comes near across, and then bounces straight up and down on the spot for as long as she stays near, always finishing the bounce it is in. It moves by whole pixels only.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `speed_multiplier` | a whole number | What its bounce curve is multiplied by. |
| `jump_height` | a whole number | How high its bounce carries it, in pixels. |
| `reach` | a whole number | How near across Samus must come, in pixels, for it to bounce. |

## Bull

A Bull: a floating bag of gas that waits a moment, takes aim at Samus, and drifts toward where she was, gathering speed; once she is well off its line it slows to a stop and starts again. A shot that cannot hurt it knocks it away the way the shot was going. Nothing in the room stops it.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `acceleration_interval` | a whole number | How many updates pass between one gain of speed and the next. |
| `deceleration_interval` | a whole number | How many updates pass between one loss of speed and the next. |
| `maximum_speed` | a number | The speed at which it stops gathering more, as a number of pixels. |

## Cacatac

A Cacatac: a cactus that shuffles back and forth along a floor or a ceiling and, now and then by chance, stops to throw its spikes out in five directions.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `on_ceiling` | true or false | Whether it hangs from a ceiling. |
| `starts_stopped` | true or false | Whether it starts stopped, and stays so until an attack sets it shuffling. |
| `travel_distance` | a whole number | How far to each side of where it starts it shuffles, in pixels. |
| `speed` | a number | How far it shuffles each update, as a number of pixels. |

## CameraZone

One screen of a room, by where this node stands, as something that can be told how to let the view in. The screen's state is the room's (i scroll cells); this is the handle a trigger, a boss or a sequence tells: "close" keeps the view out; "open" opens the screen the way this zone opens it (opens to); "open_fully" and "open_to_top" open it one way or the other whatever the zone's own way.

| Setting | Written as | What it is |
| --- | --- | --- |
| `opens_to` | `closed`: The view is kept out of it.; `open`: The view may show it, and may rest with its bottom at the screen's bottom.; `open_aligned_to_top`: The view may show it, and rests with its top at the screen's top. | How the screen stands once told to "open". |
| `told_at_setup` | text | What the zone is told as the room is set up, for a screen something present in the room starts otherwise than its layout has it; empty for nothing. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## CeresArrival

Samus set down in Ceres: she stands facing forward on a pad that, after a moment, lowers her a pixel at a time to the platform below, and then she is free to move.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `pad_timeline` | text | The pad's look, by the data file of its timeline: it flickers. |
| `platform_timeline` | text | The look of the platform she is lowered to, by the data file of its timeline. |
| `pad` | the name of a thing in the room | The pad's visual, in the room. |
| `platform` | the name of a thing in the room | The platform's visual, in the room. |
| `covers` | the name of a thing in the room | The floor's own platform, which its platform covers until she lands: not shown while it plays. |

## CeresDebris

Pieces of Ceres's ceiling coming down once Ridley has gone: every few updates one drops from the top of the room in a column chosen by chance, and breaks into dust where it lands.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `light_piece` | text | The light piece, by the data file of its shot. |
| `dark_piece` | text | The dark piece. |

## CeresDoorColours

The colours Ceres's doors take once Ridley has gone. A door is given them as its room is set up, or, as a door that opens when the player is near stands open and unseen until it first looks about it, the moment it first shows a picture of its own: either way before it is ever seen. A door that was there while he left keeps the colours it had until the room is entered again. The colours are changed where the doors' pictures are drawn; no picture is kept twice.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `colours_file` | text | The data file of the change of colours, place by place. |
| `doors` | a list, each the name of a thing in the room | The doors of the room. |

## CeresElevatorDoor

The blocked way to Ceres's elevator. It stands shut until the station's self-destruct has begun; then it is blown apart, blast after blast, and once it is gone the shaft is free to tilt and the elevator to take Samus. While it is whole, and again once it is gone, it keeps the elevator's platform and the room's glow flickering.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `floor` | the name of a thing in the room | The shaft's picture, whose platform and glow it keeps flickering. |
| `platform_pictures` | a list, each text | The platform's two pictures. |

## CeresGetaway

Ridley's getaway from Ceres and what follows it. Told to start as he leaves with the capsule, it shows him flying off over the turning floor toward the screen, throws Samus aside as he passes, and then begins the station's self-destruct: the warning comes up, the escape music starts, the words are typed out, and the countdown begins. The warning stays up, flashing, for as long as the room is there. In the VISOR HUD style the warning is light on Samus's visor, as the HUD is: the heading powers on as it comes up, and the words power on as they begin to be typed. Where he was killed instead (ceres ridley killed) nobody flies off, and it begins with the self-destruct.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `floor` | the name of a thing in the room | The floor he flies off over. |
| `capsule_pictures` | a list, each text | The capsule's pictures as it tumbles, in order. |
| `wing_pictures` | a list, each text | His wings' pictures as they beat, in order. |
| `wing_leftovers_file` | text | The data file of what each of his wings' pictures leaves behind as it is drawn, in the order of wing pictures: under "stride_updates", the lengths of the pictures of Samus's stride at the pace the cartridge never wrote (leftover stride pace); empty for none. |
| `size_tints` | a list, each by Godot's editor alone: a room's file cannot hold it | The floor's tint at each whole size it is shown at, from nearest to farthest; empty for none. |
| `getaway_sound` | text | The sound of him leaving, by name. |
| `heading_words` | text | The data file of the warning's heading: its words, placed on the screen. |
| `message` | text | The warning's words, by their name in the game's words. |
| `layout_folder` | text | The folder, within the assets tree, of the files that say how each warning is laid out: the "font" its words are typed in, where their first letter's cell lies ("x", "y"), how many updates each letter takes ("updates_per_letter"), how many letters at the start are followed by the next at once ("undelayed_letters"), how many letters appear for each sound ("letters_per_sound"), the sound of a letter appearing ("letter_sound"), and its "second_wordings", each under a name with the "languages" it is shown in and its "pictures", each with where it goes. |
| `subtitle` | text | The warning's second wording, shown beneath a moment into the typing; by its name in the warning's layout, empty for none. |
| `alarm_colours` | a list, each by Godot's editor alone: a room's file cannot hold it | The colours the warning flashes through, in order; empty for none. |
| `told_when_countdown_begins` | a list, each the name of a thing in the room | The things told "start" as the countdown begins: the room's shaking, say. |
| `escape_music` | text | The music of the escape, by name. |

## CeresShaft

The elevator shaft of Ceres in its last moments. Once the way to the elevator has been blown open the whole shaft tilts, one way and then the other, slowly near each end of its swing; and when Samus stands on the elevator it takes her and her departure begins (ceres departure), the shaft tilting on beneath it.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `floor` | the name of a thing in the room | The picture of the shaft, which is what tilts. |
| `centre` | `[across, down]` | The point the shaft tilts about, in the room. |
| `steam` | a list, each the name of a thing in the room | The room's vents of steam, which are shown tilted with Samus. The cartridge tilts nothing else that stands in the shaft: its doors are drawn where they stand. |
| `landing_room` | text | The room play goes on in once she has left, by its scene. |
| `landing_entry` | text | The entry point she arrives at there. |

## CeresShaking

Ceres shaking itself apart: once its self-destruct has begun, the room is never still. Each time a shake dies away another starts, a light one, or now and then a short strong one, corner to corner. Each is felt in the player's hands, heavy, for as long as it lasts.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `reach` | `tiles`: The room's tiles alone.; `tiles_and_backdrops`: The room's tiles and its backdrops.; `everything`: The room's tiles, its backdrops, and what its enemies have launched and left.; `backdrops_and_things`: The room's backdrops, and what its enemies have launched and left; its tiles stay still. | What of the room its shakes throw about. |

## Choot

A Choot: it rests until Samus comes near across, waits a moment, springs straight up, and then floats back down like a leaf, swinging from side to side, to where it started. Nothing in the room stops it.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `falling_path` | text | The way it floats down, by the name of one of its falling paths. |
| `pattern_loops` | a whole number | How many swings of its path it floats down through; its spring carries it that high. |
| `jump_delay` | a whole number | How many updates it waits, once Samus is near, before it springs. |

## ChozoStatue

A Chozo statue that comes to life. It sits with a hand held out; when Samus comes down onto the hand as a ball, and what it waits for has happened, it wakes. One kind closes its hand on her and carries her off across the room, its feet breaking through what they tread on, and sets her down. The other lowers the room's liquid. Nothing hurts it and it hurts nothing; it is solid.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `wakes_when` | a [condition](names.md#conditions) | What must be true for it to wake when Samus drops into its hand; null when nothing need be. |
| `armed_when` | a [condition](names.md#conditions) | What must be true for its hand to notice her at all; null when nothing need be. |
| `records_fact` | text | The fact recorded when it wakes; one whose fact is already recorded has done its work. Empty for none. |
| `records_use` | text | The fact of its having been used, recorded when it wakes, which changes nothing of it: it wakes again on another visit. Empty for none. |
| `opened_as_it_takes_her` | a list, each the name of a thing in the room | The screens of its room it opens to the view as its hand takes her, so that the view may follow where it carries her. |
| `opened_to_top_as_it_takes_her` | a list, each the name of a thing in the room | The screens it opens then with the view aligned to their top. |
| `shut_as_it_frees_her` | a list, each the name of a thing in the room | The screens it shuts to the view as it gives her back her freedom. |
| `opened_to_top_as_it_frees_her` | a list, each the name of a thing in the room | The screens it opens then with the view aligned to their top. |

## ColourEffect

A room-wide change of colours over time: rock that glows, lights that flicker, lightning. It plays the steps of its data file, each showing some colours of the pictures it is shown on as other colours for a number of updates, on the room's terrain, its backdrops and whatever placed things it names. The colours are changed by a shader where the pictures are drawn; no picture is kept twice. Like every room effect it is stepped before the player and the enemies act, shows its first step on its first update, and affects play in no way of its own. One active as the room is set up shows its first step's colours from then on, so that the room is never shown in its pictures' own colours while a door brings it in before its first update: East Cactus Alley's waterfalls showed green.

It has all a [RoomEffect](#roomeffect) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `steps_file` | text | The data file of its steps. |
| `on_terrain` | true or false | Whether it is shown on the room's terrain. |
| `on_backdrops` | true or false | Whether it is shown on the room's backdrops. |
| `on_things` | a list, each text | The things placed in the room, by the names of their nodes, whose visuals it is shown on as well. |
| `ends_when` | a [condition](names.md#conditions) | When it ends by itself: asked as each of its updates begins, from the update after it shows its first step. Never, when null. |
| `restarts_while` | a [condition](names.md#conditions) | While this holds the effect shows its first step anew on every update: asked as each of its updates begins, from the update after it shows its first step, once it is known not to have ended. Never, when null. |

## Corpse

The husk of a creature the giant Metroid has drained. It is solid, and lies as it fell until something disturbs it: Samus coming to rest against it, after a moment, or at once a shot, a bomb or her touch. Then it crumbles to dust, row by row, and is gone.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `dust_from` | `[across, down]` | Where its dust rises from, from its middle, in pixels. |

## Covern

A Covern: a ghost of the Wrecked Ship. Unseen, it watches how Samus moves; when she has stood still for a while, or kept one course for a moment, it appears ahead of her, flickering in, bobs there for a time, able to hurt and be hurt, and fades away again.

It has all a [Enemy](#enemy) has.

## Crawler

A crawler: it follows the surface it is on, round every corner, and does nothing else. The Zoomers, the Zeela, the Sova, the Sciser, the Zero and the Viola are all this scene with their own data files. One that pursues turns toward Samus when it is free to; a hard enough shake of the room makes any of them let go and fall.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_on` | `below`: The surface is beneath it: a floor.; `right`: The surface is to its right: a wall.; `above`: The surface is above it: a ceiling.; `left`: The surface is to its left: a wall. | The side the surface it starts on is on. |
| `presses_left` | true or false | Whether it starts pressing left, not right: the way it crawls along a floor or ceiling, or the wall it presses into. |
| `presses_up` | true or false | Whether it starts pressing up, not down: the way it crawls along a wall, or the ceiling it presses into. One placed pressing away from its surface turns about until it finds something to cling to, as on the cartridge. |
| `crawl_speed` | a number | How far it crawls each update, as a number of pixels; zero to stay put until it has fallen and landed once. |

## Creature

A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain.

It has all a [RoomObject](#roomobject) has.

## Crocomire

Crocomire: a great beast that cannot be hurt, only driven back. It lumbers toward Samus, spitting fire, and she can never get past it. A shot in its open mouth knocks it back a step or more; driven far enough it steps onto a bridge that gives way and drops it into acid, where it thrashes and melts. Its skeleton then comes down the river, bursts through the spike wall behind Samus, and falls apart.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `corpse` | true or false | Whether this is the skeleton a room where it has been beaten shows: dead and still. |
| `bridge_crumble_patches` | a list, each text | The terrain patches that crumble the first blocks of the bridge as it steps onto it, in order. |
| `bridge_collapse_patch` | text | The terrain patch that takes the bridge away. |
| `spike_wall_patch` | text | The terrain patch the room is left with once its skeleton has broken through the spike wall. |
| `fight_music` | text | The music of the fight, by name, which starts as Samus nears the wall its skeleton breaks through. |
| `tension_music` | text | The music while its skeleton comes down the river, and once it is over, by name. |

## CrocomireRoomShaking

The wall of Crocomire's room rattling as his skeleton gathers itself behind it: while he rumbles there, the room's terrain is shown shifted up and down by as much as he says.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `crocomire` | the name of a thing in the room | Crocomire. |

## Dachora

The Dachora, the bird that shows Samus the shinespark. It stands until she comes near, blinks at her, and then runs: back and forth along its corridor, faster and faster until it glows; at the foot of the shaft it crouches, gathers itself and shoots straight up to the ceiling, then falls and runs again.

It has all a [Creature](#creature) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_facing` | `left`: Toward the room's left edge.; `right`: Toward the room's right edge. | The way it faces to begin with. |
| `starts_within` | `[across, down]` | How near Samus must come for it to start, in pixels across and down. |
| `turns_back_at` | a whole number | How far across the room it turns back when running left, in pixels. |
| `shoots_up_at` | a whole number | How far across the room the foot of its shaft is, in pixels: running right, it shoots up from here. |
| `gravity` | a number | How fast things fall here, in pixels an update each update. |

## DachoraShaftCamera

The view in the Dachora's room, drawn toward the shaft that drops from its top corridor: on every update the screen over the top of the shaft stands open, with the view's corner above and left of the shaft's bounds, the view is moved right a few pixels, and the player's next following starts from there. A screen open only with the view resting at its top does not move it. No screen is opened or closed by it.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `shaft_top` | the name of a thing in the room | The camera zone over the top of the shaft. |
| `view_above` | a whole number | The view's top must lie above this, in the room's pixels, for it to be moved. |
| `view_left_of` | a whole number | The view's left edge must lie left of this for it to be moved. |
| `step_pixels` | a whole number | How far right the view is moved on each update it is moved, in pixels. |

## DeadSidehopper

The Sidehopper the giant Metroid feeds on. It is alive when Samus arrives, hopping across the room, and goes on hopping with the Metroid on its back; then the life drains out of it, its colour going a shade at a time, and it is a husk: solid, and crumbling to dust when Samus comes to rest against it, shoots it or touches it. One placed already dead is a husk from the start.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `already_dead` | true or false | Whether it is a husk from the start. |
| `wakes_when_view_left_of` | a whole number | It starts to hop once the view's left edge is left of this, in the room's pixels. |
| `terrain_from` | a whole number | Left of this, in the room's pixels, it hops through open air above a level floor; right of it, over the room's terrain. |
| `start_place` | `[across, down]` | Where it stands alive as its room is set up, in the room's pixels, wherever it was placed, as the cartridge puts its victim there; the level floor it hops on left of terrain from is at this height. |
| `living_half_height` | a whole number | How far its body reaches up and down from its middle while it lives, in pixels; drained, its colliders are the husk's. |
| `dust_from` | `[across, down]` | Where its dust rises from, from its middle, in pixels. |

## DeadTorizo

The husk of the Torizo that lies before Mother Brain. It is solid, and a great one: Samus brushing any part of it is pushed off and sets it crumbling, as a shot or a bomb does, and as her coming to rest against it does after a moment. As it crumbles it sinks, and a heap of sand gathers where it lay.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `dust_place` | `[across, down]` | Where its dust rises from, in the room's pixels; each puff a little further along. |

## Diver

A diver: it hangs still until Samus comes within reach to either side, winds up, and dives straight down, drifting toward her, until it meets the ground. There it burrows in, throws up a burst of debris, and is gone. The Skree and the Metaree are both this scene with their own data files.

It has all a [Enemy](#enemy) has.

## Door

A door of this game: a way out of a room that knows what the cartridge's door knows of the passage through it, each fact of its own side alone. Samus is carried through by door transition mode, which reads the door she leaves by as it stands and the door she arrives at as the world's index gives it (authored door), so that a door may lead to any other the world's layout joins it to. One with no region and leading nowhere is a way in alone, as the foot of a sand fall is.

It has all a [RoomExit](#roomexit) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `travel` | `right`: To the right.; `left`: To the left.; `down`: Downward.; `up`: Upward. | The way Samus travels through it, leaving by it. |
| `samus_step` | a number | How far Samus is moved along the way of travel on each update of the scroll as she arrives through it, in pixels. |
| `shows_tiles_through` | true or false | Whether its room's tiles are shown through the scroll of a passage through it, in the colours the passage leaves lit: so for every door but those of a room that shows only what stands in it through its doors. A passage shows tiles only when both its doors do. |
| `exchanges_explored_maps` | true or false | Whether leaving by it into another area exchanges the explored maps the cartridge keeps (kept explored maps): so for every door but the escape's from the Climb down into Tourian, which leaves the live map as it is. |

## Dragon

A Dragon: a seahorse that lives in lava. It waits below the surface, rises facing Samus, spits three fireballs that arc toward her side, waits, and sinks again. Its wings beat all the while, drawn as a second visual.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `listed_after_wing` | the name of a thing in the room | The enemy the room lists after its wing, written by the rooms' generator; empty where that place holds nothing the Godot room places. On the cartridge a hit on a part of a Dragon is carried onto the enemy listed right after that part: the body's onto its own wing, and the wing's onto this one. |

## Draygon

Draygon: the great crustacean of Maridia. After its brood has danced it swoops down across its chamber from either side, or swims slowly through spitting goop that sticks to Samus and slows her. A slowed Samus it seizes, carries to the middle, and spirals upward with, lashing her with its tail, until she struggles free. Its wall cannons fire all the while. Each hit makes its swoops steeper. If Samus grapples a broken cannon while it holds her, the current runs through them both and it takes far more than she does. Dead, it drifts to the floor, its brood gathers over it, and it sinks away.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `victory_music` | text | The music that plays once it lies still, by name. |

## DraygonCannon

One of the cannons in the walls of Draygon's chamber. Behind its shield only what its data lets through harms it: a few missiles, or one super missile. Draygon has it fire at Samus. Broken, it spits sparks: it hurts to touch, and a grapple beam takes hold of it and drains her for as long as she holds on, which is Draygon's undoing.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `which` | text | Which of the chamber's cannons it is, as Draygon's data names the cannon of each of its turns. |
| `starts_broken` | true or false | Whether it is already broken when Samus arrives. |
| `broken_patch` | text | The room's patch that makes its two blocks the spikes they are once it is broken. |

## DrippingWater

Water dripping from a ceiling, in place of the drips the cartridge draws there as blocks. Of the places the drips hung (drips file, written by the asset extractor beside the room's layout: the ceiling's tile edge each hung from) every other one drips, the first, the third and on, each at its own pace: the owner asked for half the drops, fewer and not slower (2026-12-03). There a bead of water swells, lets go and falls, faster as it falls, and splashes where it comes down on solid ground: a few droplets thrown up and out that fall back. A drip that hangs within rock falls clear of it first. The beads are lit by the room's lights, her visor's too, like anything in the room. How long each bead takes to swell is drawn from a generator of the effect's own, never the game's random number. With effects in depth switched off (in depth) no water drips, and the cartridge's drip blocks, which the file lists too, are drawn where they hung. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `drips_file` | text | The data file of the places the drips hang, in the room's pixels: the asset extractor's, beside the layout. |

## Elevator

An elevator, update for update as the cartridge's. Samus arms it by standing on the blocks it rests on; a press of its way on its next turn starts the ride. It then moves each turn with Samus held above it until her own step down meets the door of its shaft. In the room the ride reaches, the elevator there starts from where rides arrive, with Samus on it, and comes back to rest before she is let go, still facing forward. One whose door the world's layout leads nowhere, which the room walls up as it comes in, takes no ride: it would carry her into a shaft no door leaves.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `goes_down` | true or false | Whether it takes Samus down; otherwise up. |
| `arrives_at_y` | a whole number | The height in the room at which it stands as a ride arrives, in pixels. |
| `rests_on` | `[left, top, width, height]` | The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels. |
| `speed` | a number | How far it moves each update of a ride, as a number of pixels. |
| `holds_samus_above` | a whole number | How far above it Samus's middle is held, in pixels. |
| `departure_sound` | text | The sound of it setting off, by name. |
| `rest_sound` | text | The sound asked for as it comes to rest, by name. |

## Enemy

What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes.

| Setting | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file its values are read from (values). |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |
| `starts_facing` | `left`: Toward the room's left edge.; `right`: Toward the room's right edge. | The way it faces when its room is set up. |
| `always_active` | true or false | Whether it goes on behaving however far from the view it is. |
| `respawns_when_killed` | true or false | Whether another just like it takes its place after it is killed: once what it left behind, its death effect and its drop, has gone, and a pause after that. Such an enemy is never recorded as gone. Turned off while it lives, none takes its place. |
| `look` | text | The look it is drawn in where it is placed, for an enemy whose pictures come in one look for some rooms and another for others: the word its timelines' pictures are named with in place of look placeholder, as they are read. Empty for an enemy every room draws alike. |

## EntryPoint

A place in a room where play may begin, as at a save point or a landing: where the player is put, and, when it says so, where the view is put when play begins there. A room's exits and anything else with a place may be entered at too; this is for a place that is nothing else.

| Setting | Written as | What it is |
| --- | --- | --- |
| `places_view` | true or false | Whether play that begins here puts the view at view at; otherwise the view is put about the player. |
| `view_at` | `[across, down]` | Where the view's top-left corner is put, in the room's pixels, kept inside the room. |

## EscapeDachora

The Dachora trapped in the escape. It runs laps of its cell, faster once the acid has risen, and when Samus has blown the wall open it finishes its lap and runs out. Everything it does is in its timelines.

It has all a [Creature](#creature) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `low_tide_surface` | a whole number | The acid counts as low while its surface is at least this far down the room, in pixels. |

## EscapeEtecoon

One of the Etecoons trapped in the escape. Two run back and forth across their cell, more wildly once the acid has risen; the third waits by the wall. When Samus has blown the wall open they show their thanks and run out. None stands in her way: the cartridge's escaping animals ignore her, solid as they are set up.

It has all a [Creature](#creature) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `waits` | true or false | Whether it waits by the wall instead of running. |
| `starts_facing` | `left`: Toward the room's left edge.; `right`: Toward the room's right edge. | The way it runs to begin with. |
| `run_speed` | a number | How fast it runs, in pixels an update. |
| `low_tide_surface` | a whole number | The acid counts as low while its surface is at least this far down the room, in pixels. |

## EscapeRoom

The escape as one of its rooms shows it: the room shakes with no length, harder and corner to corner for a moment now and then, and blasts and smoke go off all over what the camera shows. It goes on for as long as the room is there. A harder spell is the escape's own count (harder shake left): one the room before left goes on being counted here, the room shaking its own way meanwhile, and no chance of another is drawn until it is over. The shaking has no length only until something gives it one: indoors a shake started by anything else, a super missile against a wall, runs its length and leaves the room still, the harder spells then changing a shake that does not run; out of doors the length is taken from it again on every update, and the room shakes on with that shake's look. Each blast is felt in the player's hands, heavy, for as long as it goes off.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `outdoors` | true or false | Whether the room is out of doors, where blasts come twice as often and go off only over scenery. |
| `shake_strength` | a whole number | How hard the room shakes. |
| `reach` | `tiles`: The room's tiles alone.; `tiles_and_backdrops`: The room's tiles and its backdrops.; `everything`: The room's tiles, its backdrops, and what its enemies have launched and left.; `backdrops_and_things`: The room's backdrops, and what its enemies have launched and left; its tiles stay still. | What of the room the shaking throws about. |
| `turns_harder` | true or false | Whether the shaking turns harder, corner to corner, for a moment now and then. |
| `starts_shake_afresh` | true or false | Whether the room, as it is set up, ends whatever harder spell the room before left. |
| `small_explosion_effect` | text | The effects of its blasts, by the data files of their timelines: a small blast, a puff of dust, smoke, a short cloud of dust and a big one. |
| `dust_puff_effect` | text | The effect of a puff of dust. |
| `smoke_effect` | text | The effect of smoke. |
| `short_dust_cloud_effect` | text | The effect of a short cloud of dust. |
| `big_dust_cloud_effect` | text | The effect of a big cloud of dust. |
| `small_explosion_sound` | text | The sound of a small blast, by name. |
| `smoke_sound` | text | The sound of smoke bursting out. |

## EscapeShaftWall

The wall of the old Tourian shaft that gives way in the escape. Told to "open", it leaves a small blast at the wall's middle, which its own timeline throws a little way by chance and sounds, and opens the wall's blocks. A trigger tells it as Samus passes the point the cartridge watches for.

| Setting | Written as | What it is |
| --- | --- | --- |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |
| `patch` | text | The patch of the room's terrain that opens the wall. |
| `blast_at` | `[across, down]` | The middle of the wall, where the blast is left before its timeline throws it. |
| `blast_shot` | text | The data file of its blast: one of the enemies' shots, whose own timeline throws it by chance and sounds it as it first plays. |

## Etecoon

One of the three Etecoons that show Samus the wall jump. It sleeps until she comes level with it, flexes, hops, and when she is near runs to the shaft and climbs it, kicking off one wall and then the other. At the top it hops in place to show how it is done; by its route, it may hop on for ever, run off on a long leap across the gap when Samus comes close, or come back down and climb again. Asleep or flexing, it does nothing while a door's passage lasts.

It has all a [Creature](#creature) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `route` | `run_left_to_teaching_start`: It runs left to where the lesson is given, hops four times, and goes back down to climb again.; `run_right_to_teaching_start`: It runs right to where the lesson is given, hops four times, and goes back down to climb again.; `teach_at_once`: It hops where it lands for as long as it is left to, and takes the long leap when Samus comes close. | What it does once it has climbed the shaft. |
| `first_teaching_x` | a whole number | How far across the room, in pixels, the first lesson is given. |
| `run_start_x` | a whole number | Where its runs to the right start their leaps. |
| `long_leap_middle_x` | a whole number | The middle of its long leap. |
| `long_leap_end_x` | a whole number | The end of its long leap. |
| `long_run_from_before` | a whole number | The furthest across it takes the long leap from. |
| `heard_from_samus_x` | a whole number | Samus hears it only when she is at least this far across the room. |
| `gravity` | a number | How fast things fall here, in pixels an update each update. |

## Evir

An Evir: a seahorse that bobs up and down in the water, facing Samus, and throws the spine ball it holds at her when she comes near. The ball is an enemy of its own, which grows back in the Evir's grip once it has flown far out of view. The Evir's arms are a second visual.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `bob_speed` | a number | How far it bobs each update, as a number of pixels. |
| `bob_updates` | a whole number | How many updates it bobs one way before turning back. |
| `first_bob_updates` | a whole number | How many updates its first bob lasts. Below nothing, the plain half of bob updates; the cartridge reads a number that belongs to another of the room's enemies, which a room gives here. |
| `spit` | text | The definition of its spine ball, a data file of the assets. |

## EvirSpit

An Evir's spine ball. It sits in the Evir's grip until Samus comes near across, flies straight at where she was, and once far out of view grows back in the grip.

It has all a [Enemy](#enemy) has.

## EyeDoorEye

The eye that guards an eye door. It stays shut until Samus comes near, then opens and watches her, spitting at her three times before it blinks; right in front of it, it keeps its lid down. Only missiles hurt it, and only while its lid is up: three, or one super missile, destroy it. Its door's cap is held shut for as long as it lives.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `destroyed_fact` | text | The fact recorded once it is destroyed; it is placed only while that is not recorded. |

## FaceBlock

A face block: a carved face in the rock that does nothing until Samus has the Morph Ball. From then on it glows, each with a glow of its own, and turns its eyes to her the first time she comes near on the side it watches. It is solid to her, a block wide and high; her shots and bombs take no notice of it and fly on, her grapple's line is stopped by it, and nothing harms it.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `trigger_distance` | a whole number | How near Samus must come, in pixels across and down, for it to look at her. |

## FakeKraid

The small Kraid that guards the way to the real one. It always faces Samus and shuffles to and fro, turning about at walls and every few steps; now and then it stops to spit two gobs in an arc, and all the while spikes fly from its belly, one row after another. Killed, it scatters what it drops.

It has all a [Enemy](#enemy) has.

## FallingSpores

Spores falling through a room as petals one by one (the experiment of #3999, in place of the cartridge's tiled spore pictures): the same little petals, cut from the overlay's own pictures (its look file, as an overlay effect reads it), each tumbling through its shapes as the pictures step, drifting down at the look's own drift (a little faster or slower each) and swaying from side to side, lying in the room or on the screen as the look says, drawn as the look blends and behind the room where it says so. Lying in the room, they fill all of it from the start and fall through it, from its bottom round to its top, so wherever the view goes they are already falling there; only those about the view are drawn. Where they start is chosen by a generator of the effect's own, never the game's random number. Presentation alone: nothing of play reads it.

It has all a [OverlayEffect](#overlayeffect) has.

## Fireflea

A Fireflea: a glowing insect that bobs up and down, or circles, lighting its room. Touching Samus hurts her and kills it; and each one that dies, however it dies, makes the room darker.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `circles` | true or false | Whether it circles; one that does not bobs up and down. |
| `radius` | a whole number | How far above and below where it starts it bobs, or how far from its middle it circles, in pixels. |
| `speed` | a number | For one that bobs: how far it moves each update, as a number of pixels. |
| `starts_upward` | true or false | For one that bobs: whether it starts by going up. |
| `turn_per_update` | a number | For one that circles: how far round it goes each update, in 256ths of a turn; negative goes the other way. |
| `darkens` | the name of a thing in the room | The room effect that is told to "darken" as it dies. |

## FirefleaDarkness

The dark of a Fireflea room. The room's light comes from its Firefleas: it pulses gently, and each Fireflea that dies leaves the room darker, until with five gone it is as dark as it gets. It is told to "darken".

It has all a [RoomEffect](#roomeffect) has.

## Fly

A fly: it wheels in a figure of eight until Samus comes near across, then dives at where she is, pulls out as it passes her height, climbs away for as long as it dived, and after a short rest may dive again. The Mellow, the Mella and the Maridia fly are all this scene with their own data files. Nothing in the room stops it.

It has all a [Enemy](#enemy) has.

## Fune

A Fune or a Namihe: a stone face in a wall that spits a fireball straight out across the room. A Fune spits on a steady beat; a Namihe spits whenever Samus is level with it.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `cooldown_updates` | a whole number | How many updates pass between its spits. None, and it waits for Samus to come level instead. |
| `level_distance` | a whole number | How near Samus's height must be to its own, in pixels, for one that waits for her to spit. |
| `launch_speed` | a number | How fast its fireball flies, as a number of pixels an update. |

## Gamet

A Gamet: a pipe bug that comes out five at a time. When Samus stands near and above their pipe all five rise to her height, spread out above and below one another, and fly off at her one after another. One of the five leads: it watches for Samus and sets the others off. Any that leaves the view is back in the pipe, and the five come out again only once all are back.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `leader` | the name of a thing in the room | The one that leads its five; empty for the leader itself. |
| `trigger_width` | a whole number | For the leader, how near across Samus must be, in pixels, to bring the five out. |
| `speed` | a number | How far it flies each update, as a number of pixels. |
| `spread_down` | a whole number | How far below where it stops rising it spreads out to, in pixels; above when negative, and nowhere when nothing. |
| `departure_wait` | a whole number | How many updates after it stops rising it flies off. |

## Gate

The downward gate: a barrier its switches open and shut, which holds one of the room's places for what its enemies launch while its column stands, as the cartridge's column is one of its enemies' shots. Shut as the room is set up, it takes a place, unless the player holds still what enemies launch then, as in indirect G-Mode, when the cartridge drops the column's shot; opening, it gives it back once its column has risen out of sight; shutting, it takes one as its column starts down after the open gate's wait. With no place free it holds none, and goes on as it would. It shows itself on its first turn (shown on first turn).

It has all a [Barrier](#barrier) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `rise_updates` | a whole number | The updates from the one it opens on to the one its column has risen out of sight: four blocks at a pixel an update. |
| `lower_delay` | a whole number | The updates from the one it starts to shut on to the one its column starts down: the open gate's wait. |

## Geega

A Geega: a pipe bug that flies out sideways. When Samus is in front of its pipe it waits a moment and flies out at her; as it nears her it dips and climbs back in one swoop, and flies on. Out of view, it is back in its pipe.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `speed` | a number | How far it flies each update, as a number of pixels. |

## GlassTube

The glass tube of Maridia. Only a power bomb harms it. Once one has gone off against it, the next thing Samus does starts it cracking: she is held where she is, the crack spreads, and the tube bursts into shards and bubbles, shaking the room. From then on it is broken for good and the water is in. The shards and bubbles are its own, and it stays until the last of them is gone: a shard flies out and then sinks, swaying along an arc; a bubble rises, and sways as it goes. Each draws a random number for where its sway starts as it begins to sway. A shard is shown on every update, and one the cartridge shows by turns at its own column and mirrored across the tube is shown at both at once: the owner's ruling, as Classic draws them after #2639. A shard is taken away once it is far enough below the view.

It has all a [RoomObject](#roomobject) has.

## GrowingShutter

A shutter that grows out of the wall, a section at a time, until it is four sections long. It waits for a set time or for Samus to come near, and then grows up or down. It is solid, and one growing upward lifts Samus when she stands on it; it pushes no one out of its way, up or down.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `wait_updates` | a whole number | How many updates pass before it grows; zero when it waits for Samus instead. |
| `waits_for_samus_within` | a whole number | How near Samus must come, in pixels across, for one that waits for her. |
| `grows_up` | true or false | Whether it grows upward, not downward. |
| `growth_speed` | a number | How fast it grows, in pixels an update. |

## Gunship

Samus's gunship. It hovers where it landed, bobbing. When she stands on its hatch and presses down it takes her in, refills everything she carries, asks whether to save, and lets her out again. Told to "land", it comes down out of the sky with her aboard. Once the escape has begun, taking her in is the end: it fires its engines and leaves the planet.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `told_when_away` | a list, each the name of a thing in the room | What is told to "start" once it has left the planet: the departure that follows it. |
| `save_question` | text | The question it asks once it has refilled her, by name, answered yes or no. |
| `saved_message` | text | The message shown once the game is saved, by name. |
| `saves_at` | text | The entry point a game saved in it resumes at: on the ship, with the view where the cartridge puts both as it loads a game saved there. |

## GunshipLanding

Samus arriving on Zebes in her gunship: as the room is entered that way, the ship is told to come down and land.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `gunship` | the name of a thing in the room | The gunship. |

## Hazard

A fixture that hits the player on contact and cannot be destroyed.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `size` | `[across, down]` | The hazard's width and height, in pixels; its top-left is where it stands. |
| `starts_within_updates` | a whole number | The most updates it stays out of sight, covering nothing, once the room is entered: it draws a number from 1 to this for the wait, stays out for that many of its turns, and is there on the next. Zero for one that is there at once. |

## HeatGlow

The glow of a hot room's rock (the experiment of #3999): the rock's glowing colours, which the room's heat colour effects pulse, give off light. Each of those effects shows its colours on this as on the room's tiles (glows with). What glows of the room's tiles in an effect's colours the asset extractor works out once and writes beside the room's layout ("<layout>.<effect>.glow.png" for what lies in parts of tiles drawn behind the room's things, ".glow_front.png" for what lies in parts drawn in front); this loads them. The glow is drawn again over the tiles, added on and unshaded, each part at its own depth (behind what stands in the room, or in front of it with the tiles' front parts), so it shines whatever the world's dark; and its light, the glow softened on the graphics card (baked), falls on the rock about it and on Samus, and shows in the room's air. Each effect's glow pulses with how bright its step shows its colours against the pictures' own. A tile glows only while it shows what it showed as the room began: a block broken or taken away, or a tile a patch changes, glows no more, and its light goes with it, until it shows that picture again (a block grown back). What glows of the room's backdrops glows the same way: the extractor writes it beside a backdrop's picture ("<picture>.<effect>.glow.png", ".glow_front.png") where any of it glows, and it is drawn laid as the picture is, over it, its light thrown from where the picture lies, scrolling with it. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `glows_with` | a list, each the name of a thing in the room | The room's heat colour effects, whose colours glow. |
| `throws` | true or false | Whether its light falls on what is about it; otherwise it shines on itself alone (Mother Brain's room's red lights). |
| `throw_strength` | a number | How strongly its light falls on what is about it. A few small lights (Tourian's throbbing red lights, #4337) throw theirs stronger than glowing rock, as their light, softened, is spread from so few pixels. |
| `glows_red_as_shown` | true or false | Whether it glows red as its effects show it (red as shown): the escape's red flashes, which turn the room's greys red, so that the room shines red in a flash and not between. Otherwise it glows in its pictures' own colours, as brightly as its effects show them. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## HeatShimmer

The shimmer of the air in a hot room (the experiment of #3999, in place of the cartridge's swaying of what lies behind the room), in two layers. Everything the room has drawn is seen through rising, wavering heat: it reads back what is already on the screen and draws it again a little bent, the bending drifting upward and stronger toward the display's bottom; what is laid over play (the HUD) is not bent. Behind the room, what lies behind it (its backdrop) wavers again, tighter and quicker, as the far air does through more of the heat, before the room's tiles are drawn over it. Each reads the screen as it stands at its own depth, the screen read again for the nearer layer. Presentation alone: nothing of play reads it.

It has all a [BackdropWaveEffect](#backdropwaveeffect) has.

## Hibashi

A Hibashi: a jet of flame that bursts up out of the lava, again and again, with a rest between. Only the flame itself hurts, so the part of it that hurts grows as the jet climbs.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `rest_updates` | a whole number | How many updates it rests between bursts. |

## HiddenArea

Parts of a room kept hidden on a display larger than the camera's view until the player has been in one of the places that reveal it, and shown for good from then on: for a secret the cartridge hides only by the edges of its screen, which a larger display would show. It covers what it hides with black, or, where black would stand out against what is about it, with a picture of the room's own repeated (cover, #4532), whatever the camera shows: what it hides is to lie where the cartridge's camera never goes before a place that reveals it is reached. Revealed while the room is played it fades away; found revealed as the room is entered, by progress, by where the player arrives or by what reveals it then (revealed when), it is not there at all. Its revealing is remembered in progress by its name, so it stays shown however the room is left and come back to. With nothing that reveals it, it is never revealed: what lies past the room's edges, which the cartridge's camera never goes near, covered for good, with black over a thing that stands past an edge (Spikey Platforms Tunnel's shutter, #5338) or with the room's own tiles where the room goes on past them (East Ocean's ceiling, #5348). Presentation alone: nothing of play reads it.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `hides` | a list, each `[left, top, width, height]` | What it hides until it is revealed, each a rectangle in the room's own pixels. |
| `reveals` | a list, each `[left, top, width, height]` | The places that reveal it when the player's middle is within one, each a rectangle in the room's own pixels. |
| `revealed_when` | a [condition](names.md#conditions) | What reveals it wherever the player is: true as the room is entered, the Climb's escape route, revealed from Mother Brain's defeat on, so that it is there already as Samus comes to it in the escape; or come true as the room is played, what lies above Spore Spawn, revealed as it is beaten. None for one revealed by its places alone. |
| `cover` | text | The picture it covers with, in the room's set of graphics (`{graphics}` in its path), laid again and again across what it hides from the room's corner, so its pattern keeps to the room's own; empty covers with black. |
| `cover_part` | `[left, top, width, height]` | The part of cover laid again and again: the whole picture where it has no size. |
| `cover_from` | `[left, top, width, height]` | Where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are (the Pit's shaft and chamber under its floor, #4554). None to cover with cover. |

## Hopper

A hopper: it crouches on a floor or hangs from a ceiling, then hops toward Samus, a small hop or a big one by chance, and settles before the next. The Sidehoppers and the Dessgeegas, large and small, are all this scene with their own data files.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `on_ceiling` | true or false | Whether it hangs from a ceiling and hops downward. |

## IntroEgg

The Metroid egg Samus finds, in the opening's flashback. When she comes near it rocks and hatches, its shell flying apart; the larva rises out of it, shedding slime, hangs a while above her, and then follows her about, crying. Once the egg's remains have lain long enough it asks for the next page, and it is gone once that has come.

It has all a [RoomObject](#roomobject) has.

## IntroMotherBrain

Mother Brain as Samus remembers her, in the opening's flashback. She pulses in her tank while rings appear and drift down at Samus, one of them striking her. The fourth missile to reach her sets her blowing up, the room shaking; when that has gone on long enough she asks for the next page, and she is gone once it has come.

It has all a [Enemy](#enemy) has.

## Item

A permanent upgrade lying in a room. It grants its item type once, when the player touches it (reaches: by their body, or by a move of it tried into the item that something beside the item stopped short), records that in progress, and asks for its message. An item is just an item: one held in a shell has a barrier around it, and one hidden in the wall is behind a block, and in both cases it cannot be seen or touched until what covers it is gone. While it lies there the block it lies in is a wall to what a way out of the room is a wall to (hold block): on the cartridge an item's block is solid to every enemy, and only the player passes into it. It is so until the player takes the item. Its pickup ends as its message closes, on the update it was touched: until then it is shown where it lies. Then it tells what it has to tell, shows nothing for one update, and leaves the room on the next, keeping its place in the room until it does.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `tells` | the name of a thing in the room | Something of the room told as its pickup ends; nothing when it names nothing. |
| `tells_what` | text | What tells is told. |
| `type_file` | text | The data file of the item type authored here: the template of the world's layout, which play asks what lies here (item at). |
| `size` | `[across, down]` | Its width and height, in pixels; it is centred on where it stands. |

## Kago

A Kago: a hive that sits where it is. Every shot or bomb that lands on it shakes the room and brings out a bug; after enough of them the hive is gone. A power bomb's blast only hurts it, and enough of them destroy it. The bugs are its shots (kago bug), fired by the name "bug". It is solid to Samus, who is stopped by it and can stand on it. Its touch takes no energy and is a touch all the same: a Samus who has sunk into it, as by curling up just above it, is left safe for a while and knocked back if her state lets her be.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `hit_count` | a whole number | How many hits it survives; the one after that removes it. |

## KiHunter

A Ki-Hunter: a wasp. With its wings it patrols back and forth, bobbing, and swoops down in an arc through where Samus stands. Hurt badly enough it loses its wings, which flutter to the ground, and from then on it hops after her and spits acid when she is near. Some are placed without wings.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `wingless` | true or false | Whether it is placed already without its wings. |
| `wings_lost_at_health` | a whole number | The health at or below which it loses its wings. |

## Kraid

Kraid. It rises out of the floor in a hail of rocks, and at first shows only its upper half: it thinks, roars and spits rocks, lunges forward and backs off, and swings its arm. Shots at its body do nothing but make its eye glow and its mouth open; only what goes into the open mouth hurts. With an eighth of its health gone it rises to its full height through the ceiling, and from then on walks to and fro, fires the spikes from its belly, which can be ridden, and flicks its nails across the room. Dead, it sinks back into the floor, the platforms crumbling after it.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `fight_music` | text | The music of the fight, by name. |
| `victory_music` | text | The music once it has sunk, by name. |
| `told_when_grown` | a list, each the name of a thing in the room | The things told when it grows to its full height, so that the view may follow it up. |
| `grown_message` | text | What they are told. |
| `rise_start` | `[across, down]` | Where it waits under the floor, in the room's pixels. |
| `risen_y` | a whole number | How far down the room it has risen to at first. |
| `grown_y` | a whole number | How far down the room it stands at its full height. |
| `sunk_y` | a whole number | How far down the room it has sunk away. |
| `sunk` | true or false | Whether it is what is left of it in a room where it has been beaten: sunk already and never seen, it takes the last steps of its sinking over each time the room is entered: the wait, the steps of the room's last fade by the count every fade shares, and its victory's music asked for. The fade shows nothing, the room having those colours already; but a door's fade in, sharing the count, lasts the longer for it. |
| `lunge_reach_x` | a whole number | How far across the room its lunge carries it. |
| `second_phase_start_x` | a whole number | How far across the room it starts its second walk from. |

## KraidLint

One of the three spikes in Kraid's belly. Once Kraid stands at its full height each, in its turn, pushes out of the belly, flashes as it gathers, and fires across the room, to be loaded again after a while. A spike in flight is a platform Samus can ride; its point knocks her back and hurts her, once for each time it comes out. A touch of Kraid's arm sets the lowest one off at once.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `height` | a whole number | How far below Kraid's place it sits, in pixels; above, when less than nothing. |
| `emerge_offset` | a whole number | How far right of Kraid's place it comes out, in pixels; left, when less than nothing. |
| `initial_delay` | a whole number | How many updates after Kraid has grown it first comes out. |
| `fires_when_arm_touched` | true or false | Whether it is the one a touch of Kraid's arm sets off. |

## KraidNail

One of the two nails Kraid flicks off. It sets off a while after it is placed, even while Kraid is still rising, and again a while after Kraid has grown to its full height. It drifts across the room on a slant, turning back from the walls, the floor and ceiling, and Kraid's own body. As likely as not one starts from the far left instead, waiting there unseen until the top spike has passed. It can be shot down, and breaks on Samus when it hits her; another follows.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `first_launch_delay` | a whole number | How many updates after Kraid has grown it sets off again. |
| `far_left_start` | `[across, down]` | Where one that starts from the far left waits, in the room's pixels. |

## KraidRoomColours

The colours of Kraid's room once he is beaten: the room shows the colours his death's last fade ends on from the moment it is set up, so through the door's passage too, as the cartridge shows them as the room loads.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file of Kraid, whose fades it reads. |

## Kzan

A Kzan: a spiked crusher that hangs from the ceiling. It waits, drops faster and faster to the bottom of its run, rests there, and climbs slowly back. Its top can be stood on, and carries whoever stands there; its underside hurts.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `fall_speed` | a number | The speed its drop starts at, as a number of pixels an update. |
| `fall_wait` | a whole number | How many updates it waits at the top before dropping. |
| `fall_distance` | a whole number | How far it drops, in pixels. |

## LavaBubbling

The bubbling of lava: every so many of the liquid's moves, while its surface lies within the room, one of the bubbling sounds is asked for, chosen by the number chance last gave, read and not drawn. It counts with the liquid's moves as each update opens, so it does not count while the room is held still.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `liquids` | a list, each text | The liquids that bubble, by their types' names. |
| `sounds` | a list, each text | The bubbling sounds, by name, which the number's lowest digits take in turn and round again. |
| `interval` | a whole number | The liquid's moves from one bubbling to the next. |

## Liquid

A room's body of liquid: its surface level, its rise and fall, and the answer to "is this point under it". It applies no physics and no damage; the player and enemies ask it and act on the answer. It can be told to "rise" and "fall" between its two levels. It draws itself as its type says: a strip along its surface and a picture tiled under it, across the view.

| Setting | Written as | What it is |
| --- | --- | --- |
| `type_file` | text | The data file of its liquid type. |
| `low_surface` | a whole number | The surface's height when lowered, in pixels down from the room's top. |
| `high_surface` | a whole number | The surface's height when raised, in pixels down from the room's top. |
| `move_speed` | a number | How far the surface moves each update while rising or falling, as a number of pixels. A speed is spent as the surface arrives where it was heading: it goes nowhere more until it is given a speed again, or told to rise or fall. |
| `sets_off_at_once` | true or false | Whether it sets off for its other level by itself as its room is set up, with nothing telling it to: one that starts lowered rises and one that starts raised falls, after its wait. Its moves begin with its room's, so one entered through a passage that moves the room's liquid is waiting, or on its way, by the time play begins. |
| `starts_raised` | true or false | Whether the liquid starts raised. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |
| `held_back` | true or false | Whether it is held back from the player as its room is set up: it is there, moves and is drawn, and the player moves as though it were not, as behind glass, until something of the room lets it in (let in). |
| `lies_below_room` | true or false | Whether it lies below its room all through, with no surface in it: nothing is ever under it and it is drawn nowhere. It moves as any other does, so whatever watches a liquid's moves is told of them: a room may have a liquid's effect and none of the liquid. |
| `move_delay` | a whole number | How many updates it waits, once told to rise or fall, before it starts to. |
| `tide_reach` | a whole number | How far its tide carries its surface above and below where it lies, in pixels; zero for no tide. |
| `tide_turn_above` | a number | How far the tide turns each update while the surface is above where it lies, in 256ths of a turn. |
| `tide_turn_below` | a number | How far the tide turns each update while the surface is at or below where it lies. |
| `drifts` | true or false | Whether its pictures move across as its type says they may. |

## Magdollite

A Magdollite: a creature of lava. Its head watches Samus from the surface; when she comes within range it sinks, and a pillar of lava with a hand on top rises as high as she stands and flings blobs of lava at her, then sinks back, and the head comes up again.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `speed` | a number | How fast its pillar rises and falls, as a number of pixels an update. |
| `range` | a whole number | How near across Samus must be, in pixels, for it to attack. |
| `listed_at` | a whole number | Where its pillar came in the original's list of the room's enemies, counting from nought. The original decides by this, and nothing else, whether a pillar that reaches its full height grows one last length there. |
| `listed_after` | the name of a thing in the room | The enemy the room lists first after its overlay, its last part, written by the rooms' generator; empty where that place holds nothing the Godot room places. |
| `listed_second_after` | the name of a thing in the room | The enemy the room lists second after its overlay, written by the rooms' generator; empty as listed after is. |

## MamaTurtle

The Mama Turtle: asleep in her shell, a rounded hill that Samus and the babies can walk over. Bother one of her babies and she wakes, comes out, and spins about the room, bouncing off the walls. Samus can ride the spinning shell, which then climbs high into the room before falling back.

It has all a [Enemy](#enemy) has.

## Metroid

A Metroid: it homes in on Samus, clamps onto her head, and drains her energy for as long as it holds. Shots only knock it back; ice freezes it once enough has landed, and only missiles hurt it while it is frozen. A power bomb's blast hurts it frozen or not. A bomb set off while it holds her shakes it loose.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `ice_damage_to_freeze` | a whole number | How much ice damage freezes it. |

## Mochtroid

A Mochtroid: a failed copy of a Metroid. It homes in on Samus and, while it touches her, creeps along with her and takes a bite of her energy every so often. It never clamps on, and shots hurt it as they would anything.

It has all a [Enemy](#enemy) has.

## MomentRule

What follows a moment (moment), held as data: on the moment, by whom it names if it names one, if its condition holds, it does each of the things it gives, in the order they stand here. A room's file gives rules of its own (rules), and the game's one file of them rules for every room (rules file), each by a name, so that a mod adds one beside the others: `"rules": { "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" } }`

| Setting | Written as | What it is |
| --- | --- | --- |
| `on` | text | What it answers: [the moment](names.md#moments), by its name. |
| `by` | text | Who or what the moment is to be by (moment says what each is by); empty for anyone. |
| `when` | a [condition](names.md#conditions) | The condition under which it acts; null for always. |
| `records` | a list, each text | The facts it records. |
| `applies_patch` | text | The patch of the room's terrain it puts in place, by name; empty for none. |
| `spawns` | text | The definition of the enemy it brings into the room; empty for none. |
| `spawns_at` | `[across, down]` | Where that enemy comes in. |
| `tells` | text | The thing in the room it tells what, by name; empty for none. |
| `what` | text | The word it tells that thing. |
| `plays` | text | The sound it has heard, by name; empty for none. |
| `shows` | text | The message it has shown, by name; empty for none. |
| `runs` | text | The file of a mod's code that answers it, by its function `on_` and the moment's name, given the room and what the moment is by, by each of the names it may be named by; empty for none. |

## MorphBallEye

The eye set in the wall near the Morph Ball. Once the world has given Samus the Morph Ball (not one she carried over from another, the Spacetime Beam's reset) it opens when she comes near, turns to follow her and plays a beam of light on her, and closes again when she goes. It does nothing else.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `faces` | `left`: Toward the room's left edge.; `right`: Toward the room's right edge. | The way it faces. |
| `mounted_on` | `left`: To its left.; `right`: To its right.; `above`: Above it.; `below`: Below it. | The side its socket is on. |
| `look` | text | The look it is drawn in where it is placed, the cartridge drawing it in one room's colours here and another's there: the word its pictures are named with in place of look placeholder, as they are read. Empty where its pictures name no look. |
| `opens_within` | `[across, down]` | How near Samus must come for it to open, in pixels across and down. |
| `stays_open_within` | `[across, down]` | How near Samus must stay for it to stay open, in pixels across and down. |

## MotherBrain

Mother Brain. At first she is a brain in a glass tank, behind the Zebetites, with her turrets and Rinkas firing; only missiles hurt her, and they must break the tank too. Beaten there, she seems to die: the room goes grey, her tank's pipes fall away, and she drops to the floor, where a body rises under her. Then she walks, and attacks with rings from her mouth, bombs, a beam from her eye and a beam from her hand, until what happens next is told in the rest of her fight.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `push_unhittable_updates` | a whole number | The music of her fight, by name. |
| `push_knockback_updates` | a whole number | How many updates a push of hers knocks Samus back for. |
| `fight_music` | text | The music of the fight, by name. |
| `standing_place` | `[across, down]` | Where her body stands once it has risen, in the room's pixels, before it rises. |
| `risen_y` | a whole number | How far down the room her body has risen to. |
| `told_when_locked` | a list, each the name of a thing in the room | What is told "close" as Samus is held still once the wall has been shut behind her and a pause has passed: the part of the room the view is then kept out of. The cartridge shuts the view in with that hold, not with the wall. |
| `baby` | text | The definition of the giant Metroid that comes to Samus's aid, a data file of the assets. |
| `told_when_escape_begins` | a list, each the name of a thing in the room | What is told to "start" as the alarm of her death begins: the room sequence that writes the warning out, which she waits for. |
| `escape_music` | text | The music of the escape, by name. |
| `escape_door_place` | `[across, down]` | Where the way out is, in the room's pixels. |

## MotherBrainBaby

The giant Metroid that comes to Samus's aid against Mother Brain. It swoops in as her last beam fires, latches onto her head and drains her until she stands lifeless; then it flies to Samus and gives her energy back. When Mother Brain wakes and fires on them it shields Samus until it can take no more, lets go, and charges; her last volley kills it. As it falls Samus takes in what it leaves her, the hyper beam.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `samus_theme_music` | text | The music that plays once it is dead, by name. |
| `arrival_place` | `[across, down]` | Where it comes in, in the room's pixels. |

## MotherBrainGlass

The glass of Mother Brain's tank. Missiles and super missiles that strike it count against it, and so do shots that land on Mother Brain's head inside it. As the count rises it cracks, and at some counts a pane bursts and throws shards; with the last burst it is gone for good, and Mother Brain is open to the room.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `records_fact` | text | What is recorded once it is gone for good, so that the room is without it from then on. |

## MotherBrainTurret

One of the turrets in the ceiling of Mother Brain's room. While it is in view it turns, a step at a time, to and fro between the two ways it is allowed to point, and every so often fires the way it points. Nothing harms it; when Mother Brain's tank breaks she has them all put out.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_pointing` | a whole number | The way it points to begin with. |
| `sweep` | `[across, down]` | The first and last of the ways it may point; it turns between them through the ways from the first round to the last. |

## Multiviola

A Multiviola: a ball of fire that travels in a straight line and bounces off whatever it meets. It keeps a heading and takes its speed afresh from it on every update; a wall or a floor turns the heading, and meeting a wall it does not move up or down in that update.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `heading` | a whole number | The way it sets off, in 256ths of a turn from straight left, turning toward down. |
| `speed` | a whole number | How far it travels each update, in pixels. |

## NinjaPirate

A ninja Space Pirate: it holds one of two posts at either end of a room. Roused, it throws its claws at Samus, kicks her if she comes close, somersaults to its other post when she stands between them, and from there dives at her with a kick and runs back. A shot coming near makes it flinch out of the way.

It has all a [SpacePirate](#spacepirate) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_at_left_post` | true or false | Whether the post it starts at is the left one. |
| `post_distance` | a whole number | How far apart its two posts are, in pixels. |

## NuclearWaffle

A Nuclear Waffle: a chain of fire that leaps out of the lava, sweeps over in a great arc and plunges back in on the far side, then waits and does it again. Nothing harms it. Shots pass its head by and stop dead on the four links that burn, which are its shots "link" (nuclear waffle link), as the cartridge's are; the links between those are only seen.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `turn_speed` | a whole number | How far its sweep turns each update, in 256ths of an angle step. |
| `orbit_radius` | a whole number | The radius of its arc, in pixels. |
| `backward` | true or false | Whether its sweep turns the other way round. |
| `wait_updates` | a whole number | How many updates it waits in the lava between sweeps. |

## ObjectiveBarriers

What bars the way to Mother Brain in a randomizer game with objectives: columns of wall in a frame inside her room's right door, one for each objective not done as the room is set up, the first one's nearest the door; with more objectives than columns all of them, until every objective is done. Map Rando's, of its room and its `mb_barrier_clear.asm`.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `frame` | text | The patch of the room's terrain that is the frame the columns stand in, there whether or not any does. |
| `columns` | a list, each text | The patches of the columns, the one nearest the door first. |

## OpenedDoorway

A doorway the cartridge has walled up, standing open from the room's setting up on, in a world that leads Samus through it: Mother Brain's way out before her death has opened it, and the first escape room's way back to her. Map Rando opens both (its `mb_left_entrance.asm` and `patch.rs`).

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `patch` | text | The patch of the room's terrain that opens the doorway. |

## Oum

An Oum: a great snail in a boulder of a shell. Dropped into the room it bounces to rest, and when Samus comes close it rolls, back and forth between walls. She can stand on it and ride its bounces, lean on it to stop it, or be pushed along ahead of it. Now and then, when she is near, it turns to her and lunges out of its shell on a jet, which is the only time its touch hurts.

It has all a [Enemy](#enemy) has.

## OverlayEffect

A room-wide condition that may show as pictures laid over the whole view, tiled and drifting: fog, rain, falling spores. Like any room effect it may also do ongoing damage, and one given no look shows nothing: heat. It affects play in no other way.

It has all a [RoomEffect](#roomeffect) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `look_file` | text | The data file of its look; empty for an effect that shows nothing. |

## Owtch

An Owtch: a spiny shellfish that crawls back and forth along the sand, and now and then, by chance, burrows under it for a while and comes up again heading either way. Its shell turns shots and bombs away except while it walks left.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_by` | `moving_left`: Walking left.; `moving_right`: Walking right.; `underground`: Waiting under the sand.; `sinking`: Burrowing down.; `rising`: Coming up.; `turning_at_left_end`: Turning round at the left end of its walk. | What it is doing when the room is entered: walking left or right, sinking, or underground. |
| `underground_wait` | a whole number | How many updates it stays under the sand. |
| `speed` | a number | How far it walks each update, as a number of pixels. |
| `travel_distance` | a whole number | How far to either side of where it is placed it walks, in pixels. |

## ParticleRain

Rain on the surface of Zebes, as falling drops (the experiment of #3999, in place of the cartridge's tiled rain picture): streaks in two sheets, a nearer one fast and bright and a further one slower and fainter, driven a little sideways by the wind, which now and then gusts and swings them for a moment, falling through the room across whatever the display shows; and a third far off, behind the room (distant rain). A drop that comes down onto solid ground stops there and splashes: a few droplets thrown up and out that fall back. The drops are lit by the room's lights like anything else in it. Where they start is chosen by a generator of the effect's own, never the game's random number. It falls always while always when holds (the beginning, #4331), and otherwise as the session's weather has it (weather); the room has it only where it may rain (never in the escape). With rain switched off (in depth) the rain overlay's own pictures show, while cartridge when holds, as on the cartridge. Presentation alone: nothing of play reads it.

It has all a [OverlayEffect](#overlayeffect) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `always_when` | a [condition](names.md#conditions) | When it always falls, whatever the weather: the beginning, when the cartridge rains. |
| `cartridge_when` | a [condition](names.md#conditions) | When the cartridge rains, its pictures shown with rain's look switched off. |

## Phantoon

Phantoon: the ghost that haunts the Wrecked Ship. It fades in among a ring of flames, then drifts in a figure of eight dropping flames, unseen to shots, until it opens its eye; only then can it be hurt. Hurt, it turns solid and swoops at Samus; left alone, it shuts its eye and comes back with a rain of flames. A Super Missile in the eye enrages it into throwing rings of flame from the top of the room. Dead, it bursts and fades, and the ship's power comes back.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `fight_music` | text | The music of the fight, by name. |
| `victory_music` | text | The music that plays once it is dead, by name. |
| `hidden_in_fight` | a list, each the name of a thing in the room | What is put out of sight for as long as the fight lasts: the cap of the room's door, over which the room's patch "fight_door" draws the door shut from the time its first flames are all lit until it is dead. The cap still stands there, sealed, and is what stops Samus and her shots. |

## PipeBug

A Zeb or a Zebbo: a bug that lives in a pipe. When Samus stands near and above its pipe it rises out, up to her height, and shoots off across the room at her. Once it has flown out of view it is back in its pipe, and after a pause is ready again.

It has all a [Enemy](#enemy) has.

## Polyp

A Polyp: a vent in the floor of a lava cave that lobs glowing rocks up into the air while Samus is near, each a random height and drift, with a random wait between. The vent is the room's own; nothing of the Polyp is drawn, as the cartridge places it hidden.

It has all a [Enemy](#enemy) has.

## Powamp

A Powamp: a little creature under a balloon. It rests, puffs its balloon up, drifts up a way, wobbling, lets the air out and sinks back. The grapple beam can latch onto it, and while it is held it climbs further and stays up. When it dies its balloon swells and it bursts into eight spikes.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `grapple_travel_distance` | a whole number | How far above where it rests it climbs while the grapple beam holds it, in pixels. |
| `untouchable` | true or false | Whether nothing can touch it: neither Samus nor her shots. |

## Puyo

A Puyo: a blob that hops toward Samus, resting between hops. Near her it hops higher, and chance makes its next hop small, big or long. A hop that meets a wall or a ceiling drops straight down, bounces once, and is followed by one giant hop before it goes back to its ordinary ones.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `hop_cooldown` | a whole number | How many updates it rests between hops. |
| `big_hop_distance` | a whole number | How near across Samus must be, in pixels, for its ordinary hop to be the big one. |

## RealFog

Fog filling a room (the experiment of #3999, in place of the cartridge's tiled fog picture), or a low haze lying over its floors, in the look of haze look, anchored in the room so it stays where it is as the view moves. It lies over everything, what a room keeps hidden too, and takes none of the room's lights, whose shadows would show in it. With fog switched off (in depth) the overlay's own pictures show, and a low haze, which the cartridge has not, shows nothing. Presentation alone: nothing of play reads it.

It has all a [OverlayEffect](#overlayeffect) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `low` | true or false | Whether it is a low haze lying over the room's floor, not fog through the whole room. |

## RealWater

The look of a room's water (the experiment of #3999, in place of the cartridge's tiled water pictures): what lies behind the water seen through it, bent by its moving, losing the colours the water has not more the deeper it lies, with a net of light gathered by the surface playing on it near the top, what lies above mirrored faintly just under the surface, and a surface that swells in slow waves, drawn as a fine bright line with glints running along it. It takes no light itself: it draws again all that lies behind it, Samus and what stands in front of her too, and a light on it would fall on all of that alike; a lamp's beam shows in the water as it does in air (air light), at the depth it is thrown at, which the water shows through. It is not darkened twice by the world's dark. It takes its colours from the water's own picture and draws from the water's surface to the bottom of the display. The water itself (the liquid placed beside it with its own number), its level and its rising and falling, stays the room's liquid's, which it hides and follows. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## Relay

Something placed in a room that turns one word into what the room does about it. Things that only know that something has happened to them (a door that has been come in by, an escape that has begun) tell a relay a word, and its rules say what follows: which patch of terrain changes. It holds no behaviour of its own, and a word none of its rules is for is a mistake.

| Setting | Written as | What it is |
| --- | --- | --- |
| `rules` | a list, each a [RelayRule](#relayrule) | What it does on hearing each word. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## RelayRule

One thing a relay does on hearing a word: it puts a terrain patch in place.

| Setting | Written as | What it is |
| --- | --- | --- |
| `hears` | text | The word that sets this off. |
| `applies_patch` | text | The terrain patch put in place, by name; empty for none. |

## Ridley

Ridley's fight aboard Ceres station, the baby Metroid's capsule in its claws. It hovers, then breathes fire, lunges at Samus or swoops across the room, and hovers again. After enough hits it makes as if to leave, drops the capsule, snatches it back up and flies off; if Samus's energy runs low it simply goes. Once it is gone the station's self-destruct begins, which is for others to run: it tells them so. Where play is not held to the cartridge's (cartridge play) hits kill it instead, more of them (hits to end fight): it blows apart, the capsule falls to the floor and stays there, and the self-destruct begins.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `told_when_gone` | a list, each the name of a thing in the room | The things told once it has flown off, so that the station's last moments may begin. |
| `gone_message` | text | What they are told. |
| `fight_music` | text | The music of the fight, by name. |
| `victory_music` | text | The music once it is dead, by name. |

## Rinka

A Rinka: a ring of fire that swells out of its source, hangs a moment, and then flies straight at where Samus was, until it has left the view. Its source makes another.

It has all a [Enemy](#enemy) has.

## RinkaSpawner

A source of Rinkas that shares a set of places with the other sources in its room, as those in Mother Brain's room do. Each Rinka forms at one of the places: the source's own if it is in view and no other source is using it, otherwise the first in view that is free, otherwise the first that is free at all; the place it takes is its own from then on. Its first is chosen by the view as the room was set up, as the cartridge's door loader reserves it, and a Rinka of its that leaves its window is placed anew at once, by the view then (place anew). Told to "stop", it puts its Rinka out and makes no more. The view is the part of the room play goes by: the cartridge's, and the display too without TAS SYNC (play view, #4568).

It has all a [Spawner](#spawner) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `places` | a list, each `[across, down]` | The places Rinkas may form at, in the room's pixels, in the order they are looked through. |
| `own_place` | a whole number | Which of the places is this source's own. |

## Rio

A Rio: it hovers until Samus comes within reach across, then swoops down at her in an arc. If the swoop bottoms out above her it drifts on toward her until it is level with her. Then, or on meeting anything solid, it climbs back up until it meets the ceiling, and settles again.

It has all a [Enemy](#enemy) has.

## Ripper

A Ripper: it flies straight across at a steady speed and turns back at walls. The plain Ripper, the Jet Ripper and the Grapple Ripper are all this scene with their own data files. One placed with patrol bounds turns back at them too, and one whose data says so can be latched onto by the grapple beam, which holds it still and flashing.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `speed` | a number | How far it flies each update, as a number of pixels. |
| `patrol_left` | a whole number | The column left of which it turns back; with patrol right both zero, it has no bounds. |
| `patrol_right` | a whole number | The column at or right of which it turns back. |

## RisingLiquidQuake

The quake of rising lava and acid: on every update the room's liquid, where it is one of these, waited to move or moved, the room's shake is kept going and, unless the room's quakes are silent, the quake's rumble is heard in its own uneven rhythm.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `liquids` | a list, each text | The liquids that quake, by their types' names. |
| `sound` | text | The rumble, by name. |
| `silent` | true or false | Whether the room's quakes are silent: it shakes, and no rumble is heard. |
| `shake_strength` | a whole number | How hard the room shakes, across. |
| `shake_at_least` | a whole number | The updates of shaking each such update keeps to come at the least: a power of two. |

## RoomEffect

A room-wide condition: something true of the whole room, such as heat. It owns its look, and reports that it is active and any ongoing damage it does. It never reaches into the player or enemies; they ask the room and apply what it reports to themselves. It can be told to "start" and "stop". The room steps it as an update ends, after everything that may start it or tell it something.

| Setting | Written as | What it is |
| --- | --- | --- |
| `effect_name` | text | The effect's name, which is also the name of its ongoing damage. |
| `damage_hundredths` | a whole number | The ongoing damage it does each update while active, in hundredths of a point. |
| `starts_active` | true or false | Whether the effect is active when the room is set up. |
| `among_colours` | true or false | Whether it runs among the room's colour effects though it is not one: held still with their colours, as the cartridge's heat, whose burn is one of its colour effects, is. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## RoomExit

A way out of a room: a region at its edge. When the player enters it, the room transition to the room and exit it leads to begins. It has no body and no look, and knows nothing of what may stand in front of it. One with no region and leading nowhere is a way in alone: the place a passage from another room arrives at.

| Setting | Written as | What it is |
| --- | --- | --- |
| `size` | `[across, down]` | The region's width and height, in pixels; its top-left is where this node stands. |
| `leads_to_room` | text | The scene of the room this exit leads to as authored; empty for a way in alone. |
| `leads_to_exit` | text | The name of the exit in that room the player arrives at, as authored. |
| `arrival_offset` | `[across, down]` | Where a player arriving by this exit appears, in pixels from this node. |

## RoomObject

A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods.

| Setting | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file its values are read from (values); none for a kind that takes nothing from one, as an item, which reads its item type, and a map station do: it keeps its kind's own values and reads nothing. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |
| `remembered_as` | text | The name this thing is remembered by in progress, when what happens to it must outlast the room; empty when nothing about it is remembered. Unique across the whole game. |
| `turns_with_enemies` | true or false | Whether this one takes its turn among the enemies, as where it is placed says. |
| `turns_only_in_view` | true or false | Whether, taking its turn among the enemies, it takes one only while its place lies within the window the room's enemies take their turns in (the view widened as the game's definition says, and to either side by turn half width), as an enemy that is not always active does: outside it, it stands as it was. |
| `turn_half_width` | a whole number | For one that takes its turn only in view: how far to either side of its place the window is widened for it. |

## RoomSequence

A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names.

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_when` | a [condition](names.md#conditions) | The condition under which the sequence starts by itself as the room is set up; null when it waits to be told. |
| `starts_at_entry` | text | The entry point whose use starts the sequence as the room is set up; empty for none. |
| `remembered_as` | text | The fact recorded when the sequence finishes; empty for none. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## RoomVersion

One version of a room's own settings, used when its condition holds. A room that differs by what has happened lists its versions in order; the first whose condition holds is used, and the last has none.

| Setting | Written as | What it is |
| --- | --- | --- |
| `when` | a [condition](names.md#conditions) | The condition under which this version is used; null for the version used when no other is. |
| `layout_file` | text | The terrain's layout file in this version. |
| `music` | text | The music played in this version, by name; empty for silence. |
| `keeps_music` | true or false | Whether this version asks for no music of its own: whatever is playing as the room is entered goes on. |
| `music_set` | text | The set of music this version's music is of, by name, for a game whose music comes in sets of which one is loaded at a time; empty when it names none, and the set already loaded stays. The engine's own flow of sound has no sets and does not read it. |
| `music_is_theme` | true or false | Whether this version asks for the theme of whatever set of music is loaded, not for a piece of its own. music then names the theme of the set the rooms about it load, which is what plays where music has no sets. |
| `screens` | a list, each a whole number | How each screen of the room lets the view in, in this version: a screen scroll for each, row by row and each row from the left. Empty for a room every screen of which is open. |
| `scroll_layout` | text | The name of this version's scroll layout, for a game that keeps more about one than the room does; empty when it has none. |
| `patches` | a list, each text | The names of the layout's patches in place in this version. |
| `hides_blocks_from_sight` | true or false | Whether this version of the room shows none of its blocks to an ability that reveals by sight: nothing hidden is shown for what it is, and no tile shows as it looks seen. |
| `has_boss` | true or false | Whether one of the things this version of the room places is a boss, beaten or not: the room counts as a boss's for as long as the player is in it. |
| `lit` | true or false | Whether this version of the room is lit: only a slight dark lies over it, not the world's or the room's (room lit), and Samus's visor gives off no light in it, as inside the Wrecked Ship once its power is back. |

## RoomWatch

A watch kept on a room: once what it waits for is true, it records the facts it names and is done. The Metroid rooms of Tourian are remembered as cleared this way, and Zebes wakes when a room's guard has been killed.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `until` | a [condition](names.md#conditions) | What it waits for. |
| `records` | a list, each text | The facts it records, by name. |

## SamusEaters

The plants of Brinstar that seize Samus: each is a block of the room's terrain, in a floor or a ceiling. When she comes into one, level with it, it holds her where she is and chews, hurting her at each bite, and then lets her go and stays shut a while before it can seize her again. It holds her by the whole pixel: she moves as she would on each update and is put back at the pixel she is held at, keeping whatever part of a pixel her own move left her, as the cartridge's plant writes her position and leaves her subposition alone.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file of the plants. |

## SaveStation

A save station: a station that saves the game. Its data may give amounts it fills before it asks to save (fills before asking, save refill); in hard mode, given none, it fills what VARIA's refill does. Otherwise it asks at once, as the cartridge's does. Its data is a station's, but a refill station's keys (`refills`, `works_when_full`) are refused in it: a save station fills only what it fills before it asks. Through the escape of a randomizer game it does not work, as Map Rando has it: a game saved then would be taken up with no countdown.

It has all a [Station](#station) has.

## Sbug

An Sbug: a tiny harmless bug that sits still until Samus comes near and then scurries off through everything, straight, or zigzagging, or in short dashes with a wait after each.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `speed` | a whole number | How fast it runs, in pixels an update. |
| `heading` | a whole number | The way it runs, in 256ths of a turn from straight right, turning upward. |
| `activation_distance` | a whole number | How near Samus must come, in pixels across and down, to set it off. |
| `runs` | `straight`: Straight ahead, for good.; `zig_zag`: Ahead in a zigzag, for good.; `dash`: Straight ahead for a short dash, and then it waits for Samus again. | How it runs once set off. |

## ScreenClosedToDisplay

One screen of a room, by where this node stands, closed to the display alone as the room is set up, until it is told to "open" (close to display): for what the cartridge never shows before the player reaches it, which a display wider than the camera's view would. The camera, and play with it, go by the room's own screens as the cartridge's do; only what the display shows beyond the camera's view keeps out of this one. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## ScreenShownFromTop

One screen of a room, by where this node stands, whose top the display keeps at its own top while the camera's view rests in it (show from top), for as long as the room is played: for a screen in which the camera lets its view rest lower than in the screen beside it, where a display taller than the camera's view would follow the view down as it comes in and up again as it leaves, though the display could show the whole of both from one place. The camera, and play with it, go by the room's own screens as the cartridge's do. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## ScreenShownToDisplay

One screen of a room, by where this node stands, shown to the display alone though closed to the camera (show to display), for as long as the room is played: for a room whose camera keeps to one screen at the room's edge, where a display wider than the camera's view would stand about that screen and show nothing past the room's edge; it shows the screen beside it instead, and keeps the room's edge at its own. The camera, and play with it, go by the room's own screens as the cartridge's do. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## ScriptedEnemy

An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name.

It has all a [Enemy](#enemy) has.

## ScriptedObject

A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is.

It has all a [Creature](#creature) has.

## ScriptedSequence

A sequence of a room that is a mod's code, which the room's file places as `scripted_sequence`: it starts as any sequence does, and is played by the code it names.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `code_file` | text | The file of code that plays it, by its path in the mod. |

## Shaktool

Shaktool: a digging machine, a chain of seven parts with a saw at each end and its head in the middle. One saw stays put while the rest of the chain curls round it and straightens out ahead; when the far saw meets a wall the chain pauses, each part nodding in its turn, and either turns end for end or curls back the other way. Its far saw cuts through what it is made to cut as it moves, and so it digs its way along. Only its saws can be shot, each with health of its own: its arms and its head take no notice of Samus or her shots, as the cartridge's do. The first saw destroyed takes the whole machine with it.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_clockwise` | true or false | Whether its chain curls clockwise to start with. |

## ShaktoolPath

The watch kept on Shaktool's room until its path has been cleared. From its second update on, on every update: while a power bomb of Samus's explodes it opens every screen of the room to the view, each held to its top, so that she can follow what the blast has dug out; and once her place is past the far end of the path it is done, which records that the path was cleared, and the room is as cleared from her next visit. In a randomizer game she may come in at the far end, and it is done once she has come as far as the path's beginning, as Map Rando has it (its `shaktool.asm`): the cartridge would have it done where she stands, with nothing dug.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `cleared_past` | a whole number | How far across the room Samus's place must have passed for the path to count as cleared, in pixels. |
| `far_entry` | text | The entry point at the path's far end. |
| `cleared_back_to` | a whole number | How far back across the room her place must have come, from the far end in a randomizer game, for the path to count as cleared, in pixels. |

## Shutter

A shutter: a solid slab that slides up or down a set way and stops, and Samus can ride. What sets it off is a setting: time passing, Samus coming near, nothing at all, or being struck, once or every time. It may rest at each end and go back. The shootable shutter, the Kamer and the shutter that can be destroyed are all this, with their own settings and data; the one that can be destroyed has health like any enemy. A power bomb's blast strikes any of them and harms none.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `trigger` | `timer`: A set time passing.; `samus_near`: Samus coming within a set distance across.; `at_once`: Nothing: it moves at once.; `struck_once`: Being struck, the first time only.; `struck_each_time`: Being struck, every time; each time it goes the other way. | What sets it moving. |
| `trigger_amount` | a whole number | For one on a timer, how many updates pass; for one that waits for Samus, how near she must come, in pixels across. |
| `moves_up_first` | true or false | Whether it first moves up, not down. |
| `speed` | a number | How fast it moves, in pixels an update. |
| `travel` | a whole number | How far it travels, in pixels. |
| `rest_after_up` | a whole number | How many updates it rests after moving up before going back; negative to stay. |
| `rest_after_down` | a whole number | How many updates it rests after moving down before going back; negative to stay. |

## Skultera

A Skultera: a fish that swims across the room, bobbing up and down in a wave, and turns round, taking a moment over it, whenever anything is in its way.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `speed` | a number | How far it swims across each update, as a number of pixels. |
| `radius` | a whole number | How far above and below its line it bobs, in pixels. |
| `angle_step` | a whole number | How many angle steps, of 256 to a full bob, it advances each update. |

## SpacePirate

A Space Pirate of any kind. What Samus and her shots meet of one is not one box about its middle but the boxes of the picture it shows: a narrow one down its body and a small one where its claw is, or one box in a somersault.

It has all a [Enemy](#enemy) has.

## Spark

A Spark: a crackle of electricity on broken machinery. It hurts to touch and cannot be destroyed. One kind is always live; one flickers on and off; one only drips falling sparks from where it sits.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `does` | `always_live`: It is always live.; `flickering`: It flickers on and off.; `dripping`: It drips falling sparks. | What this spark does. |
| `spell_updates` | a whole number | How many updates each spell of being on, of being off, or between drips lasts. |

## Spawner

Something that produces enemies at its place by a rule: one every so often, up to so many alive at once, while its condition holds. Its first is there as the room is set up, among the room's enemies from its first update, as enemies placed in the room are.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `spawns` | text | The definition of the enemy it produces, a data file of the assets. |
| `interval_updates` | a whole number | How many updates pass between one enemy and the next. |
| `max_alive` | a whole number | How many of its enemies may be alive at once. |

## SpeedBoosterLavaquake

The lava that chases Samus out once she has the Speed Booster. Entering the hall from the Speed Booster's room with it, the lava will rise once its wait is over; once she has run far enough left it waits no longer, and at each of three lines she passes it is brought up to a height and made faster. When she has passed them all the lava has been outrun, and it never comes again.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_moving_at` | a whole number | How far across the room Samus must have come, running left, before the lava moves, in pixels. |
| `start_speed` | a number | How fast the lava rises to begin with, as a number of pixels an update. |
| `rises` | a list, each by Godot's editor alone: a room's file cannot hold it | The lines Samus passes, in order: how far across the room each is, the height the lava is brought up to there if it lies lower, and how fast it rises from then on in 256ths of a pixel an update. |

## SporeSpawn

Spore Spawn: a great pod hanging on a stalk from the ceiling of its chamber. It lowers itself, then swings in a figure of eight, shut tight, while the ceiling rains spores; every so often it stops and opens, and only then can its core be hurt. Each hurt sends it swinging the other way, faster once it is weak, and shows how hurt it is in its colours. Killed, it drifts back to the middle, hardens into a husk Samus can climb, and the ceiling above it crumbles.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `husk` | true or false | Whether this is the husk left after the fight: solid, still and harmless. |
| `arena_view` | the name of a thing in the room | The floor the view's top is kept at or below until it dies, so that the view does not rise above its chamber; empty for none. It is not in the room in a randomizer game, where Samus may come in above the chamber. |

## Squeept

A Squeept: it leaps straight up out of the lava, trailing flame, flips over at the top, and falls back in, again and again, each leap one of four heights picked by chance. Nothing in the room stops it.

It has all a [Enemy](#enemy) has.

## SqueeptFlame

The flame a Squeept trails as it rises (squeept), a thing of the room in its own right as the cartridge has it: placed right after its Squeept, it takes its turn among the enemies after it, and only within the window enemies take their turns in, by where the flame itself last stood. On a turn it draws a random number nothing uses and then goes to its Squeept: unseen while the Squeept is frozen or not rising, and otherwise shown as far down the room as the Squeept is. Out of the window it stays where it was and draws nothing, though its Squeept leaps on. Nothing hits it and it touches nothing.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `leader` | the name of a thing in the room | The Squeept it is the flame of. |

## Station

A station: it holds the player while it works, then grants or records its result. What it does is a setting: save the game, reveal the area's map, or refill listed inventory amounts. How the player comes to use it is another: standing in it, or running against one of its sides. It may ask first, show itself working, and say when it is done.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `kind` | `saves`: It asks for the game to be saved, resuming at this station.; `reveals_map`: It reveals the map of the room's area.; `refills`: It fills the listed inventory amounts. | What the station does. |
| `how_used` | `standing_in`: Standing still with their middle inside it. The station puts the player at the middle of its width and turns them to face out while it works. Used or refused, it cannot be used again until the room is entered anew, nor when the room was entered at the place its saved games resume at. Two exceptions: where the game has a refused save asked again (asks again), and after a save made without asking is left, stepping out of the station and back in is enough.; `running_against`: Running against its left or right side, facing it and aiming straight ahead. | How the player comes to use it. |
| `size` | `[across, down]` | The station's width and height, in pixels; its top-left is where it stands. |
| `work_updates` | a whole number | How many updates the station works for. |
| `fast_save_updates` | a whole number | For a station that saves, how many updates it works for in place of work updates where the game has its saves made fast. |
| `resumes_at` | text | For a station that saves: the entry point of its room a game saved here resumes at. Empty for the station itself. |
| `asks_first` | text | The message that asks whether to use it, by name, answered yes or no; empty when it does not ask. |
| `done_message` | text | The message shown once it has finished, by name; empty for none. |
| `message_hold_updates` | a whole number | How many updates that message stays up before it can be dismissed. |
| `pauses_after` | true or false | Whether the game pauses, on its pause screen, once that message has been dismissed. The station then keeps hold of the player until that pause has ended. |
| `pause_wait_updates` | a whole number | For one that pauses the game, how many updates it waits before it does where its message is not shown (shows done message), keeping hold of the player meanwhile. |
| `rest_timeline` | text | The data file of the timeline its visuals show at rest; empty for none. |
| `working_timeline` | text | The data file of the timeline its visuals show while it works; empty for a station whose display at rest runs on unbroken through its work. |
| `done_timeline` | text | The data file of the timeline its visuals show at rest once it has nothing more to do: a map station whose area's map is revealed. Empty for the one it shows at rest. |
| `working_effect` | text | The data file of the timeline of an effect it leaves as it starts to work; empty for none. |
| `working_effect_on_right` | text | The data file of the timeline of the effect it leaves instead when the player uses it from its right side; empty for the same one. |
| `working_effect_at` | `[across, down]` | Where that effect is left, in pixels from where the station stands. |
| `working_effect_holds_place` | true or false | Whether that effect holds one of the room's places for what its enemies launch and leave, and so is not left when none is free (spawn). It does not, unless the station says. |
| `start_sound` | text | The sound of it starting to work, by name; empty for none. |
| `stop_sound` | text | The sound that cuts its start sound short, by name, asked for as its work ends before that sound would have: as a save made unasked is left, or a fast save is done (save ease). Empty for none. |
| `done_sound` | text | The sound of it finishing, by name; empty for none. |
| `done_sound_after` | a whole number | How many updates after it has finished that sound is asked for; none for the update it finishes on. |
| `rest_updates` | a whole number | How many updates after it has finished it takes no one: until it has come back to rest. |

## SurfaceEmission

A thing whose surface gives off light (the experiment of #3999): its picture, as its visual shows it now, drawn again over itself unlit and added on, at the picture's own depth and with the world's dark undone for it, so its surface shines whatever the dark (only what its emission map shows, where the picture has one beside it: a door's cap, not the band behind it), over the part drawn in front of the room's things too; and a light cast from all of it, shaped as the picture spread out and softened, in the picture's own colour, that shows in the room's air about it too. It follows its visual from picture to picture and goes dark while the visual shows nothing, or while its thing is dark (i darkened). No other light falls on the picture. Presentation alone: nothing of play reads it.

| Setting | Written as | What it is |
| --- | --- | --- |
| `visual` | the name of a thing in the room | The visual whose picture gives off light. |
| `glow` | a number | How strongly the picture glows on itself. |
| `strength` | a number | How strongly its light falls on what is around it; none for a surface that shines and lights nothing about it (a space pirate's eyes). |
| `glows_by_map` | true or false | Whether only what its pictures' emission maps show glows, so that a picture without one gives off nothing: a door's cap, whose open look is its metal band alone. Otherwise a picture without one glows all over. |
| `map` | text | The map of its pictures it glows by (load map of): their emission maps unless it names another, as a jet ripper's eye, which shines by a map of its own beside its flame's and lights nothing. |
| `blocked_by` | a list, each the name of a thing in the room | The colliders of its thing that its light does not pass, each stopping it as a closed door stops light (blocks light, on own glow mask) while it is enabled, and no other light: Spore Spawn's shells, above and below the lights in his mouth, which throw theirs out between them. |
| `follows_colours` | true or false | Whether its maps hold its pictures' own colours as they are pictured, each to shine in the colour its visual shows it as now, its changes of colours applied (read by the picture's map of regions where it has one): a gunship's band of lights, pictured black and pulsing red as its glow turns, shines in the red it shows. Each shade is shown as it is pictured, the world's dark undone for it, so a surface of several shades (the gunship's visor) keeps the lines drawn across it and one pictured dimmer in one look (a power bomb's pulse) stays dimmer; a shade shown see-through shines as much as it is seen (Ridley's eyes, unseen in the dark until they fade in). Its light takes the brightest of them, and is as strong as that is bright. |
| `shines_past` | true or false | Whether, glowing over all of its picture, it shines past the picture's own colours, as a glow over part of one does: a fireball, a blast of fire, which blaze. Otherwise a picture glowing all over shows its own colours, its shading kept (a blue viola's face). |
| `stops_at_full` | true or false | Whether, glowing over part of its picture, it shines past its own colours only until the brightest of them is full, so that none is cut off and each keeps its hue and its shade against the rest: a door's cap, told by its colour, which turned white as the dark was raised. Its light is as it is without. |
| `lights_own_picture` | true or false | Whether, glowing over part of its picture, its light falls on the rest of the picture too, as on the room about it: a power-up's orb, whose shell would otherwise show darker than the wall its core lights. Otherwise the rest of the picture takes no glow's light, as its own, thrown from its middle, fell hardest on it. |
| `ramps_with_hue` | a number | The hue, in degrees, its glow ramps up with, where it follows its visual's colours; none (below 0) for a glow always as strong as it is. With one, it glows as much as its colours are shown in that hue, colourfully: the Golden Torizo's whole body, nothing while he is a grey statue and more as he turns gold (the owner's, 2026-12-01). |
| `glows_with_colours` | text | The name of the colours its visual must be showing for it to glow, as they are shown under it; empty for a glow that needs none. A ninja pirate's whole body glows only while its dive-kick flashes it gold. |
| `dark_while_frozen` | true or false | Whether it gives off nothing while its enemy shows frozen (shows frozen look): a Metroid's shell, which stays its own green over the frozen blue of the body seen through it, and whose green shine hid that blue; and its brain's own glow, which shone red over the blue, another glow following its colours shining then. |

## Swooper

A swooper with a tail of flame: it perches until Samus comes within reach across and chance lets it go, then swoops down at her in an arc, and climbs back up until it meets the ceiling. The Geruta and the Holtz are both this scene with their own data files. Its flames are a thing of the room in their own right, placed after it (swooper flames): it only says which flames it shows and how far below it they lie.

It has all a [Enemy](#enemy) has.

## SwooperFlames

The flames of a swooper's tail (swooper), an enemy of their own as the cartridge has them: placed right after their swooper, they take their turn after it, and only within the window enemies take their turns in, by where the flames themselves last stood, unless the room lists them to act out of it. On a turn they draw a random number nothing uses and then go to their swooper: unseen while it shows no flames, and otherwise put as far below it as it says, playing the flames it says. Out of the window they stay where they were and draw nothing, though their swooper flies on. No shot meets them and they touch nothing; a power bomb's blast reaches them as it reaches any enemy, by where they stand, and hurts them: the hurt holds their turns off as it would their swooper's, and they act out of the window from then on. Emptied of energy so, they die as their swooper would.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `leader` | the name of a thing in the room | The swooper they are the flames of. |

## Terrain

A room's tile grid. It owns every tile's collision, the state of every block, and the drawing of its tiles. The layout is an asset the room names; a room scene never stores its tiles. Terrain does not know the player, enemies or weapons: it is told a rectangle touched it or a hit landed on it, and answers from its tiles' and blocks' rules.

| Setting | Written as | What it is |
| --- | --- | --- |
| `layout_file` | text | The layout's data file, as a path within the assets tree. |
| `lit_through` | a list, each text | The tile pictures light falls on through and through, as on a thing standing in the room rather than on rock (the experiment of #3999): the Chozo statues built of tiles. Each is as the room's layouts name it. They stop light going on past them, as they stop Samus (blocking pixels). |
| `light_passes` | a list, each text | The tile pictures light passes through as through the open though they stop Samus: Maridia's glass tube, the one thing that does ("There isnt a single object in the game AFAIK that blocks samus that allows light, EXCECT the noob tube glass", the owner's, 2026-12-05, #4558). Each is as the room's layouts name it. |
| `not_rock_when_open` | a list, each text | The tile pictures that, shown on an open tile, are not the room's rock (drawn as rock): light meets such a tile as an open tile drawn over, not as a false wall, and it does not count as the open where the room's pictures of rock are told. The Warehouse Entrance's statue, whose tunnel Samus walks through behind it, is drawn with bricks of the room's rock among its own blocks and grille: taken for a false wall, the bricks caught her light on their faces against the grille. Its sculpture over the tunnel shows the same pictures on its solid tiles as on two open ones of the tunnel, and as many open as solid, those pictures were the open's, so the solid sculpture took light as the cave wall behind does: the bricks gone from the rock, her light lit it whole. Each is as the room's layouts name it. |

## TilesBeside

What lies beside a room past its edges, shown on a display wider than the camera's view: another room's look, its backdrop and then its tiles, drawn where that room lies beside this one, within the areas it shows. For a room the cartridge draws as running through others, narrower than the display, whose sides would otherwise be black: The Toilet, a tube through the rooms of Maridia, shows the rock of the rooms it passes on either side. It reads the other room's layout and set of graphics, and draws its tiles as they lie in it, still, whatever that room's state in play. Presentation alone: nothing of play reads it.

It has all a [RoomObject](#roomobject) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `layout_file` | text | The other room's layout, whose tiles it draws. |
| `lies_at` | `[across, down]` | Where the other room's top-left corner lies, in this room's pixels. |
| `backdrop` | text | The other room's backdrop, in its set of graphics (`{graphics}` in its path), laid again and again from the other room's corner behind its tiles; empty for none. |
| `shows` | a list, each `[left, top, width, height]` | The areas it shows the other room within, each a rectangle in this room's pixels. |

## Torizo

A Torizo: a Chozo statue that comes to life. Bomb Torizo sits holding the Bombs until its hand crumbles; Golden Torizo drops from above when Samus walks under it. Both walk at her, turning when she gets behind them, and from their timelines spew orbs, throw sonic booms and jump back when she comes close. Bomb Torizo swipes at her when she is behind it, and loses its gut and then its face as its health runs down. Golden Torizo dodges missiles, catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps jumping, fires beams from its eyes, staggers when stunned, and near death lets eggs out of its chest.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `golden` | true or false | Whether it is the golden one. |
| `awakening_music` | text | The music as it wakes, by name. |
| `fight_music` | text | The music of the fight, by name. |
| `victory_music` | text | The music once it is dead, by name. |
| `wake_corner` | `[across, down]` | The golden one wakes when Samus is right of here and below it, in the room's pixels. |
| `floor_y` | a whole number | How far down the room the golden one comes to rest, in pixels. |

## TourianStatueHall

The hall of the golden statue at the way into Tourian. The eyes of each of its four guardians glow and dim in turn. A guardian whose boss has been beaten is let go, one at a time: its eyes go out, a light gathers at them and bursts into sparks that fall into the water, its spirit rises out of the room, and it turns grey for good. When all four are grey the statue sinks, shaking the room, and the way down is open from then on. The sinking is played as each update opens, before the update's random number is drawn, as the cartridge played it; the rest with the room's sequences.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file of its pictures and effects. |
| `statue` | the name of a thing in the room | The statue, which sinks. |
| `upper_view` | the name of a thing in the room | The camera zone of the hall itself, open aligned to its top until the way down is, and open from then. |
| `lower_view` | the name of a thing in the room | The camera zone below the hall, closed until the way down is open, and open from then. |
| `backdrop` | the name of a thing in the room | The backdrop the statue is part of, which sinks with it. |
| `clear_patch` | text | The terrain patch that leaves the floor clear when the room is entered with the way already open. |

## Trigger

A region that tells one thing to do one thing when the player enters it, optionally only while a condition holds. One can instead fire as the room is entered at a named entry point. It holds no logic of its own.

| Setting | Written as | What it is |
| --- | --- | --- |
| `size` | `[across, down]` | The region's width and height, in pixels; its top-left is where this node stands. |
| `target` | the name of a thing in the room | The thing told. |
| `what` | text | What it is told to do. |
| `meets_middle` | true or false | Whether it is the player's own place, their middle, that must come inside the region, and not any part of their body: for something the cartridge sets off by where the player is. |
| `only_when` | a [condition](names.md#conditions) | The condition that must hold for the trigger to fire; null when it always may. |
| `while_touched` | true or false | Whether it fires on every update the player touches it, and not once, the first time they come into it: for what must go on holding while the player stays, as a change of the view's limits that another may undo. Such a one is touched by a move of the player's body tried into it (moves reached), by the player's own place lying in it, or by the reach of a state that has one of its own. |
| `acts_by_room_object` | true or false | Whether what it tells, on each update it fires, is done by a room object it raises then, which takes one of the room's object places for one turn (room object places): with none free it tells nothing on that update, and while the room's objects are held still what it tells waits until they are let go. The triggers of one region that do raise one between them on an update, as one room object of the cartridge tells every screen its region changes: this game's scroll triggers, which players see fill the places in G-Mode and not move the view. |
| `at_entry` | text | The entry point of the room whose use fires it, once, as the room is set up: when everything of the room is in it and before its first view is settled, so that what it tells holds from the room's first picture, as what a door of the cartridge does to the room it leads into does. Empty for a trigger the player walks into. |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## Tripper

A Tripper, or one of the plain platforms that behave like it: it glides back and forth between walls, and Samus can ride it. Under her weight it sinks, faster and faster; when she steps off it climbs back to where it rides.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `speed` | a number | How far it glides each update, as a number of pixels. |
| `fastest_mark` | a whole number | The mark of the speed curve its sinking and rising speed up to and stay at. |

## TubeRide

The ride through Maridia's tube, update for update as the cartridge's. It starts as Samus comes in by one end's door. While it plays she is held still, as she came in: her own update does not run. At the end of each update the room puts her on the tube's middle line and moves her by the ride's speed through the terrain, and then the speed gains unless that would take it past the fastest. The door at the far end takes her as any door does.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `start_speed` | a number | How far the ride moves her on its first update, as a number of pixels; negative is upward. |
| `gain` | a number | How much the speed gains each update, as a number of pixels; negative is upward. |
| `top_speed` | a number | The fastest the ride goes either way: a gain that would pass it is not made. |
| `holds_at_x` | a whole number | The line across the room she is held on, in pixels. |
| `late_sound` | text | The sound asked for a while into the ride, by name; empty for none. |
| `late_sound_on_update` | a whole number | The update of the ride on which that sound is asked for. |

## TurningFloor

A backdrop that can be turned and brought nearer or farther about a point: a floor seen from above, or a whole room's picture that tilts. Whatever is placed under it as a child turns with it, so a part of the floor that changes its picture is a visual under it. It is level and at its own size until it is told otherwise. Whether it is cut at its room is the floor's own (cut at room): the tilting Ceres shaft is not, and fills the display past its terrain's one screen, the room's area taking in what it covers (covers); Ceres Ridley's floor is, drawn only within the room's terrain however it is turned. A screen that shows one by itself draws all of it. In the lighting experiment a room's floor is the picture of its rock (the Ceres shaft's walls and ledges, Ridley's floor): its rock takes the room's light as the tiles' does (terrain light, read where the pixel lies with the floor level), its open part, behind, none.

It has all a [Backdrop](#backdrop) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `picture_corner` | `[across, down]` | The point of the floor its picture's top-left corner lies at: the floor's own corner, or for a picture that reaches past it above or to the left, a point before it, so that the floor's points stay where they are. |
| `cut_at_room` | true or false | Whether, once a room places it, it is drawn only within the room's area, in the room's pixels, however it is turned: Ceres Ridley's floor. Otherwise it is drawn whole and the room's area takes in what it covers, so the tilting Ceres shaft fills the display. |

## TypedWarning

A warning typed out across the screen a letter at a time, as when a self-destruct begins. Its typing begins the update after it is started. Once it is all there and the wait after its last letter has passed, what is listed is told so; the words stay written for as long as the room does. A second wording, in the languages that have one, is put up once the typing has gone on a while, and stays as the words do.

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `message` | text | The warning, by its name in the game's words. |
| `layout_folder` | text | The folder, within the assets tree, of the files that say how each warning is laid out. |
| `subtitle` | text | The warning's second wording, by its name in the warning's layout; empty for none. |

## ViewFloor

A height the view's top is kept at or below for as long as this holds: once the view has followed the player each update, it is brought down to here if it stands higher. Told to "release", it holds no more; told to "hold", it holds again.

| Setting | Written as | What it is |
| --- | --- | --- |
| `present_when` | a [condition](names.md#conditions) | The condition under which the thing is present when its room is set up; null when it always is. |

## WalkingPirate

A walking Space Pirate: it patrols a stretch of floor, turning at walls, ledges and the ends of its beat. When Samus is level with it, it stops and fires three lasers at her, high, middle and low. Some flinch when a shot comes near.

It has all a [SpacePirate](#spacepirate) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `patrol_reach` | a whole number | How far to either side of where it is placed its beat reaches, in pixels. |
| `laser_speed` | a whole number | How fast its lasers fly, in pixels an update. |
| `flinches_from_shots` | true or false | Whether it flinches when one of Samus's shots comes near. |

## WallPirate

A wall Space Pirate: it clings to one wall of a shaft, climbing up and down by chance. When Samus is level with it, it fires a laser across at her and leaps in an arc to the wall opposite.

It has all a [SpacePirate](#spacepirate) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `wall` | `left`: Toward the room's left edge.; `right`: Toward the room's right edge. | The wall it starts on. |
| `laser_speed` | a whole number | How fast its lasers fly, in pixels an update. |
| `slow_jump` | true or false | Whether its leap is the slower of the two. |
| `jump_span` | a whole number | How far across its leap carries it, in pixels: the width of its shaft. |

## Waver

A Waver: it flies across the room rising and falling in a wave, turns round at walls, and rolls over once in every half wave. A floor or ceiling in its way turns the wave back on itself.

It has all a [Enemy](#enemy) has.

## WidenedDoorway

A way out too low to stand in, made as high as a doorway from the room's setting up on, in a world that leads Samus in by it on foot: either end of the ball tunnel between Main Street and Mt. Everest, where she would come to stand in the rock. Map Rando's rooms have both so (sm-json-data's `h_EverestMorphTunnelExpanded`).

It has all a [RoomSequence](#roomsequence) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `exit` | the name of a thing in the room | The way out. |
| `cleared` | `[left, top, width, height]` | The rock above it that is cleared, in the room's blocks: as high as the way out grows. |

## WorkRobot

A Work Robot of the Wrecked Ship. With the power off it stands dead, a solid thing to climb on. With the power on it tramps back and forth, turning at walls and ledges, and fires lasers level, up and down as it goes. It cannot be destroyed, but a shot makes it flinch and holds its fire for a while, and Samus can ride on its head.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `powered` | true or false | Whether the ship's power is on, so that it walks. |
| `pose` | text | For one without power, the timeline of the pose it stands in. |

## YappingMaw

A Yapping Maw: a mouth on a long neck, rooted in the floor or the ceiling. When Samus comes within reach it darts out at her; if it catches her it holds her, helpless, while it draws back and chews, and then lets her go. Frozen or killed, it lets go at once.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `activation_distance` | a whole number | How near Samus must come, in pixels, for it to strike. |
| `strikes_down` | true or false | Whether it hangs from the ceiling and strikes downward. |

## Yard

A Yard: a snail that crawls round whatever it clings to, stopping at each corner to turn. When Samus looks its way it shuts itself in its shell. She can stand on it; running into it kicks it flying, and a shot knocks it into the air too. Kicked, it bounces to rest and then comes after her in a temper, crawling fast, until it has touched her.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `starts_on` | `below`: The surface is beneath it: a floor.; `right`: The surface is to its right: a wall.; `above`: The surface is above it: a ceiling.; `left`: The surface is to its left: a wall. | The surface it starts on. |
| `clockwise` | true or false | Whether it crawls clockwise round what it clings to. |
| `crawl_speed` | a number | How far it crawls each update, as a number of pixels. |

## ZebesDeparture

Samus leaving Zebes: told to start once her gunship has left the planet, it lets the screen go dark over the room, which is still shaking itself apart, and then the ending follows.

It has all a [RoomSequence](#roomsequence) has.

## Zebetite

The Zebetites: the living barriers before Mother Brain. Only one stands at a time. It mends itself a little every update, so it falls only to a quick run of missiles. A hit that empties its health fells it, and it falls on its next turn of its own, which the hit's hurt holds off, standing as it is until then; then the next one along takes its place, and how many have fallen is remembered for good. Some are a single column, some a pair of stubs, one above and one below: the upper is the Zebetite, and it makes the lower on its first turn, as an enemy of its own, as the cartridge's makes its linked half. The two share their health: a hit on either leaves both at what it left the one struck, and both mend; the lower, emptied, simply falls, and the upper's fall brings on the next.

It has all a [Enemy](#enemy) has, and:

| Setting | Written as | What it is |
| --- | --- | --- |
| `fallen_fact` | text | The fact recorded for each one that has fallen, with its number after it. |

## Zoa

A Zoa: it lies hidden until Samus comes near across, rises until it is level with her, and then shoots across the room the way she was, faster and faster. Once its middle has left the enemies' view it is back where it started, hidden again. Nothing in the room stops it.

It has all a [Enemy](#enemy) has.
