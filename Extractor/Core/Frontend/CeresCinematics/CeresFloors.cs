using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>The Ceres cinematics' turning floors (#1467): the extracted picture of each <see cref="CeresFloorShot"/>.</summary>
public static partial class CeresFloors
{
    /// <summary>The name of <paramref name="shot"/>'s picture in the extracted Ceres floor sheet.</summary>
    public static string FrameName(CeresFloorShot shot) => CeresFloorShotKeys.Written.Of(shot);
}
