using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Composes turning floors' pictures once (#1467): each picture is a rectangle of the cartridge's 128 by 128 floor cells,
/// each cell showing one of 256 eight-by-eight tiles whose pixels name their colours directly from all 256. The floor's
/// image is the whole floor (#2104), whose extent the game takes from it; a smaller picture is a state drawn over part of
/// it. Each is placed by its frame's origin at the floor point its top-left cell lies on. Gameplay and the screens never see
/// the cells: they select the pictures.
/// </summary>
internal static partial class FloorSheetComposer
{
    /// <summary>Cells along each side of the floor.</summary>
    internal const int Side = 128;

    /// <summary>Pixels along each side of the floor.</summary>
    internal const int SidePixels = Side * TilePixels;

    /// <summary>Cells in the whole floor.</summary>
    internal const int CellCount = Side * Side;

    /// <summary>The tiles a cell can show.</summary>
    internal const int Tiles = 256;

    /// <summary>Pixels along a tile's side.</summary>
    internal const int TilePixels = 8;

    /// <summary>Pixels of one tile, one colour index each.</summary>
    internal const int TileBytes = TilePixels * TilePixels;

    /// <summary>The pixels of every tile a cell can show, one colour index each, tile after tile.</summary>
    internal const int TileSetBytes = Tiles * TileBytes;

    /// <summary>
    /// One picture of a floor: the frame it is extracted as, its cells row by row, its width in cells, the floor cell its
    /// top-left cell lies on, and the pixels of the tiles its cells show, one colour index each, tile after tile; a tile
    /// past the pixels given shows colour zero, as characters never loaded hold zeros.
    /// </summary>
    /// <param name="Name">The frame's name.</param>
    /// <param name="Cells">The tile each of its cells shows, row by row.</param>
    /// <param name="Columns">Its width in cells.</param>
    /// <param name="Column">The floor column its left cells lie in.</param>
    /// <param name="Row">The floor row its top cells lie in.</param>
    /// <param name="TilePixels">The pixels of the tiles its cells show.</param>
    internal sealed partial record FloorPicture(string Name, byte[] Cells, int Columns, int Column, int Row, byte[] TilePixels)
    {
        /// <summary>Its height in cells.</summary>
        internal int Rows => Cells.Length / Columns;

        /// <summary>The places of its cells that show nothing (#2573), as the floor shows nothing where its actors stand.</summary>
        internal IReadOnlySet<int> Cleared { get; init; } = new HashSet<int>();
    }

    /// <summary>The picture of the whole floor whose cells, row by row, are <paramref name="map"/>, showing <paramref name="tilePixels"/>' tiles.</summary>
    /// <exception cref="InvalidDataException">The map is not every cell of the floor.</exception>
    internal static FloorPicture Whole(string name, ReadOnlySpan<byte> map, ReadOnlySpan<byte> tilePixels) => map.Length == CellCount
        ? new FloorPicture(name, map.ToArray(), Side, 0, 0, tilePixels.ToArray())
        : throw new InvalidDataException($"Floor {name}'s map holds {map.Length} cells, not {CellCount}.");

    /// <summary>
    /// Whether some cell of the floor whose cells, row by row, are <paramref name="map"/> shows a pixel of
    /// <paramref name="tilePixels"/>' tiles: a tile pixel of colour zero shows nothing.
    /// </summary>
    /// <exception cref="InvalidDataException">The map is not every cell of the floor.</exception>
    internal static bool ShowsAnything(string name, ReadOnlySpan<byte> map, ReadOnlySpan<byte> tilePixels)
    {
        if (map.Length != CellCount)
            throw new InvalidDataException($"Floor {name}'s map holds {map.Length} cells, not {CellCount}.");
        var showing = new bool[Tiles];
        for (int tile = 0; tile < Tiles; tile++)
        {
            for (int pixel = 0; pixel < TileBytes; pixel++)
            {
                int source = tile * TileBytes + pixel;
                if (source < tilePixels.Length && tilePixels[source] != 0)
                {
                    showing[tile] = true;
                    break;
                }
            }
        }
        foreach (int cell in map)
        {
            if (showing[cell])
                return true;
        }
        return false;
    }

    /// <summary>
    /// The sheet of <paramref name="pictures"/>, each a frame under its name, every cell showing its tile's pixels in
    /// <paramref name="palette"/>'s colours. Pictures showing the same cells alike are one, each under its own name and origin
    /// (#1513).
    /// </summary>
    /// <exception cref="InvalidDataException">A picture is not whole rows of cells, leaves the floor, or two share a name.</exception>
    internal static ComposedSpriteSheet Compose(IReadOnlyList<FloorPicture> pictures, ReadOnlySpan<RgbColor> palette)
    {
        Ensure.NotNull(pictures);
        if (pictures.Count == 0)
            throw new InvalidDataException("A floor sheet holds at least one picture.");
        var painted = new PaintedPictures(SpriteImageColours.FullPalette);
        foreach (FloorPicture picture in pictures)
        {
            if (picture.Columns <= 0 || picture.Cells.Length == 0 || picture.Cells.Length % picture.Columns != 0)
                throw new InvalidDataException($"Floor picture {picture.Name} is not whole rows of cells.");
            if (picture.Column < 0 || picture.Row < 0 || picture.Column + picture.Columns > Side || picture.Row + picture.Rows > Side)
                throw new InvalidDataException($"Floor picture {picture.Name} leaves the floor.");
            var canvas = RoomTileCanvas.OfCharacters(picture.Columns, picture.Rows);
            for (int cell = 0; cell < picture.Cells.Length; cell++)
            {
                // A cleared cell shows nothing (#2573).
                if (!picture.Cleared.Contains(cell))
                    PaintTile(canvas, cell % picture.Columns * TilePixels, cell / picture.Columns * TilePixels, picture.Cells[cell], picture.TilePixels);
            }
            painted.Add(picture.Name, canvas, Offset16<ImagePixels>.Of(-picture.Column * TilePixels, -picture.Row * TilePixels));
        }
        return painted.ToSheet(palette[..ImageColourGroup.ColourCountOf(SpriteImageColours.FullPalette)].ToArray());
    }

    /// <summary>
    /// Checks that every two of <paramref name="pictures"/>, drawn over one floor, cover either the same cells or none in
    /// common, so a picture drawn where another lies replaces it whichever was drawn first.
    /// </summary>
    /// <exception cref="InvalidDataException">Two pictures partly overlap.</exception>
    internal static void RequireSeparateParts(IReadOnlyList<FloorPicture> pictures)
    {
        Ensure.NotNull(pictures);
        foreach (FloorPicture first in pictures)
        {
            foreach (FloorPicture second in pictures)
            {
                bool same = first.Column == second.Column && first.Row == second.Row && first.Columns == second.Columns && first.Rows == second.Rows;
                bool apart = first.Column + first.Columns <= second.Column || second.Column + second.Columns <= first.Column ||
                    first.Row + first.Rows <= second.Row || second.Row + second.Rows <= first.Row;
                if (!same && !apart)
                    throw new InvalidDataException($"Floor pictures {first.Name} and {second.Name} partly overlap.");
            }
        }
    }

    /// <summary>Paints tile <paramref name="tile"/>'s pixels with their top-left at (<paramref name="left"/>, <paramref name="top"/>).</summary>
    private static void PaintTile(RoomTileCanvas canvas, int left, int top, int tile, ReadOnlySpan<byte> tilePixels)
    {
        for (int pixel = 0; pixel < TileBytes; pixel++)
        {
            int source = tile * TileBytes + pixel;
            int index = source < tilePixels.Length ? tilePixels[source] : 0;
            canvas.PaintIndex(new(checked((ushort)(left + pixel % TilePixels)), checked((ushort)(top + pixel / TilePixels))), index);
        }
    }
}
