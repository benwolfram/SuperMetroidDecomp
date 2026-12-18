using SuperMetroid.Core.Map.Artwork;
using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads each area's map and map-station reveal mask from the cartridge.</summary>
internal static partial class AreaMapExtractor
{
    /// <summary>
    /// <paramref name="area"/>'s map: its tilemap, decoded from the cartridge's split layout into row-major cells, under the
    /// exploration rules of its cells and its map-station reveal mask.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <param name="area">The area.</param>
    internal static AreaMapPresentationAsset Decode(ISnesAddressSpace bus, AreaId area)
    {
        Ensure.NotNull(bus);
        int areaIndex = AreaNumberCodec.Encode(area);
        int tilemapAddress = RomDataReader.ReadLongFixedBank(
            bus,
            MapSourceDefinitions.AreaMaps.TilemapPointers + areaIndex * MapSourceDefinitions.AreaMaps.TilemapPointerBytes);
        int revealPointer = RomDataReader.ReadWordFixedBank(
            bus,
            MapSourceDefinitions.AreaMaps.StationRevealMaskPointers + areaIndex * sizeof(ushort));
        int revealAddress = MapSourceDefinitions.AreaMaps.StationRevealMaskBank | revealPointer;
        byte[] tilemapBytes = RomDataReader.ReadFixedBank(
            bus, tilemapAddress, MapSourceDefinitions.AreaMaps.TilemapBytes);
        byte[] revealBytes = RomDataReader.ReadFixedBank(
            bus, revealAddress, MapSourceDefinitions.AreaMaps.StationRevealMaskBytes);
        var cells = new MapCell[AreaMapSize.WidthInMapTiles * AreaMapSize.HeightInMapTiles];
        for (int y = 0; y < AreaMapSize.HeightInMapTiles; y++)
        {
            for (int x = 0; x < AreaMapSize.WidthInMapTiles; x++)
            {
                int nativeWordIndex = AreaMapPages.GetTilemapWordIndex(new(checked((ushort)x), checked((ushort)y)));
                cells[y * AreaMapSize.WidthInMapTiles + x] = MapCellCharacters.Decode(new MapTileWord(
                    BinaryPrimitives.ReadUInt16LittleEndian(
                        tilemapBytes.AsSpan(nativeWordIndex * sizeof(ushort), sizeof(ushort)))));
            }
        }

        return new AreaMapPresentationAsset(cells, new CartridgeAreaMap(area, cells, revealBytes));
    }
}
