using Game.Settings;
using Engine.Configuration;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Data;
using Game.Objects;

namespace Game.Tests.Glitches;

/// <summary>
/// The downward gates' switches set off as the cartridge sets them off, glitches included: Classic's gate-glitch
/// verifications, each against the records its fixture keeps of the original CPU.
/// </summary>
public sealed class GateGlitchChecks
{
    /// <summary>The Classic fixtures of the original CPU's records, from the repository's root.</summary>
    private static string Fixture(string name) =>
        Engine.Tests.RepositoryFolder.Of("Tests", "TestFixtures", "movement-release", name);

    /// <summary>
    /// A Super fired rightward, from where the gate's blue switch faces away, sets the switch off from ten places only,
    /// on the update the original CPU did and with the shot where it was: Classic's Pink Brinstar right-facing gate
    /// glitch (#404). Every other place about them is a control the switch ignores.
    /// </summary>
    [Check]
    public void PinkBrinstarsRightFacingSwitchIsSetOffFromTheLeftOnlyWhereTheCartridgeIs()
    {
        string[] expected = File.ReadLines(Fixture("right-gate-404-native.csv")).Skip(1).ToArray();
        Expect.Equal(10, expected.Length);

        // The ten places and every place about them, row by row within each column, as the fixture lists its records.
        var actual = new List<string>();
        using var play = new GlitchPlay("rooms/brinstar/pink_brinstar_hoppers.room", PixelPosition.FromWhole(85, 80), Facing.Right);
        for (int x = 85; x <= 126; x++)
        {
            for (int y = 80; y <= 86; y++)
            {
                play.Restart(PixelPosition.FromWhole(x, y), Facing.Right);
                Samus samus = play.Samus;
                samus.Inventory.SetCapacity(Amounts.SuperMissiles, 10);
                samus.Inventory.Fill(Amounts.SuperMissiles);
                samus.Select(Amounts.SuperMissiles);
                // The switch never opens: it tells its gate, which it toggles.
                var gate = play.Room.GetNode<Gate>("Gate");
                bool wasOpen = gate.IsOpen;

                Projectile? shot = null;
                for (int update = 0; update < 30; update++)
                {
                    play.Step(update == 0 ? [GameAction.Attack] : []);
                    shot ??= play.Room.Projectiles.SingleOrDefault(projectile => projectile.Side == HitSide.Player);
                    if (gate.IsOpen == wasOpen)
                        continue;
                    // The shot is gone from the room as the update that set the switch off ends; where it struck is
                    // where it stood then.
                    Projectile struck = shot ?? throw new CheckFailedException($"The switch was set off from ({x}, {y}) with no shot fired.");
                    actual.Add($"{x},{y},{update},{struck.Position.X.Whole},{struck.Position.Y.Whole}");
                    break;
                }
            }
        }

        Expect.Equal(string.Join("\n", expected), string.Join("\n", actual));
    }

    /// <summary>
    /// A door taken with the view two pixels off its screen squares the view a pixel an update, two updates, before
    /// the next room is set up; the play time does not count through the door; and she comes out of it running as she
    /// went in, her speed, her dash and her momentum whole: Classic's door alignment handoff (#448,
    /// <c>VerifyCompleteDoorAlignmentHandoff</c>, Main Hall to Acid Statue). The alignment's rule is the cartridge's:
    /// a view past the middle of its screen moves on, one before it back (<c>DoorTransitionMode.ViewIsSquare</c>).
    /// </summary>
    [Check]
    public void ADoorSquaresTheViewAPixelAnUpdateAndLetsHerRunOnUncounted()
    {
        const string acidStatue = "rooms/norfair/acid_statue.room";
        using var play = new GlitchPlay("rooms/norfair/main_hall.room", PixelPosition.FromWhole(8, 648), Facing.Right, (0, 512));
        Samus samus = play.Samus;
        samus.ChangeState(new RunningState());
        // She meets the door on the first update; from then on the door has her, and the play time stands. The view
        // is put two pixels down its screen, and her speeds are given her, once she has met it, as Classic's handoff
        // gives them.
        GameAction[] held = [GameAction.Left, GameAction.Right];
        play.Step(held);
        Expect.False(play.Session.Mode is Engine.Core.PlayingMode);
        play.Session.Camera.MoveTo(play.Session.Camera.Left, 514);
        samus.Velocity = new PixelVelocity(Pixels.FromParts(1, 0x8000), Pixels.Zero);
        samus.BeGivenDash(Pixels.FromParts(2, 0x4000));
        samus.HasMomentum = true;
        long played = play.Session.Progress.PlayUpdates;
        var tops = new List<int> { play.Session.Camera.Top };
        for (int update = 0; update < 500 && !(play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == acidStatue); update++)
        {
            play.Step(held);
            if (play.Session.Camera.Top != tops[^1])
                tops.Add(play.Session.Camera.Top);
        }

        Expect.Equal(acidStatue, play.Room.SceneFilePath);
        // The view's first moves are the alignment's: a pixel each, up to its screen's top.
        Expect.Equal("514,513,512", string.Join(",", tops.Take(3)));
        Expect.Equal(played, play.Session.Progress.PlayUpdates);
        Expect.Equal(Pixels.FromParts(1, 0x8000), samus.Velocity.X.Abs());
        Expect.Equal(Pixels.FromParts(2, 0x4000), samus.DashSpeed);
        Expect.True(samus.HasMomentum);
    }

    /// <summary>
    /// VARIA's fast doors (#3025), through the same door as <see cref="ADoorSquaresTheViewAPixelAnUpdateAndLetsHerRunOnUncounted"/>:
    /// the view is squared two pixels an update, the scroll is taken in about half the updates, and she comes out
    /// where she comes out without them.
    /// </summary>
    [Check]
    public void FastDoorsSquareTheViewTwoPixelsAnUpdateAndScrollInHalfTheUpdates()
    {
        (List<int> Tops, int Updates, Engine.Shared.PixelPosition At) Through(bool fast)
        {
            const string acidStatue = "rooms/norfair/acid_statue.room";
            using var play = new GlitchPlay("rooms/norfair/main_hall.room", PixelPosition.FromWhole(8, 648), Facing.Right, (0, 512));
            play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
            play.Session.Configuration.Update<PlaySettings>(group => group with { FastDoors = fast });
            play.Samus.ChangeState(new RunningState());
            GameAction[] held = [GameAction.Left, GameAction.Right];
            play.Step(held);
            Expect.False(play.Session.Mode is Engine.Core.PlayingMode);
            play.Session.Camera.MoveTo(play.Session.Camera.Left, 514);
            var tops = new List<int> { play.Session.Camera.Top };
            int updates = 0;
            for (; updates < 500 && !(play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == acidStatue); updates++)
            {
                play.Step(held);
                if (play.Session.Camera.Top != tops[^1])
                    tops.Add(play.Session.Camera.Top);
            }

            Expect.Equal(acidStatue, play.Room.SceneFilePath);
            return (tops, updates, play.Samus.Position);
        }

        var cartridge = Through(fast: false);
        var fast = Through(fast: true);
        Expect.Equal("514,513,512", string.Join(",", cartridge.Tops.Take(3)));
        Expect.Equal("514,512", string.Join(",", fast.Tops.Take(2)));
        Expect.True(cartridge.Updates - fast.Updates >= 30, $"fast doors take {fast.Updates} updates, the cartridge's {cartridge.Updates}");
        Expect.Equal(cartridge.At, fast.At);
    }

    /// <summary>
    /// A jump left from beside Kronic Boost's gate, a missile fired up and back over it at a set update, follows the
    /// original CPU's 140 updates exactly, and sets the switch beyond off only where the cartridge does: with the
    /// ordinary jump's shot on update 8, which alone carries her through the opened gate, and with the spin jump's,
    /// Left let go, on update 5: Classic's wrong-side gate shots (#403, <c>--gate-jump-traces</c>). The cartridge's
    /// pose numbers and the gate's raw instruction have no counterpart here; her place and the switch are compared.
    /// </summary>
    [Check]
    public void KronicBoostsGateIsShotOpenFromTheWrongSideOnlyWhereTheCartridgeIs()
    {
        foreach ((int shoot, int aim, bool releaseLeft) in new[] { (7, 0, false), (8, 0, false), (9, 0, false), (16, 0, false), (8, 7, false), (4, 4, true), (5, 4, true), (6, 4, true) })
        {
            string suffix = releaseLeft ? $"spin-release-{shoot}" : aim == 0 ? shoot.ToString(System.Globalization.CultureInfo.InvariantCulture) : $"spin-{shoot}-{aim}";
            // frame,input,x,subx,y,(pose),triggered,(instruction). The cartridge's gate stays set off until it comes to
            // rest, a fact the gate here does not keep (AToggledGateTakesNoTellingUntilItRests checks when it rests);
            // what is compared is whether it has been set off by then.
            bool setOffYet = false;
            string[] expected = [.. File.ReadLines(Fixture($"gate-jump-403-{suffix}.csv")).Skip(1)
                .Select(line => line.Split(','))
                .Select(fields => string.Join(",", fields[0], fields[2], fields[3], fields[4], (setOffYet |= fields[6] == "1") ? 1 : 0))];
            Expect.Equal(140, expected.Length);

            using var play = new GlitchPlay("rooms/norfair/kronic_boost.room", PixelPosition.FromWhole(140, 379), Facing.Left, (0, 224));
            Samus samus = play.Samus;
            samus.Aim = Aim.DiagonalUp;
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
            samus.Select(Amounts.Missiles);
            var gate = play.Room.GetNode<Gate>("Gate");
            bool wasOpen = gate.IsOpen, setOff = false;
            var actual = new List<string>();
            for (int frame = -60; frame < 80; frame++)
            {
                var held = new List<GameAction>();
                if (frame >= 0)
                    held.AddRange([GameAction.Jump, GameAction.Left]);
                if (aim > 0 && frame == -1)
                    held.Add(GameAction.Left);
                if (frame >= 0 && frame >= aim)
                    held.Add(Actions.AngleUp);
                if (releaseLeft && frame >= aim)
                    held.Remove(GameAction.Left);
                if (frame == shoot)
                    held.Add(GameAction.Attack);
                play.Step([.. held]);
                setOff |= gate.IsOpen != wasOpen;
                actual.Add(string.Join(",", frame, samus.Position.X.Whole, samus.Position.X.Fraction, samus.Position.Y.Whole, setOff ? 1 : 0));
            }

            // The first update that differs, with the case it is of.
            int first = Enumerable.Range(0, expected.Length).FirstOrDefault(index => expected[index] != actual[index], -1);
            if (first >= 0)
                throw new CheckFailedException($"gate-jump-403-{suffix}: frame,x,subx,y,triggered expected {expected[first]}, got {actual[first]}.");
        }
    }

    /// <summary>
    /// A gate a switch has set off takes no telling until it rests, as the cartridge's gate wakes only at rest
    /// (Classic's DownwardGateObject, #4194): its opening ends showing it open through one update, which it rests
    /// after. Told so that the telling lands on that update, it stays open; told so that it lands on the next, the
    /// first at rest, it starts to close.
    /// </summary>
    [Check]
    public void AToggledGateTakesNoTellingUntilItRests()
    {
        using var play = new GlitchPlay("rooms/norfair/kronic_boost.room", PixelPosition.FromWhole(140, 379), Facing.Left, (0, 224));
        var gate = play.Room.GetNode<Gate>("Gate");
        // It shows itself on its first turn; it is set off once it has.
        play.Step();
        play.Step();
        Expect.False(gate.IsOpen);

        // Set off, it opens; the update its opening first shows it open is found by stepping until then.
        gate.Triggered("toggle");
        int steps = 0;
        while (!gate.HasOpened)
        {
            play.Step();
            if (++steps > 200)
                throw new CheckFailedException($"The gate never finished opening: open {gate.IsOpen}, opened {gate.HasOpened}.");
        }

        // Told now, the telling lands on its next update, the one it rests on: it is lost. Told an update later, it
        // lands on the first update at rest, and the gate wakes and closes.
        gate.Triggered("toggle");
        Expect.True(gate.IsOpen);
        play.Step();
        gate.Triggered("toggle");
        Expect.False(gate.IsOpen);
    }

    /// <summary>
    /// Running right, then jumping with a Super fired a few updates in, over a frozen Boyon, sets East Tunnel's green
    /// switch off from the one Boyon place and update the original CPU did, and from none of the eight about it; and
    /// Samus ends each where it left her: Classic's East Tunnel frozen-enemy gate glitch (#404). The cartridge's pose
    /// number has no counterpart here, so the records are compared without it.
    /// </summary>
    [Check]
    public void EastTunnelsSwitchIsSetOffOverAFrozenBoyonOnlyWhereTheCartridgeIs()
    {
        // enemyX,shootFrame,opened,openFrame,samusX,samusSubX,samusY,(pose),shotX,shotY
        string[] expected = [.. File.ReadLines(Fixture("east-gate-404-native.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(fields => string.Join(",", fields.Take(7).Concat(fields.Skip(8))))];
        Expect.Equal(9, expected.Length);

        var start = new PixelPosition(Pixels.FromParts(238, 8191), Pixels.FromWhole(139));
        (int, int) view = (128, 0);
        var actual = new List<string>();
        foreach (string record in expected)
        {
            string[] fields = record.Split(',');
            int enemyX = int.Parse(fields[0], System.Globalization.CultureInfo.InvariantCulture);
            int shootFrame = int.Parse(fields[1], System.Globalization.CultureInfo.InvariantCulture);

            // Each from a game begun afresh, as the cartridge's records were: what an update does turns on how many
            // there have been.
            using var play = new GlitchPlay("rooms/maridia/east_tunnel.room", start, Facing.Right, view);
            Samus samus = play.Samus;
            foreach (string equipment in new[] { Equipment.HiJumpBoots, Equipment.IceBeam, Equipment.WaveBeam })
                samus.Inventory.Grant(equipment);
            samus.Inventory.SetCapacity(Amounts.SuperMissiles, 10);
            samus.Inventory.Fill(Amounts.SuperMissiles);
            samus.Select(Amounts.SuperMissiles);

            // Every enemy but the first Boyon leaves the room; that one is frozen where the record puts it.
            Enemy boyon = play.Room.Enemies.First(enemy => enemy.Name == "Boyon");
            foreach (Enemy other in play.Room.Enemies.Where(enemy => enemy != boyon).ToList())
                play.Room.Remove(other);
            boyon.Position = PixelPosition.FromWhole(enemyX, 139);
            boyon.BeginStatus(Enemy.Frozen, 1000);
            var gate = play.Room.GetNode<Gate>("Gate");
            bool wasOpen = gate.IsOpen;

            // She runs right for 31 updates; then jumps, running and aiming up, and fires on the update the record says.
            for (int update = 0; update < 31; update++)
                play.Step(GameAction.Right, Actions.Run);
            int openFrame = -1;
            Projectile? shot = null;
            for (int update = 0; update < 40; update++)
            {
                play.Step(update == shootFrame
                    ? [GameAction.Jump, Actions.Run, Actions.AngleUp, GameAction.Attack]
                    : [GameAction.Jump, Actions.Run, Actions.AngleUp]);
                shot ??= play.Room.Projectiles.SingleOrDefault(projectile => projectile.Side == HitSide.Player);
                if (gate.IsOpen != wasOpen)
                {
                    openFrame = update;
                    break;
                }
            }

            PixelPosition at = samus.Position;
            PixelPosition struck = openFrame >= 0
                ? (shot ?? throw new CheckFailedException($"East Tunnel's switch was set off with no shot fired ({enemyX}, {shootFrame}).")).Position
                : PixelPosition.FromWhole(0, 0);
            actual.Add(string.Join(",", enemyX, shootFrame, openFrame >= 0 ? 1 : 0, openFrame,
                at.X.Whole, at.X.Fraction, at.Y.Whole, struck.X.Whole, struck.Y.Whole));
        }

        Expect.Equal(string.Join("\n", expected), string.Join("\n", actual));
    }

    /// <summary>
    /// Running left at full boost and jumping, the Grapple fired from the next update on, sets Green Hill's blue switch
    /// off from the two places and speeds the original CPU did and from none of the three about them; Samus and the
    /// grapple end each where it left them: Classic's Green Hill grapple and Speed Booster gate glitch (#405). The
    /// cartridge's pose number has no counterpart here, so the records are compared without it; the grapple's
    /// routine is compared as whether it is still firing.
    /// </summary>
    [Check]
    public void GreenHillsSwitchIsSetOffByTheGrappleAtFullBoostOnlyWhereTheCartridgeIs()
    {
        // startX,baseSpeed,opened,openFrame,samusX,samusSubX,samusY,(pose),grappleX,grappleY,grappleFunction
        string[] expected = [.. File.ReadLines(Fixture("green-gate-405-native.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(fields => string.Join(",", fields.Take(7).Concat(fields.Skip(8).Take(2)).Append(fields[10] == "C703" ? "firing" : "not firing")))];
        Expect.Equal(5, expected.Length);

        const string room = "rooms/brinstar/green_hill_zone.room";
        var actual = new List<string>();
        foreach (string record in expected)
        {
            string[] fields = record.Split(',');
            int startX = int.Parse(fields[0], System.Globalization.CultureInfo.InvariantCulture);
            int baseSpeed = int.Parse(fields[1], System.Globalization.CultureInfo.InvariantCulture);

            // She stands on the first floor in her column from block row 60 down, the view 96 pixels left of her and
            // with her 171 pixels down it, each from a game begun afresh, as the cartridge's records were.
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(startX, 0), Facing.Left);
            Samus samus = play.Samus;
            int restingY = play.RestingY(startX, firstRow: 60);
            play.Restart(PixelPosition.FromWhole(startX, restingY), Facing.Left, (Math.Max(0, startX - 0x60), Math.Max(0, restingY - 171)));

            foreach (string equipment in new[] { Equipment.GrappleBeam, Equipment.SpeedBooster })
                samus.Inventory.Grant(equipment);
            samus.Select(Equipment.GrappleBeam);
            samus.ChangeState(new RunningState());
            samus.Velocity = new PixelVelocity(Pixels.FromWhole(-baseSpeed), Pixels.Zero);
            samus.BeGivenDash(Pixels.FromWhole(4));
            samus.HasMomentum = true;
            samus.BoostFully();
            var gate = play.Room.GetNode<Gate>("Gate");
            bool wasOpen = gate.IsOpen;

            int openFrame = -1;
            for (int update = 0; update < 21; update++)
            {
                play.Step(update >= 1 ? [GameAction.Left, GameAction.Jump, GameAction.Attack] : [GameAction.Left, GameAction.Jump]);
                if (gate.IsOpen != wasOpen)
                {
                    openFrame = update;
                    break;
                }
            }

            SamusGrapple grapple = samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
            actual.Add(string.Join(",", startX, baseSpeed, openFrame >= 0 ? 1 : 0, openFrame,
                samus.Position.X.Whole, samus.Position.X.Fraction, samus.Position.Y.Whole,
                grapple.Anchor.X.Whole, grapple.Anchor.Y.Whole, grapple.IsOut && !grapple.IsLatched ? "firing" : "not firing"));
        }

        Expect.Equal(string.Join("\n", expected), string.Join("\n", actual));
    }

    /// <summary>
    /// Standing Samus moved right into a frozen Zero beside Caterpillar's gate is put where the Zero stops her, inside
    /// the gate's column, from the one distance and place the original CPU did, and the gate wakes for her there; a
    /// pixel less, the Zero a pixel further, or the Zero not frozen, the gate stops her outside it: Classic's
    /// Caterpillar frozen-enemy gate clip (#407). The gate's raw words in the records are left out: what they come to
    /// is whether it woke.
    /// </summary>
    [Check]
    public void CaterpillarsGateIsClippedIntoByAFrozenZeroOnlyWhereTheCartridgeIs()
    {
        // distance,enemyX,frozen,collided(65535 where an enemy stopped her),finalX,gateWoke,(gatePre),(gateList)
        string[] expected = [.. File.ReadLines(Fixture("frozen-gate-407-native.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(fields => string.Join(",", fields[0], fields[1], fields[2], fields[3] == "65535" ? 1 : 0, fields[4], fields[5]))];
        Expect.Equal(4, expected.Length);

        var start = PixelPosition.FromWhole(602, 860);
        var actual = new List<string>();
        foreach (string record in expected)
        {
            string[] fields = record.Split(',');
            int distance = int.Parse(fields[0], System.Globalization.CultureInfo.InvariantCulture);
            int enemyX = int.Parse(fields[1], System.Globalization.CultureInfo.InvariantCulture);
            bool frozen = fields[2] == "1";

            using var play = new GlitchPlay("rooms/brinstar/caterpillar.room", start, Facing.Right, (512, 768));
            Samus samus = play.Samus;
            var gate = play.Room.GetNode<Gate>("Gate");
            Expect.False(gate.IsOpen);
            Enemy zero = play.Room.Enemies.First(enemy => enemy.Name.ToString().StartsWith("Zero", StringComparison.Ordinal));
            zero.Position = PixelPosition.FromWhole(enemyX, 860);
            if (frozen)
                zero.BeginStatus(Enemy.Frozen, 1000);

            Engine.Collision.MoveResult moved = samus.MoveAcrossBy(Pixels.FromWhole(distance));
            Expect.True(moved.Blocked);
            bool byEnemy = moved.BlockedBy?.CollisionOwner is Enemy;
            int finalX = samus.Position.X.Whole;
            play.Step();
            actual.Add(string.Join(",", distance, enemyX, frozen ? 1 : 0, byEnemy ? 1 : 0, finalX, gate.IsOpen ? 1 : 0));
        }

        Expect.Equal(string.Join("\n", expected), string.Join("\n", actual));
    }
}
