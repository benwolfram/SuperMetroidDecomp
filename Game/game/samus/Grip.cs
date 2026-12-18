using Engine.Input;
using Game.Compatibility;

namespace Game;

/// <summary>
/// A grip on Samus that she can struggle out of, as Draygon's claws hold her. It holds her whatever she is doing in
/// it, a crystal flash begun in it too, until she breaks free or what holds her lets go. A struggle is a press of the
/// pad's ways that differs from the last one counted, and is counted on the count the cartridge keeps with a crystal
/// flash's drain (<see cref="EscapeAndDrainCount"/>): she is free once the struggles reach what frees her, as they are
/// tested on a struggle counted.
/// </summary>
/// <param name="strugglesToEscape">How many struggles free her.</param>
public sealed class Grip(int strugglesToEscape)
{
    /// <summary>The ways pressed at the last struggle counted.</summary>
    private int _lastWays;

    /// <summary>Whether she has struggled free of it, which whatever held her sees as it next carries her.</summary>
    public bool IsBroken { get; private set; }

    /// <summary>
    /// Counts what <paramref name="input"/> presses of the pad's ways as a struggle, after her movement on an update,
    /// and says whether she breaks free on it.
    /// </summary>
    internal bool Struggle(GameInput input, EscapeAndDrainCount count)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(count);
        int ways = (input.WasPressed(GameAction.Left) ? 1 : 0) | (input.WasPressed(GameAction.Right) ? 2 : 0) |
            (input.WasPressed(GameAction.Up) ? 4 : 0) | (input.WasPressed(GameAction.Down) ? 8 : 0);
        if (ways == 0 || ways == _lastWays)
            return false;
        _lastWays = ways;
        count.CountStruggle();
        if (!count.StrugglesReach(strugglesToEscape))
            return false;
        IsBroken = true;
        return true;
    }
}
