using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// One extracted pre-coloured room background (#1392, #1466, #1555): the picture a room shows on the background, coloured
/// with its own colours, and the cells whose pictures change with the room's appearance inputs. A library background
/// pictures one period of what it shows (#1651), laid out as its room shows it (#1617), which the background shows over and
/// over across and down; the scrolling sky pictures all its rows.
/// </summary>
public sealed partial class RoomBackgroundImage
{
    /// <summary>The frame of an image's sheet that pictures the whole background.</summary>
    public const string FrameName = "image";

    /// <summary>The written name of the sky <paramref name="sky"/>'s rows in a room of <paramref name="tileset"/>.</summary>
    public static string SkyNameOf(ScrollingSky sky, TilesetDefinition tileset) =>
        $"Sky{ScrollingSkyKeys.Written.Of(sky)}.{RoomBlockSheet.NameOf(tileset)}";

    /// <summary>
    /// The written name of <paramref name="background"/>'s picture <paramref name="picture"/> in a room of
    /// <paramref name="tileset"/>: a door's picture is named for its door, the ordinary picture for the background alone.
    /// </summary>
    public static string NameOf(LibraryBackground background, LibraryBackgroundPicture picture, TilesetDefinition tileset) =>
        $"{Ensure.NotNull(background).Name}{(Ensure.NotNull(picture) is LibraryBackgroundPicture.DoorPicture shown ? "." + shown.Door.Name : "")}.{RoomBlockSheet.NameOf(tileset)}";
}
