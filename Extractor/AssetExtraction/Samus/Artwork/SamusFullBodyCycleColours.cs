using SuperMetroid.Core;
using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus.Artwork;

/// <summary>
/// Samus's full-body cycle colours by cycle palette (#1464): for each family's shade and suit, the colours her suit shows.
/// The extractor decodes them from the extracted document, whose palette order is its own knowledge; the cycles that
/// choose a palette are Samus's.
/// </summary>
public sealed partial class SamusFullBodyCycleColours
{
    /// <summary>Each cycle palette's suit colours.</summary>
    private readonly Dictionary<SamusFullBodyCycleShade, ImmutableArray<RgbColor>> palettes;

    /// <summary>Keeps the decoded palettes.</summary>
    /// <param name="palettes">Each cycle palette's suit colours, as many as Samus's suit holds.</param>
    /// <exception cref="ArgumentException">A palette does not hold a whole suit's colours.</exception>
    internal SamusFullBodyCycleColours(IReadOnlyDictionary<SamusFullBodyCycleShade, ImmutableArray<RgbColor>> palettes)
    {
        Ensure.NotNull(palettes);
        foreach (ImmutableArray<RgbColor> colours in palettes.Values)
            Ensure.LengthEqual(colours.AsSpan(), SamusColourSets.ColoursPerSet);
        this.palettes = new(palettes);
    }

    /// <summary>Every palette the assets hold, which the extractor pre-colours Samus's sheets in (#1512).</summary>
    public IEnumerable<SamusFullBodyCycleShade> Palettes => palettes.Keys;

    /// <summary>One colour of Samus's suit under a cycle palette.</summary>
    /// <param name="palette">The cycle palette.</param>
    /// <param name="colorIndex">The colour within Samus's suit.</param>
    /// <exception cref="ArgumentOutOfRangeException">The palette is not catalogued, or the colour is not one of the suit's.</exception>
    public RgbColor Resolve(SamusFullBodyCycleShade palette, int colorIndex)
    {
        ImmutableArray<RgbColor> colours = Palette(palette);
        if ((uint)colorIndex >= (uint)colours.Length) throw new ArgumentOutOfRangeException(nameof(colorIndex));
        return colours[colorIndex];
    }

    /// <summary>The suit colours of <paramref name="palette"/>.</summary>
    private ImmutableArray<RgbColor> Palette(SamusFullBodyCycleShade palette) =>
        palettes.TryGetValue(palette, out ImmutableArray<RgbColor> colours)
            ? colours
            : throw new ArgumentOutOfRangeException(nameof(palette), $"Uncatalogued full-body palette {palette}.");
}
