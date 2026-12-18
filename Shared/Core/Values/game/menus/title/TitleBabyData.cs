namespace Rebirth.Values;

/// <summary>The baby Metroid in its glass on the title's floor.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleBabyData : PlaceData
{
    /// <summary>Its timeline.</summary>
    public TimelineData Timeline { get; set; } = new();
}
