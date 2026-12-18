namespace Rebirth.Values;

/// <summary>What the data file of an owtch gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OwtchValues : EnemyValues
{
    /// <summary>How deep it burrows, in pixels, a pixel an update.</summary>
    public int BurialDepth { get; set; } = 16;

    /// <summary>Out of 256, how likely it is on any update of walking to start burrowing.</summary>
    public int SinkChance { get; set; } = 6;
}
