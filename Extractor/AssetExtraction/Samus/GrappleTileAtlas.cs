using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The grapple's characters, which only the extractor reads (#1636): the grapple sheet is composed from them. Its sprite,
/// flare and swing documents are the extracted grapple presentation (<see cref="GrapplePresentation"/>).
/// </summary>
public sealed partial class GrappleTileAtlas
{
    /// <summary>
    /// The grapple characters as encoded 4-bpp bytes (#1596): the four endpoint characters, then the horizontal, diagonal
    /// and vertical rope orientations' four characters each.
    /// </summary>
    private readonly byte[] tiles;

    /// <summary>Keeps every grapple character.</summary>
    private GrappleTileAtlas(byte[] tiles) => this.tiles = tiles;

    /// <summary>The atlas of <paramref name="tiles"/>: the sixteen grapple characters, four-bit planar, in transfer order.</summary>
    /// <exception cref="InvalidDataException">The characters are not the atlas's sixteen.</exception>
    internal static GrappleTileAtlas Of(byte[] tiles) =>
        tiles.Length == GrappleTileDefinitions.Transfers.Sum(transfer => transfer.ByteCount)
            ? new(tiles)
            : throw new InvalidDataException($"The grapple atlas holds sixteen characters, not {tiles.Length} bytes.");
    /// <summary>Resolves one endpoint character or four-character rope-orientation transfer.</summary>
    /// <param name="transfer">One of the seven grapple transfers (<see cref="GrappleTileDefinitions.Transfers"/>).</param>
    /// <returns>The current 32-byte endpoint or 128-byte segment transfer.</returns>
    private ReadOnlyMemory<byte> Resolve(GrappleTileTransfer transfer) => tiles.AsMemory(transfer.AtlasOffset, transfer.ByteCount);
    /// <summary>
    /// The endpoint character of <paramref name="pointFrame"/> followed by the four rope characters the rope
    /// <paramref name="orientation"/> selects: OBJ characters $20-$24 as the beam's sprites name them.
    /// </summary>
    internal SpriteArtwork Tiles(GrappleEndpointFrame pointFrame, GrappleRopeOrientation orientation)
    {
        GrappleTileTransfer point = GrappleTileSelection.PointTransferFor(pointFrame);
        GrappleTileTransfer segments = GrappleTileSelection.SegmentTransferFor(orientation);
        return tileSets.GetOrAdd(new GrappleTileSetKey(point.Asset, segments.Asset), key => new SpriteArtwork(
            new SpriteArtworkId(SpriteArtworkKind.GrappleTiles, new GrappleTilesVariant(key.Point, key.Segments)),
            [.. Resolve(point).Span, .. Resolve(segments).Span]));
    }

    /// <summary>
    /// The standard OBJ page with <see cref="Tiles"/> over characters $20-$24: the beam's sprites name OBJ characters
    /// directly, and one stock rope frame names tile $1FF outside the grapple's own characters.
    /// </summary>
    public SpriteArtwork OnStandardObjects(SpriteArtwork standardObjects, GrappleEndpointFrame pointFrame, GrappleRopeOrientation orientation)
    {
        Ensure.NotNull(standardObjects);
        if (!ReferenceEquals(pagesComposedOn, standardObjects))
        {
            pages.Clear();
            pagesComposedOn = standardObjects;
        }
        SpriteArtwork tiles = Tiles(pointFrame, orientation);
        return pages.GetOrAdd(tiles.Id, id => SpriteArtwork.Overlay(
            id.InKind(SpriteArtworkKind.GrappleTilesOnStandardObjects), standardObjects, tiles,
            GrappleTileDefinitions.FirstCharacter));
    }

    /// <summary>Composed pages by grapple tile selection, for <see cref="pagesComposedOn"/>.</summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<SpriteArtworkId, SpriteArtwork> pages = new();

    /// <summary>A Grapple tile sheet, distinguished by the endpoint frame and the rope characters it holds.</summary>
    /// <param name="Point">The endpoint frame's characters.</param>
    /// <param name="Segments">The rope's characters.</param>
    private sealed partial record GrappleTilesVariant(ArtworkId Point, ArtworkId Segments) : SpriteArtworkVariant;

    /// <summary>The standard page <see cref="pages"/> were composed over.</summary>
    private SpriteArtwork? pagesComposedOn;

    /// <summary>Endpoint-plus-rope sheets already built.</summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<GrappleTileSetKey, SpriteArtwork> tileSets = new();
}
