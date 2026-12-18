namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>A save station's setup (#2483): the load station its placement names, which the station saves at.</summary>
/// <param name="SavesAt">The load station the save station saves at.</param>
internal sealed partial record SaveStationSetup(SaveStationPlace SavesAt) : RoomObjectPlacementSetup
{
    /// <inheritdoc/>
    internal override RoomObjectKind Kind => RoomObjectKind.SaveStation;
}
