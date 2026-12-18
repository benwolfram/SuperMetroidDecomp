namespace Rebirth.Values;

/// <summary>The game over screen: its page, places, timelines, music and sounds.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GameOverData
{
    /// <summary>Its music.</summary>
    public string Music { get; set; } = "";

    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>Its page.</summary>
    public WordedPictureData Page { get; set; } = new();

    /// <summary>The cursor moving.</summary>
    public string MoveSound { get; set; } = "";

    /// <summary>How many updates the screen is black as it is entered.</summary>
    public int EntryBlackUpdates { get; set; }

    /// <summary>How many levels of darkness it fades through.</summary>
    public int FadeLevels { get; set; }

    /// <summary>How long an answer holds before it is acted on.</summary>
    public int AnswerHoldUpdates { get; set; }

    /// <summary>Where things lie, by name.</summary>
    public Dictionary<string, PlaceData> Places { get; set; } = [];

    /// <summary>How the visor lights it, with the VISOR HUD.</summary>
    public GameOverVisorData Visor { get; set; } = new();

    /// <summary>Its timelines, by name.</summary>
    public Dictionary<string, TimelineData> Timelines { get; set; } = [];
}
