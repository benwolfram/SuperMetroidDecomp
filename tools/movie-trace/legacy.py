"""The old code's room definitions, as the room tools read them.

The C# port held every room's structure in definition files: which rooms there are, the versions ("states") of each,
what enemies and room objects each version places and where, where each door leads, and the few numbers of the bosses'
rooms the rooms are built with. The tools read those files as text until they were cut back to what the asset extractor
reads (#4764). What the tools read of them is kept, as it was read, in legacy-definitions.json, as
tools/movie-trace/cartridge-tables.json keeps the cartridge's tables. Many of its values are still the old code's
expressions, as text; the helpers here take those apart.
"""
from __future__ import annotations

import json
import os
import re
from dataclasses import dataclass, field

DEFINITIONS = os.path.join(os.path.dirname(__file__), 'legacy-definitions.json')
_definitions: dict | None = None


def matching(text: str, start: int) -> int:
    """The index just past the bracket that closes the one at `start`, which is a `(`, `[` or `{`."""
    pairs = {'(': ')', '[': ']', '{': '}'}
    close = pairs[text[start]]
    depth, at, quote = 0, start, ''
    while at < len(text):
        c = text[at]
        if quote:
            if c == '\\':
                at += 1
            elif c == quote:
                quote = ''
        elif c in '"\'':
            quote = c
        elif c == text[start]:
            depth += 1
        elif c == close:
            depth -= 1
            if depth == 0:
                return at + 1
        at += 1
    raise ValueError('a bracket is never closed, from: ' + text[start:start + 80])


def split_arguments(text: str) -> list[str]:
    """The arguments of a list, split at its top-level commas; `text` is what lies between the brackets."""
    parts, depth, quote, last = [], 0, '', 0
    for at, c in enumerate(text):
        if quote:
            if c == quote and text[at - 1] != '\\':
                quote = ''
        elif c in '"\'':
            quote = c
        elif c in '([{<':
            depth += 1
        elif c in ')]}>':
            depth -= 1
        elif c == ',' and depth == 0:
            parts.append(text[last:at].strip())
            last = at + 1
    tail = text[last:].strip()
    if tail:
        parts.append(tail)
    return parts


def call_arguments(expression: str) -> list[str]:
    """The arguments of an expression's outermost call: `new Foo(a, b)` or `Foo.Bar(a, b)` gives [a, b]."""
    start = expression.index('(')
    return split_arguments(expression[start + 1:matching(expression, start) - 1])


def last_name(expression: str) -> str:
    """The last name of a dotted reference: `Rooms.RoomDefinitions.Parlor` gives `Parlor`."""
    return expression.strip().rsplit('.', 1)[-1]


def numbers(expression: str) -> list[int]:
    return [int(number) for number in re.findall(r'-?\d+', expression)]


@dataclass
class Room:
    name: str
    area: str
    map_cell: tuple[int, int]
    screens: tuple[int, int]
    properties: dict[str, str] = field(default_factory=dict)


@dataclass
class Placement:
    """One enemy an enemy population places."""
    enemy: str
    at: tuple[int, int] | None
    arguments: list[str]
    settings_type: str
    settings: dict[str, str]


@dataclass
class ObjectPlacement:
    """One room object an object population places: its block, and what is set up there."""
    block: tuple[int, int]
    setup_type: str
    setup: str


@dataclass
class State:
    """One version of a room, as the old code holds it."""
    name: str
    level: str
    graphics_set: str
    music: str
    fx: str
    enemies: str
    background_scroll: str
    scroll: str
    main: str
    objects: str
    background: str
    setup: str
    properties: dict[str, str] = field(default_factory=dict)


@dataclass
class Door:
    name: str
    to_room: str
    direction: str
    closing: str
    object_block: tuple[int, int] | None
    to_screen: tuple[int, int]
    speed: str
    setup: str
    exchanges_maps: bool = False


def object_placement(entry: str) -> ObjectPlacement | None:
    """An entry of an object population as a placement; None for an entry that is a spread list."""
    if not entry.startswith('new('):
        return None
    arguments = call_arguments(entry)
    block = numbers(arguments[0])
    setup = arguments[1]
    kind = re.match(r'new (\w+)', setup)
    return ObjectPlacement((block[0], block[1]), kind.group(1) if kind else last_name(setup), setup)


def _decoded(value):
    """A value of legacy-definitions.json as it was read: its dataclasses, tuples, sets and keys that are not text."""
    if isinstance(value, list):
        return [_decoded(item) for item in value]
    if not isinstance(value, dict):
        return value
    if '$type' in value:
        kind = _KINDS[value['$type']]
        return kind(**{name: _decoded(item) for name, item in value.items() if name != '$type'})
    if '$tuple' in value:
        return tuple(_decoded(item) for item in value['$tuple'])
    if '$set' in value:
        return {_decoded(item) for item in value['$set']}
    if '$pairs' in value:
        return {_decoded(key): _decoded(item) for key, item in value['$pairs']}
    return {key: _decoded(item) for key, item in value.items()}


def _read(name: str):
    """What the tools read of the old definitions under `name`, made anew on each call so that no caller shares it."""
    global _definitions
    if _definitions is None:
        with open(DEFINITIONS, encoding='utf-8') as source:
            _definitions = json.load(source)
    return _decoded(_definitions[name])


def rooms() -> dict[str, Room]:
    return _read('rooms')


def states() -> dict[str, State]:
    return _read('states')


def state_choices() -> dict[str, tuple[str, list[tuple[str, str]]]]:
    """For each room: its default state, and its other states with the condition each is chosen on, first match first."""
    return _read('state_choices')


def boss_kinds() -> set[str]:
    """The enemy kinds whose definition names a boss: a room that places one counts as that boss's room."""
    return _read('boss_kinds')


def enemy_populations() -> dict[str, list[Placement]]:
    return _read('enemy_populations')


def population_names() -> dict[str, str]:
    """Each enemy population's own name, the one the installation lists the looks of its enemies under, by the name a room state gives it."""
    return _read('population_names')


def death_quotas() -> dict[str, int]:
    """For each enemy population, how many kills clear its room; none for a population that places nothing."""
    return _read('death_quotas')


def object_populations() -> dict[str, list[str]]:
    """Each object population's entries, as text: a placement `new(new(x, y), new SomeSetup(...))` or a spread list."""
    return _read('object_populations')


def doors() -> dict[str, Door]:
    return _read('doors')


def scroll_layouts() -> dict[str, object]:
    """
    Each scroll layout a room state can name: the state of every screen, row by row; or, for a layout that fits
    any room, the one state its bottom row has.
    """
    return _read('scroll_layouts')


def scroll_changes() -> dict[str, list[tuple[tuple[int, int], str]]]:
    """Each change a scroll trigger can make: the screens it sets and the state it gives each."""
    return _read('scroll_changes')


def door_setups() -> dict[str, list[tuple[tuple[int, int], str]]]:
    """Each door setup that changes the scrolling of the room it leads into: the screens it sets."""
    return _read('door_setups')


def room_fx() -> dict[str, dict]:
    """
    Each effect selection a room state can name: the effect shown on coming in by each of certain doors, and the
    effect shown otherwise.
    """
    return _read('room_fx')


def load_stations() -> dict[str, tuple[str, tuple[int, int], tuple[int, int]]]:
    """The places play can begin at: for each, the door that leads to its room, where Samus is put there, and where the view is."""
    return _read('load_stations')


def camera_leads() -> dict[str, tuple[int, int]]:
    """How far above Samus the view's top makes for, by the name of a room's camera lead: while she moves any way but up, and while she moves up."""
    return _read('camera_leads')


def horizontal_tracking_lead() -> int:
    """How far either side of the view's middle Samus is kept by the way she faces (HorizontalCameraTargetDefinitions.NormalTrackingLead)."""
    return _read('horizontal_tracking_lead')


def lava_bubbling() -> dict:
    """Lava's bubbling: the liquid's moves between one bubbling and the next, and the enemy sounds it takes in turn (LavaAcidWaveDefinitions)."""
    return _read('lava_bubbling')


def mother_brain_escape_door() -> dict:
    """The door Mother Brain's death makes: its first block, how many blocks tall it is, and the door it is."""
    return _read('mother_brain_escape_door')


def spore_spawn_lowest_camera_y() -> int:
    """The lowest the view's top goes in Spore Spawn's room until it dies."""
    return _read('spore_spawn_lowest_camera_y')


def crocomire_corpse() -> tuple[int, int]:
    """Where Crocomire's skeleton lies in a room where it has been beaten."""
    return _read('crocomire_corpse')


def kraid_scrolls() -> dict[str, dict[tuple[int, int], str]]:
    """The screens Kraid's room has as it is set up ('initial') and once Kraid has grown ('grown'), with each one's state."""
    return _read('kraid_scrolls')


def kraid_lint_parts() -> dict[str, dict[str, int]]:
    """Each spike of Kraid's belly, by part: its height on Kraid, how far left it comes out, and when it first does."""
    return _read('kraid_lint_parts')


def kraid_nail_launch_delay() -> int:
    """How long each of Kraid's nails waits longer to launch than the one before it."""
    return _read('kraid_nail_launch_delay')


def botwoon_opened_screens() -> list[tuple[int, int]]:
    """The screens Botwoon's wall opens to the view as it begins to fall."""
    return _read('botwoon_opened_screens')


def chozo_statue_screens() -> dict[str, list[tuple[int, int]]]:
    """The screens the Wrecked Ship's Chozo statue opens and shuts as it takes Samus and frees her, by the old code's names."""
    return _read('chozo_statue_screens')


def baby_metroid_closing_screens() -> list[tuple[int, int]]:
    """The screens the baby Metroid shuts to the view as it wakes."""
    return _read('baby_metroid_closing_screens')


def mother_brain_turrets() -> dict:
    """The turrets of Mother Brain's room: the ring of their directions ('ways'), and each turret's place and directions."""
    return _read('mother_brain_turrets')


def mother_brain_arena_closed_screen() -> tuple[int, int]:
    """The screen the view is shut into as Mother Brain holds Samus."""
    return _read('mother_brain_arena_closed_screen')


def mother_brain_escape_flashes() -> list[str]:
    """The colour effects Mother Brain's death starts for the escape."""
    return _read('mother_brain_escape_flashes')


def room_colour_effects() -> dict[str, dict]:
    """
    Each of the old code's colour effects that shows on a room's own pictures, by name: how it starts and what it
    watches, with the height it watches Samus against where it watches that.
    """
    return _read('room_colour_effects')


_KINDS = {kind.__name__: kind for kind in (Room, Placement, ObjectPlacement, State, Door)}
