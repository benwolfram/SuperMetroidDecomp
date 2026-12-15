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
/// One change a control scheme makes to the input of play before Samus reads it. Each is generic, naming the actions it
/// works on, so a scheme is made of them rather than written as code of its own.
/// </summary>
public abstract record InputRule
{
    /// <summary>The input as this rule leaves it.</summary>
    public abstract GameInput Apply(GameInput input);

    /// <summary>The action <paramref name="action"/> does nothing: it is neither held nor pressed.</summary>
    public static InputRule Drop(GameAction action) => new Dropped(action);

    /// <summary>The button <paramref name="button"/> held holds <paramref name="action"/>, and pressed presses it, beside itself.</summary>
    public static InputRule Gives(GameAction button, GameAction action) => new Giving(button, action);

    private sealed record Dropped(GameAction Action) : InputRule
    {
        public override GameInput Apply(GameInput input) => input.Without(Action);
    }

    private sealed record Giving(GameAction Button, GameAction Action) : InputRule
    {
        public override GameInput Apply(GameInput input)
        {
            bool held = input.IsHeld(Button), pressed = input.WasPressed(Button);
            return held || pressed ? input.With(held ? [Action] : [], pressed ? [Action] : []) : input;
        }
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
