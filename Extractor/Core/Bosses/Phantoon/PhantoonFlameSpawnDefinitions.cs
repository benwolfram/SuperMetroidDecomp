using SuperMetroid.Core.Enemies;
namespace SuperMetroid.Core.Bosses.Phantoon;

/// <summary>Authored Phantoon flame starts and rain columns.</summary>
public static partial class PhantoonFlameSpawnDefinitions
{
    /// <summary>
    /// The chances of what a shot-down flame drops: mostly missiles or nothing, sometimes energy or a Super Missile, never
    /// a Power Bomb; the same chances his eye's definition lists.
    /// </summary>
    internal static readonly EnemyDropChances ShotFlameDropChances = new(smallEnergy: 20, bigEnergy: 20, missile: 100, nothing: 105, superMissile: 10, powerBomb: 0);

    /// <summary>The rain's <see cref="RainColumns"/> screen-X columns from <see cref="FirstRainX"/>, <see cref="RainSpacing"/> pixels apart.</summary>
    internal static IReadOnlyList<int> RainXs { get; } = [.. Enumerable.Range(0, RainColumns).Select(column => FirstRainX + RainSpacing * column)];

    /// <summary>How many columns the rain falls in.</summary>
    private const int RainColumns = 9;

    /// <summary>The screen X of the rain's leftmost column.</summary>
    private const int FirstRainX = 48;

    /// <summary>How far apart the rain's columns lie, in pixels.</summary>
    private const int RainSpacing = 20;
}
