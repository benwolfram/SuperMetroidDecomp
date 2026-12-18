using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

/// <summary>
/// Mother Brain's rainbow, drain, revival, fake-death and normal-restoration colours, every phase as the cartridge
/// holds it (#1637). Only the extractor reads them, to pre-colour her pictures (#1512); the game works with her beam
/// backdrop's colours alone, which are written by purpose (<see cref="MotherBrainBeamColourExtractor"/>).
/// </summary>
public sealed partial class MotherBrainRainbowPalette
{
    /// <summary>Ten color phases read by the rainbow list.</summary>
    internal readonly PaletteFrame[] rainbow;
    /// <summary>The drain to grey.</summary>
    internal readonly PaletteFade toGrey;
    /// <summary>The revival from grey.</summary>
    internal readonly PaletteFade fromGrey;
    /// <summary>Brain-only descent used during the staged fake death.</summary>
    internal readonly PaletteFade fakeDeathToGrey;
    /// <summary>Body and rear-leg colors restored after the beam.</summary>
    internal readonly PaletteFrame normal;

    /// <summary>Keeps the rainbow, drain, revival, fake-death and restoration colours.</summary>
    /// <param name="rainbow">The ten rainbow phases.</param>
    /// <param name="toGrey">The drain fade.</param>
    /// <param name="fromGrey">The revival fade.</param>
    /// <param name="fakeDeathToGrey">The fake-death brain fade.</param>
    /// <param name="normal">The restored normal phase.</param>
    internal MotherBrainRainbowPalette(PaletteFrame[] rainbow, PaletteFade toGrey,
        PaletteFade fromGrey, PaletteFade fakeDeathToGrey, PaletteFrame normal)
    {
        this.rainbow = rainbow;
        this.toGrey = toGrey;
        this.fromGrey = fromGrey;
        this.fakeDeathToGrey = fakeDeathToGrey;
        this.normal = normal;
    }

    /// <summary>One extracted body and rear-leg phase.</summary>
    internal sealed partial class PaletteFrame
    {
        /// <summary>The extracted rear-leg inks.</summary>
        private readonly RgbColor[] legs;

        /// <summary>Keeps copies of a phase's extracted body and rear-leg inks.</summary>
        /// <param name="body">The body inks.</param>
        /// <param name="legs">The rear-leg inks.</param>
        internal PaletteFrame(RgbColor[] body, RgbColor[] legs)
        {
            Body = (RgbColor[])body.Clone();
            this.legs = (RgbColor[])legs.Clone();
        }

        /// <summary>The extracted body inks.</summary>
        public RgbColor[] Body { get; }
        /// <summary>Number of rear-leg colors this phase publishes.</summary>
        public int LegCount => legs.Length;
        /// <summary>The extracted rear-leg ink <paramref name="color"/>.</summary>
        public RgbColor Leg(int color) => legs[color];
    }

    /// <summary>An extracted fade: every phase of it, kept as extracted.</summary>
    internal sealed partial class PaletteFade
    {
        /// <summary>The extracted phases, first to last.</summary>
        private readonly PaletteFrame[] frames;

        /// <summary>Keeps the extracted phases.</summary>
        /// <param name="frames">Every phase, first to last.</param>
        internal PaletteFade(PaletteFrame[] frames) => this.frames = frames;

        /// <summary>Number of phases between the two endpoints, inclusive.</summary>
        public int Length => frames.Length;
        /// <summary>Body/brain ink count of each phase.</summary>
        public int BodyCount => frames[0].Body.Length;
        /// <summary>Rear-leg ink count of each phase.</summary>
        public int LegCount => frames[0].LegCount;
        /// <summary>The extracted body colour <paramref name="color"/> of phase <paramref name="frame"/>.</summary>
        public RgbColor Body(int frame, int color) => frames[frame].Body[color];
        /// <summary>The extracted rear-leg colour <paramref name="color"/> of phase <paramref name="frame"/>.</summary>
        public RgbColor Leg(int frame, int color) => frames[frame].Leg(color);
    }
}
