using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>Mother Brain's seeming death in her tank, the fall of its pipes, and the rising of her body.</summary>
/// <remarks>
/// Her data lists "tube_drops", the pipes that fall in turn: each the "effect" that shows it falling, or for one from
/// the "top", which hangs above the tank, the "shot" she launches it as; where it starts ("x", "y"); for one that falls
/// as an enemy how far down it falls ("floor") and its "half_width" and "half_height", by which it is solid to Samus
/// as it falls; the terrain "patch" that clears where it stood; how many updates pass before the next ("wait"); and
/// whether it is the "main" one, which carries her brain down with it and waits a "delay" before it falls. It also
/// lists "fake_death_explosions", "ascent_dust" and "sealed_wall_dust", the places of the blasts of her fall, the
/// dust of her rising and the dust of the wall shut behind Samus, and "sealed_wall_patches", "ceiling_patch" and
/// "mural_patches", which it names. What is listed in <see cref="ToldWhenLocked"/> is told "close" as Samus is held
/// still, after the pause that follows the wall's shutting.
/// </remarks>
public partial class MotherBrain
{
    private enum Descent
    {
        InitialPause,
        PauseBeforeLock,
        PauseBeforeMusic,
        PauseBeforeUnlock,
        PauseBeforeFlash,
        FadeToGrey,
        CollapseTubes,
    }

    private enum Ascent
    {
        DrawMural,
        SetUpBody,
        SetUpBrain,
        PauseForSuspense,
        PrepareForRising,
        WaitBeforePause,
        ContinuePausing,
        StartRising,
        Rise,
        WaitUntilStanding,
        ColoursReturn,
    }

    /// <summary>
    /// What is told "close" as Samus is held still once the wall has been shut behind her and a pause has passed: the
    /// part of the room the view is then kept out of. The cartridge shuts the view in with that hold, not with the wall.
    /// </summary>
    [Export]
    public Godot.Collections.Array<NodePath> ToldWhenLocked { get; set; } = [];

    private sealed record TubeDrop(string? Effect, string? Shot, int X, int Y, int Floor, string Patch, int Wait, bool Main, int Delay, Vector2I? HalfSize);

    /// <summary>How far below a pipe from the top its dust shows as it starts to fall, in pixels.</summary>
    private const int TopTubeDustBelow = 8;

    private sealed class FallingTube(Effect sprite, TubeDrop drop)
    {
        public Effect Sprite { get; } = sprite;

        /// <summary>What Samus stands on as it falls, for a pipe solid to her: one of her own colliders, kept on the pipe.</summary>
        public Collider? Solid { get; init; }

        /// <summary>
        /// Whether it waits for the next update to take its first step, as it does once made: it falls as one of the
        /// cartridge's enemies, and an enemy made on an update runs from the next.
        /// </summary>
        public bool WaitsForNextUpdate { get; set; } = true;

        public TubeDrop Drop { get; } = drop;

        public Pixels Speed { get; set; }

        public int Delay { get; set; }

        public int SmokeWait { get; set; }

        public int SmokePuff { get; set; }
    }

    private static readonly int[] TubeSmokeAcross = [-8, 2, -4, 6];

    private readonly List<TubeDrop> _tubeDrops = [];
    private readonly List<FallingTube> _fallingTubes = [];

    /// <summary>One of the cartridge's enemy places after her own that her falling pipes take.</summary>
    private sealed class PipePlace
    {
        /// <summary>The pipe that holds it, if one does.</summary>
        public FallingTube? Holder { get; set; }

        /// <summary>The part of a pixel, down, that what last held it left there.</summary>
        public int PartLeft { get; set; }
    }

    /// <summary>
    /// The enemy places her falling pipes take, in the cartridge's order: each pipe that falls as an enemy takes the
    /// first one free as it is made, and with her Zebetites gone those are the same few places each time. A place is
    /// given only whole pixels by what takes it, and a pipe that bursts is removed and not killed, so each pipe that
    /// takes a place starts with the part of a pixel the last one left there.
    /// </summary>
    private readonly List<PipePlace> _pipePlaces = [];

    /// <summary>
    /// The part of a pixel, down, left in the first of those places, which the giant Metroid takes last of all and
    /// arrives with: none where no pipe has held it since her fall began.
    /// </summary>
    internal int PartOfAPixelLeftInFirstPlace => _pipePlaces.Count == 0 ? 0 : _pipePlaces[0].PartLeft;
    private readonly List<PixelPosition> _fakeDeathExplosions = [];
    private readonly List<PixelPosition> _ascentDust = [];
    private readonly List<PixelPosition> _sealedWallDust = [];
    private readonly List<string> _sealedWallPatches = [];
    private readonly List<string> _muralPatches = [];
    private string _ceilingPatch = "";
    private Descent _descent;
    private Ascent _ascent;
    private int _nextTube;
    private int _nextDust;
    private bool _tubeFallen;
    private int _tubeWait;
    private int _explosionWait;
    private int _nextExplosion;
    private int _nextMural;
    private int _greyStep;
    private int _greyWait;
    private bool _flashing;

    /// <summary>
    /// Her room's colours at each image of the flash her false death starts, each shown for
    /// <see cref="_roomFlashImageUpdates"/> updates, over and over, and the steady grey the room keeps once her brain
    /// lands ("room_flash": "images", "image_updates" and "grey").
    /// </summary>
    private readonly List<Engine.Ui.ColourChange> _roomFlash = [];
    private int _roomFlashImageUpdates;
    private Engine.Ui.ColourChange _roomGrey = Engine.Ui.ColourChange.None;

    /// <summary>How many updates her room has flashed.</summary>
    private int _roomFlashed;

    /// <summary>The name her room's flash, and the grey it leaves, are shown under.</summary>
    private const string RoomFlash = "MotherBrainRoomFlash";

    /// <summary>
    /// Shows her room's flash one update further on. Its images are counted from the update it starts, which shows
    /// none, so the first is seen one update less than the rest.
    /// </summary>
    private void StepRoomFlash()
    {
        _roomFlashed++;
        Room.Recolour(RoomFlash, _roomFlash[_roomFlashed / _roomFlashImageUpdates % _roomFlash.Count]);
    }

    private void ReadFakeDeathValues()
    {
        _tubeDrops.Clear();
        _tubeDrops.AddRange(Values.TubeDrops.Select(drop => new TubeDrop(
            drop.Effect, drop.Shot, drop.X, drop.Y, drop.Floor ?? 0, drop.Patch, drop.Wait, drop.Main ?? false, drop.Delay ?? 0,
            drop.HalfWidth is { } halfWidth
                ? new Vector2I(halfWidth, drop.HalfHeight ?? throw new InvalidDataException("A drop of Mother Brain's tubes gives its half width and not its half height."))
                : null)));
        foreach ((List<PixelPosition> places, List<Point> given) in new[]
                 {
                     (_fakeDeathExplosions, Values.FakeDeathExplosions), (_ascentDust, Values.AscentDust), (_sealedWallDust, Values.SealedWallDust),
                 })
        {
            places.Clear();
            places.AddRange(given.Select(place => PixelPosition.FromWhole(place.X, place.Y)));
        }

        foreach ((List<string> patches, List<string> given) in new[] { (_sealedWallPatches, Values.SealedWallPatches), (_muralPatches, Values.MuralPatches) })
        {
            patches.Clear();
            patches.AddRange(given);
        }

        _ceilingPatch = Values.CeilingPatch;
        MotherBrainFlashData flash = Values.RoomFlash;
        _roomFlash.Clear();
        _roomFlash.AddRange(flash.Images.Select(Engine.Ui.ColourChange.From));
        _roomFlashImageUpdates = flash.ImageUpdates;
        _roomGrey = Engine.Ui.ColourChange.From(flash.Grey);
        ReadLateFightValues();
    }

    /// <summary>
    /// Begins her seeming death: the way back is walled off, and so is her way out again where a randomizer's world has it
    /// stand open before her death opens it (#5058, Map Rando's <c>fix_mb_escape_door</c>).
    /// </summary>
    private void BeginDescent()
    {
        foreach (string opened in Values.EscapeDoorChange.Steps.Select(step => step.Patch).OfType<string>().Where(Room.Terrain.IsPatchApplied))
            Room.Play(PatchSequence.Reverting(opened));
        foreach (PixelPosition dust in _sealedWallDust)
            Leave(Values.DustEffect, dust);
        foreach (string patch in _sealedWallPatches)
            Room.Play(PatchSequence.Applying(patch));
        CurrentStage = Stage.Descent;
        _descent = Descent.InitialPause;
    }

    private void StepDescent(Player samus)
    {
        // The room flashes, and she does not; she only greys.
        if (_flashing)
            StepRoomFlash();

        switch (_descent)
        {
            case Descent.InitialPause:
                (_descent, PhaseTimer) = (Descent.PauseBeforeLock, 65);
                goto case Descent.PauseBeforeLock;

            case Descent.PauseBeforeLock:
                if (--PhaseTimer > 0)
                    break;

                // The cartridge's lock here stops her as she is, in the air or mid-stride, and letting go has her go on.
                samus.HoldAsTheyAre(shownStill: true);
                // The view is shut in with the hold.
                foreach (NodePath path in ToldWhenLocked)
                {
                    (GetNode(path) as ITriggerTarget ?? throw new InvalidOperationException($"Mother Brain is to tell \"{path}\" that her room is shut, but that is nothing that can be told."))
                        .Triggered("close");
                }
                (_descent, PhaseTimer) = (Descent.PauseBeforeMusic, 33);
                goto case Descent.PauseBeforeMusic;

            case Descent.PauseBeforeMusic:
                if (--PhaseTimer > 0)
                    break;
                Room.Session.Sounds.RequestMusic("");
                Compatibility.CartridgeSounds.Of(Room.Session).AskMusicSet("mother_brain");
                (_descent, PhaseTimer) = (Descent.PauseBeforeUnlock, 13);
                goto case Descent.PauseBeforeUnlock;

            case Descent.PauseBeforeUnlock:
                if (--PhaseTimer > 0)
                    break;
                if (samus.State is HeldState)
                    samus.Release();
                (_descent, PhaseTimer) = (Descent.PauseBeforeFlash, 9);
                goto case Descent.PauseBeforeFlash;

            case Descent.PauseBeforeFlash:
                if (--PhaseTimer > 0)
                    break;
                (_flashing, _roomFlashed) = (true, 0);
                Room.Liquid?.HeadFor(_liquidDrain.Height, _liquidDrain.Speed, _liquidDrain.Delay);
                (_nextTube, _tubeFallen, _tubeWait) = (0, false, 1);
                _pipePlaces.Clear();
                (_greyStep, _greyWait) = (0, 1);
                Room.Play(PatchSequence.Applying(_ceilingPatch));
                _descent = Descent.FadeToGrey;
                break;

            case Descent.FadeToGrey:
                // Each step of her brain's grey shows from the update it is reached on.
                if (--_greyWait <= 0)
                {
                    _greyWait = Values.FakeDeathGreyStepUpdates;
                    Colours.ShowFakeDeathGrey(_greyStep);
                    if (++_greyStep >= Colours.FakeDeathSteps)
                        _descent = Descent.CollapseTubes;
                }

                StepTubeCollapse();
                StepFakeDeathExplosions();
                break;

            case Descent.CollapseTubes:
                StepTubeCollapse();
                StepFakeDeathExplosions();
                break;

            default:
                throw new InvalidOperationException($"Mother Brain's fall has no step {_descent}.");
        }
    }

    /// <summary>A blast goes off every few updates, at places that come round in turn; as often as not it is only smoke.</summary>
    private void StepFakeDeathExplosions()
    {
        if (_explosionWait > 0 && --_explosionWait > 0)
            return;
        _explosionWait = 9;
        if (_fakeDeathExplosions.Count == 0)
            return;
        PixelPosition at = _fakeDeathExplosions[_nextExplosion];
        _nextExplosion = (_nextExplosion + 1) % _fakeDeathExplosions.Count;
        Leave((Random.Last.Number & 0xFFFF) < 16384 ? Values.SmokeEffect : Values.ExplosionEffect, at);
        Sound(Values.ExplosionSound);
    }

    /// <summary>The pipes of her tank let go one after another; where each stood is cleared the update after it falls.</summary>
    private void StepTubeCollapse()
    {
        if (_nextTube >= _tubeDrops.Count)
            return;
        TubeDrop drop = _tubeDrops[_nextTube];
        if (!_tubeFallen)
        {
            if (_nextTube > 0 && --_tubeWait > 0)
                return;
            _tubeFallen = true;

            // A pipe about the top of her tank is one of her shots, as on the cartridge: it falls itself, and one the
            // room has no place for is not launched, nor raises its dust.
            PixelPosition from = PixelPosition.FromWhole(drop.X, drop.Y);
            if (drop.Shot is { } shot)
            {
                if (!Room.HasFreePlace)
                    return;
                Fire(shot, from, PixelVelocity.Zero);
                Leave(Values.DustEffect, PixelPosition.FromWhole(drop.X, drop.Y + TopTubeDustBelow));
                return;
            }

            if (LeaveEffect(drop.Effect ?? throw new InvalidOperationException("A pipe of Mother Brain's tank that is not launched has no effect to show it."), from) is not { } sprite)
                return;
            var tube = new FallingTube(sprite, drop) { Delay = drop.Delay, Solid = SolidFor(drop) };
            KeepSolidOn(tube);

            // The pipe takes the first of her pipes' places that is free, and starts with what was left there.
            PipePlace place = _pipePlaces.FirstOrDefault(free => free.Holder is null) ?? new PipePlace();
            if (!_pipePlaces.Contains(place))
                _pipePlaces.Add(place);
            place.Holder = tube;
            tube.Sprite.Position = new PixelPosition(tube.Sprite.Position.X, tube.Sprite.Position.Y.WithFraction(place.PartLeft));

            _fallingTubes.Add(tube);
            return;
        }

        Room.Play(PatchSequence.Applying(drop.Patch));
        _tubeWait = drop.Wait;
        _tubeFallen = false;
        _nextTube++;
    }

    /// <summary>
    /// Lets the falling pipes fall, once her own step and her push are over: on the cartridge each is an enemy of its
    /// own, taking its turn after hers. The main one carries her brain down; where it lands, her body is waiting.
    /// </summary>
    private void StepFallingTubes()
    {
        Pixels gravity = Pixels.FromNumber(0.0234375);
        foreach (FallingTube tube in _fallingTubes.ToList())
        {
            if (tube.WaitsForNextUpdate)
            {
                tube.WaitsForNextUpdate = false;
                continue;
            }

            if (tube.Delay > 0 && --tube.Delay > 0)
                continue;
            tube.Speed += gravity;
            tube.Sprite.Position += new PixelOffset(Pixels.Zero, tube.Speed);
            int y = tube.Sprite.Position.Y.Whole;
            KeepSolidOn(tube);
            bool landed;
            if (tube.Drop.Main)
            {
                tube.Sprite.Visible = y < 244;
                HeadPosition = new PixelPosition(HeadPosition.X, Pixels.FromWhole(y - 56));
                landed = HeadPosition.Y.Whole >= 196;
            }
            else
            {
                landed = y >= tube.Drop.Floor;
            }

            if (!landed)
            {
                // Only the pipes that stood about the tank trail dust as they fall.
                if (tube.SmokeWait > 0 && --tube.SmokeWait > 0)
                    continue;
                tube.SmokeWait = 9;
                tube.SmokePuff = (tube.SmokePuff + 1) % TubeSmokeAcross.Length;
                Leave(Values.DustEffect, PixelPosition.FromWhole(tube.Sprite.Position.X.Whole + TubeSmokeAcross[tube.SmokePuff], 208));
                continue;
            }

            if (tube.Drop.Main)
                LandBrain();

            // It is gone before what it ends in is left.
            Room.Remove(tube.Sprite);
            _fallingTubes.Remove(tube);
            if (tube.Solid is { } solid)
            {
                Room.Collision.Unregister(solid);
                solid.QueueFree();
            }

            // It bursts.
            Leave(Values.ExplosionEffect, tube.Sprite.Position);
            Sound(Values.ExplosionSound);
            PipePlace held = _pipePlaces.Single(place => ReferenceEquals(place.Holder, tube));
            (held.Holder, held.PartLeft) = (null, tube.Sprite.Position.Y.Fraction);
        }
    }

    /// <summary>
    /// The solid a pipe that falls as one of the cartridge's enemies stands as, solid to Samus by its radius about
    /// where it starts; none for a pipe from the top, which is one of the cartridge's shots.
    /// </summary>
    private Collider? SolidFor(TubeDrop drop)
    {
        if (drop.HalfSize is not { } half)
            return null;
        var solid = new Collider { Name = $"TubeSolid{_nextTube}", Role = ColliderRole.Solid, Size = new Vector2I(half.X * 2, half.Y * 2) };
        AddChild(solid);
        Room.Collision.Register(solid);
        return solid;
    }

    /// <summary>Keeps a falling pipe's solid about the pipe, wherever she herself is.</summary>
    private void KeepSolidOn(FallingTube tube)
    {
        if (tube.Solid is not { } solid || tube.Drop.HalfSize is not { } half)
            return;
        PixelPosition at = tube.Sprite.Position;
        solid.Rect = new PixelRect(at.X.Whole - half.X - Position.X.Whole, at.Y.Whole - half.Y - Position.Y.Whole, half.X * 2, half.Y * 2);
    }

    /// <summary>Her brain comes to rest on the floor, and the room is still.</summary>
    private void LandBrain()
    {
        // The room's flash stops, and it keeps its steady grey; the acid lies still from the next update on.
        _flashing = false;
        Room.Liquid?.Still();
        Room.Recolour(RoomFlash, _roomGrey);
        Room.Shake(3, 32, ShakeWay.Down, ShakeReach.Everything);
        HeadPosition = new PixelPosition(HeadPosition.X, Pixels.FromWhole(196));
        Position = PixelPosition.FromWhole(StandingPlace.X, StandingPlace.Y);
        (LowerNeck, UpperNeck, NeckTurn) = (72 * 256, 80 * 256, NeckSteady);
        CurrentStage = Stage.Ascent;
        _ascent = Ascent.DrawMural;
        _nextMural = 0;
    }

    private void StepAscent()
    {
        switch (_ascent)
        {
            case Ascent.DrawMural:
                // The wall behind her shows through, two rows an update. Each is a room object of hers on the
                // cartridge, which changes the room once Samus has moved: here, at the terrain's own turn.
                for (int row = 0; row < 2 && _nextMural < _muralPatches.Count; row++)
                    Room.Play(PatchSequence.Applying(_muralPatches[_nextMural++]));
                if (_nextMural >= _muralPatches.Count)
                    _ascent = Ascent.SetUpBody;
                break;

            case Ascent.SetUpBody:
                // Her second phase's colours are loaded as her body is set up.
                Colours.ShowSecondPhase();
                _ascent = Ascent.SetUpBrain;
                break;

            case Ascent.SetUpBrain:
                BrainOnNeck = true;
                BodyTouches = false;
                HeadHealth = Values.SecondPhaseHealth;
                (_ascent, PhaseTimer) = (Ascent.PauseForSuspense, 129);
                goto case Ascent.PauseForSuspense;

            case Ascent.PauseForSuspense:
                if (--PhaseTimer > 0)
                    break;
                (_ascent, PhaseTimer) = (Ascent.PrepareForRising, 33);
                goto case Ascent.PrepareForRising;

            case Ascent.PrepareForRising:
                if (--PhaseTimer > 0)
                    break;
                PlayHead("whole_head_mouth_closed");
                (_ascent, PhaseTimer) = (Ascent.WaitBeforePause, 12);
                goto case Ascent.WaitBeforePause;

            case Ascent.WaitBeforePause:
                if (--PhaseTimer > 0)
                    break;
                (_ascent, PhaseTimer) = (Ascent.ContinuePausing, 257);
                goto case Ascent.ContinuePausing;

            case Ascent.ContinuePausing:
                if (--PhaseTimer > 0)
                    break;
                Position = PixelPosition.FromWhole(StandingPlace.X, StandingPlace.Y);
                (BodyTouches, BrainTouches, NeckTouches) = (true, true, true);
                _ascent = Ascent.StartRising;
                break;

            case Ascent.StartRising:
                Play("crouched", restart: true);
                Visual?.SetShown(true);
                Position = PixelPosition.FromWhole(StandingPlace.X, StandingPlace.Y);
                if (FightMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(FightMusic);
                Room.Shake(1, 256, ShakeWay.Both, ShakeReach.Tiles);
                (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (NeckRising, true, NeckMove.Raise, NeckMove.Lower);
                _ascent = Ascent.Rise;
                break;

            case Ascent.Rise:
                if (Room.Session.Clock.Updates % 4 != 0)
                    break;
                if (_ascentDust.Count > 0)
                {
                    Leave(Random.Last.Part(8, 1) == 1 ? Values.BigDustEffect : Values.DustEffect, _ascentDust[_nextDust]);
                    _nextDust = (_nextDust + 1) % _ascentDust.Count;
                    Sound(Values.AscentDustSound);
                }

                Position -= PixelOffset.FromWhole(0, 2);
                if (Position.Y.Whole > RisenY)
                    break;
                Position = new PixelPosition(Position.X, Pixels.FromWhole(RisenY));
                Room.RunShake(0);
                Play("stand_after_crouch_slow", restart: true);
                _ascent = Ascent.WaitUntilStanding;
                break;

            case Ascent.WaitUntilStanding:
                if (CurrentPose != Pose.Standing)
                    break;
                (_greyStep, _greyWait) = (Colours.FakeDeathSteps, 1);
                _ascent = Ascent.ColoursReturn;
                break;

            case Ascent.ColoursReturn:
                // Each step of her colours' return shows for its updates, the last as well: the fight goes on only
                // on the update after the last has had them.
                if (--_greyWait > 0)
                    break;
                if (_greyStep > 0)
                {
                    _greyWait = Values.FromGreyStepUpdates;
                    Colours.ShowFakeDeathReturn(Colours.FakeDeathSteps - _greyStep--);
                    break;
                }

                CurrentForm = Form.SecondPhase;
                Drools = true;
                (LowerNeckMove, UpperNeckMove, NeckTurn) = (NeckMove.Lower, NeckMove.Lower, NeckFast);
                CurrentStage = Stage.SecondPhase;
                (_fight, PhaseTimer) = (Fight.StretchingShakeHead, 24);
                break;

            default:
                throw new InvalidOperationException($"Mother Brain's rising has no step {_ascent}.");
        }
    }
}
