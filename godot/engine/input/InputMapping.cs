using Engine.Core;
using Godot;

namespace Engine.Input;

/// <summary>
/// The player's buttons for the inputs of the control schemes: the third of the layers input passes through
/// (<see cref="ControlSchemes"/>). A scheme on the controls of the game's own controller has the buttons the options keep for
/// those (<see cref="Options.Bindings"/>); each other scheme has buttons of its own, kept by its name
/// (<see cref="Options.SchemeBindings"/>). A scheme first used has, for each input the game's own controls have too, the
/// buttons the player has on that, and for the rest its own standard ones, but for a button another of its inputs has. What is
/// kept for an input it no longer has, as an earlier version of a mod's may have had, holds no button back.
/// </summary>
public sealed class InputMapping(Options options)
{
    /// <summary>The button a controller prints as the one the menus confirm on, and the one they go back on, wherever each lies (<see cref="FaceButtons.MenuButton"/>).</summary>
    public const string PrintedConfirm = "printed:confirm", PrintedCancel = "printed:cancel";

    /// <summary>Each key's binding as it has been checked, as the devices write it.</summary>
    private readonly Dictionary<string, string> _checked = new(StringComparer.Ordinal);

    /// <summary>The buttons that give <paramref name="scheme"/>'s input <paramref name="input"/>: a fixed one's own (<see cref="SchemeInput.Fixed"/>), or else the player's.</summary>
    /// <exception cref="InvalidDataException">A binding is not written in a way that can be read.</exception>
    public IReadOnlyList<string> ButtonsOf(ControlScheme scheme, string input)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        if (scheme.Inputs.FirstOrDefault(each => each.Name == input) is { Fixed: true } fixedInput)
            return [.. fixedInput.Buttons.Select(Checked)];
        return scheme.IsOnGameControls ? OnGameControls(input) : [.. Kept(scheme)[input].Select(Checked)];
    }

    /// <summary>
    /// The buttons that give the menus' input <paramref name="input"/> while play goes by <paramref name="play"/>: for one of
    /// the menus' directions, the ones it always has and those of the player's same direction in that scheme (#4747).
    /// </summary>
    public IReadOnlyList<string> MenuButtonsOf(ControlScheme play, ControlScheme menus, string input)
    {
        ArgumentNullException.ThrowIfNull(play);
        return Options.MenuDirections.TryGetValue(input, out (string Player, string[] Always) direction) && play.Has(direction.Player)
            ? [.. direction.Always.Union(ButtonsOf(play, direction.Player))]
            : ButtonsOf(menus, input);
    }

    /// <summary>The buttons of the player's own for <paramref name="scheme"/>, by its inputs' names: what a page that binds them changes.</summary>
    public Dictionary<string, List<string>> Kept(ControlScheme scheme)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        if (!options.SchemeBindings.TryGetValue(scheme.Name, out Dictionary<string, List<string>>? kept))
            options.SchemeBindings[scheme.Name] = kept = [];
        SchemeInput[] missing = [.. scheme.Inputs.Where(input => !kept.ContainsKey(input.Name))];
        foreach (SchemeInput input in missing.Where(input => options.Binds(input.Name)))
            kept[input.Name] = [.. OnGameControls(input.Name)];
        foreach (SchemeInput input in missing.Where(input => !options.Binds(input.Name)))
            kept[input.Name] = [.. input.Buttons.Where(button => !kept.Any(taken => scheme.Has(taken.Key) && taken.Value.Contains(button)))];
        return kept;
    }

    /// <summary>Puts every input of <paramref name="scheme"/>, one with buttons of its own, back on its standard buttons.</summary>
    public void Restore(ControlScheme scheme)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        options.SchemeBindings[scheme.Name] = scheme.Inputs.ToDictionary(input => input.Name, input => input.Buttons.ToList());
    }

    /// <summary>
    /// The buttons the options keep for an input on the game's own controls. Confirming and going back are on keys alone
    /// there: on a controller each is on the button that is printed so.
    /// </summary>
    private IReadOnlyList<string> OnGameControls(string input)
    {
        IEnumerable<string> bound = options.ButtonsOf(input);
        string? printed = input == GameAction.Confirm.Name ? PrintedConfirm : input == GameAction.Cancel.Name ? PrintedCancel : null;
        return [.. (printed is null ? bound : [.. bound.Where(Options.IsKey), printed]).Select(Checked)];
    }

    /// <summary>The binding <paramref name="button"/> as the devices write it, once it has been seen that it can be read.</summary>
    /// <exception cref="InvalidDataException">It is not written in a way that can be read.</exception>
    private string Checked(string button)
    {
        if (!_checked.TryGetValue(button, out string? written))
            _checked[button] = written = Read(button);
        return written;
    }

    /// <summary>Reads a binding: a key by its name, or a controller's button, axis or face button.</summary>
    /// <exception cref="InvalidDataException">It is none of them.</exception>
    public static string Read(string button)
    {
        ArgumentNullException.ThrowIfNull(button);
        string[] parts = button.Split(':', 2);
        switch (parts[0])
        {
            case "key" when parts.Length == 2:
                Key key = OS.FindKeycodeFromString(parts[1]);
                return key != Key.None ? Options.KeyBinding(key) : throw new InvalidDataException($"The binding \"{button}\" names no key.");
            case "pad" when parts.Length == 2 && int.TryParse(parts[1], out int number) && number >= 0:
            case "face" when Options.FacePlaceOf(button) is >= 0 and < FaceButtons.Count:
            case "axis" when parts.Length == 2 && parts[1].Length >= 2 && parts[1][^1] is '+' or '-' && int.TryParse(parts[1][..^1], out int axis) && axis >= 0:
            case "printed" when button is PrintedConfirm or PrintedCancel:
                return button;
            default:
                throw new InvalidDataException(
                    $"The binding \"{button}\" is not \"key:\" and a key's name, \"face:\" and a face button's place, \"pad:\" and a button's number, \"axis:\", an axis's number and \"+\" or \"-\", or \"{PrintedConfirm}\" or \"{PrintedCancel}\".");
        }
    }
}
