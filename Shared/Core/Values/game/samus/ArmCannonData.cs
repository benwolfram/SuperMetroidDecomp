namespace Rebirth.Values;

/// <summary>The cover of Samus's arm cannon.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ArmCannonData
{
    /// <summary>How many updates it is held steady.</summary>
    public int SteadyUpdates { get; set; }

    /// <summary>Where its pictures lie.</summary>
    public Point Offset { get; set; } = new();

    /// <summary>The weapons that open it.</summary>
    public List<string> OpenedBy { get; set; } = [];

    /// <summary>Its pictures at each aim, each aim with as many.</summary>
    public Dictionary<string, List<string>> Pictures { get; set; } = [];

    /// <summary>Where it lies at each step of each timeline, by the timeline.</summary>
    public Dictionary<string, List<ArmCannonPlaceData>> Places { get; set; } = [];
}
