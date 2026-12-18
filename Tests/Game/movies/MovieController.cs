using Engine.Core;
using Engine.Input;

namespace Game.Tests.Movies;

/// <summary>
/// The controller a recorded movie plays the game with: the cartridge's buttons, given to the game as a controller's
/// buttons are, through the player's buttons for each input and the control scheme, which is CLASSIC with play held to the
/// cartridge's, as the game reads a player's. So a movie that changes its controls in the options plays by them, and a menu's
/// confirming and cancelling come from the buttons the game has them on.
/// </summary>
/// <remarks>
/// An update's input is made here from two of the cartridge's words, the buttons held and those of them it took as
/// newly pressed (<see cref="SampleOf"/>), and is given to the session directly. The
/// movie says which buttons are new because the cartridge read its controller on frames the trace leaves out (a wait
/// on its sound chip), so the update before does not always tell.
/// </remarks>
public sealed class MovieController : IInputSource
{
    /// <summary>
    /// The cartridge's buttons, by their bit of its controller word, as the buttons of a controller laid out as the
    /// cartridge's is: the numbers the game's bindings name a controller's buttons by.
    /// </summary>
    private static readonly (int Bit, string Button)[] Buttons =
    [
        (0x8000, "face:0"), // B
        (0x4000, "face:2"), // Y
        (0x2000, "pad:4"),  // Select
        (0x1000, "pad:6"),  // Start
        (0x0800, "pad:11"), // Up
        (0x0400, "pad:12"), // Down
        (0x0200, "pad:13"), // Left
        (0x0100, "pad:14"), // Right
        (0x0080, "face:1"), // A
        (0x0040, "face:3"), // X
        (0x0020, "pad:9"),  // L
        (0x0010, "pad:10"), // R
    ];

    /// <summary>The cartridge's buttons held now, as its controller word has them: what anything that reads the controller itself is given.</summary>
    public int Held { get; private set; }

    /// <summary>
    /// What is done in an update on which the cartridge's buttons <paramref name="held"/> are held, of which it took
    /// <paramref name="pressed"/> as newly pressed, with the inputs of <paramref name="schemes"/>: one is newly pressed when it
    /// is down now and would not be with the newly pressed buttons let go.
    /// </summary>
    public InputSample SampleOf(int held, int pressed, ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        (Held, _pressed) = (held, pressed);
        IReadOnlySet<string> down = schemes.InputsGivenBy(Given(held)), before = schemes.InputsGivenBy(Given(held & ~pressed));
        return new InputSample(down, down.Where(input => !before.Contains(input)).ToHashSet(), [.. ButtonsOf(pressed)], Pointer.None, []);
    }

    /// <inheritdoc/>
    public IReadOnlySet<string> TakeInputsDown(ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        return schemes.InputsGivenBy(Given(Held));
    }

    /// <summary>The buttons the update last given newly pressed (<see cref="InputOf"/>).</summary>
    private int _pressed;

    /// <inheritdoc/>
    public IReadOnlyList<string> TakeButtonsPressed() => [.. ButtonsOf(_pressed)];

    /// <summary>The controller's buttons among <paramref name="buttons"/>, as bindings write them.</summary>
    private static IEnumerable<string> ButtonsOf(int buttons) => Buttons.Where(entry => (buttons & entry.Bit) != 0).Select(entry => entry.Button);

    /// <summary>What holding <paramref name="buttons"/> gives: the menus confirm and go back on the buttons a pad labelled as the cartridge's is, A and B (#4896).</summary>
    private static HashSet<string> Given(int buttons)
    {
        HashSet<string> given = [.. ButtonsOf(buttons)];
        if (given.Contains(FaceButtons.MenuButton(GameAction.Confirm, FaceLabels.Nintendo)!))
            given.Add(InputMapping.PrintedConfirm);
        if (given.Contains(FaceButtons.MenuButton(GameAction.Cancel, FaceLabels.Nintendo)!))
            given.Add(InputMapping.PrintedCancel);
        return given;
    }
}
