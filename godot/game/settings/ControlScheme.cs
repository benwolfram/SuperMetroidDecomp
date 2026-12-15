using Engine.Input;

namespace Game.Settings;

/// <summary>How an item comes into Samus's hand.</summary>
public enum ItemChoice
{
    /// <summary>The cartridge's: what is chosen is in her hand, and an item's button toggles its item in and out of it.</summary>
    Toggle,

    /// <summary>The item chosen is in her hand only while ARM is held; the HUD shows the one chosen.</summary>
    Armed,

    /// <summary>An item's button held puts its item in her hand, and as it is let go what was there before comes back.</summary>
    Held,
}

/// <summary>
/// One change a control scheme makes to the input of play before Samus reads it: while every action of
/// <see cref="Held"/> is held and none of <see cref="NotHeld"/>, the actions of <see cref="Gives"/> are held too, and
/// pressed on an update one of <see cref="Held"/> was (a press counting as held toward it); then the actions of <see cref="Drops"/> are taken away. It names
/// the actions it works on, so a scheme, the game's or a mod's (<c>controls/controls.json</c>), is made of rules rather
/// than written as code of its own. With nothing held asked for it is in force always.
/// </summary>
public sealed record InputRule(IReadOnlyList<GameAction> Held, IReadOnlyList<GameAction> NotHeld,
    IReadOnlyList<GameAction> Gives, IReadOnlyList<GameAction> Drops)
{
    /// <summary>The action <paramref name="action"/> does nothing: it is neither held nor pressed.</summary>
    public static InputRule Drop(GameAction action) => new([], [], [], [action]);

    /// <summary>The button <paramref name="button"/> held holds <paramref name="action"/>, and pressed presses it, beside itself.</summary>
    public static InputRule Maps(GameAction button, GameAction action) => new([button], [], [action], []);

    /// <summary>
    /// The rule a mod's data gives, its actions checked against <paramref name="known"/>, the actions the game reads: one
    /// it does not would do nothing, so a misspelt name is an error rather than a rule that silently never acts.
    /// </summary>
    /// <exception cref="InvalidDataException">It names an action the game does not know.</exception>
    public static InputRule From(string name, Rebirth.Values.InputRuleData data, IReadOnlySet<string> known)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(known);
        GameAction[] Actions(List<string>? names) => [.. (names ?? []).Select(action => known.Contains(action) ? new GameAction(action)
            : throw new InvalidDataException($"The input rule \"{name}\" names the action \"{action}\", which the game does not know."))];
        return new(Actions(data.Held), Actions(data.NotHeld), Actions(data.Gives), Actions(data.Drops));
    }

    /// <summary>The input as this rule leaves it.</summary>
    public GameInput Apply(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        // An action pressed counts as held toward it, as a press too short to be held still is one.
        if (!Held.All(action => input.IsHeld(action) || input.WasPressed(action)) || NotHeld.Any(input.IsHeld))
            return input;
        if (Gives.Count > 0)
            input = input.With(Held.All(input.IsHeld) ? Gives : [], Held.Any(input.WasPressed) ? Gives : []);
        foreach (GameAction action in Drops)
            input = input.Without(action);
        return input;
    }
}

/// <summary>
/// A control scheme (#4295): how an item comes into her hand (<see cref="Choice"/>) and the rules it lays over the input
/// of play, in order (<see cref="Rules"/>). <see cref="Name"/> names the words that teach it, such as an item's
/// message's <c>_controls_gba</c>.
/// </summary>
public sealed record ControlScheme(string Name, ItemChoice Choice, IReadOnlyList<InputRule> Rules)
{
    /// <summary>The input of play once each of the scheme's rules has been laid over it in turn.</summary>
    public GameInput Interprets(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        foreach (InputRule rule in Rules)
            input = rule.Apply(input);
        return input;
    }
}
