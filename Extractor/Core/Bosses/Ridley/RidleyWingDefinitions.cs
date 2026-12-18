using SuperMetroid.Core.Bosses.Ridley.Artwork;

namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>How fast Ridley's wings beat for the speed he flies at, and the pose each Ridley's wing beat starts in (#2232, #2329).</summary>
internal static partial class RidleyWingDefinitions
{
    /// <summary>The pose Ceres Ridley's wings show first: fully lowered.</summary>
    internal static RidleyWingPose CeresFirstPose => RidleySupplementalVisualDefinitions.WingsDown;

    /// <summary>The pose Lower Norfair Ridley's wings show first: fully raised.</summary>
    internal static RidleyWingPose NorfairFirstPose => RidleySupplementalVisualDefinitions.WingsRaised;
}
