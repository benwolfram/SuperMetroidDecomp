using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Exports bank-$87 room-FX, Wrecked Ship treadmill, and Tourian statue characters.</summary>
public static partial class RoomFxBlockAnimationAtlasExtractor
{
    /// <summary>Concatenates the defined room-FX, treadmill, statue, spore, and spike character segments into their stable atlas order.</summary>
    /// <param name="bus">Non-null cartridge import address space supplying the native bank-$87 two-bit planar artwork spans.</param>
    /// <returns>New indexed PNG bytes containing the characters in rows with pixel indices 0..3 and a diagnostic palette, not runtime colors.</returns>
    /// <remarks>The shared statue strip is stored once; overlapping transfer windows and all animation timing remain compiled.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="InvalidDataException">The extracted segments do not total the required planar byte count.</exception>
    internal static RoomFxBlockAnimationAtlas Atlas(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        using var planar = new MemoryStream();
        foreach (RoomFxAtlasSegment segment in RoomFxBlockAnimationAtlasStrip.Segments)
            planar.Write(RomDataReader.ReadFixedBank(bus,
                RoomFxBlockAnimationSources.Of(segment), segment.ByteCount));
        if (planar.Length != RoomFxBlockAnimationAtlasFormat.TotalByteCount)
            throw new InvalidDataException(
                $"Room-FX animation art has {planar.Length} bytes, expected {RoomFxBlockAnimationAtlasFormat.TotalByteCount}.");
        return new(planar.ToArray());
    }
}
