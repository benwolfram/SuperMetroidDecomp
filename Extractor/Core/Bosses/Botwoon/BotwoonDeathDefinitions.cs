using SuperMetroid.Core.Enemies;

namespace SuperMetroid.Core.Bosses.Botwoon;

/// <summary>
/// Botwoon's death: how long he waits before he falls and how fast he falls, how long his wall bursts, how many drops it
/// leaves, and where his drops fall and where and how often his wall explosions burst.
/// </summary>
internal static partial class BotwoonDeathDefinitions
{
    /// <summary>
    /// The updates Botwoon waits once his tail has finished entering the wall after the fatal hit, the update it does so
    /// included; his head starts falling on the update after.
    /// </summary>
    internal const int PreFallWaitUpdates = 16;

    /// <summary>The updates the wall's explosions last before Botwoon is removed.</summary>
    internal const int WallExplosionDuration = 192;

    /// <summary>The drops the crumbling wall leaves, each chosen by Botwoon's drop chances.</summary>
    internal const int WallDropCount = 16;

    /// <summary>The left edge of the strip the large wall explosions burst across.</summary>
    internal const int LargeExplosionLeft = 232;
}
