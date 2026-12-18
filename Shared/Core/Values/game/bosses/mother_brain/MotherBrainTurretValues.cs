namespace Rebirth.Values;

/// <summary>What the data file of a mother brain turret gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainTurretValues : EnemyValues
{
    /// <summary>The least number of updates between one turn and the next; chance may make it up to 255.</summary>
    public int LeastTurnWait { get; set; } = 32;

    /// <summary>The least number of updates between one shot and the next; chance may make it up to 255.</summary>
    public int LeastFireWait { get; set; } = 128;

    /// <summary>The effect it leaves when it is put out, by the data file of its timeline.</summary>
    public string SmokeEffect { get; set; } = "";

    /// <summary>How far right of its place the point lies that must be in view for it to turn and fire.</summary>
    public int ViewAcross { get; set; } = 4;

    /// <summary>How far below its place that point lies.</summary>
    public int ViewDown { get; set; } = 16;

    /// <summary>How far from the view's left edge that point may lie.</summary>
    public int ViewWidth { get; set; } = 264;

    /// <summary>How far from the view's top that point may lie.</summary>
    public int ViewHeight { get; set; } = 256;
    /// <summary>Where its shots leave it for each of the eight ways it can point, from its place.</summary>
    public List<Point> Muzzles { get; set; } = [];
}
