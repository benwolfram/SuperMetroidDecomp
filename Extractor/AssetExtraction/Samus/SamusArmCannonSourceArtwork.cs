using System.Collections.Frozen;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The arm cannon as the cartridge holds it (#1463, #1638): its drawing descriptors, cover appearances and cover tile
/// selections. The descriptors decode into each pose's typed placement (<see cref="Gameplay"/>, #1616), and the game binds
/// only the placements the poses show (<see cref="ShownLayout"/>); the appearances are packed sprite attributes only the
/// overlay sheet is composed from, as are its 8×8 cover characters (<see cref="SamusArmCannonCoverCharacters"/>, #1636).
/// </summary>
public sealed partial class SamusArmCannonSourceArtwork
{
    /// <summary>Each aim's cover appearance.</summary>
    private readonly FrozenDictionary<SamusProjectileDirection, SpritePart> appearances;
    /// <summary>Each aim's cover orientation, whose pictures its opening shows.</summary>
    private readonly FrozenDictionary<SamusProjectileDirection, SamusArmCannonCoverOrientation> orientations;

    /// <summary>Holds the complete descriptors, cover appearances and cover orientations.</summary>
    internal SamusArmCannonSourceArtwork(SamusArmCannonDescriptors descriptors,
        IReadOnlyDictionary<SamusProjectileDirection, SpritePart> appearances,
        IReadOnlyDictionary<SamusProjectileDirection, SamusArmCannonCoverOrientation> orientations)
    {
        Descriptors = descriptors;
        this.appearances = appearances.ToFrozenDictionary();
        this.orientations = orientations.ToFrozenDictionary();
    }

    /// <summary>Each pose's drawing descriptor within the drawing window.</summary>
    public SamusArmCannonDescriptors Descriptors { get; }

    /// <summary>Where each pose draws the cover, as its descriptor reads it over the whole drawing window.</summary>
    public SamusArmCannonArtwork Gameplay => Descriptors.Gameplay;

    /// <summary>
    /// The placements the poses show (#1638): each pose's drawing order and directions, and its cover's displacement
    /// at every animation frame the pose shows as <paramref name="shown"/> decided it, where the drawing window holds one.
    /// </summary>
    internal SamusArmCannonLayout ShownLayout(SuperMetroid.Core.Samus.Drawing.SamusShownFrames shown) => Descriptors.ShownLayout(shown);

    /// <summary>Gets the cover's character, palette, depth, and mirroring for aim <paramref name="direction"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="direction"/> is no aim.</exception>
    public SpritePart CoverAppearance(SamusProjectileDirection direction) => appearances.TryGetValue(direction, out SpritePart appearance)
        ? appearance
        : throw new ArgumentOutOfRangeException(nameof(direction), direction, "No cover is drawn for the aim.");

    /// <summary>The cover picture aim <paramref name="direction"/> shows at opening frame <paramref name="frame"/> (#2556).</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="direction"/> is no aim or <paramref name="frame"/> no cover picture.</exception>
    internal SamusArmCannonCoverTile CoverTile(SamusProjectileDirection direction, SamusArmCannonCoverFrame frame) =>
        !SamusArmCannonCoverFrameCodec.InOpeningOrder.Contains(frame)
            ? throw new ArgumentOutOfRangeException(nameof(frame), frame, "The cover shows no such picture.")
            : orientations.TryGetValue(direction, out SamusArmCannonCoverOrientation orientation)
                ? new SamusArmCannonCoverTile(orientation, frame)
                : throw new ArgumentOutOfRangeException(nameof(direction), direction, "No cover is drawn for the aim.");
}
