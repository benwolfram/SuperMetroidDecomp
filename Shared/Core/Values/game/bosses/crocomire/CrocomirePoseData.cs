namespace Rebirth.Values;

/// <summary>One pose of Crocomire's colliders, how its parts answer shots and touches, and its mouth.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomirePoseData : ColliderPoseData
{
    /// <summary>How each part answers a shot, by the part's name.</summary>
    public Dictionary<string, string> Shots { get; set; } = [];

    /// <summary>How each part answers a touch, by the part's name.</summary>
    public Dictionary<string, string> Touches { get; set; } = [];

    /// <summary>The state of its mouth in the pose.</summary>
    public string Mouth { get; set; } = "";
}
