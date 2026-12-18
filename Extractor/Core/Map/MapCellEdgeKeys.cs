namespace SuperMetroid.Core.Map;

/// <summary>
/// The written key of each <see cref="MapCellEdge"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class MapCellEdgeKeys
{
    /// <summary>Each MapCellEdge member's written key.</summary>
    internal static WrittenKeys<MapCellEdge> Written { get; } = new(new Dictionary<MapCellEdge, string>
    {
        [MapCellEdge.Open] = "Open",
        [MapCellEdge.Wall] = "Wall",
        [MapCellEdge.ElevatorShaft] = "ElevatorShaft",
    });
}
