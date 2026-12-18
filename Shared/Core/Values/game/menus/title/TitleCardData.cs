namespace Rebirth.Values;

/// <summary>A card of the opening: letters typed one after another on the backdrop.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleCardData
{
    /// <summary>How many updates pass before its first letter.</summary>
    public int OpeningUpdates { get; set; }

    /// <summary>How long its last letter stays.</summary>
    public int HoldUpdates { get; set; }

    /// <summary>
    /// Its words (#4829), typed a letter at a time: where the letter just typed lies, the letters typed before it a
    /// letter further along each, as the opening's letter scroll moves them.
    /// </summary>
    public PlacedWordsData Words { get; set; } = new();
}
