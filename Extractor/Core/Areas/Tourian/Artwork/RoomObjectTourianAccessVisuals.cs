using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Areas.Tourian.Artwork;

/// <summary>
/// The extracted pictures of the Tourian access floor's frames: the empty row, the crumble rows and the six-row clear
/// (#1557). The frames' terrain and run offsets stay the game's.
/// </summary>
public sealed partial class RoomObjectTourianAccessVisuals : IRoomObjectFamilyPictures
{
    /// <summary>Holds the pictures the extractor made of every access-floor frame.</summary>
    /// <param name="images">Every access-floor frame's picture, keyed by its draw.</param>
    internal RoomObjectTourianAccessVisuals(RoomObjectFrameImages<RoomObjectDraw> images) => Images = Ensure.NotNull(images);

    /// <summary>Every access-floor frame's picture, keyed by its draw.</summary>
    internal RoomObjectFrameImages<RoomObjectDraw> Images { get; }
}
