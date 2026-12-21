using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Shows Samus: the timeline for what she is doing, the way she faces and where she aims, in the colours she shows
/// (<see cref="SamusColours"/>), with her flicker after a hit. It is stepped once per update, after she has acted, and only shows; nothing
/// in play reads it.
/// </summary>
/// <remarks>
/// Her timelines are named for her look, then the way she faces, then her aim: "standing_right_up". Where she has no
/// timeline of the whole name, the one without the aim is used, and failing that the one of the look alone. While
/// her energy is low, a timeline of any of those names with "_low" after it is used before them, and wearing the
/// varia or the gravity suit, one with "_suited" after it before those. A step's own offset places its picture, as
/// in any timeline.
/// <para>
/// As her look changes from one to another, a timeline named for both, then the way she faces, is played once
/// between them if her data has one: "falling_to_standing_right" is her landing. It is only shown; what she is doing
/// has already changed.
/// </para>
/// </remarks>
public partial class SamusVisual : Node2D
{
    /// <summary>How many updates pass between one echo being left and the next, how fast they close on her when she slows, and how fast they draw level.</summary>
    private const int EchoEvery = 4, EchoDepartureSpeed = 8, EchoLevelling = 2;

    private TimelinePlayer? _player;
    private string _playing = "";
    private string _look = "";
    private bool _passing;

    /// <summary>Whether her look is next shown from its first picture, held for what the picture showing had left (<see cref="ShowFirstPictureForTimeLeft"/>).</summary>
    private bool _firstPictureForTimeLeft;
    private TimelineStep? _shown;

    /// <summary>The step of her timeline she was last shown in; null with none shown.</summary>
    public TimelineStep? Shown => _shown;
    private readonly PixelPosition?[] _echoes = new PixelPosition?[2];
    private int _nextEcho;
    private int _echoesLeaving;

    /// <summary>Where the arm cannon's cover lies at one step of a timeline: from her place, the way it aims, and whether in front of her body.</summary>
    private readonly record struct CoverPlace(Vector2I At, string Aim, bool InFront);

    /// <summary>The arm cannon's cover, once her data has been read; none before.</summary>
    private ActorVisual? _cover;
    private int _coverSteadyUpdates;
    private Vector2I _coverOffset;
    private readonly HashSet<string> _coverOpenedBy = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string[]> _coverPictures = new(StringComparer.Ordinal);
    private readonly Dictionary<string, CoverPlace?[]> _coverPlaces = new(StringComparer.Ordinal);

    /// <summary>What she had selected as the cover last looked, and how many updates more it must stay so before the cover may move.</summary>
    private string _coverSelected = "";
    private int _coverUnsteady;

    /// <summary>The cover's picture, from slightly open to fully open, or -1 while it is closed; and whether it is opening (1), closing (-1) or still (0).</summary>
    private int _coverPicture = -1, _coverMoving;

    /// <summary>The look shown by how far she has rolled (her data's "ball_roll"), and the ball's radius; none before her data is read.</summary>
    private string _rollLook = "";
    private int _rollRadius;

    /// <summary>How far the ball has rolled to the right in all, and where she was, and in which room, as it was last shown rolling; no place while she is not in its look.</summary>
    private Pixels _rolled;
    private PixelPosition? _rolledFrom;
    private Engine.World.Room? _rolledIn;

    /// <summary>
    /// Reads the arm cannon's cover from her data ("arm_cannon"): "steady_updates", how many updates what she has
    /// selected must stay as it is before the cover opens or closes, the changing update counted; "opened_by", the
    /// selections that open it; "pictures", by the way it aims, slightly, half and fully open; "offset", where a
    /// picture's corner lies from the cover's place; and "places", by timeline, a group for each of its steps, empty
    /// where the step shows no cover, and otherwise its "x" and "y" from her place, its "aim" and whether it lies
    /// "in_front" of her body.
    /// </summary>
    public void ReadArmCannon(ArmCannonData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _coverSteadyUpdates = data.SteadyUpdates;
        _coverOffset = new Vector2I(data.Offset.X, data.Offset.Y);
        _coverOpenedBy.Clear();
        foreach (string item in data.OpenedBy)
            _coverOpenedBy.Add(item);
        _coverPictures.Clear();
        foreach ((string aim, List<string> pictures) in data.Pictures)
            _coverPictures[aim] = [.. pictures];
        if (_coverPictures.Values.Select(pictures => pictures.Length).Distinct().Count() != 1)
            throw new InvalidDataException("Samus's arm cannon gives the cover's aims different numbers of pictures, or none.");
        _coverPlaces.Clear();
        foreach ((string timeline, List<ArmCannonPlaceData> steps) in data.Places)
        {
            _coverPlaces[timeline] = [.. steps.Select(step => step.Aim is { } aim
                ? new CoverPlace(
                    new Vector2I(step.X ?? throw NoPlace(timeline), step.Y ?? throw NoPlace(timeline)), aim, step.InFront ?? throw NoPlace(timeline))
                : (CoverPlace?)null)];
        }

        static InvalidDataException NoPlace(string timeline) =>
            new($"A step of the arm cannon's places in \"{timeline}\" gives an aim and not its x, y and whether it is in front.");

        (_coverSelected, _coverUnsteady, _coverPicture, _coverMoving) = ("", _coverSteadyUpdates, -1, 0);
        if (_cover is null)
        {
            // Behind her body to begin with, in front of her echoes.
            _cover = new ActorVisual { Name = "ArmCannon", Visible = false };
            AddChild(_cover);
            if (GetNodeOrNull<ActorVisual>("Picture") is { } picture)
                MoveChild(_cover, picture.GetIndex());
        }
    }

    /// <summary>
    /// Reads the ball's roll from her data ("ball_roll"): the "look" whose timelines are shown by how far she has
    /// rolled rather than played, and the ball's "radius" in pixels. Each such timeline is the ball turned through a
    /// whole turn, clockwise, over its steps, so the step shown is how far the ball's rim has rolled, a step for each
    /// share of its round.
    /// </summary>
    public void ReadBallRoll(BallRollData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _rollLook = data.Look;
        _rollRadius = data.Radius;
        if (_rollRadius <= 0)
            throw new InvalidDataException("Samus's ball roll gives the ball no radius.");
    }

    /// <summary>Shows <paramref name="samus"/> as she is at the end of this update.</summary>
    public void Show(Samus samus)
    {
        ActorVisual? picture = GetNodeOrNull<ActorVisual>("Picture");
        if (picture is null)
            return;
        // Held still, she is shown as she was taken hold of: nothing of her pictures plays (#4595).
        if (samus.State is HeldState { ShownStill: true } && _shown is not null)
            return;
        StepCover(samus);

        string look = SamusLooks.Of(samus);
        string name = TimelineFor(samus, look);
        if (_firstPictureForTimeLeft && _player is not null && name.Length > 0)
        {
            (_look, _passing, _playing) = (look, false, name);
            _player.ShowFirstStepForTimeLeft(samus.Timelines.Get(name));
        }

        _firstPictureForTimeLeft = false;
        if (look != _look)
        {
            // A change of look may pass through a picture or two of its own before the new look's are shown.
            // The pictures between may be their own for the way she holds her weapon as the look changes: her aim's,
            // or, aiming level with the attack held, the firing ones.
            string passing = $"{_look}_to_{look}_{(samus.Facing == Facing.Right ? "right" : "left")}";
            string held = samus.Aim != Aim.Forward ? Samus.AimName(samus.Aim) : samus.Input.IsHeld(GameAction.Attack) ? "firing" : "";
            if (held.Length > 0 && samus.Timelines.Has($"{passing}_{held}"))
                passing = $"{passing}_{held}";
            _passing = _look.Length > 0 && samus.Timelines.Has(passing);
            _look = look;
            if (_passing)
                name = passing;
            _playing = "";
        }
        else if (_passing)
        {
            if (_player is { IsOver: false })
                name = _playing;
            else
                _passing = false;
        }

        StepRoll(samus);

        // Riding an elevator she is drawn on the even counts of the clock only; with FLASHING off, what the even counts
        // show stays up through the odd ones (#5082).
        bool flashes = samus.Flashes, onOddCount = samus.Room.Session.Clock.Updates % 2 != 0;
        bool missesRide = samus.State is RidingElevatorState && onOddCount;
        if (missesRide && !flashes && name == _playing && _player is not null)
            return;
        if (name.Length == 0 || (missesRide && flashes))
        {
            _shown = null;
            picture.Show("");
            _cover?.Show("");
            return;
        }

        if (name != _playing || _player is null)
        {
            _playing = name;
            _player = new TimelinePlayer(samus.Timelines.Get(name), HeldLonger(samus, asChangeBegins: true));
        }
        else if (!ShowsStride(samus) && !ShowsRoll() && !ShowsSpin(samus))
        {
            _player.Step(HeldLonger(samus, asChangeBegins: false));
            if (_passing && _player.IsOver)
            {
                // The passing pictures are done within this update: the look's own begin at once.
                _passing = false;
                _playing = TimelineFor(samus, look);
                if (_playing.Length == 0)
                {
                    _shown = null;
                    picture.Show("");
                    _cover?.Show("");
                    return;
                }

                _player = new TimelinePlayer(samus.Timelines.Get(_playing), HeldLonger(samus, asChangeBegins: false));
            }
        }

        // Her animation's start is its first picture's first update, as on the cartridge, and is not stepped: so the
        // step the next update falls in is the one this update shows. Running, she shows the picture of the stride
        // play counts her boost by, so her stride quickens through the boost's stages as play's does; as the ball, the
        // ball turned as far as it has rolled.
        int step = ShownStep(samus);
        _shown = _player.Timeline.Steps[step];
        picture.Show(_shown);
        samus.Colours.ShowOn(picture);

        // After a hit she flickers, hidden on the clock's odd updates and shown on its even ones, but not while she
        // is thrown back or reads as holding a shine.
        bool flickers = samus.IsInvincible && samus.State is not KnockedBackState && samus.Thrown is null && !samus.ReadsAsHoldingShine;
        Flicker(picture, flickers, flashes, onOddCount);

        // The cover is not shown on an elevator's ride, which draws her body alone, and it flickers after a hit
        // whatever she is doing; held steady, it goes by her body.
        ShowCover(samus, picture, samus.State is RidingElevatorState ? "" : _playing, step);
        if (_cover is { } cover)
            Flicker(cover, flashes ? samus.IsInvincible : flickers, flashes, onOddCount);
        StepEchoes(samus, picture);
    }

    /// <summary>
    /// Shows <paramref name="visual"/> as it <paramref name="flickers"/> after a hit: gone on the clock's odd counts, or, with
    /// FLASHING off, there on them all and seen through, as the Metroids' shells are (#4248).
    /// </summary>
    private static void Flicker(ActorVisual visual, bool flickers, bool flashes, bool onOddCount)
    {
        visual.SetShown(!flickers || !flashes || !onOddCount);
        visual.SelfModulate = visual.SelfModulate with { A = flickers && !flashes ? SeenThrough : 1 };
    }

    /// <summary>How much of her is drawn while she cannot be hurt again, with FLASHING off: half, as every other update shows her.</summary>
    private const float SeenThrough = 0.5f;

    /// <summary>Gives her pictures where they are loaded from. Called as she enters a room.</summary>
    public void Bind(ContentLibrary content)
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.Bind(content);
    }

    /// <summary>
    /// Leaves and moves her echoes. At full speed one of the two is left where she is every few updates, turn about,
    /// and while a shinespark flies, where she stood before it moved her. When she slows they close on her from behind,
    /// drawing level as they come, and are gone as they reach her. A shinespark's windup holds them until an update of
    /// it launches nothing, which sends them closing on her; its launch and its crash take them away.
    /// They are shown by the visuals "Echo1" and "Echo2", if her scene has them.
    /// </summary>
    private void StepEchoes(Samus samus, ActorVisual picture)
    {
        bool boosting = samus.IsBoosting && samus.State is not ShinesparkState;
        // Timed by the play time, not by the clock.
        bool due = samus.Room.Session.Progress.PlayUpdates % EchoEvery == 0;
        if (samus.State is ShinesparkState { IsWindingUp: false } spark)
        {
            if (spark.FlownFrom is not { } from)
            {
                (_echoes[0], _echoes[1], _nextEcho, _echoesLeaving) = (null, null, 0, 0);
            }
            else if (due)
            {
                _echoes[_nextEcho] = from;
                _nextEcho = 1 - _nextEcho;
            }
        }
        else if (samus.State is ShinesparkState { SendsEchoesOff: false } && _echoesLeaving == 0)
        {
            // Winding up, until an update of it launches nothing, echoes that are not closing on her stay where they
            // were left; from then they close on her.
        }
        else if (boosting && _echoesLeaving == 0)
        {
            if (due)
            {
                _echoes[_nextEcho] = samus.Position;
                _nextEcho = 1 - _nextEcho;
            }
        }
        else if (_echoes[0] is not null || _echoes[1] is not null)
        {
            if (_echoesLeaving == 0)
                _echoesLeaving = samus.Facing == Facing.Left ? -EchoDepartureSpeed : EchoDepartureSpeed;
            for (int echo = 0; echo < _echoes.Length; echo++)
            {
                if (_echoes[echo] is not { } at)
                    continue;
                int y = at.Y.Whole, level = samus.Position.Y.Whole;
                if (y != level)
                    y += y < level ? EchoLevelling : -EchoLevelling;
                int x = at.X.Whole + _echoesLeaving;
                bool reached = _echoesLeaving < 0 ? x < samus.Position.X.Whole : x >= samus.Position.X.Whole;
                _echoes[echo] = reached ? null : PixelPosition.FromWhole(x, y);
            }

            if (_echoes[0] is null && _echoes[1] is null)
                (_nextEcho, _echoesLeaving) = (0, 0);
        }
        else
        {
            _echoesLeaving = 0;
        }

        for (int echo = 0; echo < _echoes.Length; echo++)
        {
            if (GetNodeOrNull<ActorVisual>($"Echo{echo + 1}") is not { } shown)
                continue;
            if (_echoes[echo] is not { } at)
            {
                shown.Show("");
                continue;
            }

            ShowEchoOn(samus, shown, shows: true);
            shown.Position = new Vector2(at.X.Whole - samus.Position.X.Whole, at.Y.Whole - samus.Position.Y.Whole);
        }
    }

    /// <summary>
    /// Shows on <paramref name="echo"/> the whole picture her body last showed, in her colours: an echo of her repeats
    /// that and nothing of its own. It shows nothing when told not to, or before she has been shown.
    /// </summary>
    public void ShowEchoOn(Samus samus, ActorVisual echo, bool shows)
    {
        ArgumentNullException.ThrowIfNull(samus);
        ArgumentNullException.ThrowIfNull(echo);
        if (_shown is null || !shows)
        {
            echo.Show("");
            return;
        }

        echo.Show(_shown);
        samus.Colours.ShowOn(echo);
    }

    /// <summary>
    /// Shows her as her death has her, outside play's own update: the step given of one of her timelines, or the
    /// picture she last showed with none given, in her colours as they are now, whole and with no echo of her; or
    /// nothing of her at all.
    /// </summary>
    public void ShowDying(Samus samus, TimelineStep? step, bool shows)
    {
        ArgumentNullException.ThrowIfNull(samus);
        if (GetNodeOrNull<ActorVisual>("Picture") is not { } picture)
            return;
        if (step is not null)
            _shown = step;
        if (_shown is null || !shows)
        {
            picture.Show("");
        }
        else
        {
            picture.Show(_shown);
            samus.Colours.ShowOn(picture);
        }

        Flicker(picture, flickers: false, flashes: samus.Flashes, onOddCount: false);
        picture.Tint(Colors.White);
        _cover?.Show("");
        ClearEchoes();
        foreach (string echo in (string[])["Echo1", "Echo2"])
            GetNodeOrNull<ActorVisual>(echo)?.Show("");
    }

    /// <summary>
    /// Moves the arm cannon's cover on by one update, as the cartridge does every update she is shown. A change of
    /// what she has selected starts the wait again; once it is over, a cover not open or opening while what she has
    /// selected opens it begins to open, showing its first picture, and one open while nothing selected opens it
    /// begins to close, showing its last; a cover opening or closing shows its next picture each update, until open
    /// or closed, and is not looked at again until then.
    /// </summary>
    private void StepCover(Samus samus)
    {
        if (_cover is null)
            return;
        if (samus.Selected != _coverSelected)
            (_coverSelected, _coverUnsteady) = (samus.Selected, _coverSteadyUpdates - 1);
        else if (_coverUnsteady > 0)
            _coverUnsteady--;

        int open = _coverPictures.Values.First().Length - 1;
        if (_coverMoving != 0)
        {
            _coverPicture += _coverMoving;
            if (_coverPicture == open || _coverPicture < 0)
                _coverMoving = 0;
            return;
        }

        bool opens = _coverOpenedBy.Contains(_coverSelected);
        if (_coverUnsteady > 0 || opens == _coverPicture >= 0)
            return;
        (_coverPicture, _coverMoving) = opens ? (0, 1) : (open, -1);
    }

    /// <summary>
    /// Shows the arm cannon's cover where step <paramref name="step"/> of the timeline named <paramref name="timeline"/>
    /// places it, in front of her body or behind it, in her colours; or nothing, while it is closed or the step shows
    /// no cover.
    /// </summary>
    private void ShowCover(Samus samus, ActorVisual picture, string timeline, int step)
    {
        if (_cover is not { } cover)
            return;
        if (_coverPicture < 0 || !_coverPlaces.TryGetValue(timeline, out CoverPlace?[]? places) || places[step] is not { } place)
        {
            cover.Show("");
            return;
        }

        // Moved to the other side of her picture when it lies the other way.
        if (cover.GetIndex() > picture.GetIndex() != place.InFront)
            MoveChild(cover, picture.GetIndex());
        cover.PictureOffset = _coverOffset;
        cover.Position = place.At;
        cover.Show(_coverPictures[place.Aim][_coverPicture]);
        samus.Colours.ShowOn(cover);
    }

    /// <summary>
    /// How many updates longer than its own a picture of hers is held that begins now: as play holds her timed changes'
    /// (<see cref="Player.PictureHold"/>), whatever she is doing, as the cartridge adds her liquid's delay to every picture
    /// of every pose ($90:82DC, #5060), but none while she faces out of the screen, where it takes the delay away ($90:818B).
    /// </summary>
    private static int HeldLonger(Samus samus, bool asChangeBegins) => SamusLooks.FacesOut(samus) ? 0 : samus.PictureHold(asChangeBegins);

    /// <summary>Whether her running look is shown by the picture of her stride play is at, rather than played by itself: while she runs, once any pictures passed through on the way into the run are done.</summary>
    private bool ShowsStride(Samus samus) => !_passing && samus.State is RunningState;

    /// <summary>Whether her look is shown by how far she has rolled, rather than played by itself: as the ball, once any pictures passed through on the way into it are done.</summary>
    private bool ShowsRoll() => !_passing && _rollLook.Length > 0 && _look == _rollLook;

    /// <summary>
    /// Whether her spin's look is shown by the picture of the spin play counts, rather than played by itself: in the
    /// spin's own look, while play counts its pictures, once any pictures passed through on the way into it are done.
    /// Play holds each the longer in water as the cartridge does, and the look with it (#4501).
    /// </summary>
    private bool ShowsSpin(Samus samus) => !_passing && samus.State is SpinJumpingState { CountedPicture: not null } spin && _look == spin.Look;

    /// <summary>The step of the timeline being shown that shows her now: her stride's, her spin's, the ball's roll's, or the one the timeline has played to.</summary>
    private int ShownStep(Samus samus)
    {
        if (ShowsStride(samus))
            return samus.StridePicture;
        if (ShowsSpin(samus))
            return ((SpinJumpingState)samus.State).CountedPicture!.Value;
        if (!ShowsRoll())
            return _player!.StepIndex;

        // A whole turn of the ball is its round, shared out over the steps.
        int steps = _player!.Timeline.Steps.Count;
        double share = 2 * Math.PI * _rollRadius / steps;
        int turned = (int)Math.Floor(_rolled.ToNumber() / share) % steps;
        return turned < 0 ? turned + steps : turned;
    }

    /// <summary>
    /// Rolls the ball on by how far she has moved across since she was last shown, while she is in its look: it turns
    /// only as she moves, and keeps its turn when she stops or leaves the look. Moving to another room, or into the
    /// look, is no roll.
    /// </summary>
    private void StepRoll(Samus samus)
    {
        if (_rollLook.Length == 0 || _look != _rollLook)
        {
            _rolledFrom = null;
            return;
        }

        if (_rolledFrom is { } from && ReferenceEquals(_rolledIn, samus.Room))
            _rolled += samus.Position.X - from.X;
        (_rolledFrom, _rolledIn) = (samus.Position, samus.Room);
    }

    /// <summary>
    /// Has her look, as she is next shown, show its first picture at once, held for the updates the picture showing
    /// had left, with none passed through on the way: as the cartridge sets her picture number over a running hold.
    /// </summary>
    public void ShowFirstPictureForTimeLeft() => _firstPictureForTimeLeft = true;

    /// <summary>Takes her echoes away at once, as switching the speed booster off on the pause screen does.</summary>
    public void ClearEchoes() => (_echoes[0], _echoes[1], _nextEcho, _echoesLeaving) = (null, null, 0, 0);


    /// <summary>The name of the timeline that shows her now, or empty when her data has none for it.</summary>
    private static string TimelineFor(Samus samus, string look)
    {
        string facing = samus.Facing == Facing.Right ? "right" : "left";
        string aim = samus.HoldName;
        // The timeline that says most exactly how she stands, faces and aims is the one shown: her aim's before the
        // one for the way she faces, that before the look's own. Each of those may have another in its stead for
        // the suit she wears (she faces out of the screen in another pose) or for being short of energy (she
        // breathes faster), which is tried first; such a one never takes the place of a more exact timeline, so
        // short of energy she still shows her aim.
        bool suited = samus.SuitWorn != "power", low = samus.Inventory.Amount(Amounts.Energy) <= samus.Values.LowEnergy;
        foreach (string name in (string[])[$"{look}_{facing}_{aim}", $"{look}_{facing}", look])
        {
            string[] inItsStead = [name + "_suited_low", name + "_low", name + "_suited", name];
            bool[] applies = [suited && low, low, suited, true];
            for (int index = 0; index < inItsStead.Length; index++)
            {
                if (applies[index] && samus.Timelines.Has(inItsStead[index]))
                    return inItsStead[index];
            }
        }

        return "";
    }
}
