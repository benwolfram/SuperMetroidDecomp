using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Samus.Projectiles.MainFlarePicture;
using S = SuperMetroid.Core.Samus.Projectiles.SparkPicture;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// The charge flare's animations (#1624, #1747, #2285, #2396, #2458): each run's pictures with the updates each shows for,
/// and how each component's animation plays its runs, its phases standing in the order its pictures stand. The main flare
/// plays its opening once and then repeats its loop: the opening alternates the ember and the glow
/// <see cref="EmberGlowPlays"/> times and the white ball and the glow as often, and the loop alternates the white ball
/// and the starburst <see cref="StarburstPlays"/> times. Each spark ring draws in from its widest to its narrowest and
/// starts again.
/// </summary>
internal static partial class ChargeFlareAnimationDefinitions
{
    /// <summary>The flare count from which a charging beam's main flare is drawn.</summary>
    internal const int MainFlareShownFrom = 15;

    /// <summary>The flare count from which both spark rings are drawn around the main flare.</summary>
    internal const int SparksShownFrom = 30;

    /// <summary>The updates each picture of the Hyper Beam's flare shows for as it plays the components' pictures backward.</summary>
    internal const int HyperBeamPictureUpdates = 3;

    /// <summary>
    /// The updates the Hyper Beam's flare shows a component's first picture for once its backward count reaches it, before
    /// the count goes back past it: the count is not renewed on that picture, so it runs out on the next update.
    /// </summary>
    internal const int HyperBeamFirstPictureUpdates = 1;

    /// <summary>
    /// The times the main flare's opening plays each of its runs: the ember and the glow, then the white ball and the glow.
    /// </summary>
    internal const int EmberGlowPlays = 4;

    /// <summary>The times one round of the main flare's loop alternates the white ball and the starburst.</summary>
    internal const int StarburstPlays = 7;
}
