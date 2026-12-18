using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.MotherBrain;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

/// <summary>The extracted damage-state colors for Mother Brain's final-phase body and rear legs, kept as extracted.</summary>
public sealed partial class MotherBrainHealthPalettePresentation
{
    /// <summary>The extracted body and brain colors across four health bands.</summary>
    internal readonly KeyedColourRows<MotherBrainHealthBand> body;
    /// <summary>The extracted rear-leg colors across four health bands.</summary>
    internal readonly KeyedColourRows<MotherBrainHealthBand> backLegs;

    /// <summary>Keeps both complete extracted colour sets.</summary>
    /// <param name="body">Each health band's body and brain colours.</param>
    /// <param name="backLegs">Each health band's rear-leg colours.</param>
    internal MotherBrainHealthPalettePresentation(KeyedColourRows<MotherBrainHealthBand> body, KeyedColourRows<MotherBrainHealthBand> backLegs)
    {
        this.body = body;
        this.backLegs = backLegs;
    }
}
