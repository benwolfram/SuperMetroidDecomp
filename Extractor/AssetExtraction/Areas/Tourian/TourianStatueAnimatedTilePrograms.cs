using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Fx;

namespace SuperMetroid.AssetExtraction.Areas.Tourian;

/// <summary>
/// The four Tourian entrance statues' animations, which the extractor walks to picture each statue's frames and the room
/// uploads its unlocking animations paint (#1502), and the animated-tile objects whose headers copy their pictures
/// (<see cref="TourianStatueTileStripDefinitions"/>).
/// </summary>
internal static partial class TourianStatueAnimatedTilePrograms
{
    /// <summary>The four statues' animations in authored header order.</summary>
    internal static IEnumerable<TourianStatueAnimationDefinition> All
    {
        get
        {
            yield return Require(TourianStatue.Phantoon);
            yield return Require(TourianStatue.Ridley);
            yield return Require(TourianStatue.Kraid);
            yield return Require(TourianStatue.Draygon);
        }
    }

    /// <summary>The animated-tile object whose header copies <paramref name="statue"/>'s pictures.</summary>
    /// <exception cref="InvalidDataException"><paramref name="statue"/> is not one statue.</exception>
    internal static BlockAnimation ObjectOf(TourianStatue statue) => RoomFxBlockAnimationPictures.TourianStatueWindow(statue).Object;

    /// <summary>The animation of <paramref name="statue"/>.</summary>
    private static TourianStatueAnimationDefinition Require(TourianStatue statue) => TourianStatueAnimationDefinitions.Statues[statue];
}
