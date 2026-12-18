using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Drawing;

namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>The Baby Metroid Ceres Ridley carries: its fall, its animation and its picture.</summary>
internal sealed partial class CeresRidleyBabyScene
{
    /// <summary>The animation the Baby starts while it moves, where it reacts to its motion (#2167).</summary>
    internal const CeresBabySegment MovingAnimation = CeresBabySegment.ExpressiveLoop;

    /// <summary>The animation the Baby starts when it rests silently instead of crying (#2167).</summary>
    internal const CeresBabySegment SilentAnimation = CeresBabySegment.IdleSquish;
}
