namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// The written key of each <see cref="IntroEyeFrame"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class IntroEyeFrameKeys
{
    /// <summary>Each IntroEyeFrame member's written key.</summary>
    internal static WrittenKeys<IntroEyeFrame> Written { get; } = new(new Dictionary<IntroEyeFrame, string>
    {
        [IntroEyeFrame.Open] = "Open",
        [IntroEyeFrame.HalfOpen] = "HalfOpen",
        [IntroEyeFrame.Closed] = "Closed",
        [IntroEyeFrame.Deadpan] = "Deadpan",
    });
}
