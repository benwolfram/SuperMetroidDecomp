using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;
using Rebirth.Values;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's physics (#4291) as a physics profile (#4859), the project's mod <c>redux</c> with its option
/// PHYSICS on: its rules
/// and values hold with it laid and not under TAS SYNC; its mediums; and the rules of landing, respinning and jumping
/// off the ground that it switches on.
/// </summary>
public sealed class ReduxPhysicsChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its physics on and its other options off.</summary>
    internal static readonly ProjectMod Profile = new("redux", "physics");

    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>
    /// The game's own data switches no rule on; the Redux profile switches every one on; and TAS SYNC, on as play begins or
    /// switched on during it, sets the profile aside, her values read again as it does.
    /// </summary>
    [Check]
    public void TheProfileSwitchesItsRulesOnAndTasSyncSetsItAside()
    {
        System.Reflection.PropertyInfo[] rules = typeof(SamusRulesData).GetProperties();
        using (var play = Play("redux_none"))
        {
            Expect.Equal("", string.Join(" ", rules.Where(rule => (bool)rule.GetValue(play.Samus.Rules)!).Select(rule => rule.Name)), "no rule is on in the game's own data");
            Expect.True(play.Samus.WallJumpGoesOnUnsteered && play.Samus.AttackEndsSafety && !play.Samus.KeepsSpeedOffFloor, "she moves as on the cartridge");
        }

        using (var play = Play("redux_on", Profile))
        {
            Expect.Equal("", string.Join(" ", rules.Where(rule => !(bool)rule.GetValue(play.Samus.Rules)!).Select(rule => rule.Name)), "every rule is on in Redux's profile");
            Expect.True(!play.Samus.WallJumpGoesOnUnsteered && !play.Samus.AttackEndsSafety && play.Samus.KeepsSpeedOffFloor, "she moves as Redux has her");
            PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
            ShownSettings.Apply(play.Session);
            play.Step();
            Expect.Equal(8, play.Samus.Values.WallJumpReach, "TAS SYNC switched on sets the profile's values aside at once");
            Expect.False(play.Samus.Rules.Respin, "TAS SYNC switched on sets the profile's rules aside at once");
        }

        using (var play = new GlitchPlay(GlitchRoom.Open("redux_tas", 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: [Profile]))
            Expect.False(play.Samus.Rules.Respin, "under TAS SYNC from the start, the profile is set aside");
    }

    /// <summary>Redux's profile gives her mediums the patch's values; the game's own are the cartridge's.</summary>
    [Check]
    public void ReduxsMediumsCarryThePatchsValues()
    {
        using (var play = Play("redux_mediums", Profile))
        {
            IReadOnlyList<PlayerMedium> redux = play.Samus.Mediums;
            PlayerMedium air = Of(redux, PlayerMedium.Air), water = Of(redux, "water"), lava = Of(redux, "lava"), acid = Of(redux, "acid");
            Expect.Equal(4, water.PictureHold);
            Expect.Equal(2.25, water.WallJumpSpeed);
            Expect.Equal(2.5, water.BoostedWallJumpSpeed);
            Expect.Equal(1.0625, water.Speeds["bomb_jump"]);
            Expect.Equal(1.75, water.MovesFor("running").TopSpeed);
            Expect.Equal(0x1000 / 65536.0, water.MovesFor("running").Acceleration);
            Expect.Equal(3.75, lava.JumpSpeed);
            Expect.Equal(4.5, acid.BoostedJumpSpeed);
            Expect.Equal(2.0625, acid.Speeds["bomb_jump"]);
            Expect.Equal(2.25, air.MovesFor("crawling_jumping").TopSpeed);
            foreach (PlayerMedium medium in redux)
            {
                Expect.Equal(1.0, medium.Speeds["space_jump_least_fall"]);
                Expect.Equal(8.0, medium.Speeds["space_jump_most_fall"]);
                Expect.Equal(4.0, medium.MovesFor("bomb_jumping").TopSpeed);
            }

            Expect.Equal(10, play.Samus.Values.WallJumpReach);
            Expect.Equal(8, play.Samus.Values.KnockbackUpdates);
            Expect.Equal(0x3A, play.Samus.Values.ShinesparkWindupUpdates);
            Expect.Equal(2, play.Samus.Values.BoostStageStep);
        }

        using (var play = Play("redux_cartridge_mediums"))
        {
            Expect.Equal(3, Of(play.Samus.Mediums, "water").PictureHold);
            Expect.Equal(2.75, Of(play.Samus.Mediums, "lava").JumpSpeed);
            Expect.Equal(2.5, Of(play.Samus.Mediums, PlayerMedium.Air).Speeds["space_jump_least_fall"]);
            Expect.Equal(1, play.Samus.Values.BoostStageStep);
        }
    }

    /// <summary>
    /// The arithmetic of the rules Redux switches on: a backflip's lift by its count, the spring ball's roll by her dash,
    /// and sand's pull by what it is and how she moves.
    /// </summary>
    [Check]
    public void ReduxsLiftRollAndSandAreThePatchs()
    {
        Expect.Equal("0 5 5 5 5 3 3 0 0", string.Join(" ", new[] { 0, 1, 2, 3, 4, 5, 0x24, 0x25, 0x40 }.Select(SwitchedRules.BackflipLift)));
        Expect.Equal(116, Enumerable.Range(1, 0x40).Sum(SwitchedRules.BackflipLift));
        Expect.Equal("3 2 1 1 7 4", string.Join(" ",
            new[] { (0, false), (1, false), (2, false), (5, false), (0, true), (3, true) }.Select(each => SwitchedRules.RollPictureLength(each.Item1, each.Item2))));

        Pixels pull = Pixels.FromNumber(1.125), limit = Pixels.FromNumber(2.5);
        Expect.Equal((Pixels.Zero, Pixels.FromWhole(6)), SwitchedRules.SandPull(SwitchedRules.QuicksandSurfaceBlock, moving: true, eased: false, Pixels.FromWhole(2), limit));
        Expect.Equal((Pixels.FromParts(0, 256), Pixels.FromWhole(6)), SwitchedRules.SandPull(SwitchedRules.QuicksandSurfaceBlock, moving: true, eased: true, Pixels.FromWhole(2), limit));
        Expect.Equal((pull, Pixels.FromWhole(6)), SwitchedRules.SandPull(SwitchedRules.QuicksandSurfaceBlock, moving: false, eased: false, pull, limit));
        Expect.Equal((Pixels.Zero, limit), SwitchedRules.SandPull(SwitchedRules.FastSandfallBlock, moving: true, eased: false, Pixels.FromNumber(1.75), limit));
        Expect.Equal((pull, limit), SwitchedRules.SandPull("blocks/air_slow_sandfall.json", moving: true, eased: false, pull, limit));
    }

    /// <summary>
    /// Under Redux a jump off the ground with the speed booster adds exactly half her dash, carried as any sum; on the
    /// cartridge half its whole pixels and all its part of a pixel, with nothing carried. A wall jump's is the cartridge's.
    /// </summary>
    [Check]
    public void AJumpAddsHalfHerDashCarriedUnderRedux()
    {
        (Pixels plain, Pixels boosted, Pixels wall, Pixels boostedWall) cartridge = Launches(profile: false), redux = Launches(profile: true);
        Expect.Equal(Pixels.FromParts(cartridge.plain.Whole + 1, (cartridge.plain.Fraction + 0xC000) % Pixels.FractionsPerPixel), cartridge.boosted);
        Expect.Equal(redux.plain + Pixels.FromParts(1, 0xE000), redux.boosted);
        Expect.Equal(Pixels.FromParts(redux.wall.Whole + 1, (redux.wall.Fraction + 0xC000) % Pixels.FractionsPerPixel), redux.boostedWall);
    }

    /// <summary>
    /// Landing out of a fall aiming level with speed across, under Redux she keeps that speed and holds still while she
    /// settles; on the cartridge the landing brings it to rest.
    /// </summary>
    [Check]
    public void UnderReduxSheHoldsStillLandingWithHerSpeed()
    {
        (Pixels landed, Pixels afterSettling, int movedSettling) = LandFromAFall(redux: true);
        Expect.True(!landed.IsZero, $"under Redux her speed across is kept as she lands: {landed}");
        Expect.Equal(landed, afterSettling);
        Expect.Equal(0, movedSettling);
        (landed, _, _) = LandFromAFall(redux: false);
        Expect.True(landed.IsZero, $"on the cartridge the landing brings her speed across to rest: {landed}");
    }

    /// <summary>A fresh press of jump in a fall spins her under Redux, and does nothing on the cartridge.</summary>
    [Check]
    public void UnderReduxAFreshJumpInAFallSpinsHer()
    {
        Expect.True(PressJumpInAFall(redux: true) is SpinJumpingState, "under Redux the press spins her");
        Expect.True(PressJumpInAFall(redux: false) is FallingState, "on the cartridge she falls on");
    }

    /// <summary>
    /// Redux's Classic Booster, laid over its physics, gives the Speed Booster back the cartridge's: its stages climbed
    /// one at a time ($90:8592), a shinespark that costs energy ($90:D0CE, $90:D0FD, $90:D129) and a boost that ends
    /// with her momentum as a spin turns her ($91:F66F). A run from standing boosts her on the cartridge's update with
    /// it, and sooner under the physics alone.
    /// </summary>
    [Check]
    public void ClassicBoosterGivesTheCartridgesBoostBackOverThePhysics()
    {
        var classic = new ProjectMod("redux", "physics", "classic_booster");
        int cartridge = UpdatesToBoost(), redux = UpdatesToBoost(Profile), restored = UpdatesToBoost(classic);
        Expect.True(redux < cartridge,
            $"under Redux's physics she boosts sooner: {redux} updates for the cartridge's {cartridge}");
        Expect.Equal(cartridge, restored, "with the Classic Booster she boosts on the cartridge's update");

        using var play = Play("redux_classic_booster", classic);
        Expect.Equal(1, play.Samus.Values.BoostStageStep);
        Expect.False(play.Samus.Rules.SparkCostsNothing, "a shinespark costs her energy");
        Expect.False(play.Samus.Rules.BoostOutlastsSpinTurn, "her boost ends with her momentum in a spin's turn");
        Expect.True(play.Samus.Rules.BoostPacedByStage, "the rest of Redux's physics stays");
    }

    /// <summary>
    /// How many updates she runs, from standing in a long plain room with the dash held, before she boosts.
    /// </summary>
    private static int UpdatesToBoost(params ProjectMod[] profiles)
    {
        using var play = Play(GlitchRoom.Open("redux_boost_run", 160, 16, (_, row) => row == 12),
            PixelPosition.FromWhole(48, 171), profiles);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        for (int update = 1; update <= 4 * Most; update++)
        {
            play.Step(GameAction.Right, new GameAction(samus.Values.DashAction));
            if (samus.IsBoosting)
                return update;
        }

        throw new CheckFailedException($"She did not boost within {4 * Most} updates.");
    }

    /// <summary>A rule-bound spike's rule is the heavy spikes': it holds with the profile that switches it on.</summary>
    [Check]
    public void TheWreckedShipsSpikesHurtUnderReduxAlone()
    {
        using (var play = Play("redux_spikes_off"))
        {
            Expect.False(play.Samus.HoldsRule(Samus.HeavySpikesRule), "off, the unpowered spikes hurt nothing");
            Expect.Throws<InvalidOperationException>(() => play.Samus.HoldsRule("no_such_rule"));
        }

        using (var play = Play("redux_spikes_on", Profile))
            Expect.True(play.Samus.HoldsRule(Samus.HeavySpikesRule), "on, they hurt");
    }

    /// <summary>Her launch speeds with a dash of 3.75 pixels: a jump's and a wall jump's, the speed booster off and on.</summary>
    private static (Pixels Plain, Pixels Boosted, Pixels Wall, Pixels BoostedWall) Launches(bool profile)
    {
        using var play = profile ? Play("redux_launch", Profile) : Play("redux_launch");
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.BeGivenDash(Pixels.FromParts(3, 0xC000));
        samus.Inventory.Switch(Equipment.SpeedBooster, on: false);
        Pixels plain = samus.LaunchSpeed(offWall: false, Player.Jumping), wall = samus.LaunchSpeed(offWall: true, Player.Jumping);
        samus.Inventory.Switch(Equipment.SpeedBooster, on: true);
        return (plain, samus.LaunchSpeed(offWall: false, Player.Jumping), wall, samus.LaunchSpeed(offWall: true, Player.Jumping));
    }

    /// <summary>
    /// Has her fall from high in a plain room, holding the way she faces, until she lands: her speed across as she
    /// lands, the same after an update with nothing held, and how far she moved across in that update.
    /// </summary>
    private static (Pixels Landed, Pixels AfterSettling, int MovedSettling) LandFromAFall(bool redux)
    {
        using var play = redux ? Play("redux_landing", Profile) : Play("redux_landing");
        Samus samus = play.Samus;
        samus.Position = PixelPosition.FromWhole(48, 96);
        samus.ChangeState(new FallingState());
        for (int update = 1; update <= Most; update++)
        {
            play.Step(GameAction.Right);
            if (samus.State is not StandingState)
                continue;
            Pixels landed = samus.Velocity.X;
            int x = samus.Position.X.Whole;
            play.Step();
            return (landed, samus.Velocity.X, samus.Position.X.Whole - x);
        }

        throw new CheckFailedException($"She did not land within {Most} updates (Redux {redux}).");
    }

    /// <summary>Has her fall from high in a plain room for a few updates, then press jump: the state she is then in.</summary>
    private static PlayerState PressJumpInAFall(bool redux)
    {
        using var play = redux ? Play("redux_respin", Profile) : Play("redux_respin");
        Samus samus = play.Samus;
        samus.Position = PixelPosition.FromWhole(48, 48);
        samus.ChangeState(new FallingState());
        for (int update = 0; update < 4; update++)
            play.Step();
        play.Step(GameAction.Jump);
        return samus.State;
    }

    private static PlayerMedium Of(IEnumerable<PlayerMedium> mediums, string name) => mediums.Single(medium => medium.MediumName == name);

    /// <summary>Play in a plain room, with TAS SYNC off, which the checks' play has on as the harnesses that play recordings do, with the project's mods <paramref name="profiles"/>.</summary>
    internal static GlitchPlay Play(string name, params ProjectMod[] profiles) => Play(GlitchRoom.Open(name, 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), profiles);

    /// <summary>Play in <paramref name="room"/>, Samus standing at <paramref name="at"/>, with TAS SYNC off, with the project's mods <paramref name="profiles"/>.</summary>
    internal static GlitchPlay Play(GlitchRoom room, PixelPosition at, params ProjectMod[] profiles) =>
        new(room, at, Facing.Right, projectMods: profiles, tasSync: false);
}
