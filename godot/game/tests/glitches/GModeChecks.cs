using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// G-Mode, as the cartridge reaches it: the X-ray scope taken up on the update a refill from the reserves begins,
/// with the run action let go before the refill ends, leaves the scope's beam stranded open once it finishes with
/// time running, and the room suspended (#4105). Classic's model of it is <c>SamusXrayState</c>'s Reserve Mode.
/// </summary>
public sealed class GModeChecks
{
    private const string KronicBoost = "rooms/norfair/kronic_boost.room";

    /// <summary>What a refill from the reserves gives her: five updates of it.</summary>
    private const int Reserves = 5;

    /// <summary>
    /// The scope taken up with her energy gone is covered by the refill; let go of meanwhile, the beam goes on its
    /// course under the refill and after it, and finishing with time running it stays open: she is her own, the
    /// enemies run, and the room's objects, animations, colours and what the enemies launch stay suspended.
    /// </summary>
    [Check]
    public void TheScopeLetGoThroughARefillIsStrandedOpenAndTheRoomStaysSuspended()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut(KronicBoost, 140, firstRow: 20, Facing.Left);
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");

        // The run is let go at once: the refill runs its course, then she is at rest with the beam still open.
        StepUntil(play, () => samus.State is not RefillingFromReservesState, []);
        Expect.True(samus.State is StandingState or CrouchingState);
        Expect.True(xray.IsOpen);
        StepUntil(play, () => xray.IsStranded, []);
        Expect.True(xray.IsOpen);
        Expect.Equal(SamusXray.SuspendedGroups, samus.Stops & SamusXray.SuspendedGroups);
        Expect.False(samus.Stops.HasFlag(Stopped.Enemies));
        Expect.True(samus.State.InControl);

        // Taking the scope up again only finishes the stranded beam: the room is no longer suspended. (Held on, the
        // run would take the scope up afresh on the next update.)
        play.Step([Actions.Run]);
        Expect.False(xray.IsOpen);
        Expect.Equal(Stopped.Nothing, samus.Stops & SamusXray.SuspendedGroups);
        Expect.False(samus.State is XrayState);
    }

    /// <summary>
    /// The run still held as the refill ends, the scope's taking up again on that update finishes its beam at once:
    /// there is no G-Mode, as the cartridge's second setup finds the beam in Reserve Mode and ends it.
    /// </summary>
    [Check]
    public void TheRunStillHeldAsTheRefillEndsFinishesTheBeam()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut(KronicBoost, 140, firstRow: 20, Facing.Left);
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");

        StepUntil(play, () => samus.State is not RefillingFromReservesState, [Actions.Run]);
        Expect.False(xray.IsOpen);
        Expect.Equal(Stopped.Nothing, samus.Stops & SamusXray.SuspendedGroups);
    }

    /// <summary>
    /// A door takes a stranded beam away and leaves what it suspended suspended, as the cartridge's turns direct
    /// G-Mode into indirect; the scope looked through and put away again ends it.
    /// </summary>
    [Check]
    public void ADoorLeavesTheRoomSuspendedWithoutTheBeamUntilTheScopeIsPutAway()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut(KronicBoost, 140, firstRow: 20, Facing.Left);
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");
        StepUntil(play, () => xray.IsStranded, []);

        play.Restart(samus.Position, samus.Facing);
        Expect.False(xray.IsOpen);
        Expect.Equal(SamusXray.SuspendedGroups, samus.Stops & SamusXray.SuspendedGroups);

        // Looked through and let go, the scope is put away, and the room with it is its own again. A new room finds
        // her with the beam alone selected, as the old option of icon cancel has it: she chooses the scope again.
        samus.Select(Equipment.XrayScope);
        play.Step();
        play.Step();
        play.Step([Actions.Run]);
        Expect.True(samus.State is XrayState);
        StepUntil(play, () => samus.State is not XrayState, []);
        Expect.Equal(Stopped.Nothing, samus.Stops & SamusXray.SuspendedGroups);
    }

    /// <summary>
    /// Kronic Boost's gate under indirect G-Mode (Classic's <c>VerifyIndirectGModeOmitsGateActor</c>; the wiki: "Blue and
    /// green gates will not appear and can be freely walked through"): Kronic Boost's gate with a floor along its foot,
    /// Samus standing right of it. In play the gate shows itself on its first turn and stops her walking left. Entered
    /// with the room's objects suspended, as a door leaves them in indirect G-Mode, it never has that turn: nothing lands
    /// on it and she walks through it. Once the scope is looked through and put away, the gate shows itself (#4193).
    /// </summary>
    [Check]
    public void AGateDoesNotAppearInIndirectGModeAndIsWalkedThrough()
    {
        // Kronic Boost's gate, five blocks from 320 down, and a floor along its foot.
        GlitchRoom room = GlitchRoom.Open("indirect_gate", 16, 32, (_, row) => row >= 25) with
        {
            Furnishing = () =>
            {
                var placed = ResourceLoader.Load<PackedScene>("res://game/objects/gate/gate.tscn").Instantiate<Barrier>();
                (placed.Name, placed.Position) = ("Gate", PixelPosition.FromWhole(112, 320));
                return [placed];
            },
        };
        GlitchPlay StandingRightOfTheGate()
        {
            var play = new GlitchPlay(room, PixelPosition.FromWhole(160, 0), Facing.Left);
            play.Restart(PixelPosition.FromWhole(160, play.RestingY(160, 20)), Facing.Left);
            ScopeTakenUpAsEnergyRunsOut(play);
            return play;
        }

        using (GlitchPlay play = StandingRightOfTheGate())
        {
            var gate = play.Room.GetNode<Barrier>("Gate");
            Expect.True(gate.IsHitBy(HitSide.Player), "in play the gate has shown itself");
            for (int update = 0; update < 60; update++)
                play.Step([GameAction.Left]);
            Expect.True(play.Samus.BodyRect.Left >= 128, $"in play the gate stops her (her left edge at {play.Samus.BodyRect.Left})");
        }

        using (GlitchPlay play = StandingRightOfTheGate())
        {
            Samus samus = play.Samus;
            SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");
            StepUntil(play, () => xray.IsStranded, []);
            play.Restart(samus.Position, samus.Facing);
            var gate = play.Room.GetNode<Barrier>("Gate");
            Expect.False(gate.IsHitBy(HitSide.Player), "entered in indirect G-Mode the gate has not shown itself");
            for (int update = 0; update < 60; update++)
                play.Step([GameAction.Left]);
            Expect.True(samus.BodyRect.Right < 112, $"she walks through where the gate stands (her right edge at {samus.BodyRect.Right})");

            samus.Select(Equipment.XrayScope);
            play.Step();
            play.Step();
            play.Step([Actions.Run]);
            StepUntil(play, () => samus.State is not XrayState, []);
            play.Step();
            Expect.True(gate.IsHitBy(HitSide.Player), "once the room is let go the gate shows itself");
        }
    }

    /// <summary>
    /// An item she touches while the room's objects are suspended is not collected then; it is collected as they
    /// are restored, though she has gone from it, as the cartridge's item, its touch recorded, is awarded on its
    /// own update: Classic's <c>VerifyGModeRemoteItemAcquisition</c> (#4109).
    /// </summary>
    [Check]
    public void AnItemTouchedInGModeIsCollectedAsTheRoomIsRestoredFromAfar()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut("rooms/brinstar/hopper_energy_tank.room", 210, firstRow: 10, Facing.Left);
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");
        StepUntil(play, () => xray.IsStranded, []);
        var tank = play.Room.GetNode<Item>("EnergyTank");
        int capacity = samus.Inventory.Capacity(Amounts.Energy);

        // She runs left into its pedestal, reaching into it as the pedestal stops her (Player.Reaches), and then
        // goes back away from it: it is touched, and not collected.
        StepUntil(play, () => samus.State is WallStoppedState, [GameAction.Left]);
        for (int update = 0; update < 3; update++)
            play.Step([GameAction.Left]);
        StepUntil(play, () => samus.BodyRect.Left > tank.Area.Right + 16, [GameAction.Right]);
        play.Step();
        Expect.Equal(capacity, samus.Inventory.Capacity(Amounts.Energy));

        // Taking the scope up again ends G-Mode; the room's objects take their turns, and the tank is hers.
        play.Step([Actions.Run]);
        play.Step();
        Expect.True(samus.Inventory.Capacity(Amounts.Energy) > capacity);
    }

    /// <summary>
    /// The same Energy Tank run into in G-Mode, each update she touches it taking one of the room's places for room
    /// objects (the wiki: "Passing through an uncollected item" spawns PLMs every frame): with every place held
    /// before she reaches it, the touch is lost, and the tank stays where it lies once G-Mode ends (#4108).
    /// </summary>
    [Check]
    public void AnItemTouchedInGModeWithEveryPlaceHeldIsNeverCollected()
    {
        foreach (bool full in new[] { false, true })
        {
            using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut("rooms/brinstar/hopper_energy_tank.room", 210, firstRow: 10, Facing.Left);
            Samus samus = play.Samus;
            SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");
            StepUntil(play, () => xray.IsStranded, []);
            var tank = play.Room.GetNode<Item>("EnergyTank");
            int capacity = samus.Inventory.Capacity(Amounts.Energy);
            if (full)
            {
                while (play.Room.ObjectPlaces.TakeForOneTurn())
                {
                }
            }

            StepUntil(play, () => samus.State is WallStoppedState, [GameAction.Left]);
            int before = play.Room.ObjectPlaces.Taken;
            for (int update = 0; update < 3; update++)
                play.Step([GameAction.Left]);
            Expect.Equal(full ? 40 : before + 3, play.Room.ObjectPlaces.Taken, $"full {full}: each update she touches it takes a place");
            StepUntil(play, () => samus.BodyRect.Left > tank.Area.Right + 16, [GameAction.Right]);
            play.Step([Actions.Run]);
            play.Step();
            Expect.Equal(!full, samus.Inventory.Capacity(Amounts.Energy) > capacity, $"full {full}: the tank is hers once G-Mode ends");
        }
    }

    /// <summary>
    /// The Glass Tunnel's tube struck by a Power Bomb under G-Mode (Classic's <c>VerifyGModeNoobTubeSuspension</c>): Samus
    /// in the tube, the room's objects suspended by the X-ray scope's beam opened over her, a Power Bomb laid where she
    /// stands. The tube takes the blast's hit and does nothing with it while the room is held: it neither cracks nor
    /// holds her, and nothing is recorded broken. Once the scope is put away its first turn finds the hit, and what she
    /// does next sets off the crack that holds her, and the tube breaks (#4193).
    /// </summary>
    [Check]
    public void AGlassTubeStruckByAPowerBombInGModeBreaksOnlyOnceTheRoomIsLetGo()
    {
        var play = new GlitchPlay("rooms/maridia/glass_tunnel.room", PixelPosition.FromWhole(128, 0), Facing.Right);
        using (play)
        {
            play.Restart(PixelPosition.FromWhole(128, play.RestingY(128, 22)), Facing.Right);
            foreach (Enemy enemy in play.Room.Enemies.ToList())
                play.Room.Remove(enemy);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Inventory.Grant(Equipment.MorphBall);
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
            samus.Inventory.Fill(Amounts.PowerBombs);
            samus.Xray!.Open(samus);
            play.Step();
            PowerBomb bomb = Captures.LayPowerBomb(samus, samus.Position);
            for (int update = 0; update < 400 && play.Room.Projectiles.Contains(bomb); update++)
            {
                play.Step(update % 2 == 0 ? [GameAction.Left] : []);
                Expect.False(samus.State is HeldState, $"update {update}: the tube does not hold her while the room is held");
            }

            Expect.False(play.Room.Projectiles.Contains(bomb), "the blast is over");
            Expect.False(play.Session.Progress.Has(StoryEvents.MaridiaTubeBroken), "the tube is not broken while the room is held");

            samus.Xray.Finish(samus);
            play.Step();
            play.Step([GameAction.Left]);
            Expect.True(samus.State is HeldState, $"once the room is let go her next press sets off the crack, which holds her (she is in {samus.State.GetType().Name})");
            for (int update = 0; update < 400 && !play.Session.Progress.Has(StoryEvents.MaridiaTubeBroken); update++)
                play.Step();
            Expect.True(play.Session.Progress.Has(StoryEvents.MaridiaTubeBroken), "the tube breaks");
        }
    }

    /// <summary>
    /// A station she runs against while the room's objects are suspended takes hold of her at once, and its work
    /// never begins: she stays held, unrefilled, as the cartridge's access station locks her in its setup while its
    /// own update waits: Classic's <c>VerifyGModeStationSoftlock</c> (#4109).
    /// </summary>
    [Check]
    public void AStationRunAgainstInGModeHoldsHerAndNeverWorks()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut("rooms/brinstar/dachora_energy_refill.room", 130, firstRow: 10, Facing.Left);
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");
        StepUntil(play, () => xray.IsStranded, []);
        int energy = samus.Inventory.Amount(Amounts.Energy);
        Expect.True(energy < samus.Inventory.Capacity(Amounts.Energy));

        StepUntil(play, () => samus.State is UsingStationState, [GameAction.Left]);
        for (int update = 0; update < 200; update++)
            play.Step();
        Expect.True(samus.State is UsingStationState);
        Expect.Equal(energy, samus.Inventory.Amount(Amounts.Energy));
    }

    /// <summary>
    /// A Wave Beam shot fired left from 140 at 360 passes Kronic Boost's blue gate on its third update and meets its
    /// switch on its fifth. In play the gate opens on that fifth update. In G-Mode the switch's hit waits while the
    /// room's objects are held still: the gate opens on the update the scope is taken up again, on the fifth or later,
    /// and never if it is not, as the cartridge's gate reads the trigger the shot left as soon as its handler is let
    /// run again. Classic's G-Mode gate bypass (#406): its probe, <c>native-gmode-gate-probe.h</c>, run again on the
    /// original CPU with an ordinary control and more updates for the handler's return (<c>gmode-gate-406.csv</c>: the
    /// update the shot passes the gate, the update the gate opens, the shot's place after twenty). The probe stood
    /// Samus at 360, where Kronic Boost has no floor, and moved nothing of her; the check's room is Kronic Boost's
    /// gate and its blue switch, as they stand there, with a floor at her feet, the shot's way passing walls as a wave
    /// shot's does. Classic's own cases ("gmode" 1) also fill the room's 40 places for room objects once G-Mode has
    /// begun, so that the shot's strike on the switch has no place and is lost unless the room is let go before it
    /// lands (#4108). Left out: the probe's handler let run again on the update the shot is fired, which the game's
    /// scope cannot do.
    /// </summary>
    [Check]
    public void AGateSwitchShotInGModeOpensTheGateAsTheRoomIsRestored()
    {
        string[] lines = File.ReadAllLines(Captures.Fixture("gmode-gate-406.csv"));
        Expect.Equal("reactivateFrame,gmode,passedGateFrame,activationFrame,finalX,finalY,plmFlag,activePlms,triggerFrame", lines[0]);
        PixelPosition stood = PixelPosition.FromWhole(140, 360);
        (Dictionary<string, object> floorTile, Func<int, int, char?> floor) = Captures.StandingFloor(stood);
        var room = new GlitchRoom("gmode_gate", [.. Enumerable.Range(0, 32).Select(row =>
            string.Concat(Enumerable.Range(0, 16).Select(column => floor(column, row) ?? '.')))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = floorTile },
            Furnishing = () =>
            {
                var gate = ResourceLoader.Load<PackedScene>("res://game/objects/gate/gate.tscn").Instantiate<Barrier>();
                (gate.Name, gate.Position) = ("Gate", PixelPosition.FromWhole(112, 320));
                var gateSwitch = ResourceLoader.Load<PackedScene>("res://game/objects/gate/gate_switch.tscn").Instantiate<Barrier>();
                (gateSwitch.Name, gateSwitch.Position) = ("GateSwitch", PixelPosition.FromWhole(112, 320));
                (gateSwitch.DataFile, gateSwitch.ComesBack, gateSwitch.TellsWhat) = ("objects/gate_switch_blue_left.json", Barrier.ComesBackWhen.AtOnce, "toggle");
                gateSwitch.TellsWhenOpened = [new NodePath("../Gate")];
                return [gate, gateSwitch];
            },
        };

        var failures = new List<string>();
        foreach (string[] fields in lines.Skip(1).Select(line => line.Split(',')))
        {
            (int restoredOn, int gMode, int passesOn, int opensOn) = (int.Parse(fields[0]), int.Parse(fields[1]), int.Parse(fields[2]), int.Parse(fields[3]));
            var endsAt = PixelPosition.FromWhole(int.Parse(fields[4]), int.Parse(fields[5]));
            string label = $"G-Mode {gMode}, restored on {restoredOn}";
            // The probe let the handler run again on the update the shot is fired; the game lets the room go only as
            // the scope is chosen and taken up, which leaves the fire button nothing to fire on that update.
            if (restoredOn == 0)
                continue;
            using var play = new GlitchPlay(room, stood, Facing.Left);
            Samus samus = play.Samus;
            if (gMode != 0)
            {
                ScopeTakenUpAsEnergyRunsOut(play);
                SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");
                StepUntil(play, () => xray.IsStranded, []);
            }

            // The room's places for its objects all held, as Classic's own cases held them.
            if (gMode == 1)
            {
                while (play.Room.ObjectPlaces.TakeForOneTurn())
                {
                }
            }

            // The beam is chosen, as the probe's was.
            samus.Inventory.Grant(Equipment.WaveBeam);
            play.Step([Actions.ItemCancel]);
            play.Step();
            Expect.Equal(stood, samus.Position, $"{label}: where she stands for the shot");
            Room inRoom = play.Room;
            var gate = inRoom.GetNode<Barrier>("Gate");
            Expect.False(gate.IsOpen, $"{label}: the gate is shut before the shot");
            (int passedOn, int openedOn) = (-1, -1);
            Projectile? shot = null;
            for (int update = 0; update < 20; update++)
            {
                var held = new List<GameAction>();
                if (update == 0)
                    held.Add(GameAction.Attack);
                if (update == restoredOn)
                {
                    // The scope, chosen again, is taken up: the stranded beam is finished, and the room let go.
                    samus.Select(Equipment.XrayScope);
                    held.Add(Actions.Run);
                }

                play.Step([.. held]);
                shot ??= inRoom.Projectiles.SingleOrDefault(projectile => projectile.Side == HitSide.Player);
                if (shot is not null && shot.Position.X.Whole < 112 && passedOn < 0)
                    passedOn = update;
                if (gate.IsOpen && openedOn < 0)
                    openedOn = update;
            }

            Expect.Equal(passesOn, passedOn, $"{label}: the update the shot passes the gate");
            Expect.Equal(endsAt, PixelPosition.FromWhole(shot!.Position.X.Whole, shot.Position.Y.Whole), $"{label}: the shot's place after twenty updates");
            if (opensOn != openedOn)
                failures.Add($"{label}: the gate opens on {opensOn}, in the game on {openedOn}");
        }

        if (failures.Count > 0)
            throw new CheckFailedException($"{failures.Count} cases differ: {string.Join("; ", failures)}.");
    }

    /// <summary>
    /// Samus standing in <paramref name="room"/> at <paramref name="x"/>, on the first floor from
    /// <paramref name="firstRow"/> down, its enemies gone, with the scope chosen, her reserve tanks holding
    /// <see cref="Reserves"/>, and her energy run out on the update she takes the scope up: the refill covers the
    /// scope as that update ends.
    /// </summary>
    private static GlitchPlay ScopeTakenUpAsEnergyRunsOut(string room, int x, int firstRow, Facing facing)
    {
        var play = new GlitchPlay(room, PixelPosition.FromWhole(x, 0), facing);
        play.Restart(PixelPosition.FromWhole(x, play.RestingY(x, firstRow)), facing);
        foreach (Enemy enemy in play.Room.Enemies.ToList())
            play.Room.Remove(enemy);
        ScopeTakenUpAsEnergyRunsOut(play);
        return play;
    }

    /// <summary>
    /// Samus standing where <paramref name="play"/> has her, with the scope chosen, her reserve tanks holding
    /// <see cref="Reserves"/>, and her energy run out on the update she takes the scope up: the refill covers the
    /// scope as that update ends.
    /// </summary>
    private static void ScopeTakenUpAsEnergyRunsOut(GlitchPlay play)
    {
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.Grant(Equipment.ReserveTank);
        samus.Inventory.SetCapacity(Amounts.ReserveEnergy, 100);
        samus.Inventory.Add(Amounts.ReserveEnergy, Reserves);
        samus.Select(Equipment.XrayScope);
        play.Step();
        play.Step();
        Expect.True(samus.State is StandingState);

        samus.Inventory.Spend(Amounts.Energy, samus.Inventory.Amount(Amounts.Energy));
        play.Step([Actions.Run]);
        Expect.True(samus.State is RefillingFromReservesState);
        Expect.True(samus.Covered is XrayState);
    }

    /// <summary>
    /// Plays updates with <paramref name="held"/> held until <paramref name="done"/> holds, failing past a hundred
    /// with what was waited for and where Samus then was.
    /// </summary>
    private static void StepUntil(GlitchPlay play, Func<bool> done, GameAction[] held,
        [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(done))] string waitedFor = "")
    {
        for (int update = 0; update < 100; update++)
        {
            if (done())
                return;
            play.Step(held);
        }

        throw new CheckFailedException(
            $"{waitedFor} did not come within a hundred updates; Samus is {play.Samus.State.GetType().Name} at {play.Samus.BodyRect}.");
    }
}
