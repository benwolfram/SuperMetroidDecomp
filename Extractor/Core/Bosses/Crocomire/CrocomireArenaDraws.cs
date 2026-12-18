using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>
/// Crocomire's bridge and invisible-wall block draws (#2034): the block shape each draws, from
/// <see cref="CrocomireArenaObjectDrawDefinitions"/>, and the extracted picture (#1557) each shows. Each arena mutation is
/// its own draw (#2557): the mutation names the shape it draws, so no second identity maps one to the other.
/// </summary>
internal static partial class CrocomireArenaDraws
{
    /// <summary>The arena's five frames, pictured by the extracted Crocomire arena frames.</summary>
    internal static RoomObjectDrawFamily<CrocomireArenaMutation> Family { get; } =
        new RoomObjectDrawFamily<CrocomireArenaMutation>("Crocomire arena",
            frame => RoomObjectDrawFamily<CrocomireArenaMutation>.Defined(CrocomireArenaObjectDrawDefinitions.Shapes, frame));
}
