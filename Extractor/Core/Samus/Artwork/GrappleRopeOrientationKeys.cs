namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// The written key of each <see cref="GrappleRopeOrientation"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class GrappleRopeOrientationKeys
{
    /// <summary>Each GrappleRopeOrientation member's written key.</summary>
    internal static WrittenKeys<GrappleRopeOrientation> Written { get; } = new(new Dictionary<GrappleRopeOrientation, string>
    {
        [GrappleRopeOrientation.Horizontal] = "Horizontal",
        [GrappleRopeOrientation.Diagonal] = "Diagonal",
        [GrappleRopeOrientation.Vertical] = "Vertical",
    });
}
