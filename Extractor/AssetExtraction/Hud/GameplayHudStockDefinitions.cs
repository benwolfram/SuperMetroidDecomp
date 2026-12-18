using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// The cartridge's HUD tiles and layout that its HUD routines hold as immediates rather than tables (#1466).
/// </summary>
internal static partial class GameplayHudStockDefinitions
{
    /// <summary>The canonical blank HUD tile used by native icon guards and MANUAL clearing: HUD glyph $0F in colour variant three, in the upper priority tier.</summary>
    internal static BackgroundTile Blank { get; } = new(15, 3, highPriority: true);

    /// <summary>The filled energy-tank tile written by <c>$80:9BCF</c>.</summary>
    internal static BackgroundTile FilledEnergyTank { get; } = new(49, 2, highPriority: true);

    /// <summary>The empty energy-tank tile written by <c>$80:9BCF</c>.</summary>
    internal static BackgroundTile EmptyEnergyTank { get; } = new(48, 5, highPriority: true);

    /// <summary>BG palette selector 4 used by $80:9BD3..9C20 to highlight the newly selected HUD item.</summary>
    internal const int SelectedPalette = 4;

    /// <summary>BG palette selector 5 restored to the previous HUD item by $80:9BD3..9C20; tile number, priority and flips are preserved.</summary>
    internal const int DeselectedPalette = 5;

    /// <summary>$8C: byte offset of the energy digits' anchor in the HUD tilemap.</summary>
    internal const int HealthAnchorByteOffset = 140;

    /// <summary>$94: byte offset of the missile count's anchor in the HUD tilemap.</summary>
    internal const int MissileAnchorByteOffset = 148;

    /// <summary>$9C: byte offset of the super missile count's anchor in the HUD tilemap.</summary>
    internal const int SuperMissileAnchorByteOffset = 156;

    /// <summary>$A2: byte offset of the power bomb count's anchor in the HUD tilemap.</summary>
    internal const int PowerBombAnchorByteOffset = 162;

    /// <summary>The minimap's upper-left cell: <c>$90:A91B</c> writes its five columns from word 26 of each of the three rows.</summary>
    internal static Position16<CharacterCells> MinimapAnchor { get; } = new(26, 0);

    /// <summary>The order the cartridge's icon tables list the item icons in: its icon words and its icon offsets.</summary>
    internal static IReadOnlyList<HudIcon> IconSourceOrder { get; } =
        [HudIcon.Missile, HudIcon.SuperMissile, HudIcon.PowerBomb, HudIcon.Grapple, HudIcon.XRay];

    /// <summary>Each icon's width in cells: the missile has a central shaft.</summary>
    internal static IReadOnlyDictionary<HudIcon, int> IconWidths { get; } = new Dictionary<HudIcon, int>
    {
        [HudIcon.Missile] = 3,
        [HudIcon.SuperMissile] = 2,
        [HudIcon.PowerBomb] = 2,
        [HudIcon.Grapple] = 2,
        [HudIcon.XRay] = 2,
    };
}
