using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Decodes the map landmarks' positions.</summary>
public static partial class MapLandmarkExtractor
{
    /// <summary>
    /// Each named boss marker's, elevator destination label's and the Crateria gunship's drawing position, checking each
    /// used boss slot shows its marker's boss, the lists' terminators and the labels' destination pictures.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A record, slot, destination or list end differs from the definitions.</exception>
    internal static MapLandmarkPositions Decode(ISnesAddressSpace bus)
    {
        var points = new Dictionary<string, Position16<MapPixels>>();
        foreach (AreaId area in AreaIds.All)
        {
            int boss = Pointer(SnesAddress.FromBusAddress(MapSourceDefinitions.Landmarks.BossLists), area);
            var markers = MapLandmarks.BossMarkers(area);
            if (boss == 0 && !markers.IsEmpty) throw new InvalidDataException($"Missing {area} boss list.");
            // Each used slot holds the next named marker, which must show the flag the slot shows; unused slots show none.
            int shown = 0;
            for (int slot = 0; boss != 0 && Read(boss + slot * 4) != ushort.MaxValue; slot++)
            {
                if (slot >= MapSourceDefinitions.Landmarks.BossSlotFlags.Length)
                    throw new InvalidDataException($"Unexpected {area} boss slots.");
                int x = Read(boss + slot * 4);
                if (x == MapSourceDefinitions.Landmarks.UnusedBossSlot)
                    continue;
                if (shown >= markers.Length || AreaBossDefinitions.Bosses[markers[shown].Boss].RecordedAs != MapSourceDefinitions.Landmarks.BossSlotFlags[slot])
                    throw new InvalidDataException($"{area}'s boss slot {slot} differs from the named boss markers.");
                points.Add(markers[shown].Id, Position16<MapPixels>.Of(x, Read(boss + slot * 4 + 2)));
                shown++;
            }
            if (shown != markers.Length)
                throw new InvalidDataException($"Missing map boss {markers[shown].Id}.");
            if (!AreaIds.IsZebes(area, out ZebesArea zebes)) continue;
            int elevator = Pointer(SnesAddress.FromBusAddress(MapSourceDefinitions.Landmarks.ElevatorLists), area);
            var elevators = MapLandmarks.Elevators(zebes);
            // The cartridge lists each area's labels in the named labels' drawing order.
            for (int i = 0; i < elevators.Length; i++)
            {
                var label = elevators[i];
                if (Read(elevator + i * 6 + 4) != MapSpriteOrdinals.Spritemaps.Word(MapLandmarks.ElevatorPicture(label.Destination)))
                    throw new InvalidDataException($"Elevator label destination differs from cartridge: {label.Id}.");
                points.Add(label.Id, new(Read(elevator + i * 6), Read(elevator + i * 6 + 2)));
            }
            if (Read(elevator + elevators.Length * 6) != ushort.MaxValue)
                throw new InvalidDataException($"Unexpected {area} elevator labels.");
        }
        int ship = Pointer(FrontendSourceDefinitions.SavePointMapPointers, AreaId.Crateria);
        points.Add(MapLandmarkDefinitions.Gunship, new(Read(ship), Read(ship + 2)));
        return new(new(points, StringComparer.Ordinal));

        ushort Pointer(SnesAddress table, AreaId area) => RomDataReader.ReadWordFixedBank(bus, table.AddWithinBank(SuperMetroid.AssetExtraction.Progression.AreaNumberCodec.Encode(area) * 2));
        ushort Read(int pointer) => RomDataReader.ReadWordFixedBank(bus, MapSourceDefinitions.Menu.ObjectBank | pointer);
    }
}
