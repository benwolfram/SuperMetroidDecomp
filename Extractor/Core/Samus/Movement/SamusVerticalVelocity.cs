namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Samus's vertical velocity (#2569): how fast she moves vertically and which way, rising, falling or holding no
/// direction, as one value. Its signed reading (<c>Displacement</c>) is what moves her; its speed and direction stay
/// distinct at rest because the game's vertical motion tells them apart there: a rise slowed exactly to rest turns into a
/// fall from rest only on its next update, a fall from rest gathers speed at once, and a velocity with no direction holds
/// her still in the aerial moves that test for one. A rise that gravity slows past rest wraps to a speed that reads as
/// having passed its apex (<c>HasPassedApex</c>, <c>SamusSpeedMagnitude.HasPassedZero</c>).
/// </summary>
public readonly partial record struct SamusVerticalVelocity
{
    /// <summary>The velocity of <paramref name="speed"/> heading <paramref name="direction"/>.</summary>
    internal SamusVerticalVelocity(UnsignedSixteenSixteen speed, SamusVerticalDirection direction)
    {
        Speed = speed;
        Direction = direction switch
        {
            SamusVerticalDirection.None or SamusVerticalDirection.Up or SamusVerticalDirection.Down => direction,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, $"Undefined {nameof(SamusVerticalDirection)}."),
        };
    }

    /// <summary>How fast she moves vertically, whichever way: the speed gravity changes and the landing reads.</summary>
    public UnsignedSixteenSixteen Speed { get; }

    /// <summary>Which way the velocity carries her: up, down, or no direction at all.</summary>
    public SamusVerticalDirection Direction { get; }

    /// <summary>A fall from rest: no speed yet, heading down.</summary>
    public static SamusVerticalVelocity FallFromRest { get; } = new(UnsignedSixteenSixteen.Zero, SamusVerticalDirection.Down);
}
