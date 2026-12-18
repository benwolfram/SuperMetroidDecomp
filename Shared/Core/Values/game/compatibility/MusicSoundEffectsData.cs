namespace Rebirth.Values;

/// <summary>The pieces of music that sound as sound effects do.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MusicSoundEffectsData
{
    /// <summary>The pieces.</summary>
    public List<string> Songs { get; set; } = [];
}
