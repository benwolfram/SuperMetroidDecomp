using Engine.Content;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Controls page: AUTO RUN (#4290), the control STYLE's item buttons (#4295) and the button mapping (#4294). Each is
/// set aside under TAS SYNC.
/// </summary>
public sealed class ControlsChecks
{
    /// <summary>A flat room to stand in.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("controls_floor", 32, 16, (_, row) => row >= 14);

    /// <summary>A play on the floor with TAS SYNC off, Samus with Missiles and Super Missiles, and the style <paramref name="style"/>.</summary>
    private static GlitchPlay Standing(GlitchRoom room, string style, params ProjectMod[] mods)
    {
        var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: mods, tasSync: false);
        PlayerSettings.ControlStyle.Set(play.Session.Options.Settings, style);
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles })
        {
            play.Samus.Inventory.SetCapacity(amount, 10);
            play.Samus.Inventory.Fill(amount);
        }

        play.Step();
        return play;
    }

    [Check]
    public void TheAutoRunModHoldsTheRunButNotUnderTasSync()
    {
        GlitchRoom room = Floor();
        using (GlitchPlay play = Standing(room, "CLASSIC"))
            Expect.False(play.Samus.DashIsHeld, "without the Auto Run mod nothing holds the run");
        using (GlitchPlay play = Standing(room, "CLASSIC", new ProjectMod("auto_run")))
            Expect.True(play.Samus.DashIsHeld, "with the Auto Run mod the run is held for her");
        using var held = new GlitchPlay(room, PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: [new ProjectMod("auto_run")], tasSync: true);
        held.Step();
        Expect.False(held.Samus.DashIsHeld, "under TAS SYNC the Auto Run mod is set aside");
    }

    [Check]
    public void ClassicItemButtonsToggleTheirItem()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        play.Step(Actions.Missile);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "the Missile's button selects Missiles");
        play.Step();
        play.Step(Actions.SuperMissile);
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Selected, "the Super Missile's button selects Super Missiles");
        play.Step();
        play.Step(Actions.SuperMissile);
        Expect.Equal("", play.Samus.Selected, "pressed again it puts the beam back");
        play.Step();
        play.Step(Actions.PowerBomb);
        Expect.Equal("", play.Samus.Selected, "the button of an item she has not does nothing");
    }

    [Check]
    public void GbaArmHeldPutsTheChosenItemInHand()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "GBA");
        play.Step(Actions.ItemSelect);
        Expect.Equal("", play.Samus.Selected, "chosen without ARM, the item stays out of her hand");
        Expect.Equal(Amounts.Missiles, play.Samus.ShownSelected, "the HUD shows the item chosen");
        play.Step(Actions.Arm);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "ARM held puts it in her hand");
        play.Step(Actions.Arm);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "and it stays while ARM is held");
        play.Step();
        Expect.Equal("", play.Samus.Selected, "letting go of ARM puts it away");
        play.Step(Actions.SuperMissile);
        Expect.Equal(Amounts.SuperMissiles, play.Samus.ShownSelected, "a SELECT button chooses its item");
    }

    [Check]
    public void ModernItemButtonsUseTheirItemAtOnce()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "MODERN");
        int before = play.Samus.Inventory.Amount(Amounts.Missiles);
        play.Step(Actions.Missile);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "the Missile's button puts Missiles in hand");
        for (int update = 0; update < 4; update++)
            play.Step(Actions.Missile);
        Expect.Equal(before - 1, play.Samus.Inventory.Amount(Amounts.Missiles), "and fires one at once");
        play.Step();
        Expect.Equal("", play.Samus.Selected, "let go, the beam is back in hand");

        GameInput interpreted = ControlStyle.Interprets(play.Session, new GameInput([Actions.Xray], [Actions.Xray]));
        Expect.True(interpreted.IsHeld(Actions.Run), "the X-ray's button holds the run, which the scope is used by");

        // Nothing to cycle through: item select and item cancel do nothing, and have no rows (#4455, #4456).
        GameAction[] cycling = [Actions.ItemSelect, Actions.ItemCancel];
        GameInput cycled = ControlStyle.Interprets(play.Session, new GameInput(cycling, cycling));
        Expect.False(cycling.Any(action => cycled.IsHeld(action) || cycled.WasPressed(action)), "item select and item cancel reach play");
        play.Step(Actions.ItemSelect);
        Expect.Equal("", play.Samus.Selected, "item select chooses nothing");
        Expect.False(ButtonMapping.Rows(Modern(play)).Any(row => cycling.Contains(row.Action)), "the Modern's Mapping page lists item select or cancel");
        Expect.True(cycling.All(action => ButtonMapping.Rows(Classic(play)).Any(row => row.Action == action)), "the Classic's lists both");

        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        GameInput held = ControlStyle.Interprets(play.Session, new GameInput([Actions.Missile], [Actions.Missile]));
        Expect.False(held.IsHeld(GameAction.Attack), "under TAS SYNC an item button fires nothing");
        play.Step(Actions.Missile);
        Expect.Equal("", play.Samus.Selected, "under TAS SYNC an item button selects nothing");
    }

    [Check]
    public void AControlSchemeIsMadeOfGenericRulesLaidInTurn()
    {
        var scheme = new ControlScheme("test", "test", ItemChoice.Toggle, [],
            [InputRule.Maps(Actions.Missile, GameAction.Attack), InputRule.Drop(Actions.Missile), InputRule.Maps(Actions.Missile, Actions.Run)]);

        GameInput pressed = scheme.Interprets(new GameInput([Actions.Missile], [Actions.Missile]));
        Expect.True(pressed.IsHeld(GameAction.Attack) && pressed.WasPressed(GameAction.Attack), "a button given an action holds and presses it");
        Expect.False(pressed.IsHeld(Actions.Missile) || pressed.WasPressed(Actions.Missile), "a dropped action is neither held nor pressed");
        Expect.False(pressed.IsHeld(Actions.Run), "a rule reads the input the rules before it left: the button was dropped first");

        GameInput held = scheme.Interprets(new GameInput([Actions.Missile], []));
        Expect.True(held.IsHeld(GameAction.Attack) && !held.WasPressed(GameAction.Attack), "a button held, not pressed, holds its action alone");

        GameInput untouched = new([GameAction.Jump], [GameAction.Jump]);
        Expect.True(ReferenceEquals(untouched, ControlStyle.Cartridge.Interprets(untouched)), "a scheme of no rules leaves the input as it is");
    }

    [Check]
    public void AChordRuleHoldsOnlyWhileAllItsActionsAreHeldAndNoneItForbids()
    {
        var chord = new InputRule([Actions.AngleDown, GameAction.Down], [GameAction.Jump], [Actions.AngleUp], [GameAction.Down]);

        GameInput both = chord.Apply(new GameInput([Actions.AngleDown, GameAction.Down], [GameAction.Down]), new InputPlay());
        Expect.True(both.IsHeld(Actions.AngleUp) && both.WasPressed(Actions.AngleUp), "both held, one pressed now: it holds and presses its action");
        Expect.False(both.IsHeld(GameAction.Down) || both.WasPressed(GameAction.Down), "and drops the action it drops");
        Expect.True(both.IsHeld(Actions.AngleDown), "and leaves the rest held");

        GameInput one = chord.Apply(new GameInput([Actions.AngleDown], []), new InputPlay());
        Expect.False(one.IsHeld(Actions.AngleUp), "one of the two held: it is not in force");

        GameInput forbidden = chord.Apply(new GameInput([Actions.AngleDown, GameAction.Down, GameAction.Jump], []), new InputPlay());
        Expect.False(forbidden.IsHeld(Actions.AngleUp), "an action it forbids held: it is not in force");
        Expect.True(forbidden.IsHeld(GameAction.Down), "nor does it drop anything then");
    }

    [Check]
    public void ALatchingRuleTurnsOnAndOffWithEachPressOfItsButton()
    {
        var latch = new InputRule([Actions.Missile], [], [Actions.SuperMissile], [GameAction.Jump], "swap", Latches: true);
        var play = new InputPlay();

        GameInput first = latch.Apply(new GameInput([Actions.Missile, GameAction.Jump], [Actions.Missile]), play);
        Expect.True(first.WasPressed(Actions.SuperMissile) && first.IsHeld(Actions.Missile), "a press turns it on: its actions are held, and pressed as it turns on");
        Expect.False(first.IsHeld(GameAction.Jump), "and, on, it drops what it drops");

        GameInput afterward = latch.Apply(new GameInput([], []), play);
        Expect.True(afterward.IsHeld(Actions.SuperMissile) && afterward.IsHeld(Actions.Missile), "let go, it stays on");
        Expect.False(afterward.WasPressed(Actions.SuperMissile), "held, not pressed again");

        latch.Apply(new GameInput([Actions.Missile], [Actions.Missile]), play);
        GameInput off = latch.Apply(new GameInput([Actions.Missile, GameAction.Jump], []), play);
        Expect.False(off.IsHeld(Actions.SuperMissile) || off.IsHeld(Actions.Missile), "a second press turns it off, its button taken as the rule's");
        Expect.True(off.IsHeld(GameAction.Jump), "and off it drops nothing");

        var other = new InputPlay();
        Expect.False(latch.Apply(new GameInput([], []), other).IsHeld(Actions.SuperMissile), "each play keeps its own latches, off as it begins");
    }

    [Check]
    public void ARuleAskingForTheGroundOrTheBallIsInForceOnlyThere()
    {
        var plant = new InputRule([Actions.AngleUp, GameAction.Right], [], [], [GameAction.Right], OnGround: true, Morphed: false);
        var input = new GameInput([Actions.AngleUp, GameAction.Right], []);

        Expect.False(plant.Apply(input, new InputPlay { OnGround = true }).IsHeld(GameAction.Right), "standing out of the ball it is in force");
        Expect.True(plant.Apply(input, new InputPlay { OnGround = false }).IsHeld(GameAction.Right), "off the ground it is not");
        Expect.True(plant.Apply(input, new InputPlay { OnGround = true, Morphed = true }).IsHeld(GameAction.Right), "nor in the ball");

        var scheme = new ControlScheme("test", "test", ItemChoice.Toggle, [], [plant]);
        Expect.False(scheme.Drops(GameAction.Right), "a rule asking where she is does not drop an action always");
    }

    /// <summary>A play on the floor in the Pad Controls mod's PAD style, Samus with the morph ball too.</summary>
    private static GlitchPlay Pad(GlitchRoom room)
    {
        GlitchPlay play = Standing(room, "PAD", new ProjectMod("pad_controls"));
        play.Samus.Inventory.Grant(Equipment.MorphBall);
        play.Step();
        // She begins above the floor: let her land.
        for (int update = 0; update < 60; update++)
            play.Step();
        Expect.True(play.Samus.IsOnGround, "she stands on the floor");
        return play;
    }

    [Check]
    public void ThePadControlsTakeTheCartridgesButtonsOffAndGiveTheirOwn()
    {
        using GlitchPlay play = Pad(Floor());
        GameInput cartridge = ControlStyle.Interprets(play.Session, new GameInput([GameAction.Attack, Actions.AngleUp], [GameAction.Attack]));
        Expect.False(cartridge.IsHeld(GameAction.Attack) || cartridge.IsHeld(Actions.AngleUp), "the cartridge's shot and angle do nothing");
        GameInput shot = ControlStyle.Interprets(play.Session, new GameInput([new GameAction("pad_shot")], [new GameAction("pad_shot")]));
        Expect.True(shot.WasPressed(GameAction.Attack), "SHOT shoots");
    }

    [Check]
    public void ThePadControlsArmMissilesAndTheLeftTriggerSwapsToSupers()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction arm = new("pad_arm"), swap = new("pad_swap");
        play.Step(arm);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "ARM held puts the missiles in hand");
        play.Step();
        Expect.Equal("", play.Samus.Selected, "let go, the beam is back");
        play.Step(swap);
        play.Step();
        play.Step(arm);
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Selected, "after SWAP, ARM held puts the super missiles in hand");
        play.Step(arm, swap);
        play.Step(arm);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "SWAP again, even with ARM held, puts the missiles back");
    }

    [Check]
    public void ThePadControlsPlantHerFeetAndTheDPadTurnsHerAimFreely()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        int x = play.Samus.Position.X.Whole;
        for (int update = 0; update < 20; update++)
            play.Step(plant, GameAction.Right);
        Expect.Equal(x, play.Samus.Position.X.Whole, "PLANT held, the D-pad does not move her");
        Expect.Equal(0, play.Samus.FreeHeading, "she aims straight ahead to the right");

        for (int update = 0; update < 10; update++)
            play.Step(plant, GameAction.Up);
        Expect.Equal(Turns.PerTurn - 30, play.Samus.FreeHeading, "up held turns her aim upward 3 steps an update, and it stays where let go");
        play.Step(plant);
        Expect.Equal(Turns.PerTurn - 30, play.Samus.FreeHeading, "let go, the aim stays");
        Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, "her arm takes the nearest pose");

        play.Step(plant, new GameAction("pad_shot"));
        play.Step(plant);
        Projectile shot = play.Samus.Weapons.LiveOf(Arsenal.Beam)[0];
        (int across, int down) = FreeAim.Along(Turns.PerTurn - 30);
        Expect.True(shot.Velocity.X > Pixels.Zero && shot.Velocity.Y < Pixels.Zero, "the shot leaves up and to the right");
        double flies = Math.Atan2(shot.Velocity.Y.ToNumber(), shot.Velocity.X.ToNumber()), aims = Math.Atan2(down, across);
        Expect.True(Math.Abs(flies - aims) < 0.02, $"along her aim: it flies at {flies:F3}, she aims at {aims:F3}");

        for (int update = 0; update < 80; update++)
            play.Step(plant, GameAction.Left);
        Expect.Equal(Turns.PerTurn / 2, play.Samus.FreeHeading, "left held turns her aim round through up to the left");
        Expect.Equal(Facing.Left, play.Samus.Facing, "and she faces it");
        Expect.Equal(x, play.Samus.Position.X.Whole, "without a step");

        play.Step();
        Expect.Equal(null, play.Samus.FreeHeading, "let go of PLANT, she aims the cartridge's eight ways");
        for (int update = 0; update < 20; update++)
            play.Step(GameAction.Left);
        Expect.True(play.Samus.Position.X.Whole < x, "and the D-pad moves her again");
    }

    /// <summary>The angle of a way across and down, in radians.</summary>
    private static double Radians(double across, double down) => Math.Atan2(down, across);

    /// <summary>Whether two angles in radians are within <paramref name="near"/> of each other.</summary>
    private static bool Near(double one, double other, double near) => Math.Abs(Math.IEEERemainder(one - other, Math.Tau)) < near;

    /// <summary>The left stick pushed to <paramref name="way"/>, the right let go.</summary>
    private static Sticks LeftAt((int X, int Y) way) => new(way, default);

    /// <summary>Holds the sticks at <paramref name="sticks"/> with <paramref name="held"/> long enough for her aim to settle where they point.</summary>
    private static void Settle(GlitchPlay play, Sticks sticks, params GameAction[] held)
    {
        for (int update = 0; update < 12; update++)
            play.StepSticks(sticks, held);
    }

    /// <summary>Plants her in PAD and points the left stick at (240, -100), up a little to the right, off the eight ways.</summary>
    private static int PlantAtStick(GlitchPlay play, params GameAction[] more)
    {
        GameAction[] held = [new GameAction("pad_plant"), .. more];
        Settle(play, LeftAt((240, -100)), held);
        return play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
    }

    [Check]
    public void ThePadControlsLeftStickAimsExactlyWherePushedWhilePlanted()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        int x = play.Samus.Position.X.Whole;
        // The left stick gives the D-pad's ways as it is pushed too; the angle it points along wins over them.
        foreach (((int X, int Y) stick, GameAction way) in new[] { ((240, -100), GameAction.Right), ((-60, -250), GameAction.Up), ((181, 181), GameAction.Right), ((-256, 0), GameAction.Left) })
        {
            Settle(play, LeftAt(stick), plant, way);
            int heading = play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
            Expect.True(Near(heading * Math.Tau / Turns.PerTurn, Radians(stick.X, stick.Y), Math.Tau / Turns.PerTurn),
                $"the left stick at {stick} turns her aim to it, within a step of the 256: {heading}");
        }

        Expect.Equal(x, play.Samus.Position.X.Whole, "planted, the left stick does not move her");
        play.StepSticks(Sticks.None, plant);
        Expect.Equal(Turns.PerTurn / 2, play.Samus.FreeHeading, "let go, the stick leaves her aim where it was");
        play.Step(plant, GameAction.Up);
        Expect.Equal(Turns.PerTurn / 2 + 3, play.Samus.FreeHeading, "and the D-pad turns it on from there, over the top");

        Settle(play, new Sticks(default, (240, -100)), plant);
        int right = play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
        Expect.True(Near(right * Math.Tau / Turns.PerTurn, Radians(240, -100), Math.Tau / Turns.PerTurn), $"the right stick aims her too: {right}");
    }

    [Check]
    public void HerFreeAimReachesHalfwayFromDiagonallyDownToStraightDown()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((0, 256)), plant, GameAction.Down);
        Expect.Equal(3 * Turns.PerTurn / 16, play.Samus.FreeHeading, "the stick straight down aims her as low as she reaches on the side she faces");
        Settle(play, LeftAt((-40, 250)), plant, GameAction.Down);
        Expect.Equal(5 * Turns.PerTurn / 16, play.Samus.FreeHeading, "a little to the left of straight down, as low as she reaches to the left");
        Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, "her body in its one pose, the arm turned down from it");

        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        for (int update = 0; update < 30; update++)
            play.Step(plant, GameAction.Down);
        Expect.Equal(3 * Turns.PerTurn / 16, play.Samus.FreeHeading, "the D-pad's down stops her aim there");
        play.Step(plant, GameAction.Left);
        Expect.Equal(3 * Turns.PerTurn / 16 - 3, play.Samus.FreeHeading, "and left from there turns it back up, over the top, not through straight down");
    }

    /// <summary>
    /// Her picture's whole arm turns, from the shoulder: the shape that turns holds her barrel's end, and its joint lies
    /// farther back from it than her arm cannon alone reaches.
    /// </summary>
    private static void ExpectWholeArmTurns(Samus samus, string facing)
    {
        Expect.True(samus.ArmBend is { } bend
            && Geometry2D.IsPointInPolygon((samus.BarrelTip - bend.Joint).Rotated(-bend.Angle), bend.Limb)
            && bend.Joint.DistanceTo(samus.BarrelTip) > 19,
            $"{facing}, her whole arm turns from her shoulder: {samus.ArmBend?.Joint} to {samus.BarrelTip}");
    }

    [Check]
    public void HerArmTurnsFromHerPoseToTheAngleSoHerArmCannonPointsAlongIt()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((181, -181)), plant, GameAction.Right, GameAction.Up);
        Expect.Equal(0, play.Samus.ArmTurn, "aimed diagonally up, her pose points along it");
        Expect.Equal(null, play.Samus.ArmBend, "and her picture is drawn whole");
        PixelPosition diagonal = play.Samus.MuzzlePoint;
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        Expect.Equal(Turns.PerTurn / 8, play.Samus.ArmTurn, "aimed straight ahead, her arm turns down an eighth of a turn");
        Expect.True(play.Samus.MuzzlePoint.Y.Whole > diagonal.Y.Whole, $"her muzzle lowers with her arm: {diagonal} to {play.Samus.MuzzlePoint}");
        ExpectWholeArmTurns(play.Samus, "facing right");

        Settle(play, LeftAt((-181, -181)), plant, GameAction.Left, GameAction.Up);
        for (int update = 0; update < 3; update++)
            play.Step(plant, GameAction.Up);
        Expect.Equal(Facing.Left, play.Samus.Facing, "facing left");
        Expect.Equal(9, play.Samus.ArmTurn, "up from diagonally up to the left is clockwise on the screen, the turn's way");
        ExpectWholeArmTurns(play.Samus, "facing left");
        play.StepSticks(Sticks.None, plant);
        play.Step();
        Expect.Equal(0, play.Samus.ArmTurn, "let go of the plant, her arm is her pose's");
    }

    [Check]
    public void HerBodyKeepsOnePoseAllRoundAndHerSideHoldsNearStraightUp()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        for (int update = 0; update < 120; update++)
        {
            play.Step(plant, update < 60 ? GameAction.Up : GameAction.Down);
            Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, $"her body keeps its pose as her aim turns, at {play.Samus.FreeHeading}");
        }

        Settle(play, LeftAt((10, -256)), plant, GameAction.Up);
        Expect.Equal(Facing.Right, play.Samus.Facing, "just right of straight up, she faces right");
        Settle(play, LeftAt((-30, -256)), plant, GameAction.Up);
        Expect.Equal(Facing.Right, play.Samus.Facing, "just left of it, she still does");
        Settle(play, LeftAt((-120, -256)), plant, GameAction.Up, GameAction.Left);
        Expect.Equal(Facing.Left, play.Samus.Facing, "further left, she turns");
    }

    [Check]
    public void TurningOverTheTopSheTurnsAsTheCartridgeDoesHerArmCannonHeldUpWhereSheStands()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((40, -256)), plant, GameAction.Up);
        Expect.Equal(Facing.Right, play.Samus.Facing, "aimed just right of straight up, she faces right");
        var place = play.Samus.Position;
        int turning = 0;
        for (int update = 0; update < 40; update++)
        {
            play.Step(plant, GameAction.Left);
            Expect.Equal(place, play.Samus.Position, "planted, she stays where she stands as she turns");
            if (!play.Samus.TurnsOverTop)
                continue;
            turning++;
            Expect.Equal(Facing.Left, play.Samus.Facing, "she turns to face left");
            Expect.True(play.Samus.ArmBend is null, "her turning pictures hold her arm cannon up as they are");
            Expect.True(play.Samus.BarrelTip.Y < -26, $"the sight starts up over her, between her two arms' ends: {play.Samus.BarrelTip}");
        }

        Expect.Equal(6, turning, "her turn lasts as long as her turning pictures");
        Expect.True(play.Samus.ArmBend is not null, "and then her arm turns to the angle again");
    }

    /// <summary>
    /// Steps <paramref name="play"/> once with <paramref name="sticks"/> and <paramref name="held"/>, and expects her aim
    /// and her sight's start to have moved on smoothly from <paramref name="was"/>: the aim a D-pad step at most, the
    /// barrel's end as far as her arm's turn takes it and a share of the way from one arm's end to the other's, no more.
    /// </summary>
    private static (int Heading, Vector2 Tip) StepSmoothly(GlitchPlay play, (int Heading, Vector2 Tip) was, Sticks sticks, string how, params GameAction[] held)
    {
        play.StepSticks(sticks, held);
        int heading = play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
        Vector2 tip = play.Samus.BarrelTip;
        int turned = Math.Abs(Turns.Wrap(heading - was.Heading + (Turns.PerTurn / 2)) - (Turns.PerTurn / 2));
        Expect.True(turned <= 3, $"{how}, her aim steps on by a D-pad step at most: {was.Heading} to {heading}");
        // Her arms reach about 21 pixels from the shoulder; held up, their ends are under 12 apart, crossed in 7 shares.
        float far = (turned * 21 * Mathf.Tau / Turns.PerTurn) + 1.75f;
        Expect.True(tip.DistanceTo(was.Tip) < far, $"{how}, her sight's start moves on with no jump at {heading}: {was.Tip} to {tip}, more than {far}");
        return (heading, tip);
    }

    [Check]
    public void CrossingStraightUpHerSightMovesOnSmoothlyEitherWayWithStickOrDPad()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        foreach ((int from, int to, GameAction way) in new[] { (60, -60, GameAction.Left), (-60, 60, GameAction.Right) })
        {
            Settle(play, LeftAt((from, -256)), plant, GameAction.Up);
            var was = (play.Samus.FreeHeading ?? 0, play.Samus.BarrelTip);
            Facing facing = play.Samus.Facing;
            // The stick swept slowly over the top.
            for (int x = from; x != to; x += Math.Sign(to - from))
                was = StepSmoothly(play, was, LeftAt((x, -256)), $"the stick swept to {x}", plant, GameAction.Up);
            for (int update = 0; update < 12; update++)
                was = StepSmoothly(play, was, LeftAt((to, -256)), "the stick held as she turns", plant, GameAction.Up);
            Expect.False(facing == play.Samus.Facing, "swept over the top, she turns");
            Expect.False(play.Samus.TurnsOverTop, "and her turn ends");

            // The D-pad back over the top, and back again halfway through her turn.
            GameAction back = way == GameAction.Left ? GameAction.Right : GameAction.Left;
            int turning = 0;
            for (int update = 0; update < 40 && turning < 3; update++)
            {
                was = StepSmoothly(play, was, Sticks.None, "the D-pad held back over the top", plant, back);
                if (play.Samus.TurnsOverTop)
                    turning++;
            }

            Expect.Equal(3, turning, "she starts to turn back");
            for (int update = 0; update < 30; update++)
                was = StepSmoothly(play, was, Sticks.None, "the D-pad turned round as she turns", plant, way);
            Expect.False(play.Samus.TurnsOverTop, "turned round, she turns again and ends it");
        }
    }

    [Check]
    public void FromStraightUpTheDPadTurnsHerDownOnTheSideSheFaces()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        foreach ((int x, Facing facing) in new[] { (-120, Facing.Left), (120, Facing.Right) })
        {
            Settle(play, LeftAt((x, -256)), plant, GameAction.Up);
            for (int update = 0; update < 20; update++)
                play.Step(plant, GameAction.Up);
            Expect.Equal(3 * Turns.PerTurn / 4, play.Samus.FreeHeading, "the D-pad's up aims her straight up");
            Expect.Equal(facing, play.Samus.Facing, $"facing {facing} still");
            for (int update = 0; update < 10; update++)
                play.Step(plant, GameAction.Down);
            int heading = play.Samus.FreeHeading ?? throw new CheckFailedException("PLANT held, she aims freely.");
            Expect.True(facing == Facing.Left ? heading is > 128 and < 192 : heading > 192, $"down from straight up turns her aim down the side she faces, {facing}: {heading}");
            Expect.Equal(facing, play.Samus.Facing, "and she keeps facing it");
        }
    }

    [Check]
    public void OutOfTheStandHerFreeAimIsForgottenSoHerArmAndSightDoNotLinger()
    {
        using GlitchPlay play = Pad(Floor());
        play.Samus.Inventory.Grant(Equipment.XrayScope);
        GameAction plant = new("pad_plant");
        void ExpectForgotten(string how)
        {
            Expect.Equal(null, play.Samus.FreeHeading, $"{how}, she does not aim freely");
            Expect.Equal(null, play.Samus.ArmBend, $"{how}, her arm is not turned");
            Expect.False(play.Samus.TurnsOverTop, $"{how}, she is not turning over the top");
        }

        // Turning over the top, the X-ray scope.
        Settle(play, LeftAt((60, -256)), plant, GameAction.Up);
        for (int update = 0; update < 12 && !play.Samus.TurnsOverTop; update++)
            play.StepSticks(LeftAt((-120, -256)), plant, GameAction.Up);
        Expect.True(play.Samus.TurnsOverTop, "she turns over the top");
        for (int update = 0; update < 10; update++)
        {
            play.Step(plant, new GameAction("pad_angle"));
            ExpectForgotten("holding the X-ray scope");
        }

        for (int update = 0; update < 20; update++)
            play.Step();

        // A jump, PLANT still held: not an update with her arm cut from her jumping picture.
        PlantAtStick(play);
        Expect.True(play.Samus.ArmBend is not null, "planted, her arm turns");
        bool left = false;
        for (int update = 0; update < 20; update++)
        {
            play.StepSticks(LeftAt((240, -100)), plant, new GameAction("pad_jump"));
            if (play.Samus.State is StandingState)
                continue;
            left = true;
            ExpectForgotten("jumping");
        }

        Expect.True(left, "she jumps");
    }

    [Check]
    public void LettingGoOfPlantLetsGoOfAGrappleFiredInTheFreeAim()
    {
        using GlitchPlay play = Pad(Floor());
        play.Samus.Inventory.Grant(Equipment.GrappleBeam);
        GameAction plant = new("pad_plant"), grapple = new("pad_grapple");
        PlantAtStick(play);
        play.StepSticks(LeftAt((240, -100)), plant, grapple);
        SamusGrapple line = play.Samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
        for (int update = 0; update < 3; update++)
            play.StepSticks(LeftAt((240, -100)), plant, grapple);
        Expect.True(line.IsOut, "the line is out along her free aim");
        PixelPosition end = line.Anchor;
        for (int update = 0; update < 3; update++)
            play.StepSticks(LeftAt((240, -100)), grapple);
        Expect.True(!line.IsOut || line.Anchor.Y.Whole >= end.Y.Whole,
            $"PLANT let go, the line fired along the free aim does not go on along it: {end} to {line.Anchor}");
    }

    [Check]
    public void AFlickOfTheStickSwingsHerArmOverAFewUpdatesAndSettlesWherePushed()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction plant = new("pad_plant");
        Settle(play, LeftAt((256, 0)), plant, GameAction.Right);
        play.StepSticks(LeftAt((0, -256)), plant, GameAction.Up);
        Expect.Equal(Turns.PerTurn - (Turns.PerTurn / 8), play.Samus.FreeHeading, "the first update swings her aim half the way to straight up");
        Settle(play, LeftAt((0, -256)), plant, GameAction.Up);
        Expect.Equal(3 * Turns.PerTurn / 4, play.Samus.FreeHeading, "and it settles there");
    }

    [Check]
    public void AMissileAndAWaveShotAtAFreeAngleFlyStraightAlongIt()
    {
        foreach (bool missile in new[] { true, false })
        {
            using GlitchPlay play = Pad(Floor());
            play.Samus.Inventory.Grant(Equipment.WaveBeam);
            string what = missile ? "a missile" : "a wave shot";
            GameAction[] arm = missile ? [new GameAction("pad_arm")] : [];
            int heading = PlantAtStick(play, arm);
            play.StepSticks(LeftAt((240, -100)), [new GameAction("pad_plant"), new GameAction("pad_shot"), .. arm]);
            Projectile shot = play.Samus.Weapons.LiveOf(missile ? Arsenal.Missile : Arsenal.Beam)[0];
            PixelPosition from = shot.Position;
            for (int update = 0; update < 16; update++)
                play.StepSticks(LeftAt((240, -100)), [new GameAction("pad_plant"), .. arm]);

            (int across, int down) = FreeAim.Along(heading);
            double aims = Radians(across, down);
            double flies = Radians(shot.Velocity.X.ToNumber(), shot.Velocity.Y.ToNumber());
            Expect.True(Near(flies, aims, 0.03), $"{what} still flies along her aim: at {flies:F3}, she aims at {aims:F3}");
            double went = Radians((shot.Position.X - from.X).ToNumber(), (shot.Position.Y - from.Y).ToNumber());
            Expect.True(Near(went, aims, 0.05), $"{what} has gone along her aim: at {went:F3}, she aims at {aims:F3}");
        }
    }

    [Check]
    public void TheGrappleFiresAtAFreeAngle()
    {
        using GlitchPlay play = Pad(Floor());
        play.Samus.Inventory.Grant(Equipment.GrappleBeam);
        int heading = PlantAtStick(play);
        play.StepSticks(LeftAt((240, -100)), new GameAction("pad_plant"), new GameAction("pad_grapple"));
        SamusGrapple grapple = play.Samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
        play.StepSticks(LeftAt((240, -100)), new GameAction("pad_plant"), new GameAction("pad_grapple"));
        PixelPosition from = grapple.Anchor;
        for (int update = 0; update < 3; update++)
            play.StepSticks(LeftAt((240, -100)), new GameAction("pad_plant"), new GameAction("pad_grapple"));
        Expect.True(grapple.IsOut, "the line is still out");
        (int across, int down) = FreeAim.Along(heading);
        double went = Radians((grapple.Anchor.X - from.X).ToNumber(), (grapple.Anchor.Y - from.Y).ToNumber());
        Expect.True(Near(went, Radians(across, down), 0.03), $"its end goes along her aim: at {went:F3}, she aims at {Radians(across, down):F3}");
    }

    [Check]
    public void ThePadControlsMorphButtonCurlsAndUncurlsHer()
    {
        using GlitchPlay play = Pad(Floor());
        GameAction morph = new("pad_morph");
        play.Step(morph);
        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.True(play.Samus.State is CrawlingState, "MORPH pressed standing curls her into the ball");
        play.Step(morph);
        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.False(play.Samus.State is CrawlingState, "pressed in the ball, she stands");

        using GlitchPlay classic = Standing(Floor(), "CLASSIC");
        Expect.False(ControlStyle.Interprets(classic.Session, new GameInput([morph], [morph])).WasPressed(Actions.Morph), "in another style MORPH gives nothing");
    }

    [Check]
    public void AModsRuleNamingAnActionTheGameDoesNotKnowIsRefused()
    {
        var data = new Rebirth.Values.InputRuleData { Held = ["angle_dwon"], Gives = ["attack"] };
        string? refused = null;
        try
        {
            InputRule.From("typo", data, new HashSet<string> { "angle_down", "attack" });
        }
        catch (InvalidDataException exception)
        {
            refused = exception.Message;
        }

        Expect.True(refused?.Contains("angle_dwon", StringComparison.Ordinal) == true, "a misspelt action is refused by its name");
    }

    [Check]
    public void TheGbaAimModAimsDiagonallyOnAButtonOfItsOwnAndNotUnderTasSync()
    {
        using GlitchPlay play = ReduxPhysicsChecks.Play("controls_gba_aim", new ProjectMod("gba_aim"));
        var aim = new GameAction("gba_aim");
        Expect.Equal(2, ControlStyle.ModRules(play.Session.Content).Count, "the mod gives its two rules");

        GameInput up = ControlStyle.Interprets(play.Session, new GameInput([aim], [aim]));
        Expect.True(up.IsHeld(Actions.AngleUp) && up.WasPressed(Actions.AngleUp) && !up.IsHeld(aim), "AIM alone aims diagonally up");
        GameInput down = ControlStyle.Interprets(play.Session, new GameInput([aim, GameAction.Down], []));
        Expect.True(down.IsHeld(Actions.AngleDown) && !down.IsHeld(Actions.AngleUp), "with down it aims diagonally down");
        Expect.False(down.IsHeld(GameAction.Down), "and down does not crouch her");
        GameInput angle = ControlStyle.Interprets(play.Session, new GameInput([Actions.AngleDown], [Actions.AngleDown]));
        Expect.True(angle.IsHeld(Actions.AngleDown) && !angle.IsHeld(Actions.AngleUp), "the cartridge's angle buttons are as they are");

        for (int update = 0; update < 4; update++)
            play.Step(aim);
        Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, "in play she aims diagonally up");
        for (int update = 0; update < 4; update++)
            play.Step(aim, GameAction.Down);
        Expect.Equal(Aim.DiagonalDown, play.Samus.Aim, "and diagonally down with down held");
        Expect.False(play.Samus.State is CrouchingState, "standing, not crouched");

        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        GameInput held = ControlStyle.Interprets(play.Session, new GameInput([aim], [aim]));
        Expect.False(held.IsHeld(Actions.AngleUp), "under TAS SYNC AIM aims nothing");
    }

    [Check]
    public void AModsActionHasARowOnTheMappingPageAndItsOwnButtonsUntilBoundOtherwise()
    {
        using GlitchPlay play = ReduxPhysicsChecks.Play("controls_mod_action", new ProjectMod("gba_aim"));
        var aim = new GameAction("gba_aim");
        IReadOnlyList<AddedAction> actions = play.Session.Definition.AddedActions(play.Session.Content);
        Expect.Equal(1, actions.Count, "the mod adds one action");
        AddedAction added = actions[0];
        Expect.Equal(aim, added.Action, "named as the mod names it");
        Expect.Equal("gba_aim", added.Words, "with no words of its own, shown by its name");
        Expect.True(added.Buttons.SequenceEqual(["key:W", "axis:4+"]), "on the buttons the mod gives");
        Expect.True(play.Session.Definition.ActionsOf(play.Session.Content).Contains(aim), "among every action there is");
        Expect.True(ButtonMapping.AddedRows(play.Session).Any(row => row.Action == aim), "with a row on the Mapping page");

        var mapping = new ButtonMapping(play.Session, keepsMenuDirections: false);
        play.Session.Options.Bindings[Actions.ItemButtons[0].Action.Name] = ["key:Q"];
        Expect.True(mapping.Bind(aim, "key:Q"), "the player binds it");
        Expect.True(play.Session.Options.ButtonsOf(aim.Name).SequenceEqual(["key:Q"]), "to the button pressed");
        Expect.True(play.Session.Options.ButtonsOf(Actions.ItemButtons[0].Action.Name).SequenceEqual(Array.Empty<string>()), "which the item button that had it gives up");
        mapping.Reset();
        Expect.True(play.Session.Options.ButtonsOf(aim.Name).SequenceEqual(["key:W", "axis:4+"]), "and putting the standard buttons back puts back the mod's");
    }

    [Check]
    public void AModsActionWithTheNameOfOneOfTheGamesIsRefused()
    {
        foreach (string name in new[] { "attack", "angle_up", "a", "Big Jump" })
        {
            var data = new Rebirth.Values.ControlsData { Actions = new() { [name] = new Rebirth.Values.ModActionData() } };
            string? refused = null;
            try
            {
                ControlStyle.ActionsIn(data);
            }
            catch (InvalidDataException exception)
            {
                refused = exception.Message;
            }

            Expect.True(refused?.Contains(name, StringComparison.Ordinal) == true, $"an action named \"{name}\" refused by name");
        }
    }

    [Check]
    public void TheGbaControlsModArmsTheMissilesOrThePowerBombsWithNothingToChoose()
    {
        using GlitchPlay play = Standing(Floor(), "CLASSIC", new ProjectMod("gba_controls"));
        var arm = new GameAction("gba_arm");
        play.Step(arm);
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "ARM held puts the missiles in her hand, none chosen");
        play.Step();
        Expect.Equal("", play.Samus.Selected, "let go, the beam is back");

        play.Samus.Inventory.Restore(Amounts.Missiles, 0);
        play.Step(arm);
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Selected, "with the missiles spent, the super missiles");
        play.Step();

        play.Samus.Inventory.Grant(Equipment.MorphBall);
        play.Samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        play.Samus.Inventory.Fill(Amounts.PowerBombs);
        play.Samus.ChangeState(new CrawlingState());
        play.Step(arm);
        Expect.Equal(Amounts.PowerBombs, play.Samus.Selected, "in the morph ball, the power bombs");
        play.Step();

        play.Step(Actions.ItemSelect);
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Selected, "the cartridge's item select still chooses");
        play.Step(arm);
        Expect.Equal(Amounts.PowerBombs, play.Samus.Selected, "and ARM goes over what is chosen");
        play.Step();
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Selected, "giving it back as it is let go");

        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        play.Step(Actions.ItemCancel);
        play.Step(arm);
        Expect.Equal("", play.Samus.Selected, "under TAS SYNC ARM arms nothing");
    }

    [Check]
    public void TwoModsOfTheControlsLayTheirActionsHandsAndRulesTogether()
    {
        using GlitchPlay play = Standing(Floor(), "CLASSIC", new ProjectMod("gba_aim"), new ProjectMod("gba_controls"));
        var (aim, arm) = (new GameAction("gba_aim"), new GameAction("gba_arm"));
        Expect.True(play.Session.Definition.AddedActions(play.Session.Content).Select(added => added.Action).SequenceEqual([aim, arm]),
            "each mod's action, both on the Mapping page");
        Expect.Equal(2, ControlStyle.ModHands(play.Session.Content).Count, "the GBA Controls' two hands");
        Expect.Equal(2, ControlStyle.ModRules(play.Session.Content).Count, "and the GBA Aim's two rules");

        for (int update = 0; update < 4; update++)
            play.Step(aim, arm);
        Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, "AIM aims diagonally up");
        Expect.Equal(Amounts.Missiles, play.Samus.Selected, "while ARM arms the missiles");
    }

    /// <summary>The style named <paramref name="name"/> among those <paramref name="play"/> offers.</summary>
    private static ControlScheme Style(GlitchPlay play, string name) => ControlStyle.Schemes(play.Session.Content).Single(scheme => scheme.Name == name);

    /// <summary>The game's own Classic style, as its data gives it.</summary>
    private static ControlScheme Classic(GlitchPlay play) => Style(play, "classic");

    /// <summary>The game's own Modern style, as its data gives it.</summary>
    private static ControlScheme Modern(GlitchPlay play) => Style(play, "modern");

    /// <summary>Installs, switched off, a mod <paramref name="id"/> whose <see cref="ControlStyle.RulesFile"/> is <paramref name="controls"/>.</summary>
    private static void InstallControls(InstalledMods mods, string id, string controls)
    {
        mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                $$"""{ "id": "{{id}}", "name": "{{id}}", "version": "1", "game_versions": "" }""");
            File.WriteAllText(InstalledMods.PlaceIn(folder, ControlStyle.RulesFile), controls);
        });
        mods.Switch(id, false);
    }

    /// <summary>A mod's own control style is offered after the game's, stepped to, and left for the first as the mod goes.</summary>
    [Check]
    public void AModsControlStyleIsOfferedSteppedToAndLeftAsTheModGoes()
    {
        using GlitchPlay play = Standing(Floor(), "MODERN", new ProjectMod("gba_aim"));
        InstalledMods mods = play.Session.Mods;
        Expect.Equal("classic,gba,modern", string.Join(',', ControlStyle.Schemes(play.Session.Content).Select(scheme => scheme.Name)), "the game's own styles, read from data in their order");
        Expect.Equal("modern", ControlStyle.Of(play.Session).Name, "a name written before the styles were data is read as theirs");

        mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                """{ "id": "lean", "name": "lean", "version": "1", "game_versions": "" }""");
            File.WriteAllText(InstalledMods.PlaceIn(folder, $"{ControlStyle.SchemesFolder}/lean.json"),
                """{ "order": 9, "words": "lean", "item_choice": "armed", "rules": { "jump_runs": { "held": ["jump"], "gives": ["run"] } } }""");
        });
        ShownSettings.Apply(play.Session);
        Expect.Equal(null, play.Session.Refused, "a style it can take is not refused");
        PlayerSettings.ControlStyle.Step(play.Session, play.Session.Options.Settings, 1);
        ShownSettings.Apply(play.Session);
        ControlScheme lean = ControlStyle.Of(play.Session);
        Expect.Equal("lean", lean.Name, "the mod's style is the one after MODERN");
        Expect.Equal(ItemChoice.Armed, lean.Choice, "with its own way of choosing items");
        Expect.True(lean.Interprets(new GameInput([GameAction.Jump], [])).IsHeld(Actions.Run), "and its own rules");
        Expect.True(ButtonMapping.Rows(lean).Any(row => row.Action == Actions.Arm), "an armed style's Mapping page has the ARM row");

        mods.Switch("lean", false);
        ShownSettings.Apply(play.Session);
        Expect.Equal("classic", ControlStyle.Of(play.Session).Name, "the mod gone, the first style is in force");
    }

    /// <summary>A style choosing items by a way the game has not is refused, and its mod switched off.</summary>
    [Check]
    public void AModsControlStyleTheGameCannotTakeIsRefused()
    {
        using GlitchPlay play = Standing(Floor(), "CLASSIC", new ProjectMod("gba_aim"));
        InstalledMods mods = play.Session.Mods;
        mods.Install(folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                """{ "id": "odd", "name": "odd", "version": "1", "game_versions": "" }""");
            File.WriteAllText(InstalledMods.PlaceIn(folder, $"{ControlStyle.SchemesFolder}/odd.json"), """{ "item_choice": "wheel" }""");
        });
        ShownSettings.Apply(play.Session);
        Expect.True(play.Session.Refused?.Contains("wheel", StringComparison.Ordinal) == true, $"the page says why, not {play.Session.Refused}");
        Expect.False(mods.Find("odd").On, "the mod is switched off");
        Expect.False(ControlStyle.Schemes(play.Session.Content).Any(scheme => scheme.Name == "odd"), "and its style not offered");
    }

    /// <summary>A mod giving a door's or an elevator's pace the game cannot take is switched off as it is laid, as one of controls is.</summary>
    [Check]
    public void AModGivingAPaceOfNoneIsSwitchedOffAsItIsLaid()
    {
        using GlitchPlay play = Standing(Floor(), "CLASSIC", new ProjectMod("varia_tweaks", "fast_doors", "fast_elevators"));
        InstalledMods mods = play.Session.Mods;
        foreach ((string id, string file, string pace) in new[]
        {
            ("still_doors", DoorTransitionMode.PassageFile, """{ "scroll_steps_per_update": 0 }"""),
            ("still_elevators", ElevatorPace.DataFile, """{ "arriving_speed": 0 }"""),
        })
        {
            mods.Install(folder =>
            {
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                    $$"""{ "id": "{{id}}", "name": "{{id}}", "version": "1", "game_versions": "" }""");
                File.WriteAllText(InstalledMods.PlaceIn(folder, file), pace);
            });

            // Installed last, under VARIA Tweaks, its pace is laid over by the mod's own: on top, it is the one read.
            mods.Move(id, -mods.All.Count);
            ShownSettings.Apply(play.Session);
            Expect.False(mods.Find(id).On, $"{id} is switched off");
            Expect.True(play.Session.Refused?.Contains(id, StringComparison.Ordinal) == true, $"the page says why {id} is, not {play.Session.Refused}");
        }

        Expect.True(mods.Find("varia_tweaks").On, "the mod of paces it can take is left on");
    }

    [Check]
    public void AModWhoseControlsCannotBeTakenIsSwitchedOffAsItIsLaidNeverInPlay()
    {
        using GlitchPlay play = Standing(Floor(), "CLASSIC", new ProjectMod("gba_aim"));
        InstalledMods mods = play.Session.Mods;
        InstallControls(mods, "broken", """{ "hands": { "typo": { "held": ["attack"], "items": ["missile"] } } }""");
        ShownSettings.Apply(play.Session);
        Expect.Equal(null, play.Session.Refused, "switched off, it is not read");

        // Switched on above the GBA Aim, the broken one is to blame, not the one on top of the list.
        mods.Move("broken", 1);
        mods.Switch("broken", true);
        ShownSettings.Apply(play.Session);
        Expect.True(play.Session.Refused?.Contains("missile", StringComparison.Ordinal) == true, $"the page says what cannot be taken, not {play.Session.Refused}");
        Expect.False(mods.Find("broken").On, "and the mod is switched off again");
        Expect.True(mods.Find("gba_aim").On, "the GBA Aim left on");
        Expect.Equal(0, ControlStyle.ModHands(play.Session.Content).Count, "so play reads none of it");
        play.Step(GameAction.Attack);

        // Under TAS SYNC the mods that change play are not laid, so nothing of it is read; as TAS SYNC goes, it is.
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        ShownSettings.Apply(play.Session);
        mods.Switch("broken", true);
        ShownSettings.Apply(play.Session);
        Expect.True(mods.Find("broken").On, "under TAS SYNC it stays on, unread");
        play.Step(GameAction.Attack);
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, false);
        ShownSettings.Apply(play.Session);
        Expect.False(mods.Find("broken").On, "TAS SYNC switched off, it is switched off before play reads it");
        play.Step(GameAction.Attack);
    }

    [Check]
    public void AModLeftNamingAnActionOnlyAModUninstalledGaveIsSwitchedOff()
    {
        using GlitchPlay play = Standing(Floor(), "CLASSIC", new ProjectMod("gba_aim"));
        InstalledMods mods = play.Session.Mods;
        InstallControls(mods, "leaning", """{ "rules": { "aim_jumps": { "held": ["gba_aim"], "gives": ["jump"] } } }""");
        mods.Switch("leaning", true);
        ShownSettings.Apply(play.Session);
        Expect.Equal(null, play.Session.Refused, "with the GBA Aim there, the game takes it");

        mods.Uninstall("gba_aim");
        ShownSettings.Apply(play.Session);
        Expect.True(play.Session.Refused?.Contains("gba_aim", StringComparison.Ordinal) == true, $"uninstalled, the page says what the mod left named, not {play.Session.Refused}");
        Expect.False(mods.Find("leaning").On, "and switches that mod off");
        Expect.Equal(0, ControlStyle.ModRules(play.Session.Content).Count, "so play reads none of it");
        play.Step(GameAction.Jump);
    }

    [Check]
    public void AGameStartedWithAModItCannotTakeSwitchesItOffAsItStarts()
    {
        using GlitchPlay play = Standing(Floor(), "CLASSIC", new ProjectMod("gba_aim"));
        GameSession was = play.Session;
        InstallControls(was.Mods, "broken", """{ "rules": { "typo": { "held": ["jumpp"] } } }""");
        was.Mods.Switch("broken", true);

        // Started again with it switched on, as the game would be after it was edited by hand.
        using var picture = new GamePicture();
        var session = new GameSession(was.Definition, picture, was.Content, was.Mods, was.Saves, was.Options);
        Expect.False(session.Mods.Find("broken").On, "the broken mod is switched off as the game starts");
        Expect.True(session.Mods.Find("gba_aim").On, "the GBA Aim is left on");
        Expect.True(session.Refused?.Contains("jumpp", StringComparison.Ordinal) == true, $"saying why: {session.Refused}");
        Expect.Equal(1, ControlStyle.ModActions(session.Content).Count, "and the game plays with the rest");
    }

    [Check]
    public void AFaceButtonBoundBeforeIsNamedNothingUntilItIsBoundAgain()
    {
        GameText text = GameText.Read("the mapping's words", new Rebirth.Json.JsonReader(
            """{ "mapping_none": "NONE", "mapping_pad": "PAD {number}", "mapping_axis": "AXIS {number}" }"""));
        var options = new Options();
        options.Bindings[GameAction.Jump.Name] = ["key:X", "pad:1"];
        Expect.Equal("", ButtonMapping.NameOf(options, text, GameAction.Jump.Name, onController: true), "a face button bound before is blank");
        Expect.Equal("X", ButtonMapping.NameOf(options, text, GameAction.Jump.Name, onController: false), "its key is named as ever");
        options.Bindings[GameAction.Jump.Name] = ["key:X", "face:0"];
        Expect.Equal("A", ButtonMapping.NameOf(options, text, GameAction.Jump.Name, onController: true), "bound where it lies, it is named by its letter");
        options.Bindings[GameAction.Jump.Name] = ["key:X", "pad:9"];
        Expect.Equal("PAD 9", ButtonMapping.NameOf(options, text, GameAction.Jump.Name, onController: true), "any other button is named by its number");
    }

    [Check]
    public void MappingBindsSwapsAndResets()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        Options options = play.Session.Options;
        var mapping = new ButtonMapping(play.Session, keepsMenuDirections: false);
        try
        {
            // A button of another of the cartridge's controls swaps the two actions, as on the cartridge's page.
            string jumpControl = options.ControlOf(GameAction.Jump.Name), shotControl = options.ControlOf(GameAction.Attack.Name);
            Expect.True(mapping.Bind(GameAction.Attack, options.Bindings[jumpControl][0]), "the shot takes the jump's button");
            Expect.Equal(jumpControl, options.ControlOf(GameAction.Attack.Name), "the shot is on the jump's control");
            Expect.Equal(shotControl, options.ControlOf(GameAction.Jump.Name), "and the jump on the one the shot left");

            // Start keeps its button.
            Expect.False(mapping.Bind(GameAction.Jump, options.ButtonsOf(GameAction.Pause.Name)[0]), "no row takes Start's button");

            // A D-pad button given to an item button leaves the player's direction and stays the menus' (#4747); the
            // cartridge's own page gives no row a button of the menus' directions.
            Expect.True(mapping.Bind(Actions.Xray, "pad:11"), "an item button takes the D-pad's up");
            Expect.False(options.ButtonsOf(GameAction.Up.Name).Contains("pad:11"), "the player's up gives it up");
            Expect.True(options.ButtonsOf(GameAction.MenuUp.Name).Contains("pad:11"), "the menus' up keeps it");
            Expect.False(new ButtonMapping(play.Session, keepsMenuDirections: true).Bind(GameAction.Jump, "pad:12"), "the cartridge's page takes no button of the menus' directions");

            // A direction takes the stick alone, and the menus' direction has the stick as well as its own buttons.
            Expect.True(mapping.Bind(GameAction.Left, "axis:0-"), "the player's left takes the stick");
            Expect.True(options.ButtonsOf(GameAction.Left.Name).SequenceEqual(["axis:0-"]), "the player's left is the stick's alone");
            Expect.True(options.ButtonsOf(GameAction.MenuLeft.Name).SequenceEqual(["key:Left", "pad:13", "axis:0-"]), "the menus' left has its own and the stick");

            // An item button takes a button of the cartridge's controls, which the control gives up (#4457).
            string taken = options.Bindings[jumpControl][0];
            Expect.True(mapping.Bind(Actions.Missile, taken), "an item button takes a button of the cartridge's controls");
            Expect.True(options.ButtonsOf(Actions.Missile.Name).SequenceEqual([taken]), "the item button has it");
            Expect.False(options.Bindings[jumpControl].Contains(taken), "and the control it was on gives it up");
            Expect.True(mapping.Bind(Actions.Missile, "key:Q"), "an item button takes a free button");
            Expect.Equal("Q", mapping.ButtonOf(Actions.Missile), "and shows it");
            Expect.True(mapping.Bind(Actions.Grapple, "key:Q"), "another item button takes it from the first");
            Expect.Equal("NONE", mapping.ButtonOf(Actions.Missile), "which is left with none");

            mapping.Reset();
            Expect.Equal(play.Session.Definition.StandardControls[GameAction.Attack.Name], options.ControlOf(GameAction.Attack.Name), "reset puts the shot back");
            Expect.Equal("NONE", mapping.ButtonOf(Actions.Grapple), "and the item buttons back to none");
            Expect.True(options.ButtonsOf(GameAction.Left.Name).SequenceEqual(Options.StandardBindings[GameAction.Left.Name]), "and the directions back to all of theirs");
        }
        finally
        {
            mapping.Reset();
        }
    }
}
