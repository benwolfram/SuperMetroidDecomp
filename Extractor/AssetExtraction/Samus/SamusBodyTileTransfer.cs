using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>One native seven-byte transfer compiled from palette-indexed PNG tiles, held as extracted.</summary>
public sealed partial class SamusBodyTileTransfer
{
    /// <summary>The extracted planar character bytes of both transfers.</summary>
    private readonly byte[] planar;

    /// <summary>Holds one extracted body-transfer definition.</summary>
    /// <param name="firstSize">Byte count of the first VRAM transfer.</param>
    /// <param name="secondSize">Byte count of the optional second VRAM transfer.</param>
    /// <param name="planar">Combined SNES planar character bytes.</param>
    public SamusBodyTileTransfer(int firstSize, int secondSize,
        byte[] planar)
    {
        Ensure.NotNull(planar);
        FirstSize = firstSize;
        SecondSize = secondSize;
        this.planar = (byte[])planar.Clone();
    }
    /// <summary>Gets the extracted byte count of the first VRAM transfer.</summary>
    public int FirstSize { get; }
    /// <summary>Gets the extracted byte count of the optional second VRAM transfer.</summary>
    public int SecondSize { get; }
    /// <summary>The extracted planar characters.</summary>
    public ReadOnlyMemory<byte> Planar => planar;
}
