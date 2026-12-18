using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The drips hanging from a ceiling (#4389): the owner asked for the blocks drawn as drips to go, a dripping water
/// effect in their place, wherever they show. Those blocks are drawn with nothing in the layout, and beside it the
/// layout's drips are written (<c>&lt;layout&gt;.drips.json</c>): where each drip each such block drew hangs from the
/// ceiling, in the room's pixels: its tip's column, at the block's top edge, the ceiling's tile edge it hung from, where
/// the game's drips form and fall from (the owner's, 2026-12-03: the drops did not start from the tile's edge when they
/// fell from the old drips' tips); and each block itself, its picture and where it lies, which the game draws in their
/// place while its effects in depth are switched off (#4641). Only whole blocks of drips are taken: the drips drawn into
/// the statue's own blocks about its mouth share their colours with its teeth, and stay.
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>The blocks drawn as nothing but drips, by the set of graphics they are of.</summary>
    private static readonly Dictionary<string, int[]> DripBlocks = new(StringComparer.Ordinal)
    {
        ["red_brinstar_kraid"] = [412, 413, 414, 415],
    };

    /// <summary>Whether <paramref name="block"/> of <paramref name="tileset"/> is drawn as nothing but drips.</summary>
    private static bool IsDrip(string tileset, int block) =>
        DripBlocks.TryGetValue(EngineSheets.FileName(tileset), out int[]? blocks) && blocks.Contains(block);

    private sealed partial class Layout
    {
        /// <summary>The tip of each drip its drip blocks drew, in the room's pixels (<see cref="DripTips"/>).</summary>
        internal List<List<int>> Drips { get; } = [];

        /// <summary>Each drip block it draws with nothing: where it lies, in the room's pixels, and its picture.</summary>
        internal List<DripBlockData> DripBlocks { get; } = [];
    }

    /// <summary>
    /// Takes the drips the block at (<paramref name="x"/>, <paramref name="y"/>) draws into <paramref name="layout"/>:
    /// each run of columns its drawn pixels fill is one drip, hanging at the block's top edge in the column of its lowest
    /// drawn pixel, its tip.
    /// </summary>
    /// <exception cref="InvalidDataException">The block draws nothing.</exception>
    private void DripTips(Layout layout, string tileset, RoomBlockAppearance appearance, int x, int y, string path)
    {
        RgbaPixel[] pixels = EngineRoomObjects.BlockPixels(_sheets, tileset, appearance.Block,
                appearance.Mirroring.HasFlag(BlockMirroring.Horizontal), appearance.Mirroring.HasFlag(BlockMirroring.Vertical))
            ?? throw new InvalidDataException($"The drip block {appearance.Block} at {x}, {y} of the layout {path} draws nothing.");
        int lowest(int column)
        {
            for (int row = Block - 1; row >= 0; row--)
            {
                if (pixels[row * Block + column].A != 0)
                    return row;
            }

            return -1;
        }

        bool drew = false;
        for (int column = 0; column < Block;)
        {
            if (lowest(column) < 0)
            {
                column++;
                continue;
            }

            // One drip: the columns side by side that draw anything, its tip in the lowest of them.
            (int tipColumn, int tipRow) = (column, lowest(column));
            for (; column < Block && lowest(column) >= 0; column++)
            {
                if (lowest(column) > tipRow)
                    (tipColumn, tipRow) = (column, lowest(column));
            }

            layout.Drips.Add([x * Block + tipColumn, y * Block]);
            drew = true;
        }

        if (!drew)
            throw new InvalidDataException($"The drip block {appearance.Block} at {x}, {y} of the layout {path} draws nothing.");
        string picture = Picture(tileset, appearance.Block, appearance.Mirroring)
            ?? throw new InvalidDataException($"The drip block {appearance.Block} at {x}, {y} of the layout {path} has no picture.");
        layout.DripBlocks.Add(new DripBlockData { X = x * Block, Y = y * Block, Picture = picture });
    }

    /// <summary>The path the drips of the layout at <paramref name="path"/> are written at, beside it.</summary>
    internal static string DripsPath(string path) => Path.ChangeExtension(path, ".drips.json");
}
