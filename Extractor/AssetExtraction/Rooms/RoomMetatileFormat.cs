using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Schema revision, native block geometry, logical character coordinates, and editable file identities for room metatile tables.</summary>
public static partial class RoomMetatileFormat
{
    /// <summary>The tiles of one 16x16 block: top left, top right, bottom left, bottom right.</summary>
    public const int TilesPerBlock = 4;
    /// <summary>Eight bytes per compiled 16x16 block: one little-endian 16-bit tilemap word per tile.</summary>
    public const int BytesPerBlock = TilesPerBlock * sizeof(ushort);
    /// <summary>Maximum accepted definitions in one atlas, limiting its compiled native table to $2000 bytes.</summary>
    internal const int MaximumBlockCount = 1024;

    /// <summary>Validates that a native table length contains 1..1024 complete eight-byte definitions and returns its block count.</summary>
    /// <param name="byteCount">Decompressed native table length in bytes.</param>
    /// <returns>The number of complete four-quadrant block definitions.</returns>
    /// <exception cref="InvalidDataException">The length is nonpositive, exceeds $2000 bytes, or is not divisible by eight.</exception>
    public static int ValidateBlockCount(int byteCount)
    {
        if (byteCount <= 0 || byteCount > MaximumBlockCount * BytesPerBlock ||
            byteCount % BytesPerBlock != 0)
            throw new InvalidDataException(
                $"Room metatiles require 1..{MaximumBlockCount} complete eight-byte blocks; got {byteCount} bytes.");
        return byteCount / BytesPerBlock;
    }
}
