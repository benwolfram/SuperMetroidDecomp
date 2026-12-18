using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Samus.Grapple;

/// <summary>How the grapple beam draws: its flare, the connected beam's segments and its endpoint.</summary>
public static partial class SamusGrappleBeamDrawing
{
    /// <summary>
    /// How the rope's pictures mirror at the grapple angle <paramref name="angle"/>: horizontally in the second half of
    /// the turn, and vertically within a quarter turn either side of the angle zero.
    /// </summary>
    internal static SpriteMirror RopeMirror(RotationAngle angle) =>
        (angle >= RotationAngle.HalfTurn ? SpriteMirror.Horizontal : SpriteMirror.None) |
        (angle < RotationAngle.QuarterTurn || angle >= RotationAngle.ThreeQuarterTurn ? SpriteMirror.Vertical : SpriteMirror.None);
}
