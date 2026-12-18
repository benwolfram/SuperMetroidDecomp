namespace Rebirth.Values;

/// <summary>The plants that eat Samus: the floor's and the ceiling's, and what their chewing does to her.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusEatersData
{
    /// <summary>The plants of the floor.</summary>
    public PlantKindData Floor { get; set; } = new();

    /// <summary>The plants of the ceiling.</summary>
    public PlantKindData Ceiling { get; set; } = new();

    /// <summary>How long a plant stays shut after it lets her go.</summary>
    public int ReleaseUpdates { get; set; }

    /// <summary>The damage a bite does, in hundredths.</summary>
    public int DamageHundredths { get; set; }

    /// <summary>The sound of chewing.</summary>
    public string ChewSound { get; set; } = "";

    /// <summary>How long she cannot be hurt while held.</summary>
    public int HeldInvincibleUpdates { get; set; }

    /// <summary>How long she cannot be hurt once let go.</summary>
    public int ReleasedInvincibleUpdates { get; set; }
}
