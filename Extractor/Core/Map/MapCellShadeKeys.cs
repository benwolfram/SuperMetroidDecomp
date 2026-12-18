namespace SuperMetroid.Core.Map;

/// <summary>
/// The written key of each <see cref="MapCellShade"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class MapCellShadeKeys
{
    /// <summary>Each MapCellShade member's written key.</summary>
    internal static WrittenKeys<MapCellShade> Written { get; } = new(new Dictionary<MapCellShade, string>
    {
        [MapCellShade.Unexplored] = "Unexplored",
        [MapCellShade.Explored] = "Explored",
    });
}
