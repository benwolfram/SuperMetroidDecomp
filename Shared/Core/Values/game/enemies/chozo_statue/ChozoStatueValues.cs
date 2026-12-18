namespace Rebirth.Values;

/// <summary>What the data file of a chozo statue gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ChozoStatueValues : EnemyValues
{
    /// <summary>The terrain patch that clears its hand as it wakes; empty for none.</summary>
    public string HandPatch { get; set; } = "";

    /// <summary>
    /// The terrain patch that opens its way as it wakes; it is taken back when it sets Samus down. Empty for none.
    /// </summary>
    public string WayPatch { get; set; } = "";

    /// <summary>
    /// The terrain patch that shuts its way as its room is set up, where the room's layout leaves it part open. Empty
    /// for none.
    /// </summary>
    public string ShutPatch { get; set; } = "";

    /// <summary>
    /// The terrain patches of what its feet break through, one for each block that can be: this name, "_", the block's
    /// column, "_" and its row. A foot that comes down in a block with no such patch breaks nothing. Empty for none.
    /// </summary>
    public string PlugPatches { get; set; } = "";

    /// <summary>How far below its middle its feet come down, in pixels.</summary>
    public int FootstepDepth { get; set; } = 28;

    /// <summary>The effect of a foot breaking through, by the data file of its timeline.</summary>
    public string FootstepEffect { get; set; } = "";

    /// <summary>The effect of a plug breaking up where it was, by the data file of its timeline.</summary>
    public string PlugCrumble { get; set; } = "";

    /// <summary>How many updates after it is told to that the liquid starts to go down.</summary>
    public int LoweringDelay { get; set; } = 32;
    /// <summary>Where the item in its hand is plugged, from its place; none for a statue with no plug.</summary>
    public Point? HandPlug { get; set; }

    /// <summary>The box its footsteps throw dust about in; none for a statue that does not walk.</summary>
    public ChozoFootstepScatterData? FootstepScatter { get; set; }
}
