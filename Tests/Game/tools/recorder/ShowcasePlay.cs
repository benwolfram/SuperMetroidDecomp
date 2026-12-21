using Engine.Audio;
using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Tools;

/// <summary>
/// The showcase of the look's settings, as the recorder plays it: the game begins as it does when switched on for the
/// first time, playing as the game does, not held to the cartridge's (TAS SYNC off), its title's opening plays to the title at rest, and a script then goes into the options and shows the
/// graphics' lighting page: the 3D effects switched off and on again, the darkness taken down from where it starts to
/// none, up to its most and back to where it started; it leaves the options for the title, chooses to play, takes the first saved game, which is empty, shows
/// the difficulty HARD and takes NORMAL, and then presses A (jump and confirm) every half second through the new
/// game's opening. Its last update to record is the first the game is played on, the new game begun.
/// </summary>
public sealed class ShowcasePlay : UnattendedPlay
{
    /// <summary>Begins the game under <paramref name="host"/>, its sound played into <paramref name="sound"/>, drawn in <paramref name="look"/>.</summary>
    public ShowcasePlay(Node host, ISoundOutput sound, RecordedLook look)
        : this(host, sound, look, new ShowcaseScript())
    {
    }

    private ShowcasePlay(Node host, ISoundOutput sound, RecordedLook look, ShowcaseScript script)
        : base(host, sound, Tests.GameHosting.Of<ShowcaseGame>(ProjectGame()), "showcase-movie", look, script) =>
        script.Session = Session;

    /// <inheritdoc/>
    protected override bool HasShownAll => Session.Mode is PlayingMode;

    /// <summary>
    /// The presses of the showcase, each made once the game is ready for it and a while has passed for it to be seen:
    /// one action down for one update at a time, or one of the game's own buttons pressed, as the title's corner reads it.
    /// </summary>
    private sealed class ShowcaseScript : IInputSource
    {
        /// <summary>
        /// One press: the action, or the first button bound to the game's own <see cref="Control"/>, once
        /// <see cref="Ready"/> holds, after <see cref="After"/> updates more.
        /// </summary>
        private sealed record Press(GameAction? Action, int After, Func<GameSession, bool> Ready, string? Control = null);

        /// <summary>The button the press just made presses, taken with the update's actions.</summary>
        private string? _button;

        private readonly Queue<Press> _presses;

        /// <summary>Updates waited since the press next to make became ready.</summary>
        private int _waited;

        /// <summary>How often A is pressed through the new game's opening, once the script's own presses are made.</summary>
        private const int ThroughOpening = 30;

        /// <summary>The game it presses in, given once the game has begun.</summary>
        public GameSession? Session { get; set; }

        public ShowcaseScript()
        {
            static bool Any(GameSession _) => true;
            static bool TitleAtRest(GameSession session) => session.Mode is Menus.TitleMode { IsAtRest: true };
            static bool InOptions(GameSession session) => session.Mode is Menus.OptionsMenuMode;
            static bool InSavedGames(GameSession session) => session.Mode is Menus.FileSelectMode;
            static bool InDifficulty(GameSession session) => session.Mode is Menus.DifficultyMode;
            const int Pause = 40, Enter = 60, Notch = 12, Look = 150, Read = 240;
            const int Started = Settings.DisplaySettings.DefaultDarkness / Settings.DisplaySettings.DarknessStep;
            const int Most = Settings.DisplaySettings.FullLevel / Settings.DisplaySettings.DarknessStep;
            static IEnumerable<Press> Notches(GameAction way, int count, int first) =>
                Enumerable.Range(0, count).Select(at => new Press(way, at == 0 ? first : Notch, Any));
            var presses = new List<Press>
            {
                // The title at rest: SETTINGS, taken by the game's own X.
                new(null, Enter, TitleAtRest, Data.Controls.X),
                // The options at home: GRAPHICS opened, and its first row, LIGHTING, whose own rows are ENABLE LIGHTS,
                // DARKNESS, VISOR LIGHT and 3D EFFECTS.
                new(GameAction.Confirm, Enter, InOptions),
                new(GameAction.Confirm, Enter, Any),
                new(GameAction.MenuDown, Enter, Any),
                new(GameAction.MenuDown, Pause, Any),
                new(GameAction.MenuDown, Pause, Any),
                // The 3D effects off, a look at them, and on again.
                new(GameAction.MenuLeft, Enter, Any),
                new(GameAction.MenuRight, Look, Any),
                // The darkness down from where it starts to none a notch at a time, a look at it, up to its most, a look,
                // and back down to where it started.
                new(GameAction.MenuUp, Look, Any),
                new(GameAction.MenuUp, Pause, Any),
            };
            presses.AddRange(Notches(GameAction.MenuLeft, Started, Enter));
            presses.AddRange(Notches(GameAction.MenuRight, Most, Look));
            presses.AddRange(Notches(GameAction.MenuLeft, Most - Started, Look));
            presses.AddRange(
            [
                // Back to GRAPHICS, to the list of pages, out of the settings to the title, Start pressed, and the first
                // saved game.
                new(GameAction.Cancel, Look, Any),
                new(GameAction.Cancel, Pause, Any),
                new(GameAction.Cancel, Pause, Any),
                new(GameAction.Confirm, Pause, TitleAtRest),
                new(GameAction.Confirm, Enter, InSavedGames),
                // The difficulty: HARD looked at, what it is read, and NORMAL taken.
                new(GameAction.MenuDown, Enter, InDifficulty),
                new(GameAction.MenuUp, Read, Any),
                new(GameAction.Confirm, Look, Any),
            ]);
            _presses = new Queue<Press>(presses);
        }

        /// <exception cref="InvalidOperationException">The title has begun a demo: the showcase lost its way.</exception>
        public IReadOnlySet<string> TakeInputsDown(ControlSchemes schemes)
        {
            GameSession session = Session ?? throw new InvalidOperationException("The showcase was asked for its presses before its game began.");
            if (session.Mode is Menus.AttractDemoMode)
                throw new InvalidOperationException("The title began a demo during the showcase: a press of its script was not taken.");
            if (!_presses.TryPeek(out Press? press))
                return ++_waited % ThroughOpening == 0 ? new HashSet<string> { GameAction.Jump.Name, GameAction.Confirm.Name } : new HashSet<string>();
            if (_waited == 0 && !press.Ready(session))
                return new HashSet<string>();
            if (++_waited < press.After)
                return new HashSet<string>();
            _presses.Dequeue();
            _waited = 0;
            if (press.Control is { } control)
                _button = session.Options.Bindings.GetValueOrDefault(control)?.FirstOrDefault()
                    ?? session.Definition.StandardBindings.GetValueOrDefault(control)?.FirstOrDefault();
            return press.Action is { } action ? new HashSet<string> { action.Name } : new HashSet<string>();
        }

        public IReadOnlyList<string> TakeButtonsPressed()
        {
            string? button = _button;
            _button = null;
            return button is null ? [] : [button];
        }
    }
}
