using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Fx.ColourEffects;

/// <summary>
/// Samus's heat shimmer (#1298, #1598, #1739, #1982, #2054, #2366): her suit's own heat pulse
/// (<see cref="ColourEffectAnimations.HeatPulses"/>), whose frames are the heat phases' looks, played as that pulse plays,
/// and the place in that pulse the shimmer restarts at when the heated room's glow publishes a new heat phase.
/// </summary>
public static partial class ColourEffectHeatAnimations
{
    /// <summary>The heat pulse the shimmer for <paramref name="suit"/> plays, in whose frames it shows.</summary>
    internal static ColourEffectId Pulse(ColourEffectHeatSuit suit) => ColourEffectAnimations.HeatPulses[suit];
}
