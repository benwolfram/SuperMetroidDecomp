namespace Engine.Input;

/// <summary>
/// Input from no one: nothing is ever pressed. A game played unattended takes it in place of the player's devices, as a
/// diagnostic run and the checks do, so that nothing the player presses reaches it.
/// </summary>
public sealed class NothingPressed : IInputSource
{
    /// <inheritdoc/>
    public IReadOnlySet<string> TakeInputsDown(ControlSchemes schemes) => new HashSet<string>();

    /// <inheritdoc/>
    public IReadOnlyList<string> TakeButtonsPressed() => [];
}
