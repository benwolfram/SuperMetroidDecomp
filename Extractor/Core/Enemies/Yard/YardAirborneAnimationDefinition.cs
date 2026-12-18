namespace SuperMetroid.Core.Enemies.Yard;

/// <summary>Facing-specific animations extracted while a Yard is airborne.</summary>
internal readonly partial record struct YardAirborneAnimationDefinition(
    YardSegment VisibleAnimation,
    YardSegment HidingAnimation);
