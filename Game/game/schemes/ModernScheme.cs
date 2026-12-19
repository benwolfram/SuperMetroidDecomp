using Engine.Configuration;
using Engine.Input;

namespace Game.Schemes;

/// <summary>MODERN (#4295): each item on a button of its own that uses it at once, and so nothing to cycle through: it has no item select and no item cancel (#4455, #4456).</summary>
/// <param name="configuration">The player's configuration.</param>
public sealed class ModernScheme(IConfiguration configuration) : SamusScheme(configuration)
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "MODERN";

    private static readonly IReadOnlyList<SchemeInput> Passed = [.. PlayInputs.Moves, .. PlayInputs.Angles];

    /// <summary>Its inputs, in the order the player is shown them.</summary>
    public static IReadOnlyList<SchemeInput> AllInputs { get; } = [.. Passed, .. PlayInputs.Items.Select(item => new SchemeInput(item.Input, $"mapping_{item.Input}", []))];

    /// <inheritdoc/>
    public override string Name => Called;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => AllInputs;

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        PlayInputs.Pass(Passed, inputs, intents);
        foreach ((string input, _, GameAction uses) in PlayInputs.Items)
            intents.Give(uses, inputs[input]);
    }
}
