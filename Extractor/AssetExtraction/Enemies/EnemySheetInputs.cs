using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Samus;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The extracted stock artwork the enemy sheets compose from (#1392), loaded once for all of them. It resolves the
/// artwork an encounter uploads over the characters after its room loads, as the game's extracted artwork does.
/// </summary>
/// <param name="Enemies">The enemies' tiles, palettes, compositions and extended frames.</param>
/// <param name="Bosses">The bosses' artwork, which their encounters upload.</param>
/// <param name="Areas">The areas' artwork, which their encounters upload.</param>
/// <param name="StandardObjects">The standard OBJ characters a room load uploads first.</param>
/// <param name="Palettes">The starting and common sprite colours a room load copies.</param>
/// <param name="EscapeTimer">The escape timer's characters, which escapes upload.</param>
/// <param name="SetMembers">
/// The members each graphics set loads, by set (#1527), which the set's sheets compose from: the retail catalogue for an
/// extraction's sets.
/// </param>
internal sealed partial record EnemySheetInputs(EnemyTileSourceArtwork Enemies, BossSourceArtwork Bosses, AreaSourceArtwork Areas,
    ReadOnlyMemory<byte> StandardObjects, GameplayBasePalette Palettes, EscapeTimerCharacters EscapeTimer,
    IReadOnlyDictionary<RoomEnemyGraphicsSetDefinition, RoomEnemyGraphicsSetMembers> SetMembers)
    : IEncounterArtwork
{
    /// <summary>The stock artwork, from the cartridge's decoded parts.</summary>
    internal static EnemySheetInputs Load(DecodedCartridge cartridge)
    {
        Ensure.NotNull(cartridge);
        DecodedEnemyArtwork installed = cartridge.EnemyArtwork;
        return new(
            installed.Enemies,
            installed.Bosses,
            installed.Areas,
            cartridge.StandardObjects.Characters,
            cartridge.GameplayBasePalettes,
            cartridge.Maps.EscapeTimerTiles,
            RoomEnemyGraphicsSetLists.Members)
        {
            BeamPalettes = cartridge.Projectiles.BeamPalettes,
            Maps = cartridge.Maps,
        };
    }

    /// <summary>The beam colours, which a frozen enemy's shade is coloured from (#1512).</summary>
    internal required BeamPaletteSet BeamPalettes { get; init; }

    /// <summary>
    /// The extracted map presentation, which holds the colours the Ceres Ridley and Mother Brain encounters load over
    /// their sprites (#1512).
    /// </summary>
    internal required DecodedAreaMapPresentation Maps { get; init; }

    /// <inheritdoc/>
    EnemyTileSourceArtwork ISpriteCharacterArtwork.EnemyTiles => Enemies;

    /// <inheritdoc/>
    BossSourceArtwork IBossSpriteCharacterArtwork.BossTiles => Bosses;

    /// <inheritdoc/>
    AreaSourceArtwork IAreaSpriteCharacterArtwork.AreaTiles => Areas;

    /// <inheritdoc/>
    RoomFxBlockAnimationAtlas IAnimatedTileArtwork.AnimatedTiles => Maps.BlockAnimationAtlas;

    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">No catalogued upload names the asset.</exception>
    ReadOnlyMemory<byte> IArtworkContent.Resolve(ArtworkId asset) =>
        EscapeTimerTilePages.TryPageOf(asset, out EscapeTimerTilePage page) ? EscapeTimerTilePageTransfers.Resolve(EscapeTimer, page)
            : Enemies.GunshipLiftoff.Resolve(asset);
}
