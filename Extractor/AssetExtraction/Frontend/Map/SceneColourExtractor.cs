using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Compatibility;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The scene colours (#1544): the solid colour the title and each menu screen shows where nothing is drawn, and the Ceres
/// haze's tints. Each backdrop is the first colour of the screen's own colours; the game reads these colours and no
/// palette, as every picture it draws is pre-coloured.
/// </summary>
public static partial class SceneColourExtractor
{
    /// <summary>The stock tint the Ceres haze fades in to while Ceres Ridley lives.</summary>
    internal static RgbColor StockCeresHazeBlue => StockCeresHaze(CeresHazeColor.Blue);

    /// <summary>The stock tint the Ceres haze fades in to once Ceres Ridley is dead.</summary>
    internal static RgbColor StockCeresHazeRed => StockCeresHaze(CeresHazeColor.Red);

    /// <summary>
    /// The stock tint the Ceres haze of <paramref name="color"/> fades in to: its channel at the last amplitude the fade
    /// writes before it stops. The extractor records it in the scene colours; the game reads only the extracted tint (#1596).
    /// </summary>
    internal static RgbColor StockCeresHaze(CeresHazeColor color)
    {
        const int finalAmplitude = CeresHazeDefinitions.FadeSteps - 1;
        return color switch
        {
            CeresHazeColor.Blue => new FadeLevelColour(0, 0, finalAmplitude).ToColour(),
            CeresHazeColor.Red => new FadeLevelColour(finalAmplitude, 0, 0).ToColour(),
            _ => throw new ArgumentOutOfRangeException(nameof(color), color, "The Ceres haze is blue or red."),
        };
    }

    /// <summary>The title's backdrop, the menus' backdrops and the Ceres haze's stock tints.</summary>
    /// <param name="title">The title's colours.</param>
    /// <param name="menus">The map and menu screens' colours.</param>
    internal static SceneColours Decode(TitlePalettePresentation title, MapStaticPalettes menus) =>
        new(Ensure.NotNull(title).Backdrop, Ensure.NotNull(menus).Backdrops(), new CeresHazeTints(StockCeresHazeBlue, StockCeresHazeRed));
}
