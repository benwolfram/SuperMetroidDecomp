namespace Rebirth.Values;

/// <summary>The cartridge's sets of music.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MusicSetsData
{
    /// <summary>The set loaded at power-on.</summary>
    public string LoadedAtStart { get; set; } = "";

    /// <summary>The theme each set plays, by the set.</summary>
    public Dictionary<string, string> Themes { get; set; } = [];
}
