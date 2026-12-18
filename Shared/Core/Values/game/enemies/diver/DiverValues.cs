namespace Rebirth.Values;

/// <summary>What the data file of a diver gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DiverValues : EnemyValues
{
    /// <summary>How near across Samus must come, in pixels, to set it off.</summary>
    public int Reach { get; set; } = 48;

    /// <summary>How far it dives each update, in pixels.</summary>
    public int DiveSpeed { get; set; } = 6;

    /// <summary>
    /// For a diver that dives faster the further below it Samus is: how many pixels of that distance add one pixel to
    /// its dive speed. Zero for one that always dives at the same speed.
    /// </summary>
    public int DistancePerSpeed { get; set; }

    /// <summary>How far it drifts toward Samus each update of the dive, in pixels.</summary>
    public int Drift { get; set; } = 1;

    /// <summary>How many updates it burrows for before it is gone.</summary>
    public int BurrowUpdates { get; set; } = 21;

    /// <summary>How many updates before the end of its burrowing the debris is thrown up.</summary>
    public int DebrisAt { get; set; } = 8;

    /// <summary>The sound of the dive beginning, by name.</summary>
    public string DiveSound { get; set; } = "";

    /// <summary>The sound of it meeting the ground, by name.</summary>
    public string BurrowSound { get; set; } = "";
    /// <summary>The debris it throws up as it burrows; none when not given.</summary>
    public List<DiverDebrisData>? Debris { get; set; }
}
