using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;
using System.Buffers.Binary;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Decodes the rooms' characters, blocks, base palettes, background tilemaps and scrolling skies from the cartridge. They
/// only compose the room sheets (#1636, #1638), so they are decoded in memory and nothing of them is filed.
/// </summary>
internal static partial class RoomArtworkDecoder
{
    /// <summary>The common room elements' characters, each character set's, and the Tourian statue ghost's.</summary>
    internal static RoomCharacterAtlases Characters(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        RoomTilesetSourceMap sources = RoomTilesetSources.Read(bus);
        var sets = new Dictionary<RoomCharacterSet, RoomCharacterAtlas>();
        foreach (TilesetDefinition tileset in RoomTilesets.All)
        {
            if (!sets.ContainsKey(tileset.Characters))
                sets.Add(tileset.Characters, Atlas(RomDataReader.Decompress(bus, sources.Characters[tileset.Characters])));
        }
        // The ghost sheet is stored uncompressed, so its length is the library background's.
        sets.Add(RoomCharacterSet.TourianStatueGhost, Atlas(RomDataReader.ReadFixedBank(bus,
            sources.Characters[RoomCharacterSet.TourianStatueGhost], LibraryBackgroundStagingDefinitions.TourianStatueGhostByteCount)));
        return new RoomCharacterAtlases(Atlas(RomDataReader.Decompress(bus, RoomTilesetSourceDefinitions.CreCharacters)), sets);

        static RoomCharacterAtlas Atlas(byte[] planar)
        {
            _ = RoomCharacterAtlasFormat.ValidateTileCount(planar.Length);
            return new RoomCharacterAtlas(planar);
        }
    }

    /// <summary>The common room elements' blocks and each block set's.</summary>
    internal static RoomMetatileCatalog Blocks(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        RoomTilesetSourceMap sources = RoomTilesetSources.Read(bus);
        var sets = new Dictionary<RoomBlockSet, RoomMetatileAtlas>();
        foreach (TilesetDefinition tileset in RoomTilesets.All)
        {
            if (!sets.ContainsKey(tileset.Blocks))
                sets.Add(tileset.Blocks, RoomMetatileAtlas.Decode(RomDataReader.Decompress(bus, sources.Blocks[tileset.Blocks])));
        }
        return new RoomMetatileCatalog(RoomMetatileAtlas.Decode(RomDataReader.Decompress(bus, RoomTilesetSourceDefinitions.CreBlocks)), sets);
    }

    /// <summary>Each room palette's 128 base background colours.</summary>
    internal static RoomStaticPalettes Palettes(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        RoomTilesetSourceMap sources = RoomTilesetSources.Read(bus);
        var palettes = new Dictionary<RoomPaletteSet, RoomStaticPalette>();
        foreach (TilesetDefinition tileset in RoomTilesets.All)
        {
            RoomPaletteSet set = tileset.Palette;
            if (palettes.ContainsKey(set))
                continue;
            SnesAddress address = sources.Palettes[set];
            byte[] decompressed = RomDataReader.Decompress(bus, address);
            if (decompressed.Length < RoomStaticPaletteFormat.ByteCount)
                throw new InvalidDataException($"Room palette {address} has only ${decompressed.Length:X} bytes.");
            var colours = new RgbColor[RoomStaticPaletteFormat.ColorCount];
            for (int index = 0; index < colours.Length; index++)
            {
                int word = BinaryPrimitives.ReadUInt16LittleEndian(decompressed.AsSpan(index * sizeof(ushort)));
                colours[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word)).ToRgbColor();
            }
            palettes.Add(set, new RoomStaticPalette(colours));
        }
        return new RoomStaticPalettes(palettes);
    }

    /// <summary>Every background tilemap, keyed by the background it pictures.</summary>
    internal static RoomBackgroundTilemaps Backgrounds(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var tilemaps = new Dictionary<RoomBackgroundTilemap, RoomBackgroundTilemapAtlas>();
        foreach ((RoomBackgroundTilemap tilemap, int address) in RoomBackgroundSourceDefinitions.Tilemaps.OrderBy(pair => pair.Key))
            tilemaps.Add(tilemap, RoomBackgroundTilemapExtractor.Decode(RomDataReader.Decompress(bus, address)));
        return new RoomBackgroundTilemaps(tilemaps);
    }

    /// <summary>The seven contiguous bank-$8A scrolling-sky pages.</summary>
    internal static RoomSkyTilemaps Skies(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var pages = new RoomBackgroundTilemapAtlas[RoomSkyTilemapFormat.PageCount];
        for (int page = 0; page < pages.Length; page++)
        {
            pages[page] = RoomBackgroundTilemapExtractor.Decode(RomDataReader.ReadFixedBank(bus,
                LibraryBackgroundOperands.SkyPageAddress(page), RoomSkyTilemapFormat.PageByteCount));
        }
        return new RoomSkyTilemaps(pages);
    }
}
