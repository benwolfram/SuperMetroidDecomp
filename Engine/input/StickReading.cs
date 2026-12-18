using Godot;

namespace Engine.Input;

/// <summary>
/// How a controller's stick is read as directions (#4747): as one push, a way and how far, and not as two axes each
/// past a mark of its own, by which a stick pushed full one way and a little the other would read as a diagonal. The
/// push counts once it reaches <see cref="Deadzone"/> of the stick's reach, measured round the middle; it is a
/// diagonal only within <see cref="Diagonal"/> degrees about the middle way between two directions, and else the
/// direction it is nearest.
/// </summary>
/// <param name="Deadzone">How far, of its whole reach, the stick is pushed before it reads as any direction.</param>
/// <param name="Diagonal">How wide, in degrees, each diagonal is: from none, where the stick is never a diagonal, to 90, where it is one but straight along a direction.</param>
public readonly record struct StickReading(float Deadzone, float Diagonal)
{
    /// <summary>
    /// The stick read with Godot's own deadzone for an action, a fifth of the reach (<c>InputMap.AddAction</c>'s), and
    /// each diagonal as wide as each direction, an eighth of the round.
    /// </summary>
    public static StickReading Standard { get; } = new(0.2f, 45);

    /// <summary>The axes of the controllers' sticks, across and down, by Godot's numbering: the left stick's and the right's.</summary>
    public static IReadOnlyList<(JoyAxis Across, JoyAxis Down)> Sticks { get; } =
        [(JoyAxis.LeftX, JoyAxis.LeftY), (JoyAxis.RightX, JoyAxis.RightY)];

    /// <summary>Whether <paramref name="axis"/> is one of a stick's, read by its stick and not by itself.</summary>
    public static bool IsStickAxis(int axis) => Sticks.Any(stick => (int)stick.Across == axis || (int)stick.Down == axis);

    /// <summary>The ways a stick pushed to (<paramref name="across"/>, <paramref name="down"/>) reads as, each an axis's binding (<see cref="Core.Options.AxisButton"/>).</summary>
    public IEnumerable<string> Ways(JoyAxis acrossAxis, JoyAxis downAxis, float across, float down)
    {
        if (MathF.Sqrt(across * across + down * down) < Deadzone || (across == 0 && down == 0))
            yield break;

        // Degrees from straight across, the same in each quarter.
        float fromAcross = MathF.Atan2(MathF.Abs(down), MathF.Abs(across)) * 180 / MathF.PI;
        float half = Diagonal / 2;
        if (across != 0 && fromAcross <= 45 + half)
            yield return Core.Options.AxisButton((int)acrossAxis, across > 0);
        if (down != 0 && fromAcross > 45 - half)
            yield return Core.Options.AxisButton((int)downAxis, down > 0);
    }
}
