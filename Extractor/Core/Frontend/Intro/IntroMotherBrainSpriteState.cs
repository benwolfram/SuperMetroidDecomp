using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// Visible animation core of the intro Mother Brain's cinematic sprite definition.
/// </summary>
/// <remarks>
/// The actor starts at <see cref="IntroMotherBrainDefinitions.MotherBrainOrigin"/> in her own colouring,
/// in front of the scene. Its animation cycles her authored frames. The actor also retains the hit counter,
/// colour flash, and the exploding state and the room picture's shake.
/// </remarks>
internal sealed partial class IntroMotherBrainSpriteState
{
    /// <summary>The drawn shade of the colouring Mother Brain draws in (#1512), which her hurt flash whitens.</summary>
    public static PictureShade Colouring => IntroShades.Drawn(IntroSpriteColouring.MotherBrain);
}
