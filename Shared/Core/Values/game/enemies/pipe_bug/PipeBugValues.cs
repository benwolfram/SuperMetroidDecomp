namespace Rebirth.Values;

/// <summary>What the data file of a pipe bug gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PipeBugValues : EnemyValues
{
    /// <summary>How far it rises out of its pipe at most, in pixels.</summary>
    public int EmergenceHeight { get; set; } = 16;

    /// <summary>How near across Samus must be, in pixels, to bring it out.</summary>
    public int TriggerWidth { get; set; } = 64;

    /// <summary>How far above it Samus may be, in pixels, and still bring it out.</summary>
    public int TriggerTop { get; set; } = 96;

    /// <summary>How many updates it waits, back in its pipe, before it can come out again.</summary>
    public int RespawnWait { get; set; } = 48;

    /// <summary>How far it flies each update, in pixels.</summary>
    public int FlightStep { get; set; } = 2;
}
