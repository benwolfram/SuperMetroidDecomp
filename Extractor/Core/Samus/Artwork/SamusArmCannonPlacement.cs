using SuperMetroid.Core.Samus.Poses;
using System.Collections.Immutable;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// Where one pose draws the arm cannon's cover (#1463): whether and when the pose draws it, the aim direction whose
/// cover picture it shows, and the cover's displacement from Samus at each animation frame it is drawn at.
/// </summary>
/// <remarks>
/// The extractor decodes each pose's placement once (#1638). The assets hold the displacement of the
/// animation frames the pose shows, which are the frames the cover is drawn at, wherever the extractor's data holds one, each
/// by its named frame of the pose's animation (#2048); an animation frame without one has no extracted placement.
/// </remarks>
public sealed partial class SamusArmCannonPlacement
{
    /// <summary>The displacement of each animation frame with one, by animation frame.</summary>
    private readonly ImmutableDictionary<SamusAnimationFrame, Offset16<RoomPixels>> offsets;

    /// <summary>Creates a pose's placement.</summary>
    /// <param name="drawOrder">Whether the pose draws the cover, and before or after Samus's body.</param>
    /// <param name="firstDirection">The aim direction shown at the animation's first frame, or at every frame when <paramref name="laterDirection"/> is null.</param>
    /// <param name="laterDirection">The aim direction shown at every animation frame after the first, or null when the pose shows one direction throughout.</param>
    /// <param name="offsets">The cover's displacement from Samus at each animation frame with one, by frame of the pose's animation.</param>
    public SamusArmCannonPlacement(SamusArmCannonDrawOrder drawOrder, SamusProjectileDirection firstDirection,
        SamusProjectileDirection? laterDirection, IReadOnlyDictionary<SamusAnimationFrame, Offset16<RoomPixels>> offsets)
    {
        DrawOrder = drawOrder;
        FirstDirection = firstDirection;
        LaterDirection = laterDirection;
        this.offsets = Ensure.NotNull(offsets).ToImmutableDictionary();
    }

    /// <summary>Whether the pose draws the cover, and before or after Samus's body.</summary>
    public SamusArmCannonDrawOrder DrawOrder { get; }

    /// <summary>The aim direction shown at the animation's first frame, or at every frame when <see cref="LaterDirection"/> is null.</summary>
    public SamusProjectileDirection FirstDirection { get; }

    /// <summary>The aim direction shown at every animation frame after the first, or null when the pose shows one direction throughout.</summary>
    public SamusProjectileDirection? LaterDirection { get; }

    /// <summary>The cover's displacement at each animation frame with one, by animation frame.</summary>
    public IReadOnlyDictionary<SamusAnimationFrame, Offset16<RoomPixels>> Offsets => offsets;

    /// <summary>
    /// The aim direction whose cover picture <paramref name="pose"/> shows at <paramref name="animationFrame"/> of its
    /// animation: the later one past the animation's first frame.
    /// </summary>
    internal SamusProjectileDirection Direction(SamusPoseId pose, SamusAnimationFrame animationFrame) =>
        LaterDirection is { } later && animationFrame != SamusAnimationDelays.AnimationForPose(pose).Start ? later : FirstDirection;
}
