namespace Rebirth.Values;

/// <summary>One launch of Ridley's pogo.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyPogoData
{
    /// <summary>Its speed across.</summary>
    public Pixels Across { get; set; }

    /// <summary>Its speed up.</summary>
    public Pixels Up { get; set; }

    /// <summary>The speed gained rising, each update.</summary>
    public Pixels RiseGain { get; set; }

    /// <summary>The speed gained falling, each update.</summary>
    public Pixels FallGain { get; set; }
}
