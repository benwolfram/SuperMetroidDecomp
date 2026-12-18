using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>
/// The extracted ending object artwork, which only the extractor reads (#1463, #1616, #1636): the tilemaps and sprite
/// compositions the ending's sheets and pictures are composed from and named by. The game draws those sheets and binds none
/// of this artwork. Its characters are cartridge data the assets never hold (<see cref="DecodedEndingObjectArtwork"/>).
/// </summary>
public partial class EndingObjectSourceArtwork
{
    /// <summary>Validates and retains the selected ending maps and compositions.</summary>
    /// <param name="parts">The ending's object tilemaps and sprite presentations (#633).</param>
    /// <exception cref="ArgumentNullException">An atlas, composition resource, or fragment sequence is null.</exception>
    /// <exception cref="InvalidDataException">A transfer has an incorrect byte length, or the fragment sequence is malformed.</exception>
    public EndingObjectSourceArtwork(EndingObjectArtworkParts parts)
    {
        Ensure.NotNull(parts);
        WaitingTilemap = Ensure.NotNull(parts.WaitingTilemap);
        TransformationMap = Ensure.NotNull(parts.TransformationMap);
        PostShotLogoMap = Ensure.NotNull(parts.PostShotLogoMap);
        Ensure.NotNull(parts.Fragments);
        if (!IsWholeMap(WaitingTilemap) ||
            !IsWholeMap(TransformationMap) ||
            !IsWholeMap(PostShotLogoMap) ||
            parts.Fragments.Count != EndingObjectArtworkFormat.FragmentCount ||
            EndingObjectArtworkFormat.ExplosionPictures.Any(picture => !parts.Fragments.ContainsKey(picture)) ||
            parts.Fragments.Values.Any(fragment => fragment is null || !IsWholeMap(fragment)))
            throw new InvalidDataException("Ending OBJ catalog has an incorrect native transfer length.");
        fragmentsById = parts.Fragments.ToDictionary();
        CloudSprites = Ensure.NotNull(parts.CloudSprites);
        ExplosionSprites = Ensure.NotNull(parts.ExplosionSprites);
        CompletionTextSprites = Ensure.NotNull(parts.CompletionTextSprites);
        RewardSprites = Ensure.NotNull(parts.RewardSprites);
        LogoSprites = Ensure.NotNull(parts.LogoSprites);
    }

    /// <summary>The four explosion maps, keyed by the explosion picture each one holds.</summary>
    private readonly Dictionary<EndingExplosionPicture, RoomBackgroundTilemapAtlas> fragmentsById;

    /// <summary>Whether <paramref name="map"/> holds exactly one 32-by-32 page of tiles.</summary>
    private static bool IsWholeMap(RoomBackgroundTilemapAtlas map) => map.Tiles.Length == EndingObjectArtworkFormat.MapCellCount;

    /// <summary>The waiting scene's 32x32 backdrop map.</summary>
    public RoomBackgroundTilemapAtlas WaitingTilemap { get; }
    /// <summary>The transformation's 32x32 map, extracted from <c>$99:DAB1</c>.</summary>
    public RoomBackgroundTilemapAtlas TransformationMap { get; }
    /// <summary>The post-shot logo's 32x32 map.</summary>
    public RoomBackgroundTilemapAtlas PostShotLogoMap { get; }

    /// <summary>One 32-by-32-cell explosion map.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="id"/> is not one of the four maps.</exception>
    public RoomBackgroundTilemapAtlas Fragment(EndingExplosionPicture id) => Ensure.Listed(fragmentsById, id);

    /// <summary>Six editable atmospheric-cloud compositions.</summary>
    internal CinematicSpriteFamilyFrames CloudSprites { get; }
    /// <summary>Sixteen editable Zebes-explosion compositions.</summary>
    internal CinematicSpriteFamilyFrames ExplosionSprites { get; }
    /// <summary>Fifty-six editable completion-message and clear-time compositions.</summary>
    public EndingCompletionTextSpritePresentation CompletionTextSprites { get; }
    /// <summary>Thirty-seven editable post-credits Samus reward compositions.</summary>
    internal CinematicSpriteFamilyFrames RewardSprites { get; }
    /// <summary>Eight editable compositions for the final assembling logo.</summary>
    internal CinematicSpriteFamilyFrames LogoSprites { get; }

    /// <summary>The compositions of <paramref name="family"/>: the ending's own, or the escaping animals' compiled pods.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The family is not an ending family.</exception>
    internal ICinematicSpriteFrames SpritesOf(CinematicSpriteFamily family) => family switch
    {
        CinematicSpriteFamily.EndingCloud => CloudSprites,
        CinematicSpriteFamily.EndingExplosion => ExplosionSprites,
        CinematicSpriteFamily.EndingCompletionText => CompletionTextSprites,
        CinematicSpriteFamily.EndingReward => RewardSprites,
        CinematicSpriteFamily.EndingLogo => LogoSprites,
        CinematicSpriteFamily.EndingAnimalEscape => EndingAnimalEscapeParts.Sprites,
        CinematicSpriteFamily.IntroDiscoveryActor or CinematicSpriteFamily.IntroEggEffect or CinematicSpriteFamily.IntroRinka or
            CinematicSpriteFamily.IntroScientist or CinematicSpriteFamily.IntroMotherBrain or CinematicSpriteFamily.IntroMotherBrainExplosion or
            CinematicSpriteFamily.IntroCaret or CinematicSpriteFamily.IntroNextPageArrow or CinematicSpriteFamily.CeresFlight or
            CinematicSpriteFamily.CeresDestruction =>
            throw new ArgumentOutOfRangeException(nameof(family), family, "The family is not an ending family."),
        _ => throw new ArgumentOutOfRangeException(nameof(family), family, "Undefined cinematic family."),
    };
}
