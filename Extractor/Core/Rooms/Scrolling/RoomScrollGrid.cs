using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Rooms.Scrolling;

/// <summary>
/// One room's scroll grid: a <see cref="RoomScrollState"/> for each of its screens, row by row, kept among the session's
/// scroll cells (<c>ScrollCellsKeptAcrossRooms&lt;TCell, TArea&gt;</c>), whose cells past the room's own keep what earlier
/// rooms left there.
/// </summary>
/// <remarks>
/// Cells are screen-sized (256x256 pixels), not 16x16 room blocks. Closed cells form a camera boundary; open ones are
/// traversable, and those open with the camera aligned to the screen's top align the camera vertically differently. Scroll
/// triggers, doors, enemies and scripted events change cells during play.
/// </remarks>
public sealed partial class RoomScrollGrid
{
    /// <summary>How many scroll cells the game keeps: no room has more screens.</summary>
    public const int KeptCellCount = 50;
}
