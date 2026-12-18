namespace Rebirth.Values;

/// <summary>The sets of music that hold a version of each sound of their own.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SoundVersionsData
{
    /// <summary>The sets with a version of each sound, by the sound.</summary>
    public Dictionary<string, List<string>> Sounds { get; set; } = [];
}
