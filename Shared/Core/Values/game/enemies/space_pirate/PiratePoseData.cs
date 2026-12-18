namespace Rebirth.Values;

/// <summary>One pose of a space pirate's colliders, and how its parts answer shots.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PiratePoseData : ColliderPoseData
{
    /// <summary>
    /// How each part answers a shot in the pose: "plain", "vulnerable" or "armour", by the part's name.
    /// </summary>
    public Dictionary<string, string>? Shots { get; set; }
}
