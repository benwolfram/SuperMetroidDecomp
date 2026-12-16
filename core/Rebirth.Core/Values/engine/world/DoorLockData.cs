namespace Rebirth.Values;

/// <summary>
/// What stands at a locked door: the cap that closes behind whoever comes in by it, and what lets it go.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DoorLockData
{
    /// <summary>
    /// The data file of the cap, in place of the scene's: a grey door's, which looks held shut while it is.
    /// </summary>
    public string Cap { get; set; } = "";

    /// <summary>The fact that, once recorded, no longer holds it shut: it opens to a hit as its data says.</summary>
    public string HeldShutUntil { get; set; } = "";

    /// <summary>
    /// What its opening is remembered by: once opened, it is set up afterwards as a plain door any hit opens. Empty for
    /// one shut again, and held by its fact, on each visit.
    /// </summary>
    public string RememberedAs { get; set; } = "";
}
