namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>
/// Where his skeleton flows, waits, breaks through the spike wall and falls apart, and what it leaves (#2182).
/// </summary>
internal static partial class CrocomireSkeletonDefinitions
{
    /// <summary>How far left Samus must come, exclusive, before the hidden wall starts to rumble.</summary>
    internal const int WallApproachX = 640;

    /// <summary>
    /// The updates the wall shows its spikes after its rumble: his skeleton bares behind it on each but the last, on which it
    /// breaks through.
    /// </summary>
    internal const int SpikedWallUpdates = 129;

    /// <summary>The updates his broken-out skeleton slides after it breaks through: it starts falling on the last.</summary>
    internal const int FallDelay = 80;

    /// <summary>The drops his dead skeleton scatters.</summary>
    internal const int DropCount = 16;

    /// <summary>Where the spike wall's top piece stands as the wall breaks.</summary>
    internal static readonly Position16<RoomPixels> SpikeWallTop = new(528, 56);
}
