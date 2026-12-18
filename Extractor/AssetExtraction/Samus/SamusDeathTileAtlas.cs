using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Editable four-bit characters of Samus's suit explosion as she dies, from which its pre-coloured sheet is composed.</summary>
public sealed partial class SamusDeathTileAtlas
{
    /// <summary>The extracted explosion characters, in atlas order.</summary>
    internal readonly byte[] planar;

    /// <summary>Validates the five pages and keeps every extracted byte.</summary>
    internal SamusDeathTileAtlas(byte[] planar)
    {
        if (planar.Length != SamusDeathTileAtlasFormat.TotalByteCount)
            throw new InvalidDataException("Samus death tile atlas has the wrong size.");
        this.planar = planar;
    }

    /// <summary>The 160 explosion characters in the order the explosion's spritemaps name them.</summary>
    public SpriteArtwork Explosion => field ??= ComposeExplosion();

    /// <summary>Reorders the atlas's pages into the explosion's character order.</summary>
    private SpriteArtwork ComposeExplosion()
    {
        var characters = new byte[SamusDeathTileAtlasFormat.TotalByteCount];
        for (int index = 0; index < characters.Length; index++)
            characters[SamusDeathTileAtlasFormat.ExplosionByte(index)] = planar[index];
        return new SpriteArtwork(new SpriteArtworkId(SpriteArtworkKind.SamusDeathExplosion), characters);
    }
}
