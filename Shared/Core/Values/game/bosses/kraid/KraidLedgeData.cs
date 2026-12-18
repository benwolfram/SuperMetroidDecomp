namespace Rebirth.Values;

/// <summary>A ledge of Kraid's body that a nail can land on.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidLedgeData
{
    /// <summary>How far down its top lies from Kraid's place.</summary>
    public int Top { get; set; }

    /// <summary>How far across its left end lies from Kraid's place.</summary>
    public int Left { get; set; }
}
