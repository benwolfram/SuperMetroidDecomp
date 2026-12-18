namespace Rebirth.Values;

/// <summary>The walks Kraid may take from a place.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidWalksData
{
    /// <summary>The place.</summary>
    public int From { get; set; }

    /// <summary>The walks.</summary>
    public List<KraidWalkData> To { get; set; } = [];
}
