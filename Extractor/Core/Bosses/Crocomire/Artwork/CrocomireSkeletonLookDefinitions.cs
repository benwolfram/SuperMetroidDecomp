using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Bosses.Crocomire.Artwork;

/// <summary>
/// Crocomire's skeleton look (#1406, #1538): how long his death spends baring the skeleton behind the wall before it shows,
/// and the look it shows.
/// </summary>
internal static partial class CrocomireSkeletonLookDefinitions
{
    /// <summary>His look once his death has bared the skeleton, which his skeleton's frames and the spike wall's pieces show.</summary>
    internal static EncounterLook SkeletonLook { get; } = new(EncounterArtwork.Crocomire, "Skeleton");
}
