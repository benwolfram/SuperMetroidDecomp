namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>An elevator platform's setup.</summary>
internal sealed partial record ElevatorPlatformSetup : RoomObjectPlacementSetup
{
    /// <inheritdoc/>
    internal override RoomObjectKind Kind => RoomObjectKind.ElevatorPlatform;
}
