namespace Rebirth.Values;

/// <summary>Where Crocomire's spit leaves it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireSpitData
{
    /// <summary>How far across.</summary>
    public int X { get; set; }

    /// <summary>How far down.</summary>
    public int Y { get; set; }

    /// <summary>The first step of its flight.</summary>
    public int FirstStep { get; set; }
}
