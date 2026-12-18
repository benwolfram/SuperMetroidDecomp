namespace Rebirth.Values;

/// <summary>A line of Samus's last words: its font and how far down it lies.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class LastWordsLineData
{
    /// <summary>Its font.</summary>
    public string Font { get; set; } = "";

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }
}
