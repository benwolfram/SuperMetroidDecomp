namespace Rebirth.Values;

/// <summary>The sign of the station on the room's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapMarkerData
{
    /// <summary>What it is laid on.</summary>
    public PlacedPictureData Backing { get; set; } = new();

    /// <summary>Its pulse.</summary>
    public TimelineData Pulse { get; set; } = new();
}
