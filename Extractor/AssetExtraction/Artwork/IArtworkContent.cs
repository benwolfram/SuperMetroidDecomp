
namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Extracted artwork content by name (#1422): the characters, or the tilemap row, an <see cref="ArtworkId"/>
/// names in the assets. The extractor composes pictures from it; saved state carries the names, never the
/// content.
/// </summary>
public interface IArtworkContent
{
    /// <summary>The complete extracted content <paramref name="artwork"/> names.</summary>
    /// <param name="artwork">The extracted artwork.</param>
    ReadOnlyMemory<byte> Resolve(ArtworkId artwork);
}
