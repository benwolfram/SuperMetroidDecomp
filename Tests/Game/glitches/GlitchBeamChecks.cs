using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>The glitch beams: Spazer and Plasma switched on together (#2712).</summary>
public sealed class GlitchBeamChecks
{
    /// <summary>
    /// The Murder Beam (#4115; Classic #399, <c>VerifyMurderBeam</c>): every beam switched on, Charge among them, Samus
    /// standing facing left, a charged shot let go. It "will simply remain in the location from where it's fired":
    /// its hit is the cartridge's 200, and it stays where it was launched, unseen, through 16 updates and beyond. A
    /// large Dessgeega (800) put on it, held off its own movement, takes 200, and 200 again once it can be struck
    /// again, and the shot outlasts both, as Classic's ordinary enemy of 1,000 did.
    /// </summary>
    [Check]
    public void TheMurderBeamStaysWhereItIsFiredAndStrikesAgain()
    {
        GlitchRoom room = GlitchRoom.Open("murder_beam", 16, 16, (_, row) => row >= 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 160), Facing.Left);
        Samus samus = play.Samus;
        foreach (string beam in new[] { Equipment.ChargeBeam, Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam })
            samus.Inventory.Grant(beam);
        for (int update = 0; update < 20; update++)
            play.Step();
        for (int update = 0; update < 200 && !samus.Weapons.IsCharged; update++)
            play.Step(GameAction.Attack);
        Expect.True(samus.Weapons.IsCharged, "the beam is charged");
        play.Step();

        Projectile shot = play.Room.Projectiles.Single(projectile => projectile.Launcher == samus);
        Expect.Equal(200, shot.Hit.Damage, "the Murder Beam's hit");
        PixelPosition fired = shot.Position;
        for (int update = 0; update < 16; update++)
        {
            play.Step();
            Expect.False(shot.HasEnded, $"update {update}: the shot is still there");
            Expect.Equal(fired, shot.Position, $"update {update}: the shot stays where it was launched");
        }

        // She stands across the room, out of the Dessgeega's reach: the shot stays where it was fired without her.
        samus.Position = new PixelPosition(Pixels.FromWhole(224), samus.Position.Y);
        Enemy hopper = ResourceLoader.Load<PackedScene>("res://game/enemies/hopper/hopper.tscn").Instantiate<Enemy>();
        hopper.DataFile = "enemies/dessgeega_large.json";
        hopper.Position = fired;
        Expect.True(play.Room.Spawn(hopper), "the Dessgeega placed");
        hopper.HoldOff(100_000);
        var healths = new List<int> { hopper.Health.Current };
        for (int update = 0; update < 200 && healths.Count < 3; update++)
        {
            play.Step();
            if (hopper.Health.Current != healths[^1])
                healths.Add(hopper.Health.Current);
        }

        Expect.Equal("800,600,400", string.Join(",", healths), "the Dessgeega's health, each time the shot strikes it");
        Expect.False(shot.HasEnded, "the shot outlasts both strikes");
    }

    /// <summary>
    /// The Murder Beam's charged shots hold no place of the five (#4685): six fired one after another all stay where
    /// they were fired, and a plain shot fires after them. On the cartridge five held every place for as long as the
    /// room lasted, and nothing could be fired again, not even at the door out.
    /// </summary>
    [Check]
    public void MurderBeamShotsLeaveTheShotsFree()
    {
        GlitchRoom room = GlitchRoom.Open("murder_beam_places", 16, 16, (_, row) => row >= 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 160), Facing.Left);
        Samus samus = play.Samus;
        foreach (string beam in new[] { Equipment.ChargeBeam, Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam })
            samus.Inventory.Grant(beam);
        for (int update = 0; update < 20; update++)
            play.Step();
        for (int fired = 1; fired <= 6; fired++)
        {
            for (int update = 0; update < 200 && !samus.Weapons.IsCharged; update++)
                play.Step(GameAction.Attack);
            Expect.True(samus.Weapons.IsCharged, $"charged for shot {fired}");
            for (int update = 0; update < 30; update++)
                play.Step();
            Expect.Equal(fired, MurderShotsOut(), $"the Murder Beam's shots out after the charged shot {fired}");
        }

        // The plain shots fired as each charge began are gone well before this.
        for (int update = 0; update < 120; update++)
            play.Step();
        int plainBefore = play.Room.Projectiles.Count(projectile => projectile.Launcher == samus && !projectile.HasEnded) - MurderShotsOut();
        play.Step(GameAction.Attack);
        play.Step();
        Expect.Equal(0, plainBefore, "no plain shot is out before the last press");
        Expect.Equal(1, play.Room.Projectiles.Count(projectile => projectile.Launcher == samus && !projectile.HasEnded) - MurderShotsOut(),
            "a plain shot fires after six Murder Beam shots");
        Expect.Equal(6, MurderShotsOut(), "the six Murder Beam shots are all still where they were fired");

        int MurderShotsOut() => play.Room.Projectiles.Count(projectile => projectile.Launcher == samus && !projectile.HasEnded && projectile.Hit.Damage == 200);
    }

    /// <summary>
    /// The Chainsaw does not charge (#4686): held for as long as a beam takes to charge and longer, it is not charged.
    /// The cartridge's charged Chainsaw reads past the end of its charged table and runs whatever Samus's state holds as
    /// code, which is not emulated.
    /// </summary>
    [Check]
    public void TheChainsawDoesNotCharge()
    {
        GlitchRoom room = GlitchRoom.Open("chainsaw_charge", 16, 16, (_, row) => row >= 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 160), Facing.Left);
        Samus samus = play.Samus;
        foreach (string beam in new[] { Equipment.ChargeBeam, Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam })
            samus.Inventory.Grant(beam);
        for (int update = 0; update < 20; update++)
            play.Step();
        for (int update = 0; update < 200; update++)
        {
            play.Step(GameAction.Attack);
            Expect.False(samus.Weapons.IsCharged, $"update {update}: the Chainsaw is not charged");
        }
    }

    /// <summary>
    /// The Chainsaw (#4113; Classic #396, <c>VerifyChainsawFiring</c>), with no Power Bomb out: Wave, Spazer and Plasma
    /// switched on together, Samus standing facing a blue door's cap, a shot let go. Its Wave scan opens the door it
    /// lies in on the update it is fired, and the shot, unseen and still, is gone after that update, as the cartridge's
    /// overread callback deletes it on its first.
    /// </summary>
    [Check]
    public void AChainsawShotWithNoPowerBombOpensABlueDoorAndIsGone()
    {
        GlitchRoom room = GlitchRoom.Open("chainsaw_door", 16, 16, (_, row) => row >= 12) with
        {
            Furnishing = () =>
            {
                var cap = ResourceLoader.Load<PackedScene>("res://game/objects/door_cap/door_cap.tscn").Instantiate<Barrier>();
                cap.Name = "Cap";
                cap.Set("DataFile", "objects/door_cap_blue_right.json");
                cap.Position = PixelPosition.FromWhole(144, 128);
                return [cap];
            },
        };
        using var play = ArmedForTheChainsaw(room, PixelPosition.FromWhole(136, 160));
        Samus samus = play.Samus;
        play.Step(GameAction.Attack);
        Expect.True(play.Room.Projectiles.Any(projectile => projectile.Launcher == samus), "the shot is out on the update it is fired");
        play.Step();
        play.Step();
        Expect.False(play.Room.Projectiles.Any(projectile => projectile.Launcher == samus && !projectile.HasEnded), "the shot is gone");
        Expect.True(play.Room.Objects.OfType<Barrier>().Single().IsOpen, "the blue door it lay in is open");
    }

    /// <summary>
    /// The Chainsaw with a Power Bomb exploding (#4113; Classic #396): the bomb laid away from her and its blast under
    /// way, a shot let go. It stays, still, for as long as the blast lasts, and a large Dessgeega (800) put on it, held
    /// off its own movement, takes the cartridge's 150 each time it can be struck (all that is left, the last time),
    /// through the Super Missile's column as the cartridge strikes it; once the blast is over the shot is gone.
    /// </summary>
    [Check]
    public void AChainsawShotLastsThroughAPowerBombsBlastAndStrikesFor150()
    {
        GlitchRoom room = GlitchRoom.Open("chainsaw_blast", 64, 16, (_, row) => row >= 12);
        using var play = ArmedForTheChainsaw(room, PixelPosition.FromWhole(136, 160));
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        PowerBomb bomb = Captures.LayPowerBomb(samus, PixelPosition.FromWhole(800, 184));
        for (int update = 0; update < 200 && !bomb.IsExploding; update++)
            play.Step();
        Expect.True(bomb.IsExploding, "the Power Bomb's blast is under way");
        play.Step(GameAction.Attack);
        Projectile shot = play.Room.Projectiles.Single(projectile => projectile.Launcher == samus && projectile is ChainsawShot);
        PixelPosition fired = shot.Position;
        samus.Position = new PixelPosition(Pixels.FromWhole(16 * 3), samus.Position.Y);
        Enemy hopper = ResourceLoader.Load<PackedScene>("res://game/enemies/hopper/hopper.tscn").Instantiate<Enemy>();
        hopper.DataFile = "enemies/dessgeega_large.json";
        hopper.Position = fired;
        Expect.True(play.Room.Spawn(hopper), "the Dessgeega placed");
        hopper.HoldOff(100_000);
        var healths = new List<int> { hopper.Health.Current };
        while (bomb.IsExploding && !shot.HasEnded)
        {
            play.Step();
            Expect.Equal(fired, shot.Position, "the shot stays where it was fired");
            if (hopper.Health.Current != healths[^1])
                healths.Add(hopper.Health.Current);
        }

        Expect.True(healths.Count >= 2, $"the Dessgeega is struck, its health {string.Join(",", healths)}");
        Expect.True(healths.Zip(healths.Skip(1)).All(pair => pair.First - pair.Second == 150 || (pair.Second == 0 && pair.First < 150)), $"each strike takes 150, or what is left: {string.Join(",", healths)}");
        for (int update = 0; update < 4; update++)
            play.Step();
        Expect.True(shot.HasEnded, "with the blast over the shot is gone");
    }

    /// <summary>
    /// The Chainsaw's interference with a yellow door (#4374; Classic #396's Orange-Door interference): a yellow door's
    /// cap on the path of a Power Bomb's blast, the bomb laid away from her. With no Chainsaw shot out the blast's border
    /// opens the door as it passes; with one fired as the blast begins, the Chainsaw strikes the border after the blast
    /// on every update, the door takes its refused hit in place of the blast's, and it stays shut.
    /// </summary>
    [Check]
    public void AChainsawShotKeepsAYellowDoorTheBlastPassesShut()
    {
        foreach (bool chainsaw in new[] { false, true })
        {
            GlitchRoom room = GlitchRoom.Open("chainsaw_yellow_door", 64, 16, (_, row) => row >= 12) with
            {
                Furnishing = () =>
                {
                    var cap = ResourceLoader.Load<PackedScene>("res://game/objects/door_cap/door_cap.tscn").Instantiate<Barrier>();
                    cap.Name = "Cap";
                    cap.Set("DataFile", "objects/door_cap_yellow_left.json");
                    cap.Position = PixelPosition.FromWhole(240, 128);
                    return [cap];
                },
            };
            using var play = ArmedForTheChainsaw(room, PixelPosition.FromWhole(600, 160));
            Samus samus = play.Samus;
            samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
            samus.Inventory.Fill(Amounts.PowerBombs);
            PowerBomb bomb = Captures.LayPowerBomb(samus, PixelPosition.FromWhole(360, 184));
            for (int update = 0; update < 200 && !bomb.IsExploding; update++)
                play.Step();
            Expect.True(bomb.IsExploding, "the Power Bomb's blast is under way");
            if (chainsaw)
                play.Step(GameAction.Attack);
            var door = play.Room.GetNode<Barrier>("Cap");
            for (int update = 0; update < 400 && bomb.IsExploding && !door.IsOpen; update++)
                play.Step();
            Expect.Equal(!chainsaw, door.IsOpen, chainsaw ? "with a Chainsaw shot out the yellow door stays shut" : "the blast opens the yellow door");
        }
    }

    /// <summary>
    /// The Chainsaw's size through a Power Bomb's blast (#4373): fired right as the blast is under way, it is sixteen
    /// pixels wide on every update and as tall as the charged Wave shot's animation makes it, which the cartridge's
    /// Chainsaw plays as its own: 24, 24, 32, 32, 40, 40, 46, 46, 48, 48, 46, 46, 40, 40, 32, 32, and round again. The
    /// original CPU's radii (<c>chainsaw-size-4373.csv</c>: the Chainsaw fired facing right with the Power Bomb's flag
    /// set and the cartridge's projectile handler run 48 times, a probe in the manner of Classic #396's
    /// <c>native-chainsaw-fire-probe.h</c>, whose first eight records it repeats), each twice over, are its size on each
    /// update from the one it is fired on.
    /// </summary>
    [Check]
    public void AChainsawShotSwellsAsTheCartridgesDoesThroughABlast()
    {
        // frame,type,list,timer,sprite,xradius,yradius,x,y
        int[][] native = [.. File.ReadLines(Captures.Fixture("chainsaw-size-4373.csv")).Skip(1)
            .Select(line => line.Split(',')).Select(fields => new[] { int.Parse(fields[5]) * 2, int.Parse(fields[6]) * 2 })];
        Expect.Equal(48, native.Length, "the capture's updates");
        GlitchRoom room = GlitchRoom.Open("chainsaw_size", 64, 16, (_, row) => row >= 12);
        using var play = ArmedForTheChainsaw(room, PixelPosition.FromWhole(136, 160));
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        PowerBomb bomb = Captures.LayPowerBomb(samus, PixelPosition.FromWhole(800, 184));
        for (int update = 0; update < 200 && !bomb.IsExploding; update++)
            play.Step();
        Expect.True(bomb.IsExploding, "the Power Bomb's blast is under way");
        play.Step(GameAction.Attack);
        Projectile shot = play.Room.Projectiles.Single(projectile => projectile.Launcher == samus && projectile is ChainsawShot);
        var sizes = new List<string>();
        for (int update = 0; update < native.Length && !shot.HasEnded; update++)
        {
            if (update > 0)
                play.Step();
            sizes.Add($"{shot.Area.Width}x{shot.Area.Height}");
        }

        Expect.Equal(string.Join(",", native.Select(size => $"{size[0]}x{size[1]}")), string.Join(",", sizes), "its size on each update from the one it is fired on");
    }

    /// <summary>Samus standing at <paramref name="at"/> facing right in <paramref name="room"/>, Wave, Spazer and Plasma switched on together.</summary>
    private static GlitchPlay ArmedForTheChainsaw(GlitchRoom room, PixelPosition at)
    {
        var play = new GlitchPlay(room, at, Facing.Right);
        foreach (string beam in new[] { Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam })
            play.Samus.Inventory.Grant(beam);
        for (int update = 0; update < 20; update++)
            play.Step();
        return play;
    }
}
