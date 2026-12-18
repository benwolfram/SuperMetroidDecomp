using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// What the game reads of Samus's extracted body (#1616): where each extracted pose frame places the body, each pose's
/// art origin, the order her death sequence steps through and where each pose places the arm cannon's cover.
/// </summary>
/// <remarks>
/// These records affect presentation only. Pose transitions, animation delays, collision,
/// and projectile timing are the simulation's. The extractor composes, once, the whole picture each pose shows
/// at every picture frame the body sheet covers (#1585) and bakes where each extracted frame places the body (#1517);
/// the body draws its picture by pose and picture frame from the pre-coloured sheet. The tables, compositions,
/// source artwork and appearances the extractor composed the sheets from stay in the extractor.
/// </remarks>
public sealed partial class SamusBodyArtwork
{
    /// <summary>Each pose's art origin, independent of physical collision offsets.</summary>
    private readonly Dictionary<SamusPoseId, int> artOrigins;
    /// <summary>
    /// Where each pose's extracted animation frames place the body, by frame of the pose's animation: the catalog's own
    /// maps, whatever kind of map the extractor kept them in (#2656), as a debugger state names what the game holds of the
    /// extracted content by the kinds of collection it declares.
    /// </summary>
    private readonly Dictionary<SamusPoseId, Dictionary<SamusAnimationFrame, int>> originRises;

    /// <summary>The order her death sequence steps through and the room's whiteout colours (#1512).</summary>
    public SamusDeathSteps DeathSteps { get; }

    /// <summary>Where each pose places the independent arm-cannon cover.</summary>
    public SamusArmCannonArtwork ArmCannon { get; }

    /// <summary>Validates a complete Samus body-art catalog.</summary>
    /// <param name="content">Where each pose's frames place the body, each pose's art origin and the catalogs it binds.</param>
    /// <remarks>The extractor supplies every pose the game draws; which poses those are is its knowledge.</remarks>
    /// <exception cref="InvalidDataException">
    /// A pose has no frame list, or the art origins do not cover exactly the poses with frames. An art origin is any number
    /// of pixels above or below Samus's center (#1627).
    /// </exception>
    internal SamusBodyArtwork(SamusBodyArtworkContent content)
    {
        Ensure.NotNull(content);
        Ensure.NotNull(content.OriginRises);
        Ensure.NotNull(content.ArtOrigins);
        Ensure.NotNull(content.DeathSteps);
        Ensure.NotNull(content.ArmCannon);
        if (content.OriginRises.Values.Any(frames => frames is null))
            throw new InvalidDataException("Samus body placements name a pose without a frame list.");
        if (content.ArtOrigins.Count != content.OriginRises.Count ||
            content.OriginRises.Keys.Any(pose => !content.ArtOrigins.ContainsKey(pose)))
            throw new InvalidDataException("Samus art origins do not cover exactly the poses with body frames.");
        this.artOrigins = content.ArtOrigins.ToDictionary();
        this.originRises = content.OriginRises.ToDictionary(pose => pose.Key, pose => pose.Value.ToDictionary());
        DeathSteps = content.DeathSteps;
        ArmCannon = content.ArmCannon;
    }

    /// <summary>Signed pose art origin; changing it never changes where her shots start.</summary>
    /// <exception cref="InvalidDataException">The pose has no art origin.</exception>
    public int ArtOrigin(SamusPoseId pose) =>
        artOrigins.TryGetValue(pose, out int origin)
            ? origin
            : throw new InvalidDataException($"Pose {pose} has no art origin.");

    /// <summary>
    /// How many pixels above Samus's drawn point the body's origin sits when <paramref name="pose"/> shows
    /// <paramref name="animationFrame"/>, negative below it: the placement the extractor baked into that extracted frame (#1517).
    /// </summary>
    /// <exception cref="InvalidDataException">The pose has no record, or the frame is not extracted.</exception>
    public int OriginRise(SamusPoseId pose, SamusAnimationFrame animationFrame) =>
        TryOriginRise(pose, animationFrame, out int rise)
            ? rise
            : throw new InvalidDataException($"Samus pose {pose} animation frame {animationFrame} is not an installed body frame.");

    /// <summary>
    /// Where <paramref name="pose"/>'s <paramref name="animationFrame"/> places the body, when the pose has a record and the
    /// frame is extracted; false for any other pair, which <see cref="OriginRise"/> rejects.
    /// </summary>
    /// <remarks>The assets hold each pose's frames by the named frame of the pose's animation (#2048).</remarks>
    internal bool TryOriginRise(SamusPoseId pose, SamusAnimationFrame animationFrame, out int rise)
    {
        rise = 0;
        return originRises.TryGetValue(pose, out Dictionary<SamusAnimationFrame, int>? frames) &&
            frames.TryGetValue(animationFrame, out rise);
    }
}
