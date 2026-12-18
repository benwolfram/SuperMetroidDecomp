namespace Rebirth.Values;

/// <summary>The HUD's mark of the reserve tanks' auto refill.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudReserveData
{
    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }

    /// <summary>Its picture with energy in reserve.</summary>
    public string Full { get; set; } = "";

    /// <summary>Its picture with none.</summary>
    public string Empty { get; set; } = "";

    /// <summary>Its picture cleared.</summary>
    public string Cleared { get; set; } = "";
}
