using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// What follows once Mother Brain's second health is gone. She gathers a great beam and fires it: it throws Samus
/// to the far wall, pins her there and drains her energy and her ammunition, and lets her drop. With Samus still
/// strong she does it again; with Samus weak she toys with her, and then gathers a last beam, which the giant
/// Metroid takes instead. It drains her until she stands grey and lifeless, heals Samus, and shields her when
/// Mother Brain wakes and turns her rings on it.
/// </summary>
/// <remarks>
/// Her brain plays "charging_rainbow_beam", "firing_rainbow_beam", "two_onion_rings_phase2", "dying_drool",
/// "stretching_phase3", "attacking_baby_metroid" and "four_onion_rings_phase3" here, with the cues
/// "aim_rings_at_baby", "count_baby_attack", "reset_baby_attacks" and "baby_attack_sound". Her "Beam"
/// (<see cref="MotherBrainBeam"/>) draws the beam. Her data gives "rainbow_explosions", the places from Samus of the
/// blasts of the beam. Her glows shine only while her colours go round the rainbow as she fires it (#4711).
/// </remarks>
public partial class MotherBrain
{
    /// <summary>The definition of the giant Metroid that comes to Samus's aid, a data file of the assets.</summary>
    [Export]
    public string Baby { get; set; } = "";

    /// <summary>
    /// Her room's colours with its lights out, and at each step of their coming back, as her data gives them
    /// ("room_lights": "out", and the list "back", whose last stays).
    /// </summary>
    private Engine.Ui.ColourChange _lightsOut = Engine.Ui.ColourChange.None;
    private readonly List<Engine.Ui.ColourChange> _lightsBack = [];

    /// <summary>The name her room's lights are shown under.</summary>
    private const string RoomLights = "MotherBrainLights";

    /// <summary>What is told to "start" as the alarm of her death begins: the room sequence that writes the warning out, which she waits for.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> ToldWhenEscapeBegins { get; set; } = [];

    internal enum Late
    {
        RainbowBeam,
        FinishingOff,
        Drained,
        Reviving,
        ThirdPhase,
        Dying,
    }

    internal enum Rainbow
    {
        ExtendNeck,
        StartCharging,
        RetractNeck,
        WaitForCharge,
        ExtendNeckDown,
        StartFiring,
        MoveSamusTowardWall,
        PinSamusToWall,
        StartDrainingSamus,
        DrainingSamus,
        FinishFiring,
        LetSamusFall,
        WaitForSamusToLand,
        LowerHead,
        DecideNextAction,
    }

    private enum FinishOff
    {
        AttackUntilSamusIsLow,
        StandUp,
        Admire,
        ChargeFinalBeam,
        BringInBaby,
        FireFinalBeam,
        FinalBeamHolding,
    }

    private enum Drain
    {
        TakenAback,
        RegainBalance,
        FiringRainbowBeam,
        RainbowBeamRunOut,
        MoveToBackOfRoom,
        SlumpOnceNeckIsRaised,
        WaitBeforeGreying,
        TransitionToGrey,
    }

    private enum Revival
    {
        InanimateGrey,
        ShowSignsOfLife,
        TransitionFromGrey,
        WakeUp,
        WakeUpStretch,
        WalkUpToBaby,
        PrepareNeckForBabyDeath,
        FinishPreparingForBabyDeath,
        MurderBabyAttack,
        MurderBabyAttackCooldown,
        PrepareForFinalBabyAttack,
        ExecuteFinalBabyAttack,
        FinalBabyAttackHolding,
    }

    /// <summary>One stage of her stagger as the Metroid drains her: how she walks, how fast her neck turns, and how long she then pauses.</summary>
    private sealed record Stagger(string Speed, int NeckTurn, int Pause, bool Forward, bool BeamRunsOut = false);

    private static readonly Stagger[] Staggers =
    [
        new("really_fast", 1280, 16, Forward: true), new("really_fast", 1280, 16, Forward: false),
        new("medium", 512, 32, Forward: true), new("medium", 512, 32, Forward: false),
        new("slow", 192, 48, Forward: true), new("slow", 192, 48, Forward: false),
        new("really_slow", 64, 64, Forward: true, BeamRunsOut: true), new("really_slow", 64, 64, Forward: false),
    ];

    /// <summary>Where Samus is thrown to and held by the beam, in the room's pixels.</summary>
    private const int BeamWallX = 235, BeamCeiling = 48, BeamFloor = 192, BeamMiddleY = 124;

    /// <summary>The narrowest and widest the beam gets and how fast it widens, in halves of a step of angle.</summary>
    private const int BeamNarrowest = 4, BeamWidest = 24, BeamWidening = 3;

    private readonly List<PixelOffset> _rainbowExplosions = [];
    private readonly List<(Effect Blast, PixelOffset From)> _followingBlasts = [];
    /// <summary>The part of her late fight she is in.</summary>
    internal Late LateStage { get; set; }
    /// <summary>The step of her rainbow beam she is at.</summary>
    internal Rainbow RainbowStage { get; set; }
    private FinishOff _finishOff;
    private Drain _drain;
    private Revival _revival;
    private int _beamWidth;

    /// <summary>The way the beam points, in 256ths of a turn from straight down toward the right.</summary>
    private int _beamAngle;

    private int _beamExplosionWait;
    private int _nextBeamExplosion;
    private bool _beamSounding;
    private PixelVelocity _samusFall;
    private bool _babyCalled;
    private MotherBrainBaby? _baby;
    private int _babyAttacks;
    private bool _isCorpse;
    private bool _hasRevived;
    private bool _showsHealth;
    private bool _rainbowColours;
    private int _rainbowColour;
    private int _stagger;
    private int _staggerPause;
    private string _staggerSpeed = "really_fast";

    /// <summary>Whether the Metroid has drained the life from her; she stays so until she wakes.</summary>
    public bool IsDrainedLifeless => _isCorpse || _hasRevived;

    private void ReadLateFightValues()
    {
        _rainbowExplosions.Clear();
        _rainbowExplosions.AddRange(Values.RainbowExplosions.Select(place => PixelOffset.FromWhole(place.X, place.Y)));
        ReadDeathValues();
    }

    /// <summary>Her second health is gone: she begins to gather her great beam.</summary>
    private void BeginLateFight()
    {
        CurrentStage = Stage.LateFight;
        LateStage = Late.RainbowBeam;
        _babyCalled = false;
        BeginExtendingNeck();
    }

    private void StepLateFight(Player samus)
    {
        _rainbowColours = false;
        StepFollowingBlasts(samus);
        StepBodyBlasts();
        StepFlyingFragments();
        bool again;
        do
        {
            again = LateStage switch
            {
                Late.RainbowBeam => StepRainbow(samus),
                Late.FinishingOff => StepFinishOff(samus),
                Late.Drained => StepDrain(),
                Late.Reviving => StepRevival(),
                Late.ThirdPhase => StepThirdPhase(),
                Late.Dying => StepDeath(samus),
                _ => throw new InvalidOperationException($"Mother Brain's late fight has no stage {LateStage}."),
            };
        }
        while (again && !IsDead);

        if (IsDead)
            return;
        StepLateColours();
        ShowBeam();
    }

    /// <summary>What a hit on her head does to her advance in the late fight.</summary>
    private void OnLateFightHeadHit(Hit hit, bool missile)
    {
        bool beam = hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Charged)]);
        if (CurrentForm != Form.ThirdPhase || !beam)
        {
            WalkCredit = missile ? 0 : Math.Max(0, WalkCredit - 256);
            return;
        }

        // The hyper beam costs her more than a step; without that much to lose, it throws her head back.
        if (WalkCredit >= HyperBeamCost)
        {
            WalkCredit -= HyperBeamCost;
            return;
        }

        WalkCredit = 0;
        (_thirdNeck, PhaseTimer) = (ThirdNeck.StartHyperBeamRecoil, 1);
    }

    /// <summary>Acts on the cues of her brain's timelines that only her late fight gives.</summary>
    private void OnLateFightHeadCue(string[] parts, Player samus)
    {
        switch (parts[0])
        {
            case "aim_rings_at_baby":
                if (_baby is not { } baby || !IsInstanceValid(baby) || baby.IsDead)
                    throw new InvalidOperationException("Mother Brain aims her rings at the giant Metroid, but it is not here.");
                AimRings(baby.Position);
                break;

            case "count_baby_attack":
                _babyAttacks = Math.Min(_babyAttacks + 1, 12);
                break;

            case "reset_baby_attacks":
                _babyAttacks = 0;
                break;

            case "baby_attack_sound":
                // Her eleventh volley in a row is silent.
                if (_babyAttacks != 11)
                    Sound(Values.AttackCrySound);
                break;

            default:
                throw new InvalidOperationException($"Mother Brain's brain timeline \"{_headPlaying}\" gives the cue \"{string.Join(':', parts)}\", which she does not know.");
        }
    }

    // ---- The great beam ----

    private void BeginExtendingNeck()
    {
        PlayHead("neutral_phase2");
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (NeckSlow, true, NeckMove.BobDown, NeckMove.BobUp);
        (RainbowStage, PhaseTimer) = (Rainbow.StartCharging, 257);
    }

    /// <summary>Draws her head back.</summary>
    private void RetractHead() =>
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (NeckRising, true, NeckMove.Raise, NeckMove.Lower);

    private bool StepRainbow(Player samus)
    {
        switch (RainbowStage)
        {
            case Rainbow.ExtendNeck:
                BeginExtendingNeck();
                return false;

            case Rainbow.StartCharging:
                if (--PhaseTimer > 0)
                    return false;
                PlayHead("charging_rainbow_beam");
                RainbowStage = Rainbow.RetractNeck;
                return true;

            case Rainbow.RetractNeck:
                if (!WalkBackward(40, "really_slow"))
                    return false;
                RetractHead();
                (RainbowStage, PhaseTimer) = (Rainbow.WaitForCharge, 257);
                return true;

            case Rainbow.WaitForCharge:
                if (--PhaseTimer > 0)
                    return false;
                Sound(Values.ChargeStopSound);
                RainbowStage = Rainbow.ExtendNeckDown;
                return true;

            case Rainbow.ExtendNeckDown:
                samus.Weapons.WaitAtLeast(8);
                (LowerNeckMove, UpperNeckMove, NeckTurn) = (NeckMove.Lower, NeckMove.Lower, NeckFast);
                (RainbowStage, PhaseTimer) = (Rainbow.StartFiring, 17);
                return true;

            case Rainbow.StartFiring:
                WidenBeam();
                AimBeam(samus);
                // She holds her fire while one of Samus's power bombs is going off.
                if (!Room.Projectiles.OfType<PowerBomb>().Any() && --PhaseTimer <= 0)
                    StartActiveBeam(samus);
                return false;

            case Rainbow.MoveSamusTowardWall:
                ContinueBeam(samus, widening: true);
                if (ThrowSamusTowardWall(samus))
                    (RainbowStage, PhaseTimer) = (Rainbow.PinSamusToWall, 1);
                return false;

            case Rainbow.PinSamusToWall:
                ContinueBeam(samus, widening: true);
                ThrowSamusTowardWall(samus);
                if (--PhaseTimer > 0)
                    return false;
                Room.Shake(3, 8, ShakeWay.Both, ShakeReach.Tiles);
                RainbowStage = Rainbow.StartDrainingSamus;
                return false;

            case Rainbow.StartDrainingSamus:
                (RainbowStage, PhaseTimer) = (Rainbow.DrainingSamus, 300);
                Room.Shake(3, 299, ShakeWay.Both, ShakeReach.Tiles);
                return true;

            case Rainbow.DrainingSamus:
                ContinueBeam(samus, widening: true);
                DrainSamus(samus);
                if (samus.State is not DrainedState)
                    return false;
                MoveSamusDown(samus, samus.Position.Y.Whole <= BeamMiddleY ? Pixels.FromNumber(0.25) : Pixels.FromNumber(-0.25));
                if (--PhaseTimer <= 0)
                    RainbowStage = Rainbow.FinishFiring;
                return false;

            case Rainbow.FinishFiring:
                ContinueBeam(samus, widening: false);
                _beamWidth -= BeamWidening;
                if (_beamWidth >= BeamNarrowest)
                    return false;
                _beamWidth = BeamNarrowest;
                _samusFall = new PixelVelocity(Pixels.FromWhole(-1), Pixels.Zero);
                // The beam lets her go: her own move on this update is hers, as the cartridge gives her back her
                // control, and she is put back on her knees on the next.
                if (samus.State is DrainedState pinned)
                {
                    _samusCanStand = pinned.CanStand;
                    pinned.Release();
                }

                StopBeamSound();
                Colours.ShowRestored();
                Room.RunShake(0);
                samus.Weapons.WaitAtLeast(8);
                RainbowStage = Rainbow.LetSamusFall;
                return false;

            case Rainbow.LetSamusFall:
                // She is let fall on her knees from whatever her own move made of her (Samus.LetFallDrained). She is
                // carried down meanwhile, and once her collapse is over she falls by herself as well.
                ((IDrained)samus).LetFallDrained(_samusCanStand);
                RainbowStage = Rainbow.WaitForSamusToLand;
                return true;

            case Rainbow.WaitForSamusToLand:
                if (DropSamus(samus))
                    RainbowStage = Rainbow.LowerHead;

                return false;

            case Rainbow.LowerHead:
                (RainbowStage, PhaseTimer) = (Rainbow.DecideNextAction, 129);
                return false;

            case Rainbow.DecideNextAction:
                if (--PhaseTimer > 0)
                    return false;
                if (samus.Inventory.Amount(Inventory.Energy) >= Values.FinishOffEnergy)
                {
                    RainbowStage = Rainbow.ExtendNeck;
                    return false;
                }

                WalkForward(Position.X.Whole + 16, "really_slow");
                _babyCalled = false;
                (LateStage, _finishOff) = (Late.FinishingOff, FinishOff.AttackUntilSamusIsLow);
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's great beam has no step {RainbowStage}.");
        }
    }

    /// <summary>Whether the great beam is firing.</summary>
    private bool BeamIsFiring => LateStage == Late.RainbowBeam && RainbowStage is >= Rainbow.MoveSamusTowardWall and <= Rainbow.FinishFiring;

    /// <summary>The beam takes hold of Samus.</summary>
    private void StartActiveBeam(Player samus)
    {
        PlayHead("firing_rainbow_beam");
        _beamWidth = BeamNarrowest;
        (_nextBeamExplosion, _beamExplosionWait) = (0, 1);
        _beamSounding = false;
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (NeckSlow, true, NeckMove.BobDown, NeckMove.BobUp);
        ((IDrained)samus).PinInBeam(samus.Inventory.Amount(Inventory.Energy) >= Values.SamusStandsEnergy);
        RainbowStage = Rainbow.MoveSamusTowardWall;
    }

    private void WidenBeam() => _beamWidth = Math.Min(BeamWidest, _beamWidth + BeamWidening);

    /// <summary>Whether Samus, as the beam let her go, had the strength to get to her feet once she is on her knees.</summary>
    private bool _samusCanStand;

    /// <summary>Turns the beam toward Samus.</summary>
    private void AimBeam(Player samus)
    {
        // The cartridge reads the way to Samus from whole pixels, clockwise from straight up as its grapple beam does,
        // and counts the beam's angle back from a half turn.
        PixelPosition from = HeadPosition + PixelOffset.FromWhole(16, 4);
        int bearing = CartridgeAngles.AngleClockwiseFromUp(samus.Position.X.Whole - from.X.Whole, samus.Position.Y.Whole - from.Y.Whole);
        _beamAngle = Turns.Wrap(Turns.PerTurn / 2 - bearing);
    }

    /// <summary>What the beam does every update it fires: its sound, her colours, its aim, and a blast on Samus every few updates.</summary>
    private void ContinueBeam(Player samus, bool widening)
    {
        if (!_beamSounding)
        {
            _beamSounding = true;
            if (Values.RainbowBeamSound.Length > 0)
                Room.Session.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
        }

        _rainbowColours = true;
        if (widening)
            WidenBeam();
        AimBeam(samus);
        if (--_beamExplosionWait > 0 || _rainbowExplosions.Count == 0)
            return;
        _beamExplosionWait = 9;
        PixelOffset from = _rainbowExplosions[_nextBeamExplosion];
        _nextBeamExplosion = (_nextBeamExplosion + 1) % _rainbowExplosions.Count;
        if (Values.ExplosionEffect.Length > 0 && LeaveHoldingPlace(Values.ExplosionEffect, samus.Position + from) is { } blast)
        {
            blast.SpeedLeftInPlace = SpeedLeftByFollowing(from);
            _followingBlasts.Add((blast, from));
        }
        Sound(Values.ExplosionSound);
    }

    private void StopBeamSound()
    {
        _beamSounding = false;
        if (Values.RainbowBeamStopSound.Length > 0)
            Room.Session.Sounds.Request(Values.RainbowBeamStopSound, channel: "beam", from: this);
    }

    /// <summary>The blasts of the beam stay on Samus as she is thrown about.</summary>
    private void StepFollowingBlasts(Player samus)
    {
        _followingBlasts.RemoveAll(blast => !IsInstanceValid(blast.Blast) || Room.IsLeaving(blast.Blast));
        foreach ((Effect blast, PixelOffset from) in _followingBlasts)
            blast.Position = samus.Position + from;
    }

    /// <summary>Throws Samus along the beam toward the far wall. Returns whether she is against it.</summary>
    private bool ThrowSamusTowardWall(Player samus)
    {
        if (samus.State is not DrainedState)
            return true;
        Pixels speed = Pixels.FromWhole(16);
        if (MoveSamusAcross(samus, speed))
            return true;
        // Down by the push's speed along the beam's sine a quarter turn on, in 256ths of a pixel.
        MoveSamusDown(samus, From256ths(CartridgeAngles.SpeedAlong(In256ths(speed), _beamAngle + Turns.PerTurn / 4)));
        return false;
    }

    /// <summary>Moves Samus across by the beam's push. Returns whether she has reached the wall.</summary>
    private static bool MoveSamusAcross(Player samus, Pixels by)
    {
        PixelPosition moved = samus.Position + new PixelOffset(by, Pixels.Zero);
        // Every way out of the push tells the view she stood where it leaves her: the view sees no whole pixel of it.
        if (moved.X.Whole >= BeamWallX)
        {
            samus.Position = new PixelPosition(Pixels.FromWhole(BeamWallX), samus.Position.Y);
            samus.Room.Session.Camera.TakePlayerToHaveStoodAtX(BeamWallX);
            return true;
        }

        samus.Position = moved;
        samus.Room.Session.Camera.TakePlayerToHaveStoodAtX(moved.X.Whole);
        return false;
    }

    /// <summary>Moves Samus up or down by the beam's push. Returns whether she has reached the ceiling or the floor.</summary>
    private static bool MoveSamusDown(Player samus, Pixels by)
    {
        PixelPosition moved = samus.Position + new PixelOffset(Pixels.Zero, by);
        bool high = moved.Y.Whole < BeamCeiling;
        if (high || moved.Y.Whole >= BeamFloor)
        {
            samus.Position = new PixelPosition(samus.Position.X, Pixels.FromWhole(high ? BeamCeiling : BeamFloor));
            samus.Room.Session.Camera.TakePlayerToHaveStoodAtY(high ? BeamCeiling : BeamFloor);
            return true;
        }

        samus.Position = moved;
        samus.Room.Session.Camera.TakePlayerToHaveStoodAtY(moved.Y.Whole);
        return false;
    }

    /// <summary>The beam takes Samus's energy every update, and her missiles and bombs as it goes.</summary>
    private void DrainSamus(Player samus)
    {
        Inventory inventory = samus.Inventory;
        int energy = inventory.Amount(Inventory.Energy);
        int taken = inventory.Can(Abilities.DrainProtection) ? 1 : 2;
        inventory.Lose(Inventory.Energy, Math.Min(energy, taken));
        var her = (IDrained)samus;
        if (Room.Session.EnemyPasses % 4 == 0)
        {
            her.LoseOneToDrain(Amounts.Missiles);
            her.LoseOneToDrain(Amounts.SuperMissiles);
        }

        her.LoseOneToDrain(Amounts.PowerBombs);
        if (inventory.Amount(Inventory.Energy) == 0)
            samus.Sap(new Hit(0, HitSide.Enemies, HitKind.Contact) { Source = this });
    }

    /// <summary>Lets Samus drop from the wall, drifting back from it. Returns whether she has landed.</summary>
    private bool DropSamus(Player samus)
    {
        if (samus.State is not DrainedState)
            return true;
        Pixels across = _samusFall.X + Pixels.FromNumber(1 / 128.0);
        _samusFall = _samusFall.WithX(across.IsNegative ? across : Pixels.Zero);
        MoveSamusAcross(samus, _samusFall.X);
        _samusFall = _samusFall.WithY(_samusFall.Y + Pixels.FromNumber(3 / 32.0));
        return MoveSamusDown(samus, _samusFall.Y);
    }

    /// <summary>Shows the beam as a wedge from her mouth, as wide as it has grown.</summary>
    private void ShowBeam()
    {
        if (GetNodeOrNull<MotherBrainBeam>("Beam") is not { } beam)
            return;
        if (!BeamIsFiring)
        {
            beam.Stop();
            return;
        }

        PixelOffset mouth = HeadPosition + PixelOffset.FromWhole(14, 5) - Position;
        int half = _beamWidth / 2 / 2;
        // Each edge leaves the mouth the way the cartridge's fine sine points it, 512 pixels out.
        const float reach = 512f / 32767f;
        Vector2 Edge(int angle) => new Vector2(mouth.X.Whole, mouth.Y.Whole)
            + new Vector2(CartridgeAngles.FineSignedSine(angle), CartridgeAngles.FineSignedSine(angle + Turns.PerTurn / 4)) * reach;
        // Every colour of the rainbow in turn, each pure: paler, the owner found them "too flat" (2026-12-07, #4711).
        beam.Show(new Vector2(mouth.X.Whole, mouth.Y.Whole), Edge(_beamAngle - half), Edge(_beamAngle + half),
            Color.FromHsv(_rainbowColour % 12 / 12f, 1f, 1f), Room.Session.Light);
    }

    /// <summary>
    /// Whether her glows give off nothing now: they shine only while her colours go round the rainbow as she fires her
    /// beam, her body flashing every colour in turn with it (#4711).
    /// </summary>
    public bool IsDark => !_rainbowColours;

    /// <summary>Her colours: every colour in turn while her beam fires, and by her health once she has come back.</summary>
    private void StepLateColours()
    {
        if (_rainbowColours)
        {
            if (Updates % 4 >= 2)
                Colours.ShowRainbow(_rainbowColour++);

            return;
        }

        if (_showsHealth && _hasRevived)
            Colours.ShowHealth(HeadHealth);
    }

    // ---- Finishing Samus off ----

    private bool StepFinishOff(Player samus)
    {
        switch (_finishOff)
        {
            case FinishOff.AttackUntilSamusIsLow:
                ToyWithSamus(samus);
                return false;

            case FinishOff.StandUp:
                if (!TryStand())
                    return false;
                (_finishOff, PhaseTimer) = (FinishOff.Admire, 17);
                return true;

            case FinishOff.Admire:
                if (--PhaseTimer > 0)
                    return false;
                PlayHead("stretching_phase2");
                (_finishOff, PhaseTimer) = (FinishOff.ChargeFinalBeam, 257);
                return false;

            case FinishOff.ChargeFinalBeam:
                if (--PhaseTimer > 0)
                    return false;
                PlayHead("charging_rainbow_beam");
                (_finishOff, PhaseTimer) = (FinishOff.BringInBaby, 4);
                return true;

            case FinishOff.BringInBaby:
                if (--PhaseTimer > 0)
                    return false;
                RetractHead();
                CallBaby();
                (_finishOff, PhaseTimer) = (FinishOff.FireFinalBeam, 257);
                return false;

            case FinishOff.FireFinalBeam:
                if (--PhaseTimer > 0)
                    return false;
                PlayHead("firing_rainbow_beam");
                (LowerNeckMove, UpperNeckMove, NeckTurn) = (NeckMove.Lower, NeckMove.Lower, NeckFast);
                Sound(Values.ChargeStopSound);
                _rainbowColour = 0;
                _finishOff = FinishOff.FinalBeamHolding;
                return false;

            case FinishOff.FinalBeamHolding:
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's finishing of Samus has no step {_finishOff}.");
        }
    }

    /// <summary>
    /// With Samus on her knees she mostly watches, now and then leaning down over her or standing again, and now and
    /// then spitting rings or a bomb, though never what would kill. Once four rings would nearly do it, she stops.
    /// </summary>
    private void ToyWithSamus(Player samus)
    {
        int energy = samus.Inventory.Amount(Inventory.Energy);
        if (samus.EnergyLostTo(HitOf("ring")) * 4 + 20 >= energy)
        {
            _finishOff = FinishOff.StandUp;
            return;
        }

        uint roll = Random.Last.Number & 0xFFFF;
        if ((roll & 0xFFF) < 4000)
        {
            if (Updates % 32 == 0)
                MaybeChangePosture(roll);
            return;
        }

        bool bomb = samus.EnergyLostTo(HitOf("bomb")) + 20 < energy && (roll & 0xFFF) >= 4080;
        PlayHead(bomb ? "bomb_phase2" : "two_onion_rings_phase2");
    }

    /// <summary>The hit of one of her shots.</summary>
    private Hit HitOf(string shot)
    {
        ShotType type = Shot(shot);
        return new Hit(type.Damage, HitSide.Enemies, [.. type.Kinds]) { Source = this };
    }

    /// <summary>One time in four she changes how she stands: leaning down if upright, and upright if leaning.</summary>
    private void MaybeChangePosture(uint roll)
    {
        if ((roll & 0xFF) < 192)
            return;
        if (CurrentPose == Pose.Standing)
            Play("lean_down", restart: true);
        else if (CurrentPose == Pose.Leaning)
            TryStand();
    }

    /// <summary>Brings the giant Metroid into the room.</summary>
    private void CallBaby()
    {
        _babyCalled = true;
        _baby = (MotherBrainBaby)Room.Content.MakeEnemy(Baby);
        _baby.ComeFor(this);
        Room.Spawn(_baby);
    }

    // ---- What the giant Metroid tells her ----

    /// <summary>The Metroid has flown into her face: she stumbles back a step.</summary>
    internal void StumbleFromBaby() => WalkBackward(Position.X.Whole - 1, "really_fast");

    /// <summary>The Metroid has latched on and begun to drain her.</summary>
    internal void BeDrainedByBaby()
    {
        (LateStage, _drain) = (Late.Drained, Drain.TakenAback);
        _beamSounding = true;
        if (Values.RainbowBeamSound.Length > 0)
            Room.Session.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
    }

    /// <summary>The Metroid, hurt, has let go of Samus: she backs off for her last volley at it.</summary>
    internal void PrepareForLastBabyAttack() => (LateStage, _revival) = (Late.Reviving, Revival.PrepareForFinalBabyAttack);

    /// <summary>The Metroid is coming at her: she fires her last volley at it.</summary>
    internal void FireLastBabyAttack() => (LateStage, _revival) = (Late.Reviving, Revival.ExecuteFinalBabyAttack);

    /// <summary>The Metroid is dead and Samus has its gift: her last form's fight begins.</summary>
    internal void BeginThirdPhase()
    {
        (LateStage, _third) = (Late.ThirdPhase, Third.RecoverMakeSomeDistance);
        _babyCalled = false;
        _baby = null;
    }

    /// <summary>Puts her room's lights out: the room's own pictures in the colours her data gives for it.</summary>
    internal void PutLightsOut() => Room.Recolour(RoomLights, _lightsOut);

    /// <summary>How many steps her room's lights come back by.</summary>
    internal int LightsBackSteps => _lightsBack.Count;

    /// <summary>Shows one step of her room's lights coming back; the last stays.</summary>
    internal void ShowLightsBack(int step) => Room.Recolour(RoomLights, _lightsBack[step]);

    // ---- Drained by the giant Metroid ----

    private bool StepDrain()
    {
        switch (_drain)
        {
            case Drain.TakenAback:
                CurrentForm = Form.Drained;
                (LowerNeckMove, UpperNeckMove, NeckTurn) = (NeckMove.Raise, NeckMove.Raise, NeckTakenAback);
                (_drain, PhaseTimer) = (Drain.RegainBalance, 49);
                return true;

            case Drain.RegainBalance:
                _rainbowColours = true;
                if (--PhaseTimer > 0)
                    return false;
                (_stagger, _staggerPause, _staggerSpeed) = (0, 0, "really_fast");
                (LowerNeckMove, UpperNeckMove) = (NeckMove.BobDown, NeckMove.BobUp);
                _drain = Drain.FiringRainbowBeam;
                return false;

            case Drain.FiringRainbowBeam:
                if (BrainShake == 0)
                    BrainShake = 50;
                _rainbowColours = true;
                StepStagger();
                Stagger stage = Staggers[_stagger];
                (_staggerSpeed, NeckTurn) = (stage.Speed, stage.NeckTurn);
                if (!stage.BeamRunsOut)
                    return false;
                // Her beam gives out, and she is left pale.
                _rainbowColours = false;
                Colours.ShowDrainedRainbow();
                StopBeamSound();
                _drain = Drain.RainbowBeamRunOut;
                return false;

            case Drain.RainbowBeamRunOut:
                if (!StepStagger())
                    return false;
                (NeckTurn, LowerNeckMove, UpperNeckMove) = (NeckSlow, NeckMove.Raise, NeckMove.Raise);
                PlayHead("dying_drool");
                _drain = Drain.MoveToBackOfRoom;
                return true;

            case Drain.MoveToBackOfRoom:
                if (!WalkBackward(40, "really_slow"))
                    return false;
                _drain = Drain.SlumpOnceNeckIsRaised;
                UpperNeckMove = NeckMove.None;
                return true;

            case Drain.SlumpOnceNeckIsRaised:
                if (LowerNeckMove != NeckMove.None || UpperNeckMove != NeckMove.None)
                    return false;
                Drools = false;
                if (CurrentPose != Pose.Standing)
                    return false;
                Play("crouch_fast", restart: true);
                (_drain, PhaseTimer) = (Drain.WaitBeforeGreying, 65);
                return false;

            case Drain.WaitBeforeGreying:
                if (--PhaseTimer > 0)
                    return false;
                // Her first step toward grey shows a step's length from now, counting this update.
                (_greyStep, _greyWait) = (0, Values.DrainedGreyStepUpdates);
                _drain = Drain.TransitionToGrey;
                return true;

            case Drain.TransitionToGrey:
                // Each step shows for its updates, the last as well: she lies grey only on the update after the last
                // has had them.
                if (--_greyWait > 0)
                    return false;
                if (_greyStep < Colours.DrainSteps)
                {
                    _greyWait = Values.DrainedGreyStepUpdates;
                    Colours.ShowDrain(_greyStep++);
                    return false;
                }

                HeadHealth = Values.ThirdPhaseHealth;
                _isCorpse = true;
                Breathes = false;
                CurrentForm = Form.SecondPhase;
                (LateStage, _revival) = (Late.Reviving, Revival.InanimateGrey);
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's draining has no step {_drain}.");
        }
    }

    /// <summary>
    /// Her stagger: forward and back across the room, more slowly each time, with a pause at each end. Returns
    /// whether the last of it is done.
    /// </summary>
    private bool StepStagger()
    {
        if (_staggerPause > 0)
        {
            if (--_staggerPause > 0)
                return false;
            if (_stagger + 1 >= Staggers.Length)
                return true;
            _stagger++;
            return false;
        }

        Stagger stage = Staggers[_stagger];
        bool reached = stage.Forward ? WalkForward(72, _staggerSpeed) : WalkBackward(40, _staggerSpeed);
        if (reached)
            _staggerPause = stage.Pause;
        return false;
    }

    // ---- Coming back to life ----

    private bool StepRevival()
    {
        switch (_revival)
        {
            case Revival.InanimateGrey:
                (_revival, PhaseTimer) = (Revival.ShowSignsOfLife, 769);
                return false;

            case Revival.ShowSignsOfLife:
                if (--PhaseTimer > 0)
                    return false;
                (Breathes, Drools) = (true, true);
                (_greyStep, _greyWait) = (Colours.DrainSteps, 225);
                _revival = Revival.TransitionFromGrey;
                return true;

            case Revival.TransitionFromGrey:
                // Each step shows for its updates, the last as well: she wakes only on the update after the last has
                // had them.
                if (--_greyWait > 0)
                    return false;
                if (_greyStep > 0)
                {
                    _greyWait = Values.DrainedGreyStepUpdates;
                    Colours.ShowRevival(Colours.DrainSteps - _greyStep--);
                    return false;
                }

                _revival = Revival.WakeUp;
                return true;

            case Revival.WakeUp:
                if (!TryStand())
                    return false;
                (LowerNeckMove, UpperNeckMove, NeckTurn, NeckMoves) = (NeckMove.Lower, NeckMove.Lower, NeckFast, true);
                (_revival, PhaseTimer) = (Revival.WakeUpStretch, 17);
                return true;

            case Revival.WakeUpStretch:
                if (--PhaseTimer > 0)
                    return false;
                PlayHead("stretching_phase3");
                (_revival, PhaseTimer) = (Revival.WalkUpToBaby, 129);
                return true;

            case Revival.WalkUpToBaby:
                if (PhaseTimer > 0 && --PhaseTimer > 0)
                    return false;
                WalkForward(80, "fast");
                if (Position.X.Whole <= 80)
                    return false;
                (_isCorpse, _hasRevived, _showsHealth) = (false, true, true);
                _revival = Revival.PrepareNeckForBabyDeath;
                return false;

            case Revival.PrepareNeckForBabyDeath:
                _babyAttacks = 0;
                (NeckMoves, LowerNeckMove, UpperNeckMove, NeckTurn) = (true, NeckMove.BobDown, NeckMove.BobUp, NeckSlow);
                _revival = Revival.FinishPreparingForBabyDeath;
                return true;

            case Revival.FinishPreparingForBabyDeath:
                if (!TryStand())
                    return false;
                _revival = Revival.MurderBabyAttack;
                WalkForward(80, "really_slow");
                return true;

            case Revival.MurderBabyAttack:
                uint roll = Random.Last.Number & 0xFFFF;
                MaybeChangePosture(roll);
                if (roll < 32768)
                    return false;
                PlayHead(_babyCalled ? "attacking_baby_metroid" : "four_onion_rings_phase3");
                (_revival, PhaseTimer) = (Revival.MurderBabyAttackCooldown, 65);
                return false;

            case Revival.MurderBabyAttackCooldown:
                if (--PhaseTimer <= 0)
                    _revival = Revival.MurderBabyAttack;
                return false;

            case Revival.PrepareForFinalBabyAttack:
                TryStand();
                WalkBackward(64, "fast");
                return false;

            case Revival.ExecuteFinalBabyAttack:
                PlayHead("attacking_baby_metroid");
                _revival = Revival.FinalBabyAttackHolding;
                return false;

            case Revival.FinalBabyAttackHolding:
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's coming back has no step {_revival}.");
        }
    }
}
