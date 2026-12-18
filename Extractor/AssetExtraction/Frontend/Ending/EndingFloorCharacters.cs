using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// The extracted escape, planet-explosion and reward-icon artwork as the extractor reads it (#1409), which names its
/// content identity from each scene's map and characters and the reward icon's transfer. The extractor pictures the turning
/// floors' sheets from it; the game draws those sheets and never loads this artwork (#1555).
/// </summary>
public sealed partial class EndingFloorCharacters
{
    /// <summary>Zebes zoom-out backdrop used by the side-cloud escape.</summary>
    private readonly EndingFloorSceneCharacters sideCloudEscape;
    /// <summary>Grey-cloud backdrop used by the top-and-bottom-cloud escape.</summary>
    private readonly EndingFloorSceneCharacters topAndBottomCloudEscape;
    /// <summary>Large Zebes backdrop used during the planet explosion.</summary>
    private readonly EndingFloorSceneCharacters planetExplosion;

    /// <summary>Installs the three decoded backdrop pairs and the complete post-credits beam/icon transfer.</summary>
    /// <param name="sideCloudEscape">Zebes zoom-out map and character lanes for the side-cloud escape.</param>
    /// <param name="topAndBottomCloudEscape">Grey-cloud map and character lanes for the top-and-bottom-cloud escape.</param>
    /// <param name="planetExplosion">Large-Zebes map and character lanes for the explosion scene.</param>
    /// <param name="rewardIcon">Interleaved map and characters progressively uploaded during the post-credits reward jump.</param>
    /// <exception cref="ArgumentNullException">Any artwork argument is null.</exception>
    public EndingFloorCharacters(EndingFloorSceneCharacters sideCloudEscape, EndingFloorSceneCharacters topAndBottomCloudEscape,
        EndingFloorSceneCharacters planetExplosion, EndingRewardIconCharacters rewardIcon)
    {
        this.sideCloudEscape = Ensure.NotNull(sideCloudEscape);
        this.topAndBottomCloudEscape = Ensure.NotNull(topAndBottomCloudEscape);
        this.planetExplosion = Ensure.NotNull(planetExplosion);
        RewardIcon = Ensure.NotNull(rewardIcon);
    }

    /// <summary>Gets the map and character lanes for the selected ending backdrop.</summary>
    /// <param name="id">The escape or planet-explosion scene whose artwork is required.</param>
    /// <exception cref="ArgumentOutOfRangeException">The value does not identify one of the three supported scenes.</exception>
    public EndingFloorSceneCharacters this[EndingFloorSceneId id] => id switch
    {
        EndingFloorSceneId.SideCloudEscape => sideCloudEscape,
        EndingFloorSceneId.TopAndBottomCloudEscape => topAndBottomCloudEscape,
        EndingFloorSceneId.PlanetExplosion => planetExplosion,
        _ => throw new ArgumentOutOfRangeException(nameof(id)),
    };

    /// <summary>Interleaved map/character sheet transferred during the reward landing.</summary>
    public EndingRewardIconCharacters RewardIcon { get; }
}
