namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// Ridley's eye fade (#2247, #2409): his eyes show their shades (<see cref="ShadeCount"/>) in turn from the darkest to his own eye colours,
/// then hold his own eye colours before his body fade begins. The colours are the extractor's.
/// </summary>
internal static partial class RidleyEyeFadeDefinitions
{
    /// <summary>The eye shades the fade shows, from the darkest to his own eye colours.</summary>
    public const int ShadeCount = 16;

    /// <summary>The updates each eye shade shows before the next.</summary>
    public const int ShadeUpdates = 1;

    /// <summary>The updates the fade holds his own eye colours after its last shade.</summary>
    public const int HoldUpdates = 48;
}
