using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// One draw a room object makes on the room's level data: a frame of its family (#1402, #2034). A draw is drawn by its own
/// family (<see cref="RoomObjectDrawFamily{TFrame}"/>), so a timed table that holds frames of several families draws each
/// through the family it belongs to. A family's visual catalog keys its extracted pictures by the draw. Where the game
/// stored each draw is known only to the extractor.
/// </summary>
internal abstract partial record RoomObjectDraw
{
}
