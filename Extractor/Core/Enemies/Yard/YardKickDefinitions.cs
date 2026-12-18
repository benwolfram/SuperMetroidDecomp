namespace SuperMetroid.Core.Enemies.Yard;

/// <summary>Yard vertical launch speeds indexed by the player's whole horizontal displacement.</summary>
public static partial class YardKickDefinitions
{
    /// <summary>
    /// How high each whole horizontal speed kicks the shell: three pixels an update upward at rest, rising by a pixel
    /// every third speed, with a fraction of a pixel added toward rest.
    /// </summary>
    internal static readonly SignedSixteenSixteen[] Kicks =
    [
        SignedSixteenSixteen.FromWholePixels(-3),
        SignedSixteenSixteen.FromPixelFraction(-19, 8),
        SignedSixteenSixteen.FromPixelFraction(-11, 4),
        SignedSixteenSixteen.FromWholePixels(-4),
        SignedSixteenSixteen.FromPixelFraction(-27, 8),
        SignedSixteenSixteen.FromPixelFraction(-15, 4),
        SignedSixteenSixteen.FromWholePixels(-5),
        SignedSixteenSixteen.FromPixelFraction(-35, 8),
        SignedSixteenSixteen.FromPixelFraction(-19, 4),
        SignedSixteenSixteen.FromWholePixels(-6),
        SignedSixteenSixteen.FromPixelFraction(-43, 8),
        SignedSixteenSixteen.FromPixelFraction(-23, 4),
        SignedSixteenSixteen.FromWholePixels(-7),
        SignedSixteenSixteen.FromPixelFraction(-51, 8),
        SignedSixteenSixteen.FromPixelFraction(-27, 4),
        SignedSixteenSixteen.FromWholePixels(-8),
    ];
}
