namespace Rebirth.Values;

/// <summary>What the data file of a wall pirate gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WallPirateValues : SpacePirateValues
{
    /// <summary>How near Samus's height must be to its own, in pixels, for it to attack.</summary>
    public int DetectionBand { get; set; } = 32;

    /// <summary>How far above its middle its laser leaves from, in pixels.</summary>
    public int MuzzleAbove { get; set; } = 16;

    /// <summary>How far in front of its middle its laser leaves from, in pixels.</summary>
    public int MuzzleAhead { get; set; } = 24;

    /// <summary>How many angle steps its fast leap turns each update.</summary>
    public int FastJumpTurn { get; set; } = 4;

    /// <summary>How many angle steps its slow leap turns each update.</summary>
    public int SlowJumpTurn { get; set; } = 2;

    /// <summary>How many angle steps short of the far wall its slow leap ends.</summary>
    public int SlowJumpShortBy { get; set; } = 2;

    /// <summary>The width of a block, in pixels; it hangs half a block out from the wall.</summary>
    public int BlockSize { get; set; } = 16;
}
