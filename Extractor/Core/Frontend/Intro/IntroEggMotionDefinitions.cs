using System.Collections.Immutable;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>How the hatching egg's shell pieces and the Baby's slime drops fly, independent of their pictures.</summary>
internal static partial class IntroEggMotionDefinitions
{
    /// <summary>
    /// Each piece of the shell: where it starts and its horizontal launch speed, which
    /// <see cref="IntroEggMotion.FragmentInitialPosition"/> and <c>IntroEggMotion.FragmentX</c> select.
    /// </summary>
    internal static readonly IdentityTable<IntroEggShellFragment, IntroEggShellPiece> ShellPieces = new(new Dictionary<IntroEggShellFragment, IntroEggShellPiece>
        {
            [IntroEggShellFragment.UpperLeft] = new(new(108, 147), SignedSixteenSixteen.FromPixelFraction(-3, 4)),
            [IntroEggShellFragment.UpperRight] = new(new(115, 147), SignedSixteenSixteen.FromPixelFraction(1, 4)),
            [IntroEggShellFragment.Left] = new(new(105, 152), SignedSixteenSixteen.FromPixelFraction(-1, 2)),
            [IntroEggShellFragment.Centre] = new(new(112, 150), SignedSixteenSixteen.FromPixelFraction(-7, 8)),
            [IntroEggShellFragment.Right] = new(new(118, 153), SignedSixteenSixteen.FromPixelFraction(1, 2)),
            [IntroEggShellFragment.Lower] = new(new(115, 155), SignedSixteenSixteen.FromPixelFraction(1, 8)),
        });

    /// <summary>The definition of <paramref name="fragment"/>.</summary>
    internal static IntroEggShellPiece ShellPiece(IntroEggShellFragment fragment) => ShellPieces[fragment];

    /// <summary>
    /// The updates <c>ShellFall</c> covers. The upper-left and upper-right pieces fly three updates past it before
    /// they land; the extracted <see cref="ShellFragmentFallPastCurve"/> holds those steps (#1500).
    /// </summary>
    internal const int FragmentCurveFrames = 38;

    /// <summary>The screen row a falling shell piece is deleted at once its position reaches it.</summary>
    internal const int FragmentFloorY = 168;
}
