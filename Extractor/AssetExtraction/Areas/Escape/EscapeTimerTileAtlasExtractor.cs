using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>Exports the timer's contiguous twenty-five 4-bpp OBJ characters as indexed PNG.</summary>
public static partial class EscapeTimerTileAtlasExtractor
{
    /// <summary>Converts the escape timer's 25 contiguous four-bit planar OBJ characters into an indexed atlas.</summary>
    /// <param name="bus">Non-null cartridge import address space containing the native timer character span.</param>
    /// <returns>New indexed PNG bytes with the characters in one row and pixel indices 0..15; its diagnostic palette does not replace runtime CGRAM colors.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    internal static EscapeTimerCharacters Characters(ISnesAddressSpace bus) =>
        EscapeTimerCharacters.Of(RomDataReader.ReadFixedBank(Ensure.NotNull(bus), EscapeSourceDefinitions.TimerCharacters,
            EscapeTimerTileAtlasFormat.TotalByteCount));
}
