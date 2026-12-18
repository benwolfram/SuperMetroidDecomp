using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The extracted map-screen or pause-interface characters as the extractor reads them (#1409, #1466): a 256-by-64
/// indexed PNG compiled to 256 row-major 8-by-8 SNES 4-bpp characters, which the screen tile sheets compose from. The
/// game never reads them.
/// </summary>
public sealed partial class MapTileCharacters
{
    /// <summary>Owned SNES 4-bpp character bytes compiled from indexed PNG pixels.</summary>
    private readonly byte[] planar;

    /// <summary>Retains already compiled planar characters.</summary>
    /// <param name="planar">Whole 4-bpp characters.</param>
    internal MapTileCharacters(byte[] planar) => this.planar = planar;

    /// <summary>The planar 4-bpp characters.</summary>
    public ReadOnlySpan<byte> Characters => planar;
}
