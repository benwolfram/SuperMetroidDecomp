namespace Rebirth.Values;

/// <summary>What the data file of a draygon cannon shot gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonCannonShotValues
{
    /// <summary>
    /// How wide and how tall the chamber is, from the room's corner, in pixels: a shot outside it is gone.
    /// </summary>
    public int ChamberSize { get; set; } = 512;
}
