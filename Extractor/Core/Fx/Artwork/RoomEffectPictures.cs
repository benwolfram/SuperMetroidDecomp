using SuperMetroid.Core.Rooms.Artwork;

namespace SuperMetroid.Core.Fx.Artwork;

/// <summary>
/// The artwork each room effect shows on the effect overlay, drawn from a room's effect overlay picture sheet by the effect
/// (#1466, #1514, #1536, #1706). The extractor pictures, in every tileset's sheet, the artwork of each effect a room state of
/// the tileset runs that shows any (<see cref="RoomFxOverlayState.ShowsOnOverlay"/>): a liquid's surface strip and body under
/// <see cref="SurfaceName"/> and <see cref="BodyName"/>, an atmosphere's picture under <see cref="AtmosphereName"/>.
/// </summary>
public static partial class RoomEffectPictures
{
    /// <summary>The name, in a room's effect overlay picture sheet, of the surface strip of liquid effect <paramref name="type"/>.</summary>
    public static string SurfaceName(RoomFxType type) => $"Fx{RoomFxTypeKeys.Written.Of(type)}.Surface";

    /// <summary>The name, in a room's effect overlay picture sheet, of the body of liquid effect <paramref name="type"/>.</summary>
    public static string BodyName(RoomFxType type) => $"Fx{RoomFxTypeKeys.Written.Of(type)}.Body";

    /// <summary>The name, in a room's effect overlay picture sheet, of the picture of atmosphere effect <paramref name="type"/>.</summary>
    public static string AtmosphereName(RoomFxType type) => $"Fx{RoomFxTypeKeys.Written.Of(type)}";
}
