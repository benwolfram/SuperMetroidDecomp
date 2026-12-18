namespace Rebirth.Values;

/// <summary>What the data file of a shutter gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ShutterValues : EnemyValues
{
    /// <summary>The sound of it setting off, by name.</summary>
    public string ActivationSound { get; set; } = "";
}
