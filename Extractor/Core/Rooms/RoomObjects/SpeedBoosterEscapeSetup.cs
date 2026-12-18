namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>The Speed Booster's escape's setup.</summary>
internal sealed partial record SpeedBoosterEscapeSetup : RoomObjectPlacementSetup
{
    /// <inheritdoc/>
    internal override RoomObjectKind Kind => RoomObjectKind.SpeedBoosterEscape;
}
