namespace Rebirth.Values;

/// <summary>The colours a set of graphics keeps lit through a door's transition.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DoorLitData
{
    /// <summary>Those kept lit, each six hexadecimal digits and, after a stroke, a region.</summary>
    public List<string> Lit { get; set; } = [];

    /// <summary>Those kept lit between rooms that show their tiles through it.</summary>
    public List<string> LitBetweenCommonRooms { get; set; } = [];
}
