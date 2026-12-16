namespace Engine.Input;

/// <summary>
/// Where the two sticks of the controller played on are pushed, across and down, each in 256ths of its reach from -256
/// to 256, and (0, 0) within the deadzone or with no controller: what a free aim reads as an angle.
/// </summary>
public readonly record struct Sticks((int X, int Y) Left, (int X, int Y) Right)
{
    /// <summary>Both sticks let go.</summary>
    public static Sticks None => default;
}
