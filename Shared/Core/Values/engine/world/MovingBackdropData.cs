namespace Rebirth.Values;

/// <summary>The pictures a backdrop moves through, in turn.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MovingBackdropData
{
    /// <summary>Its pictures, in turn.</summary>
    public List<string> Pictures { get; set; } = [];

    /// <summary>How many updates each shows.</summary>
    public int Updates { get; set; }
}
