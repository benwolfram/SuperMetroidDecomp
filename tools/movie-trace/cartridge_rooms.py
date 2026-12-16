"""Writes godot/game/tests/movies/CartridgeRooms.Generated.cs: each room's address on the cartridge, with the scene the
Godot game plays it from.

The addresses are the old table's, kept in tools/movie-trace/cartridge-tables.json ("rooms");
the rooms are named as names.py names them (room_file). With them go the
parts of a room the game plays as rooms of their own (its LAYOUT_PARTS): the cartridge's level holds both
sides of such a room, the game only the one it was entered into, and a door between them loads the room again on both, so
the check compares the cartridge's enemies of the side the game plays. The table is the movie tests' alone: the oracle's
side of a comparison, which the game never reads.

Run from anywhere: python tools/movie-trace/cartridge_rooms.py
"""
import json
import os
import sys

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), '..', '..'))
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import legacy  # noqa: E402
from names import LAYOUT_PARTS, room_file  # noqa: E402

TABLE = os.path.join(ROOT, 'tools', 'movie-trace', 'cartridge-tables.json')
OUT = os.path.join(ROOT, 'godot', 'game', 'tests', 'movies', 'CartridgeRooms.Generated.cs')


def main() -> int:
    rooms = legacy.rooms()
    listed = list(json.load(open(TABLE, encoding='utf-8'))['rooms'].items())
    if not listed:
        raise SystemExit('the old table of room addresses lists nothing this can read')
    lines = [
        '// Written by tools/movie-trace/cartridge_rooms.py from the old table of room addresses. Do not edit: run the tool again.',
        '#nullable enable',
        'namespace Game.Tests.Movies;',
        '',
        '/// <summary>Each room\'s address on the cartridge, with the scene the game plays it from: the oracle\'s side of a movie\'s check.</summary>',
        'public static class CartridgeRooms',
        '{',
        '    /// <summary>The scene of the room the cartridge keeps at <paramref name="address"/>.</summary>',
        '    /// <exception cref="System.Collections.Generic.KeyNotFoundException">The cartridge keeps no room there.</exception>',
        '    public static string SceneOf(int address) => Scenes.TryGetValue(address, out string? scene)',
        '        ? scene',
        '        : throw new System.Collections.Generic.KeyNotFoundException($"The cartridge keeps no room at ${address:X4}.");',
        '',
        '    private static readonly System.Collections.Generic.Dictionary<int, string> Scenes = new()',
        '    {',
    ]
    for address, name in sorted(listed):
        if name not in rooms:
            raise SystemExit(f'the room {name} at ${address} is not among the old room definitions')
        scene = room_file(rooms[name])
        if not os.path.exists(os.path.join(ROOT, 'godot', 'game', 'world', scene)):
            raise SystemExit(f'the room {name} at ${address} has no file at {scene}')
        lines.append(f'        [0x{address.upper()}] = "{scene}",')
    lines += [
        '    };',
        '',
        '    /// <summary>',
        "    /// Whether a place of the cartridge's level lies on the side of <paramref name=\"scene\"/> that the game plays in",
        "    /// <paramref name=\"layoutFile\"/>: a room with a part played as a room of its own is played either in the part's",
        "    /// layout, whose file ends with the part's name, or in the rest. A room with no such part is played whole.",
        '    /// </summary>',
        '    public static bool OnSidePlayed(string scene, string layoutFile, int x, int y)',
        '    {',
        '        if (!Parts.TryGetValue(scene, out (string Name, int X, int Y, int Width, int Height) part))',
        '            return true;',
        '        bool inPart = x >= part.X && x < part.X + part.Width && y >= part.Y && y < part.Y + part.Height;',
        '        return inPart == layoutFile.EndsWith($"_{part.Name}.json", System.StringComparison.Ordinal);',
        '    }',
        '',
        '    private static readonly System.Collections.Generic.Dictionary<string, (string Name, int X, int Y, int Width, int Height)> Parts = new()',
        '    {',
    ]
    by_name = {rooms[name].name: rooms[name] for _, name in listed}
    for name, (part, _, (x, y, width, height)) in sorted(LAYOUT_PARTS.items()):
        if name not in by_name:
            raise SystemExit(f'the room {name}, played in parts, is not among the rooms the cartridge keeps')
        scene = room_file(by_name[name])
        lines.append(f'        ["{scene}"] = ("{part}", {x}, {y}, {width}, {height}),')
    lines += ['    };', '}']
    with open(OUT, 'w', encoding='utf-8', newline='\n') as out:
        out.write('\n'.join(lines) + '\n')
    print(f'{len(listed)} rooms written')
    return 0


if __name__ == '__main__':
    sys.exit(main())
