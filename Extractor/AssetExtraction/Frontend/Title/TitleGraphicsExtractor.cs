using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Title;

/// <summary>Decodes the title's Mode 7 floor, OBJ and Baby Metroid characters and its floor map and OBJ compositions.</summary>
internal static partial class TitleGraphicsExtractor
{
    /// <summary>The title's characters, map and compositions, validated.</summary>
    internal static TitleGraphicsCharacters Characters(ISnesAddressSpace bus) =>
        TitleGraphicsCharacters.Of(Map(bus), FloorCharacters(bus), ObjectCharacters(bus), BabyCharacters(bus));

    /// <summary>The title's Mode 7 floor map and OBJ compositions.</summary>
    internal static TitleFloorMapDocument Map(ISnesAddressSpace bus) => new()
    {
        Version = TitleGraphicsFormat.Version,
        Width = TitleGraphicsFormat.MapWidth,
        Height = TitleGraphicsFormat.MapHeight,
        Tiles = Read(bus, TitleSourceDefinitions.FloorMap, TitleFloorTileDefinitions.FloorMapByteCount, "Mode 7 map")
            .Select(value => (int)value).ToArray(),
        Sprites = TitleSpriteExtractor.Extract(bus),
        Cards = TitleSpriteExtractor.ExtractCards(bus),
    };

    /// <summary>The chunky Mode 7 floor characters.</summary>
    internal static byte[] FloorCharacters(ISnesAddressSpace bus) =>
        Read(bus, TitleSourceDefinitions.FloorCharacters, TitleFloorTileDefinitions.FloorCharacterByteCount, "Mode 7 characters");

    /// <summary>The planar 4-bpp OBJ characters.</summary>
    internal static byte[] ObjectCharacters(ISnesAddressSpace bus) =>
        Read(bus, TitleSourceDefinitions.ObjectCharacters, TitleGraphicsFormat.ObjectCharacterByteCount, "OBJ characters");

    /// <summary>The chunky Baby Metroid Mode 7 characters.</summary>
    internal static byte[] BabyCharacters(ISnesAddressSpace bus) =>
        Read(bus, TitleSourceDefinitions.BabyMetroidCharacters, TitleFloorTileDefinitions.BabyCharacterByteCount, "Baby Metroid characters");

    /// <summary>The first <paramref name="count"/> bytes of the compressed stream at <paramref name="address"/>.</summary>
    private static byte[] Read(ISnesAddressSpace bus, int address, int count, string name)
    {
        byte[] decompressed = RomDataReader.Decompress(Ensure.NotNull(bus), address);
        if (decompressed.Length < count)
            throw new InvalidDataException($"Title {name} stream is shorter than {count} bytes.");
        return decompressed.AsSpan(0, count).ToArray();
    }
}
