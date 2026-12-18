using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Title;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Title;

/// <summary>
/// The extractor's title artwork (#1409, #1463): the ordered OBJ compositions, the Mode 7
/// floor and Baby Metroid characters as chunky 8-bit pixels and the OBJ characters as SNES 4-bpp planar bytes, which the
/// title sheets compose from.
/// </summary>
public sealed partial class TitleGraphicsCharacters
{
    /// <summary>Compiled OAM compositions keyed by title composition.</summary>
    private readonly Dictionary<TitleSprite, SpriteComposition> sprites;

    /// <summary>Compiled OAM compositions keyed by card typing step (#1979).</summary>
    private readonly Dictionary<TitleCardTyping, SpriteComposition> cards;

    /// <summary>Owned Mode 7 floor map, floor characters and Baby Metroid characters.</summary>
    private readonly byte[] floorMap, floorCharacters, babyCharacters;

    /// <summary>Retains the compiled characters beside the validated map and compositions.</summary>
    /// <param name="map">The validated Mode 7 map and OBJ compositions.</param>
    /// <param name="floorCharacters">The chunky Mode 7 floor characters.</param>
    /// <param name="objectCharacters">The planar 4-bpp OBJ characters.</param>
    /// <param name="babyCharacters">The chunky Baby Metroid Mode 7 characters.</param>
    private TitleGraphicsCharacters(TitleFloorMapDocument map, byte[] floorCharacters, byte[] objectCharacters, byte[] babyCharacters)
    {
        floorMap = map.Tiles.Select(tile => checked((byte)tile)).ToArray();
        sprites = CompileSprites(map.Sprites);
        cards = CompileCards(map.Cards);
        this.floorCharacters = floorCharacters;
        this.babyCharacters = babyCharacters;
        // Built once here, so reading the page never changes the graphics' state.
        ObjectPage = new SpriteArtwork(new SpriteArtworkId(SpriteArtworkKind.TitleObjects),
            objectCharacters.AsSpan(0, Math.Min(TitleGraphicsFormat.ObjectCharacterByteCount, objectCharacters.Length)));
    }

    /// <summary>64-by-64 title map of Mode-7 character indexes.</summary>
    public ReadOnlySpan<byte> FloorMap => floorMap;

    /// <summary>Eight-bit Mode-7 character lane uploaded for the title backdrop.</summary>
    public ReadOnlySpan<byte> FloorCharacters => floorCharacters;

    /// <summary>Separate eight-bit Mode-7 character page for the baby Metroid scene.</summary>
    public ReadOnlySpan<byte> BabyCharacters => babyCharacters;

    /// <summary>The title OBJ page the compositions draw from: the OBJ sheet as the title uploads it (#1358).</summary>
    public SpriteArtwork ObjectPage { get; }

    /// <summary>The title artwork from its validated map document and the cartridge's characters.</summary>
    /// <param name="map">The Mode 7 map and OBJ compositions.</param>
    /// <param name="floorCharacters">The chunky Mode 7 floor characters.</param>
    /// <param name="objectCharacters">The planar 4-bpp OBJ characters.</param>
    /// <param name="babyCharacters">The chunky Baby Metroid Mode 7 characters.</param>
    /// <exception cref="InvalidDataException">The map or a composition is invalid.</exception>
    internal static TitleGraphicsCharacters Of(TitleFloorMapDocument map, byte[] floorCharacters, byte[] objectCharacters, byte[] babyCharacters) =>
        new(ValidatedMap(map), Ensure.NotNull(floorCharacters), Ensure.NotNull(objectCharacters), Ensure.NotNull(babyCharacters));

    /// <summary>One title composition as a whole frame over the title OBJ page (#1392); its parts take their draw's palette.</summary>
    internal SpriteFrame Frame(TitleSprite sprite, string name) => sprites.TryGetValue(sprite, out SpriteComposition? composition)
        ? composition.ToFrame(name, 0) : throw new InvalidDataException($"Title composition {sprite} is missing from the title artwork the import read.");

    /// <summary>One card typing step, the whole of what it shows, as a frame over the title OBJ page (#1979).</summary>
    internal SpriteFrame Frame(TitleCardTyping typed, string name) => cards.TryGetValue(typed, out SpriteComposition? composition)
        ? composition.ToFrame(name, 0) : throw new InvalidDataException($"Title card typing {typed} is missing from the title artwork the import read.");

    /// <summary>Validates the title's Mode 7 map document.</summary>
    /// <param name="map">The Mode 7 map and OBJ compositions.</param>
    /// <exception cref="InvalidDataException">The map is invalid.</exception>
    private static TitleFloorMapDocument ValidatedMap(TitleFloorMapDocument map)
    {
        Ensure.NotNull(map);
        if (map.Version != TitleGraphicsFormat.Version ||
            map.Width != TitleGraphicsFormat.MapWidth ||
            map.Height != TitleGraphicsFormat.MapHeight ||
            map.Tiles is null ||
            map.Tiles.Length != TitleGraphicsFormat.MapWidth * TitleGraphicsFormat.MapHeight ||
            map.Tiles.Any(tile => (uint)tile > byte.MaxValue))
        {
            throw new InvalidDataException(
                $"Title Mode 7 map requires version {TitleGraphicsFormat.Version}, " +
                $"{TitleGraphicsFormat.MapWidth}x{TitleGraphicsFormat.MapHeight} cells, and eight-bit tile indexes.");
        }
        return map;
    }

    /// <summary>Validates the full title composition set and compiles each editable part into OAM words.</summary>
    private static Dictionary<TitleSprite, SpriteComposition> CompileSprites(TitleSpriteFrame[]? frames)
    {
        if (frames is null || frames.Length != TitleGraphicsFormat.SpriteFrameCount)
            throw new InvalidDataException($"Title composition requires all {TitleGraphicsFormat.SpriteFrameCount} whole title sprite frames.");
        var result = new Dictionary<TitleSprite, SpriteComposition>();
        foreach (TitleSpriteFrame frame in frames)
        {
            if (frame is null || !Enum.IsDefined(frame.Sprite))
                throw new InvalidDataException("Title composition has an undefined frame name.");
            if (!result.TryAdd(frame.Sprite, Compile(frame.Parts, frame.Sprite.ToString())))
                throw new InvalidDataException($"Duplicate title frame {frame.Sprite}.");
        }
        // A correctly sized document can still repeat one composition in place of
        // another. Validate the engine's whole composition set now, before any title
        // frame runs, rather than failing later in DrawSprite.
        foreach (TitleSprite sprite in TitleGraphicsFormat.Sprites)
            if (!result.ContainsKey(sprite))
                throw new InvalidDataException(
                    $"Title composition is missing required frame {sprite}; " +
                    "keep the frame names when editing visual parts.");
        return result;
    }

    /// <summary>Validates every card typing step's frame (#1979) and compiles each editable part into OAM words.</summary>
    private static Dictionary<TitleCardTyping, SpriteComposition> CompileCards(TitleCardFrame[]? frames)
    {
        if (frames is null || frames.Length != TitleGraphicsFormat.Typings.Count)
            throw new InvalidDataException($"Title cards require all {TitleGraphicsFormat.Typings.Count} typing frames.");
        var result = new Dictionary<TitleCardTyping, SpriteComposition>();
        foreach (TitleCardFrame frame in frames)
        {
            if (frame is null || !TitleGraphicsFormat.Typings.Contains(frame.Typed))
                throw new InvalidDataException("Title card frame names no card's typing step.");
            if (!result.TryAdd(frame.Typed, Compile(frame.Parts, frame.Typed.ToString())))
                throw new InvalidDataException($"Duplicate title card frame {frame.Typed}.");
        }
        return result;
    }

    /// <summary>Validates one frame's editable parts and compiles them into OAM words.</summary>
    private static SpriteComposition Compile(SpriteVisualPart[]? editable, string frame)
    {
        if (editable is null || editable.Length > TitleGraphicsFormat.MaximumSpriteParts)
            throw new InvalidDataException($"Title frame {frame} has an invalid part count.");
        var parts = new CompiledSpritePart[editable.Length];
        for (int index = 0; index < parts.Length; index++)
        {
            SpriteVisualPart part = editable[index];
            if (part is null || part.OffsetX is < -256 or > 255 || part.OffsetY is < -128 or > 127 ||
                part.Size is not (8 or 16) || part.Palette is not null ||
                part.TileColumn < 0 || part.TileColumn >= TitleGraphicsFormat.ObjectTileColumns ||
                part.TileRow < 0 || part.TileRow >= TitleGraphicsFormat.ObjectTileRows ||
                part.TileColumn % 16 > 16 - part.Size / 8 ||
                part.TileRow > TitleGraphicsFormat.ObjectTileRows - part.Size / 8)
                throw new InvalidDataException($"Title frame {frame} part {index} is invalid.");
            int tile = part.TileRow * TitleGraphicsFormat.ObjectTileColumns + part.TileColumn;
            parts[index] = new(SpritePart.Create(Offset16<ScreenPixels>.Of(part.OffsetX, part.OffsetY), part.Size == 16, tile, 0, part.Depth,
                (part.FlipX ? PictureFlip.Horizontal : 0) |
                (part.FlipY ? PictureFlip.Vertical : 0)), InheritPalette: true);
        }
        return new SpriteComposition(parts);
    }
}
