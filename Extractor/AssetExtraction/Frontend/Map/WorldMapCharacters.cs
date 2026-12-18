using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The extracted world-map character atlases as the extractor reads them (#1409), kept as extracted (#1615): the
/// foreground and background atlases' pixels compiled whole to the planar characters the world-map tile sheets compose
/// from.
/// </summary>
public sealed partial class WorldMapCharacters
{
    /// <summary>The extracted foreground atlas as 4-bpp planar characters.</summary>
    private readonly byte[] foreground;
    /// <summary>The extracted background atlas as 2-bpp planar characters.</summary>
    private readonly byte[] background;

    /// <summary>Retains both extracted atlases' compiled characters.</summary>
    /// <param name="foreground">The foreground atlas's planar characters.</param>
    /// <param name="background">The background atlas's planar characters.</param>
    internal WorldMapCharacters(byte[] foreground, byte[] background)
    {
        this.foreground = foreground;
        this.background = background;
    }

    /// <summary>The planar 4-bpp world foreground characters.</summary>
    public byte[] ForegroundCharacters() => (byte[])foreground.Clone();

    /// <summary>The planar 2-bpp world background characters.</summary>
    public byte[] BackgroundCharacters() => (byte[])background.Clone();
}
