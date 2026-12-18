namespace Rebirth.Values;

/// <summary>A box things are scattered about in, at places drawn at random.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ScatterData
{
    /// <summary>How far across its corner lies.</summary>
    public int X { get; set; }

    /// <summary>How far down its corner lies.</summary>
    public int Y { get; set; }

    /// <summary>The digits of the draw that place a thing across from the corner.</summary>
    public DigitFieldData Across { get; set; } = new();

    /// <summary>The digits of the draw that place a thing down from the corner.</summary>
    public DigitFieldData Down { get; set; } = new();
}
