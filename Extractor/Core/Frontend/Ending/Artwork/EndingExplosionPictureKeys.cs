namespace SuperMetroid.Core.Frontend.Ending.Artwork;

/// <summary>
/// The written key of each <see cref="EndingExplosionPicture"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class EndingExplosionPictureKeys
{
    /// <summary>Each EndingExplosionPicture member's written key.</summary>
    internal static WrittenKeys<EndingExplosionPicture> Written { get; } = new(new Dictionary<EndingExplosionPicture, string>
    {
        [EndingExplosionPicture.WideExplosion] = "WideExplosion",
        [EndingExplosionPicture.ConcentricExplosion] = "ConcentricExplosion",
        [EndingExplosionPicture.Eclipse] = "Eclipse",
        [EndingExplosionPicture.BurstGlow] = "Blank",
    });
}
