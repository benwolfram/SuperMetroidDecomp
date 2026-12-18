using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using static SuperMetroid.Core.Samus.Grapple.GrappleConnectionDefinitions;
using static SuperMetroid.Core.Samus.Poses.SamusPoseId;

namespace SuperMetroid.Core.Samus.Grapple;

/// <summary>How the grapple connects at each special angle: the stop or its reflection, firing cancellation and the pose a release drops into.</summary>
internal static partial class GrappleConnections
{
    /// <summary>
    /// The special connections in the order a swing compares them: each authored stop followed by its left/right
    /// reflection.
    /// </summary>
    internal static IReadOnlyList<SpecialConnection> SpecialConnections { get; } =
        [.. AuthoredStops.SelectMany(stop => new[] { stop, Reflection(stop) })];

    /// <summary>
    /// The mirror of <paramref name="stop"/> on the other side: its angle reflected as <see cref="ReflectionTurn"/>
    /// less its own, its X offset negated and its pose facing the other way; its Y offset and connection kind are shared.
    /// </summary>
    internal static SpecialConnection Reflection(SpecialConnection stop) =>
        new(ReflectionTurn - stop.Angle, SamusPoseMirror.Of(stop.Pose), stop.SamusOffset.MirroredX(), stop.Phase);
}
