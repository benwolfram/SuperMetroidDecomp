using Engine.Input;

namespace Engine.Tests.Input;

/// <summary>An input source for checks that decide what is down as they go: each update gives whatever is down at the moment.</summary>
public sealed class SteeredInputSource : IInputSource
{
    /// <summary>The actions down at the moment.</summary>
    public HashSet<GameAction> Down { get; } = [];

    /// <inheritdoc/>
    public IReadOnlySet<string> TakeInputsDown(ControlSchemes schemes) => Down.Select(action => action.Name).ToHashSet();

    /// <inheritdoc/>
    public IReadOnlyList<string> TakeButtonsPressed() => [];
}
