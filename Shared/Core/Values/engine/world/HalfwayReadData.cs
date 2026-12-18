namespace Rebirth.Values;

/// <summary>A tile whose block is read halfway through.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HalfwayReadData
{
    /// <summary>Its column.</summary>
    public int Column { get; set; }

    /// <summary>Its row.</summary>
    public int Row { get; set; }

    /// <summary>The block read.</summary>
    public string Block { get; set; } = "";
}
