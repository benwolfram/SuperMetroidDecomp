namespace Rebirth.Values;

/// <summary>What the data file of a dud shot gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DudShotValues
{
    /// <summary>The sound of a shot it stops, by name.</summary>
    public string DudSound { get; set; } = "";
}
