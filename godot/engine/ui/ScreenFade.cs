using Godot;

namespace Engine.Ui;

/// <summary>
/// Fading the whole screen to a colour or back over a set number of updates, and reporting when it is done. Room
/// transitions, death, pausing and cinematics use it. It does not know why it was asked.
/// </summary>
public partial class ScreenFade : CanvasLayer
{
    /// <summary>The colour the screen fades to.</summary>
    [Export]
    public Color Colour { get; set; } = Colors.Black;

    /// <summary>
    /// How many even steps the fade goes in; zero for one that changes a little every update. A step is taken each
    /// time its share of the fade's updates has passed, fading out or in: over thirty updates in fifteen levels, on
    /// the second, the fourth and so on.
    /// </summary>
    [Export]
    public int Levels { get; set; }

    /// <summary>How much of what lies beneath it the cover takes away fully covered: all (1), unless asked otherwise.</summary>
    public float Strength
    {
        get => _strength;
        set
        {
            _strength = Math.Clamp(value, 0, 1);
            if (_cover is not null)
                Show();
        }
    }

    private float _strength = 1;
    private float _sparedTop;

    /// <summary>How far down from the top of the picture the cover leaves as it is, in its pixels: none, unless asked.</summary>
    public float SparedTop
    {
        get => _sparedTop;
        set
        {
            _sparedTop = value;
            if (_cover is not null)
                _cover.OffsetTop = value;
        }
    }
    private ColorRect? _cover;
    private int _updates = 1;
    private int _elapsed = 1;
    private bool _towardCovered;

    /// <summary>How covered the screen is, out of <see cref="Steps"/>.</summary>
    public int Covered => _towardCovered ? _elapsed : _updates - _elapsed;

    /// <summary>How many steps the fade in progress, or the last one, has.</summary>
    public int Steps => _updates;

    /// <summary>Whether the fade asked for has finished.</summary>
    public bool IsDone => _elapsed >= _updates;

    /// <summary>Whether the screen is fully covered.</summary>
    public bool IsCovered => IsDone && _towardCovered;

    /// <summary>How much of what lies beneath it its cover takes away as it is drawn now: none while it is not drawn.</summary>
    public float Covering => Visible && _cover is { Visible: true } cover ? cover.Color.A : 0;

    /// <summary>Starts covering the screen over <paramref name="updates"/> updates.</summary>
    public void FadeOut(int updates) => Begin(updates, towardCovered: true);

    /// <summary>Starts uncovering the screen over <paramref name="updates"/> updates.</summary>
    public void FadeIn(int updates) => Begin(updates, towardCovered: false);

    /// <summary>
    /// Shows the screen covered <paramref name="covered"/> parts out of <paramref name="steps"/>, with no fade in
    /// progress: for whoever paces a fade of its own.
    /// </summary>
    public void Cover(int covered, int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
        if (covered < 0 || covered > steps)
            throw new ArgumentOutOfRangeException(nameof(covered), covered, $"The screen is covered from none to {steps} parts.");
        (_updates, _elapsed, _towardCovered) = (steps, covered, true);
        Show();
    }

    /// <summary>Plays one update of the fade.</summary>
    public void Step()
    {
        if (!IsDone)
            _elapsed++;
        Show();
    }

    /// <summary>Starts a fade.</summary>
    private void Begin(int updates, bool towardCovered)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(updates);
        _updates = updates;
        _elapsed = 0;
        _towardCovered = towardCovered;
        Show();
    }

    /// <summary>Shows the cover at its present strength.</summary>
    private new void Show()
    {
        if (_cover is null)
        {
            _cover = new ColorRect { Name = "Cover", MouseFilter = Control.MouseFilterEnum.Ignore };
            _cover.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            _cover.OffsetTop = _sparedTop;
            AddChild(_cover);
        }

        float covered = (float)Covered / _updates;
        if (Levels > 0)
        {
            // A fade in levels takes a whole step each time enough updates have passed, whichever way it goes: the
            // screen is as covered as the steps taken toward full cover, or as those still to take away from it.
            int taken = _elapsed * Levels / _updates;
            covered = (float)(_towardCovered ? taken : Levels - taken) / Levels;
        }

        _cover.Color = new Color(Colour.R, Colour.G, Colour.B, covered * _strength);
    }
}
