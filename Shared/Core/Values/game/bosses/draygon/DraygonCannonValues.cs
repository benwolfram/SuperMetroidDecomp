namespace Rebirth.Values;

/// <summary>What the data file of a draygon cannon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonCannonValues : EnemyValues
{
    /// <summary>
    /// How much energy it drains each update from Samus while her grapple beam holds it, in hundredths.
    /// </summary>
    public int GrappleDrain { get; set; } = 100;
    /// <summary>Where its pictures lie from its place facing each way.</summary>
    public DraygonCannonOffsetsData PictureOffsets { get; set; } = new();
}
