namespace Rebirth.Values;

/// <summary>A path Botwoon takes from one hole to another.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BotwoonPathData
{
    /// <summary>The hole it starts at.</summary>
    public int From { get; set; }

    /// <summary>The hole it ends at.</summary>
    public int To { get; set; }

    /// <summary>Whether it runs inside the wall.</summary>
    public bool InsideWall { get; set; }

    /// <summary>Its steps, each a digit of the eight ways, 0 through 7.</summary>
    public string Steps { get; set; } = "";
}
