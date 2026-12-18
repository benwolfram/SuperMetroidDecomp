namespace Rebirth.Values;

/// <summary>The steps of a wave through a backdrop's colours.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BackdropWaveStepsData
{
    /// <summary>The offsets of its table.</summary>
    public List<int> Offsets { get; set; } = [];

    /// <summary>How many updates each step lasts.</summary>
    public int Updates { get; set; }

    /// <summary>Whether it runs down.</summary>
    public bool Down { get; set; }

    /// <summary>Whether it is shown below the surface.</summary>
    public bool BelowSurface { get; set; }

    /// <summary>Whether it moves down.</summary>
    public bool MovesDown { get; set; }

    /// <summary>The step shown at its start.</summary>
    public int ShownAtStart { get; set; }
}
