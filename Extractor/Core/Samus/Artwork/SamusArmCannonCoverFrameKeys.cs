namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// The written key of each <see cref="SamusArmCannonCoverFrame"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class SamusArmCannonCoverFrameKeys
{
    /// <summary>Each SamusArmCannonCoverFrame member's written key.</summary>
    internal static WrittenKeys<SamusArmCannonCoverFrame> Written { get; } = new(new Dictionary<SamusArmCannonCoverFrame, string>
    {
        [SamusArmCannonCoverFrame.SlightlyOpen] = "SlightlyOpen",
        [SamusArmCannonCoverFrame.HalfOpen] = "HalfOpen",
        [SamusArmCannonCoverFrame.FullyOpen] = "FullyOpen",
    });
}
