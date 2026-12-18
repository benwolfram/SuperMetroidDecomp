using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Each trail frame's single-piece appearance; no timing or movement fields.</summary>
public sealed partial class ProjectileTrails
{
    /// <summary>The appearance of every trail frame (#1596).</summary>
    private readonly Dictionary<SuperMetroid.Core.Samus.Projectiles.ProjectileTrailFrame, SpritePart> attributes;
    /// <summary>Keeps the appearance of every trail frame.</summary>
    internal ProjectileTrails(Dictionary<SuperMetroid.Core.Samus.Projectiles.ProjectileTrailFrame, SpritePart> attributes) =>
        this.attributes = attributes;
    /// <summary>Resolves one trail frame to its selected single-piece appearance.</summary>
    /// <param name="frame">The trail frame: one of the ice sparkles', the wave trail's or the missile trail's.</param>
    /// <returns>The character, palette, depth and mirroring.</returns>
    /// <exception cref="InvalidDataException"><paramref name="frame"/> is not a trail frame.</exception>
    public SpritePart Resolve(SuperMetroid.Core.Samus.Projectiles.ProjectileTrailFrame frame) =>
        attributes.TryGetValue(frame, out SpritePart appearance) ? appearance : throw new InvalidDataException($"Missing trail frame {frame}.");

}
