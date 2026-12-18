using Engine.Actors;
using Engine.Input;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's weapon tuning (#4822) as an option of the project's mod <c>redux</c>, WEAPON TUNING: its beam
/// speeds by her beams, its quicker full charge and its bomb spread, all given in her data.
/// </summary>
public sealed class ReduxWeaponTuningChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its weapon tuning on and its other options off.</summary>
    private static readonly ProjectMod Tuning = new("redux", "weapon_tuning");

    /// <summary>The project's mod of Super Metroid Redux, with its weapon tuning off.</summary>
    private static readonly ProjectMod Without = new("redux", "weapon_cooldown");

    /// <summary>
    /// Redux's beam speeds by her beams switched on, straight and diagonally: power, wave and ice go slower diagonally,
    /// spazer keeps the cartridge's, plasma goes faster both ways, and spazer and plasma together keep the cartridge's.
    /// Without the option every beam keeps the cartridge's.
    /// </summary>
    [Check]
    public void ReduxsBeamSpeedsGoByHerBeams()
    {
        using var play = ReduxPhysicsChecks.Play("redux_beam_speeds", Tuning);
        Samus samus = play.Samus;
        Inventory inventory = samus.Inventory;
        WeaponStats beam = samus.Weapons.Named(Arsenal.Beam);
        string Speeds() => $"{beam.SpeedFor(inventory, diagonal: false).ToNumber()}/{beam.SpeedFor(inventory, diagonal: true).ToNumber()}";

        Expect.Equal("4.0625/1.73046875", Speeds(), "the power beam");
        foreach (string equipment in new[] { Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam })
        {
            inventory.Grant(equipment);
            inventory.Switch(equipment, on: false);
        }

        inventory.Switch(Equipment.WaveBeam, on: true);
        inventory.Switch(Equipment.IceBeam, on: true);
        Expect.Equal("4.0625/1.73046875", Speeds(), "wave and ice");
        inventory.Switch(Equipment.Spazer, on: true);
        Expect.Equal("4.0625/2.73046875", Speeds(), "wave, ice and spazer");
        inventory.Switch(Equipment.Spazer, on: false);
        inventory.Switch(Equipment.PlasmaBeam, on: true);
        Expect.Equal("6.0625/4.73046875", Speeds(), "wave, ice and plasma");
        inventory.Switch(Equipment.Spazer, on: true);
        Expect.Equal("4.0625/2.73046875", Speeds(), "spazer and plasma together");

        // The cartridge picks a speed by the shot's kind, and the hyper beam's is the plasma beam's ($90:BCF9).
        inventory.Switch(Equipment.Spazer, on: false);
        inventory.Switch(Equipment.IceBeam, on: false);
        inventory.Grant(Equipment.ChargeBeam);
        inventory.Grant(Equipment.HyperBeam);
        Expect.Equal("6.0625/4.73046875", Speeds(), "the hyper beam");

        using var stock = ReduxPhysicsChecks.Play("redux_beam_speeds_off", Without);
        WeaponStats stockBeam = stock.Samus.Weapons.Named(Arsenal.Beam);
        Expect.Equal("4.0625/2.73046875",
            $"{stockBeam.SpeedFor(stock.Samus.Inventory, diagonal: false).ToNumber()}/{stockBeam.SpeedFor(stock.Samus.Inventory, diagonal: true).ToNumber()}",
            "the power beam without the option");
    }

    /// <summary>A plasma shot she fires flies two pixels an update faster with the option on than without it.</summary>
    [Check]
    public void APlasmaShotFliesAtReduxsSpeed()
    {
        Expect.Equal(2.0, PlasmaShotSpeed(Tuning) - PlasmaShotSpeed(Without));
    }

    /// <summary>
    /// With the option on, her beam charges fully in 44 updates and her suit pulses from then, while a charged spin
    /// still takes the cartridge's 60; without it, both take 60.
    /// </summary>
    [Check]
    public void HerChargeIsFullSoonerWithTheOptionOn()
    {
        using var play = ReduxPhysicsChecks.Play("redux_charge", Tuning);
        Samus samus = play.Samus;
        Expect.Equal("44 44 60", $"{samus.Weapons.Named(Arsenal.Beam).ChargeUpdates} {samus.Values.ChargePulseUpdates} {samus.Values.ChargedSpinUpdates}");

        using var stock = ReduxPhysicsChecks.Play("redux_charge_off", Without);
        Samus stockSamus = stock.Samus;
        Expect.Equal("60 60 60", $"{stockSamus.Weapons.Named(Arsenal.Beam).ChargeUpdates} {stockSamus.Values.ChargePulseUpdates} {stockSamus.Values.ChargedSpinUpdates}");
    }

    /// <summary>With the option on, a bomb spread's five bombs burst together after 17 updates, thrown as Redux throws them.</summary>
    [Check]
    public void HerBombSpreadIsReduxsWithTheOptionOn()
    {
        static string Spread(Samus samus) =>
            $"{string.Join(",", samus.Values.BombSpreadFuses)} {string.Join(" ", samus.Values.BombSpreadThrows.Select(t => $"{t.X.ToNumber()}:{t.Y.ToNumber()}"))}";

        using var play = ReduxPhysicsChecks.Play("redux_bomb_spread", Tuning);
        Expect.Equal("17,17,17,17,17 -2:-1 -4.5:-2 0:0.5 1.9375:-1 4.5:-2", Spread(play.Samus));

        using var stock = ReduxPhysicsChecks.Play("redux_bomb_spread_off", Without);
        Expect.Equal("120,110,100,110,120 -1:0 -0.5:-1 0:-1.5 0.5:-1 1:0", Spread(stock.Samus));
    }

    /// <summary>
    /// With the option on, her bomb spread still takes the cartridge's full charge of 60 updates: Redux lowers only the
    /// beam's release ($90:B85F) and her suit's pulse ($91:D755), not the spread's own check ($90:C0B6).
    /// </summary>
    [Check]
    public void HerBombSpreadStillTakesTheFullChargeWithTheOptionOn()
    {
        int on = ShortestSpreadHold(Tuning), off = ShortestSpreadHold(Without);
        Expect.True(off > 0, "a held charge spreads her bombs without the option");
        Expect.Equal(off, on, "the shortest hold that spreads her bombs, with the option on and without it");
    }

    /// <summary>
    /// The fewest updates she holds a charge standing, before she curls into the ball holding it and lets go, for five
    /// bombs to spread, with <paramref name="mod"/> laid; nought if no hold up to 90 spreads them.
    /// </summary>
    private static int ShortestSpreadHold(ProjectMod mod)
    {
        bool Spreads(int hold)
        {
            using var play = ReduxPhysicsChecks.Play("redux_spread_hold", mod);
            Samus samus = play.Samus;
            foreach (string equipment in new[] { Equipment.ChargeBeam, Equipment.MorphBall, Equipment.Bombs })
                samus.Inventory.Grant(equipment);
            for (int update = 0; update < hold; update++)
                play.Step(GameAction.Attack);
            play.Step(GameAction.Attack, GameAction.Down);
            for (int update = 0; update < 4; update++)
                play.Step(GameAction.Attack);
            play.Step(GameAction.Attack, GameAction.Down);
            for (int update = 0; update < 20; update++)
                play.Step(GameAction.Attack);
            // Redux's bombs burst soon after, so the most out at once is counted.
            int most = 0;
            for (int update = 0; update < 4; update++)
            {
                play.Step();
                most = Math.Max(most, samus.Weapons.LiveOf(Arsenal.Bomb).Count);
            }

            return most == 5;
        }

        // A longer hold spreads them whenever a shorter one does.
        int low = 1, high = 90;
        if (!Spreads(high))
            return 0;
        while (low < high)
        {
            int middle = (low + high) / 2;
            if (Spreads(middle))
                high = middle;
            else
                low = middle + 1;
        }

        return low;
    }

    /// <summary>
    /// With the option on, the ice special attack's lights circle her 96 pixels out in place of 32; without it, 32.
    /// </summary>
    [Check]
    public void TheIceLightsCircleFurtherOutWithTheOptionOn()
    {
        // The cartridge's sine table rounds each axis to the pixel, so a light lies a pixel or so off the circle.
        int on = IceCircle(Tuning).Radius, off = IceCircle(Without).Radius;
        Expect.True(Math.Abs(on - 96) <= 2 && Math.Abs(off - 32) <= 2, $"the lights circle {on} pixels out with the option on and {off} without it");
    }

    /// <summary>
    /// With the option on, she fires while the ice special attack's lights circle her, as their hold of one update
    /// runs out before she can fire again; without it, their hold of two keeps her from firing.
    /// </summary>
    [Check]
    public void SheFiresThroughTheIceLightsWithTheOptionOn()
    {
        Expect.Equal("True False", $"{IceCircle(Tuning).Fired} {IceCircle(Without).Fired}");
    }

    /// <summary>
    /// The ice special attack let loose with <paramref name="mod"/> laid: how far from her its first light circles
    /// after some updates, and whether a beam shot of hers leaves while they circle on.
    /// </summary>
    private static (int Radius, bool Fired) IceCircle(ProjectMod mod)
    {
        using var play = ReduxPhysicsChecks.Play("redux_ice_circle", mod);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.IceBeam);
        Expect.True(samus.PutOutSpecialAttack(Abilities.IceShots), "the ice lights put out");
        for (int update = 0; update < 10; update++)
            play.Step();
        SpecialAttack light = play.Room.Projectiles.OfType<SpecialAttack>().First();
        int radius = (int)Math.Round(Math.Sqrt(Math.Pow((light.Position.X - samus.Position.X).ToNumber(), 2) + Math.Pow((light.Position.Y - samus.Position.Y).ToNumber(), 2)));
        bool fired = false;
        for (int update = 0; update < 20 && !fired; update++)
        {
            if (update % 2 == 0)
                play.Step(GameAction.Attack);
            else
                play.Step();
            fired = play.Room.Projectiles.Any(shot => shot is not SpecialAttack && shot.Launcher == samus);
        }

        return (radius, fired);
    }

    /// <summary>How fast across a plasma shot flies the update after Samus, standing still, fires it to the right, with <paramref name="mod"/> laid.</summary>
    private static double PlasmaShotSpeed(ProjectMod mod)
    {
        using var play = ReduxPhysicsChecks.Play("redux_plasma_shot", mod);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.PlasmaBeam);
        play.Step(GameAction.Attack);
        play.Step();
        return samus.Weapons.LiveOf(Arsenal.Beam).Single().Velocity.X.ToNumber();
    }
}
