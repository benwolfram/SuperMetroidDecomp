using System.Runtime.CompilerServices;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Frontend.Title;

/// <summary>
/// The title's turning floor (#1467, #1538): one picture of the whole floor without the Baby Metroid lying on it, and one
/// picture of the Baby in each pose of its pulse animation, drawn over the floor where it lies. The extractor composes them
/// from the title's floor map and artwork.
/// </summary>
public static partial class TitleFloors
{
    /// <summary>The name of the whole floor's picture.</summary>
    public const string FloorFrameName = "floor";

    /// <summary>The name of the picture of the Baby in <paramref name="pose"/>.</summary>
    public static string BabyFrameName(TitleBabyPose pose) => $"baby-{TitleBabyPoseKeys.Written.Of(pose)}";
}
