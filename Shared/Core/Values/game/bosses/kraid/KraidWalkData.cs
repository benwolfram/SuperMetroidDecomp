namespace Rebirth.Values;

/// <summary>A walk Kraid may take from a place.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidWalkData
{
    /// <summary>How likely it is beside the others.</summary>
    public int Weight { get; set; }

    /// <summary>Where it ends.</summary>
    public int To { get; set; }

    /// <summary>How many updates it takes.</summary>
    public int Updates { get; set; }
}
