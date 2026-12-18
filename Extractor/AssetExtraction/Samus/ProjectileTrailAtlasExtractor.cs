using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Extracts only trail-owned tiles, omitting the intervening missile/explosion graphics.</summary>
public static partial class ProjectileTrailAtlasExtractor
{
    /// <summary>Extracts eight ice/wave trail characters followed by four missile-family characters, excluding the unrelated native tile gap.</summary>
    /// <param name="bus">Cartridge-import-capable address space supplying the two four-bit planar trail-character spans.</param>
    /// <returns>New 96x8 indexed PNG bytes preserving the twelve characters' pixel indices 0..15; diagnostic PNG colors do not select runtime palettes.</returns>
    internal static ProjectileTrailAtlas Decode(ISnesAddressSpace bus) => ProjectileTrailAtlas.Of([
        .. RomDataReader.ReadFixedBank(bus, SamusSourceDefinitions.ProjectileTrailIceWaveTiles.Value, ProjectileTrailAtlasDefinitions.IceWaveByteCount),
        .. RomDataReader.ReadFixedBank(bus, SamusSourceDefinitions.ProjectileTrailMissileTiles.Value, ProjectileTrailAtlasDefinitions.MissileByteCount)]);
}
