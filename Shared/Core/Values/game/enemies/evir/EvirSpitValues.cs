namespace Rebirth.Values;

/// <summary>What the data file of an evir spit gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EvirSpitValues : EnemyValues
{
    /// <summary>How near across Samus must be to the Evir, in pixels, for it to be thrown.</summary>
    public int ThrowDistance { get; set; } = 128;

    /// <summary>How fast it flies, in pixels an update.</summary>
    public int Speed { get; set; } = 4;

    /// <summary>How far out of view it must fly, in pixels, before it grows back.</summary>
    public int RegrowMargin { get; set; } = 256;

    /// <summary>How far behind the grip it starts growing back, in pixels.</summary>
    public int RegrowDistance { get; set; } = 8;
}
