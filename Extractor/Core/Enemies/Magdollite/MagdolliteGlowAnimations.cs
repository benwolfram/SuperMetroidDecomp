using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Enemies.Magdollite;

/// <summary>
/// The room's lava glow (#2343, #2439): every frame of its cycle in order, each shown for
/// <see cref="MagdolliteMotionDefinitions.GlowFrameDuration"/> updates, which the room loops once a Magdollite has started
/// it. Every Magdollite and the lava it throws show the glow's frame.
/// </summary>
internal static partial class MagdolliteGlowAnimations
{
    /// <summary>
    /// The glow's frames in the order it shows them, from its first (#2474): the extractor writes one shade per frame, named
    /// by the frame (<see cref="Artwork.MagdolliteShades.Glow"/>).
    /// </summary>
    internal static IReadOnlyList<MagdolliteGlow> Cycle { get; } =
    [
        MagdolliteGlow.OnBrightestColour,
        MagdolliteGlow.OnDarkestColour,
        MagdolliteGlow.OnSecondDarkestColour,
        MagdolliteGlow.OnSecondBrightestColour,
    ];
}
