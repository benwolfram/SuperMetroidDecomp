namespace SuperMetroid.Core.Audio;

/// <summary>
/// The written key of each <see cref="EnemySoundStop"/> (#2580), written out so renaming a member never changes a name
/// the assets spell it by.
/// </summary>
internal static partial class EnemySoundStopKeys
{
    /// <summary>Each EnemySoundStop member's written key.</summary>
    internal static WrittenKeys<EnemySoundStop> Written { get; } = new(new Dictionary<EnemySoundStop, string>
    {
        [EnemySoundStop.Any] = "Any",
        [EnemySoundStop.Elevatube] = "Elevatube",
    });
}
