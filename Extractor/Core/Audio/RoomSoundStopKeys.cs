namespace SuperMetroid.Core.Audio;

/// <summary>
/// The written key of each <see cref="RoomSoundStop"/> (#2580), written out so renaming a member never changes a name
/// the assets spell it by.
/// </summary>
internal static partial class RoomSoundStopKeys
{
    /// <summary>Each RoomSoundStop member's written key.</summary>
    internal static WrittenKeys<RoomSoundStop> Written { get; } = new(new Dictionary<RoomSoundStop, string>
    {
        [RoomSoundStop.Any] = "Any",
        [RoomSoundStop.SpeedBoosterOrElevator] = "SpeedBoosterOrElevator",
    });
}
