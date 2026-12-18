namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// Where the Torizos' projectiles are placed and moved, in room pixels (#1945). A placement relative to Torizo is the
/// right-facing one; a left-facing Torizo places it mirrored.
/// </summary>
internal static partial class TorizoProjectilePlacementDefinitions
{
    /// <summary>How far landing dust rises at each of its rising cues.</summary>
    internal static readonly Offset16<RoomPixels> DustRise = new(0, -4);
}
