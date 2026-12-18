namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>
/// The direction Samus travels through a door. The values are arbitrary; the extractor decodes the door data's
/// orientation into them (#1414).
/// </summary>
public enum DoorDirection
{
    /// <summary>The destination lies to the right.</summary>
    Right,
    /// <summary>The destination lies to the left.</summary>
    Left,
    /// <summary>The destination lies below.</summary>
    Down,
    /// <summary>The destination lies above.</summary>
    Up,
}
