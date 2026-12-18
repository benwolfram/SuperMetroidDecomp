using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// CLASSIC (#4295): the cartridge's controls, on the controls of its own controller, and beside its item select a button for
/// each item that chooses it, or, chosen already, puts it away. With none of those bound, play is the cartridge's, which is
/// what TAS SYNC, the title's demos and the recorded movies go by.
/// </summary>
public sealed class ClassicScheme : ControlScheme
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "CLASSIC";

    private static readonly IReadOnlyList<SchemeInput> Passed =
        [.. PlayInputs.Moves, PlayInputs.OfPlay("mapping_item_select", Actions.ItemSelect), PlayInputs.OfPlay("mapping_item_cancel", Actions.ItemCancel), .. PlayInputs.Angles];

    /// <summary>The one there is: it keeps nothing from one update to the next.</summary>
    public static ClassicScheme Instance { get; } = new();

    private ClassicScheme()
    {
    }

    /// <inheritdoc/>
    public override string Name => Called;

    /// <inheritdoc/>
    public override bool IsOnGameControls => true;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; } = [.. Passed, .. PlayInputs.Items.Select(item => new SchemeInput(item.Input, $"mapping_select_{item.Input}", []))];

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        PlayInputs.Pass(Passed, inputs, intents);
        foreach ((string input, GameAction chooses, _) in PlayInputs.Items)
            intents.Give(chooses, inputs[input]);
    }
}
