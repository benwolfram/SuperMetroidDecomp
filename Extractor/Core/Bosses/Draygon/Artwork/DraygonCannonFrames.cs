using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Bosses.Draygon.Artwork;

/// <summary>
/// The extracted pictures of Draygon's wall cannons' twelve frames (#1557), by frame. The cannons' shapes, collision
/// and hit counts stay with their typed objects and draws.
/// </summary>
public sealed partial class DraygonCannonFrames : IRoomObjectFamilyPictures
{
    /// <summary>Holds the pictures the extractor made of every cannon frame.</summary>
    /// <param name="images">Every cannon frame's picture.</param>
    internal DraygonCannonFrames(RoomObjectFrameImages<DraygonCannonDraw> images) => Images = Ensure.NotNull(images);

    /// <summary>Every cannon frame's picture.</summary>
    internal RoomObjectFrameImages<DraygonCannonDraw> Images { get; }
}
