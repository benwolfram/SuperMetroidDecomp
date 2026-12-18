namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>
/// One block of a room's terrain: what it shows and how it collides. Its behaviour parameter is kept beside it in the
/// room's grid (<see cref="RoomBlockBehavior"/>), because a block whose collision kind changes keeps its parameter.
/// </summary>
/// <param name="Appearance">What the block shows.</param>
/// <param name="Collision">How the block collides.</param>
public readonly partial record struct RoomTerrainBlock(RoomBlockAppearance Appearance, RoomCollisionType Collision)
{
}
