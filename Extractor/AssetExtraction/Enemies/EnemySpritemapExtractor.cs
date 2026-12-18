using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.World.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Reads the named enemy frames' sprite parts (#1638), which only the extractor composes the enemy sheets' pictures from,
/// leaving instruction control in code.
/// </summary>
internal static partial class EnemySpritemapExtractor
{
    /// <summary>Upper bound on the sprite parts of one enemy composition.</summary>
    internal const int MaximumParts = 128;

    /// <summary>Each named enemy frame's parts, each frame displayed as itself, as the original displays every frame.</summary>
    /// <exception cref="InvalidDataException">A frame has too many parts or repeats a visual identity.</exception>
    internal static EnemySpritemapCatalog Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var frames = new Dictionary<EnemyFrameId, EnemySpritemapParts>();
        foreach (EnemyFrameName definition in EnemySpritemapDefinitions.Frames)
        {
            SnesAddress location = EnemyFrameCartridgeLookup.Of(definition.Frame);
            if (!frames.TryAdd(definition.Frame, EnemySpritemapParts.FromOwnedArray(ExtractParts(bus, location.Bank, location.Offset))))
                throw new InvalidDataException($"Enemy composition {definition.Name} repeats a visual identity.");
        }
        return EnemyFrameCartridgeLookup.RequireSameBankDisplayBindings(
            new EnemySpritemapCatalog(frames, EnemySpritemapDefinitions.Frames.ToDictionary(frame => frame.Frame, frame => frame.Frame)));
    }

    /// <summary>The parts of one ordinary OAM frame, or of one component of an extended frame.</summary>
    /// <exception cref="InvalidDataException">The frame has too many parts.</exception>
    internal static SpritePart[] ExtractParts(ISnesAddressSpace bus, int bank, int pointer) => DecodeParts(bus, bank, pointer);

    /// <summary>
    /// The parts of one enemy projectile's OAM frame (#2563), each naming the character picture it draws by its place among
    /// the projectile characters.
    /// </summary>
    /// <exception cref="InvalidDataException">The frame has too many parts.</exception>
    internal static SpritePart[] ExtractProjectileParts(ISnesAddressSpace bus, int bank, int pointer) => DecodeParts(bus, bank, pointer);

    /// <summary>The parts of the OAM frame at <paramref name="pointer"/> of <paramref name="bank"/>.</summary>
    private static SpritePart[] DecodeParts(ISnesAddressSpace bus, int bank, int pointer)
    {
        int count = bus.ReadCartridgeWordFixedBank(((int)SnesAddress.InBank(bank, pointer)));
        if (count > MaximumParts)
            throw new InvalidDataException(
                $"Enemy spritemap ${bank:X2}:{pointer:X4} has {count} parts.");
        var parts = new SpritePart[count];
        for (int index = 0; index < count; index++)
        {
            int address = unchecked((ushort)(pointer + 2 + index * 5));
            var x = new SnesSpritemapXWord(bus.ReadCartridgeWordFixedBank(((int)SnesAddress.InBank(bank, address))));
            var y = new SnesSpritemapYByte(bus.ReadCartridgeByte(((int)SnesAddress.InBank(bank, unchecked((ushort)(address + 2))))));
            var attributes = new SnesObjAttributeWord(bus.ReadCartridgeWordFixedBank(((int)SnesAddress.InBank(bank, unchecked((ushort)(address + 3))))));
            PictureFlip flips = (attributes.FlipHorizontally ? PictureFlip.Horizontal : 0) | (attributes.FlipVertically ? PictureFlip.Vertical : 0);
            parts[index] = SpritePart.Create(Offset16<ScreenPixels>.Of(x.SignedOffset, y.SignedOffset), x.IsLarge, attributes.TileNumber,
                attributes.PaletteIndex, attributes.Depth, flips);
        }
        return parts;
    }
}
