using System.Collections.Immutable;
using SuperMetroid.Core.Input;

namespace SuperMetroid.Core.Frontend.Map;

/// <summary>The map scroll arrows' directions, the button each answers to and the step each takes.</summary>
internal static partial class MapScrollControls
{
    /// <summary>
    /// The four scroll directions in the order held arrows are tested, the first that may scroll taking the step, and the
    /// order the arrows are drawn in: left, right, up, down.
    /// </summary>
    public static ImmutableArray<MapScrollDirection> Directions { get; } =
        [MapScrollDirection.Left, MapScrollDirection.Right, MapScrollDirection.Up, MapScrollDirection.Down];
}
