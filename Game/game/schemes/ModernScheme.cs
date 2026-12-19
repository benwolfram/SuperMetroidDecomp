using Engine.Input;

namespace Game.Schemes;

/// <summary>
/// MODERN (#4295): each item on a button of its own that uses it at once, and so nothing to cycle through: it has no item select and
/// no item cancel (#4455, #4456). MORPH rolls her up, or out, at a press, on no button until the player gives it one.
/// </summary>
public sealed class ModernScheme : ControlScheme
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "MODERN";

    private static readonly IReadOnlyList<SchemeInput> Passed = [.. PlayInputs.Moves, .. PlayInputs.Angles, PlayInputs.Morph];

    /// <summary>The one there is: it keeps nothing from one update to the next.</summary>
    public static ModernScheme Instance { get; } = new();

    private ModernScheme()
    {
    }

    /// <inheritdoc/>
    public override string Name => Called;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; } = [.. Passed, .. PlayInputs.Items.Select(item => new SchemeInput(item.Input, $"mapping_{item.Input}", []))];

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        PlayInputs.Pass(Passed, inputs, intents);
        foreach ((string input, _, GameAction uses) in PlayInputs.Items)
            intents.Give(uses, inputs[input]);
    }
}
