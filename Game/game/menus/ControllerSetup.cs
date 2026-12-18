using Engine.Core;
using Engine.Input;
using Engine.Shared;

namespace Game.Menus;

/// <summary>
/// The making of a layout of the player's own for a controller that reports its controls wrongly, from the Controls
/// page's ADVANCED (#4753): first the controller is picked, the one a button is next pressed on; then each of its
/// controls is asked for in turn, read as Godot gives the controller (<see cref="LayoutCapture"/>); then the layout made
/// is kept in the player's options, and controllers of its kind are read through it from then on
/// (<see cref="ControllerInput"/>). Nothing stops it once begun: each control is asked once, and left out when nothing
/// is pressed for it in time.
/// </summary>
public sealed class ControllerSetup
{
    /// <summary>
    /// The name of the words the page says for each control asked for, by the binding of the standard controller it is;
    /// what it says while the controller is picked, the owner's words, is named <c>setup_picking</c>.
    /// </summary>
    private static readonly Dictionary<string, string> Asking = new()
    {
        ["pad:9"] = "setup_l1", ["axis:4"] = "setup_l2", ["pad:7"] = "setup_l3",
        ["pad:10"] = "setup_r1", ["axis:5"] = "setup_r2", ["pad:8"] = "setup_r3",
        ["pad:11"] = "setup_dpad_up", ["pad:12"] = "setup_dpad_down", ["pad:13"] = "setup_dpad_left", ["pad:14"] = "setup_dpad_right",
        ["axis:0"] = "setup_left_stick_right", ["axis:1"] = "setup_left_stick_down",
        ["axis:2"] = "setup_right_stick_right", ["axis:3"] = "setup_right_stick_down",
        ["pad:6"] = "setup_start", ["pad:4"] = "setup_select",
        ["pad:0"] = "setup_bottom_face", ["pad:1"] = "setup_right_face",
        ["pad:2"] = "setup_left_face", ["pad:3"] = "setup_top_face",
    };

    private readonly Options _options;

    /// <summary>While the controller is picked, the buttons held on each as it began, which pick none until let go.</summary>
    private readonly Dictionary<int, HashSet<int>> _held = [];

    private string? _id;
    private LayoutCapture? _capture;

    /// <summary>The controller picked and the button it was picked by, until that button is let go and its controls are asked for.</summary>
    private (int Controller, int Button)? _picked;

    /// <summary>Begins picking the controller, among those read, whose layout <paramref name="options"/> will keep.</summary>
    public ControllerSetup(Options options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        foreach (int controller in Controllers.Read())
            _held[controller] = [.. Enumerable.Range(0, ControllerInput.Buttons).Where(button => Pressed(controller, button))];
    }

    /// <summary>The updates in a second, by which the seconds left for a control are counted down.</summary>
    private const int UpdatesPerSecond = 60;

    /// <summary>What the page says now, in <paramref name="text"/>: to pick the controller, or the control asked for and the seconds left for it, counting down.</summary>
    public string Saying(GameText text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return _capture is { Current: { } control } capture
            ? text.Get(Asking[control], ("seconds", $"{(capture.UpdatesLeft + UpdatesPerSecond - 1) / UpdatesPerSecond}"))
            : text.Get("setup_picking");
    }

    /// <summary>Which control is asked for, and how many seconds are left for it; null while the controller is picked.</summary>
    private (string Control, int Seconds)? Asked => _capture is { Current: { } control } capture
        ? (control, (capture.UpdatesLeft + UpdatesPerSecond - 1) / UpdatesPerSecond)
        : null;

    /// <summary>Whether the layout is made and kept, or there is no controller to pick.</summary>
    public bool IsDone => _held.Count == 0 || _capture is { IsDone: true };

    /// <summary>One update: picks the controller a button is newly pressed on, or asks on. Says whether what the page says changed.</summary>
    public bool Step()
    {
        if (_capture is not { } capture)
            return _picked is { } picked ? Begin(picked.Controller, picked.Button) : Pick();
        (string, int)? before = Asked;
        if (!capture.Step())
            return Asked != before;
        if (capture.IsDone)
        {
            string id = _id ?? throw new InvalidOperationException("A controller is picked before its controls are asked for.");
            _options.Layouts[id] = new Dictionary<string, PadSource>(capture.Layout);
            _options.Save();
        }

        return true;
    }

    /// <summary>Picks the controller a button is pressed on that was not held as picking began; its controls are asked for once that button is let go.</summary>
    private bool Pick()
    {
        foreach ((int controller, HashSet<int> held) in _held)
        {
            held.RemoveWhere(button => !Pressed(controller, button));
            if (Enumerable.Range(0, ControllerInput.Buttons).Where(button => Pressed(controller, button) && !held.Contains(button))
                    .Cast<int?>().FirstOrDefault() is not { } button)
                continue;
            _id = ControllerInput.IdOf(controller);
            _picked = (controller, button);
            return Begin(controller, button);
        }

        return false;
    }

    /// <summary>
    /// Begins asking <paramref name="controller"/> for its controls as Godot gives it, once <paramref name="button"/>, which
    /// picked it, is let go: where its axes rest is noted as asking begins, and a stick clicked to pick it is knocked
    /// from rest until let go (#4877). Says whether asking began.
    /// </summary>
    private bool Begin(int controller, int button)
    {
        if (Pressed(controller, button))
            return false;
        _picked = null;
        _capture = new LayoutCapture(new GodotPad(controller), _options.Stick.Deadzone);
        return true;
    }

    private static bool Pressed(int controller, int button) => Godot.Input.IsJoyButtonPressed(controller, (Godot.JoyButton)button);
}
