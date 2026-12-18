using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>The Ceres station's destruction and the approach to Zebes: their timing, motion, floor views and actor places.</summary>
internal static partial class CeresDestructionSceneDefinitions
{
    /// <summary>
    /// The gunship engine's flickering colours, started when the approach to Zebes is set up, which ends the station's
    /// navigation lights.
    /// </summary>
    internal const ColourEffectId GunshipEngineFlicker = ColourEffectId.CutsceneGunshipEngineFlicker;

    /// <summary>The station's blinking navigation lights on the turning floor, started as the station is set up (#1733).</summary>
    internal const ColourEffectId NavigationLights = ColourEffectId.CutsceneCeresNavigationLightsBackground;

    /// <summary>The PLANET ZEBES caption's fade in from black, started as the caption first shows (#1733).</summary>
    internal const ColourEffectId ZebesTextFadeIn = ColourEffectId.FadeInPlanetZebesText;

    /// <summary>The PLANET ZEBES caption's fade out to black, started as its hold ends; it stays black once faded (#1733).</summary>
    internal const ColourEffectId ZebesTextFadeOut = ColourEffectId.FadeOutPlanetZebesText;
}
