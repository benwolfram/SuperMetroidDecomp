namespace Rebirth.Values;

/// <summary>What the data file of an eye door sweat gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EyeDoorSweatValues
{
    /// <summary>How much speed downward it gains each update, in pixels an update.</summary>
    public double Gravity { get; set; }

    /// <summary>The effect it leaves where it comes down onto terrain, by the data file of its timeline.</summary>
    public string SplashEffect { get; set; } = "";
}
