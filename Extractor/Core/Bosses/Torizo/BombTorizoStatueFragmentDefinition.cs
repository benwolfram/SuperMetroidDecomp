namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// One physical fragment emitted when Bomb Torizo's statue hand breaks: its animation and place; every fragment falls alike
/// (<see cref="BombTorizoStatueFragmentDefinitions.InitialFallSpeed"/>, <c>BombTorizoStatueFragmentDefinitions.Acceleration</c>).
/// </summary>
internal readonly partial record struct BombTorizoStatueFragmentDefinition(
    TorizoProjectileSegment Animation,
    Offset16<RoomPixels> Offset);
