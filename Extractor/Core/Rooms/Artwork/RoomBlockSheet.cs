using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// One tileset's extracted pre-coloured block pictures (#1392, #1466): every block some room of the tileset shows and no
/// other (#1636), for each value each appearance input it depends on can take, coloured with the tileset's standard
/// colours and named by <see cref="RoomBlockPictureNames"/>; with the inputs each of its blocks depends on, which choose
/// among them. A room that shows a block the sheet has no picture of fails, naming the sheet and the block.
/// </summary>
public sealed partial class RoomBlockSheet
{
    /// <summary>Pixels along each side of a block picture.</summary>
    public const int BlockPixels = RoomGridConversions.BlockPixels;

    /// <summary>The written name of tileset <paramref name="tileset"/>'s block sheet.</summary>
    public static string NameOf(TilesetDefinition tileset) => RoomGraphicsSetKeys.Written.Of(tileset.GraphicsSet);
}
