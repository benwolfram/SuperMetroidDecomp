namespace Rebirth.Values;

/// <summary>A point measured in pixels and their fractions.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FinePoint
{
    /// <summary>How far across.</summary>
    public Pixels X { get; set; }

    /// <summary>How far down.</summary>
    public Pixels Y { get; set; }
}
