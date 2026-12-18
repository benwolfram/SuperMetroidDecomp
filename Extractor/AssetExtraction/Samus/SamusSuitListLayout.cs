using System.Collections.Immutable;
using SuperMetroid.Core.Samus.Colours;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// How the original lays out its per-suit colour lists (#1914): each per-suit cycle, charge and death list holds
/// Power's entries, then Varia's, then Gravity's. The extractor reads the lists by this layout once; the game names a suit's
/// colours by the suit.
/// </summary>
public static partial class SamusSuitListLayout
{
    /// <summary>The suits in the order their colour lists follow one another.</summary>
    public static ImmutableArray<SamusSuit> Order { get; } = [SamusSuit.Power, SamusSuit.Varia, SamusSuit.Gravity];

}
