using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Reads background tilemaps of one or two 32-by-32 pages into their placed tiles.</summary>
public static partial class RoomBackgroundTilemapExtractor
{
    /// <summary>The placed tiles of one or two 32-by-32 tilemap pages, in page order, without interpreting their room geometry.</summary>
    /// <exception cref="InvalidDataException">The tilemap is not one or two whole pages.</exception>
    internal static RoomBackgroundTilemapAtlas Decode(ReadOnlySpan<byte> native)
    {
        int pageCount = RoomBackgroundTilemapFormat.ValidatePageCount(native.Length);
        var tiles = new BackgroundTile[pageCount * RoomBackgroundTilemapFormat.CellsPerPage];
        for (int cell = 0; cell < tiles.Length; cell++)
            tiles[cell] = BackgroundTileWords.ToTile(BinaryPrimitives.ReadUInt16LittleEndian(native[(cell * sizeof(ushort))..]));
        return new RoomBackgroundTilemapAtlas(tiles);
    }
}
