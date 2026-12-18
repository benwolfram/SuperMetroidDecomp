namespace Rebirth.Values;

/// <summary>One drop of the tubes of Mother Brain's room as she seems to die.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TubeDropData
{
    /// <summary>The effect shown; none when not given.</summary>
    public string? Effect { get; set; }

    /// <summary>The shot it falls as; none when not given.</summary>
    public string? Shot { get; set; }

    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }

    /// <summary>The floor it falls to; none when not given.</summary>
    public int? Floor { get; set; }

    /// <summary>The patch that takes the tube away.</summary>
    public string Patch { get; set; } = "";

    /// <summary>How many updates pass before it.</summary>
    public int Wait { get; set; }

    /// <summary>Whether it is the main drop.</summary>
    public bool? Main { get; set; }

    /// <summary>How many updates it is delayed; none when not given.</summary>
    public int? Delay { get; set; }

    /// <summary>How far it reaches across from its middle; it has no box when not given.</summary>
    public int? HalfWidth { get; set; }

    /// <summary>How far it reaches up and down from its middle.</summary>
    public int? HalfHeight { get; set; }
}
