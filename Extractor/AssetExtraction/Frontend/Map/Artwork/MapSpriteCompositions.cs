namespace SuperMetroid.AssetExtraction.Frontend.Map.Artwork;

/// <summary>
/// The extracted map and menu sprites (#1409, #1463). The game draws them from the extracted map sprite sheet; their
/// compositions, and the menu OBJ characters the menu sheets are composed over, belong to the extractor that reads
/// the extracted artwork.
/// </summary>
public abstract partial class MapSpriteCompositions
{
    /// <summary>Restricts the catalog to the extractor's reader.</summary>
    internal MapSpriteCompositions()
    {
    }
}
