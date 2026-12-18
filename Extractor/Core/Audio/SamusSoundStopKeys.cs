namespace SuperMetroid.Core.Audio;

/// <summary>
/// The written key of each <see cref="SamusSoundStop"/> (#2580), written out so renaming a member never changes a name
/// the assets spell it by.
/// </summary>
internal static partial class SamusSoundStopKeys
{
    /// <summary>Each SamusSoundStop member's written key.</summary>
    internal static WrittenKeys<SamusSoundStop> Written { get; } = new(new Dictionary<SamusSoundStop, string>
    {
        [SamusSoundStop.Any] = "Any",
        [SamusSoundStop.Xray] = "Xray",
        [SamusSoundStop.WaveSpecialAttack] = "WaveSpecialAttack",
        [SamusSoundStop.SpinJump] = "SpinJump",
        [SamusSoundStop.ScrewAttack] = "ScrewAttack",
    });
}
