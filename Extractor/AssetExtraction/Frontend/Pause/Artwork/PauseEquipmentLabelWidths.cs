using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The equipment labels' strip widths in tile words (#1502): a beam's five and every other category's nine.
/// </summary>
public static partial class PauseEquipmentLabelWidths
{
    /// <summary>The strip width <paramref name="width"/> names, in sixteen-bit tile words.</summary>
    internal static int WordCount(PauseEquipmentLabelWidth width) => width switch
    {
        PauseEquipmentLabelWidth.Beam => PauseEquipmentLabelArtworkDefinitions.BeamWords,
        PauseEquipmentLabelWidth.Equipment => PauseEquipmentLabelArtworkDefinitions.EquipmentWords,
        _ => throw new ArgumentOutOfRangeException(nameof(width), width, "Undefined label width."),
    };

    /// <summary>Returns the ordinary category strip width in sixteen-bit tile words, not bytes; Hyper's stored width is a separate contract.</summary>
    /// <param name="category">Equipment category: <see cref="PauseEquipmentCategory.Beams"/> takes the beam width and every other category the equipment width.</param>
    /// <returns>Five for the beam category, otherwise nine.</returns>
    public static int WordCount(PauseEquipmentCategory category) => category == PauseEquipmentCategory.Beams
        ? PauseEquipmentLabelArtworkDefinitions.BeamWords : PauseEquipmentLabelArtworkDefinitions.EquipmentWords;
}
