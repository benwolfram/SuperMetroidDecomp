namespace Rebirth.Values;

/// <summary>The options menus: their backdrop, pages, headings, places and sounds.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OptionsMenuData
{
    /// <summary>The colour behind them.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>Their background.</summary>
    public string Background { get; set; } = "";

    /// <summary>The width of the stars the background repeats beyond the screen.</summary>
    public int BackgroundStarsWidth { get; set; }

    /// <summary>The heading of each page, by the page.</summary>
    public Dictionary<string, PlacedPictureData> Headings { get; set; } = [];

    /// <summary>The frame of a heading of words.</summary>
    public string HeadingFrame { get; set; } = "";

    /// <summary>The first page.</summary>
    public WordedPictureData Primary { get; set; } = new();

    /// <summary>The special settings' page in each language, by the language.</summary>
    public Dictionary<string, WordedPictureData> Special { get; set; } = [];

    /// <summary>The controller's page in each language, by the language.</summary>
    public Dictionary<string, WordedPictureData> Controller { get; set; } = [];

    /// <summary>Where the cursor rests on each row of the controller's page.</summary>
    public List<PlaceData> ButtonRows { get; set; } = [];

    /// <summary>Where each button's name lies on the controller's page.</summary>
    public List<PlaceData> ButtonNames { get; set; } = [];

    /// <summary>How far the controller's page scrolls.</summary>
    public int ButtonsScroll { get; set; }

    /// <summary>How far it scrolls each update.</summary>
    public int ButtonsScrollStep { get; set; }

    /// <summary>The words of the first page's rows of languages as each language set shows them, the one set lit, by the language.</summary>
    public Dictionary<string, List<PlacedWordsData>> Languages { get; set; } = [];

    /// <summary>Each special setting's toggle, by the setting, by the language.</summary>
    public Dictionary<string, Dictionary<string, OptionToggleData>> Toggles { get; set; } = [];

    /// <summary>The special settings, in their rows' order.</summary>
    public List<string> SpecialRows { get; set; } = [];

    /// <summary>Where the cursor rests on each choice, by name.</summary>
    public Dictionary<string, PlaceData> Places { get; set; } = [];

    /// <summary>The cursor moving.</summary>
    public string MoveSound { get; set; } = "";

    /// <summary>A choice selected.</summary>
    public string SelectSound { get; set; } = "";

    /// <summary>How many updates the screen is black as it is entered.</summary>
    public int EntryBlackUpdates { get; set; }

    /// <summary>How many levels of darkness it fades through.</summary>
    public int FadeLevels { get; set; }

    /// <summary>Its timelines, by name.</summary>
    public Dictionary<string, TimelineData> Timelines { get; set; } = [];
}
