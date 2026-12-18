using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads Samus's four full-body palette cycles from the cartridge, not their timing.</summary>
public static partial class SamusFullBodyCycleColorExtractor
{
    /// <summary>Each family's four shades for each suit: the speed booster's, the Screw Attack's, a stored shine's and a shinespark's.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static SamusFullBodyCycleColors Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var palettes = new Dictionary<SamusFullBodyCycleShade, RgbColor[]>();
        foreach (SamusFullBodyCycleFamily family in (SamusFullBodyCycleFamily[])[SamusFullBodyCycleFamily.SpeedBooster,
                     SamusFullBodyCycleFamily.ScrewAttack, SamusFullBodyCycleFamily.StoredShine, SamusFullBodyCycleFamily.ActiveShinespark])
        {
            foreach (SamusSuit suit in SamusSuitListLayout.Order)
            {
                for (int shade = 0; shade < SamusFullBodyCycleColorFormat.ShadesPerSuit; shade++)
                {
                    SamusFullBodyCycleShade palette = new(family, suit, shade);
                    palettes.Add(palette, CartridgeColours.RowAsShown(bus, Address(palette), SamusFullBodyCycleColorFormat.ColorsPerPalette));
                }
            }
        }
        return new(palettes);
    }

    /// <summary>
    /// Where the cartridge holds <paramref name="palette"/>'s colours in bank $9B, its colour zero's word: its family's first
    /// shade, then a suit's and a shade's stride on from it.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The palette names no family, no suit Samus wears or no shade.</exception>
    internal static int Address(SamusFullBodyCycleShade palette)
    {
        int place = SamusSuitListLayout.Order.IndexOf(palette.Suit);
        if (place < 0)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "Samus has no such suit.");
        if ((uint)palette.Shade >= SamusFullBodyCycleColorFormat.ShadesPerSuit)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such cycle shade.");
        int pointer = checked((ushort)(palette.Family switch
        {
            SamusFullBodyCycleFamily.SpeedBooster => SamusSourceDefinitions.SpeedBoosterCyclePalettes,
            SamusFullBodyCycleFamily.StoredShine => SamusSourceDefinitions.StoredShineCyclePalettes,
            SamusFullBodyCycleFamily.ActiveShinespark => SamusSourceDefinitions.ActiveShinesparkCyclePalettes,
            SamusFullBodyCycleFamily.ScrewAttack => SamusSourceDefinitions.ScrewAttackCyclePalettes,
            _ => throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such cycle family."),
        } + place * SamusSourceDefinitions.CyclePaletteSuitStride + palette.Shade * SamusSourceDefinitions.CyclePaletteShadeStride));
        return SamusSourceDefinitions.PaletteBank.Value | pointer;
    }
}
