using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>Exports the English opening's 144 contiguous 2-bpp font tiles.</summary>
public static partial class IntroFontAtlasExtractor
{
    /// <summary>Decompresses opening font resource $95:D089 and exports its first 144 contiguous English narration glyph tiles.</summary>
    /// <param name="bus">Non-null import-capable cartridge source for the compressed FontOne resource.</param>
    /// <returns>A new 128-by-72 indexed PNG buffer with sixteen 8-by-8 two-bit glyphs per row and four diagnostic palette entries.</returns>
    /// <remarks>Only the required 2304 planar bytes are decoded; additional decompressed bytes are not part of this atlas. The diagnostic colors do not replace the cinematic's runtime palette.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="bus"/> lacks cartridge import access.</exception>
    /// <exception cref="InvalidDataException">The compressed resource is invalid or expands to fewer than the required glyph bytes.</exception>
    internal static IntroFontCharacters Characters(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        byte[] decoded = RomDataReader.Decompress(
            bus,
            IntroCinematicSourceDefinitions.FontOne,
            maximumOutputBytes: IntroFontAtlasFormat.ByteCount);
        if (decoded.Length < IntroFontAtlasFormat.ByteCount)
        {
            throw new InvalidDataException(
                $"Opening font expanded to {decoded.Length} bytes; expected at least " +
                $"{IntroFontAtlasFormat.ByteCount}.");
        }
        return new(decoded[..IntroFontAtlasFormat.ByteCount]);
    }
}
