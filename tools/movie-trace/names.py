"""The names the Godot game gives what the old room definitions (legacy.py) name, where a tool has to say one for the other."""
import re

import legacy

# The fact recorded when the acid of Lower Norfair's Chozo room is lowered.
CHOZO_ACID_LOWERED = 'lower_norfair_acid_lowered'

# The bosses of each area, by the kind the old progression keeps each as.
AREA_BOSSES = {
    ('Crateria', 'AreaTorizo'): 'bomb_torizo',
    ('Brinstar', 'AreaBoss'): 'kraid', ('Brinstar', 'AreaMiniBoss'): 'spore_spawn',
    ('Norfair', 'AreaBoss'): 'ridley', ('Norfair', 'AreaMiniBoss'): 'crocomire', ('Norfair', 'AreaTorizo'): 'golden_torizo',
    ('WreckedShip', 'AreaBoss'): 'phantoon',
    ('Maridia', 'AreaBoss'): 'draygon', ('Maridia', 'AreaMiniBoss'): 'botwoon',
    ('Tourian', 'AreaBoss'): 'mother_brain',
    ('Ceres', 'AreaBoss'): 'ceres_ridley',
}

# The story events whose names changed on the way over.
EVENT_NAMES = {
    'ZebesTimebombSet': 'escape_started',
    'BabyMetroidEncounterMusicSkipped': 'baby_metroid_music_skipped',
    'MaridiaNoobTubeBroken': 'maridia_tube_broken',
    'CrittersEscaped': 'animals_escaped',
}

# The parts of rooms played as rooms of their own: the part's name, the ways into it, and its place in the room.
LAYOUT_PARTS = {
    'GreenBrinstarMainShaft': ('way_down', ('ToItsLeftSide', 'ToEtecoonEnergyTank'), (256, 0, 768, 3072)),
}


def snake(name: str) -> str:
    """CamelCase as lower-case words joined by underscores."""
    return re.sub(r'(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])', '_', name).lower()


def room_file(room: legacy.Room) -> str:
    """The room's file, by its path in the assets tree (godot/game/world)."""
    return f'rooms/{snake(room.area)}/{snake(room.name)}.room'
