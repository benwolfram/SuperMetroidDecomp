using Engine.Core;

namespace Engine.Input;

/// <summary>
/// The control schemes a session is played with (#5088): the one play goes by (<see cref="Play"/>) and the menus' own
/// (<see cref="Menus"/>), which are read side by side. Each update they turn what the player did into what they want
/// (<see cref="IntentsOf"/>). It is the fourth of the layers input passes through: the devices
/// (<see cref="DeviceInputSource"/>), a device's layout (<see cref="ControllerInput"/>), the player's buttons
/// (<see cref="InputMapping"/>), the schemes, and whatever reads what they answer (<see cref="GameInput"/>).
/// </summary>
public sealed class ControlSchemes(GameSession session)
{
    /// <summary>The scheme play is in this update (<see cref="BeginUpdate"/>), which settles its commands; none between updates.</summary>
    private ControlScheme? _playing;

    /// <summary>The player's buttons for the schemes' inputs.</summary>
    public InputMapping Mapping { get; } = new(session.Options);

    /// <summary>
    /// The scheme play goes by now: the one the game says, or its first, which is its own, while a mod's failure is told of,
    /// so that no mod's code is needed to leave the screen that tells of it.
    /// </summary>
    public ControlScheme Play => session.Mode.IsOnGameControls ? session.Definition.FirstScheme(session) : session.Definition.SchemeOfPlay(session);

    /// <summary>The menus' own scheme, which answers each of the menus' intents that <see cref="Play"/> has no input for.</summary>
    public ControlScheme Menus => session.Definition.MenuScheme;

    /// <summary>The inputs of the menus' scheme that are read: those <paramref name="play"/> has none of the same name for.</summary>
    private IEnumerable<SchemeInput> MenuInputs(ControlScheme play) => Menus.Inputs.Where(input => !play.Has(input.Name));

    /// <summary>The inputs read now that any of <paramref name="buttons"/> gives, by name.</summary>
    public IReadOnlySet<string> InputsGivenBy(IReadOnlySet<string> buttons)
    {
        ArgumentNullException.ThrowIfNull(buttons);
        ControlScheme play = Play;
        HashSet<string> given =
        [
            .. play.Inputs.Where(input => Mapping.ButtonsOf(play, input.Name).Any(buttons.Contains)).Select(input => input.Name),
            .. MenuInputs(play).Where(input => Mapping.MenuButtonsOf(play, Menus, input.Name).Any(buttons.Contains)).Select(input => input.Name),
        ];
        return given;
    }

    /// <summary>What the player wants in an update, by what they did in it (<paramref name="sample"/>). Called once an update.</summary>
    public GameInput IntentsOf(InputSample sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        var states = sample.Down.Union(sample.Pressed).ToDictionary(name => name, name => new InputState(sample.Down.Contains(name), sample.Pressed.Contains(name)));
        var inputs = new SchemeInputs(states);
        var intents = new SchemeIntents();
        ControlScheme play = _playing = Play;
        SchemeSituation situation = session.Definition.SituationOf(session);
        play.Step(inputs, situation, intents);

        // The menus' scheme is told nothing of an input the other has of the same name: the intent is that one's to answer.
        Menus.Step(new SchemeInputs(MenuInputs(play).ToDictionary(input => input.Name, input => inputs[input.Name])), situation, intents);
        return new GameInput(intents, session.Definition.Manners, sample.ButtonsPressed, sample.Pointer, sample.Touches);
    }

    /// <summary>
    /// The commands of an update of play (#5254): <paramref name="intents"/>, read of the player and any other laid over
    /// them, as the scheme play is in settles them in the player's situation as their update begins.
    /// </summary>
    /// <remarks>
    /// The scheme is the one play is in as the update began (<see cref="BeginUpdate"/>), which mods laid since have not
    /// changed.
    /// </remarks>
    /// <exception cref="InvalidOperationException">No update has begun.</exception>
    public GameInput CommandsOf(GameInput intents)
    {
        ArgumentNullException.ThrowIfNull(intents);
        ControlScheme playing = _playing ?? throw new InvalidOperationException("The commands of an update are asked for before it has begun.");
        return playing.Settle(intents, session.Definition.SituationOf(session));
    }

    /// <summary>
    /// The update begins: the scheme play is in, which settles its commands, is the one that read its input, or else the
    /// one play is in now, read here.
    /// </summary>
    public void BeginUpdate() => _playing ??= Play;

    /// <summary>The update is over: the scheme that read its input is forgotten.</summary>
    public void EndUpdate() => _playing = null;
}
