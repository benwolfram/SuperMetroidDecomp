namespace Rebirth.Values;

/// <summary>What the data file of a shaktool gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ShaktoolValues : EnemyValues
{
    /// <summary>Half the size of a part, in pixels, for being shot, for meeting walls and for cutting.</summary>
    public int PartHalfSize { get; set; } = 6;

    /// <summary>How far round, in angle steps, the chain has curled when it starts to straighten.</summary>
    public int StraightenAt { get; set; } = 240;

    /// <summary>The count its curl starts again from once every part points the same way.</summary>
    public int StraightenRestart { get; set; } = 120;

    /// <summary>How fast every part turns while the chain straightens, in 256ths of an angle step an update.</summary>
    public int StraighteningTurn { get; set; } = 256;

    /// <summary>
    /// After a wall, each part turns each update by its angle short of the chain's new aim divided by this.
    /// </summary>
    public int ConvergenceShares { get; set; } = 64;
    /// <summary>Its parts, in order.</summary>
    public List<ShaktoolPartData> Parts { get; set; } = [];

    /// <summary>Its orbit, at each angle step of a turn.</summary>
    public List<Pixels> Orbit { get; set; } = [];
}
