using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>
/// The ending's extracted object documents (#633, #1463, #1467, #1636): its maps and sprite compositions, which its pictures
/// and sheets are composed from and named by. Its characters are cartridge data the assets never hold
/// (<see cref="EndingObjectCharacters"/>).
/// </summary>
public sealed partial record EndingObjectArtworkParts
{
    /// <summary>The four 32-by-32-cell explosion maps, each keyed by the explosion picture it holds.</summary>
    public required IReadOnlyDictionary<EndingExplosionPicture, RoomBackgroundTilemapAtlas> Fragments { get; init; }

    /// <summary>$0800-byte, 32-by-32-cell BG2 waiting-scene map.</summary>
    public required RoomBackgroundTilemapAtlas WaitingTilemap { get; init; }

    /// <summary>32-by-32-cell BG3 transformation map.</summary>
    public required RoomBackgroundTilemapAtlas TransformationMap { get; init; }

    /// <summary>$0800-byte, 32-by-32-cell final-logo map.</summary>
    public required RoomBackgroundTilemapAtlas PostShotLogoMap { get; init; }

    /// <summary>Selected atmospheric-cloud OAM compositions.</summary>
    public required CinematicSpriteFamilyFrames CloudSprites { get; init; }

    /// <summary>Selected Zebes-explosion OAM compositions.</summary>
    public required CinematicSpriteFamilyFrames ExplosionSprites { get; init; }

    /// <summary>Selected completion-message and clear-time OAM compositions.</summary>
    public required EndingCompletionTextSpritePresentation CompletionTextSprites { get; init; }

    /// <summary>Selected post-credits Samus reward OAM compositions.</summary>
    public required CinematicSpriteFamilyFrames RewardSprites { get; init; }

    /// <summary>Selected assembling-logo OAM compositions.</summary>
    public required CinematicSpriteFamilyFrames LogoSprites { get; init; }
}
