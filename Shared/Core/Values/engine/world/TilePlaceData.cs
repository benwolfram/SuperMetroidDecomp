namespace Rebirth.Values;

/// <summary>Where a small picture lies in a sheet of them.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TilePlaceData
{
    /// <summary>Its column.</summary>
    public int Column { get; set; }

    /// <summary>Its row.</summary>
    public int Row { get; set; }
}
