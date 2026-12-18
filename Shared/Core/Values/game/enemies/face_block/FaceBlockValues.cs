namespace Rebirth.Values;

/// <summary>What the data file of a face block gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FaceBlockValues : EnemyValues
{
    /// <summary>
    /// The equipment the world must have given Samus for it to wake: not what she carried over from another.
    /// </summary>
    public string WakesWith { get; set; } = "";

    /// <summary>How many updates each level of its glow lasts.</summary>
    public int GlowUpdates { get; set; } = 16;
    /// <summary>The levels of its glow, in order; at least one.</summary>
    public List<ColourChangeData> Glow { get; set; } = [];
}
