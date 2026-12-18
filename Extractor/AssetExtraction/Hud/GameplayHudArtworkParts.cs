using System.Collections.Immutable;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// The extracted HUD's tiles and layout as the extractor decodes them from the editable HUD document (#1466): the tile each
/// element shows and the cells each sits in. The extractor validates them and pictures the HUD's images from them.
/// </summary>
internal sealed partial record GameplayHudArtworkParts
{
    /// <summary>The static row above the three rows the HUD draws, one tile per column.</summary>
    public required ImmutableArray<BackgroundTile> TopRow { get; init; }

    /// <summary>The three rows before anything draws over them, row by row.</summary>
    public required ImmutableArray<BackgroundTile> Template { get; init; }

    /// <summary>The tile that clears a cell.</summary>
    public required BackgroundTile Blank { get; init; }

    /// <summary>The tile of a full energy tank.</summary>
    public required BackgroundTile FilledEnergyTank { get; init; }

    /// <summary>The tile of an empty energy tank.</summary>
    public required BackgroundTile EmptyEnergyTank { get; init; }

    /// <summary>The cell each of the fourteen energy tanks sits in.</summary>
    public required ImmutableArray<Position16<CharacterCells>> EnergyTankCells { get; init; }

    /// <summary>The energy count's tiles for the numerals zero through nine.</summary>
    public required ImmutableArray<BackgroundTile> HealthDigits { get; init; }

    /// <summary>The ammunition counts' tiles for the numerals zero through nine.</summary>
    public required ImmutableArray<BackgroundTile> AmmoDigits { get; init; }

    /// <summary>The cell the energy count's first digit sits in.</summary>
    public required Position16<CharacterCells> HealthAnchor { get; init; }

    /// <summary>The cell the missile count's first digit sits in.</summary>
    public required Position16<CharacterCells> MissileAmmoAnchor { get; init; }

    /// <summary>The cell the Super Missile count's first digit sits in.</summary>
    public required Position16<CharacterCells> SuperMissileAmmoAnchor { get; init; }

    /// <summary>The cell the Power Bomb count's first digit sits in.</summary>
    public required Position16<CharacterCells> PowerBombAmmoAnchor { get; init; }

    /// <summary>The AUTO indicator's six tiles with energy in reserve.</summary>
    public required ImmutableArray<BackgroundTile> AutoReserveFilled { get; init; }

    /// <summary>The AUTO indicator's six tiles with the reserve empty.</summary>
    public required ImmutableArray<BackgroundTile> AutoReserveEmpty { get; init; }

    /// <summary>The cell each of the AUTO indicator's six tiles sits in, left to right and then top to bottom.</summary>
    public required ImmutableArray<Position16<CharacterCells>> AutoReserveCells { get; init; }

    /// <summary>The colour variant the selected item's icon is shown in.</summary>
    public required int SelectedPalette { get; init; }

    /// <summary>The colour variant an item's icon returns to when another is selected.</summary>
    public required int DeselectedPalette { get; init; }

    /// <summary>Each item icon's cells and where they sit.</summary>
    public required ImmutableDictionary<HudIcon, GameplayHudIcon> Icons { get; init; }

    /// <summary>The cell the minimap's upper-left cell sits in.</summary>
    public required Position16<CharacterCells> MinimapAnchor { get; init; }

    /// <summary>The tile the minimap shows for a cell nothing reveals.</summary>
    public required BackgroundTile MinimapHidden { get; init; }

    /// <summary>The colour variant the minimap shows a revealed, unexplored cell in.</summary>
    public required int MinimapUnexploredColourVariant { get; init; }

    /// <summary>The colour variant the minimap shows an explored cell in.</summary>
    public required int MinimapExploredColourVariant { get; init; }

    /// <summary>The colour variant the minimap's Samus marker turns her cell on its visible half-cycle.</summary>
    public required int MinimapLocationColourVariant { get; init; }
}
