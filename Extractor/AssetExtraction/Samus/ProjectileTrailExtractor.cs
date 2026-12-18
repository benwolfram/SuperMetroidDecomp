using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Extracts trail OBJ appearance without exposing native timing or movement commands.</summary>
public static partial class ProjectileTrailExtractor
{
    /// <summary>Extracts OBJ appearance words from the catalogued bank-$90 projectile-trail frame records.</summary>
    /// <param name="bus">Cartridge-import-capable address space supplying each native frame's visual operand.</param>
    /// <returns>New UTF-8 JSON bytes containing named tile-column and tile-row references, palette indices, priorities, and flips.</returns>
    /// <remarks>Frame duration, position, movement, and trail-spawning mechanics remain compiled rather than becoming editable visual fields.</remarks>
    internal static ProjectileTrails Decode(ISnesAddressSpace bus)
    {
        var frames = new Dictionary<SuperMetroid.Core.Samus.Projectiles.ProjectileTrailFrame, SpritePart>();
        for (int index = 0; index < ProjectileTrailVisualDefinitions.RecordCount; index++)
        {
            var a = new SnesObjAttributeWord(RomDataReader.ReadWordFixedBank(bus,
                SamusSourceDefinitions.MovementBank.Value | (ProjectileTrailSources.Records[index].Key + 2)));
            SpritePart appearance = SpritePart.Single(a.TileNumber, a.PaletteIndex, a.Depth,
                (a.FlipHorizontally ? PictureFlip.Horizontal : 0) | (a.FlipVertically ? PictureFlip.Vertical : 0));
            // Every record of one frame shows that frame's one appearance (#2348).
            SuperMetroid.Core.Samus.Projectiles.ProjectileTrailFrame frame = ProjectileTrailSources.Records[index].Value;
            if (!frames.TryAdd(frame, appearance) && frames[frame] != appearance)
                throw new InvalidDataException($"The trail records of frame {frame} show different appearances.");
        }
        return new(frames);
    }

}
