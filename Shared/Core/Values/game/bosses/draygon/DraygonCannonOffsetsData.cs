namespace Rebirth.Values;

/// <summary>Where a cannon's pictures lie from its place facing each way.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonCannonOffsetsData
{
    /// <summary>Where they lie facing left.</summary>
    public Point Left { get; set; } = new();

    /// <summary>Where they lie facing right.</summary>
    public Point Right { get; set; } = new();
}
