namespace Rebirth.Values;

/// <summary>What the data file of a gunship gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GunshipValues : RoomObjectValues
{
    /// <summary>The timelines of its hatch, by their data files.</summary>
    public string PadClosed { get; set; } = "";

    /// <summary>The timeline of its hatch opening.</summary>
    public string PadOpening { get; set; } = "";

    /// <summary>The timeline of its hatch closing.</summary>
    public string PadClosing { get; set; } = "";

    /// <summary>The picture of its top half.</summary>
    [Rebirth.Json.JsonName("top")]
    public string TopPicture { get; set; } = "";

    /// <summary>The steps of its lights' glow, by their data file.</summary>
    [Rebirth.Json.JsonName("glow")]
    public string GlowFile { get; set; } = "";

    /// <summary>The picture of its bottom half.</summary>
    [Rebirth.Json.JsonName("bottom")]
    public string BottomPicture { get; set; } = "";

    /// <summary>How far its bottom half lies below its top one, in pixels.</summary>
    public int BottomBelowTop { get; set; }

    /// <summary>How far its hatch lies above its top half, in pixels.</summary>
    public int PadAboveTop { get; set; }

    /// <summary>
    /// How far above where it rests it slows, coming down to land with her aboard, from 4.5 pixels an update to 2.5, in
    /// pixels.
    /// </summary>
    public int DescentSlowsAbove { get; set; } = 351;

    /// <summary>The sound of it hovering, by name.</summary>
    public string HoverSound { get; set; } = "";

    /// <summary>The sound of its hatch opening.</summary>
    public string PadOpeningSound { get; set; } = "";

    /// <summary>The sound of its hatch closing.</summary>
    public string PadClosingSound { get; set; } = "";

    /// <summary>The sound of the game being saved, heard as its question goes away answered yes.</summary>
    public string SavingSound { get; set; } = "";

    /// <summary>
    /// How many updates pass between its question going away answered yes and its message of having saved.
    /// </summary>
    public int SavingUpdates { get; set; }

    /// <summary>How many updates its message of having saved stays up before it can be dismissed.</summary>
    public int SavedMessageHoldUpdates { get; set; }

    /// <summary>How many updates nothing shows before its message of having saved begins to open.</summary>
    public int SavedMessageBeforeOpeningUpdates { get; set; }
    /// <summary>The dust effects, one for each place its engines raise dust.</summary>
    public List<string> DustEffects { get; set; } = [];
}
