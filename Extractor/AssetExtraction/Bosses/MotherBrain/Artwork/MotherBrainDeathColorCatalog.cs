using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

/// <summary>Mother Brain's extracted body, leg and corpse death fades, every frame kept as extracted.</summary>
public sealed partial class MotherBrainDeathColorCatalog
{
    /// <summary>The extracted body fade.</summary>
    private readonly ColourRows bodyFade;
    /// <summary>The extracted rear-leg fade, each stage's legs beside the same stage's body.</summary>
    private readonly ColourRows legFade;
    /// <summary>The extracted detached-brain corpse fade.</summary>
    private readonly ColourRows corpseFade;

    /// <summary>Keeps the complete extracted fades.</summary>
    /// <param name="bodyFade">Each body fade stage's body and leg colours, in the order the stages show.</param>
    /// <param name="corpseFade">Each corpse fade frame's colours.</param>
    /// <exception cref="InvalidDataException">A fade is missing a frame or a colour.</exception>
    internal MotherBrainDeathColorCatalog(IReadOnlyList<MotherBrainDeathFadeStage> bodyFade, RgbColor[][] corpseFade)
    {
        Ensure.NotNull(bodyFade);
        this.bodyFade = new ColourRows([.. bodyFade.Select(stage => stage.Body)], MotherBrainDeathColorFormat.BodyFadeFrameCount,
            MotherBrainDeathColorFormat.BodyColorCount, "Mother Brain death body fade");
        legFade = new ColourRows([.. bodyFade.Select(stage => stage.Legs)], MotherBrainDeathColorFormat.BodyFadeFrameCount,
            MotherBrainDeathColorFormat.BodyColorCount, "Mother Brain death leg fade");
        this.corpseFade = new ColourRows(corpseFade, MotherBrainDeathColorFormat.CorpseFadeFrameCount,
            MotherBrainDeathColorFormat.CorpseColorCount, "Mother Brain death corpse fade");
    }

    /// <summary>The body fade's frames.</summary>
    internal int BodyFadeFrameCount => bodyFade.RowCount;

    /// <summary>The corpse fade's frames.</summary>
    internal int CorpseFadeFrameCount => corpseFade.RowCount;

    /// <summary>One extracted colour of a body fade frame.</summary>
    public RgbColor BodyColor(int frame, int color) => bodyFade.Colour(frame, color);

    /// <summary>One extracted colour of a rear-leg fade frame.</summary>
    public RgbColor LegColor(int frame, int color) => legFade.Colour(frame, color);

    /// <summary>One extracted colour of a corpse fade frame.</summary>
    public RgbColor CorpseColor(int frame, int color) => corpseFade.Colour(frame, color);
}
