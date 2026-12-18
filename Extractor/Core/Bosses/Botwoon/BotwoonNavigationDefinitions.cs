namespace SuperMetroid.Core.Bosses.Botwoon;
/// <summary>The fixed geometry and paths of Botwoon's navigation through his room.</summary>
internal static partial class BotwoonNavigationDefinitions
{
    /// <summary>
    /// The room holes in the order the game tests the head against them, last first: left, bottom, top and right, each at
    /// the centre its definition holds.
    /// </summary>
    internal static readonly BotwoonHoleDefinition[] Holes =
    [
        new(BotwoonHole.Left, new(64 - 4, 112 - 4)),
        new(BotwoonHole.Bottom, new(128 - 4, 176 - 4)),
        new(BotwoonHole.Top, new(160 - 4, 96 - 4)),
        new(BotwoonHole.Right, new(224 - 4, 144 - 4)),
    ];
}
