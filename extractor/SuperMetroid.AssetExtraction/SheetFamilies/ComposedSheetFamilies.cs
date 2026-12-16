namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// Every family of sheets, composed from the cartridge's decoded parts before anything is written from them. A sheet is the
/// frames of one thing and the list of colours they share, each frame's picture held by itself
/// (<see cref="Artwork.InkedPicture"/>): no sheet has an image.
/// </summary>
/// <remarks>
/// They are composed in one step that comes first, and never on first use: each family's composition runs its
/// pieces on every core, and a loop whose pieces waited on a family being composed held the threads that composition
/// needed, which left it composing on one thread (#4774).
/// </remarks>
/// <param name="Sprites">The sprite sheets.</param>
/// <param name="RoomBlocks">The room block sheets and background images, with what each pictures.</param>
/// <param name="BossBodies">The bosses' body sheets, with the manifest of their frames.</param>
/// <param name="Enemies">The enemy sheets, with the manifest of which rooms draw which.</param>
internal sealed partial record ComposedSheetFamilies(
    IReadOnlyList<Artwork.NamedConvertedSheet> Sprites,
    RoomBlockSheetFamily.ComposedFamily RoomBlocks,
    BossBodySheetFamily.ComposedFamily BossBodies,
    Enemies.EnemySheetComposition Enemies)
{
    /// <summary>
    /// Composes every family of sheets from <paramref name="cartridge"/>'s decoded parts, one family after another: each runs
    /// its pieces on every core, so at once they would be no sooner done, and would hold together what each takes to compose
    /// (#4898).
    /// </summary>
    internal static ComposedSheetFamilies Compose(DecodedCartridge cartridge)
    {
        using IDisposable sharing = Artwork.InkedPicture.Sharing();
        RoomBlockSheetFamily.ComposedFamily roomBlocks = RoomBlockSheetFamily.Compose(cartridge);
        Artwork.NamedConvertedSheet[] sprites = SpriteSheetFamily.Compose(cartridge);
        BossBodySheetFamily.ComposedFamily bossBodies = BossBodySheetFamily.Compose(cartridge);
        Enemies.EnemySheetComposition enemies = EnemySheetFamily.Compose(cartridge);
        return new ComposedSheetFamilies(sprites, roomBlocks, bossBodies, enemies);
    }
}
