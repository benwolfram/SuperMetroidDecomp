namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>Crocomire's fall through his bridge (#2171): where it breaks, how he sinks and rises, and where his sinking body disappears.</summary>
internal static partial class CrocomireBridgeCollapseDefinitions
{
    /// <summary>The body X from which Crocomire's weight breaks the bridge and he falls through it.</summary>
    internal const int CollapseStartX = 1600;

    /// <summary>His body's vertical reach once the bridge has given way under him, through his sinks and rises in the acid.</summary>
    internal const int SinkingReachY = 16;

    /// <summary>The bridge's left edge, where the first stage of his approach onto it begins (#2182).</summary>
    internal const int ApproachStartX = 1536;

    /// <summary>
    /// The stages of his approach onto the bridge, in order, each <c>ApproachStageWidth</c> past the one before from
    /// <see cref="ApproachStartX"/>: the first raises dust at the bridge's edge, the second crumbles its first block and the
    /// third its next two, each raising dust a block further on than the stage before.
    /// </summary>
    internal static IReadOnlyList<CrocomireBridgeApproachStage> ApproachStages { get; } =
    [
        new([], new(1536, DustY)),
        new([CrocomireArenaDefinitions.BridgeFirstBlock], new(1568, DustY)),
        new([CrocomireArenaDefinitions.BridgeFirstBlock + new Offset16<RoomBlocks>(1, 0), CrocomireArenaDefinitions.BridgeFirstBlock + new Offset16<RoomBlocks>(2, 0)],
            new(1584, DustY)),
    ];

    /// <summary>The row the approach's dust and the collapse's raised puffs rise on.</summary>
    internal const int DustY = 176;

    /// <summary>How often the acid's burning sound plays while he sinks and rises, in updates.</summary>
    internal const int AcidSoundInterval = 32;

    /// <summary>The row from which his sinking body has sunk, which ends each sink.</summary>
    internal const int SunkenY = 280;

    /// <summary>The row above which his rising body has risen, exclusive, which ends each rise.</summary>
    internal const int RisenY = 218;

    /// <summary>The updates he rests sunk between a sink and the next rise: he starts to rise on the last.</summary>
    internal const int SubmergedPauseUpdates = 49;

    /// <summary>The height of each row of his melting body above the acid, in pixels.</summary>
    internal const int MeltRowHeight = 16;

    /// <summary>How often the acid smokes about his body, in updates.</summary>
    internal const int AcidSmokeInterval = 6;

    /// <summary>How far below the acid's surface its smoke starts before its rise, in pixels.</summary>
    internal const int AcidSmokeDepth = 16;
}
