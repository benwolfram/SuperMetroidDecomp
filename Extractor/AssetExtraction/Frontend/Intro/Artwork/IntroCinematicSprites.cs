using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>
/// The opening's and the Ceres destruction scene's sprite compositions (#1638), cartridge data whose parts are the original's
/// packed sprite placements: only the extractor composes the intro, Ceres destruction and Zebes reveal sheets from them, and
/// the assets hold the pictures. The sheets' frames are named from the families' poses (<see cref="CinematicSpritePoses"/>).
/// The Ceres approach's compositions are the flight's import artwork's (<see cref="Areas.Ceres.CeresFlightCharacters.Sprites"/>).
/// </summary>
/// <param name="Caret">The one visible caret composition, without its blink timing or position.</param>
/// <param name="NextPageArrow">The Japanese text's three next-page arrow compositions, without their cadence or position (#1655).</param>
/// <param name="MotherBrain">Three intro Mother Brain compositions, independent of its program.</param>
/// <param name="MotherBrainExplosion">Twelve fourth-hit explosion compositions, independent of actor timing.</param>
/// <param name="Rinka">Three Rinka compositions used by the intro Mother Brain scene.</param>
/// <param name="EggEffect">Eleven SR388 egg-shell and slime compositions.</param>
/// <param name="DiscoveryActor">Nineteen SR388 egg and confused-baby actor compositions.</param>
/// <param name="Scientist">Six delivery/examination baby-Metroid compositions.</param>
/// <param name="CeresDestruction">Station-blast and Zebes-reveal compositions; the approach's are the Ceres flight's.</param>
public sealed partial record IntroCinematicSprites(CinematicSpriteFamilyFrames Caret, CinematicSpriteFamilyFrames NextPageArrow,
    CinematicSpriteFamilyFrames MotherBrain, CinematicSpriteFamilyFrames MotherBrainExplosion,
    CinematicSpriteFamilyFrames Rinka, CinematicSpriteFamilyFrames EggEffect, CinematicSpriteFamilyFrames DiscoveryActor,
    CinematicSpriteFamilyFrames Scientist, CinematicSpriteFamilyFrames CeresDestruction)
{
}
