using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Schemes;
using Godot;

namespace Game.Menus;

/// <summary>
/// How buttons are put on a control scheme's inputs (#4294, #5088): used by the options menu's Mapping page for the scheme
/// played with and, where play is held to the cartridge's, by the cartridge's own page of buttons for CLASSIC. With the mark
/// on an input's row the next button pressed becomes that row's. CLASSIC goes by the cartridge's controller settings: a
/// button of one of the cartridge's controls puts the row's action of play on that control, the action that was there taking
/// the one it leaves, and any other button becomes the button of the control the row's action is on; an item's input
/// (#4295) and each of the player's directions (#4747) has a control of its own, which takes any button: one of a
/// cartridge's control's the control gives up (#4457), and one another control of its own has that one gives up. Every other
/// scheme's inputs each take any button, which another of its inputs that has it gives up. Start keeps its button; so do the
/// menus' directions, on the cartridge's own page, which the cartridge's are. Putting the standard buttons back puts every
/// input back as a new player has it.
/// </summary>
public sealed class ButtonMapping
{
    private readonly GameSession _session;

    /// <summary>The scheme whose inputs are bound, as it is now: the player may change it while the menu that binds them is shown.</summary>
    private readonly Func<ControlScheme> _scheme;

    /// <summary>Whether the menus' directions keep their buttons, as on the cartridge's own page of buttons.</summary>
    private readonly bool _keepsMenuDirections;

    /// <summary>The axes that read as pushed as the page of buttons was come to, each as a binding writes it: they rest there, and are no press.</summary>
    private readonly HashSet<string> _restingAxes = [];

    /// <summary>Whether the last key or button pressed was a controller's.</summary>
    private bool _onController;

    /// <summary>
    /// The mapping of <paramref name="session"/>'s options for the inputs of <paramref name="scheme"/>; one that gives no row a
    /// button of the menus' directions where <paramref name="keepsMenuDirections"/>, as the cartridge's own page of buttons,
    /// whose rows take a press at once.
    /// </summary>
    public ButtonMapping(GameSession session, Func<ControlScheme> scheme, bool keepsMenuDirections)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(scheme);
        _session = session;
        _scheme = scheme;
        _keepsMenuDirections = keepsMenuDirections;
    }

    /// <summary>Whether a button has been bound, or the standard ones put back, which the options keep.</summary>
    public bool Changed { get; private set; }

    /// <summary>The cartridge's controls, which the actions of play share out between them.</summary>
    private static IReadOnlyList<string> PlayControls => Controls.All;

    private static IReadOnlyList<string> PlayActions => [.. Actions.Play.Select(action => action.Name)];

    /// <summary>The controls of their own that CLASSIC's items and the player's directions are on.</summary>
    private static IReadOnlyList<string> OwnControls => [.. PlayInputs.Items.Select(item => item.Input), .. DirectionControls];

    /// <summary>The controls the player's directions are on, each its own.</summary>
    private static IReadOnlyList<string> DirectionControls => [.. GameAction.Directions.Select(direction => direction.Name)];

    /// <summary>The Mapping page's rows: the inputs of the scheme, each with the words the player knows it by.</summary>
    public IReadOnlyList<(string Words, string Input)> Rows =>
        [.. _scheme().Inputs.Select(input => (_session.Text.Find(input.Words) ?? input.Words, input.Name))];

    /// <summary>Takes note of which device the player is on: whichever they last pressed a key or a button of.</summary>
    public void NoteDevice(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.ButtonsPressed.LastOrDefault(button => !button.StartsWith("axis:", StringComparison.Ordinal)) is { } last)
            _onController = !last.StartsWith("key:", StringComparison.Ordinal);
    }

    /// <summary>Takes note, as a page of buttons is come to, of the axes that rest past their mark there.</summary>
    public void BeginTaking()
    {
        _restingAxes.Clear();
        var read = new ControllerInput(_session.Options);
        foreach (int controller in Controllers.Read())
        {
            for (int axis = 0; axis < ControllerInput.Axes; axis++)
            {
                float pushed = read.GetJoyAxis(controller, axis);
                if (Math.Abs(pushed) >= Options.AxisPressed)
                    _restingAxes.Add(Options.AxisButton(axis, pushed > 0));
            }
        }
    }

    /// <summary>
    /// The button pressed this update, as it comes from the device: a key, a controller's button, or a controller's
    /// axis pushed, which is how a trigger and some pads' shoulder buttons reach the game; the last of the update's, as
    /// each takes the place of the one before; an axis that rests pushed is no press. None if there is none.
    /// </summary>
    public string? Pressed(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.ButtonsPressed.LastOrDefault(button => !_restingAxes.Contains(button));
    }

    /// <summary>The button of the input <paramref name="input"/>, as a row names it: of the device the player is on where it has one of each.</summary>
    public string ButtonOf(string input) => NameOf(_session.Options, _session.Text, _session.Schemes.Mapping.ButtonsOf(_scheme(), input), _onController);

    /// <summary>
    /// The one of <paramref name="buttons"/> the Mapping page names: a controller's where <paramref name="onController"/> and
    /// there is one, a key's where not and there is one, else whichever there is; NONE where there is none. Words are in
    /// <paramref name="text"/>.
    /// </summary>
    public static string NameOf(Options options, GameText text, IReadOnlyList<string> buttons, bool onController)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(buttons);
        if (buttons.Count == 0)
            return text.Get("mapping_none");
        FaceLabels labels = Controllers.Held is int controller ? ControllerInput.LabelsOf(options, controller) : FaceLabels.Xbox;
        return Named(text, buttons.FirstOrDefault(button => button.StartsWith("key:", StringComparison.Ordinal) != onController) ?? buttons[0], labels);
    }

    /// <summary>
    /// Makes <paramref name="pressed"/> the button of the input <paramref name="input"/>'s row, and says whether the row took
    /// it: a button of Start it does not, nor one of the menus' directions where they keep theirs.
    /// </summary>
    public bool Bind(string input, string pressed)
    {
        ArgumentException.ThrowIfNullOrEmpty(pressed);
        Options options = _session.Options;
        if (KeptButtons().Contains(pressed))
            return false;
        Changed = true;
        if (!_scheme().IsOnGameControls)
        {
            Dictionary<string, List<string>> kept = _session.Schemes.Mapping.Kept(_scheme());
            foreach (List<string> buttons in kept.Values)
                buttons.Remove(pressed);
            kept[input] = [pressed];
            return true;
        }

        string? playControl = PlayControls.FirstOrDefault(control => (options.Bindings.GetValueOrDefault(control) ?? []).Contains(pressed));
        if (PlayActions.Contains(input))
        {
            if (playControl is not null)
            {
                options.PutOn(input, playControl, PlayActions);
            }
            else
            {
                LetGo(pressed);
                options.Bindings[options.ControlOf(input)] = [pressed];
            }
        }
        else
        {
            // An item button or a direction takes the button pressed from whichever control has it, a cartridge's
            // control too: on a controller each of its buttons is one of theirs (#4457).
            if (playControl is not null)
                options.Bindings[playControl] = [.. options.Bindings[playControl].Where(button => button != pressed)];
            LetGo(pressed);
            options.Bindings[input] = [pressed];
        }

        return true;
    }

    /// <summary>
    /// Puts back every control as a new player has it: each action of play on the control a new file has it on, with
    /// the standard button of the device the player is on, the items' with none and the directions with all of theirs, the
    /// keys', the D-pad's and the stick's; and, for a scheme that is not CLASSIC, each input with the scheme's standard buttons.
    /// </summary>
    public void Reset()
    {
        Changed = true;
        if (!_scheme().IsOnGameControls)
        {
            _session.Schemes.Mapping.Restore(_scheme());
            return;
        }

        Options options = _session.Options;
        foreach ((string action, string control) in _session.Definition.StandardControls)
            options.Controls[action] = control;
        options.RestoreBindings(PlayControls, _session.Definition.StandardBindings);
        options.KeepOneButton(PlayControls, _onController);
        foreach (string control in OwnControls)
            options.Bindings.Remove(control);
        options.RestoreBindings(DirectionControls, _session.Definition.StandardBindings);
    }

    /// <summary>
    /// Leaves each of the cartridge's controls one button, as its page of buttons shows them: a control that still has
    /// its standard two, a key and a controller's, keeps the one of the device the player is on.
    /// </summary>
    public void KeepOneButton() => _session.Options.KeepOneButton(PlayControls, _onController);

    /// <summary>
    /// A button as a row names it: a key by its name; a controller's face button by what is printed on it, as a controller
    /// labelled <paramref name="labels"/> prints it (<see cref="FaceButtons.GlyphOf"/>), Xbox's coloured letters by their letters; any other as PAD and its number;
    /// an axis as AXIS, its number and its way. A face button bound before #4896 (<see cref="Options.IsOldFaceButton"/>)
    /// is named nothing: the row is blank until the player binds it again, though the button still gives the control.
    /// </summary>
    private static string Named(GameText text, string button, FaceLabels labels)
    {
        string[] parts = button.Split(':', 2);
        return parts[0] switch
        {
            "key" => parts[1].ToUpperInvariant(),
            "face" when Options.FacePlaceOf(button) is int place
                && FaceButtons.GlyphOf(labels == FaceLabels.XboxColoured ? FaceLabels.Xbox : labels, place) is { } face => face.Length == 1 ? face.ToUpperInvariant() : text.Get($"mapping_{face}"),
            "pad" when Options.IsOldFaceButton(button) => "",
            "pad" => text.Get("mapping_pad", ("number", parts[1])),
            "axis" => text.Get("mapping_axis", ("number", parts[1])),
            "printed" => Named(text, FaceButtons.MenuButton(button == InputMapping.PrintedConfirm ? GameAction.Confirm : GameAction.Cancel, labels)!, labels),
            _ => throw new InvalidDataException($"The binding \"{button}\" is not a key's, a controller button's or an axis's."),
        };
    }

    /// <summary>
    /// The buttons no row can be given: Start's, and where they keep theirs, those that move about the menus, which the
    /// cartridge's page keeps as they are.
    /// </summary>
    private HashSet<string> KeptButtons()
    {
        IEnumerable<GameAction> kept = _keepsMenuDirections
            ? [GameAction.Pause, GameAction.MenuUp, GameAction.MenuDown, GameAction.MenuLeft, GameAction.MenuRight]
            : [GameAction.Pause];
        return [.. kept.SelectMany(action => _session.Options.ButtonsOf(action.Name))];
    }

    /// <summary>Takes <paramref name="pressed"/> off every control of its own that has it, so that no two give one button.</summary>
    private void LetGo(string pressed)
    {
        foreach (string control in OwnControls)
        {
            if (_session.Options.Bindings.TryGetValue(control, out List<string>? bound))
                bound.Remove(pressed);
        }
    }
}
