namespace Engine.Input;

/// <summary>
/// What the player did in one update, before a control scheme says what they meant by it (<see cref="ControlSchemes"/>): the
/// schemes' inputs that are down and those newly pressed, by name, the devices' buttons that went down, the pointer and the
/// fingers. A recording is made of these, so that one played again goes through the scheme again.
/// </summary>
/// <param name="Down">The inputs down, by name.</param>
/// <param name="Pressed">The inputs newly pressed since the update before, by name.</param>
/// <param name="ButtonsPressed">The devices' buttons that went down, in the order they did, each as a binding writes it.</param>
/// <param name="Pointer">The pointer.</param>
/// <param name="Touches">The fingers on a touch screen.</param>
public sealed record InputSample(
    IReadOnlySet<string> Down, IReadOnlySet<string> Pressed, IReadOnlyList<string> ButtonsPressed, Pointer Pointer, IReadOnlyList<Touch> Touches)
{
    /// <summary>Nothing down, and nothing pressed.</summary>
    public static InputSample None { get; } = new(new HashSet<string>(), new HashSet<string>(), [], Pointer.None, []);
}
