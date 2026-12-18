namespace Rebirth.Values;

/// <summary>One pose of an Oum's colliders, and how its parts answer shots and touches.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OumPoseData : ColliderPoseData
{
    /// <summary>How each part answers a shot: "shell" or "soft", by the part's name.</summary>
    public Dictionary<string, string>? Shots { get; set; }

    /// <summary>How each part answers a touch: "hurts" or "shoves", by the part's name.</summary>
    public Dictionary<string, string>? Touches { get; set; }
}
