namespace Rebirth.Values;

/// <summary>A label on an area's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class AreaLabelData
{
    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }

    /// <summary>Its picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>The words written over it, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> Words { get; set; } = [];

    /// <summary>A fact under which alone it shows.</summary>
    public string? When { get; set; }

    /// <summary>A fact under which it does not show.</summary>
    public string? Unless { get; set; }
}
