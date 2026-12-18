
namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>One slot-field patch's extracted cells.</summary>
internal sealed partial class FileSelectCompiledPatch
{
    /// <summary>The extracted cells in placement order.</summary>
    private readonly FileSelectCompiledPatchCell[] cells;

    /// <summary>Retains the patch's extracted cells.</summary>
    internal FileSelectCompiledPatch(FileSelectCompiledPatchCell[] cells) => this.cells = cells;

    /// <summary>The number of extracted cells.</summary>
    internal int Count => cells.Length;
    /// <summary>The extracted cell at <paramref name="index"/>.</summary>
    internal FileSelectCompiledPatchCell Cell(int index) => cells[index];
}
