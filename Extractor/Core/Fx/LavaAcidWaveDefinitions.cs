using System.Collections.Frozen;
using System.Collections.Immutable;
using static SuperMetroid.Core.DefinitionRun;

namespace SuperMetroid.Core.Fx;

/// <summary>How lava's and acid's heat haze moves and how lava bubbles (#1415).</summary>
public static partial class LavaAcidWaveDefinitions
{
    /// <summary>Frames between the vertical heat-haze wave's steps.</summary>
    public const int VerticalWavePhaseDuration = 4;

    /// <summary>
    /// One period of each heat haze as its first phase shows it, one background displacement in pixels per line (#1468,
    /// #2054, #2367); each later phase draws it one line further down. The horizontal haze sways the lines sideways: a
    /// push one way, then a push the other way. The vertical haze sways them up and down: two identical triangular
    /// half-periods, rising then falling.
    /// </summary>
    public static FrozenDictionary<HeatHazeDirection, ImmutableArray<int>> HazeWaveforms { get; } =
        new Dictionary<HeatHazeDirection, ImmutableArray<int>>
    {
        [HeatHazeDirection.Horizontal] = [0, 0, .. Repeated(1, 4), 0, 0, .. Repeated(-1, 4), .. Repeated(0, 4)],
        [HeatHazeDirection.Vertical] = [0, 1, 1, 0, 0, -1, -1, 0, 0, 1, 1, 0, 0, -1, -1, 0],
    }.ToFrozenDictionary();

    /// <summary>
    /// Where lava's and acid's heat haze starts as their room loads: its first phase, counted as shown for one update, since
    /// the game's first haze step set that phase and started its wait.
    /// </summary>
    internal static WaveCycle HazeStart { get; } = new(Phase: 0, UpdatesShown: 1);
}
