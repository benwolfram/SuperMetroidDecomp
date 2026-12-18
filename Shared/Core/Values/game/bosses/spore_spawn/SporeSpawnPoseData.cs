namespace Rebirth.Values;

/// <summary>One pose of Spore Spawn's colliders, and whether its core takes shots in it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SporeSpawnPoseData : ColliderPoseData
{
    /// <summary>Whether its core takes shots in the pose.</summary>
    public bool CoreTakesShots { get; set; }
}
