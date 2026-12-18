namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>The Bomb Torizo statue's hand's setup.</summary>
internal sealed partial record BombTorizoHandSetup : RoomObjectPlacementSetup
{
    /// <inheritdoc/>
    internal override RoomObjectKind Kind => RoomObjectKind.BombTorizoHand;
}
