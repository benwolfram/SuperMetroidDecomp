using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Decodes the map stations' label positions.</summary>
public static partial class MapStationLayoutExtractor
{
    /// <summary>The kinds of station, in the order their positions are read.</summary>
    private static readonly MapStationKind[] KindOrder = [MapStationKind.Missile, MapStationKind.Energy, MapStationKind.Map];

    /// <summary>
    /// Every missile, energy and map station's drawing position, each checked against its discovery cell: a position
    /// divided by eight is the cell.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A station's record is missing or extra, or its cell differs from its discovery rule's.</exception>
    internal static MapStationPositions Decode(ISnesAddressSpace bus)
    {
        var markers = new Dictionary<string, Position16<MapPixels>>();
        foreach (AreaId area in AreaIds.All)
        foreach (MapStationKind kind in KindOrder)
        {
            int table = kind switch
            {
                MapStationKind.Missile => MapSourceDefinitions.Landmarks.MissileLists,
                MapStationKind.Energy => MapSourceDefinitions.Landmarks.EnergyLists,
                MapStationKind.Map => MapSourceDefinitions.Landmarks.MapStationLists,
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };
            int pointer = RomDataReader.ReadWordFixedBank(bus, table + SuperMetroid.AssetExtraction.Progression.AreaNumberCodec.Encode(area) * 2);
            var rules = MapStationDiscoveryRules.Get(area, kind).ToArray();
            int count = 0;
            if (pointer != 0)
                for (; count <= rules.Length; count++)
                {
                    int address = MapSourceDefinitions.Menu.ObjectBank | (pointer + count * 4);
                    int x = RomDataReader.ReadWordFixedBank(bus, address);
                    // A list ends at the first record whose horizontal word is negative as a signed word.
                    if (x > short.MaxValue) break;
                    if (count == rules.Length) throw new InvalidDataException($"Unexpected {area}/{kind} station record.");
                    int y = RomDataReader.ReadWordFixedBank(bus, address + 2);
                    var rule = rules[count];
                    if (Position16<MapTiles>.Of(x >> 3, y >> 3) != rule.Cell)
                        throw new InvalidDataException($"Station discovery definition differs from cartridge: {rule.Id}.");
                    markers.Add(rule.Id, Position16<MapPixels>.Of(x, y));
                }
            if (count != rules.Length) throw new InvalidDataException($"Missing {area}/{kind} station records.");
        }
        return new(new(markers, StringComparer.Ordinal));
    }
}
