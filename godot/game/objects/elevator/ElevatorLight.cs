using Engine.Shared;

namespace Game;

/// <summary>
/// How an elevator's pad shows its light. The cartridge swaps the pad's unlit and lit pictures every 2 updates, a
/// strobe at 15 a second that its glow carries up the whole shaft. Here the pad blinks slowly instead: lit for half a
/// second, unlit for half a second, lit first, so every room the pad is first seen in opens on it lit.
/// </summary>
public static class ElevatorLight
{
    /// <summary>How many updates each of the pad's pictures is shown for.</summary>
    public const int UpdatesEach = 30;

    /// <summary>
    /// The pad's slow blink, from the cartridge's own <paramref name="rest"/> timeline: its pictures in the other order,
    /// since the cartridge's begins unlit, each shown <see cref="UpdatesEach"/> updates, looping from the first.
    /// </summary>
    public static FrameTimeline SlowBlink(FrameTimeline rest)
    {
        ArgumentNullException.ThrowIfNull(rest);
        return new FrameTimeline(rest.Steps.Reverse().Select(step => step with { Updates = UpdatesEach }).ToList(), 0);
    }
}
