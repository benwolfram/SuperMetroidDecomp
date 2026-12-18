
namespace SuperMetroid.AssetExtraction.Samus.Artwork;

/// <summary>Presentation geometry for the sixteen colors the beam palette load writes.</summary>
/// <remarks>
/// Each of the twelve beam combinations selects one of five beam materials (Power, Ice, Wave, Plasma, Spazer), and the
/// load writes that material's sixteen colours (#1596). The materials' colours are five contiguous sixteen-word
/// little-endian BGR555 runs, Power, Ice, Wave, Plasma and Spazer, which the combinations select through the beam palette
/// pointer table. Every run begins 14336, 32767; Power, Wave, Plasma and Spazer have six zero words at colour indices
/// 9..14, while Ice has none. Investigation: #625 / #901.
/// </remarks>
public static partial class BeamPaletteDefinitions
{
    /// <summary>Sixteen colors copied by the beam loader, covering all entries of sprite palette 6, including color zero.</summary>
    public const int ColorCount = 16;
}
