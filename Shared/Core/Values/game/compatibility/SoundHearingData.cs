namespace Rebirth.Values;

/// <summary>How the cartridge's sound libraries hear the sounds asked of them.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SoundHearingData
{
    /// <summary>How many updates each sound holds its library, by the sound.</summary>
    public Dictionary<string, int> Holding { get; set; } = [];

    /// <summary>The sounds that hold their library while they sound.</summary>
    public List<string> HoldingWhileSounding { get; set; } = [];

    /// <summary>The sounds heard over a hold.</summary>
    public List<string> HeardOverHolds { get; set; } = [];

    /// <summary>The sounds that put their library in low-health mode.</summary>
    public List<string> EnteringLowHealth { get; set; } = [];

    /// <summary>The sounds that take their library out of low-health mode.</summary>
    public List<string> ClearingLowHealth { get; set; } = [];

    /// <summary>The sounds heard through low-health mode.</summary>
    public List<string> HeardThroughLowHealth { get; set; } = [];
}
