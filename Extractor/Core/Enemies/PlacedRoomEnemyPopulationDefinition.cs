namespace SuperMetroid.Core.Enemies;

/// <summary>A room state's enemy population that places enemies.</summary>
/// <param name="name">The list's name.</param>
/// <param name="placements">The list's placements in order, at least one; a list that places none is an <see cref="EmptyRoomEnemyPopulationDefinition"/>.</param>
public sealed partial class PlacedRoomEnemyPopulationDefinition(string name, RoomEnemyPlacement[] placements)
    : RoomEnemyPopulationDefinition(name, Ensure.NotEmpty(placements))
{
}
