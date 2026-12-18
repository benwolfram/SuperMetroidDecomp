namespace Rebirth.Values;

/// <summary>The title's opening: its music, its steps, the logo and the copyright.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleOpeningData
{
    /// <summary>Its music.</summary>
    public string Music { get; set; } = "";

    /// <summary>How many updates each letter of a card takes.</summary>
    public int LetterUpdates { get; set; }

    /// <summary>How far each letter moves on as the next is typed.</summary>
    public PlaceData LetterScroll { get; set; } = new();

    /// <summary>Its steps.</summary>
    public List<TitleStepData> Steps { get; set; } = [];

    /// <summary>The logo.</summary>
    public TitleFadingData Logo { get; set; } = new();

    /// <summary>How long the logo holds before the copyright.</summary>
    public int LogoHold { get; set; }

    /// <summary>The copyright.</summary>
    public TitleFadingData Copyright { get; set; } = new();

    /// <summary>How long the copyright holds before the title rests.</summary>
    public int CopyrightHold { get; set; }

    /// <summary>How long the fade of a skip lasts.</summary>
    public int SkipFadeUpdates { get; set; }

    /// <summary>How many levels of darkness the title fades through as it is left.</summary>
    public int LeaveFadeLevels { get; set; }

    /// <summary>How long that fade lasts.</summary>
    public int LeaveFadeUpdates { get; set; }
}
