namespace SuperMetroid.Core.Map;

/// <summary>
/// The written key of each <see cref="MapCellSlope"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class MapCellSlopeKeys
{
    /// <summary>Each MapCellSlope member's written key.</summary>
    internal static WrittenKeys<MapCellSlope> Written { get; } = new(new Dictionary<MapCellSlope, string>
    {
        [MapCellSlope.None] = "None",
        [MapCellSlope.RightwardFloorLow] = "RightwardFloorLow",
        [MapCellSlope.RightwardFloorHigh] = "RightwardFloorHigh",
        [MapCellSlope.RightwardCeilingLow] = "RightwardCeilingLow",
        [MapCellSlope.RightwardCeilingHigh] = "RightwardCeilingHigh",
        [MapCellSlope.LeftwardFloorLow] = "LeftwardFloorLow",
        [MapCellSlope.LeftwardFloorHigh] = "LeftwardFloorHigh",
        [MapCellSlope.LeftwardCeilingLow] = "LeftwardCeilingLow",
        [MapCellSlope.LeftwardCeilingHigh] = "LeftwardCeilingHigh",
    });
}
