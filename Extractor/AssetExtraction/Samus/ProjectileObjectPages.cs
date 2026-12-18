using System.Collections.Concurrent;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The OBJ pages Samus's projectile sheets are composed over: a base OBJ page with a beam combination's characters and
/// the trail characters where their uploads place them, one page per combination.
/// </summary>
public sealed partial class ProjectileObjectPages
{
    /// <summary>The page the beam and trail characters are placed over.</summary>
    private readonly SpriteArtwork basePage;
    /// <summary>Extracted beam characters by combination.</summary>
    private readonly BeamTileCatalog beams;
    /// <summary>Extracted ice/wave and missile trail characters.</summary>
    private readonly ProjectileTrailAtlas trails;
    /// <summary>Pages already composed, by beam combination.</summary>
    private readonly ConcurrentDictionary<SamusBeamCombination, SpriteArtwork> pages = new();

    /// <summary>Binds the base page and the extracted beam and trail characters.</summary>
    /// <param name="basePage">The context's OBJ page: the standard sheet in gameplay, the intro's sheets in the intro.</param>
    /// <param name="beams">Extracted beam characters.</param>
    /// <param name="trails">Extracted trail characters.</param>
    public ProjectileObjectPages(SpriteArtwork basePage, BeamTileCatalog beams, ProjectileTrailAtlas trails)
    {
        this.basePage = Ensure.NotNull(basePage);
        this.beams = Ensure.NotNull(beams);
        this.trails = Ensure.NotNull(trails);
    }


    /// <summary>A projectile page, distinguished by the beam combination it is composed for.</summary>
    /// <param name="Beam">The beam combination.</param>
    private sealed partial record BeamPageVariant(SamusBeamCombination Beam) : SpriteArtworkVariant;

    /// <summary>The page bound for a beam combination.</summary>
    public SpriteArtwork For(SamusBeamCombination beam) => pages.GetOrAdd(beam, Compose);

    /// <summary>Places the combination's beam characters and both trail sheets over the base page.</summary>
    private SpriteArtwork Compose(SamusBeamCombination beam)
    {
        var id = new SpriteArtworkId(SpriteArtworkKind.ProjectileObjects, new BeamPageVariant(beam));
        SpriteArtwork page = ObjCharacterPage.With(id, basePage, beams.Resolve(beam).Span,
            ProjectileObjectPageDefinitions.BeamFirstCharacter);
        page = ObjCharacterPage.With(id, page, trails.IceAndWave.Span, ProjectileObjectPageDefinitions.IceWaveTrailFirstCharacter);
        return ObjCharacterPage.With(id, page, trails.Missile.Span, ProjectileObjectPageDefinitions.MissileTrailFirstCharacter);
    }
}
