namespace Rebirth.Values;

/// <summary>A change of the colours of a room's doors.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DoorColoursData
{
    /// <summary>The colours, place by place.</summary>
    public ColourChangeData Colours { get; set; } = new();
}
