namespace Rebirth.Values;

/// <summary>What the data file of a growing shutter gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GrowingShutterValues : EnemyValues
{
    /// <summary>The sound of it starting to grow, by name.</summary>
    public string ActivationSound { get; set; } = "";
}
