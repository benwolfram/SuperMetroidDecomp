namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>
/// The written key of each <see cref="GrappleRopePicture"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class GrappleRopePictureKeys
{
    /// <summary>Each GrappleRopePicture member's written key.</summary>
    internal static WrittenKeys<GrappleRopePicture> Written { get; } = new(new Dictionary<GrappleRopePicture, string>
    {
        [GrappleRopePicture.Start] = "Start",
        [GrappleRopePicture.Quarter] = "Quarter",
        [GrappleRopePicture.Half] = "Half",
        [GrappleRopePicture.ThreeQuarters] = "ThreeQuarters",
    });
}
