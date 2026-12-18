namespace Rebirth.Values;

/// <summary>
/// Where the cover of Samus's arm cannon lies at one step of a timeline; nowhere when it gives nothing.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ArmCannonPlaceData
{
    /// <summary>How far across it lies.</summary>
    public int? X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int? Y { get; set; }

    /// <summary>The aim it is shown at; it is not shown when not given.</summary>
    public string? Aim { get; set; }

    /// <summary>Whether it is drawn in front of her.</summary>
    public bool? InFront { get; set; }
}
