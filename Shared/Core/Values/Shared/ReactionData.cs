namespace Rebirth.Values;

/// <summary>What a hit of some kinds does to what it hits.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReactionData
{
    /// <summary>The kinds of hit the reaction answers.</summary>
    public List<string> Kinds { get; set; } = [];

    /// <summary>How much of the hit's damage is taken; all of it when not given.</summary>
    public ReactionDamage? Damage { get; set; }

    /// <summary>The status the hit puts the target into; none when it puts it into none.</summary>
    public string? Status { get; set; }

    /// <summary>
    /// When the status is put on; always when a status is named and this is not given, never when none is.
    /// </summary>
    public StatusWhen? StatusWhen { get; set; }

    /// <summary>How many updates the status lasts.</summary>
    public int? StatusUpdates { get; set; }

    /// <summary>How many updates the target cannot be hit again after the hit.</summary>
    public int? UnhittableUpdates { get; set; }

    /// <summary>How many updates the target cannot be hit again after the hit puts it into the status.</summary>
    public int? StatusUnhittableUpdates { get; set; }

    /// <summary>Whether the hit passes through the target.</summary>
    public bool? Passes { get; set; }

    /// <summary>Whether the target takes the hit in.</summary>
    public bool? Swallows { get; set; }

    /// <summary>Whether the reaction is to touching the target rather than to a shot.</summary>
    public bool? Touches { get; set; }
}
