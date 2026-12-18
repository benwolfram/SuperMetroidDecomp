namespace Rebirth.Values;

/// <summary>Which pieces of music loop.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MusicLoopsData
{
    /// <summary>Whether each piece loops, by the piece.</summary>
    public Dictionary<string, bool> Pieces { get; set; } = [];
}
