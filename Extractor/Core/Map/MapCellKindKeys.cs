namespace SuperMetroid.Core.Map;

/// <summary>
/// The written key of each <see cref="MapCellKind"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class MapCellKindKeys
{
    /// <summary>Each MapCellKind member's written key.</summary>
    internal static WrittenKeys<MapCellKind> Written { get; } = new(new Dictionary<MapCellKind, string>
    {
        [MapCellKind.Empty] = "Empty",
        [MapCellKind.Room] = "Room",
        [MapCellKind.Item] = "Item",
        [MapCellKind.SaveStation] = "SaveStation",
        [MapCellKind.Elevator] = "Elevator",
        [MapCellKind.ElevatorShaft] = "ElevatorShaft",
        [MapCellKind.ElevatorExit] = "ElevatorExit",
        [MapCellKind.Passage] = "Passage",
    });
}
