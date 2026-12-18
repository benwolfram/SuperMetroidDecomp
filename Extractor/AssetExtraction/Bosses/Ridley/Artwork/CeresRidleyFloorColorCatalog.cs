using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Ridley;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

/// <summary>The extracted Ceres Ridley Mode-7 zoom shades, kept as extracted, separate from movement and rotation.</summary>
public sealed partial class CeresRidleyFloorColorCatalog
{
    /// <summary>The extracted shades, by getaway zoom step.</summary>
    private readonly ColourRows steps;

    /// <summary>Keeps every zoom step's complete extracted shades.</summary>
    /// <param name="steps">Each zoom step's colours, as extracted.</param>
    /// <exception cref="InvalidDataException">A step or a colour is missing.</exception>
    internal CeresRidleyFloorColorCatalog(RgbColor[][] steps) => this.steps = new ColourRows(steps,
        CeresRidleyShadeDefinitions.GetawayZoomStepCount, CeresRidleyColorFormat.GetawayZoomColorCount, "Ceres Ridley zoom");

    /// <summary>The extracted colour <paramref name="color"/> of getaway zoom step <paramref name="zoomStep"/>.</summary>
    internal RgbColor Resolve(int zoomStep, int color) => steps.Colour(zoomStep, color);
}
