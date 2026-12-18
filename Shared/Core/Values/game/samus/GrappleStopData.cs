namespace Rebirth.Values;

/// <summary>
/// An exact angle at which a swing stopped by Samus's hand on the shortest line leaves her in a pose of its own.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GrappleStopData
{
    /// <summary>The angle, in 65536ths of a turn.</summary>
    public int Angle { get; set; }

    /// <summary>The pose: held crouched ("held") or against a wall ("wall").</summary>
    public string Kind { get; set; } = "";

    /// <summary>The way she faces: "left" or "right".</summary>
    public string Facing { get; set; } = "";

    /// <summary>How far across her place lies from what holds the line.</summary>
    public int X { get; set; }

    /// <summary>How far down her place lies from what holds the line.</summary>
    public int Y { get; set; }
}
