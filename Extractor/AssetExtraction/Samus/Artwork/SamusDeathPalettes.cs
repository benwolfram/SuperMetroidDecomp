using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Death;
using SuperMetroid.AssetExtraction.Assets;

namespace SuperMetroid.AssetExtraction.Samus.Artwork;

/// <summary>
/// The extracted suit, suitless, and whiteout colours of Samus's death sequence and its explosion's step order, every
/// colour and step kept as extracted. Explosion durations have their own owner.
/// </summary>
public sealed partial class SamusDeathPalettes
{
    /// <summary>Three suited families in pointer-table order: Power, Varia, then Gravity.</summary>
    public const int SuitCount = 3;
    /// <summary>Sixteen RGB5 words per death-flash step, one OBJ colour set, including the transparent sprite ink at index zero.</summary>
    public const int ColorCount = SamusColourSets.ColoursPerSet;

    /// <summary>The extracted suited colours, keyed by suit, then by death-flash step and ink.</summary>
    private readonly Dictionary<SamusSuit, RgbColor[][]> suited;
    /// <summary>The extracted suitless colours, by death-flash step and ink.</summary>
    private readonly RgbColor[][] suitless;
    /// <summary>The extracted whiteout shades, by whiteout counter.</summary>
    private readonly RgbColor[] whiteout;
    /// <summary>The extracted death-flash step each explosion picture selects, keyed by the picture.</summary>
    private readonly Dictionary<SamusDeathExplosionFrame, int> explosionSteps;

    /// <summary>Keeps copies of the complete extracted death artwork; no caller arrays are retained or modified.</summary>
    /// <param name="suited">Each suit's death-flash steps of RGB5 words, keyed by the suit; <see cref="SamusShadeDefinitions.Death.ExplosionShadeCount"/> and <see cref="ColorCount"/> give the dimensions.</param>
    /// <param name="suitless">The suitless death-flash steps of RGB5 words in the order the steps show, separate from suited artwork.</param>
    /// <param name="whiteout">The whiteout's RGB5 shades corresponding to ShadesOfWhite, indexed by whiteout counter rather than explosion frame.</param>
    /// <param name="explosionSteps">The death-flash step each explosion picture selects, keyed by the picture; animation durations are not part of this input.</param>
    /// <exception cref="ArgumentNullException">A top-level input is null.</exception>
    /// <exception cref="InvalidDataException">An input has the wrong dimensions, a suit or picture is missing, or an explosion step names no death-flash step.</exception>
    public SamusDeathPalettes(IReadOnlyDictionary<SamusSuit, RgbColor[][]> suited, RgbColor[][] suitless,
        RgbColor[] whiteout, IReadOnlyDictionary<SamusDeathExplosionFrame, int> explosionSteps)
    {
        Ensure.NotNull(suited);
        Ensure.NotNull(suitless);
        Ensure.NotNull(whiteout);
        Ensure.NotNull(explosionSteps);
        FixedGridShape deathSteps = new(SamusShadeDefinitions.Death.ExplosionShadeCount, ColorCount);
        if (suited.Count != SuitCount ||
            SamusSuitListLayout.Order.Any(suit => !suited.TryGetValue(suit, out RgbColor[][]? family) || !deathSteps.Fits(family)) ||
            !deathSteps.Fits(suitless) ||
            whiteout.Length != SamusShadeDefinitions.Death.WhiteoutShadeCount ||
            explosionSteps.Count != SamusDeathSheetDefinitions.Explosion.Distinct().Count() ||
            SamusDeathSheetDefinitions.Explosion.Any(frame => !explosionSteps.TryGetValue(frame, out int step) ||
                (uint)step >= SamusShadeDefinitions.Death.ExplosionShadeCount))
            throw new InvalidDataException("Samus death-palette artwork has an invalid shape or RGB5 color.");
        this.suited = SamusSuitListLayout.Order.ToDictionary(suit => suit, suit => Copy(suited[suit]));
        this.suitless = Copy(suitless);
        this.whiteout = (RgbColor[])whiteout.Clone();
        this.explosionSteps = new(explosionSteps);
    }

    /// <summary>Returns one extracted suited death colour.</summary>
    /// <param name="suit">The suit whose death colours are read.</param>
    /// <param name="palette">Death-flash step, below <see cref="SamusShadeDefinitions.Death.ExplosionShadeCount"/>: base, flash, the whitening steps, then the final foreground step.</param>
    /// <param name="color">Ink index 0..15, copied by the consumer to colours 192..207; index-zero pixels remain transparent.</param>
    /// <returns>The extracted colour; no palette is written.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Any index is outside its documented range.</exception>
    public RgbColor SuitedColor(SamusSuit suit, int palette, int color) => suited.TryGetValue(suit, out RgbColor[][]? family)
        ? Step(family, palette, color)
        : throw new ArgumentOutOfRangeException(nameof(suit), suit, "Samus has no such suit.");

    /// <summary>Returns one extracted suitless death colour.</summary>
    /// <param name="palette">Death-flash step 0..9.</param>
    /// <param name="color">Ink index 0..15, copied by the consumer to colours 240..255; index-zero pixels remain transparent.</param>
    /// <returns>The extracted colour, without changing the colours or advancing the death sequence.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Either index is outside its documented range.</exception>
    public RgbColor SuitlessColor(int palette, int color) => Step(suitless, palette, color);

    /// <summary>Returns one extracted ShadesOfWhite entry.</summary>
    /// <param name="index">Whiteout shade, not an explosion frame; the terminal call selects the last shade explicitly.</param>
    /// <returns>The RGB5 word used by the consumer to fill colours 0..191 and 208..239, excluding suited and suitless Samus palettes.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> names no whiteout shade.</exception>
    public RgbColor WhiteoutColor(int index)
    {
        if ((uint)index >= whiteout.Length)
            throw new ArgumentOutOfRangeException(nameof(index));
        return whiteout[index];
    }

    /// <summary>
    /// The death step each explosion picture shows and the room's whiteout colours, which gameplay reads (#1512); the
    /// suit and suitless colours stay here, where the extractor pre-colours her death shades from them.
    /// </summary>
    public SamusDeathSteps Steps => new(
        explosionSteps.ToDictionary(entry => entry.Key, entry => new SamusDeathShade(entry.Value)),
        SamusWhiteoutShade.All.ToDictionary(shade => shade, shade => WhiteoutColor(shade.Step)));

    /// <summary>The colour at <paramref name="palette"/> and <paramref name="color"/> of one family's death-flash steps.</summary>
    private static RgbColor Step(RgbColor[][] steps, int palette, int color)
    {
        if ((uint)palette >= steps.Length)
            throw new ArgumentOutOfRangeException(nameof(palette));
        if ((uint)color >= ColorCount)
            throw new ArgumentOutOfRangeException(nameof(color));
        return steps[palette][color];
    }

    /// <summary>Copies one family's death-flash steps.</summary>
    private static RgbColor[][] Copy(RgbColor[][] steps) => [.. steps.Select(step => (RgbColor[])step.Clone())];
}
