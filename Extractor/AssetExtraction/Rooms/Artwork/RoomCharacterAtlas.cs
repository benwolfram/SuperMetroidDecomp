
namespace SuperMetroid.AssetExtraction.Rooms.Artwork;

/// <summary>
/// One room-character stream the extractor compiled from editable, palette-indexed 8x8 artwork (#1409). The room's
/// palette and metatile definitions assign the visible colors and placement. Its characters remain bytes here because
/// the OBJ character sources, the standard OBJ page and the Ceres Mode 7 map still read them.
/// </summary>
public sealed partial class RoomCharacterAtlas
{
    /// <summary>Owned planar 4-bpp transfer bytes for the authored room characters.</summary>
    internal readonly byte[] planar;

    /// <summary>Retains newly compiled planar bytes without exposing a mutable document buffer.</summary>
    /// <param name="planar">Whole 4-bpp characters the extractor compiled.</param>
    internal RoomCharacterAtlas(byte[] planar) => this.planar = planar;

    /// <summary>Read-only view of the compiled, row-major 8x8 4-bpp characters, excluding unused PNG cells.</summary>
    public ReadOnlyMemory<byte> Characters => planar;
}
