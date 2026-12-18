namespace Rebirth.Values;

/// <summary>The destruction of Ceres: the station's floors, its blast, the flight to Zebes and its titles.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CeresDestructionData
{
    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>The space beyond it all.</summary>
    public string SpaceBeyond { get; set; } = "";

    /// <summary>The floor of the station.</summary>
    public string StationFloor { get; set; } = "";

    /// <summary>The floor of its explosion.</summary>
    public string ExplosionFloor { get; set; } = "";

    /// <summary>The floor of the approach to Zebes.</summary>
    public string ApproachFloor { get; set; } = "";

    /// <summary>The station's navigation lights.</summary>
    public ColourStepsData NavigationLights { get; set; } = new();

    /// <summary>The flicker of the gunship's engines.</summary>
    public ColourStepsData EngineFlicker { get; set; } = new();

    /// <summary>Zebes.</summary>
    public string Zebes { get; set; } = "";

    /// <summary>The width of the stars Zebes repeats beyond the screen.</summary>
    public int ZebesStarsWidth { get; set; }

    /// <summary>The sound of the blast.</summary>
    public string BlastSound { get; set; } = "";

    /// <summary>How wide the blast's oval is on each of its updates.</summary>
    public List<int> BlastOvals { get; set; } = [];

    /// <summary>The blast's colour on each of its updates.</summary>
    public List<int> BlastGlows { get; set; } = [];

    /// <summary>The blast's height, in parts of its width.</summary>
    public int BlastHeightParts { get; set; }

    /// <summary>The parts its width is cut in.</summary>
    public int BlastWidthParts { get; set; }

    /// <summary>The languages the second title shows in.</summary>
    public List<string> SecondTitleLanguages { get; set; } = [];

    /// <summary>Where things lie, by name.</summary>
    public Dictionary<string, PlaceData> Places { get; set; } = [];

    /// <summary>Its timelines, by name.</summary>
    public Dictionary<string, TimelineData> Timelines { get; set; } = [];

    /// <summary>The words written over Zebes's name, placed from the name's point (#4829).</summary>
    public List<PlacedWordsData> TitleWords { get; set; } = [];

    /// <summary>The words written over Zebes's name in Japanese, placed from its point (#4829).</summary>
    public List<PlacedWordsData> SecondTitleWords { get; set; } = [];
}
