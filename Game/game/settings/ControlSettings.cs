using System.Globalization;
using Engine.Core;
using Godot;

namespace Game.Settings;

/// <summary>
/// How the player controls the game (#5253): the control style, the sticks, the touch screen's controls, and how Samus
/// is played. The section of the configuration named for it; each setting's default is its own. A control scheme settles
/// what it says of Samus (AUTO RUN, MOONWALK) into the commands it gives; Samus reads none of it.
/// </summary>
public sealed record ControlSettings
{
    /// <summary>The most a level is set to, and how far a step of it goes.</summary>
    public const int FullLevel = DisplaySettings.FullLevel, LevelStep = DisplaySettings.LevelStep;

    /// <summary>The widest a stick's diagonal is set to, in degrees.</summary>
    public const int WidestDiagonal = 90;

    /// <summary>The control STYLE (#4295): CLASSIC, the default, MODERN, or a mod's (<see cref="Schemes.InstalledSchemes"/>).</summary>
    public string ControlStyle { get; init => field = Named(value, nameof(ControlStyle)); } = Schemes.ClassicScheme.Called;

    /// <summary>
    /// TOUCH CONTROLS (#4814): the controls laid over play on a touch screen. The machine's; until the player sets it,
    /// they are laid over play where the game runs on Android and no controller is connected (<see cref="TouchControlsShown"/>).
    /// </summary>
    public bool? TouchControls { get; init; }

    /// <summary>The scheme of the controls laid over play (#4814): MODERN, the default (#4839), CLASSIC, or a mod's.</summary>
    public string TouchScheme { get; init => field = Named(value, nameof(TouchScheme)); } = Schemes.ModernScheme.Called;

    /// <summary>How solid every touch control laid over play is, from none to as it is drawn, which it starts at (#5196).</summary>
    public int TouchOpacity { get; init => field = Math.Clamp(value, 0, FullLevel); } = FullLevel;

    /// <summary>
    /// Where the player put each touch control of each scheme, by its scheme's name and the control's
    /// (<c>SCHEME:control</c>): its place and its width, written <c>x y width</c>.
    /// </summary>
    public IReadOnlyDictionary<string, string> TouchPlaces { get; init; } = new Dictionary<string, string>();

    /// <summary>The input of CLASSIC each of the touch screen's buttons is mapped to on the TOUCH MAPPING page, by the cartridge's control it is for (#4814).</summary>
    public IReadOnlyDictionary<string, string> TouchMappings { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// DEADZONE (#4747): how far, of its whole reach, a controller's stick or trigger is pushed before what it is bound to
    /// is held, in hundredths. Godot's own for an action by default, 0.2.
    /// </summary>
    public int Deadzone { get; init => field = Math.Clamp(value, 0, FullLevel); } = (int)MathF.Round(Engine.Input.StickReading.Standard.Deadzone * FullLevel);

    /// <summary>
    /// DIAGONAL (#4747): how wide each of a stick's diagonals is, in degrees, from none to 90; by default as wide as each
    /// direction, an eighth of the round.
    /// </summary>
    public int Diagonal { get; init => field = Math.Clamp(value, 0, WidestDiagonal); } = (int)Engine.Input.StickReading.Standard.Diagonal;

    /// <summary>AUTO RUN (#4290): Samus runs without the run held, as in the Game Boy Advance games. Off by default.</summary>
    public bool AutoRun { get; init; }

    /// <summary>The cartridge's MOONWALK, a special setting it keeps with each file (#4460): walking backwards while aiming. Off by default.</summary>
    public bool Moonwalk { get; init; }

    /// <summary>HAPTICS: the big explosions are felt, a rumble of the controller played on, or of a phone or handheld itself. On by default.</summary>
    public bool Haptics { get; init; } = true;

    /// <summary>BACKGROUND INPUT (#4720): the controller is read while the game's window is not in focus. Off by default.</summary>
    public bool BackgroundInput { get; init; }

    /// <summary>How solid the touch controls are, as a share of as they are drawn.</summary>
    public float TouchOpacityShare => TouchOpacity / (float)FullLevel;

    /// <summary>How the sticks are read, as <see cref="Deadzone"/> and <see cref="Diagonal"/> have it.</summary>
    public Engine.Input.StickReading StickReading => new(Deadzone / (float)FullLevel, Diagonal);

    /// <summary>
    /// Whether the controls are laid over play now: as <see cref="TouchControls"/> is set, or, while the player has not
    /// set it, on Android with no controller connected.
    /// </summary>
    public bool TouchControlsShown => TouchControls ?? (OS.HasFeature("android") && Engine.Input.Controllers.Read().Count == 0);

    /// <summary>
    /// The input of CLASSIC the touch screen's button for the cartridge's control <paramref name="control"/> gives (#4814): the
    /// one the player mapped it to on the TOUCH MAPPING page, or, while it is not mapped, the one the player has on that
    /// control; none where there is neither.
    /// </summary>
    public string? TouchActionOf(Options options, string control)
    {
        ArgumentNullException.ThrowIfNull(options);
        return TouchMappings.GetValueOrDefault(control)
            ?? Data.Actions.Play.Select(action => action.Name).FirstOrDefault(action => options.ControlOf(action) == control);
    }

    /// <summary>These settings with the touch screen's button for <paramref name="control"/> mapped to <paramref name="action"/>.</summary>
    public ControlSettings WithTouchMapping(string control, string action) =>
        this with { TouchMappings = new Dictionary<string, string>(TouchMappings) { [control] = action } };

    /// <summary>Where the player put <paramref name="control"/> of <paramref name="scheme"/>, and how wide, if they have.</summary>
    /// <exception cref="InvalidDataException">What is kept for it is not a place and a width.</exception>
    public (Vector2I At, int Width)? TouchPlaceOf(string scheme, string control)
    {
        string key = TouchPlaceKey(scheme, control);
        if (TouchPlaces.GetValueOrDefault(key) is not { } written)
            return null;
        string[] parts = written.Split(' ');
        if (parts.Length != 3 || !parts.All(part => int.TryParse(part, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _)))
            throw new InvalidDataException($"The place of the touch control \"{key}\" is \"{written}\", which is not a place and a width.");
        int[] numbers = [.. parts.Select(part => int.Parse(part, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture))];
        return (new Vector2I(numbers[0], numbers[1]), numbers[2]);
    }

    /// <summary>These settings with <paramref name="control"/> of <paramref name="scheme"/> put at <paramref name="at"/>, <paramref name="width"/> wide.</summary>
    public ControlSettings WithTouchPlace(string scheme, string control, Vector2I at, int width) =>
        this with { TouchPlaces = new Dictionary<string, string>(TouchPlaces) { [TouchPlaceKey(scheme, control)] = string.Create(CultureInfo.InvariantCulture, $"{at.X} {at.Y} {width}") } };

    /// <summary>These settings with <paramref name="control"/> of <paramref name="scheme"/> back where its scheme lays it.</summary>
    public ControlSettings WithoutTouchPlace(string scheme, string control)
    {
        var places = new Dictionary<string, string>(TouchPlaces);
        places.Remove(TouchPlaceKey(scheme, control));
        return this with { TouchPlaces = places };
    }

    private static string TouchPlaceKey(string scheme, string control) => $"{scheme}:{control}";

    private static string Named(string value, string setting) =>
        string.IsNullOrWhiteSpace(value) ? throw new InvalidDataException($"The setting \"{setting}\" names no scheme.") : value;
}

/// <summary>What a setting that is one of a few choices may be.</summary>
public static class SettingChoices
{
    /// <summary><paramref name="value"/>, which is one of <paramref name="choices"/>.</summary>
    /// <exception cref="InvalidDataException">It is none of them.</exception>
    public static T Of<T>(T value, IReadOnlyList<T> choices, string setting) =>
        choices.Contains(value) ? value : throw new InvalidDataException($"The setting \"{setting}\" is \"{value}\", which is none of {string.Join(", ", choices)}.");

    /// <summary>The choice of <paramref name="choices"/> <paramref name="by"/> steps on from <paramref name="now"/>, round again past either end.</summary>
    public static T Stepped<T>(T now, IReadOnlyList<T> choices, int by)
    {
        int at = choices.ToList().IndexOf(now);
        return choices[(((at + by) % choices.Count) + choices.Count) % choices.Count];
    }
}
