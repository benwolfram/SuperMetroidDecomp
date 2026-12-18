using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads where the world map's six Zebes area labels sit on the screen, from the cartridge.</summary>
internal static partial class WorldMapLabelExtractor
{
    /// <summary>Each Zebes area's label position.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A label lies off the screen.</exception>
    internal static WorldMapLabelPositions Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(Label(AreaId.Crateria), Label(AreaId.Brinstar), Label(AreaId.Norfair), Label(AreaId.WreckedShip), Label(AreaId.Maridia),
            Label(AreaId.Tourian));

        Offset16<ScreenPixels> Label(AreaId area)
        {
            int address = MapSourceDefinitions.FileSelectMap.LabelPositions + AreaNumberCodec.Encode(area) * 4;
            Offset16<ScreenPixels> point = new(RomDataReader.ReadWordFixedBank(bus, address), RomDataReader.ReadWordFixedBank(bus, address + 2));
            return point.X is < 1 or > 255 || point.Y is < 1 or > 223
                ? throw new InvalidDataException($"World-map label {area} lies at ({point.X}, {point.Y}), off the screen.")
                : point;
        }
    }
}
