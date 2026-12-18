using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>The graphics and physical origins of Mother Brain's glass shards.</summary>
internal static partial class MotherBrainGlassShardDefinitions
{
    /// <summary>
    /// A sparkle's offset from its shard on each axis, 0 through 31 pixels less <see cref="SparkleOffsetCentre"/>.
    /// </summary>
    internal static readonly RandomSampleField SparkleOffset = RandomSampleField.OneOf(32);

    /// <summary>
    /// The pixels taken from a sparkle's <see cref="SparkleOffset"/> on each axis, so it shows from sixteen pixels before
    /// its shard to fifteen past it.
    /// </summary>
    internal const int SparkleOffsetCentre = 16;

    /// <summary>The bottom of the room's top screen, 256 pixels down: a shard that falls to it is removed.</summary>
    internal const int TopScreenBottomY = 256;

    /// <summary>The gravity a falling shard gains each update: an eighth of a pixel an update.</summary>
    internal static readonly SignedEightEight ShardGravity = SignedEightEight.FromPixelFraction(1, 8);

    /// <summary>
    /// The three horizontal emitter positions on the glass: right, half a block right of the glass's origin block;
    /// left, two and a half blocks left; centre, one block left.
    /// </summary>
    internal static readonly IdentityTable<MotherBrainGlassShard, int> EmitterXs = new(new Dictionary<MotherBrainGlassShard, int>
    {
        [MotherBrainGlassShard.Right] = 8,
        [MotherBrainGlassShard.Left] = -40,
        [MotherBrainGlassShard.Centre] = -16,
    });

    /// <summary>Every emitter sits two blocks below the glass's origin block.</summary>
    internal const int EmitterY = 2 * RoomGridConversions.BlockPixels;
}
