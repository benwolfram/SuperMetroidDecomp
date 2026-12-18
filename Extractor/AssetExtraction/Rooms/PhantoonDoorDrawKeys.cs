using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Phantoon;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The published artwork name of each Phantoon door frame (<see cref="PhantoonDoorDraw"/>, #1994, #2548): the name the extracted
/// room-object visual file keys its picture by, written out so renaming a member never changes it.
/// </summary>
internal static partial class PhantoonDoorDrawKeys
{
    /// <summary>Each PhantoonDoorDraw member's written key.</summary>
    internal static WrittenKeys<PhantoonDoorDraw> Written { get; } = new(new Dictionary<PhantoonDoorDraw, string>
    {
        [PhantoonDoorDraw.FightDoor] = "fight-door",
        [PhantoonDoorDraw.RestoredDoor] = "restored-door",
    });
}
