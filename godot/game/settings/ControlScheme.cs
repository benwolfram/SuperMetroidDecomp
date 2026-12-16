using Engine.Shared;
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
/// than written as code of its own. With nothing held asked for it is in force always. Where <see cref="OnGround"/> or
/// <see cref="Morphed"/> is given it is in force only while Samus is as it asks; a rule that <see cref="Latches"/> turns
/// on and off with each press of <see cref="Held"/> (<see cref="Rebirth.Values.InputRuleData.Latches"/>), the latch kept
/// under <see cref="Name"/> in <see cref="InputPlay"/>.
/// </summary>
public sealed record InputRule(IReadOnlyList<GameAction> Held, IReadOnlyList<GameAction> NotHeld,
    IReadOnlyList<GameAction> Gives, IReadOnlyList<GameAction> Drops, string Name = "", bool Latches = false,
    bool? OnGround = null, bool? Morphed = null)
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
        if (data.Latches == true && data.Held is not { Count: > 0 })
            throw new InvalidDataException($"The input rule \"{name}\" latches, so it needs an action held to turn it on and off.");
        return new(Actions(data.Held), Actions(data.NotHeld), Actions(data.Gives), Actions(data.Drops), name, data.Latches == true, data.OnGround, data.Morphed);
    }

    /// <summary>The input as this rule leaves it, Samus and the latches as <paramref name="play"/> has them.</summary>
    public GameInput Apply(GameInput input, InputPlay play)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(play);
        bool asked = (OnGround is not { } ground || ground == play.OnGround) && (Morphed is not { } ball || ball == play.Morphed);
        if (Latches)
            return Latch(input, play, asked);
        if (!asked)
            return input;
        // An action pressed counts as held toward it, as a press too short to be held still is one.
        if (!Held.All(action => input.IsHeld(action) || input.WasPressed(action)) || NotHeld.Any(input.IsHeld))
            return input;
        if (Gives.Count > 0)
            input = input.With(Held.All(input.IsHeld) ? Gives : [], Held.Any(input.WasPressed) ? Gives : []);
        foreach (GameAction action in Drops)
            input = input.Without(action);
        return input;
    }

    /// <summary>
    /// A latching rule's turn: a press of all of <see cref="Held"/>, with none of <see cref="NotHeld"/> held and Samus as
    /// it asks (<paramref name="asked"/>), turns it on or off; then, on, its held and given actions are held, pressed on the
    /// update it turned on, and its drops taken away, and off, its held actions are taken away.
    /// </summary>
    private GameInput Latch(GameInput input, InputPlay play, bool asked)
    {
        bool turned = asked && Held.All(action => input.IsHeld(action) || input.WasPressed(action)) && Held.Any(input.WasPressed) && !NotHeld.Any(input.IsHeld);
        bool on = play.Latched.Contains(Name) != turned;
        if (turned && !play.Latched.Remove(Name))
            play.Latched.Add(Name);
        foreach (GameAction action in Held)
            input = input.Without(action);
        if (!on)
            return input;
        GameAction[] holds = [.. Held, .. Gives];
        input = input.With(holds, turned ? holds : []);
        foreach (GameAction action in Drops)
            input = input.Without(action);
        return input;
    }
}

/// <summary>
/// What the rules over the input of play read beside it (<see cref="InputRule"/>): whether Samus stands on the ground
/// and whether she is in the morph ball, as her last update left her, and the latching rules turned on, by name, which
/// last the session. Each update the game sets where she is before the rules are laid.
/// </summary>
public sealed class InputPlay
{
    /// <summary>Whether she stands on the ground.</summary>
    public bool OnGround { get; set; } = true;

    /// <summary>Whether she is in the morph ball.</summary>
    public bool Morphed { get; set; }

    /// <summary>The names of the latching rules turned on.</summary>
    public HashSet<string> Latched { get; } = new(StringComparer.Ordinal);
}

/// <summary>
/// A control scheme (#4295), a control style's (<see cref="Rebirth.Values.ControlSchemeData"/>): how the item chosen
/// comes into her hand (<see cref="Choice"/>), the hands that put others there while actions are held
/// (<see cref="Hands"/>), and the rules it lays over the input of play, in order (<see cref="Rules"/>).
/// <see cref="Name"/> names the words that teach it, such as an item's message's <c>_controls_gba</c>, and
/// <see cref="Words"/> the words that name it on the Controls page. Its free aim (<see cref="Aim"/>), where it has one,
/// lets Samus aim at any angle while she stands still.
/// </summary>
public sealed record ControlScheme(string Name, string Words, ItemChoice Choice, IReadOnlyList<ItemHand> Hands, IReadOnlyList<InputRule> Rules, FreeAim? Aim = null)
{
    /// <summary>The input of play once each of the scheme's rules has been laid over it in turn, Samus and the latches as <paramref name="play"/> has them (standing, out of the ball, none on, where none is given).</summary>
    public GameInput Interprets(GameInput input, InputPlay? play = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        play ??= new InputPlay();
        foreach (InputRule rule in Rules)
            input = rule.Apply(input, play);
        return input;
    }

    /// <summary>Whether <paramref name="action"/> does nothing in it at all: a rule in force always takes it away, so it has no row to bind.</summary>
    public bool Drops(GameAction action) =>
        Rules.Any(rule => rule.Held.Count == 0 && rule.NotHeld.Count == 0 && rule.OnGround is null && rule.Morphed is null && rule.Drops.Contains(action));

    /// <summary>Whether <paramref name="button"/> alone held puts an item in her hand, as each of the Modern style's item buttons does.</summary>
    public bool HandsOn(GameAction button) => Hands.Any(hand => hand.Held.Count == 1 && hand.Held[0] == button);
}

/// <summary>
/// A control style's free aim (<see cref="Rebirth.Values.FreeAimData"/>): while every action of <see cref="Held"/> is
/// held and Samus stands on the ground, out of the morph ball, her aim is an angle in 256ths of a turn (<see cref="Turns"/>),
/// 0 to the right and a quarter turn straight down, which <see cref="Up"/>, <see cref="Down"/>, <see cref="Left"/> and
/// <see cref="Right"/> turn toward their way by <see cref="TurnPerUpdate"/> each update, and a stick of <see cref="LeftStick"/> or <see cref="RightStick"/>
/// pushed sets at once. It reaches only where her arm does standing, her body leaning past her lowest pose: from halfway
/// between diagonally down and straight down on one side, up through straight up, to the same on the other (<see cref="Reachable"/>).
/// </summary>
public sealed record FreeAim(IReadOnlyList<GameAction> Held, GameAction Up, GameAction Down, GameAction Left, GameAction Right, int TurnPerUpdate, bool Sight, bool LeftStick = false, bool RightStick = false)
{
    /// <summary>Past diagonally down to the right by her body's lean, the lowest she aims on that side.</summary>
    private const int LowRight = 3 * Turns.PerTurn / 16;

    /// <summary>Past diagonally down to the left by her body's lean, the lowest she aims on that side.</summary>
    private const int LowLeft = 5 * Turns.PerTurn / 16;

    /// <summary>The free aim a style's data gives, its actions checked against <paramref name="known"/>.</summary>
    /// <exception cref="InvalidDataException">It names an action the game does not know, holds none, or turns by other than 1 through 64.</exception>
    public static FreeAim From(string style, Rebirth.Values.FreeAimData data, IReadOnlySet<string> known)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(known);
        GameAction Known(string? name, string standard)
        {
            string action = name ?? standard;
            return known.Contains(action) ? new GameAction(action)
                : throw new InvalidDataException($"The control style \"{style}\"'s free aim names the action \"{action}\", which the game does not know.");
        }

        if (data.Held is not { Count: > 0 })
            throw new InvalidDataException($"The control style \"{style}\"'s free aim needs an action held.");
        int turn = data.TurnPerUpdate ?? 2;
        if (turn is < 1 or > Turns.PerTurn / 4)
            throw new InvalidDataException($"The control style \"{style}\"'s free aim turns by {turn}, not 1 through {Turns.PerTurn / 4}.");
        foreach (string stick in data.Sticks ?? [])
        {
            if (stick is not ("left" or "right"))
                throw new InvalidDataException($"The control style \"{style}\"'s free aim names the stick \"{stick}\", not left or right.");
        }

        return new([.. data.Held.Select(action => Known(action, action))], Known(data.Up, "up"), Known(data.Down, "down"),
            Known(data.Left, "left"), Known(data.Right, "right"), turn, data.Sight ?? true,
            data.Sticks?.Contains("left") == true, data.Sticks?.Contains("right") == true);
    }

    /// <summary>Whether every action of <see cref="Held"/> is held in <paramref name="input"/>.</summary>
    public bool IsHeld(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return Held.All(input.IsHeld);
    }

    /// <summary>
    /// The angle <paramref name="angle"/> as <paramref name="input"/> moves it in one update: where a stick of
    /// <see cref="LeftStick"/> or <see cref="RightStick"/> is pushed, half the way (and at least a 256th) to the angle it
    /// points along, so a flick swings her arm over a few updates and settles where pushed, the left stick before the right; else turned
    /// toward the way held by <see cref="TurnPerUpdate"/> and no further than that way, over the top, never through
    /// straight down; as it is where nothing is held, or the ways held cancel. Always within <see cref="Reachable"/>;
    /// straight down from straight up goes to the side <paramref name="facesRight"/> says she faces.
    /// </summary>
    public int Turned(int angle, GameInput input, bool facesRight)
    {
        ArgumentNullException.ThrowIfNull(input);
        // Measured along her reach from as low as she aims on the left, over the top, to the same on the right.
        int at = Turns.Wrap(angle - LowLeft);
        int Toward(int target) => Turns.Wrap(Reachable(target, angle, facesRight) - LowLeft) - at;
        (int X, int Y)? pushed = LeftStick && input.Sticks.Left != default ? input.Sticks.Left
            : RightStick && input.Sticks.Right != default ? input.Sticks.Right
            : null;
        if (pushed is { } stick)
        {
            int left = Toward(AngleOf(stick));
            return Turns.Wrap(angle + ((left + Math.Sign(left)) / 2));
        }

        int across = (input.IsHeld(Right) ? 1 : 0) - (input.IsHeld(Left) ? 1 : 0);
        int down = (input.IsHeld(Down) ? 1 : 0) - (input.IsHeld(Up) ? 1 : 0);
        if (across == 0 && down == 0)
            return angle;
        return Turns.Wrap(angle + Math.Clamp(Toward(AngleOf(across, down)), -TurnPerUpdate, TurnPerUpdate));
    }

    /// <summary>
    /// <paramref name="angle"/> where she can aim it standing, from diagonally down on one side up and over to diagonally
    /// down on the other; else the low diagonal nearest it, on the side <paramref name="from"/> lies where it is straight
    /// down, or the side she faces (<paramref name="facesRight"/>) where that is straight up too.
    /// </summary>
    public static int Reachable(int angle, int from, bool facesRight)
    {
        angle = Turns.Wrap(angle);
        return angle <= LowRight || angle >= LowLeft ? angle
            : angle < Turns.PerTurn / 4 ? LowRight
            : angle > Turns.PerTurn / 4 ? LowLeft
            : Along(from).Across is int across and not 0 ? (across > 0 ? LowRight : LowLeft)
            : facesRight ? LowRight : LowLeft;
    }

    /// <summary>The angle of the way one step <paramref name="across"/> and one <paramref name="down"/>, each -1, 0 or 1, not both 0.</summary>
    public static int AngleOf(int across, int down) => (across, down) switch
    {
        (1, 0) => 0,
        (1, 1) => Turns.PerTurn / 8,
        (0, 1) => Turns.PerTurn / 4,
        (-1, 1) => 3 * Turns.PerTurn / 8,
        (-1, 0) => Turns.PerTurn / 2,
        (-1, -1) => 5 * Turns.PerTurn / 8,
        (0, -1) => 3 * Turns.PerTurn / 4,
        (1, -1) => 7 * Turns.PerTurn / 8,
        _ => throw new ArgumentOutOfRangeException(nameof(across), $"No way is {across} across and {down} down."),
    };

    /// <summary>
    /// The angle of the way <paramref name="way"/> points, across and down, not (0, 0): of the 256 steps of a turn the one
    /// whose way (<see cref="Along"/>) lies nearest it, in whole numbers alone, so the same on every machine.
    /// </summary>
    public static int AngleOf((int X, int Y) way)
    {
        if (way == default)
            throw new ArgumentOutOfRangeException(nameof(way), "A way of nothing points nowhere.");
        int best = 0;
        long bestApart = long.MaxValue;
        for (int angle = 0; angle < Turns.PerTurn; angle++)
        {
            (int across, int down) = Along(angle);
            // Facing the same side (the dot positive), the least crossing (cross product) is the nearest.
            long dot = ((long)across * way.X) + ((long)down * way.Y);
            long apart = Math.Abs(((long)across * way.Y) - ((long)down * way.X));
            if (dot > 0 && apart < bestApart)
                (best, bestApart) = (angle, apart);
        }

        return best;
    }

    /// <summary>The way along <paramref name="angle"/> as 256ths of a step across and down, from its cosine and its sine.</summary>
    public static (int Across, int Down) Along(int angle) => (Turns.CoarseSine(angle + (Turns.PerTurn / 4)), Turns.CoarseSine(angle));
}
