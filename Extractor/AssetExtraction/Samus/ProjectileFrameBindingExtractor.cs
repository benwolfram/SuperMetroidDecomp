using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the composition each timed projectile record draws.</summary>
internal static partial class ProjectileFrameBindingExtractor
{
    /// <summary>The composition every timed Samus-projectile record in bank $93 draws, and the records that draw none.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <remarks>Record durations, collision radii, and instruction control flow stay in code.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="InvalidDataException">A timed record selects a spritemap outside the compiled visual catalog or binding validation fails.</exception>
    internal static ProjectileFrameBindings Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        Dictionary<SamusProjectileFrameId, ProjectileSpriteId> recordSprites = ProjectileSpriteLocations.RecordSprites(bus);
        var frames = new Dictionary<SamusProjectileFrameId, ProjectileSpriteId>();
        var unpictured = new HashSet<SamusProjectileFrameId>();
        foreach (SamusProjectileFrameId record in SamusProjectileFrameOrder.Frames)
        {
            if (recordSprites.TryGetValue(record, out ProjectileSpriteId sprite))
                frames.Add(record, sprite);
            else
                unpictured.Add(record);
        }
        return new(frames, unpictured);
    }
}
