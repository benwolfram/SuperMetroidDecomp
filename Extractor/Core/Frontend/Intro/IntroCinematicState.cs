using System.Collections.Immutable;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rendering;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.ColourEffects;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// The opening cinematic state, beginning with “The last Metroid is in captivity”.
/// </summary>
/// <remarks>
/// Construction runs the complete graphics setup. The visible state machine
/// continues through the first narration card, the complete first illustrated/typewriter
/// page, and the colour transition into the Mother Brain gameplay flashback.
/// </remarks>
public sealed partial class IntroCinematicState : IFrontendScreen
{
    /// <summary>
    /// The room picture's vertical scroll in both gameplay flashbacks, in pixels: the screen shows the picture from this
    /// row down. Their actors' places are on the screen and do not move with the picture.
    /// </summary>
    internal const int GameplayFlashbackVerticalScroll = 8;
}
