namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// Where both Ridleys breathe their fireballs from, how far the afterburn of one spreads (#2232), and how fast and within
/// which arcs they aim them (#2335).
/// </summary>
internal static partial class RidleyFireballDefinitions
{
    /// <summary>The fireball's speed: five pixels per update.</summary>
    internal static readonly SignedEightEight FireballSpeed = SignedEightEight.FromPixels(5);
}
