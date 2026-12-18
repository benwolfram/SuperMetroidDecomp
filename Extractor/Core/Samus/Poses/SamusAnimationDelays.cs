using System.Diagnostics.CodeAnalysis;

namespace SuperMetroid.Core.Samus.Poses;

/// <summary>Which animation each Samus pose animates by (#1473), and how her animation reads its frames (#2048).</summary>
internal static partial class SamusAnimationDelays
{
    /// <summary>Every animation by its name, each name naming one, as the table requires as it is built.</summary>
    private static readonly IdentityTable<SamusAnimationName, SamusPoseAnimation> ByName =
        new(SamusAnimationDelayDefinitions.All.ToDictionary(animation => animation.Name));

    /// <summary>The animation <paramref name="pose"/> animates by.</summary>
    /// <exception cref="InvalidOperationException">The pose is undefined.</exception>
    internal static SamusPoseAnimation AnimationForPose(SamusPoseId pose) => SamusPoseTraits.Of(pose).Animation;

    /// <summary>The animation named <paramref name="name"/>.</summary>
    internal static SamusPoseAnimation AnimationNamed(SamusAnimationName name) => ByName[name];
}
