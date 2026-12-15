using Engine.Input;

namespace Game.Settings;

/// <summary>How the item chosen comes into Samus's hand, apart from the hands (<see cref="ItemHand"/>), which go over either.</summary>
public enum ItemChoice
{
    /// <summary>The cartridge's: what is chosen is in her hand, and an item's button no hand names toggles its item in and out of it.</summary>
    Toggle,

    /// <summary>The item chosen is in her hand only while ARM is held; the HUD shows the one chosen.</summary>
    Armed,
}

/// <summary>
/// A hand: while every action of <see cref="Held"/> is held, and she is in the morph ball or not as <see cref="Morphed"/>
/// asks (either where null), the first of <see cref="Items"/> she can select is in her hand in place of the one chosen,
/// which comes back as it is let go. A scheme's and the mods' hands are tried in turn, the first in force with an item she
/// can select counting. The Modern style's item buttons are hands, its data's, and a mod gives its own (<c>controls/controls.json</c>).
/// </summary>
public sealed record ItemHand(IReadOnlyList<GameAction> Held, bool? Morphed, IReadOnlyList<string> Items)
{
    /// <summary>
    /// The hand a mod's data gives, its actions checked against <paramref name="known"/> and its items against
    /// <paramref name="items"/>, the ones she can have in hand: a misspelt name is an error rather than a hand that silently never acts.
    /// </summary>
    /// <exception cref="InvalidDataException">It names an action or an item the game does not know, or holds no action or no item.</exception>
    public static ItemHand From(string name, Rebirth.Values.ItemHandData data, IReadOnlySet<string> known, IReadOnlySet<string> items)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(known);
        ArgumentNullException.ThrowIfNull(items);
        if (data.Held is not { Count: > 0 } || data.Items is not { Count: > 0 })
            throw new InvalidDataException($"The hand \"{name}\" needs an action held and an item to put in hand.");
        GameAction[] held = [.. data.Held.Select(action => known.Contains(action) ? new GameAction(action)
            : throw new InvalidDataException($"The hand \"{name}\" names the action \"{action}\", which the game does not know."))];
        string[] given = [.. data.Items.Select(item => items.Contains(item) ? item
            : throw new InvalidDataException($"The hand \"{name}\" names the item \"{item}\", which cannot be in her hand."))];
        return new(held, data.Morphed, given);
    }

    /// <summary>Whether it is in force: every action of <see cref="Held"/> held in <paramref name="input"/>, and she <paramref name="morphed"/> as it asks.</summary>
    public bool IsInForce(GameInput input, bool morphed)
    {
        ArgumentNullException.ThrowIfNull(input);
        return Held.All(input.IsHeld) && (Morphed is not { } asked || asked == morphed);
    }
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
/// A control scheme (#4295), a control style's (<see cref="Rebirth.Values.ControlSchemeData"/>): how the item chosen
/// comes into her hand (<see cref="Choice"/>), the hands that put others there while actions are held
/// (<see cref="Hands"/>), and the rules it lays over the input of play, in order (<see cref="Rules"/>).
/// <see cref="Name"/> names the words that teach it, such as an item's message's <c>_controls_gba</c>, and
/// <see cref="Words"/> the words that name it on the Controls page.
/// </summary>
public sealed record ControlScheme(string Name, string Words, ItemChoice Choice, IReadOnlyList<ItemHand> Hands, IReadOnlyList<InputRule> Rules)
{
    /// <summary>The input of play once each of the scheme's rules has been laid over it in turn.</summary>
    public GameInput Interprets(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        foreach (InputRule rule in Rules)
            input = rule.Apply(input);
        return input;
    }

    /// <summary>Whether <paramref name="action"/> does nothing in it at all: a rule in force always takes it away, so it has no row to bind.</summary>
    public bool Drops(GameAction action) =>
        Rules.Any(rule => rule.Held.Count == 0 && rule.NotHeld.Count == 0 && rule.Drops.Contains(action));

    /// <summary>Whether <paramref name="button"/> alone held puts an item in her hand, as each of the Modern style's item buttons does.</summary>
    public bool HandsOn(GameAction button) => Hands.Any(hand => hand.Held.Count == 1 && hand.Held[0] == button);
}
