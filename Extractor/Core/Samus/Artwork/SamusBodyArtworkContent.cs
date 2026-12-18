using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// What an extracted Samus body holds for the game (#1465, #1517, #1585, #1616): where each pose's extracted animation
/// frames place the body, each pose's art origin, her death steps and the arm cannon's placements.
/// </summary>
public sealed partial record SamusBodyArtworkContent
{
    /// <summary>
    /// The extracted animation frames of each pose with a record, by frame of the pose's animation: how many pixels above
    /// Samus's drawn point each frame's body origin sits, negative below it. A frame without an entry is not extracted.
    /// </summary>
    public required IReadOnlyDictionary<SamusPoseId, IReadOnlyDictionary<SamusAnimationFrame, int>> OriginRises { get; init; }

    /// <summary>
    /// Each pose's art origin: how many pixels above Samus's center the arm cannon, the Grapple beam, the charge flare and
    /// the speed-booster echoes are drawn, for the same poses as <see cref="OriginRises"/>.
    /// </summary>
    public required IReadOnlyDictionary<SamusPoseId, int> ArtOrigins { get; init; }

    /// <summary>The order her death sequence steps through and the room's whiteout colours (#1512).</summary>
    public required SamusDeathSteps DeathSteps { get; init; }

    /// <summary>Where each pose places the arm-cannon cover.</summary>
    public required SamusArmCannonArtwork ArmCannon { get; init; }
}
