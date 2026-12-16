"""What the old code's per-room routines become: room sequences, the things they move, and backdrops.

Each state of a room in the old code may name a routine run every update ("main") and one run as the room is set up
("setup"), and a background with how it scrolls. Here each becomes what the new project has for it: a room sequence
with the things it is given, an overlay, a watch that records a fact, or a backdrop.
"""
from __future__ import annotations

import re

import camera
import legacy
from enemies import RANDOMIZER_GAME_FACT, Placed, quoted, snake

R = 'res://game/rooms/'
VISUAL = 'res://engine/actors/components/ActorVisual.cs'
OVERLAY = 'res://engine/world/OverlayEffect.cs'
BACKDROP = 'res://engine/world/Backdrop.cs'
BANDED_BACKDROP = 'res://engine/world/BandedBackdrop.cs'

# The statue hall's sequence, which is gone from its room once the hall has settled: what the hall's grey door waits for.
STATUE_HALL = 'StatueHall'
# The setups of a room state whose background is the scrolling sky with its bands drifting: the sky's own, and the
# Landing Site's escape, which lays the same bands before its quake (pinned to the view, it showed the sky's darkest
# rows, #4285); and the bands' file.
SKY_BANDS_SETUPS = {'SpawnScrollingSkyBands', 'LandSkyWithLandingSiteQuake'}
# The open sky over the escape, flashing red and lit by lightning, is the light of the scene: it shines through the
# world's dark (the owner's, 2026-12-01: dimmed, it was all but gone).
SHINING_SKY_SETUPS = {'LandSkyWithLandingSiteQuake'}
SKY_BANDS_FILE = 'backdrops/scrolling_sky_bands.json'
TURNING_FLOOR = 'res://engine/world/TurningFloor.cs'
TRIGGER = 'res://engine/world/Trigger.cs'
EMISSION = 'res://engine/actors/components/SurfaceEmission.cs'
SCREEN = 256

# The routines that are the escape as a room shows it, with how each room's differs.
ESCAPES = {
    'ShakeScreenWithRandomExplosions': {'Outdoors': 'true', 'TurnsHarder': 'false'},
    'RandomEscapeExplosions': {'TurnsHarder': 'false'},
    'ScrollingSkyLandWithEscapeExplosions': {'Outdoors': 'true', 'TurnsHarder': 'false'},
    'ShakeScreenLightHorizontalAndMediumDiagonal': {},
    'ShakeScreenMediumHorizontalAndStrongDiagonal': {},
}

# How hard each room of the escape shakes, by the old setup routine of its escape version. The old game starts a
# shake in some rooms and lets it carry on into the next: the old Tourian shaft keeps the last Tourian room's, and
# the rooms past the one the animals leave by keep that room's.
ESCAPE_SHAKES = {
    'SetZebesTimebombEventAndLightHorizontalShaking': 1, 'SetLightHorizontalRoomShaking': 1,
    'SetMediumHorizontalRoomShaking': 2, 'MediumHorizontalShakingWithRisingAcid': 2, 'AutoDestroyWallDuringEscape': 2,
    'OpenRescuedAnimalsPassageAndQuake': 3, 'TurnWallIntoShotBlocksDuringEscape': 3, 'None': 3, 'LandSkyWithLandingSiteQuake': 3,
}

# What of a room a shake throws about, as the engine numbers them (ShakeReach).
SHAKE_TILES, SHAKE_TILES_AND_BACKDROPS, SHAKE_EVERYTHING, SHAKE_BACKDROPS_AND_THINGS = '0', '1', '2', '3'

# What each room of the escape shakes, by the old setup routine of its escape version: the Landing Site's quake
# shakes its blocks alone; every other escape room's shakes the blocks, what lies behind them and what stands in it.
ESCAPE_TILES_ALONE = {'LandSkyWithLandingSiteQuake'}

# The setups that end, as the room is set up, whatever harder spell of shaking the room before left: the old game's
# two that clear the diagonal quake.
ESCAPE_STARTS_AFRESH = {'SetLightHorizontalRoomShaking', 'MediumHorizontalShakingWithRisingAcid'}

# What the escape's blasts are shown and heard by: the old game's small blast, puff of smoke, smoke and two clouds of
# dust, and the sounds of a small blast and of a big one.
ESCAPE_BLASTS = {
    'SmallExplosionEffect': 'effects/small_explosion.json', 'DustPuffEffect': 'effects/smoke_puff.json',
    'SmokeEffect': 'effects/smoke.json', 'ShortDustCloudEffect': 'effects/short_big_dust_cloud.json',
    'BigDustCloudEffect': 'effects/big_dust_cloud.json',
    'SmallExplosionSound': 'enemy_small_explosion', 'SmokeSound': 'enemy_big_explosion',
}

# The terrain patches a room's escape version has in place, by the old setup routine that made the change.
ESCAPE_PATCHES = {'TurnWallIntoShotBlocksDuringEscape': 'wall_shot_blocks'}

# The wall of the old Tourian shaft that gives way in the escape: the old setup routine that places it, the patch
# that opens it, the point Samus passes to set it off (OldTourianEscapeShaftWallObjectDefinitions.WakePoint), the
# middle of the wall its blast is left at (OldTourianEscapeShaftWallExplosionAnimationDefinitions: XPosition,
# YPosition), and the blast, a shot whose own timeline throws it by chance and sounds it.
ESCAPE_WALL_SETUP = 'AutoDestroyWallDuringEscape'

# Shaktool's room: the old setup routine that places its controller, and how far across Samus's place must have
# passed for the path to count as cleared (ShaktoolRoomDefinitions.ClearedPathXBoundary).
SHAKTOOL_SETUP = 'SpawnShaktoolController'
SHAKTOOL_PATH_END = 840

# Where the path counts as cleared by one who comes in at its far end in a randomizer game, and that way in (Map Rando's
# shaktool.asm, #5064).
SHAKTOOL_PATH_START, SHAKTOOL_FAR_ENTRY = 256, 'ToSpringball'
ESCAPE_WALL = {'Patch': 'escape_wall_destroyed', 'BlastAt': (272, 2184), 'BlastShot': 'rooms/escape_shaft_wall_blast.json'}
ESCAPE_WALL_POINT = (240, 2080)


def past_point(name: str, point: tuple[int, int], room: legacy.Room, what: str) -> Placed:
    """
    A trigger that fires once Samus's own place is strictly right of and strictly below a point, wherever in the room
    that is: how the cartridge's escape sets off what it watches a point for.
    """
    left, top = point[0] + 1, point[1] + 1
    return Placed(TRIGGER, name, {
        'Size': f'Vector2i({room.screens[0] * SCREEN - left}, {room.screens[1] * SCREEN - top})', 'MeetsMiddle': 'true', 'What': quoted(what)},
        at=(left, top), enemy=False)

# Maridia's tube: the ride that starts as Samus comes in by each of its room's exits, with how far it moves her on
# its first update and how much that gains each update, in pixels; negative is upward.
TUBE_RIDES = (('RideUp', 'ToOasis', -1.0, -0.125), ('RideDown', 'ToPlasmaSpark', 1.0, 0.125))

# The old code's backgrounds that are no picture: none, the layer a boss's body is drawn on, and that layer cleared.
NOT_PICTURES = {'null', 'BossBody', 'Cleared', 'KraidAlive'}

# The guardians of the Tourian statue, each with a visual and a grey one over it, in the order they are drawn:
# Kraid and Draygon are part of the backdrop's picture and lie under the rest, and Ridley's statue is drawn over
# Phantoon's, as the cartridge draws them.
GUARDIANS = ['Kraid', 'Draygon', 'Phantoon', 'Ridley']


def sequence(script: str, name: str, properties: dict[str, str], **more) -> Placed:
    return Placed(R + script, name, properties, at=None, enemy=False, kind='Node', **more)


def share(scroll: str) -> str:
    """How much of the room's scrolling a background follows along one axis: all of it, a part, or none."""
    if 'ParallaxRate' in scroll:
        top, bottom = legacy.numbers(scroll[scroll.index('ParallaxRate'):])[:2]
        return repr(top / bottom)
    return '0' if 'Fixed' in scroll else '1'


# Where on a turning floor the old game lays the pictures it shows there: the elevator's pad, the capsule Ridley
# carries, and his wings.
FLOOR_PLATFORM_AT = (112, 96)
# The lamp at the foot of the elevator's dock, which the asset extractor cuts out of the shaft's picture as a picture of
# its own, at the same place (#4547).
FLOOR_LAMP_AT = (117, 123)
FLOOR_CAPSULE_AT = (32, 80)
FLOOR_WINGS_AT = (0, 0)


def floor_picture(name: str) -> str:
    """One of the pictures shown on a turning floor, which is kept once for each set of graphics it is coloured by."""
    return f'backdrops/{{graphics}}/ceres_{name}.png'


def strings(values: list[str]) -> str:
    """A list of text as a scene writes one."""
    return 'Array[String]([' + ', '.join(quoted(value) for value in values) + '])'


class Sequences:
    """The sequences and backdrops of one version of a room."""

    def __init__(self, room: legacy.Room, state: legacy.State, chosen_on: str, ctx, named: dict[str, Placed], landing: tuple[str, str],
                 things: list[Placed]) -> None:
        """
        `chosen_on` is the condition the version is chosen on, empty for the one with none; `named` holds what the
        version has placed so far, by name, the first of each name; `landing` is the scene and entry point Ceres's
        elevator leads to; `things` is everything the version has placed so far.
        """
        self.placed: list[Placed] = []
        self.links: list[tuple[Placed, str, object]] = []
        whole = f'Vector2i({room.screens[0] * SCREEN}, {room.screens[1] * SCREEN})'

        # The background, where the room has a picture of its own for one; a room's layout draws the others.
        if state.background not in NOT_PICTURES and 'TurningFloor' not in state.properties and state.setup in SKY_BANDS_SETUPS:
            # The scrolling sky: its rows are the room's rows, so it moves down the screen with the room, and it does
            # not follow the view across; each band of it drifts by itself. The scroll the state gives its background
            # is not what its lines are shown by.
            self.placed.append(Placed(BANDED_BACKDROP, 'Backdrop', {
                'Picture': quoted(f'backdrops/{{graphics}}/{snake(state.background)}.png'),
                'ScrollShare': 'Vector2(0, 1)',
                'BandsFile': quoted(SKY_BANDS_FILE),
                **({'Shines': 'true'} if state.setup in SHINING_SKY_SETUPS else {})}, at=(0, 0), enemy=False))

        elif state.background not in NOT_PICTURES and 'TurningFloor' not in state.properties:
            modes = legacy.call_arguments(state.background_scroll)
            self.placed.append(Placed(BACKDROP, 'Backdrop', {
                # A background is coloured by the room's set of graphics, so its picture is kept once for each set.
                'Picture': quoted(f'backdrops/{{graphics}}/{snake(state.background)}.png'),
                'ScrollShare': f'Vector2({share(modes[0])}, {share(modes[1])})',
                # The escape's open sky elsewhere shines as the Landing Site's does (SHINING_SKY_SETUPS).
                **({'Shines': 'true'} if snake(state.background).startswith('scrolling_sky') else {})}, at=(0, 0), enemy=False))

        elif state.background == 'null':
            # What the level draws behind itself, which is kept as one picture for each set of graphics it is drawn in.
            modes = legacy.call_arguments(state.background_scroll)
            self.placed.append(Placed(BACKDROP, 'Backdrop', {
                'Picture': quoted(f'backdrops/{{graphics}}/level_{snake(state.level)}.png'),
                'ScrollShare': f'Vector2({share(modes[0])}, {share(modes[1])})'}, at=(0, 0), enemy=False))

        if room.area == 'Brinstar':
            # The plants that seize Samus are blocks of the layout: one watcher finds and plays whichever the room has.
            self.placed.append(sequence('brinstar/SamusEaters.cs', 'Plants', {
                'StartsWhen': ctx.always(), 'DataFile': quoted('objects/samus_eater.json')}))
        if 'BossDead' in chosen_on and any(thing.boss == 'kraid' for thing in things):
            # A room where Kraid has been beaten shows, as it is set up, the colours his death's last fade ends on:
            # the old Kraid's body shows them as his defeated room loads.
            self.placed.append(sequence('brinstar/KraidRoomColours.cs', 'KraidColours', {
                'StartsWhen': ctx.always(), 'DataFile': quoted('bosses/kraid.json')}))
        if state.main in ESCAPES:
            # Tourian's way out is come to only in the escape on the cartridge. A randomizer's world may lead through it
            # before, and it shakes and blows up only once the escape has begun, as Map Rando has it (#5063).
            escaping = ctx.always() if chosen_on or room.area != 'Tourian' else ctx.any_of([
                ctx.none_of([ctx.fact(RANDOMIZER_GAME_FACT)]), ctx.fact('escape_started')])
            self.placed.append(sequence('EscapeRoom.cs', 'Escape', {
                'StartsWhen': escaping, **ESCAPES[state.main], 'ShakeStrength': str(ESCAPE_SHAKES[state.setup]),
                'Reach': SHAKE_TILES if state.setup in ESCAPE_TILES_ALONE else SHAKE_EVERYTHING,
                **({'StartsShakeAfresh': 'true'} if state.setup in ESCAPE_STARTS_AFRESH else {}),
                **{name: quoted(value) for name, value in ESCAPE_BLASTS.items()}}))
        elif state.setup in ESCAPE_STARTS_AFRESH:
            raise ValueError(f'{room.name}: the setup {state.setup} ends the escape\'s harder shaking, and the room has no escape to end it in')
        if state.setup == SHAKTOOL_SETUP:
            # The watch on Shaktool's room, which records the path cleared once Samus is past its far end.
            self.placed.append(sequence('maridia/ShaktoolPath.cs', 'ShaktoolPath', {
                'StartsWhen': ctx.always(), 'ClearedPast': str(SHAKTOOL_PATH_END), 'RememberedAs': quoted('shaktool_cleared_path'),
                'FarEntry': quoted(SHAKTOOL_FAR_ENTRY), 'ClearedBackTo': str(SHAKTOOL_PATH_START)}))
            # The room's screens but the first are shut to the view until a power bomb opens them. In a randomizer game Samus
            # may come in at the far end, and they stand open, as Map Rando leaves them.
            for column in range(1, room.screens[0]):
                self.placed.append(Placed(camera.ZONE, f'ShaktoolScreen{column}', {'ToldAtSetup': quoted(camera.WORDS['Open'])},
                                          at=(column * SCREEN, 0), enemy=False, only_when=ctx.fact(RANDOMIZER_GAME_FACT)))
        if state.setup == ESCAPE_WALL_SETUP:
            # The wall stands until Samus passes its point, and then gives way with a blast.
            wall = sequence('crateria/EscapeShaftWall.cs', 'EscapeWall', {
                'Patch': quoted(ESCAPE_WALL['Patch']), 'BlastAt': 'Vector2i({}, {})'.format(*ESCAPE_WALL['BlastAt']),
                'BlastShot': quoted(ESCAPE_WALL['BlastShot'])})
            passed = past_point('PastEscapeWall', ESCAPE_WALL_POINT, room, 'open')
            self.placed += [wall, passed]
            self.links.append((passed, 'Target', wall))
        if state.setup == 'OpenRescuedAnimalsPassageAndQuake':
            # The way the animals left by stands open once they have been set free. The cartridge's passage shakes
            # nothing as it opens: the room's shaking is the escape's own.
            relay = Placed('res://engine/world/Relay.cs', 'AnimalsPassage', {'Rules': 'patches:open:animals_passage_open'},
                           at=None, enemy=False, kind='Node')
            opens = Placed(TRIGGER, 'AnimalsGone', {'Size': whole, 'What': quoted('open'), 'OnlyWhen': ctx.fact('animals_escaped')},
                           at=(0, 0), enemy=False)
            self.placed += [relay, opens]
            self.links.append((opens, 'Target', relay))
        if state.setup == 'SetCollectedMap':
            self.placed.append(sequence('RoomWatch.cs', 'MapKnown', {
                'StartsWhen': ctx.always(), 'Until': ctx.always(), 'Records': f'PackedStringArray("map revealed: {snake(room.area)}")'}))

        if room.area == 'Ceres':
            self.ceres(state, 'BossDead' in chosen_on, ctx, named, landing, things)
        if state.main == 'ScrollingSkyLand' and 'Gunship' in named:
            landing_sequence = sequence('crateria/GunshipLanding.cs', 'Landing', {'StartsAtEntry': quoted('AtZebesArrival')})
            departure = sequence('crateria/ZebesDeparture.cs', 'Departure', {})
            self.placed += [landing_sequence, departure]
            self.links.append((landing_sequence, 'Gunship', named['Gunship']))
            self.links.append((named['Gunship'], 'ToldWhenAway', [departure]))
        if state.main == 'ScrollingSkyLandWithEscapeExplosions' and 'Gunship' in named:
            departure = sequence('crateria/ZebesDeparture.cs', 'Departure', {})
            self.placed.append(departure)
            self.links.append((named['Gunship'], 'ToldWhenAway', [departure]))
        if state.main == 'CrocomireRoomShaking' and 'Crocomire' in named:
            shaking = sequence('norfair/CrocomireRoomShaking.cs', 'WallRattles', {'StartsWhen': ctx.always()},
                               only_when=named['Crocomire'].only_when)
            self.placed.append(shaking)
            self.links.append((shaking, 'Crocomire', named['Crocomire']))
        if state.setup == 'RunStatueUnlockingAnimations':
            self.statue_hall(ctx, named)
        if state.main == 'DachoraShaftCamera':
            # While the screen over the top of the shaft is open to the view, the view is drawn toward the shaft.
            shaft = sequence('brinstar/DachoraShaftCamera.cs', 'ShaftCamera', {'StartsWhen': ctx.always()})
            self.placed.append(shaft)
            self.links.append((shaft, 'ShaftTop', named['Screen4x1']))
        if state.main == 'MaridiaElevatube':
            # The tube takes whoever comes in at one end out at the other: a ride for each end, started by coming
            # in there.
            for name, entry, speed, gain in TUBE_RIDES:
                self.placed.append(sequence('maridia/TubeRide.cs', name, {
                    'StartsAtEntry': quoted(entry), 'StartSpeed': repr(speed), 'Gain': repr(gain)}))

    def ceres(self, state: legacy.State, ridley_gone: bool, ctx, named: dict[str, Placed], landing: tuple[str, str],
              things: list[Placed]) -> None:
        # The old station's quake is kept going by the room's doors, or its elevator room's wall, and shakes the whole
        # room but Samus; the door of Ridley's room keeps one that leaves the room's blocks still.
        ridley_door = any(thing.name == 'RidleyRoomDoor' for thing in things)
        shaking = sequence('ceres/CeresShaking.cs', 'Shaking', {
            'StartsWhen': ctx.always(), 'Reach': SHAKE_BACKDROPS_AND_THINGS if ridley_door else SHAKE_EVERYTHING})
        self.placed.append(shaking)
        doors = [thing for thing in things if thing.name in ('CeresDoor', 'RidleyRoomDoor', 'ElevatorDoor')]
        if doors:
            # A door takes its other colours as its room is set up once Ridley has left his: the old door chose
            # between its two looks as it was made, by whether he had yet escaped.
            colours = sequence('ceres/CeresDoorColours.cs', 'DoorColours', {
                'StartsWhen': ctx.fact('ceres_ridley_escaped'), 'ColoursFile': quoted('objects/ceres_doors_escaping.json')})
            self.placed.append(colours)
            self.links.append((colours, 'Doors', doors))
        if 'Haze' in state.setup:
            # The haze is one colour while Ridley is on the station and another once he is gone.
            look = 'effects/ceres_haze_escape.json' if ridley_gone else 'effects/ceres_haze.json'
            self.placed.append(Placed(OVERLAY, 'Haze', {
                'EffectName': quoted('ceres_haze'), 'LookFile': quoted(look)}, at=(0, 0), enemy=False))
        if state.main == 'SpawnCeresPreElevatorHallFallingDebris':
            self.placed.append(sequence('ceres/CeresDebris.cs', 'Debris', {
                'StartsWhen': ctx.fact('ceres_self_destruct_started'),
                'LightPiece': quoted('effects/ceres_debris_light.json'), 'DarkPiece': quoted('effects/ceres_debris_dark.json')}))
        # The room's version after his getaway runs the same routine on the cartridge and has no floor to turn: the
        # floor and the getaway are placed only where the room has one.
        if state.main == 'CeresRidleyGetaway' and 'TurningFloor' in state.properties:
            # The floor he flies off over is put away until he does: the room rests on its own picture.
            # Nothing shows beyond its edges: the cartridge's floor for his flight does not come round again, as
            # the shaft's does.
            floor = Placed(TURNING_FLOOR, 'Floor', {'Picture': quoted('backdrops/{graphics}/ceres_ridley_floor.png'), 'Repeats': 'false', 'CutAtRoom': 'true', 'visible': 'false'}, at=(0, 0), enemy=False,
                           children=[('Capsule', VISUAL, {'position': f'Vector2{FLOOR_CAPSULE_AT}'}),
                                     ('Wings', VISUAL, {'position': f'Vector2{FLOOR_WINGS_AT}'})])
            getaway = sequence('ceres/CeresGetaway.cs', 'Getaway', {
                # The capsule tumbles and his wings beat through the old game's own pictures, in its order.
                'CapsulePictures': strings([floor_picture(name) for name in ('baby_vertical', 'baby_round', 'baby_horizontal', 'baby_round')]),
                'WingPictures': strings([floor_picture(name) for name in ('wings_raised', 'wings_lowered')]),
                # What each of those pictures leaves where Samus's stride reads the pace the cartridge never wrote.
                'WingLeftoversFile': quoted('objects/ceres_getaway_wings.json'),
                'HeadingWords': quoted('text/emergency.json'), 'Message': quoted('ceres_self_destruct_warning'),
                'Subtitle': quoted('ceres_self_destruct_subtitle'),
                # The old getaway asks for his departure's sound on its first update, at the ordinary priority.
                'GetawaySound': quoted('enemy_ceres_ridley_getaway')})
            self.placed += [floor, getaway]
            self.links.append((getaway, 'Floor', floor))
            self.links.append((getaway, 'ToldWhenCountdownBegins', [shaking]))
            if 'Ridley' in named:
                self.links.append((named['Ridley'], 'ToldWhenGone', [getaway]))
        if state.main == 'CeresElevatorShaft':
            # The cartridge shows a room's picture from the row below the view's, and draws what stands in it where
            # its place says: the shaft, which is all the room's picture, lies a row above the room's own rows, so
            # the black that hides the landing pad until the platform lands covers its top row.
            # The platform she lands on gives off light of its own as it flickers, as the arrival's pad does (#4377);
            # and the lamp at the foot of its dock, in the colours the room's glow throbs it in (#4547).
            floor = Placed(TURNING_FLOOR, 'Floor', {'Picture': quoted('backdrops/{graphics}/ceres_elevator_shaft.png'), 'LiesAt': 'Vector2i(0, -1)'}, at=(0, 0), enemy=False,
                           children=[('Platform', VISUAL, {'position': f'Vector2{FLOOR_PLATFORM_AT}'}),
                                     ('PlatformGlow', EMISSION, {'Visual': 'NodePath("../Platform")'}),
                                     ('Lamp', VISUAL, {'position': f'Vector2{FLOOR_LAMP_AT}', 'Picture': quoted(floor_picture('elevator_lamp'))}),
                                     ('LampGlow', EMISSION, {'Visual': 'NodePath("../Lamp")', 'FollowsColours': 'true'})])
            self.placed.append(floor)
            if 'ElevatorDoor' in named:
                self.links.append((named['ElevatorDoor'], 'Floor', floor))
            if ridley_gone:
                shaft = sequence('ceres/CeresShaft.cs', 'Shaft', {
                    'StartsWhen': ctx.always(), 'LandingRoom': quoted(landing[0]), 'LandingEntry': quoted(landing[1])})
                self.placed.append(shaft)
                self.links.append((shaft, 'Floor', floor))
                # The steam tilts with Samus; the room's doors do not.
                steam = [thing for thing in things if thing.name == 'Steam']
                if steam:
                    self.links.append((shaft, 'Steam', steam))
            else:
                arrival = sequence('ceres/CeresArrival.cs', 'Arrival', {
                    'StartsAtEntry': quoted('AtCeresElevator'),
                    'PadTimeline': quoted('objects/ceres_arrival_pad.json'),
                    'PlatformTimeline': quoted('objects/ceres_arrival_platform.json'),
                    # The floor's own platform, which the arrival's black covers until she lands (#4548).
                    'Covers': 'NodePath("../Floor/Platform")'})
                # Its pictures stand in the room, not under the sequence (no drawn thing), so they are drawn where the
                # room is on the display.
                pad = Placed(VISUAL, 'ArrivalPad', {}, at=(0, 0), enemy=False, every_version=True)
                platform = Placed(VISUAL, 'ArrivalPlatform', {}, at=(0, 0), enemy=False, every_version=True)
                # The pad gives off light of its own, as the station's lit machinery (#3999); the platform, black, none.
                glow = Placed(EMISSION, 'ArrivalPadGlow', {}, at=(0, 0), enemy=False, every_version=True)
                self.placed += [arrival, pad, platform, glow]
                self.links.append((arrival, 'Pad', pad))
                self.links.append((arrival, 'Platform', platform))
                self.links.append((glow, 'Visual', pad))

    def statue_hall(self, ctx, named: dict[str, Placed]) -> None:
        # The statue is a plain thing the hall's sequence moves and shows: its base, a visual for each guardian, and a
        # grey one over each. It stands at the corner of the room's backdrop, which is the picture the statue is part
        # of and sinks with it; the hall's data says where each picture lies from there. The base is drawn over the
        # guardians, as the cartridge draws it.
        # Each guardian's eyes glow as they are lit (#3999): a glow over each that shines by its pictures' maps.
        statue = Placed('', 'Statue', {}, at=(0, 0), enemy=False,
                        children=[(guardian + grey, VISUAL, {}) for guardian in GUARDIANS for grey in ('', 'Grey')] + [('Base', VISUAL, {})]
                        + [(guardian + 'Glow', EMISSION, {'Visual': f'NodePath("../{guardian}")', 'GlowsByMap': 'true', 'Strength': '1.2'})
                           for guardian in GUARDIANS])
        hall = sequence('crateria/TourianStatueHall.cs', STATUE_HALL, {
            'DataFile': quoted('rooms/tourian_statue_hall.json'), 'StartsWhen': ctx.always(), 'ClearPatch': quoted('floor_clear')})
        self.placed += [statue, hall]
        self.links.append((hall, 'Statue', statue))
        backdrop = next(placed for placed in self.placed if placed.name == 'Backdrop')
        # The backdrop the statue is part of goes up and down with the room, as the cartridge shows it in this room
        # whatever its state's scroll says (the camera's top row and the statue's descent), so the sunk statue stays
        # where the room has it once the view goes down to the room's lower screen (#4424).
        across = backdrop.properties['ScrollShare'].removeprefix('Vector2(').split(',')[0]
        backdrop.properties['ScrollShare'] = f'Vector2({across}, 1)'
        self.links.append((hall, 'Backdrop', backdrop))
        if 'Screen0x1' in named:
            self.links.append((hall, 'UpperView', named['Screen0x0']))
            self.links.append((hall, 'LowerView', named['Screen0x1']))
