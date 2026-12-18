using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;
using System.Buffers.Binary;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads the map screen's pages and characters from the cartridge.</summary>
public static partial class MapScreenExtractor
{
    /// <summary>The frame word $82:9628 writes the selected area name from.</summary>
    private const int RoomLabelFirstWord = 170;

    /// <summary>
    /// The thirteen map-screen pages: the world map's foreground, and each Zebes area's background and room frame. A room
    /// frame is the cartridge's header, its blank fill, footer words 1 through 160 and the area's masked name.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    internal static MapScreenPresentation Decode(ISnesAddressSpace bus)
    {
        var pages = new Dictionary<MapScreenPageId, BackgroundTile[]>();
        Add(MapScreenDefinitions.WorldForeground, RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.FileSelectMap.AreaForeground, MapScreenDefinitions.PageBytes), WorldMapArtworkFormat.TileColumns);
        for (int index = 0; index < MapScreenDefinitions.ZebesAreas; index++)
        {
            AreaId area = AreaNumberCodec.At(index);
            Add(MapScreenDefinitions.WorldBackground(area), RomDataReader.ReadFixedBank(bus,
                MapSourceDefinitions.FileSelectMap.AreaBackgrounds + index * MapScreenDefinitions.PageBytes, MapScreenDefinitions.PageBytes), WorldMapArtworkFormat.TileColumns);
            var frame = new byte[MapScreenDefinitions.PageBytes];
            RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.FileSelectMap.RoomFrame, MapSourceDefinitions.FileSelectMap.RoomFrameHeaderWords * 2).CopyTo(frame, 0);
            for (int word = MapSourceDefinitions.FileSelectMap.RoomFrameHeaderWords; word < MapScreenDefinitions.PageCells; word++)
                BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(word * 2), MapSourceDefinitions.FileSelectMap.RoomFrameBlank);
            // Native's reverse copy supplies footer words 1..160, not 0..159.
            RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.FileSelectMap.RoomFrameFooter + 2, MapSourceDefinitions.FileSelectMap.RoomFrameFooterWords * 2).CopyTo(frame, MapSourceDefinitions.FileSelectMap.RoomFrameHeaderWords * 2);
            int label = RomDataReader.ReadWordFixedBank(bus, MapSourceDefinitions.FileSelectMap.AreaLabelPointers + index * 2);
            for (int word = 0; word < MapSourceDefinitions.FileSelectMap.RoomLabelWords; word++)
                BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan((RoomLabelFirstWord + word) * 2),
                    (ushort)(RomDataReader.ReadWordFixedBank(bus, MapSourceDefinitions.Menu.ObjectBank | (label + word * 2)) & MapSourceDefinitions.FileSelectMap.RoomLabelMask));
            Add(MapScreenDefinitions.RoomFrame(area), frame, MapTileAtlasFormat.TileColumns);
        }
        return new MapScreenPresentation(pages);

        void Add(MapScreenPageId page, byte[] bytes, int columns)
        {
            var tiles = new BackgroundTile[MapScreenDefinitions.PageCells];
            for (int index = 0; index < tiles.Length; index++)
            {
                var word = new MapTileWord(BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(index * 2)));
                tiles[index] = new BackgroundTile(word.CharacterIndex, word.PaletteIndex,
                    word.Mirroring.HasFlag(PictureFlip.Horizontal), word.Mirroring.HasFlag(PictureFlip.Vertical), word.HasPriority);
            }
            pages.Add(page, tiles);
        }
    }

    /// <summary>The world map's foreground (4-bpp) and background (2-bpp) characters, SNES planar.</summary>
    internal static WorldMapCharacters Characters(ISnesAddressSpace bus) => new(
        RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Menu.ForegroundCharacters, WorldMapArtworkFormat.ForegroundBytes),
        RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Menu.BackgroundCharacters, WorldMapArtworkFormat.BackgroundBytes));
}
