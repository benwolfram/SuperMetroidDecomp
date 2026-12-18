namespace Rebirth.Values;

/// <summary>A thing seen out of the gunship's rear on the flight to Ceres.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RearViewData
{
    /// <summary>Its name, which is that of its timeline and its place.</summary>
    public string Name { get; set; } = "";

    /// <summary>How far it drifts each update.</summary>
    public Pixels Drift { get; set; }

    /// <summary>Whether it loops around as it drifts.</summary>
    public bool Loops { get; set; }

    /// <summary>Whether the navigation lights show on it.</summary>
    public bool Lit { get; set; }
}
