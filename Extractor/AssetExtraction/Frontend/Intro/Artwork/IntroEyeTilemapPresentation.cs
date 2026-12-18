using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>The four 3-by-2 BG2 drawings of Samus's eyes; blink timing stays in code.</summary>
public sealed partial class IntroEyeTilemapPresentation
{
    /// <summary>The four 3-by-2 eye patches, each its six row-major tiles, by the look it shows.</summary>
    internal readonly Dictionary<IntroEyeFrame, BackgroundTile[]> frames;

    /// <summary>Keeps the four eye drawings.</summary>
    internal IntroEyeTilemapPresentation(Dictionary<IntroEyeFrame, BackgroundTile[]> frames) => this.frames = frames;

    /// <summary>Gets the six tiles of the eye drawing that shows <paramref name="eye"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="eye"/> is no eye drawing.</exception>
    internal ReadOnlySpan<BackgroundTile> FrameTiles(IntroEyeFrame eye) =>
        frames.TryGetValue(eye, out BackgroundTile[]? tiles) ? tiles : throw new ArgumentOutOfRangeException(nameof(eye));

}
