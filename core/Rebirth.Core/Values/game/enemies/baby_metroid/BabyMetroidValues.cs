namespace Rebirth.Values;

/// <summary>What the data file of a baby metroid gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BabyMetroidValues : EnemyValues
{
    /// <summary>The terrain patch that walls its arena in.</summary>
    public string WallsUpPatch { get; set; } = "";

    /// <summary>The terrain patch that opens its arena again.</summary>
    public string WallsDownPatch { get; set; } = "";

    /// <summary>Its cry while it is calm.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>Its cry while it feeds.</summary>
    public string FeedingCrySound { get; set; } = "";

    /// <summary>Its cry as it flies from Samus's back.</summary>
    public string FlyAwayCrySound { get; set; } = "";

    /// <summary>Its cry of remorse.</summary>
    public string RemorseCrySound { get; set; } = "";

    /// <summary>How many updates each beat of its membrane lasts while it is calm.</summary>
    public int CalmPulseUpdates { get; set; } = 11;

    /// <summary>How many updates each beat of its membrane lasts while it feeds.</summary>
    public int FeedingPulseUpdates { get; set; } = 2;

    /// <summary>
    /// The fact recorded as it has drained Samus almost to nothing and lets her go, as her energy falls below 2 and the
    /// music after it is asked for ($A9:F29A); empty for none, as on the cartridge, which records nothing then.
    /// </summary>
    public string RecordsAsItLetsGo { get; set; } = "";

    /// <summary>How many beats its membrane goes round.</summary>
    public int PulseBeats { get; set; } = 8;

    /// <summary>The beat, counted from nought, on which it may cry.</summary>
    public int CryBeat { get; set; } = 5;

    /// <summary>How many times its membrane comes to that beat for each cry.</summary>
    public int BeatsACry { get; set; } = 4;
}
