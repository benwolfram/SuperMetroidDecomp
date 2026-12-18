using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The Grapple's endpoint and rope appearances; cadence, placement, geometry and physics are not here.</summary>
public sealed partial class GrappleSprites
{
    /// <summary>The appearance of each of the rope's four pictures (#1596, #2565), keyed by the picture.</summary>
    private readonly Dictionary<GrappleRopePicture, SpritePart> segments;
    /// <summary>Selected single-piece endpoint appearance used by both connected and unconnected drawing paths.</summary>
    public SpritePart Endpoint { get; }
    /// <summary>Keeps the endpoint and every rope picture's appearance.</summary>
    internal GrappleSprites(SpritePart endpoint, Dictionary<GrappleRopePicture, SpritePart> segments)
    {
        Endpoint = endpoint;
        this.segments = segments;
    }
    /// <summary>Resolves one rope picture's selected appearance without advancing any segment's independent gameplay timer.</summary>
    /// <param name="picture">One of the rope's four pictures.</param>
    /// <returns>The character, palette, depth and mirroring; drawing additionally mirrors it by the rope's angle.</returns>
    /// <exception cref="InvalidDataException">The rope shows no such picture.</exception>
    public SpritePart Segment(GrappleRopePicture picture)
        => segments.TryGetValue(picture, out SpritePart appearance)
            ? appearance
            : throw new InvalidDataException($"Invalid Grapple rope picture {picture}.");

}
