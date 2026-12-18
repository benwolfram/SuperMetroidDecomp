namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// Where Ceres Ridley's fight plays in his chamber (#2232): where he stands and may fly, the lines his lift-off, hover,
/// fireballs, lunge and swoop turn on, the points he flies to, and where the Baby he carries falls and is caught.
/// </summary>
internal static partial class CeresRidleyArenaDefinitions
{
    /// <summary>
    /// The top-left corner of the box his movement keeps him in, where it lies from the room's origin: the box reaches
    /// above the chamber, to a negative height.
    /// </summary>
    internal static readonly Offset16<RoomPixels> MovementMinimum = new(40, -32);

    /// <summary>The bottom-right corner of the box his movement keeps him in, where it lies from the room's origin.</summary>
    internal static readonly Offset16<RoomPixels> MovementMaximum = new(224, 176);
}
