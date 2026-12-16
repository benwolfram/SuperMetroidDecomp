using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's Heavy Physics (#4820) as a physics profile (#4859), the project's mod <c>redux</c> with its option
/// HEAVY PHYSICS on:
/// its mediums, alone and laid over Redux's physics; the limit of her fall; and her bombs' fuse.
/// </summary>
public sealed class ReduxWeightChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its Heavy Physics on and its other options off.</summary>
    private static readonly ProjectMod Profile = new("redux", "heavy_physics");

    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>Heavy Physics' profile gives her mediums the patch's values; the game's own are the cartridge's.</summary>
    [Check]
    public void HeavyMediumsCarryThePatchsValues()
    {
        using (var play = ReduxPhysicsChecks.Play("redux_heavy_mediums", Profile))
        {
            IReadOnlyList<PlayerMedium> heavy = play.Samus.Mediums;
            PlayerMedium air = Of(heavy, PlayerMedium.Air);
            Expect.Equal(0x3400 / 65536.0, air.Gravity);
            Expect.Equal(6.875, air.JumpSpeed);
            Expect.Equal(9.0, air.BoostedJumpSpeed);
            Expect.Equal(7.625, air.WallJumpSpeed);
            Expect.Equal(8.5, air.BoostedWallJumpSpeed);
            Expect.Equal(3.75, air.Speeds["bomb_jump"]);
            Expect.Equal("2.25 2.375 2 2 3.25 3.375", string.Join(" ",
                new[] { "jumping", "spin_jumping", "falling", "crawling_in_air", "crawling_jumping", "wall_jumping" }.Select(state => air.MovesFor(state).TopSpeed)));
            Expect.Equal(2, Of(heavy, "water").PictureHold);
            Expect.Equal(2.75, Of(heavy, "lava").JumpSpeed);
            foreach (PlayerMedium medium in heavy)
                Expect.Equal(7.0, medium.FallSpeedLimit);
        }

        using (var play = ReduxPhysicsChecks.Play("redux_heavy_cartridge"))
        {
            PlayerMedium own = Of(play.Samus.Mediums, PlayerMedium.Air);
            Expect.Equal(4.875, own.JumpSpeed);
            Expect.Equal(5.0, own.FallSpeedLimit);
            Expect.Equal(1.25, own.MovesFor("jumping").TopSpeed);
        }
    }

    /// <summary>
    /// Laid over Redux's physics, Heavy Physics' values hold where both give one, as the patch is laid over Redux, and the
    /// physics' hold where Heavy Physics gives none; and the medium she moves in is that.
    /// </summary>
    [Check]
    public void OverThePhysicsHeavyValuesHoldWhereBothGiveOne()
    {
        using var play = ReduxPhysicsChecks.Play("redux_heavy_over_physics", new ProjectMod("redux", "heavy_physics", "physics"));
        IReadOnlyList<PlayerMedium> both = play.Samus.Mediums;
        PlayerMedium air = Of(both, PlayerMedium.Air);
        Expect.Equal(3.25, air.MovesFor("crawling_jumping").TopSpeed);
        Expect.Equal(1.0, air.Speeds["space_jump_least_fall"]);
        Expect.Equal(2, Of(both, "water").PictureHold);
        Expect.Equal(3.75, Of(both, "lava").JumpSpeed);
        Expect.True(play.Samus.Decides(Decisions.Respin), "the physics' rules hold under Heavy Physics");

        play.Step();
        Expect.Equal(0x3400 / 65536.0, play.Samus.Medium.Gravity);
        Expect.Equal(1.0, play.Samus.Medium.Speeds["space_jump_least_fall"]);
        Expect.Equal(3.25, play.Samus.Medium.MovesFor("crawling_jumping").TopSpeed);
    }

    /// <summary>Under Heavy Physics her fall stops gaining speed at seven whole pixels an update; on the cartridge at five.</summary>
    [Check]
    public void HerFallStopsGainingAtSevenUnderHeavyPhysics()
    {
        Expect.Equal(7, FastestFall(heavy: true));
        Expect.Equal(5, FastestFall(heavy: false));
    }

    /// <summary>Under Heavy Physics a bomb and a power bomb she lays have a fuse of fifty updates; on the cartridge sixty.</summary>
    [Check]
    public void HerBombsFusesAreFiftyUnderHeavyPhysics()
    {
        Expect.Equal((50, 50), FusesLaid(heavy: true));
        Expect.Equal((60, 60), FusesLaid(heavy: false));
    }

    /// <summary>
    /// A bomb laid under her throws her with the same fuse left as on the cartridge, so under Heavy Physics, its fuse ten
    /// updates shorter, ten updates sooner.
    /// </summary>
    [Check]
    public void UnderHeavyPhysicsHerBombThrowsHerTenUpdatesSooner()
    {
        Expect.Equal(UpdatesToBombJump(heavy: false) - 10, UpdatesToBombJump(heavy: true));
    }

    /// <summary>The project's mods a play with Heavy Physics or without has.</summary>
    private static ProjectMod[] Profiles(bool heavy) => heavy ? [Profile] : [];

    /// <summary>Has her fall from high in a tall plain room until she lands: the most whole pixels of speed down she reached.</summary>
    private static int FastestFall(bool heavy)
    {
        using var play = ReduxPhysicsChecks.Play(GlitchRoom.Open("redux_heavy_fall", 16, 40, (_, row) => row == 38), PixelPosition.FromWhole(128, 587), Profiles(heavy));
        Samus samus = play.Samus;
        samus.Position = PixelPosition.FromWhole(128, 48);
        samus.ChangeState(new FallingState());
        int fastest = 0;
        for (int update = 1; update <= Most; update++)
        {
            play.Step();
            if (samus.State is StandingState)
                return fastest;
            fastest = Math.Max(fastest, samus.Velocity.Y.Whole);
        }

        throw new CheckFailedException($"She did not land within {Most} updates (Heavy Physics {heavy}).");
    }

    /// <summary>Lays a bomb and then a power bomb through her weapons, curled up: the fuse each was laid with.</summary>
    private static (int Bomb, int PowerBomb) FusesLaid(bool heavy)
    {
        using var play = ReduxPhysicsChecks.Play("redux_heavy_fuses", Profiles(heavy));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.Grant(Equipment.Bombs);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        samus.ChangeState(new CrawlingState());
        Expect.True(samus.Weapons.Fire(samus, samus.Weapons.Named(Arsenal.Bomb), charged: false), "the bomb is laid");
        Bomb bomb = play.Room.Projectiles.OfType<Bomb>().Single();
        int bombFuse = bomb.UpdatesLeft;
        samus.Weapons.SetWait(0);
        Expect.True(samus.Weapons.Fire(samus, samus.Weapons.Named(Arsenal.PowerBomb), charged: false), "the power bomb is laid");
        return (bombFuse, play.Room.Projectiles.OfType<PowerBomb>().Single().FuseUpdates);
    }

    /// <summary>Curls her up, lays a bomb under her by the attack, and counts the updates until it throws her.</summary>
    private static int UpdatesToBombJump(bool heavy)
    {
        using var play = ReduxPhysicsChecks.Play("redux_heavy_bomb_jump", Profiles(heavy));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.Grant(Equipment.Bombs);
        samus.ChangeState(new CrawlingState());
        for (int update = 0; update < 8; update++)
            play.Step();
        play.Step([GameAction.Attack]);
        Expect.True(play.Room.Projectiles.OfType<Bomb>().Any(), "the bomb is laid");
        for (int update = 1; update <= Most; update++)
        {
            play.Step();
            if (samus.State is BombJumpingState)
                return update;
        }

        throw new CheckFailedException($"Her bomb did not throw her within {Most} updates (Heavy Physics {heavy}).");
    }

    private static PlayerMedium Of(IEnumerable<PlayerMedium> mediums, string name) => mediums.Single(medium => medium.MediumName == name);
}
