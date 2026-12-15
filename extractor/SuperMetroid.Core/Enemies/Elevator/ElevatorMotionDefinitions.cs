namespace SuperMetroid.Core.Enemies.Elevator;

/// <summary>How far an elevator moves on each update of a ride.</summary>
internal static class ElevatorMotionDefinitions
{
    /// <summary>
    /// The pixels it moves each update, every way and at every stage of a ride: 1.8000h, leaving ($A3:9579) and
    /// coming to rest ($A3:95BC).
    /// </summary>
    internal const double Speed = 1.5;
}
