using Engine.Configuration;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Enemies;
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
    /// The game's own data switches no rule on; the Redux profile switches on every one of how she moves and
    /// fights, those of her reserves, the pause screen and the scope being other options'; and TAS SYNC, on as play begins or
    /// switched on during it, sets the profile aside, her values read again as it does.
    /// </summary>
    [Check]
    public void TheProfileSwitchesItsRulesOnAndTasSyncSetsItAside()
    {
        Engine.World.Decision[] decisions = [.. PlayerDecisions.All, .. Decisions.All];
        Engine.World.Decision[] others =
        [
            Decisions.ReservesKeepTheRest, Decisions.RefillHoldsSafety, Decisions.PouringCanStop, Decisions.SuitSearchReachesLast,
            Decisions.ScopeShowsRockBehind, Decisions.ScopeSeesThroughDarkenedRooms,
        ];
        using (var play = Play("redux_none"))
        {
            Expect.Equal("", string.Join(" ", decisions.Where(play.Samus.Decides).Select(decision => decision.Name)), "the game answers every decision no");
        }

        using (var play = Play("redux_on", Profile))
        {
            Expect.Equal("", string.Join(" ", decisions.Except(others).Where(decision => !play.Samus.Decides(decision)).Select(decision => decision.Name)), "Redux's profile answers every one of its own yes");
            Expect.Equal("", string.Join(" ", others.Where(play.Samus.Decides).Select(decision => decision.Name)), "and none of the other options'");
            play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
            ShownSettings.Apply(play.Session);
            play.Step();
            Expect.Equal(8, play.Samus.Values.WallJumpReach, "TAS SYNC switched on sets the profile's values aside at once");
            Expect.False(play.Samus.Decides(Decisions.Respin), "TAS SYNC switched on sets the profile's rules aside at once");
        }

        using (var play = new GlitchPlay(GlitchRoom.Open("redux_tas", 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: [Profile]))
            Expect.False(play.Samus.Decides(Decisions.Respin), "under TAS SYNC from the start, the profile is set aside");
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
    /// The arithmetic of the rules Redux switches on: a backflip's lift by its count, and the spring ball's roll by her
    /// dash.
    /// </summary>
    [Check]
    public void ReduxsLiftAndRollAreThePatchs()
    {
        Expect.Equal("0 5 5 5 5 3 3 0 0", string.Join(" ", new[] { 0, 1, 2, 3, 4, 5, 0x24, 0x25, 0x40 }.Select(SwitchedRules.BackflipLift)));
        Expect.Equal(116, Enumerable.Range(1, 0x40).Sum(SwitchedRules.BackflipLift));
        Expect.Equal("3 2 1 1 7 4", string.Join(" ",
            new[] { (0, false), (1, false), (2, false), (5, false), (0, true), (3, true) }.Select(each => SwitchedRules.RollPictureLength(each.Item1, each.Item2))));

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
        Expect.False(play.Samus.Decides(Decisions.SparkCostsNothing), "a shinespark costs her energy");
        Expect.False(play.Samus.Decides(Decisions.BoostOutlastsSpinTurn), "her boost ends with her momentum in a spin's turn");
        Expect.True(play.Samus.Decides(Decisions.BoostPacedByStage), "the rest of Redux's physics stays");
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
            Expect.False(play.Samus.Decides(Decisions.HeavySpikesHurtUnpowered), "off, the unpowered spikes hurt nothing");
        }

        using (var play = Play("redux_spikes_on", Profile))
            Expect.True(play.Samus.Decides(Decisions.HeavySpikesHurtUnpowered), "on, they hurt");
    }

    /// <summary>
    /// A wall jump's screw attack, held toward a column of bomb blocks, breaks through them under Redux; on the
    /// cartridge it stops at them, as its bomb block breaks only to a spin jump's screw attack ($84:CE83), which breaks
    /// through them either way.
    /// </summary>
    [Check]
    public void UnderReduxAWallJumpsScrewAttackBreaksBombBlocks()
    {
        Expect.False(BreaksBombBlocks(wallJump: true, redux: false), "on the cartridge a wall jump's screw attack breaks no bomb block");
        Expect.True(BreaksBombBlocks(wallJump: true, redux: true), "under Redux a wall jump's screw attack breaks one");
        Expect.True(BreaksBombBlocks(wallJump: false, redux: false), "on the cartridge a spin jump's screw attack breaks one");
        Expect.True(BreaksBombBlocks(wallJump: false, redux: true), "and under Redux");
    }

    /// <summary>
    /// Whether her screw attack, in a wall jump or a spin jump begun in the air and held toward a column of bomb blocks
    /// beside her, breaks one of them within <see cref="Most"/> updates.
    /// </summary>
    private static bool BreaksBombBlocks(bool wallJump, bool redux)
    {
        var rows = new string[32];
        for (int row = 0; row < 32; row++)
            rows[row] = string.Concat(Enumerable.Range(0, 32).Select(column => row == 31 ? '#' : column == 14 ? 'B' : '.'));
        var room = new GlitchRoom($"redux_bomb_blocks_{wallJump}_{redux}", rows)
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['B'] = new() { ["kind"] = "block", ["block"] = "blocks/bomb_block_respawning_break1x1.json" },
            },
        };
        using var play = redux ? Play(room, PixelPosition.FromWhole(192, 300), Profile) : Play(room, PixelPosition.FromWhole(192, 300));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.ScrewAttack);
        samus.ChangeState(wallJump ? new WallJumpingState() : new SpinJumpingState());
        play.HoldAlready(GameAction.Jump);
        var column = new PixelRect(14 * 16, 0, 16, 31 * 16);
        int blocks = play.Room.Terrain.BlocksIn(column).Count;
        for (int update = 0; update < Most && samus.State is WallJumpingState or SpinJumpingState; update++)
        {
            play.Step(GameAction.Jump, GameAction.Right);
            if (play.Room.Terrain.BlocksIn(column).Count < blocks)
                return true;
        }

        return false;
    }

    /// <summary>
    /// An eye door's spit flies on once its eye is destroyed, until it meets terrain, as the cartridge's does: its
    /// handler writes the burst to another shot's place ($86:B6B9). Redux's physics fixes that write ($86:B704), and
    /// by the decision spit_bursts_with_its_eye it bursts as its eye is destroyed.
    /// </summary>
    [Check]
    public void AnEyeDoorsSpitFliesOnOnceItsEyeIsDestroyed()
    {
        (int flownOn, bool burstAtOnce) = KillAnEyeDoorUnderItsSpit(redux: false);
        Expect.True(!burstAtOnce, "without the decision the spit goes on as its eye is destroyed");
        Expect.True(flownOn >= 10, $"without the decision the spit flies on {flownOn} updates once its eye is destroyed");
        (int reduxFlownOn, bool reduxBurst) = KillAnEyeDoorUnderItsSpit(redux: true);
        Expect.True(reduxBurst, $"with the decision the spit bursts as its eye is destroyed, flying on {reduxFlownOn} updates");
    }

    /// <summary>
    /// Has her stand before Kraid's eye door until its eye spits, then takes her out of its way and destroys the eye
    /// once the spit flies: the updates it went on moving once the eye was struck, and whether it stopped within
    /// the three updates after.
    /// </summary>
    private static (int FlownOn, bool BurstAtOnce) KillAnEyeDoorUnderItsSpit(bool redux)
    {
        using GlitchPlay play = new("rooms/brinstar/kraid_eye_door.room", PixelPosition.FromWhole(400, 400), Facing.Right,
            projectMods: redux ? [Profile] : null, tasSync: false);
        Samus samus = play.Samus;
        EyeDoorEye eye = play.Room.FindChildren("*", owned: false).OfType<EyeDoorEye>().Single();
        EyeDoorSpit? spit = null;
        PixelPosition last = default;
        for (int update = 0; update < 20 * Most; update++)
        {
            play.Step();
            spit ??= play.Room.FindChildren("*", owned: false).OfType<EyeDoorSpit>().FirstOrDefault(each => !each.HasEnded);
            if (spit is null)
                continue;
            if (spit.Position != last && last != default)
                break;
            last = spit.Position;
        }

        Expect.True(spit is not null && spit.Position != last, $"the eye spits and its spit flies (Redux {redux})");
        // Out of its way, so it meets no one: it flies on at where she stood.
        samus.Position = PixelPosition.FromWhole(64, 400);
        Engine.Collision.Collider body = eye.FindChildren("*", owned: false).OfType<Engine.Collision.Collider>().First();
        Expect.Equal(Engine.World.HitResult.Hurt, eye.TakeHit(new Hit(300, HitSide.Player, new HitKind(HitKinds.SuperMissile)), body), $"a super missile strikes the eye (Redux {redux})");
        int moving = 0;
        bool burst = false;
        for (int update = 0; update < Most && spit!.IsInsideTree() && !spit.HasEnded; update++)
        {
            last = spit.Position;
            play.Step();
            if (spit.Position == last)
            {
                // The eye takes the strike in its own turn, and the spit stops moving on the update after it bursts.
                burst = update < 3;
                break;
            }

            moving++;
        }

        Expect.True(eye.IsDestroyed, $"the eye is destroyed (Redux {redux})");
        return (moving, burst);
    }

    /// <summary>
    /// Leaving a screw attack's spin in the air at full boost, the speed booster's glow goes on from the place the screw
    /// attack's left in the colourings they share. On the cartridge, where that is past the boost's four, she shows for
    /// four updates the colours its table reads past its end ($91:DA89); under Redux it goes no further than its last.
    /// Spins of different lengths leave the place at each of the screw attack's six.
    /// </summary>
    [Check]
    public void UnderReduxTheSpeedGlowKeepsToItsColoursOutOfAScrewAttack()
    {
        Expect.Equal("4 4", string.Join(" ", PastEndUpdates(redux: false)), "on the cartridge each of the two colourings past the end shows for four updates");
        Expect.Equal("", string.Join(" ", PastEndUpdates(redux: true)), "under Redux none shows");
    }

    /// <summary>
    /// The updates each colouring past the end of the boost's glow is shown for in a row, leaving spins of a dozen
    /// lengths, one count for each such colouring met.
    /// </summary>
    private static List<int> PastEndUpdates(bool redux)
    {
        var shown = new List<int>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int held = 1; held <= 12; held++)
        {
            string? last = null;
            int run = 0;
            foreach (string colouring in ColouringsOutOfAScrewAttack(redux, held))
            {
                if (colouring == last)
                {
                    run++;
                    continue;
                }

                if (last is not null && last.StartsWith("speed_booster_past_end_", StringComparison.Ordinal) && seen.Add(last))
                    shown.Add(run);
                (last, run) = (colouring, 1);
            }
        }

        return shown;
    }

    /// <summary>
    /// Leaving a screw attack's spin in the air at full boost, the speed booster's glow goes on from the place after the
    /// one the screw attack's glow showed last, which wraps from the last of its six to its first ($91:D9B2): spins of
    /// eight lengths, ending on each of its six, have the boost's glow begin with the colouring of that place, its
    /// table read past its end on the cartridge at places four and five ($91:DA89).
    /// </summary>
    [Check]
    public void OutOfAScrewAttackTheSpeedGlowReadsOnFromWhereTheScrewAttacksLeftOff()
    {
        Expect.Equal("1 2 3 past_end_0 past_end_1 0 1 2", FirstSpeedColourings(redux: false), "on the cartridge");
        Expect.Equal("1 2 3 3 3 0 1 2", FirstSpeedColourings(redux: true), "under Redux, which keeps to the boost's four");
    }

    /// <summary>The first colouring of the boost's glow after spins of five to twelve updates, without its suit's name.</summary>
    private static string FirstSpeedColourings(bool redux) => string.Join(" ", Enumerable.Range(5, 8).Select(held =>
        ColouringsOutOfAScrewAttack(redux, held).First(colouring => colouring.StartsWith("speed_booster_", StringComparison.Ordinal))
            .Replace("speed_booster_", "", StringComparison.Ordinal).Replace("power_", "", StringComparison.Ordinal)));

    /// <summary>
    /// Runs her to full boost with the screw attack switched on, spins her off the ground for <paramref name="held"/>
    /// updates and has her shoot to leave it in the air, still boosting: the colouring she shows on each update after.
    /// </summary>
    private static List<string> ColouringsOutOfAScrewAttack(bool redux, int held)
    {
        using GlitchPlay play = RunToFullBoost(redux, $"redux_speed_glow_{redux}_{held}", Equipment.ScrewAttack);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < held; update++)
            play.Step(GameAction.Right, dash, GameAction.Jump);
        if (samus.State is not SpinJumpingState)
            throw new CheckFailedException($"Jumping at full boost she is in {samus.State.GetType().Name}, not a spin (Redux {redux}).");
        var colourings = new List<string>();
        for (int update = 0; update < Most && samus.IsBoosting; update++)
        {
            play.Step(update == 0 ? [GameAction.Right, dash, GameAction.Jump, GameAction.Attack] : [GameAction.Right, dash, GameAction.Jump]);
            colourings.Add(samus.Colours.Suit);
        }

        return colourings;
    }

    /// <summary>
    /// At full charge and full boost the charge's pulse shows on the updates the boost's glow keeps her colours as
    /// they are, the boost's colouring on the update it moves on: the cartridge loads the pulse before the boost's glow,
    /// which loads nothing in between ($91:D9B2).
    /// </summary>
    [Check]
    public void AtFullChargeTheBoostsGlowLetsThePulseShowInBetween()
    {
        using GlitchPlay play = RunToFullBoost(redux: false, "speed_glow_charge_pulse", Equipment.ChargeBeam, GameAction.Attack);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        var shown = new List<string>();
        for (int update = 0; update < 16 && samus.IsBoosting; update++)
        {
            play.Step(GameAction.Right, dash, GameAction.Attack);
            shown.Add(samus.Colours.Suit);
        }

        Expect.Equal(16, shown.Count, "she boosts for sixteen updates");
        string Kind(string colouring) => colouring.StartsWith("speed_booster_", StringComparison.Ordinal) ? "boost"
            : colouring.StartsWith("charge_", StringComparison.Ordinal) ? "pulse" : colouring;
        Expect.Equal(string.Join(" ", Enumerable.Repeat("pulse pulse pulse boost", 4)), string.Join(" ", shown.Select(Kind)),
            "the boost's colouring every fourth update, the pulse's in between");
    }

    /// <summary>
    /// Play resumed with the speed booster switched off starts the place the screw attack's glow and the boost's share
    /// over ($91:E633): her spin's glow begins again from its first colouring.
    /// </summary>
    [Check]
    public void SwitchingTheSpeedBoosterOffStartsTheScrewAttacksGlowOver()
    {
        using GlitchPlay play = Play("screw_glow_booster_off");
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.Inventory.Grant(Equipment.ScrewAttack);
        for (int update = 0; update < 4; update++)
            play.Step(GameAction.Right);
        var screw = new List<string>();
        for (int update = 0; update < Most && screw.Count < 4; update++)
        {
            play.Step(GameAction.Right, GameAction.Jump);
            if (samus.Colours.Suit.StartsWith("screw_attack_", StringComparison.Ordinal))
                screw.Add(samus.Colours.Suit);
        }

        Expect.Equal(4, screw.Distinct().Count(), $"her spin glows through four colourings: {string.Join(" ", screw)}");
        samus.Inventory.Switch(Equipment.SpeedBooster, on: false);
        samus.ReconcileAfterPause();
        play.Step(GameAction.Right, GameAction.Jump);
        Expect.True(samus.State is SpinJumpingState, "she is still spinning");
        Expect.Equal(screw[0], samus.Colours.Suit, "her spin's glow starts over");
    }

    /// <summary>
    /// Leaving a screw attack's spin at full boost puts her suit's colours back as her pose changes ($91:F433): until
    /// the boost's glow moves on she shows them, not the screw attack's last.
    /// </summary>
    [Check]
    public void LeavingAScrewAttacksSpinPutsHerSuitBack()
    {
        var between = new List<string>();
        for (int held = 5; held <= 12; held++)
            between.AddRange(ColouringsOutOfAScrewAttack(redux: false, held).TakeWhile(colouring => !colouring.StartsWith("speed_booster_", StringComparison.Ordinal)));
        Expect.True(between.Count > 0, "some spin leaves updates before the boost's glow moves on");
        Expect.Equal("suit_power_0", string.Join(" ", between.Distinct()), "she shows her suit's colours until it does");
    }

    /// <summary>
    /// Play resuming after a pause, and the item cancel dropping her charge, put her suit's colours on her at once
    /// ($91:E633, $90:C545): on the updates the boost's glow keeps her colours, she then shows her suit's.
    /// </summary>
    [Check]
    public void PlayResumingAndAnItemCancelPutHerSuitBack()
    {
        foreach (bool pause in new[] { true, false })
        {
            using GlitchPlay play = RunToFullBoost(redux: false, $"suit_back_{pause}");
            Samus samus = play.Samus;
            var dash = new GameAction(samus.Values.DashAction);
            string before = samus.Colours.Suit;
            for (int update = 0; update < 16 && (samus.Colours.Suit == before || !samus.Colours.Suit.StartsWith("speed_booster_", StringComparison.Ordinal)); update++)
                play.Step(GameAction.Right, dash);
            Expect.True(samus.Colours.Suit.StartsWith("speed_booster_", StringComparison.Ordinal), $"the boost's glow moves on: {samus.Colours.Suit}");
            if (pause)
            {
                samus.ReconcileAfterPause();
                play.Step(GameAction.Right, dash);
            }
            else
            {
                play.Step(GameAction.Right, dash, Actions.ItemCancel);
            }

            Expect.True(samus.IsBoosting, "she is still boosting");
            Expect.Equal("suit_power_0", samus.Colours.Suit, pause ? "after the pause" : "after the item cancel");
        }
    }

    /// <summary>
    /// The update a charged shot's flash ends at full boost, she shows her suit's colours: the cartridge loads them and
    /// skips the boost's glow that update ($91:D743).
    /// </summary>
    [Check]
    public void TheUpdateAShotsFlashEndsShowsHerSuit()
    {
        using GlitchPlay play = RunToFullBoost(redux: false, "shot_flash_end", Equipment.ChargeBeam, GameAction.Attack);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < 8; update++)
            play.Step(GameAction.Right, dash, GameAction.Attack);
        var shown = new List<string>();
        for (int update = 0; update < 24 && samus.IsBoosting; update++)
        {
            play.Step(GameAction.Right, dash);
            shown.Add(samus.Colours.Suit);
        }

        static bool Flash(string colouring) => !colouring.StartsWith("speed_booster_", StringComparison.Ordinal)
            && !colouring.StartsWith("charge_", StringComparison.Ordinal) && !colouring.StartsWith("suit_", StringComparison.Ordinal);
        int last = shown.FindLastIndex(Flash);
        Expect.True(last >= 0 && last + 1 < shown.Count, $"the shot's flash shows and ends: {string.Join(" ", shown)}");
        Expect.Equal("suit_power_0", shown[last + 1], $"the update after its last: {string.Join(" ", shown)}");
    }

    /// <summary>
    /// A screw attack's spin from shallow water glows while her feet are under the surface and her top above it: the
    /// cartridge keeps her colours only with her top under it ($91:D9B5).
    /// </summary>
    [Check]
    public void AScrewAttackGlowsWithHerTopAboveTheWater()
    {
        GlitchRoom room = GlitchRoom.Open("screw_shallow_water", 16, 16, (_, row) => row == 12) with { Liquid = ("liquids/water.json", 160) };
        using GlitchPlay play = Play(room, PixelPosition.FromWhole(128, 171));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.ScrewAttack);
        for (int update = 0; update < 4; update++)
            play.Step(GameAction.Right);
        int glowing = 0;
        var seen = new List<string>();
        for (int update = 0; update < 40; update++)
        {
            play.Step(GameAction.Right, GameAction.Jump);
            seen.Add($"{samus.State.GetType().Name}:{samus.Position.Y.Whole}:{samus.FeetAreInLiquid}:{samus.Colours.Suit}");
            if (samus.FeetAreInLiquid && samus.Colours.Suit.StartsWith("screw_attack_", StringComparison.Ordinal))
                glowing++;
        }

        Expect.True(glowing > 0, $"her screw attack glows with her feet in the water: {string.Join(" ", seen)}");
    }

    /// <summary>
    /// Under Redux, which keeps her boost as she turns from a wall in a spin, a wall jump at full boost keeps her
    /// colours as they are ($91:D9B2): her boost's glow, still rising as she leaves the wall, does not move on.
    /// </summary>
    [Check]
    public void UnderReduxAWallJumpAtFullBoostKeepsHerColours()
    {
        // She reaches full boost 56 pixels short of the wall, so her glow is still rising as she meets it.
        (GlitchPlay play, _) = SpinToAWall(redux: true, "redux_wall_jump_glow", 1653);
        using (play)
        {
            Samus samus = play.Samus;
            string ready = samus.Colours.Suit;
            var shown = new List<string>();
            for (int update = 0; update < 12; update++)
            {
                play.Step(GameAction.Left, GameAction.Jump);
                Expect.True(samus.State is WallJumpingState && samus.IsBoosting, $"she wall jumps at full boost: {samus.State.GetType().Name}");
                shown.Add(samus.Colours.Suit);
            }

            Expect.True(ready.StartsWith("speed_booster_", StringComparison.Ordinal), $"her boost glows as she turns: {ready}");
            Expect.Equal(string.Join(" ", Enumerable.Repeat(ready, 12)), string.Join(" ", shown), "her colours through the wall jump");
        }
    }

    /// <summary>
    /// A screw attack's spin showing itself ready for a wall loads her suit's colours over a full charge's pulse
    /// ($91:D9B2 after $91:D743): the cartridge's spin handler loads them after the pulse's.
    /// </summary>
    [Check]
    public void ASpinReadyForAWallShowsHerSuitOverAFullCharge()
    {
        (GlitchPlay play, List<string> seen) = SpinToAWall(redux: false, "ready_spin_over_pulse", 48, Equipment.ScrewAttack, Equipment.ChargeBeam, GameAction.Attack);
        using (play)
        {
            Expect.True(seen.Any(colouring => colouring.StartsWith("charge_", StringComparison.Ordinal)), $"her full charge's pulse shows: {string.Join(" ", seen)}");
            Expect.Equal("suit_power_0", play.Samus.Colours.Suit, $"the spin ready for the wall: {string.Join(" ", seen.TakeLast(8))}");
        }
    }

    /// <summary>
    /// Turning in a screw attack's spin from a run ends her run's momentum, which starts the place the screw attack's
    /// glow shares with the boost's over ($91:F624, $91:DE53): her spin's glow goes on from its first colouring.
    /// </summary>
    [Check]
    public void TurningInAScrewAttacksSpinFromARunStartsItsGlowOver()
    {
        GlitchRoom room = GlitchRoom.Open("screw_spin_turn", 400, 16, (_, row) => row == 12);
        using GlitchPlay play = Play(room, PixelPosition.FromWhole(48, 171));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.Inventory.Grant(Equipment.ScrewAttack);
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < 24; update++)
            play.Step(GameAction.Right, dash);
        var screw = new List<string>();
        for (int update = 0; update < Most && screw.Count < 3; update++)
        {
            play.Step(GameAction.Right, dash, GameAction.Jump);
            if (samus.Colours.Suit.StartsWith("screw_attack_", StringComparison.Ordinal))
                screw.Add(samus.Colours.Suit);
        }

        Expect.Equal(3, screw.Distinct().Count(), $"her spin glows through three colourings: {string.Join(" ", screw)}");
        Expect.False(samus.IsBoosting, "she has not reached full boost");
        var after = new List<string>();
        for (int update = 0; update < 8 && !after.Any(colouring => colouring.StartsWith("screw_attack_", StringComparison.Ordinal)); update++)
        {
            play.Step(GameAction.Left, dash, GameAction.Jump);
            after.Add(samus.Colours.Suit);
        }

        Expect.True(samus.State is SpinJumpingState && samus.Facing == Facing.Left, $"she turns in her spin, in {samus.State.GetType().Name}");
        Expect.Equal(screw[0], after[^1], $"her spin's glow after the turn: {string.Join(" ", after)}");
    }

    /// <summary>
    /// Taking up the X-ray scope at full boost, she keeps the boost's colours: the cartridge's handler for the scope
    /// loads none of her suit's while it lasts ($91:DCB4).
    /// </summary>
    [Check]
    public void TakingUpTheScopeAtFullBoostKeepsHerColours()
    {
        using GlitchPlay play = RunToFullBoost(redux: false, "scope_at_full_boost", Equipment.XrayScope);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < 16; update++)
            play.Step(GameAction.Right, dash);
        play.Step(GameAction.Right);
        samus.Select(Equipment.XrayScope);
        play.Step(GameAction.Right);
        string boosted = samus.Colours.Suit;
        Expect.True(boosted.StartsWith("speed_booster_", StringComparison.Ordinal), $"her boost glows: {boosted}");
        var shown = new List<string>();
        for (int update = 0; update < 8; update++)
        {
            play.Step(GameAction.Right, dash);
            Expect.True(samus.State is XrayState, $"she takes up the scope, in {samus.State.GetType().Name}");
            shown.Add(samus.Colours.Suit);
        }

        Expect.Equal(string.Join(" ", Enumerable.Repeat(boosted, 8)), string.Join(" ", shown), "her colours in the scope");
    }

    /// <summary>
    /// Play resuming in a wall jump's launch with the screw attack on skips it into the screw attack's spin ($91:E894):
    /// on her first update after the pause she glows, and her spin strikes an enemy she meets ($90:A734). Its first
    /// picture is held for what the launch's picture had left, as the cartridge sets only her picture.
    /// </summary>
    [Check]
    public void UnpausingInAWallJumpsLaunchSpinsHerAtOnce()
    {
        (string look, List<string> shown, bool struck, int held, int left) = UnpauseInAWallJump("unpause_wall_jump", Equipment.ScrewAttack);
        Expect.Equal("wall_jump_screw", look, "her look after the pause");
        Expect.True(shown[0].StartsWith("screw_attack_", StringComparison.Ordinal), $"she glows on her first update after the pause: {string.Join(" ", shown)}");
        Expect.True(struck, "her spin strikes the enemy");
        Expect.Equal(left, held, "updates her spin's first picture is held: the launch picture's left");
    }

    /// <summary>
    /// Play resuming in a wall jump's launch without the screw attack skips it into the plain spin, even with the space
    /// jump on ($91:E894, picture 3).
    /// </summary>
    [Check]
    public void UnpausingInAWallJumpsLaunchWithoutTheScrewAttackSpinsHerPlainly()
    {
        (string look, _, _, _, _) = UnpauseInAWallJump("unpause_wall_jump_plain", Equipment.SpaceJump, enemy: false);
        Expect.Equal("wall_jump_spinning", look, "her look after the pause");
    }

    /// <summary>
    /// Play resuming in a space jump's spin out of a wall jump turns it plain, as the cartridge sets the plain spin's
    /// picture on every resume in a wall jump without the screw attack ($91:E894).
    /// </summary>
    [Check]
    public void UnpausingInAWallJumpsSpaceJumpSpinTurnsItPlain()
    {
        (string look, _, _, _, _) = UnpauseInAWallJump("unpause_wall_jump_space", Equipment.SpaceJump, launchOver: true, enemy: false);
        Expect.Equal("wall_jump_spinning", look, "her look after the pause");
    }

    /// <summary>
    /// Has her wall jump from a spin at full boost with <paramref name="equipment"/> and <paramref name="more"/>,
    /// holding <paramref name="held"/>, an enemy on her unless not <paramref name="enemy"/>, then pause in its launch, or once its spin shows with
    /// <paramref name="launchOver"/>, and play on two updates: her wall jump's look and her colourings after the
    /// pause, whether she struck the enemy, the updates her first picture after the pause was held and those the one
    /// before it had left.
    /// </summary>
    private static (string Look, List<string> Shown, bool Struck, int Held, int Left) UnpauseInAWallJump(string name, string equipment, string? more = null, GameAction? held = null, bool launchOver = false, bool enemy = true)
    {
        (GlitchPlay play, _) = SpinToAWall(redux: false, name, 48, equipment, more, held);
        using (play)
        {
            Samus samus = play.Samus;
            SamusVisual visual = samus.GetNode<SamusVisual>("Visual");
            GameAction[] actions = held is { } action ? [GameAction.Left, GameAction.Jump, action] : [GameAction.Left, GameAction.Jump];
            play.Step(actions);
            Expect.True(samus.State is WallJumpingState && samus.WallJumpLook == "wall_jumping", $"she wall jumps, still launching: {samus.State.GetType().Name}");
            for (int update = 0; launchOver && samus.WallJumpLook == "wall_jumping"; update++)
            {
                Expect.True(update < Most && samus.State is WallJumpingState, $"her launch ends in the wall jump: {samus.State.GetType().Name}");
                play.Step(actions);
            }

            TimelineStep before = visual.Shown!;
            int shownFor = 1;
            Enemy? target = null;
            int health = 0;
            if (enemy)
            {
                target = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/crawler/crawler.tscn").Instantiate<Enemy>();
                target.Set("DataFile", "enemies/zoomer.json");
                target.Position = samus.Position;
                Expect.True(play.Room.Spawn(target), "the enemy placed");
                target.HoldOff(100_000);
                health = target.Health.Current;
            }

            samus.ReconcileAfterPause();
            var shown = new List<string>();
            string look = "";
            int firstHeld = 0;
            TimelineStep? first = null;
            for (int update = 0; update < 2 || (first is not null && ReferenceEquals(visual.Shown, first) && update < Most); update++)
            {
                if (update < 2 && target is not null)
                    target.Position = samus.Position;
                play.Step(actions);
                Expect.True(samus.State is WallJumpingState, $"she is still wall jumping {update + 1} updates after the pause, in {samus.State.GetType().Name}");
                if (update == 0)
                    (look, first) = (samus.WallJumpLook ?? "", visual.Shown);
                if (ReferenceEquals(visual.Shown, first))
                    firstHeld++;
                if (update < 2)
                    shown.Add(samus.Colours.Suit);
            }

            bool struck = target is not null && (play.Room.IsLeaving(target) || !play.Room.Enemies.Contains(target) || target.Health.Current < health);
            return (look, shown, struck, firstHeld, before.Updates - shownFor);
        }
    }

    /// <summary>
    /// Runs her right from <paramref name="startX"/> in a room walled at its right end, with the speed booster,
    /// <paramref name="equipment"/> and <paramref name="held"/> held, spins at full boost from 64 pixels short of the
    /// wall and turns her from it as she meets it, until her spin shows itself ready for it: the play, and the
    /// colourings she showed on the way.
    /// </summary>
    private static (GlitchPlay Play, List<string> Seen) SpinToAWall(bool redux, string name, int startX, string? equipment = null, string? more = null, GameAction? held = null)
    {
        GlitchRoom room = GlitchRoom.Open(name, 120, 16, (column, row) => row == 12 || (column == 119 && row < 12));
        GlitchPlay play = redux ? Play(room, PixelPosition.FromWhole(startX, 171), Profile) : Play(room, PixelPosition.FromWhole(startX, 171));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        foreach (string item in new[] { equipment, more }.OfType<string>())
            samus.Inventory.Grant(item);
        var dash = new GameAction(samus.Values.DashAction);
        var seen = new List<string>();
        int phase = 0;
        for (int update = 0; update < 4 * Most; update++)
        {
            GameAction[] actions = phase switch
            {
                0 => [GameAction.Right, dash],
                1 => [GameAction.Right, dash, GameAction.Jump],
                _ => [GameAction.Left],
            };
            play.Step(held is { } action ? [.. actions, action] : actions);
            seen.Add(samus.Colours.Suit);
            if (phase == 0 && samus.IsBoosting && samus.Position.X.Whole >= 1840)
                phase = 1;
            else if (phase == 1 && samus.State is SpinJumpingState && samus.Position.X.Whole > 1884)
                phase = 2;
            else if (phase == 2 && samus.State is SpinJumpingState { CountedPicture: null })
                return (play, seen);
        }

        play.Dispose();
        throw new CheckFailedException($"Her spin did not show itself ready for the wall (Redux {redux}): {samus.State.GetType().Name} at {samus.Position.X.Whole}.");
    }

    /// <summary>
    /// Runs her right to full boost in a long open room with the speed booster and <paramref name="equipment"/>,
    /// holding <paramref name="held"/> as well.
    /// </summary>
    private static GlitchPlay RunToFullBoost(bool redux, string name, string? equipment = null, GameAction? held = null)
    {
        GlitchRoom room = GlitchRoom.Open(name, 400, 16, (_, row) => row == 12);
        GlitchPlay play = redux ? Play(room, PixelPosition.FromWhole(48, 171), Profile) : Play(room, PixelPosition.FromWhole(48, 171));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        if (equipment is not null)
            samus.Inventory.Grant(equipment);
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; !samus.IsBoosting; update++)
        {
            if (update > 4 * Most)
            {
                play.Dispose();
                throw new CheckFailedException($"She did not boost within {4 * Most} updates (Redux {redux}).");
            }

            play.Step(held is { } action ? [GameAction.Right, dash, action] : [GameAction.Right, dash]);
        }

        return play;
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
