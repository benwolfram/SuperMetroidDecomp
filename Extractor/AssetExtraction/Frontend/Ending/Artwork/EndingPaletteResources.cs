using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>
/// Builds the ending's colour resources from the colours the extractor decoded (#1502, #1512): a whole screen's by owner, a
/// run of colours, or the logo crossfade's, each kept as decoded.
/// </summary>
public static partial class EndingPaletteResources
{
    /// <summary>Keeps a whole ending screen's selected colours, which the extractor decoded (#1512).</summary>
    /// <param name="colours">The screen's background colours, then its sprite colours.</param>
    public static EndingPalette FromScreen(ReadOnlySpan<RgbColor> colours) => new([.. colours], EndingPalette.Kind.Screen);

    /// <summary>Keeps one ending colour run's selected colours, which the extractor decoded (#1512).</summary>
    /// <param name="colours">The selected colours.</param>
    public static EndingPalette FromRun(ReadOnlySpan<RgbColor> colours) => new([.. colours], EndingPalette.Kind.Run);

    /// <summary>
    /// Keeps the logo crossfade's selected colours, which the extractor decoded by step and layer (#1512): its steps in
    /// order, each step's background colours before its sprite colours.
    /// </summary>
    /// <param name="colours">The crossfade's colours.</param>
    internal static EndingPalette FromCrossfade(EndingLogoCrossfadeColours colours)
    {
        return EndingPalette.LogoCrossfade([.. EndingLogoCrossfadeImage.Encode(colours)]);
    }
}
