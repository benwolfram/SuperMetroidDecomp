using Engine.Configuration;
using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// CLASSIC (#4295): the cartridge's controls, on the controls of its own controller, and beside its item select a button for
/// each item that chooses it, or, chosen already, puts it away. With none of those bound, play is the cartridge's, which is
/// what TAS SYNC, the title's demos and the recorded movies go by.
/// </summary>
/// <param name="configuration">The player's configuration.</param>
/// <param name="mapping">The player's buttons for the schemes' inputs.</param>
public sealed class ClassicScheme(IConfiguration configuration, InputMapping mapping) : SamusScheme(configuration, mapping)
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "CLASSIC";

    private static readonly IReadOnlyList<SchemeInput> Passed =
        [.. PlayInputs.Moves, PlayInputs.OfPlay("mapping_item_select", Actions.ItemSelect), PlayInputs.OfPlay("mapping_item_cancel", Actions.ItemCancel), .. PlayInputs.Angles];

    /// <summary>Its inputs, in the order the player is shown them: the cartridge's controller's, and a button for each item.</summary>
    public static IReadOnlyList<SchemeInput> AllInputs { get; } = [.. Passed, .. PlayInputs.Items.Select(item => new SchemeInput(item.Input, $"mapping_select_{item.Input}", []))];

    /// <inheritdoc/>
    public override string Name => Called;

    /// <inheritdoc/>
    public override bool IsOnGameControls => true;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => AllInputs;

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents) => Answer(inputs, intents);

    /// <summary>CLASSIC's answer to what its inputs are doing: each the intent of its own, and an item's button its choice. The touch screen's CLASSIC answers so too.</summary>
    public static void Answer(SchemeInputs inputs, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        PlayInputs.Pass(Passed, inputs, intents);
        foreach ((string input, GameAction chooses, _) in PlayInputs.Items)
            intents.Give(chooses, inputs[input]);
    }
}
