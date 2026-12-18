using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

/// <summary>
/// What the game reads of the extracted approach to Ceres (#1409, #1616): its backdrop and actor placements. The extracted
/// flight sheets picture the floors, the scenery and the actor compositions in the flight's colours (#1512); the maps, pixels,
/// parts and colours they are composed from are the extractor's, which also names the content's identity (#1463,
/// #1467). Flight motion, artwork load order and the SPACE COLONY letter script are the game's own.
/// </summary>
public sealed partial class CeresFlightArtwork
{
    /// <summary>Retains the selected backdrop and actor resources.</summary>
    /// <param name="backdrop">The colour the Ceres scenes show behind every layer once they load the flight's colours.</param>
    /// <param name="actors">The rear-view actors' placements.</param>
    internal CeresFlightArtwork(RgbColor backdrop, CeresFlightActorPlacements actors)
    {
        Backdrop = backdrop;
        Actors = actors;
    }

    /// <summary>
    /// The solid colour the Ceres flight and the Ceres destruction show behind every layer once they load the flight's
    /// colours (#1512); every picture they draw is pre-coloured in the flight's colours by the extractor.
    /// </summary>
    public RgbColor Backdrop { get; }
    /// <summary>Selected initial screen-pixel positions for the five named rear-view actors; their movement and animation timing are the game's own.</summary>
    public CeresFlightActorPlacements Actors { get; }
}
