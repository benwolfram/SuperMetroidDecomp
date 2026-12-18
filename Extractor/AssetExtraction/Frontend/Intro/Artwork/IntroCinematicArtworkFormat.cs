using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>File identities and physical 4-bpp transfer lengths for the opening scene.</summary>
public static partial class IntroCinematicArtworkFormat
{
    /// <summary>Four ordered BG tilemap pages in the opening illustrated-page transfer.</summary>
    public const int BackgroundPageCount = 4;
    /// <summary>
    /// The extracted background page each scene page is (#2567): the pages are stored in the transfer's order, so each scene
    /// page names its own and the scene pages' declaration order carries nothing.
    /// </summary>
    internal static IReadOnlyDictionary<IntroScenePage, int> BackgroundPageOf { get; } = new Dictionary<IntroScenePage, int>
    {
        [IntroScenePage.MotherBrainRoom] = 0,
        [IntroScenePage.BabyDiscoveryRoom] = 1,
        [IntroScenePage.ScientistDelivery] = 2,
        [IntroScenePage.ScientistExamination] = 3,
    };
    /// <summary>$0800 transfer bytes per 32x32 BG page: 1024 little-endian, two-byte tile-reference words.</summary>
    public const int BackgroundPageByteCount = 1024 * sizeof(ushort);

    /// <summary>$8000 bytes of 4-bpp BG data: 1024 eight-by-eight characters uploaded at VRAM byte $0000.</summary>
    public const int BackgroundByteCount = 1024 * 32;
    /// <summary>$2000 bytes of fixed-bank 4-bpp intro OBJ data: 256 characters uploaded at VRAM byte $C000.</summary>
    public const int IntroObjectByteCount = 256 * 32;
    /// <summary>$2400 bytes of 4-bpp cinematic OBJ data: 288 characters uploaded at VRAM byte $DC00.</summary>
    public const int CinematicObjectByteCount = 288 * 32;
}
