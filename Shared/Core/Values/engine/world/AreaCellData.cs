namespace Rebirth.Values;

/// <summary>A cell of an area's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class AreaCellData
{
    /// <summary>Its column.</summary>
    public int Column { get; set; }

    /// <summary>Its row.</summary>
    public int Row { get; set; }

    /// <summary>The small picture it shows.</summary>
    public string Shows { get; set; } = "";

    /// <summary>Whether it is secret.</summary>
    public bool? Secret { get; set; }

    /// <summary>Whether exploring it explores the cell above.</summary>
    public bool? ExploresAbove { get; set; }

    /// <summary>The colour it is filled with, as six hexadecimal digits; none when not given.</summary>
    public string? Fill { get; set; }
}
