using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes the two authored direct small-OBJ atmospheric lists (#1638): their entries are packed sprite attributes only the
/// atmosphere sheet is composed from, so the assets hold the sheet's pictures and none of the lists.
/// </summary>
public static partial class SamusAtmosphericArtworkExtractor
{
    /// <summary>Checks the native atmospheric pointer bindings and decodes the two authored four-word direct small-OBJ attribute lists.</summary>
    /// <remarks>Type two must keep its intentional zero pointer and mutable-memory path; it is not decoded. Packed words retain tile, palette, priority, and flips.</remarks>
    internal static SamusAtmosphericSourceArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        int table = SamusSourceDefinitions.AtmosphericSpriteAttributeListPointers.Value;
        // Only nonzero, authored pointers are decoded. Type two's zero pointer is an intentional mutable-memory read, not a
        // missing art record.
        AssertPointer(bus, table, 1, SamusSourceDefinitions.TypeOneAtmosphericAttributes);
        AssertPointer(bus, table, 2, 0);
        foreach (int type in new[] { 4, 6, 7 })
            AssertPointer(bus, table, type,
                SamusSourceDefinitions.SharedAtmosphericAttributes);
        return new SamusAtmosphericSourceArtwork(
            ReadList(bus, SamusSourceDefinitions.TypeOneAtmosphericAttributes),
            ReadList(bus, SamusSourceDefinitions.SharedAtmosphericAttributes));
    }

    /// <summary>Decodes one native atmospheric list's four attribute words into single small pieces at the sprite origin.</summary>
    private static SpritePart[] ReadList(ISnesAddressSpace bus, int pointer)
    {
        var parts = new SpritePart[SamusAtmosphericArtworkDefinitions.DirectAtmosphericFrameCount];
        for (int frame = 0; frame < parts.Length; frame++)
            parts[frame] = new SnesObjAttributeWord(bus.ReadCartridgeWord(
                SamusSourceDefinitions.MovementBank.Value | pointer + frame * 2)).ToSinglePart();
        return parts;
    }

    /// <summary>Checks that each atmospheric type still selects its expected authored or zero list pointer.</summary>
    private static void AssertPointer(ISnesAddressSpace bus, int table, int type, int expected)
    {
        int actual = bus.ReadCartridgeWord((table + type * 2));
        if (actual != expected)
            throw new InvalidDataException(
                $"Atmospheric type {type} points to ${actual:X4}, expected ${expected:X4}.");
    }
}
