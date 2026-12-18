using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rendering;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Frontend.Ending;

/// <summary>
/// The ending owner, from the escape's end through the credits and
/// post-credit result screen.
/// </summary>
/// <remarks>
/// This is deliberately a cinematic state machine rather than a video or an invented
/// slideshow. Backgrounds, pictures, colours, sprite frames, and animation durations
/// preserve the game's behavior; editable text and fonts come from extracted assets. Each named phase is one stage of
/// the ending, and the scene passes from one to the next on the update the game does.
/// </remarks>
internal sealed partial class EndingCreditsState : IFrontendScreen, IEndingActorScene
{
    /// <summary>The animations showing the clear-time digits, indexed by digit.</summary>
    internal static readonly EndingSceneAnimation[] ClearTimeDigitAnimations =
    [
        EndingSceneAnimation.ClearTimeDigit0, EndingSceneAnimation.ClearTimeDigit1, EndingSceneAnimation.ClearTimeDigit2,
        EndingSceneAnimation.ClearTimeDigit3, EndingSceneAnimation.ClearTimeDigit4, EndingSceneAnimation.ClearTimeDigit5,
        EndingSceneAnimation.ClearTimeDigit6, EndingSceneAnimation.ClearTimeDigit7, EndingSceneAnimation.ClearTimeDigit8,
        EndingSceneAnimation.ClearTimeDigit9,
    ];
}
