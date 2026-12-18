namespace Rebirth.Values;

/// <summary>What an enemy shows and sounds as a shot dies on it, or as it dies.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EnemyEffectData
{
    /// <summary>The effect shown, by its data file.</summary>
    public string? Effect { get; set; }

    /// <summary>The sound heard, by name.</summary>
    public string? Sound { get; set; }

    /// <summary>The effect shown in place of the plain one for a death by a hit of a kind, by the kind.</summary>
    public Dictionary<string, string>? ByKind { get; set; }
}
