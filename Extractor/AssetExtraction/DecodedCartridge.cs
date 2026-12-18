using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// What the cartridge holds, decoded: each part when first asked for, once, on whichever thread asks first, and kept. The
/// Rebirth game's assets are made from these parts, and what composes their sheets reads the parts themselves: nothing decoded is written out to be read back.
/// The sheets are not parts: they are composed all at once from the parts, before anything is written from them
/// (<see cref="SheetFamilies.ComposedSheetFamilies"/>).
/// </summary>
internal sealed partial class DecodedCartridge
{
    /// <summary>The starting gameplay colours and the common sprite colours.</summary>
    private readonly Lazy<GameplayBasePalette> _gameplayBasePalettes;

    /// <summary>The enemies', bosses' and areas' artwork.</summary>
    private readonly Lazy<Enemies.DecodedEnemyArtwork> _enemyArtwork;

    /// <summary>The standard OBJ page.</summary>
    private readonly Lazy<Rooms.Artwork.RoomCharacterAtlas> _standardObjects;

    /// <summary>The rooms' characters.</summary>
    private readonly Lazy<Rooms.RoomCharacterAtlases> _roomCharacters;

    /// <summary>The rooms' block compositions.</summary>
    private readonly Lazy<Rooms.RoomMetatileCatalog> _roomBlocks;

    /// <summary>The rooms' base palettes.</summary>
    private readonly Lazy<Rooms.RoomStaticPalettes> _roomPalettes;

    /// <summary>The rooms' background tilemaps.</summary>
    private readonly Lazy<Rooms.RoomBackgroundTilemaps> _roomBackgrounds;

    /// <summary>The scrolling-sky pages.</summary>
    private readonly Lazy<Rooms.RoomSkyTilemaps> _roomSkies;

    private readonly Lazy<Frontend.Intro.Artwork.DecodedIntroCinematicArtwork> _intro;

    private readonly Lazy<Frontend.Ending.Artwork.DecodedEndingObjectArtwork> _endingObjects;

    private readonly Lazy<Frontend.Ending.EndingFloorCharacters> _endingFloors;

    private readonly Lazy<Frontend.Map.DecodedAreaMapPresentation> _maps;

    private readonly Lazy<Samus.DecodedProjectileArtwork> _projectiles;

    private readonly Lazy<Samus.SamusBodyDecode> _samusBody;

    private readonly Lazy<SuperMetroid.Core.Rooms.RoomLevelArtworks> _roomLayouts;

    private readonly Lazy<SuperMetroid.Core.Rooms.LevelData.RoomLevelStreams> _roomTerrain;

    private readonly Lazy<Rooms.RoomObjectFramePictures> _roomObjectFrames;

    private readonly Lazy<Rooms.RoomObjectVisualCatalogSet> _roomObjectPictures;


    private readonly Lazy<SuperMetroid.Core.Samus.Abilities.Artwork.XrayRevealBlocks> _xrayReveals;

    private readonly Lazy<Rooms.RoomBlockInventory> _roomBlockInventory;

    /// <summary>Decodes the parts of <paramref name="cartridge"/>, each as it is first asked for.</summary>
    internal DecodedCartridge(CartridgeAddressSpace cartridge)
    {
        Cartridge = Ensure.NotNull(cartridge);
        _gameplayBasePalettes = new(() => GameplayBasePaletteDecoder.Decode(Cartridge));
        _enemyArtwork = new(() => Enemies.EnemyTileArtworkDecoder.Decode(Cartridge));
        _standardObjects = new(() => StandardObjectArtworkDecoder.Decode(Cartridge));
        _roomCharacters = new(() => Rooms.RoomArtworkDecoder.Characters(Cartridge));
        _roomBlocks = new(() => Rooms.RoomArtworkDecoder.Blocks(Cartridge));
        _roomPalettes = new(() => Rooms.RoomArtworkDecoder.Palettes(Cartridge));
        _roomBackgrounds = new(() => Rooms.RoomArtworkDecoder.Backgrounds(Cartridge));
        _roomSkies = new(() => Rooms.RoomArtworkDecoder.Skies(Cartridge));
        _intro = new(() => Frontend.Intro.IntroArtworkDecoder.Decode(Cartridge));
        _endingObjects = new(() => Frontend.Ending.EndingArtworkDecoder.Objects(Cartridge));
        _endingFloors = new(() => Frontend.Ending.EndingArtworkDecoder.Floors(Cartridge));
        _maps = new(() => Frontend.Map.MapPresentationDecoder.Decode(Cartridge));
        _projectiles = new(() => Samus.ProjectileArtworkDecoder.Decode(Cartridge));
        _samusBody = new(() => Samus.SamusBodyArtworkDecoder.Decode(Cartridge));
        _roomLayouts = new(() => Rooms.RoomLevelArtworkExtractor.Decode(Cartridge));
        _roomTerrain = new(() => Rooms.RoomLevelStreamExtractor.Decode(Cartridge));
        _roomObjectFrames = new(() => Rooms.RoomObjectFramePictures.Decode(Cartridge));
        _roomObjectPictures = new(() => Rooms.RoomObjectVisualCatalogSet.Decode(Cartridge, RoomObjectFrames));
        _xrayReveals = new(() => Samus.XrayRevealExtractor.Decode(Cartridge));
        _roomBlockInventory = new(() => Rooms.RoomBlockInventory.Decode(this));
    }

    /// <summary>The cartridge the parts are decoded from; it is read, never written.</summary>
    internal CartridgeAddressSpace Cartridge { get; }

    /// <summary>The starting gameplay colours and the common sprite colours, which pre-colour the sheets that show them.</summary>
    internal GameplayBasePalette GameplayBasePalettes => _gameplayBasePalettes.Value;

    /// <summary>The enemies', bosses' and areas' artwork, which composes their sheets.</summary>
    internal Enemies.DecodedEnemyArtwork EnemyArtwork => _enemyArtwork.Value;

    /// <summary>The standard OBJ page, which the enemies' and Samus's sheets draw shared objects from.</summary>
    internal Rooms.Artwork.RoomCharacterAtlas StandardObjects => _standardObjects.Value;

    /// <summary>The rooms' characters, which the block sheets and backgrounds are composed from.</summary>
    internal Rooms.RoomCharacterAtlases RoomCharacters => _roomCharacters.Value;

    /// <summary>The rooms' block compositions, which the block sheets are composed from.</summary>
    internal Rooms.RoomMetatileCatalog RoomBlocks => _roomBlocks.Value;

    /// <summary>The rooms' base palettes, which colour the block sheets.</summary>
    internal Rooms.RoomStaticPalettes RoomPalettes => _roomPalettes.Value;

    /// <summary>The rooms' background tilemaps, which the backgrounds' pictures are composed from.</summary>
    internal Rooms.RoomBackgroundTilemaps RoomBackgrounds => _roomBackgrounds.Value;

    /// <summary>The scrolling-sky pages, which the sky's pictures are composed from.</summary>
    internal Rooms.RoomSkyTilemaps RoomSkies => _roomSkies.Value;

    internal Frontend.Intro.Artwork.DecodedIntroCinematicArtwork Intro => _intro.Value;

    internal Frontend.Ending.Artwork.DecodedEndingObjectArtwork EndingObjects => _endingObjects.Value;

    internal Frontend.Ending.EndingFloorCharacters EndingFloors => _endingFloors.Value;

    /// <summary>The map and menu presentation, which the screens', menus' and HUD's sheets are composed from.</summary>
    internal Frontend.Map.DecodedAreaMapPresentation Maps => _maps.Value;

    /// <summary>
    /// The projectile presentation, with the beam, trail and grapple characters, the beam colours and the compositions,
    /// which the projectile, grapple, Samus and frozen-enemy sheets are composed and pre-coloured from.
    /// </summary>
    internal Samus.DecodedProjectileArtwork Projectiles => _projectiles.Value;

    /// <summary>
    /// Samus's body with everything linked to it, which her sheets are composed and pre-coloured from and of which the game
    /// binds her frames, placements, death steps and arm cannon.
    /// </summary>
    internal Samus.SamusBodyDecode SamusBody => _samusBody.Value;

    /// <summary>What each retail level's blocks initially show, which the block inventory reads.</summary>
    internal SuperMetroid.Core.Rooms.RoomLevelArtworks RoomLayouts => _roomLayouts.Value;

    /// <summary>Each retail level's typed terrain and where its rooms' door blocks lead.</summary>
    internal SuperMetroid.Core.Rooms.LevelData.RoomLevelStreams RoomTerrain => _roomTerrain.Value;

    /// <summary>The documents of the room objects' pictured frames, each under the directory the assets keep it in.</summary>
    internal Rooms.RoomObjectFramePictures RoomObjectFrames => _roomObjectFrames.Value;

    /// <summary>The room objects' pictured frames, from which the extractor learns the blocks they write (#1636).</summary>
    internal Rooms.RoomObjectVisualCatalogSet RoomObjectPictures => _roomObjectPictures.Value;

    /// <summary>The X-ray presentation: what it reveals and the special rooms' overlays.</summary>
    internal SuperMetroid.Core.Samus.Abilities.Artwork.XrayRevealBlocks XrayReveals => _xrayReveals.Value;

    /// <summary>Every block each tileset's rooms show, which the block sheets are composed for.</summary>
    internal Rooms.RoomBlockInventory RoomBlockInventory => _roomBlockInventory.Value;
}
