using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Covern: a ghost of the Wrecked Ship. Unseen, it watches how Samus moves; when she has stood still for a while,
/// or kept one course for a moment, it appears ahead of her, flickering in, bobs there for a time, able to hurt and
/// be hurt, and fades away again.
/// </summary>
/// <remarks>
/// Its timeline is "floating". Its data lists its flicker under "flicker": each step's length in updates, and whether
/// the step leaves it shown. Its colours are changes of its pictures' colours: "dark", as it starts, and one for each
/// update's step of its "brightening" from the dark to white, its "materialising" from white into its own colours and
/// its "vanishing" to white; each ends on the update after its last step.
/// </remarks>
public partial class Covern : Enemy
{
    /// <inheritdoc/>
    public override CovernValues Values => (CovernValues)base.Values;

    /// <inheritdoc/>
    protected override CovernValues NewValues() => new();

    private enum Doing
    {
        Away,
        Watching,
        Brightening,
        Materialising,
        Bobbing,
        Vanishing,
    }

    /// <summary>The name its colours are shown under.</summary>
    private const string FadeColours = "CovernFade";

    private readonly List<(int Updates, bool Shows)> _flicker = [];
    private ColourChange _dark = ColourChange.None;
    private ColourChange[] _brightening = [];
    private ColourChange[] _materialising = [];
    private ColourChange[] _vanishing = [];
    private Doing _doing;
    private Countdown _wait;
    private Countdown _still;
    private Countdown _steady;
    private Countdown _flickerWait;
    private int _flickerStep;
    private ColourChange[] _fade = [];
    private int _fadeStep;
    private int _appearedAtY;
    private (int X, int Y) _lastSamus;
    private (int X, int Y) _course;

    /// <summary>
    /// Whether it has a box about where Samus last was to find her still within: not before it first watches her, nor
    /// on the first update it watches her after each appearance.
    /// </summary>
    private bool _hasStillBox;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => _doing == Doing.Bobbing && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _flicker.Clear();
        _flicker.AddRange(Values.Flicker.Select(step => (step.Updates, step.Shows)));
        _dark = ColourChange.From(Values.Dark);
        _brightening = [.. Values.Brightening.Select(ColourChange.From)];
        _materialising = [.. Values.Materialising.Select(ColourChange.From)];
        _vanishing = [.. Values.Vanishing.Select(ColourChange.From)];
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("floating");
        Visual?.SetShown(false);
        _wait = Countdown.Of(Values.ReappearanceDelay + Values.FirstExtraDelay);
        // It starts dark, and its first appearance brightens it from there.
        BeginFade(_brightening);
        if (Visual is { } visual)
            _dark.ShowOn(visual, FadeColours);
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (_doing == Doing.Bobbing)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Away:
                if (Ends(ref _wait))
                    _doing = Doing.Watching;
                return;

            case Doing.Watching:
                Watch();
                return;

            case Doing.Brightening:
                // It brightens from the dark to white once; already white, as it is after vanishing, it goes
                // straight on to its own colours.
                Flicker();
                if (StepFade(_brightening))
                    return;
                _doing = Doing.Materialising;
                BeginFade(_materialising);
                return;

            case Doing.Materialising:
                bool settling = StepFade(_materialising);
                Flicker();
                if (_flickerWait.IsRunning || settling)
                    return;
                Visual?.SetShown(true);
                _doing = Doing.Bobbing;
                _appearedAtY = Position.Y.Whole;
                _wait = Countdown.Of(Values.VisibleUpdates);
                Velocity = new PixelVelocity(Pixels.Zero, Pixels.FromNumber(Values.BobStartSpeed));
                _course = (0, 0);
                _lastSamus = (Target.X.Whole, Target.Y.Whole);
                _hasStillBox = false;
                return;

            case Doing.Bobbing:
                Position += new PixelOffset(Pixels.Zero, Velocity.Y);
                Pixels pull = Pixels.FromNumber(Values.BobQuickening);
                Velocity = Velocity.WithY(Velocity.Y + (Position.Y.Whole < _appearedAtY ? pull : -pull));
                if (!Ends(ref _wait))
                    return;
                _doing = Doing.Vanishing;
                BeginFade(_vanishing);
                return;

            case Doing.Vanishing:
                if (StepFade(_vanishing))
                    return;
                _doing = Doing.Away;
                Visual?.SetShown(false);
                _wait = Countdown.Of(Values.ReappearanceDelay);
                return;

            default:
                throw new InvalidOperationException($"Undefined Covern stage {_doing}.");
        }
    }

    /// <summary>Starts its colours on the steps of <paramref name="fade"/>.</summary>
    private void BeginFade(ColourChange[] fade) => (_fade, _fadeStep) = (fade, 0);

    /// <summary>
    /// Shows its colours a step on along <paramref name="fade"/>, if they are on that fade's steps and it has one left,
    /// and returns whether they changed: a fade ends on the update they do not.
    /// </summary>
    private bool StepFade(ColourChange[] fade)
    {
        if (!ReferenceEquals(_fade, fade) || _fadeStep >= fade.Length)
            return false;
        ColourChange colours = fade[_fadeStep++];
        if (Visual is { } visual)
            colours.ShowOn(visual, FadeColours);
        return true;
    }

    /// <summary>Counts one update of a wait that is running, and returns whether that ended it.</summary>
    private static bool Ends(ref Countdown wait)
    {
        if (wait.IsOver)
            return false;
        wait = wait.Stepped();
        return wait.IsOver;
    }

    /// <summary>Watches Samus for one update, and appears if she has stood still, or kept one course, long enough.</summary>
    private void Watch()
    {
        (int X, int Y) samus = (Target.X.Whole, Target.Y.Whole);
        bool still = _hasStillBox && Math.Abs(samus.X - _lastSamus.X) <= 1 && Math.Abs(samus.Y - _lastSamus.Y) <= 1
            && samus.X - _lastSamus.X < 1 && samus.Y - _lastSamus.Y < 1;
        if (still)
        {
            if (Ends(ref _still))
            {
                _course = (0, 0);
                Appear(samus);
                return;
            }
        }
        else
        {
            _still = Countdown.Of(Values.StillUpdates);
            int across = Math.Sign(samus.X - _lastSamus.X), down = Math.Sign(samus.Y - _lastSamus.Y);
            if (across != _course.X)
            {
                _course = (across, _course.Y);
                _steady = Countdown.Of(Values.SteadyCourseUpdates);
            }
            else if (down != _course.Y)
            {
                _course = (_course.X, down);
                _steady = Countdown.Of(Values.SteadyCourseUpdates);
            }
            else if (Ends(ref _steady))
            {
                Appear(samus);
                return;
            }
        }

        _lastSamus = samus;
        _hasStillBox = true;
    }

    /// <summary>Appears ahead of Samus along her course, and starts flickering in.</summary>
    private void Appear((int X, int Y) samus)
    {
        // Heading up and to the right, it appears level with her: the cartridge's table has it so.
        // Only its whole pixels are put there: the part of a pixel its last bobbing left it at stays.
        int down = _course is (1, -1) ? 0 : _course.Y;
        Position = new PixelPosition(
            Position.X.WithWhole(samus.X + _course.X * Values.LeadDistance), Position.Y.WithWhole(samus.Y + down * Values.LeadDistance));
        _doing = Doing.Brightening;
        _flickerWait = Countdown.Of(1);
        _flickerStep = 0;
        _still = Countdown.Of(Values.StillUpdates);
        _steady = Countdown.Of(Values.SteadyCourseUpdates);
    }

    /// <summary>Moves its flicker on by one update: at the end of a step that shows it, it is shown.</summary>
    private void Flicker()
    {
        if (_flickerWait.IsRunning)
        {
            _flickerWait = _flickerWait.Stepped();
            if (_flickerWait.IsRunning || _flickerStep >= _flicker.Count)
                return;
            (int updates, bool shows) = _flicker[_flickerStep++];
            _flickerWait = Countdown.Of(updates);
            if (!shows)
                return;
        }

        Visual?.SetShown(true);
    }
}
