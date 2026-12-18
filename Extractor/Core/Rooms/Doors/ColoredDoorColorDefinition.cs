using System.Collections.Immutable;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>
/// One coloured cap colour's rules (#2546): the shots whose hits it counts and the hits it takes before it opens.
/// </summary>
/// <param name="CountedShots">The families whose shots count a hit on the cap; any other shot makes the dud sound.</param>
/// <param name="HitsToOpen">The hits the cap takes before it opens.</param>
internal sealed partial record ColoredDoorColorDefinition(ImmutableHashSet<SamusProjectileFamily> CountedShots, int HitsToOpen)
{
}
