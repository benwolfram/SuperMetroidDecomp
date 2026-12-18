using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>
/// The extracted approach to Ceres (#1409, #1616, #1636): what the game binds of it (<see cref="Flight"/>), read from the
/// extracted documents. Its characters, its Mode 7 floor maps (#1693) and its compositions, whose parts are the original's
/// packed sprite placements (#1638), are cartridge data the assets never hold (<see cref="CeresFlightCharacters"/>);
/// its colours are a palette document only the extractor reads (<see cref="DecodedIntroCinematicArtwork.FlightPalette"/>).
/// </summary>
public partial class CeresFlightSourceArtwork
{
    /// <summary>Retains the selected backdrop and actor placements.</summary>
    /// <param name="backdrop">The colour the Ceres scenes show behind every layer.</param>
    /// <param name="actors">The rear-view actors' placements.</param>
    private protected CeresFlightSourceArtwork(RgbColor backdrop, CeresFlightActorPlacements actors) =>
        Flight = new CeresFlightArtwork(backdrop, actors);

    /// <summary>What the game binds of the approach: its backdrop and the rear-view actors' placements.</summary>
    public CeresFlightArtwork Flight { get; }

    /// <summary>The approach's backdrop and its rear-view actors' placements.</summary>
    internal static CeresFlightSourceArtwork Of(RgbColor backdrop, CeresFlightActorPlacements actors) =>
        new(backdrop, Ensure.NotNull(actors));
}
