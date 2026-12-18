namespace Rebirth.Values;

/// <summary>What the data file of a mama turtle gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MamaTurtleValues : EnemyValues
{
    /// <summary>Half her height once awake, in pixels.</summary>
    public int AwakeHalfHeight { get; set; } = 16;

    /// <summary>How many updates she rises before she starts to drift.</summary>
    public int RiseUpdates { get; set; } = 16;

    /// <summary>The speed across she gains each update while hovering, as a number of pixels.</summary>
    public double HoverQuickening { get; set; } = 0.0625;

    /// <summary>The fastest she drifts, in pixels an update.</summary>
    public int FastestHover { get; set; } = 3;

    /// <summary>The height in the room, in pixels from its top, above which she stops climbing with a rider.</summary>
    public int RiddenPeak { get; set; } = 488;

    /// <summary>How far she climbs each update with a rider, in pixels.</summary>
    public int RiddenClimbSpeed { get; set; } = 7;

    /// <summary>How many updates she hangs at the top of her climb.</summary>
    public int PeakPause { get; set; } = 30;

    /// <summary>The downward speed she gains each update falling, as a number of pixels.</summary>
    public double FallQuickening { get; set; } = 0.125;

    /// <summary>The fastest she falls, in pixels an update.</summary>
    public int FastestFall { get; set; } = 4;

    /// <summary>How hard she shakes the room when she hits a wall.</summary>
    public int WallShakeStrength { get; set; } = 1;

    /// <summary>How many updates the room shakes for.</summary>
    public int WallShakeUpdates { get; set; } = 16;

    /// <summary>The sound of her hitting a wall, by name.</summary>
    public string WallSound { get; set; } = "";
    /// <summary>The heights of her shell to the left of her middle, by the distance from it.</summary>
    public List<int> ShellLeft { get; set; } = [];

    /// <summary>The heights of her shell to the right of her middle, by one less than the distance from it.</summary>
    public List<int> ShellRight { get; set; } = [];
}
