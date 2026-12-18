using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>Exports the ending's 160 contiguous 4-bpp font and subtitle tiles as indexed PNG.</summary>
public static partial class EndingFontAtlasExtractor
{
    /// <summary>Decompresses the ending font source and converts its first 160 four-bit planar characters into an indexed tile atlas.</summary>
    /// <param name="bus">Non-null cartridge import address space containing the compressed ending font and subtitle characters.</param>
    /// <returns>New indexed PNG bytes preserving character order and pixel indices 0..15, with a diagnostic palette rather than runtime colors.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="InvalidDataException">The compressed data is invalid or expands to fewer than the required character bytes.</exception>
    internal static EndingFontCharacters Characters(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        byte[] decoded = RomDataReader.Decompress(
            bus,
            EndingSourceDefinitions.Artwork.FontCharacters,
            EndingArtworkExtentDefinitions.FloorBytes);
        if (decoded.Length < EndingFontAtlasFormat.ByteCount)
            throw new InvalidDataException(
                $"Ending font expanded to {decoded.Length} bytes; expected at least {EndingFontAtlasFormat.ByteCount}.");
        return new(decoded[..EndingFontAtlasFormat.ByteCount]);
    }
}
