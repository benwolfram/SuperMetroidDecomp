namespace Engine.Input;

/// <summary>What one input of a control scheme is doing in an update: whether it is held, whether it was newly pressed, and, for a stick, how far it is pulled each way as a share of its reach, from -1 to 1, right and down being more.</summary>
public readonly record struct InputState(bool Held, bool Pressed, float X = 0, float Y = 0);

/// <summary>
/// One input of a control scheme: what the player puts buttons on, or a control on the screen gives. The scheme says which
/// it has, and is told of no others.
/// </summary>
/// <param name="Name">Its name, which the player's buttons for it are kept by, and a recording writes.</param>
/// <param name="Words">What the player knows it by: the name of some of the game's words, or the words themselves.</param>
/// <param name="Buttons">The buttons it has until the player chooses others, each as a binding writes it (<see cref="Core.Options.Bindings"/>).</param>
/// <param name="Fixed">
/// Whether it is always on <paramref name="Buttons"/>, which no player's binding changes: a button a controller has one of,
/// as the menus' L, R and SELECT are the controller's own (#5227). A controller that reports it wrongly is set right by its
/// layout (<see cref="ControllerInput"/>).
/// </param>
public sealed record SchemeInput(string Name, string Words, IReadOnlyList<string> Buttons, bool Fixed = false);

/// <summary>What each input of a control scheme is doing in an update, by name: one nothing was read for does nothing.</summary>
public sealed class SchemeInputs(IReadOnlyDictionary<string, InputState> states)
{
    /// <summary>What the input named <paramref name="name"/> is doing.</summary>
    public InputState this[string name] => states.GetValueOrDefault(name);
}

/// <summary>
/// The intents a control scheme answers in an update: each with whether it is held and newly pressed. One answered though
/// not held is told from one not answered at all (<see cref="GameInput.Answers"/>).
/// </summary>
public sealed class SchemeIntents
{
    private readonly HashSet<GameAction> _held = [], _pressed = [], _answered = [];

    /// <summary>The intents held.</summary>
    public IReadOnlySet<GameAction> Held => _held;

    /// <summary>The intents newly pressed.</summary>
    public IReadOnlySet<GameAction> Pressed => _pressed;

    /// <summary>Every intent answered, held or not.</summary>
    public IReadOnlySet<GameAction> Answered => _answered;

    /// <summary>Answers <paramref name="intent"/> as <paramref name="state"/> has it. Answered more than once, it is held where any answer holds it.</summary>
    public void Give(GameAction intent, InputState state)
    {
        _answered.Add(intent);
        if (state.Held)
            _held.Add(intent);
        if (state.Pressed)
            _pressed.Add(intent);
    }
}

/// <summary>
/// A way to play with the controls (#5088): it says which inputs it has, and each update turns what they are doing into
/// intents (<see cref="GameAction"/>), which is all that the rest of the game reads. It may keep state of its own from one
/// update to the next, and knows nothing of the game: not what the player has, nor where they stand. The game's own and a
/// mod's are the same to whatever reads them.
/// </summary>
public abstract class ControlScheme
{
    /// <summary>The folder of the assets tree mods' schemes are in, their data and their code: what is there changes how the game is asked, and nothing of play.</summary>
    public const string Folder = "controls";

    /// <summary>The scheme's name, which the settings choose it by and the player's buttons for it are kept under.</summary>
    public abstract string Name { get; }

    /// <summary>Its inputs, in the order the player is shown them.</summary>
    public abstract IReadOnlyList<SchemeInput> Inputs { get; }

    /// <summary>
    /// Whether its inputs are on the controls of the game's own controller, which the options have always kept
    /// (<see cref="Core.Options.Bindings"/>), and not on buttons kept for this scheme alone.
    /// </summary>
    public virtual bool IsOnGameControls => false;

    /// <summary>Whether it has an input named <paramref name="name"/>.</summary>
    public bool Has(string name) => Inputs.Any(input => input.Name == name);

    /// <summary>
    /// One update: answers in <paramref name="intents"/> what the player wants, by what <paramref name="inputs"/> are doing
    /// and the player's <paramref name="situation"/> as the update's input is read. Called once an update while the scheme
    /// is in use.
    /// </summary>
    public abstract void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents);

    /// <summary>
    /// The commands of an update of play (#5254): what the player intends by <paramref name="intents"/>, the scheme's
    /// answer with any other laid over it, in the player's <paramref name="situation"/> as their update begins and with
    /// the player's configuration, settled into what the player is to do. Asked once each played update, of the scheme
    /// play is in. A scheme each of whose intents is a command gives them as they are.
    /// </summary>
    public virtual GameInput Settle(GameInput intents, SchemeSituation situation) => intents;
}

/// <summary>A scheme each of whose inputs is the intent of its own name, as the menus' controls are.</summary>
public sealed class DirectScheme(string name, IReadOnlyList<SchemeInput> inputs) : ControlScheme
{
    /// <inheritdoc/>
    public override string Name => name;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => inputs;

    /// <inheritdoc/>
    public override bool IsOnGameControls => true;

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        foreach (SchemeInput input in Inputs)
            intents.Give(new GameAction(input.Name), inputs[input.Name]);
    }
}
