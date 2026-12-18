using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the pause screen's four wireframes.</summary>
public static partial class PauseWireframeExtractor
{
    /// <summary>Each of the four wireframes' cells, read through the cartridge's suit wireframe pointers.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A word names a character neither page loads.</exception>
    /// <param name="bus">Supported-cartridge address space containing wireframe pointers and fixed-size tilemaps.</param>
    internal static PauseWireframePresentation Decode(ISnesAddressSpace bus)
    {
        static int TablePlace(PauseWireframe wireframe) => wireframe switch
        {
            { Suit: PauseWireframeSuit.PowerSuit, Boots: PauseWireframeBoots.RegularBoots } => 0,
            { Suit: PauseWireframeSuit.PowerSuit, Boots: PauseWireframeBoots.HiJumpBoots } => 1,
            { Suit: PauseWireframeSuit.VariaSuit, Boots: PauseWireframeBoots.RegularBoots } => 2,
            { Suit: PauseWireframeSuit.VariaSuit, Boots: PauseWireframeBoots.HiJumpBoots } => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(wireframe), wireframe, "Undefined pause wireframe."),
        };
        var frames = new Dictionary<PauseWireframe, BackgroundTile[]>();
        foreach (PauseWireframe kind in PauseWireframe.All)
        {
            int pointer = RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.PauseWireframePointers.AddWithinBank(TablePlace(kind) * 2));
            frames.Add(kind, [.. Enumerable.Range(0, PauseWireframeDefinitions.Cells).Select(index => PauseTileWords.Tile(RomDataReader.ReadWordFixedBank(bus,
                new SnesAddress(PauseMenuSourceDefinitions.PauseWireframeBank.Bank, (ushort)(pointer + index * 2))), $"Wireframe {kind} cell {index}"))]);
        }
        return new PauseWireframePresentation(frames);

    }
}
