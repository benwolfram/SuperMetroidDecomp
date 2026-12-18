namespace Rebirth.Values;

/// <summary>What the data file of a waver gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WaverValues : EnemyValues
{
    /// <summary>How far it flies across each update, as a number of pixels.</summary>
    public double Speed { get; set; } = 1.5;

    /// <summary>The most it rises or falls in one update, in pixels.</summary>
    public int WaveHeight { get; set; } = 4;

    /// <summary>How many angle steps, of 256 to a full wave, the wave advances each update.</summary>
    public int WaveStep { get; set; } = 2;

    /// <summary>The place within each half wave, in angle steps, at which it rolls over.</summary>
    public int SpinsAt { get; set; } = 56;
}
