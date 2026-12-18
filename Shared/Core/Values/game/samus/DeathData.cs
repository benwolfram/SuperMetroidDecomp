namespace Rebirth.Values;

/// <summary>How Samus's death plays: its fades, its music, her pose, the flash and the whiteout.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DeathData
{
    /// <summary>The parts of the fade of everything but her.</summary>
    public int FadeParts { get; set; }

    /// <summary>The set of music its music is in.</summary>
    public string MusicSet { get; set; } = "";

    /// <summary>Its music.</summary>
    public string Music { get; set; } = "";

    /// <summary>How many updates pass before its music.</summary>
    public int MusicWait { get; set; }

    /// <summary>How long her pose's first picture shows.</summary>
    public int PoseFirstUpdates { get; set; }

    /// <summary>How long her pose shows before the flash.</summary>
    public int BeforeFlashUpdates { get; set; }

    /// <summary>How long the flash lasts.</summary>
    public int FlashUpdates { get; set; }

    /// <summary>The updates before the flash's first colouring.</summary>
    public int FlashFirstWait { get; set; }

    /// <summary>The flash's colourings, in turn.</summary>
    public List<DeathFlashStepData> Flash { get; set; } = [];

    /// <summary>The step of her death's colours shown on the flash's last update.</summary>
    public int FlashLastShade { get; set; }

    /// <summary>The colours everything whitens through, in turn.</summary>
    public List<string> Whiteout { get; set; } = [];

    /// <summary>The step of the whiteout it rests at.</summary>
    public int WhiteoutResting { get; set; }

    /// <summary>The last step of the whiteout.</summary>
    public int WhiteoutLast { get; set; }

    /// <summary>The wait before the final fade.</summary>
    public int FinalFadeWait { get; set; }
}
