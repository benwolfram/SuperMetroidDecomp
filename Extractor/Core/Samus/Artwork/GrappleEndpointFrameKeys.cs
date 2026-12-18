namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// The written key of each <see cref="GrappleEndpointFrame"/> (#2520), written out so renaming a member never changes
/// a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class GrappleEndpointFrameKeys
{
    /// <summary>Each GrappleEndpointFrame member's written key.</summary>
    internal static WrittenKeys<GrappleEndpointFrame> Written { get; } = new(new Dictionary<GrappleEndpointFrame, string>
    {
        [GrappleEndpointFrame.Point] = "Point",
        [GrappleEndpointFrame.Orb] = "Orb",
        [GrappleEndpointFrame.Ring] = "Ring",
        [GrappleEndpointFrame.SparklingRing] = "SparklingRing",
    });
}
