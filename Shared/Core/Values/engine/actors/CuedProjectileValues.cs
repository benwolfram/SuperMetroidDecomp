namespace Rebirth.Values;

/// <summary>What the data file of a projectile that changes as its timelines cue it gives it.</summary>
[Rebirth.Json.JsonSerializable]
public partial class CuedProjectileValues
{
    /// <summary>
    /// The timelines it changes to, each by the data file of the timeline, under the name its class uses.
    /// </summary>
    public Dictionary<string, string>? Timelines { get; set; }
}
