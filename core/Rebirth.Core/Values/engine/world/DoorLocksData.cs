namespace Rebirth.Values;

/// <summary>
/// The doors held shut until something has happened, in place of what their rooms' scenes put at them. The game's own
/// holds none: every door's cap is its scene's.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DoorLocksData
{
    /// <summary>The locked doors, by the scene of their room and then by the name of the exit in that room.</summary>
    public Dictionary<string, Dictionary<string, DoorLockData>> Locks { get; set; } = [];
}
