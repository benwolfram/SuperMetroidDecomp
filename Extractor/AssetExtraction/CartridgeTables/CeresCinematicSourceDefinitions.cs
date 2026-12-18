using SuperMetroid.Core.Frontend.CeresCinematics;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.CartridgeTables;

/// <summary>
/// Where the cartridge keeps the opening flight's and the Ceres destruction's artwork and actor placements (#1416): the
/// extractor's private knowledge of the cartridge, decoded once into the extracted Ceres cinematic documents.
/// </summary>
internal static partial class CeresCinematicSourceDefinitions
{
    /// <summary>$8C:E5E9, the flight's 256-colour palette.</summary>
    internal const int FlightPalette = 0x8ce5e9;

    /// <summary>$95:A82F, the flight's compressed floor characters.</summary>
    internal const int FlightFloorCharacters = 0x95a82f;

    /// <summary>$96:FE69, the compressed Ceres maps: the flight's front and rear views, then the destruction's.</summary>
    internal const int CeresTilemaps = 0x96fe69;

    /// <summary>$96:D10A, the flight's compressed ship, asteroid and colony sprite characters.</summary>
    internal const int FlightObjectCharacters = 0x96d10a;

    /// <summary>$97:8ADB, the Zebes reveal's compressed tilemap.</summary>
    internal const int ZebesTilemap = 0x978adb;

    /// <summary>$96:EC76, the Zebes reveal's compressed characters.</summary>
    internal const int ZebesCharacters = 0x96ec76;

    /// <summary>The most decompressed bytes a Ceres scene tilemap may hold.</summary>
    internal const int CompressedTilemapLimit = 0x1000;

    /// <summary>The bank that holds the cinematic actors' initializers and their placement immediates.</summary>
    internal const int PlacementBank = 0x8b0000;

    /// <summary>
    /// The X/Y immediates of the flight's five rear-view actors' initializers ($8B:BE3B..BE5C), in spawn order; the
    /// last X word is a signed -32.
    /// </summary>
    internal static IReadOnlyList<CinematicPlacementSourceDefinition<CeresRearViewActorRole>> RearViewPlacements { get; } =
    [
        new(CeresRearViewActorRole.LargeAsteroids, 0xbf23),
        new(CeresRearViewActorRole.StationUnderAttack, 0xbf4d),
        new(CeresRearViewActorRole.SmallAsteroids, 0xbf77),
        new(CeresRearViewActorRole.Vortex, 0xbfb4),
        new(CeresRearViewActorRole.RearStars, 0xbea3),
    ];

    /// <summary>
    /// The X/Y immediates of the Ceres destruction's three persistent actors' initializers, in spawn order: the large and
    /// small asteroids share the rear view's initializers, and the stationary vortex's parameter-zero branch loads its own
    /// X before the vortex's shared Y.
    /// </summary>
    internal static IReadOnlyList<CinematicPlacementImmediates<CeresDestructionActorRole>> DestructionPlacements { get; } =
    [
        new(CeresDestructionActorRole.LargeAsteroids, 0xbf23, 0xbf29),
        new(CeresDestructionActorRole.SmallAsteroids, 0xbf77, 0xbf7d),
        new(CeresDestructionActorRole.Vortex, 0xbfa6, 0xbfba),
    ];

    /// <summary>
    /// The X/Y immediates of the Zebes reveal's six actors' initializers ($8B:C810..C831), in spawn order, then of the
    /// Japanese subtitle's initializer ($8B:C9E6), which the title spawns with Japanese text.
    /// </summary>
    internal static IReadOnlyList<CinematicPlacementSourceDefinition<ZebesRevealActorRole>> ZebesPlacements { get; } =
    [
        new(ZebesRevealActorRole.Planet, 0xc83c),
        new(ZebesRevealActorRole.StarsUpperLeft, 0xc944),
        new(ZebesRevealActorRole.StarsUpperRight, 0xc958),
        new(ZebesRevealActorRole.StarsLowerLeft, 0xc96c),
        new(ZebesRevealActorRole.StarsLowerRight, 0xc980),
        new(ZebesRevealActorRole.Title, 0xc993),
        new(ZebesRevealActorRole.JapaneseSubtitle, 0xc9e7),
    ];
}
