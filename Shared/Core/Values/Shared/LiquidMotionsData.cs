namespace Rebirth.Values;

/// <summary>The rise and drain of a room's liquid.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class LiquidMotionsData
{
    /// <summary>Its rise.</summary>
    public LiquidMotionData Rise { get; set; } = new();

    /// <summary>Its drain.</summary>
    public LiquidMotionData Drain { get; set; } = new();
}
