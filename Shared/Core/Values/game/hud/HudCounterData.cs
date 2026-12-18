namespace Rebirth.Values;

/// <summary>A counter of the HUD.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudCounterData
{
    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }

    /// <summary>How many digits it shows.</summary>
    public int Digits { get; set; }

    /// <summary>The most digits it shows.</summary>
    public int MostDigits { get; set; }
}
