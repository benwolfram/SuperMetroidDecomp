namespace Rebirth.Values;

/// <summary>One pose of a thing's colliders: the size of each it changes, by its name.</summary>
[Rebirth.Json.JsonSerializable]
public partial class ColliderPoseData
{
    /// <summary>The sizes of the colliders the pose changes, each by its name.</summary>
    public Dictionary<string, Box> Colliders { get; set; } = [];
}
