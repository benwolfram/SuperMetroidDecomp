using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// Where Lower Norfair Ridley's fight plays in his arena (#2232): where he starts and may fly, the heights his flight,
/// pogo, carry and death turn on, how near his claws must come to grab Samus, the pogo's bounce and his death's drops.
/// The targets that depend on the way he faces are <c>RidleyMovementTargets</c>'.
/// </summary>
internal static partial class NorfairRidleyArenaDefinitions
{
    /// <summary>The top-left corner of the box his movement keeps him in, where it lies from the room's origin.</summary>
    internal static readonly Offset16<RoomPixels> MovementMinimum = new(64, 64);

    /// <summary>The bottom-right corner of the box his movement keeps him in, where it lies from the room's origin.</summary>
    internal static readonly Offset16<RoomPixels> MovementMaximum = new(224, 416);

    /// <summary>The drops his death scatters.</summary>
    internal const int DeathDrops = 16;

    /// <summary>The top-left corner of the stretch of the arena his death's drops scatter over.</summary>
    internal static readonly Position16<RoomPixels> DeathDropCorner = new(64, 320);
}
