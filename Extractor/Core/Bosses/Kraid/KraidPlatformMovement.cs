namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>Movement data used by Kraid's belly-platform firing.</summary>
internal static partial class KraidPlatformMovement
{
    /// <summary>
    /// The lint's horizontal displacement each firing update, three and a half pixels leftward, which also carries Samus
    /// while she rides it.
    /// </summary>
    public static SignedSixteenSixteen FiringDisplacement { get; } = SignedSixteenSixteen.FromPixelFraction(-7, 2);
}
