namespace Rebirth.Values;

/// <summary>The sets of music that hold a version of each piece of their own.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MusicVersionsData
{
    /// <summary>The sets with a version of each piece, by the piece.</summary>
    public Dictionary<string, List<string>> Tracks { get; set; } = [];
}
