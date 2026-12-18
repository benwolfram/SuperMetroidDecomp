using SuperMetroid.Core.Samus.Death;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes Samus's fatal-damage colours (#1637): her suited and suitless death colours only pre-colour her death shades, so
/// they are never extracted; what the game itself works with, the death step each explosion frame shows and the colour the room whitens to at each whiteout step, is extracted
/// by purpose in the death-step document, which the player edits in place.
/// </summary>
public static partial class SamusDeathPaletteExtractor
{
    /// <summary>
    /// Decodes three ten-row suited families, ten suitless rows, twenty-two whiteout shades, and nine explosion death steps
    /// from bank $9B. Suited order is Power, Varia, Gravity.
    /// </summary>
    internal static SamusDeathPalettes Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        Dictionary<SamusSuit, RgbColor[][]> suited = SamusSuitListLayout.Order.ToDictionary(suit => suit, suit =>
        {
            var steps = new RgbColor[SamusShadeDefinitions.Death.ExplosionShadeCount][];
            for (int palette = 0; palette < steps.Length; palette++)
            {
                steps[palette] = ReadPalette(bus, SuitedAddress(bus, suit, palette));
            }
            return steps;
        });
        var suitless = new RgbColor[SamusShadeDefinitions.Death.ExplosionShadeCount][];
        for (int palette = 0; palette < suitless.Length; palette++)
        {
            suitless[palette] = ReadPalette(bus, SuitlessAddress(bus, palette));
        }
        var whiteout = new RgbColor[SamusShadeDefinitions.Death.WhiteoutShadeCount];
        for (int shade = 0; shade < whiteout.Length; shade++)
            whiteout[shade] = Color(bus.ReadCartridgeWord(WhiteoutAddress(shade)));
        // The cartridge's explosion records follow the explosion's pictures in the order its animation shows them.
        var selectors = new Dictionary<SamusDeathExplosionFrame, int>();
        for (int record = 0; record < SamusDeathSheetDefinitions.Explosion.Count; record++)
        {
            SamusDeathExplosionFrame frame = SamusDeathSheetDefinitions.Explosion[record];
            int selector = bus.ReadCartridgeByte(SamusSourceDefinitions.DeathExplosionTimingAndPaletteIndices.Value + record * 2 + 1);
            if (selectors.TryGetValue(frame, out int known) && known != selector)
                throw new InvalidDataException($"Samus's death explosion shows its {frame} picture in two death steps.");
            selectors[frame] = selector;
        }
        return new SamusDeathPalettes(
            suited,
            suitless, whiteout, selectors);
    }

    /// <summary>The colour of one of the cartridge's colour words, which must be a fifteen-bit colour.</summary>
    private static RgbColor Color(ushort word) =>
        RgbColor.IsColorWord(word) ? RgbColor.FromWord(word)
            : throw new InvalidDataException($"Samus death-palette color ${word:X4} sets bit 15.");

    /// <summary>Decodes all colors in one native sixteen-entry death palette row.</summary>
    private static RgbColor[] ReadPalette(ISnesAddressSpace bus, int address)
    {
        var colors = new RgbColor[SamusDeathPalettes.ColorCount];
        for (int color = 0; color < colors.Length; color++)
            colors[color] = Color(bus.ReadCartridgeWord(SamusSourceDefinitions.PaletteBank.Value |
                unchecked((ushort)(address + color * sizeof(ushort)))));
        return colors;
    }

    /// <summary>
    /// Where the cartridge holds <paramref name="suit"/>'s colours at death step <paramref name="step"/> in bank $9B, its
    /// colour zero's word, named by the suit's list of step pointers.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The suit is none Samus wears, or the step is past the death's.</exception>
    internal static int SuitedAddress(ISnesAddressSpace bus, SamusSuit suit, int step)
    {
        Ensure.NotNull(bus);
        int place = SamusSuitListLayout.Order.IndexOf(suit);
        if (place < 0)
            throw new ArgumentOutOfRangeException(nameof(suit), suit, "Samus has no such suit.");
        if ((uint)step >= SamusShadeDefinitions.Death.ExplosionShadeCount)
            throw new ArgumentOutOfRangeException(nameof(step));
        return SamusSourceDefinitions.PaletteBank.Value | bus.ReadCartridgeWord(SamusSourceDefinitions.SuitPointers.Value +
            place * SamusShadeDefinitions.Death.ExplosionShadeCount * sizeof(ushort) + step * sizeof(ushort));
    }

    /// <summary>Where the cartridge holds her suitless body's colours at death step <paramref name="step"/> in bank $9B.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is past the death's steps.</exception>
    internal static int SuitlessAddress(ISnesAddressSpace bus, int step)
    {
        Ensure.NotNull(bus);
        if ((uint)step >= SamusShadeDefinitions.Death.ExplosionShadeCount)
            throw new ArgumentOutOfRangeException(nameof(step));
        return SamusSourceDefinitions.PaletteBank.Value |
            bus.ReadCartridgeWord(SamusSourceDefinitions.SuitlessPointers.Value + step * sizeof(ushort));
    }

    /// <summary>Where the cartridge holds the colour of whiteout step <paramref name="step"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is past the whiteout's steps.</exception>
    internal static int WhiteoutAddress(int step) => (uint)step < SamusShadeDefinitions.Death.WhiteoutShadeCount
        ? SamusSourceDefinitions.DeathWhiteoutShades.Value + step * sizeof(ushort)
        : throw new ArgumentOutOfRangeException(nameof(step));
}
