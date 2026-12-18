namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// Moves the hatching egg's shell pieces (<see cref="IntroEggMotionDefinitions"/>): where each starts, how fast it flies
/// sideways, and its vertical speed along <c>IntroEggMotionDefinitions.ShellFall</c> and past it.
/// </summary>
internal static partial class IntroEggMotion
{
    /// <summary>Where <paramref name="fragment"/> appears as the egg hatches.</summary>
    public static Offset16<ScreenPixels> FragmentInitialPosition(IntroEggShellFragment fragment) =>
        IntroEggMotionDefinitions.ShellPiece(fragment).Start;
}
