using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies;
using SuperMetroid.AssetExtraction.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The extracted enemy artwork as the extractor holds it (#1463, #1583): each enemy's palette and colour cycles,
/// which the sheets and their shades are pre-coloured in (#1512), each enemy's characters, the enemy, extended-frame and
/// enemy-projectile compositions and the gunship's takeoff pages that the sheet composers compose the pre-coloured enemy
/// sheets from, and the identity of the whole selected presentation. The runtime receives none of it: gameplay is given
/// only every extracted frame's display (<see cref="FrameDisplays"/>) and the composed sheets.
/// </summary>
public sealed partial class EnemyTileSourceArtwork
{
    /// <summary>Each enemy's extracted characters, by definition.</summary>
    internal readonly Dictionary<EnemyDefinitionId, RoomCharacterAtlas> sheets;

    /// <summary>Each enemy's extracted palette, by definition.</summary>
    internal readonly Dictionary<EnemyDefinitionId, EnemyPaletteSheet> palettes;

    /// <summary>The characters of the artwork graphics sets load for no enemy (#1686).</summary>
    internal readonly Dictionary<UnplacedEnemyArtwork, RoomCharacterAtlas> unplacedSheets;

    /// <summary>The colours of the artwork graphics sets load for no enemy (#1686).</summary>
    internal readonly Dictionary<UnplacedEnemyArtwork, EnemyPaletteSheet> unplacedPalettes;

    /// <summary>Copies extracted artwork, rejecting a sheet without its palette.</summary>
    internal EnemyTileSourceArtwork(EnemyTileArtworkParts parts)
    {
        RejectUnpaired(parts);
        sheets = new Dictionary<EnemyDefinitionId, RoomCharacterAtlas>(parts.Sheets);
        palettes = new Dictionary<EnemyDefinitionId, EnemyPaletteSheet>(parts.Palettes);
        unplacedSheets = new Dictionary<UnplacedEnemyArtwork, RoomCharacterAtlas>(parts.UnplacedSheets);
        unplacedPalettes = new Dictionary<UnplacedEnemyArtwork, EnemyPaletteSheet>(parts.UnplacedPalettes);
        MagdollitePaletteCycle = parts.MagdollitePaletteCycle;
        WorkRobotPaletteCycle = parts.WorkRobotPaletteCycle;
        ChozoAndTubeColors = parts.ChozoAndTubeColors;
        DachoraColors = parts.DachoraColors;
        AuxiliaryColors = parts.AuxiliaryColors;
        Spritemaps = parts.Spritemaps;
        ExtendedFrames = parts.ExtendedFrames;
        FrameDisplays = EnemyFrameDisplayBindings.Of(Spritemaps, ExtendedFrames).Displays();
        GunshipLiftoff = parts.GunshipLiftoff;
        ProjectileSpritemaps = parts.ProjectileSpritemaps;
    }

    /// <summary>Finds the extracted palette of <paramref name="enemy"/>.</summary>
    internal bool TryGetPalette(EnemyDefinitionId enemy, [NotNullWhen(true)] out EnemyPaletteSheet? palette) =>
        palettes.TryGetValue(enemy, out palette);

    /// <summary>The extracted palette of <paramref name="enemy"/>.</summary>
    /// <exception cref="InvalidDataException">The enemy has no extracted palette.</exception>
    public EnemyPaletteSheet PaletteOf(EnemyDefinitionId enemy) => TryGetPalette(enemy, out EnemyPaletteSheet? palette) ? palette
        : throw new InvalidDataException($"Enemy {enemy} has no installed palette.");

    /// <summary>Four editable Magdollite glow frames.</summary>
    public MagdollitePaletteCycle MagdollitePaletteCycle { get; }

    /// <summary>Six editable Work Robot glow records.</summary>
    public WorkRobotPaletteCycle WorkRobotPaletteCycle { get; }

    /// <summary>Editable Chozo statue and n00b-tube crack colours.</summary>
    public ChozoAndTubeColorCatalog ChozoAndTubeColors { get; }

    /// <summary>Editable Dachora normal, speed and shine colours.</summary>
    public DachoraColorCatalog DachoraColors { get; }

    /// <summary>Editable face-block glow, dead Sidehopper drain and Golden Torizo health colours.</summary>
    public EnemyAuxiliaryColorCatalog AuxiliaryColors { get; }

    /// <summary>Finds the extracted tile sheet of <paramref name="enemy"/>.</summary>
    internal bool TryGetSheet(EnemyDefinitionId enemy, [NotNullWhen(true)] out RoomCharacterAtlas? sheet) =>
        sheets.TryGetValue(enemy, out sheet);

    /// <summary>Extracted visual-only OAM frames.</summary>
    public EnemySpritemapCatalog Spritemaps { get; }

    /// <summary>Extracted extended frame compositions the sheet composer composes the frames' whole pictures from.</summary>
    public EnemyExtendedFrameCatalog ExtendedFrames { get; }

    /// <summary>
    /// Every extracted enemy frame as gameplay draws it, built from both enemy frame documents.
    /// </summary>
    public SuperMetroid.Core.Enemies.Artwork.EnemyFrameDisplays FrameDisplays { get; }

    /// <summary>Five editable gunship takeoff character uploads.</summary>
    public GunshipLiftoffArtworkCatalog GunshipLiftoff { get; }

    /// <summary>Extracted bank-$8D projectile compositions.</summary>
    public EnemyProjectileSpritemapCatalog ProjectileSpritemaps { get; }

    /// <summary>The extracted tiles of <paramref name="enemy"/>, as its room's graphics set shows them (#1406).</summary>
    /// <exception cref="InvalidDataException">The extracted artwork holds no tile set for the enemy.</exception>
    public ReadOnlyMemory<byte> TilesOf(EnemyDefinitionId enemy) =>
        TryGetSheet(enemy, out RoomCharacterAtlas? atlas) ? atlas.Characters
            : throw new InvalidDataException($"Decoded enemy artwork holds no {enemy} tile set.");

    /// <summary>The extracted tiles of <paramref name="artwork"/>, which graphics sets load for no enemy (#1686).</summary>
    /// <exception cref="InvalidDataException">The extracted artwork holds no tile set for it.</exception>
    internal ReadOnlyMemory<byte> UnplacedTilesOf(UnplacedEnemyArtwork artwork) =>
        unplacedSheets.TryGetValue(artwork, out RoomCharacterAtlas? atlas) ? atlas.Characters
            : throw new InvalidDataException($"Decoded enemy artwork holds no {artwork} tile set.");

    /// <summary>The extracted colours of <paramref name="artwork"/>, which graphics sets load for no enemy (#1686).</summary>
    /// <exception cref="InvalidDataException">The extracted artwork holds no palette for it.</exception>
    internal EnemyPaletteSheet UnplacedPaletteOf(UnplacedEnemyArtwork artwork) =>
        unplacedPalettes.TryGetValue(artwork, out EnemyPaletteSheet? palette) ? palette
            : throw new InvalidDataException($"Decoded enemy artwork holds no {artwork} palette.");

    /// <summary>Publishes complete ordinary enemy sheets and palettes.</summary>
    /// <exception cref="InvalidDataException">A retail definition lacks its complete tile sheet or palette.</exception>
    public static EnemyTileSourceArtwork FromParts(EnemyTileArtworkParts parts)
    {
        Ensure.NotNull(parts);
        Ensure.NotNull(parts.Sheets);
        Ensure.NotNull(parts.Palettes);
        var installedSheets = new Dictionary<EnemyDefinitionId, RoomCharacterAtlas>(parts.Sheets);
        var installedPalettes = new Dictionary<EnemyDefinitionId, EnemyPaletteSheet>(parts.Palettes);
        ValidateSheets(installedSheets, installedPalettes);
        return new EnemyTileSourceArtwork(parts with
        {
            Sheets = installedSheets,
            Palettes = installedPalettes,
        });
    }

    /// <summary>Rejects a sheet without its palette.</summary>
    /// <exception cref="InvalidDataException">A sheet has no colour sheet, or the counts differ.</exception>
    private static void RejectUnpaired(EnemyTileArtworkParts parts)
    {
        Ensure.NotNull(parts);
        Ensure.NotNull(parts.Sheets);
        Ensure.NotNull(parts.Palettes);
        if (parts.Sheets.Count != parts.Palettes.Count || parts.Sheets.Keys.Any(definition => !parts.Palettes.ContainsKey(definition)))
            throw new InvalidDataException("Enemy artwork requires one color sheet per tile sheet.");
    }

    /// <summary>Requires a complete, correctly sized tile sheet and palette for every retail definition.</summary>
    private static void ValidateSheets(Dictionary<EnemyDefinitionId, RoomCharacterAtlas> sheets,
        Dictionary<EnemyDefinitionId, EnemyPaletteSheet> palettes)
    {
        Ensure.NotNull(sheets);
        Ensure.NotNull(palettes);
        if (sheets.Count != EnemyTileSourceDefinitions.All.Count ||
            palettes.Count != EnemyTileSourceDefinitions.All.Count)
            throw new InvalidDataException("Decoded enemy artwork must contain every required sheet and palette.");
        foreach (EnemyTileSourceDefinition definition in EnemyTileSourceDefinitions.All)
            if (!sheets.TryGetValue(definition.DefinitionId, out RoomCharacterAtlas? sheet) || sheet is null ||
                sheet.Characters.Length != definition.ByteCount ||
                !palettes.TryGetValue(definition.DefinitionId, out EnemyPaletteSheet? palette) || palette is null)
                throw new InvalidDataException(
                    $"Decoded enemy {definition.DefinitionId} lacks its complete tile sheet or palette.");
    }
}
