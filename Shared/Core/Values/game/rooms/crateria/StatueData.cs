namespace Rebirth.Values;

/// <summary>
/// A guardian's statue in the hall: its pictures, where they lie, and what it leaves as it is released.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class StatueData
{
    /// <summary>How long each step of its greying lasts.</summary>
    public List<int> GreyingUpdates { get; set; } = [];

    /// <summary>Whether it is drawn in the room, not with the backdrop.</summary>
    public bool InRoom { get; set; }

    /// <summary>Its picture with its eyes bright.</summary>
    public string Bright { get; set; } = "";

    /// <summary>Its picture with its eyes dim.</summary>
    public string Dim { get; set; } = "";

    /// <summary>Its picture with its eyes dark.</summary>
    public string Dark { get; set; } = "";

    /// <summary>Its picture released.</summary>
    public string Released { get; set; } = "";

    /// <summary>Its picture grey.</summary>
    public string Grey { get; set; } = "";

    /// <summary>Where its pictures lie from the statue.</summary>
    public Point Offset { get; set; } = new();

    /// <summary>Where its grey picture lies from the statue.</summary>
    public Point GreyOffset { get; set; } = new();

    /// <summary>The timeline of its eyes' glow.</summary>
    public string EyeGlow { get; set; } = "";

    /// <summary>The timeline of a particle of it.</summary>
    public string Particle { get; set; } = "";

    /// <summary>The timeline of a particle's tail.</summary>
    public string Tail { get; set; } = "";

    /// <summary>The timeline of a particle's splash.</summary>
    public string Splash { get; set; } = "";

    /// <summary>The timeline of its soul.</summary>
    public string Soul { get; set; } = "";
}
