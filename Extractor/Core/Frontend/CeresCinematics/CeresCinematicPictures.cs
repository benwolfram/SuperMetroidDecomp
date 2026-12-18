using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rendering;

namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>
/// The Ceres cinematics' background pictures (#1467): each SPACE COLONY caption letter, the katakana caption and the Zebes
/// planet, which the extractor composes once in the flight's colours. The scenes place the pictures their state shows on
/// a plane, each at its cell.
/// </summary>
public static partial class CeresCinematicPictures
{
    /// <summary>The name of the picture of the caption's letter <paramref name="index"/>.</summary>
    public static string CaptionLetter(int index) => $"caption-{index}";

    /// <summary>The name of the katakana caption's picture.</summary>
    public const string JapaneseCaption = "caption-japanese";

    /// <summary>The name of the Zebes planet's picture.</summary>
    public const string ZebesPlanet = "zebes";
}
