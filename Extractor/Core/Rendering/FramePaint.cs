using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Colours;
using System.Collections.Immutable;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// What a frame paints with at one display publication boundary (#1403, #1464, #1512): the backdrop, a gameplay frame's
/// shading and its whole-frame sprite draws, each naming the shading it shows in. The layers and effects that use them
/// belong to the containing frame, not here.
/// </summary>
/// <remarks>
/// Capture on the simulation owner. Once captured, later simulation writes cannot change it.
/// Sprites are whole-frame draws only; a frontend screen's sprites become draws when it is captured,
/// and are drawn by its scene's sprite layers (#1514).
/// </remarks>
public sealed partial class FramePaint
{
    /// <summary>
    /// The displayed whole-frame sprite draws in emission order, frontmost first, each naming the shading it shows in. A
    /// gameplay frame's draws each sit at their depth among the room's layers (#1514), the emission order deciding only
    /// between draws at one depth.
    /// </summary>
    public ImmutableArray<ImageSpriteDraw> SpriteDraws { get; }
}
