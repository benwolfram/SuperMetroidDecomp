namespace Rebirth.Values;

/// <summary>What the data file of a power bomb gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PowerBombValues
{
    /// <summary>How many updates the bomb lies there before its blast begins.</summary>
    public int FuseUpdates { get; set; } = 60;

    /// <summary>How far the blast reaches across on each of its updates, in pixels.</summary>
    public int[] BlastReaches { get; set; } = [];

    /// <summary>
    /// How far the blast a crystal flash starts reaches across on each of its updates, in pixels, from the update it
    /// begins.
    /// </summary>
    public int[] FlashBlastReaches { get; set; } = [];

    /// <summary>The blast reaches this many parts up and down…</summary>
    public int HeightParts { get; set; } = 3;

    /// <summary>
    /// …for every this many parts it reaches across: to the nearest pixel for what it hits, rounded down for the
    /// terrain.
    /// </summary>
    public int WidthParts { get; set; } = 4;

    /// <summary>
    /// How many updates after the blast's hit has landed on something that is not an enemy it can land on it again. An
    /// enemy it is the enemy's own wait after the hit that keeps it off.
    /// </summary>
    public int RehitAfter { get; set; } = 48;

    /// <summary>How far across the oval shown on each update of the blast is, in pixels; nought shows none.</summary>
    public int[] BlastOvals { get; set; } = [];

    /// <summary>
    /// The colour the blast adds inside its oval on each of its updates: red, green and blue in one number.
    /// </summary>
    public int[] BlastGlows { get; set; } = [];

    /// <summary>How far across the oval shown on each update of a crystal flash's blast is.</summary>
    public int[] FlashBlastOvals { get; set; } = [];

    /// <summary>The colour a crystal flash's blast adds inside its oval on each of its updates.</summary>
    public int[] FlashBlastGlows { get; set; } = [];
}
