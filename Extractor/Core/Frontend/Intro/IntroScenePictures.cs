using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rendering;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// The opening cinematic's scene pictures (#1467): each scene page, Samus's portrait and each eye frame drawn over it,
/// which the extractor composes once in the cinematic's colours. The cinematic places the pictures its scene state shows
/// on a plane the size of the cinematic's pictures.
/// </summary>
public static partial class IntroScenePictures
{
    /// <summary>The name of the portrait's picture.</summary>
    public const string Portrait = "portrait";

    /// <summary>The name of scene page <paramref name="page"/>'s picture.</summary>
    internal static string Page(IntroScenePage page) => $"page-{IntroScenePageKeys.Written.Of(page)}";

    /// <summary>The name of eye frame <paramref name="frame"/>'s picture.</summary>
    internal static string Eye(IntroEyeFrame frame) => $"eye-{IntroEyeFrameKeys.Written.Of(frame)}";
}
