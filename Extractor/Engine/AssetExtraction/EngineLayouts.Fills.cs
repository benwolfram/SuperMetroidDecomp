using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Blocks a layout is given that its level does not have: pieces the owner asked to have drawn where the cartridge
/// leaves a gap, so that what is shown looks whole (#4390, Kraid's ceiling), and spaces no one can reach that a wider
/// view would show open (#4409). A filled block is another block of the
/// level copied, as it looks and as it collides; what the level says the block there does, its slope and its reaction,
/// stays.
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>
    /// Gives the layout of one state of a room the blocks <paramref name="cells"/>, each the level's block at
    /// <paramref name="source"/>, drawn and colliding as it does. Patches given afterwards see them; giving the same blocks again to a layout several states share changes nothing.
    /// </summary>
    /// <exception cref="InvalidDataException">The layout is not built, a block lies outside the level, or a patch already given covers one.</exception>
    internal void FillLike(
        RoomDefinition room, RoomStateSettings state, Position16<RoomBlocks> source, IReadOnlyList<Position16<RoomBlocks>> cells) =>
        FillLike(PathOf(room, state), room, state, source, cells);

    /// <summary>
    /// Gives the layout at <paramref name="path"/>, of one state of a room or of a part of it (<see cref="Part"/>), the
    /// blocks <paramref name="cells"/>, as <see cref="FillLike(RoomDefinition, RoomStateSettings, Position16{RoomBlocks}, IReadOnlyList{Position16{RoomBlocks}})"/> does.
    /// </summary>
    /// <exception cref="InvalidDataException">The layout is not built, a block lies outside the level, or a patch already given covers one.</exception>
    internal void FillLike(
        string path, RoomDefinition room, RoomStateSettings state, Position16<RoomBlocks> source, IReadOnlyList<Position16<RoomBlocks>> cells)
    {
        Layout layout = _layouts.TryGetValue(path, out Layout? built)
            ? built
            : throw new InvalidDataException($"The layout {path} has not been built, and is given blocks to fill.");
        _moving = MovedIn(state);
        _heavySpikesHurt = HeavySpikeDamageIn(room, state);
        int width = layout.Level.Size.X;
        RoomTerrainBlock copied = layout.Level.Foreground[source.Y * width + source.X];
        foreach (Position16<RoomBlocks> cell in cells)
        {
            if (cell.X < 0 || cell.Y < 0 || cell.X >= width || cell.Y >= layout.Rows.Count)
                throw new InvalidDataException($"The layout {path} is given a block to fill at {cell}, outside its level.");
            foreach ((string name, TerrainPatchData patch) in layout.Patches)
            {
                int left = patch.Column, top = patch.Row;
                List<string> rows = patch.Rows;
                if (cell.X >= left && cell.X < left + rows[0].Length && cell.Y >= top && cell.Y < top + rows.Count)
                    throw new InvalidDataException($"The layout {path} is given a block to fill at {cell}, which its patch {name}, given before, covers.");
            }

            RoomBlockBehavior behavior = layout.Level.Behaviors[cell.Y * width + cell.X].In(room.Area);
            char letter = Letter(layout, Tile(copied, behavior, underElevator: false, layout.Tileset), path);
            string row = layout.Rows[cell.Y];
            layout.Rows[cell.Y] = string.Concat(row.AsSpan(0, cell.X), letter.ToString(), row.AsSpan(cell.X + 1));

            // A door's cap the fill covers is gone with its blocks: no cap is placed there (#4507).
            layout.BlueCaps.RemoveAll(capped => capped.X == cell.X && capped.Y == cell.Y);
        }
    }

    /// <summary>The path of the layout of a part of one state of a room played as a room of its own (<see cref="Part"/>).</summary>
    internal static string PartPathOf(RoomDefinition room, RoomStateSettings state, string part) =>
        $"{PathOf(room, state)[..^".json".Length]}_{part}.json";

    /// <summary>
    /// Makes the layout of a part of one state of a room that is played as a room of its own, a copy of the state's
    /// layout as it is built so far, and gives its path; made already, by another state sharing the layout, it is left
    /// as it is. What lies outside the part is then filled in each (<see cref="FillLike(string, RoomDefinition, RoomStateSettings, Position16{RoomBlocks}, IReadOnlyList{Position16{RoomBlocks}})"/>).
    /// </summary>
    /// <exception cref="InvalidDataException">The state's layout is not built.</exception>
    internal string Part(RoomDefinition room, RoomStateSettings state, string part)
    {
        string path = PathOf(room, state), partPath = PartPathOf(room, state, part);
        Layout layout = _layouts.TryGetValue(path, out Layout? built)
            ? built
            : throw new InvalidDataException($"The layout {path} has not been built, and a part of it is asked for.");
        if (!_layouts.ContainsKey(partPath))
            _layouts[partPath] = layout.Copy();
        return partPath;
    }

    /// <summary>
    /// Fills a space of one state of a room that no one can reach with the level's block at <paramref name="source"/>
    /// (<see cref="FillLike"/>): every block of each of <paramref name="areas"/> (its left column, top row, width and
    /// height in blocks). The space must be shut in: every block about it, the slanting ones included, collides or is a
    /// door's; past the level's edge there is nothing.
    /// </summary>
    /// <exception cref="InvalidDataException">The layout is not built, or a block about the space is open.</exception>
    internal void FillShutIn(RoomDefinition room, RoomStateSettings state, Position16<RoomBlocks> source, params ReadOnlySpan<(int Left, int Top, int Width, int Height)> areas)
    {
        string path = PathOf(room, state);
        Layout layout = _layouts.TryGetValue(path, out Layout? built)
            ? built
            : throw new InvalidDataException($"The layout {path} has not been built, and is given a space to fill.");
        var space = new HashSet<(int X, int Y)>();
        foreach ((int left, int top, int width, int height) in areas)
        {
            for (int y = top; y < top + height; y++)
            {
                for (int x = left; x < left + width; x++)
                    space.Add((x, y));
            }
        }

        int levelWidth = layout.Level.Size.X, levelHeight = layout.Rows.Count;
        foreach ((int x, int y) in space)
        {
            for (int down = y - 1; down <= y + 1; down++)
            {
                for (int across = x - 1; across <= x + 1; across++)
                {
                    if (space.Contains((across, down)) || across < 0 || down < 0 || across >= levelWidth || down >= levelHeight)
                        continue;
                    if (layout.Level.Foreground[down * levelWidth + across].Collision is RoomCollisionType.Air)
                        throw new InvalidDataException($"The layout {path} is given a space to fill, and the block at {across},{down} about it is open.");
                }
            }
        }

        FillLike(room, state, source, [.. space.OrderBy(cell => cell.Y).ThenBy(cell => cell.X).Select(cell => new Position16<RoomBlocks>(cell.X, cell.Y))]);
    }
}
