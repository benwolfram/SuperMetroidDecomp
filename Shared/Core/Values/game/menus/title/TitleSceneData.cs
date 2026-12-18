namespace Rebirth.Values;

/// <summary>A step of the opening over the floor: how the floor is drawn, and where.</summary>
[Rebirth.Json.JsonSerializable]
public partial class TitleSceneData
{
    /// <summary>How much of the floor each pixel shows.</summary>
    public Pixels FloorPerPixel { get; set; }

    /// <summary>How far across the floor it begins.</summary>
    public int X { get; set; }

    /// <summary>How far down the floor it begins.</summary>
    public int Y { get; set; }
}
