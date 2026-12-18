using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>Reads the Ceres escape warning's fixed tile words, not its DMA control.</summary>
internal static partial class CeresEscapeOverlayExtractor
{
    /// <summary>Every warning page's tiles, in tilemap order.</summary>
    internal static CeresEscapeOverlays Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var pages = new Dictionary<string, BackgroundTile[]>(StringComparer.Ordinal);
        foreach (CeresEscapeWarningPicture page in
                 CeresEscapeOverlayPages.All)
        {
            var source = new ushort[page.WordCount];
            SnesAddress first = Source(page);
            for (int index = 0; index < source.Length; index++)
                source[index] = bus.ReadCartridgeWord((int)first.AddWithinBank(index * sizeof(ushort)));
            pages.Add(page.Name, BackgroundTileWords.ToTiles(source));
        }
        return new CeresEscapeOverlays(pages);
    }

    /// <summary>
    /// Where the cartridge stores <paramref name="page"/>'s words: the title on its own, the Japanese subtitle's lines one
    /// after another, each its upper row and then its lower.
    /// </summary>
    /// <exception cref="InvalidDataException"><paramref name="page"/> is not one of the overlays.</exception>
    internal static SnesAddress Source(CeresEscapeWarningPicture page)
    {
        if (page == CeresEscapeWarningPictures.Emergency)
            return CeresSourceDefinitions.EscapeOverlay.Emergency;
        int offset = 0;
        foreach (CeresEscapeWarningPicture line in CeresEscapeWarningPictures.JapaneseSubtitle)
        {
            if (line == page)
                return CeresSourceDefinitions.EscapeOverlay.JapaneseRows.AddWithinBank(offset);
            offset += line.WordCount * sizeof(ushort);
        }
        throw new InvalidDataException($"{page.Name} is not a Ceres escape overlay.");
    }
}
