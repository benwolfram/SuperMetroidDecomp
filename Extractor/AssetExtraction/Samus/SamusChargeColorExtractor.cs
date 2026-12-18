using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads Samus's charge, pseudo-Screw and Hyper-shot palettes from the cartridge.</summary>
public static partial class SamusChargeColorExtractor
{
    /// <summary>
    /// Each suit's six charged-beam and six pseudo-Screw palettes, and the Hyper shot's ten in the order its cycle shows
    /// them, the reverse of the cartridge's pointer table.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    internal static SamusChargeColors Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(BySuit(SamusChargeKind.ChargedBeam), BySuit(SamusChargeKind.PseudoScrew),
            new SamusHyperBeamColors([.. Enumerable.Range(0, SamusChargeColorFormat.HyperFrameCount).Select(frame =>
                Palette(HyperShotAddress(bus, SamusChargeColorFormat.HyperFrameCount - 1 - frame)))]));

        Dictionary<SamusSuit, RgbColor[][]> BySuit(SamusChargeKind kind) => SamusSuitListLayout.Order.ToDictionary(suit => suit,
            suit => Enumerable.Range(0, SamusChargeColorFormat.PhasesPerSuit)
                .Select(phase => Palette(Address(bus, new SamusChargeShade(kind, suit, phase)))).ToArray());

        RgbColor[] Palette(int address) => CartridgeColours.RowAsShown(bus, address, SamusChargeColorFormat.ColorsPerPalette);
    }

    /// <summary>
    /// Where the cartridge holds <paramref name="palette"/>'s colours, its colour zero's word: the suit's list of six phase
    /// pointers in bank $91, named by the family's table, and the phase's pointer in it into bank $9B.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The palette names no charge family, no suit Samus wears or no phase.</exception>
    internal static int Address(ISnesAddressSpace bus, SamusChargeShade palette)
    {
        Ensure.NotNull(bus);
        int top = palette.Kind switch
        {
            SamusChargeKind.ChargedBeam => SamusSourceDefinitions.BeamChargePointers.Value,
            SamusChargeKind.PseudoScrew => SamusSourceDefinitions.PseudoScrewPointers.Value,
            _ => throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such charge family."),
        };
        int place = SamusSuitListLayout.Order.IndexOf(palette.Suit);
        if (place < 0)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "Samus has no such suit.");
        if ((uint)palette.Step >= SamusChargeColorFormat.PhasesPerSuit)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such charge phase.");
        int list = RomDataReader.ReadWordFixedBank(bus, top + place * sizeof(ushort));
        int pointer = RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.PoseBank.Value | (list + palette.Step * sizeof(ushort)));
        return SamusSourceDefinitions.PaletteBank.Value | pointer;
    }

    /// <summary>
    /// Where the cartridge holds the Hyper shot's flash colours shown at <paramref name="frame"/>, its colour zero's word: the
    /// list is read backward from its last pointer, skipping the padding word before its first.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is past the flash's frames.</exception>
    internal static int HyperShotAddress(ISnesAddressSpace bus, int frame)
    {
        Ensure.NotNull(bus);
        if ((uint)frame >= SamusChargeColorFormat.HyperFrameCount)
            throw new ArgumentOutOfRangeException(nameof(frame));
        int tableOffset = (SamusChargeColorFormat.HyperFrameCount - frame) * sizeof(ushort);
        return SamusSourceDefinitions.PaletteBank.Value |
            RomDataReader.ReadWordFixedBank(bus, SamusSourceDefinitions.HyperBeamShotPointers.Value + tableOffset);
    }
}
