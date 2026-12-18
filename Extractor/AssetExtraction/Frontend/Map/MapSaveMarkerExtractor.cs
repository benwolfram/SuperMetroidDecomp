using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads the map's save markers' positions from the cartridge, checking which stations are marked.</summary>
public static partial class MapSaveMarkerExtractor
{
    /// <summary>The marker records each Zebes area's list holds, one per number its station list can give a station.</summary>
    private const int SlotsPerArea = 16;

    /// <summary>
    /// Each marked save station's drawing position, in the stations' order; a marked station's record has real
    /// coordinates and every other record the $FFFE sentinel.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A marked station has no position, or an unused record lacks its sentinel.</exception>
    internal static MapSaveMarkerPositions Decode(ISnesAddressSpace bus)
    {
        var points = new Dictionary<string, Position16<MapPixels>>();
        foreach (AreaId typedArea in AreaIds.Zebes)
        {
            int pointer = RomDataReader.ReadWordFixedBank(bus, FrontendSourceDefinitions.SavePointMapPointers.AddWithinBank(AreaNumberCodec.Encode(typedArea) * 2));
            for (int index = 0; index < SlotsPerArea; index++)
            {
                int address = MapSourceDefinitions.Menu.ObjectBank | (pointer + index * 4);
                int x = RomDataReader.ReadWordFixedBank(bus, address);
                if (LoadStationNumberCodec.Find(typedArea, index) is { } station && MapSaveMarkers.IsMarked(station))
                {
                    if (x >= ushort.MaxValue - 1) throw new InvalidDataException($"Missing save marker {station}.");
                    points.Add(MapSaveMarkers.Id(station), Position16<MapPixels>.Of(x, RomDataReader.ReadWordFixedBank(bus, address + 2)));
                }
                else if (x != ushort.MaxValue - 1) throw new InvalidDataException($"Expected unused save marker {typedArea}/{index}.");
            }
        }
        return new(AreaIds.Zebes.SelectMany(MapSaveMarkers.Stations).Select(MapSaveMarkers.Id)
            .ToDictionary(id => id, id => points[id], StringComparer.Ordinal));
    }
}
