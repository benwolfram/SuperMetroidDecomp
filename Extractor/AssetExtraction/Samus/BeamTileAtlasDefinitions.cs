using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Native $90:AC8D beam-character upload geometry, separate from projectile mechanics.</summary>
public static partial class BeamTileAtlasDefinitions
{
    /// <summary>Native $90:AC8D upload length, $0100 bytes: eight four-bit planar characters at 32 bytes each.</summary>
    public const int ByteCount = 256;
    /// <summary>The twelve combinations Samus can equip, in the order the cartridge's beam tables list them.</summary>
    public static IReadOnlyList<SamusBeamCombination> Equippable { get; } =
    [
        SamusBeamCombination.Power, SamusBeamCombination.Wave, SamusBeamCombination.Ice, SamusBeamCombination.IceWave,
        SamusBeamCombination.Spazer, SamusBeamCombination.SpazerWave, SamusBeamCombination.SpazerIce,
        SamusBeamCombination.SpazerIceWave, SamusBeamCombination.Plasma, SamusBeamCombination.PlasmaWave,
        SamusBeamCombination.PlasmaIce, SamusBeamCombination.PlasmaIceWave,
    ];

    /// <summary>Every combination with a tile sheet: the twelve Samus can equip, then the bounded Chainsaw and SpaceTime ones.</summary>
    public static IReadOnlyList<SamusBeamCombination> Pictured { get; } =
    [
        .. Equippable,
        SuperMetroid.Core.Samus.Projectiles.ChainsawBeamGraphicsDefinitions.Selection,
        SuperMetroid.Core.Samus.Projectiles.SpacetimeBeamGraphicsDefinitions.Selection,
    ];
}
