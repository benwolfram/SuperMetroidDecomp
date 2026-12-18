using static SuperMetroid.Core.DefinitionRun;
namespace SuperMetroid.Core.Enemies.Gunship;

/// <summary>Exact bounded motion policies for the Landing Site gunship.</summary>
internal static partial class GunshipMotionDefinitions
{
    /// <summary>How far above Samus the top hull sits while she rides in the gunship, in pixels.</summary>
    internal const int TopHullAboveSamus = 17;

    /// <summary>How far above the top hull the entrance pad sits, in pixels.</summary>
    internal const int PadAboveTopHull = 1;

    /// <summary>How far below Samus the bottom hull sits while she rides in the gunship, in pixels.</summary>
    internal const int BottomHullBelowSamus = 23;

    /// <summary>
    /// The height above which the top hull, coming down to land on Zebes, moves 4.5 pixels an update, and from which 2.5
    /// (<c>$A2:A80F</c>, <c>CMP #$0300</c>).
    /// </summary>
    internal const int LandingSlowsFromY = 0x300;

    /// <summary>The height at which the top hull comes to rest on landing (<c>$A2:A8AD</c>, <c>CMP #$045F</c>).</summary>
    internal const int LandingRestY = 1119;
}
