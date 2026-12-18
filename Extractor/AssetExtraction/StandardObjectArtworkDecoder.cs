using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Assets;

namespace SuperMetroid.AssetExtraction;

/// <summary>Decodes the standard OBJ page, which only composes the sheets that draw it (#1636).</summary>
internal static partial class StandardObjectArtworkDecoder
{
    /// <summary>The standard OBJ page of <paramref name="bus"/>.</summary>
    internal static RoomCharacterAtlas Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new RoomCharacterAtlas(RomDataReader.ReadFixedBank(bus, StandardObjectArtworkSourceDefinitions.Sheet,
            StandardObjectArtworkFormat.ByteCount));
    }
}
