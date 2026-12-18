namespace Rebirth.Values;

/// <summary>A place on the screen, or from a thing.</summary>
[Rebirth.Json.JsonSerializable]
public partial class PlaceData
{
    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }
}
