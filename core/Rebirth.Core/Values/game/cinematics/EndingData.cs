namespace Rebirth.Values;

/// <summary>The ending: the escape, the blast, the credits and Samus's reward.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EndingData
{
    /// <summary>The floor of clouds.</summary>
    public string CloudFloor { get; set; } = "";

    /// <summary>The colours the floor of clouds is loaded with.</summary>
    public ColourChangeData CloudFloorColours { get; set; } = new();

    /// <summary>The lava's colours over the clouds.</summary>
    public ColourStepsData CloudLava { get; set; } = new();

    /// <summary>The crust's colours over the clouds.</summary>
    public ColourStepsData CloudCrust { get; set; } = new();

    /// <summary>The floor of clouds above and below.</summary>
    public string TopAndBottomCloudFloor { get; set; } = "";

    /// <summary>The colours that floor is loaded with.</summary>
    public ColourChangeData TopAndBottomCloudFloorColours { get; set; } = new();

    /// <summary>The clouds' greying.</summary>
    public ColourStepsData GreyClouds { get; set; } = new();

    /// <summary>The floor of the planet.</summary>
    public string PlanetFloor { get; set; } = "";

    /// <summary>The floor of the gunship.</summary>
    public string GunshipFloor { get; set; } = "";

    /// <summary>The gunship coming out of the light.</summary>
    public ColourStepsData GunshipEmergence { get; set; } = new();

    /// <summary>The gunship's colours once it has flown clear.</summary>
    public ColourChangeData GunshipColours { get; set; } = new();

    /// <summary>The floor of the last shot.</summary>
    public string ShotFloor { get; set; } = "";

    /// <summary>The planet's explosion.</summary>
    public string PlanetExplosion { get; set; } = "";

    /// <summary>The glow of its burst.</summary>
    public string BurstGlow { get; set; } = "";

    /// <summary>The finale's explosion.</summary>
    public string FinaleExplosion { get; set; } = "";

    /// <summary>The finale's glow.</summary>
    public string FinaleGlow { get; set; } = "";

    /// <summary>The blast's colours.</summary>
    public ColourChangeData BlastColours { get; set; } = new();

    /// <summary>The blast flaring.</summary>
    public ColourStepsData BlastSupernova { get; set; } = new();

    /// <summary>The blast widening.</summary>
    public ColourStepsData BlastWide { get; set; } = new();

    /// <summary>The space behind the planet whitening out.</summary>
    public ColourStepsData BlastSpace { get; set; } = new();

    /// <summary>The colour of space at each step of its whitening out.</summary>
    public List<string> BlastSpaceBackdrops { get; set; } = [];

    /// <summary>The finale's flash.</summary>
    public ColourStepsData BlastFinale { get; set; } = new();

    /// <summary>The colours the afterglow is loaded with.</summary>
    public ColourChangeData ExplosionAfterglowColours { get; set; } = new();

    /// <summary>The afterglow's pulse.</summary>
    public ColourStepsData ExplosionAfterglowPulse { get; set; } = new();

    /// <summary>The clear time's figures: their lettering, a cell a figure, and the corner of the first.</summary>
    public PlacedFontData ClearTimeFigures { get; set; } = new();

    /// <summary>
    /// Whether the clear time shows the seconds of play after the minutes, each two figures put up together: hours,
    /// a colon, minutes, a colon, seconds, in the five steps the cartridge's hours and minutes are put up in. The
    /// cartridge shows none.
    /// </summary>
    public bool ClearTimeSeconds { get; set; }

    /// <summary>The credits' words, each placed on the roll from its top.</summary>
    public List<PlacedWordsData> CreditsWords { get; set; } = [];

    /// <summary>How far the credits scroll.</summary>
    public int CreditsScroll { get; set; }

    /// <summary>The backdrop Samus waits on.</summary>
    public string WaitingBackdrop { get; set; } = "";

    /// <summary>Samus in the heat's waves.</summary>
    public string WavySamus { get; set; } = "";

    /// <summary>The words of the panel of the results, placed from the panel's corner.</summary>
    public List<PlacedWordsData> ResultPanelWords { get; set; } = [];

    /// <summary>The words of the panel of the copyright, placed from the panel's corner.</summary>
    public List<PlacedWordsData> CopyrightPanelWords { get; set; } = [];

    /// <summary>The logo.</summary>
    public string Logo { get; set; } = "";

    /// <summary>The colours of the logo's pieces.</summary>
    public ColourChangeData LogoPieceColours { get; set; } = new();

    /// <summary>The logo's crossfade.</summary>
    public ColourStepsData LogoCrossfade { get; set; } = new();

    /// <summary>The pictures of a shooting star.</summary>
    public List<string> ShootingStar { get; set; } = [];

    /// <summary>How far a shooting star's picture is offset.</summary>
    public PlaceData ShootingStarOffset { get; set; } = new();

    /// <summary>The sound of the last shot.</summary>
    public string ShotSound { get; set; } = "";

    /// <summary>The words of the results, by their name in the game's text.</summary>
    public Dictionary<string, PlacedFontData> ResultTexts { get; set; } = [];

    /// <summary>Samus's last words.</summary>
    public LastWordsData LastWords { get; set; } = new();

    /// <summary>Its timelines, by name.</summary>
    public Dictionary<string, TimelineData> Timelines { get; set; } = [];
}
