using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Projectile compositions, each its sprite parts; no damage, collision or timing fields.</summary>
public sealed partial class ProjectileSprites
{
    /// <summary>Compiled OAM compositions keyed by composition.</summary>
    internal readonly Dictionary<ProjectileSpriteId, SpriteComposition> frames;
    /// <summary>Keeps the compositions.</summary>
    internal ProjectileSprites(Dictionary<ProjectileSpriteId, SpriteComposition> frames) => this.frames = frames;

    /// <summary>One projectile composition as a whole frame.</summary>
    /// <param name="id">The composition.</param>
    /// <returns>The composition as a whole frame whose characters are its OBJ tile numbers.</returns>
    public SpriteFrame Frame(ProjectileSpriteId id)
    {
        if (!frames.TryGetValue(id, out var parts)) throw new InvalidDataException($"Missing projectile sprite {id.Name}.");
        return wholeFrames.GetOrAdd(id, key => parts.ToFrame($"Projectile.{key.Name}", 0));
    }

    /// <summary>Whole frames already built, by composition.</summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<ProjectileSpriteId, SpriteFrame> wholeFrames = new();

}
