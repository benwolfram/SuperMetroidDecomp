namespace Rebirth.Values;

/// <summary>What the data file of a mother brain drool gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainDroolValues
{
    /// <summary>How far down the room the floor it splashes on is.</summary>
    public int Floor { get; set; } = 215;

    /// <summary>How far it drops as it lets go, in pixels.</summary>
    public int ReleaseDrop { get; set; } = 12;

    /// <summary>How far above where it lands its splash is shown, in pixels.</summary>
    public int SplashRise { get; set; } = 4;

    /// <summary>The timeline of its splash, by its data file.</summary>
    public string SplashTimeline { get; set; } = "";
}
