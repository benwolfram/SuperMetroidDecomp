using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The map and menu sprites as the extractor reads them from the cartridge (#1409, #1463): the ordered compositions of
/// the map and menu sprites, whose palette inheritance retains live animation, and the menu OBJ characters the menu
/// sprite sheets compose them over. Every named composition holds its parts and the character page holds the
/// characters whole (#1615).
/// </summary>
public sealed partial class MapSpriteArtwork : MapSpriteCompositions
{
    /// <summary>Every named map marker, elevator, indicator, label and title composition.</summary>
    private readonly Dictionary<MapSpriteId, SpriteComposition> frames;

    /// <summary>Retains the compositions and the menu OBJ characters.</summary>
    /// <param name="frames">The compositions, one per named role.</param>
    /// <param name="page">The menu OBJ characters.</param>
    private MapSpriteArtwork(Dictionary<MapSpriteId, SpriteComposition> frames, SpriteArtwork page)
    {
        this.frames = frames;
        Page = page;
    }

    /// <summary>The shared menu OBJ page the catalog's compositions draw from (#1358).</summary>
    public SpriteArtwork Page { get; }

    /// <summary>A named map marker, elevator, label, or indicator as a whole frame over the menu OBJ page (#1392).</summary>
    internal SpriteFrame Frame(MapSpriteId id)
    {
        string name = MapSpriteDefinitions.Names[id];
        return Ensure.Listed(frames, id).ToFrame(name, 0);
    }

    /// <summary>
    /// The map sprites' compositions, read from the cartridge's menu spritemaps in their parts' order, over the menu OBJ
    /// characters at $B6:C000.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">The world title's sprite binding is not the cartridge's, or a composition holds too many parts.</exception>
    internal static MapSpriteArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        if (RomDataReader.ReadWordFixedBank(bus, MapSourceDefinitions.FileSelectMap.LabelSpritemaps) != MapSpriteOrdinals.Spritemaps.Word(MapSpriteId.WorldTitle))
            throw new InvalidDataException("Unexpected native world-title sprite binding.");
        var frames = new Dictionary<MapSpriteId, SpriteComposition>();
        foreach (MapSpriteId id in MapSpriteFormat.FrameOrder)
        {
            string name = MapSpriteDefinitions.Names[id];
            SpriteVisualPart[] parts = MenuSpriteExtractor.Read(bus, MapSpriteOrdinals.Spritemaps.Word(id));
            if (parts.Length > MapSpriteFormat.MaximumParts)
                throw new InvalidDataException($"Map sprite {name} holds {parts.Length} parts, more than {MapSpriteFormat.MaximumParts}.");
            frames.Add(id, MenuSpriteCompiler.Compile(parts, name));
        }
        return new(frames, new SpriteArtwork(new SpriteArtworkId(SpriteArtworkKind.MenuObjects),
            RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Menu.ObjectCharacters, MapSpriteFormat.ByteCount)));
    }
    /// <summary>Enumerates the named map sprite roles in the order they are read.</summary>
    public static IEnumerable<MapSpriteFrameName> FrameNames =>
        MapSpriteFormat.FrameOrder.Select(id => new MapSpriteFrameName(id, MapSpriteDefinitions.Names[id]));
}
