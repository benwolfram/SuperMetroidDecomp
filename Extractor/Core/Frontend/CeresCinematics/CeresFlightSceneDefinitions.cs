using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.Core.Fx.ColourEffects;

namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>The opening flight toward Ceres: its music, colour effects, floor views, caption timing and fade.</summary>
internal static partial class CeresFlightSceneDefinitions
{
    /// <summary>
    /// The gunship engine's flickering colours on the rear view's floor, started as the rear view is set up, just before the
    /// station's navigation lights (#1733).
    /// </summary>
    internal const ColourEffectId GunshipEngineFlicker = CeresDestructionSceneDefinitions.GunshipEngineFlicker;

    /// <summary>The station's blinking navigation lights on its sprites, started as the rear view is set up (#1733).</summary>
    internal const ColourEffectId NavigationLights = ColourEffectId.CutsceneCeresNavigationLightsSprite;

    /// <summary>
    /// The colour effect each actor colouring animates (#1733): an actor drawn in the colouring shows the frame the
    /// effect last showed over its drawn colours.
    /// </summary>
    internal static IReadOnlyDictionary<CeresSpriteColouring, ColourEffectColours> LitColours { get; } =
        new Dictionary<CeresSpriteColouring, ColourEffectColours>
        {
            [CeresSpriteColouring.Station] = ColourEffectColours.CeresNavigationLightsSprite,
        };
}
