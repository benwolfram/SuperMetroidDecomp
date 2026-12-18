namespace Rebirth.Values;

/// <summary>The opening: its narration, its flashbacks and the flight to Ceres.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class IntroData
{
    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>Its first card.</summary>
    public string FirstCard { get; set; } = "";

    /// <summary>The narration's last line.</summary>
    public string FinalLine { get; set; } = "";

    /// <summary>The portrait the narration is over.</summary>
    public string Portrait { get; set; } = "";

    /// <summary>The narration's font.</summary>
    public string Font { get; set; } = "";

    /// <summary>The sound of a letter typed.</summary>
    public string TypingSound { get; set; } = "";

    /// <summary>The narration's pages.</summary>
    public List<IntroPageData> Pages { get; set; } = [];

    /// <summary>The languages the narration is subtitled in.</summary>
    public List<string>? SubtitledLanguages { get; set; }

    /// <summary>The fonts of a letter's glow, step by step.</summary>
    public List<string> GlowFonts { get; set; } = [];

    /// <summary>How many updates each step of a glow takes.</summary>
    public int GlowStepUpdates { get; set; }

    /// <summary>The colours a flashback is seen through, from the darkest.</summary>
    public List<string> FlashbackRamp { get; set; } = [];

    /// <summary>The flashback of the fight with Mother Brain.</summary>
    public string MotherBrainDemo { get; set; } = "";

    /// <summary>The flashback of the run to the egg.</summary>
    public string DiscoveryRunDemo { get; set; } = "";

    /// <summary>The flashback of the look at the egg.</summary>
    public string DiscoveryLookDemo { get; set; } = "";

    /// <summary>The baby's delivery.</summary>
    public string DeliveryPicture { get; set; } = "";

    /// <summary>The baby's examination.</summary>
    public string ExaminationPicture { get; set; } = "";

    /// <summary>The colour behind the flight.</summary>
    public string FlightBackdrop { get; set; } = "";

    /// <summary>The gunship from the front.</summary>
    public string FrontFloor { get; set; } = "";

    /// <summary>The gunship from the rear.</summary>
    public string RearFloor { get; set; } = "";

    /// <summary>What is seen out of the rear, from the nearest to the farthest.</summary>
    public List<RearViewData> RearView { get; set; } = [];

    /// <summary>The space beyond it all.</summary>
    public string SpaceBeyond { get; set; } = "";

    /// <summary>The flicker of the gunship's engines.</summary>
    public ColourStepsData EngineFlicker { get; set; } = new();

    /// <summary>The station's navigation lights.</summary>
    public ColourStepsData NavigationLights { get; set; } = new();

    /// <summary>The name of the flight's caption in the game's text.</summary>
    public string Caption { get; set; } = "";

    /// <summary>The caption's font.</summary>
    public string CaptionFont { get; set; } = "";

    /// <summary>The caption's second line.</summary>
    public string CaptionSecondPicture { get; set; } = "";

    /// <summary>Where things lie, by name.</summary>
    public Dictionary<string, PlaceData> Places { get; set; } = [];

    /// <summary>Its timelines, by name.</summary>
    public Dictionary<string, TimelineData> Timelines { get; set; } = [];

    /// <summary>The words written over the first card, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> FirstCardWords { get; set; } = [];

    /// <summary>The words written over the caption's second wording, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> CaptionSecondWords { get; set; } = [];
}
