namespace Rebirth.Values;

/// <summary>What the data file of an intro egg gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class IntroEggValues : RoomObjectValues
{
    /// <summary>The sound of it hatching, by name.</summary>
    public string HatchSound { get; set; } = "";

    /// <summary>The larva's cry.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>The effect of a drop of slime, by the data file of its timeline.</summary>
    [Rebirth.Json.JsonName("slime")]
    public string SlimeEffect { get; set; } = "";

    /// <summary>The effect of a drop of slime landing.</summary>
    [Rebirth.Json.JsonName("slime_splash")]
    public string SlimeSplashEffect { get; set; } = "";
    /// <summary>The pictures of the pieces of its shell, one for each piece.</summary>
    public List<string> Shell { get; set; } = [];

    /// <summary>Where the pieces of its shell lie from its place.</summary>
    public Point ShellOffset { get; set; } = new();

    /// <summary>How many updates the pieces of its shell take to fly their curve.</summary>
    public int ShellCurveUpdates { get; set; }
}
