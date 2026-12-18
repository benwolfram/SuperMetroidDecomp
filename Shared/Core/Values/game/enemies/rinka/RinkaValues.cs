namespace Rebirth.Values;

/// <summary>What the data file of a rinka gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RinkaValues : EnemyValues
{
    /// <summary>How many updates it hangs before it flies.</summary>
    public int AimUpdates { get; set; } = 27;

    /// <summary>How fast it flies, as a number of pixels an update.</summary>
    public double Speed { get; set; } = 1.125;

    /// <summary>How far past the edge of the view it may go before it is gone, in pixels.</summary>
    public int ViewMargin { get; set; } = 16;

    /// <summary>The effect of a quiet one going out, by the data file of its timeline.</summary>
    public string PuffEffect { get; set; } = "";
}
