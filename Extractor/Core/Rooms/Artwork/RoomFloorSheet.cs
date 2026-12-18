using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// The extracted turning floor of one tileset whose rooms show one (#1392, #1467, #1649, #2104, #2573): the whole floor, which
/// shows nothing where the actors shown on it stand, and a picture of every one of those actors' pictures, placed by its
/// origin and drawn by the frame (#1536) with the floor's transform over it. The extractor composes them once, coloured with the
/// tileset's standard colours and the actors' colours as a room load leaves them; the pictures of one actor share its place,
/// and no two actors overlap. A tileset whose rooms show no turning floor installs none.
/// </summary>
public sealed partial class RoomFloorSheet
{
    /// <summary>The frame picturing the whole floor a room starts from.</summary>
    public const string FloorFrameName = "floor";

    /// <summary>
    /// The name under which a floor's sheet marks <paramref name="frame"/> as the picture its actor rests in on the floor
    /// (#2573), the picture <paramref name="frame"/> shows.
    /// </summary>
    public static string RestingNameOf(CeresFloorActorPicture frame) => $"Ceres.Resting.{CeresFloorActorPictureKeys.Written.Of(frame)}";

    /// <summary>The written name of <paramref name="tileset"/>'s floor.</summary>
    public static string NameOf(TilesetDefinition tileset) => $"Floor.{RoomBlockSheet.NameOf(tileset)}";

    /// <summary>The name <paramref name="frame"/>'s picture is written under in a floor's sheet.</summary>
    public static string PictureNameOf(CeresFloorActorPicture frame) => $"Ceres.{CeresFloorActorPictureKeys.Written.Of(frame)}";
}
