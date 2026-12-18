using SuperMetroid.Core;
using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus.Artwork;

/// <summary>
/// Samus's charge colours (#1464): the suit colours the charged-beam pulse and pseudo Screw Attack show for each suit and
/// step, and the Hyper-shot glow's cycle. The extractor decodes them from the extracted document; charge admission,
/// step advancement and the glow's timer are Samus's.
/// </summary>
public sealed partial class SamusChargeColours
{
    /// <summary>Each charge palette's suit colours.</summary>
    private readonly Dictionary<SamusChargeShade, ImmutableArray<RgbColor>> palettes;

    /// <summary>The Hyper-shot glow's colours in full-body cycle order, which its playback walks in reverse.</summary>
    private readonly SamusHyperBeamColours hyperShot;

    /// <summary>Keeps the decoded palettes and the Hyper-shot cycle.</summary>
    /// <param name="palettes">Each charge palette's suit colours, as many as Samus's suit holds.</param>
    /// <param name="hyperShot">The Hyper-shot glow's colours in full-body cycle order.</param>
    /// <exception cref="ArgumentException">A palette does not hold a whole suit's colours.</exception>
    internal SamusChargeColours(IReadOnlyDictionary<SamusChargeShade, ImmutableArray<RgbColor>> palettes,
        SamusHyperBeamColours hyperShot)
    {
        Ensure.NotNull(palettes);
        foreach (ImmutableArray<RgbColor> colours in palettes.Values)
            Ensure.LengthEqual(colours.AsSpan(), SamusColourSets.ColoursPerSet);
        this.palettes = new(palettes);
        this.hyperShot = Ensure.NotNull(hyperShot);
    }

    /// <summary>Every palette the assets hold, which the extractor pre-colours Samus's sheets in (#1512).</summary>
    public IEnumerable<SamusChargeShade> Palettes => palettes.Keys;

    /// <summary>One colour of Samus's suit under a charge palette.</summary>
    /// <param name="palette">The charge palette.</param>
    /// <param name="color">The colour within Samus's suit.</param>
    /// <exception cref="ArgumentOutOfRangeException">The palette is not catalogued, or the colour is not one of the suit's.</exception>
    internal RgbColor Resolve(SamusChargeShade palette, int color)
    {
        if (!palettes.TryGetValue(palette, out ImmutableArray<RgbColor> colours))
            throw new ArgumentOutOfRangeException(nameof(palette), $"Uncatalogued charge palette {palette}.");
        if ((uint)color >= (uint)colours.Length) throw new ArgumentOutOfRangeException(nameof(color));
        return colours[color];
    }

    /// <summary>One colour of Samus's suit at step <paramref name="step"/> of the Hyper-shot glow's cycle.</summary>
    /// <param name="step">The step of the full-body Hyper Beam cycle the glow shows.</param>
    /// <param name="color">The colour within Samus's suit.</param>
    /// <exception cref="ArgumentOutOfRangeException">The step or colour is outside the cycle.</exception>
    internal RgbColor ResolveHyperStep(int step, int color) => hyperShot.Resolve(step, color);
}
