namespace SuperMetroid.Core.Enemies;

/// <summary>An entry that places its enemy at a room position.</summary>
/// <param name="Position">The enemy's initial room position in whole pixels, each coordinate wrapping around the room.</param>
public sealed partial record EnemyPlacedAt(Position16<RoomPixels> Position) : EnemyPlacing
{
}
