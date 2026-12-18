using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.AssetExtraction.Areas.Ceres;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>
/// The extracted opening cinematic (#1463, #1616, #1636, #1638): what the game binds of it. Its
/// characters, layouts, Mode 7 maps (#1693) and sprite compositions are cartridge data the assets never hold, and its
/// colours are palette documents only the extractor reads (<see cref="DecodedIntroCinematicArtwork"/>); this read reads none of
/// them and keeps the backdrops the backdrop document names (#1544). The sheets' frames are named from the families' poses
/// (<see cref="CinematicSpritePoses"/>).
/// </summary>
public partial class IntroCinematicSourceArtwork
{
    /// <summary>Validates and retains the selected opening artwork.</summary>
    /// <param name="parts">The opening's extracted scene artwork.</param>
    /// <exception cref="ArgumentNullException">A required presentation is null.</exception>
    public IntroCinematicSourceArtwork(IntroCinematicSceneParts parts)
    {
        Ensure.NotNull(parts);
        Backdrop = parts.Backdrop;
        CeresFlight = Ensure.NotNull(parts.CeresFlight);
        CeresDestruction = Ensure.NotNull(parts.CeresDestruction);
        _ = new IntroCinematicArtwork(Backdrop, CeresFlight.Flight, CeresDestruction);
    }

    /// <summary>The colour the opening shows where nothing is drawn, at full brightness: its first background colour (#1512).</summary>
    internal RgbColor Backdrop { get; }

    /// <summary>The Ceres approach's backdrop and placements.</summary>
    internal CeresFlightSourceArtwork CeresFlight { get; }

    /// <summary>The destruction and Zebes-reveal actors' placements.</summary>
    internal CeresDestructionArtwork CeresDestruction { get; }
}
