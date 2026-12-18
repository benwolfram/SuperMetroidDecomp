using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// What the game binds of the arm cannon (#1638): each pose's typed placement, its drawing order, the aim directions whose
/// cover pictures it shows and the cover's displacement at every animation frame the pose shows. The extracted
/// <c>samus-arm-cannon.json</c> holds only this; the drawing descriptors the extractor decoded the placements from, the cover
/// appearances and the tile selections are cartridge data (<see cref="SamusArmCannonSourceArtwork"/>).
/// </summary>
public sealed partial class SamusArmCannonLayout
{
    /// <summary>Each pose's placement.</summary>
    internal readonly Dictionary<SamusPoseId, SamusArmCannonPlacement> placements;

    /// <summary>Holds a placement for every pose with a record.</summary>
    /// <exception cref="InvalidDataException">The placements do not cover exactly the poses with records.</exception>
    internal SamusArmCannonLayout(IReadOnlyDictionary<SamusPoseId, SamusArmCannonPlacement> placements)
    {
        Ensure.NotNull(placements);
        if (!SamusPoseNumbers.CoversRecordedPoses(placements))
            throw new InvalidDataException("Arm-cannon placements must cover exactly the poses with records.");
        this.placements = placements.ToDictionary();
        Gameplay = new SamusArmCannonArtwork(this.placements);
    }

    /// <summary>Where each pose draws the cover, which is what the game reads of the arm cannon.</summary>
    public SamusArmCannonArtwork Gameplay { get; }
}
