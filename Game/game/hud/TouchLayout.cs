using Engine.Configuration;
using Engine.Core;
using Game.Menus;
using Game.Schemes;
using Game.Settings;
using Godot;
using Rebirth.Shared;

namespace Game;

/// <summary>
/// The controls of the touch scheme chosen as they stand on the display: where the scheme lays them, and over that where the
/// player moved each and how large they made it (#5084, <see cref="ControlSettings.TouchPlaces"/>). Play's controls are laid out by it
/// (<see cref="TouchOverlay"/>), and those of the screen they are moved on (<see cref="TouchLayoutMode"/>), for the game's
/// own schemes and a mod's alike.
/// </summary>
public sealed class TouchLayout
{
    /// <summary>One control laid out: what its scheme says of it, the control, its size until the player changes it, and the player's change of it as it was read.</summary>
    private sealed class Laid(TouchPlace place, TouchControl control)
    {
        public TouchPlace Place { get; } = place;
        public TouchControl Control { get; } = control;
        public Vector2 Natural { get; } = control.Size;
        public (Vector2I At, int Width)? Read { get; set; }
    }

    /// <summary>The pixels left about the smallest letters a control may be made to hold, on each side.</summary>
    private const int LettersGap = 2;

    private readonly GameSession _session;
    private readonly Vector2I _display;
    private readonly string _language;
    private readonly int _strip;
    private readonly List<Laid> _laid = [];

    /// <summary>Lays out the controls of the touch scheme <paramref name="session"/>'s player has chosen, on a display whose top <paramref name="strip"/> pixels are the HUD's.</summary>
    public TouchLayout(GameSession session, int strip)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        Scheme = InstalledSchemes.Of(session).Touch(session);
        _display = session.Shown.Size;
        _language = session.Configuration.Get<TextSettings>().LanguageNow;
        _strip = strip;
        foreach (TouchPlace place in Scheme.Screen)
        {
            TouchControl control = Made(place, WordsOf(place));
            control.Name = place.Name;
            var laid = new Laid(place, control);
            _laid.Add(laid);
            Stand(laid);
        }
    }

    /// <summary>The scheme whose controls they are.</summary>
    public TouchScheme Scheme { get; }

    /// <summary>The controls, in the order their scheme lays them.</summary>
    public IEnumerable<TouchControl> Controls => _laid.Select(laid => laid.Control);

    /// <summary>Whether the scheme, the display, the language and the player's changes are still those it was laid out by.</summary>
    public bool IsCurrent =>
        Scheme == InstalledSchemes.Of(_session).Touch(_session) && _display == _session.Shown.Size && _language == _session.Configuration.Get<TextSettings>().LanguageNow
        && _laid.TrueForAll(laid => laid.Read == PlaceOf(laid));

    /// <summary>Moves <paramref name="control"/> so that its middle is at <paramref name="middle"/>, or as near as leaves it whole on the display.</summary>
    public void Move(TouchControl control, Vector2 middle)
    {
        ArgumentNullException.ThrowIfNull(control);
        Vector2 half = control.Size / 2;
        control.Position = (middle.Clamp(half, (_display - half).Max(half)) - half).Round();
    }

    /// <summary>
    /// Makes <paramref name="control"/> as large as reaches from <paramref name="anchor"/>, the corner of it that stays, to
    /// <paramref name="corner"/>, the one across from it, the way <paramref name="toward"/> says each way (-1 or 1). It keeps its
    /// shape, is never too small for the words on it, and stays whole on the display.
    /// </summary>
    public void Resize(TouchControl control, Vector2 anchor, Vector2 toward, Vector2 corner)
    {
        Laid laid = Of(control);
        float ratio = laid.Natural.X / laid.Natural.Y;
        Vector2 asked = (corner - anchor) * toward;
        var room = new Vector2(toward.X > 0 ? _display.X - anchor.X : anchor.X, toward.Y > 0 ? _display.Y - anchor.Y : anchor.Y);
        float width = Math.Max(Least(laid), Math.Min(Math.Max(asked.X, asked.Y * ratio), Math.Min(room.X, room.Y * ratio)));
        control.Size = Shaped(laid, width);
        Move(control, anchor + toward * control.Size / 2);
    }

    /// <summary>Keeps where <paramref name="control"/> now stands and how large it is, as the player's change of it.</summary>
    public void Keep(TouchControl control)
    {
        Laid laid = Of(control);
        (Vector2 from, Vector2 inward) = From(laid.Place.Corner);
        var at = (Vector2I)((control.Position + control.Size / 2 - from) * inward).Round();
        _session.Configuration.Update<ControlSettings>(controls => controls.WithTouchPlace(Scheme.Name, laid.Place.Name, at, Mathf.RoundToInt(control.Size.X)));
        Stand(laid);
    }

    /// <summary>Puts every control back where its scheme lays it, as large as that has it: the player's changes of this scheme's are gone, and another's stay.</summary>
    public void Reset()
    {
        foreach (Laid laid in _laid)
        {
            _session.Configuration.Update<ControlSettings>(controls => controls.WithoutTouchPlace(Scheme.Name, laid.Place.Name));
            Stand(laid);
        }
    }

    /// <summary>Where the player put <paramref name="laid"/>'s control, and how wide, if they have.</summary>
    private (Vector2I At, int Width)? PlaceOf(Laid laid) => _session.Configuration.Get<ControlSettings>().TouchPlaceOf(Scheme.Name, laid.Place.Name);

    /// <summary>Puts a control where it stands: as the player has it, kept whole on the display, or as its scheme lays it.</summary>
    private void Stand(Laid laid)
    {
        (Vector2 from, Vector2 inward) = From(laid.Place.Corner);
        laid.Read = PlaceOf(laid);
        if (laid.Read is { } moved)
        {
            laid.Control.Size = Shaped(laid, moved.Width);
            Move(laid.Control, from + moved.At * inward);
            return;
        }

        laid.Control.Size = laid.Natural;
        laid.Control.Position = (from + laid.Place.At * inward - laid.Control.Size / 2).Round();
    }

    private Laid Of(TouchControl control) => _laid.Find(laid => laid.Control == control) ?? throw new ArgumentException($"{control?.Name} is none of the controls laid out.", nameof(control));

    private string WordsOf(TouchPlace place) => _session.Text.Find(place.Words) ?? place.Words;

    /// <summary>The narrowest a control is made: where its words, or a letter for one with none, still have <see cref="LettersGap"/> pixels about them, and never wider than its scheme has it.</summary>
    private float Least(Laid laid)
    {
        int letters = Math.Max(1, WordsOf(laid.Place).Length);
        var around = new Vector2(letters * OptionsMenuLook.CellWidth, OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small)) + 2 * LettersGap * Vector2.One;
        return Math.Min(laid.Natural.X, Math.Max(around.X, around.Y * laid.Natural.X / laid.Natural.Y));
    }

    /// <summary>A control's size at <paramref name="width"/>, in the shape its scheme gives it: whole and even each way, so that its middle and its edges are on whole pixels.</summary>
    private static Vector2 Shaped(Laid laid, float width)
    {
        float even = Even(width);
        return new Vector2(even, Even(even * laid.Natural.Y / laid.Natural.X));

        static float Even(float length) => 2 * Mathf.Round(length / 2);
    }

    /// <summary>The control <paramref name="place"/> says, with <paramref name="words"/> on it, as large as its scheme has it.</summary>
    private static TouchControl Made(TouchPlace place, string words) => place.Shape switch
    {
        TouchShape.Pad => new TouchPad(place.Size),
        TouchShape.Stick => new TouchStick(place.Name, place.Size, place.Rings ?? []),
        TouchShape.Long => new TouchButton(place.Name, words, TouchButton.LongSize(words, place.Size), round: false),
        _ => new TouchButton(place.Name, words, new Vector2(place.Size, place.Size), round: true),
    };

    /// <summary>The place on the display's edge a control of <paramref name="corner"/> is placed from, and which way inward is from there, each way -1 or 1.</summary>
    private (Vector2 From, Vector2 Inward) From(ScreenCorner corner) => corner switch
    {
        ScreenCorner.TopLeft => (new Vector2(0, _strip), new Vector2(1, 1)),
        ScreenCorner.TopRight => (new Vector2(_display.X, _strip), new Vector2(-1, 1)),
        ScreenCorner.BottomLeft => (new Vector2(0, _display.Y), new Vector2(1, -1)),
        ScreenCorner.BottomRight => (new Vector2(_display.X, _display.Y), new Vector2(-1, -1)),
        _ => (new Vector2(_display.X / 2, _display.Y), new Vector2(1, -1)),
    };
}
