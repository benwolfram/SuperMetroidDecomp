namespace Engine.Input;

/// <summary>
/// An action the content laid over the game adds to the game's own (<see cref="Core.GameDefinition.AddedActions"/>): on a
/// control of its own, named as the action is, which has <paramref name="Buttons"/> until the player binds it otherwise,
/// and shown to the player in the words named <paramref name="Words"/>.
/// </summary>
public sealed record AddedAction(GameAction Action, string Words, IReadOnlyList<string> Buttons);
