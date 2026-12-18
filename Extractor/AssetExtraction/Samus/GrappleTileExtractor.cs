using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Extracts four endpoint tiles and twelve angle/animation segment tiles, omitting unused source-sheet padding.</summary>
public static partial class GrappleTileExtractor
{
    /// <summary>Compacts four endpoint characters and three four-character rope-orientation groups from bank $9A into one replacement atlas.</summary>
    /// <param name="bus">Import-capable cartridge source for the endpoint, horizontal, diagonal, and vertical transfers in <see cref="GrappleTileDefinitions.Transfers"/>.</param>
    /// <returns>A new 128-by-8 indexed PNG buffer containing sixteen 8-by-8 four-bit characters with a sixteen-color diagnostic palette.</returns>
    /// <remarks>Unused native sheet padding is omitted; runtime palette colors and animation/angle selection are separate.</remarks>
    /// <exception cref="ArgumentException"><paramref name="bus"/> does not provide cartridge import access, including null.</exception>
    internal static GrappleTileAtlas Decode(ISnesAddressSpace bus)
    {
        using var planar = new MemoryStream();
        foreach (var transfer in GrappleTileDefinitions.Transfers)
            planar.Write(RomDataReader.ReadFixedBank(bus, transfer.SourceAddress, transfer.ByteCount));
        return GrappleTileAtlas.Of(planar.ToArray());
    }
}
