namespace Rebirth.Values;

/// <summary>One of the brood that buries Draygon.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonBurierData
{
    /// <summary>How far across it starts.</summary>
    public int X { get; set; }

    /// <summary>How far down it starts.</summary>
    public int Y { get; set; }

    /// <summary>The way it heads.</summary>
    public int Heading { get; set; }

    /// <summary>The effect it is shown as.</summary>
    public string Effect { get; set; } = "";
}
