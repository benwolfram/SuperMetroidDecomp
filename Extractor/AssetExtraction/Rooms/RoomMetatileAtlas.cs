using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Editable 16x16 visual blocks. This catalog contains only the four tiles each block
/// shows; room collision types, BTS behavior and placement remain elsewhere.
/// </summary>
public sealed partial class RoomMetatileAtlas
{
    /// <summary>Four tiles per block in quadrant order.</summary>
    private readonly BackgroundTile[] blockTiles;

    /// <summary>Accepts a fully validated block table.</summary>
    private RoomMetatileAtlas(BackgroundTile[] blockTiles) => this.blockTiles = blockTiles;

    /// <summary>The blocks' tiles: four per block, ordered top-left, top-right, bottom-left, bottom-right.</summary>
    public ReadOnlyMemory<BackgroundTile> BlockTiles => blockTiles;

    /// <summary>Places each block's four tiles of the cartridge's block table with their colour variants, mirroring and priority.</summary>
    /// <param name="native">The decompressed table: 1..1024 complete eight-byte blocks of four little-endian tile words.</param>
    /// <exception cref="InvalidDataException">The table length is invalid.</exception>
    internal static RoomMetatileAtlas Decode(ReadOnlySpan<byte> native)
    {
        int count = RoomMetatileFormat.ValidateBlockCount(native.Length);
        var tiles = new BackgroundTile[count * RoomMetatileFormat.TilesPerBlock];
        for (int index = 0; index < tiles.Length; index++)
        {
            var word = new SnesBgTilemapWord(BinaryPrimitives.ReadUInt16LittleEndian(native[(index * sizeof(ushort))..]));
            tiles[index] = new BackgroundTile(word.CharacterIndex, word.PaletteIndex, word.FlipHorizontally, word.FlipVertically,
                word.HasPriority);
        }
        return new RoomMetatileAtlas(tiles);
    }
}
