namespace Rebirth.Values;

/// <summary>The levels of a suit's light.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SuitLevelsData
{
    /// <summary>The levels of red, green and blue it starts at.</summary>
    public List<int> Starts { get; set; } = [];

    /// <summary>The levels of red, green and blue it settles at.</summary>
    public List<int> Settles { get; set; } = [];
}
