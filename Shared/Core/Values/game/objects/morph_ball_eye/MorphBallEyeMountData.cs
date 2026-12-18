namespace Rebirth.Values;

/// <summary>The mount of the Morph Ball eye on one side.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MorphBallEyeMountData
{
    /// <summary>Its picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>How far across it lies from the eye's place.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies from the eye's place.</summary>
    public int Y { get; set; }
}
